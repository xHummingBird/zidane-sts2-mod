using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Mechanics;

public abstract partial class ZidaneResourceDisplay : Control
{
    protected abstract string ScenePath { get; }
    protected abstract string TexturePath { get; }
    protected abstract Vector2 DisplayPosition { get; }
    protected abstract IHoverTip HoverTip { get; }
    
    private string? _lastTexturePath;
    
    protected virtual bool ShouldHideLabel => false;

    protected virtual Vector2 LabelOffset => new(1f, 10f);
    protected virtual Vector2 TipOffset => new(-10f, -550f);
    
    protected virtual int FontSize => 22;

    protected virtual Color NormalColor => Colors.White;
    protected virtual Color FullColor => new("c060ff");

    protected virtual decimal MaximumValue => 100m;

    protected Player? Player;
    protected ZidaneRelicBase? Relic;

    private Control? _display;
    private TextureRect? _overlay;
    private RichTextLabel? _label;

    private decimal _lastValue = decimal.MinValue;

    private Control? _activeTip;

    private List<ZidaneHoverTipText.TextTarget> _tipTargets = [];

    private decimal _lastCritChance = decimal.MinValue;
    private decimal _lastCritDamage = decimal.MinValue;
    private int _lastMaxGil = int.MinValue;

    protected abstract decimal GetValue();

    protected virtual string FormatValue(decimal value)
    {
        return ((int)value).ToString();
    }

    protected virtual bool IsFull(decimal value)
    {
        return value >= MaximumValue;
    }

    public override void _Ready()
    {
        MouseFilter = MouseFilterEnum.Pass;
        CallDeferred(nameof(Setup));
    }

    private async void Setup()
    {
        if (!IsInsideTree())
            return;

        for (int i = 0; i < 60; i++)
        {
            var state =
                CombatManager.Instance?.DebugOnlyGetState();

            Player? player =
                state?.Players.FirstOrDefault(
                    p => LocalContext.IsMe(p));

            if (player != null)
            {
                if (player.Character is not Character.Zidane)
                {
                    QueueFree();
                    return;
                }

                Player = player;
                break;
            }

            SceneTree? tree = GetTree();

            if (tree == null)
                return;

            await ToSignal(
                tree,
                SceneTree.SignalName.ProcessFrame);
        }

        if (Player == null)
        {
            QueueFree();
            return;
        }

        PackedScene? scene =
            GD.Load<PackedScene>(ScenePath);

        if (scene == null)
        {
            GD.PushError(
                $"[Zidane UI] Failed to load {ScenePath}");

            QueueFree();
            return;
        }

        _display = scene.Instantiate<Control>();

        AddChild(_display);

        _display.SetAnchorsPreset(
            LayoutPreset.BottomLeft);

        _display.Position = DisplayPosition;

        _overlay =
            _display.GetNodeOrNull<TextureRect>("Overlay");

        _label =
            _display.GetNodeOrNull<RichTextLabel>(
                "RichTextLabel");

        if (_overlay == null || _label == null)
        {
            GD.PushError(
                $"[Zidane UI] Invalid scene: {ScenePath}");

            QueueFree();
            return;
        }

        ConfigureDisplay();
        ConfigureLabel();

        UpdateDisplay();
    }

    private void ConfigureDisplay()
    {
        if (_display == null || _overlay == null)
            return;

        _display.MouseFilter = MouseFilterEnum.Stop;

        UpdateTexture();

        _overlay.Visible = true;
        _overlay.MouseFilter = MouseFilterEnum.Ignore;

        _display.MouseEntered += OnHovered;
        _display.MouseExited += OnUnhovered;
    }
    
    private void UpdateTexture()
    {
        if (_overlay == null)
            return;

        string path = TexturePath;

        if (path == _lastTexturePath)
            return;

        Texture2D? texture = GD.Load<Texture2D>(path);

        if (texture == null)
            return;

        _overlay.Texture = texture;
        _lastTexturePath = path;
    }

    private void ConfigureLabel()
    {
        if (_label == null)
            return;

        _label.Visible = true;
        _label.MouseFilter = MouseFilterEnum.Ignore;

        Font? font =
            GD.Load<Font>(
                "res://themes/kreon_bold_shared.tres");

        if (font != null)
        {
            _label.AddThemeFontOverride(
                "normal_font",
                font);
        }

        _label.AddThemeFontSizeOverride(
            "normal_font_size",
            FontSize);

        _label.AddThemeColorOverride(
            "default_color",
            NormalColor);

        _label.AddThemeColorOverride(
            "font_outline_color",
            new Color(0.03f, 0.03f, 0.03f));

        _label.AddThemeConstantOverride(
            "outline_size",
            7);

        _label.BbcodeEnabled = true;
        _label.FitContent = true;

        _label.Position += LabelOffset;

        _label.Text = "[center]0[/center]";
    }

    private void OnHovered()
    {
        if (_display == null)
            return;

        NHoverTipSet.Clear();

        Control? tip =
            NHoverTipSet.CreateAndShow(
                _display,
                HoverTip);

        if (tip == null)
            return;

        tip.GlobalPosition =
            _display.GlobalPosition + TipOffset;

        tip.MouseFilter = MouseFilterEnum.Ignore;

        _activeTip = tip;

        _tipTargets =
            ZidaneHoverTipText.CollectTargets(tip);

        _lastCritChance = decimal.MinValue;
        _lastCritDamage = decimal.MinValue;

        RenderTipValues();

        Callable.From(() =>
        {
            if (_activeTip != tip)
                return;

            if (!GodotObject.IsInstanceValid(tip))
                return;

            if (_tipTargets.Count == 0)
            {
                _tipTargets =
                    ZidaneHoverTipText.CollectTargets(tip);
            }

            RenderTipValues();

        }).CallDeferred();
    }

    private void OnUnhovered()
    {
        if (_display != null)
            NHoverTipSet.Remove(_display);

        ForgetTip();
    }

    private void ForgetTip()
    {
        _activeTip = null;
        _tipTargets = [];

        _lastCritChance = decimal.MinValue;
        _lastCritDamage = decimal.MinValue;
    }

    private void RenderTipValues()
    {
        if (_activeTip == null)
            return;

        if (!GodotObject.IsInstanceValid(_activeTip))
        {
            ForgetTip();
            return;
        }

        if (_tipTargets.Count == 0)
            return;

        Relic ??=
            Player?.Relics
                .OfType<ZidaneRelicBase>()
                .FirstOrDefault();

        if (Relic == null)
            return;

        decimal chance = Relic.EffectiveCritChance;
        decimal damage = Relic.CurrentCritDamage * 100m;
        int maxGil = Relic.MaxGil;

        if (chance == _lastCritChance &&
            damage == _lastCritDamage &&
            maxGil == _lastMaxGil)
            return;

        _lastCritChance = chance;
        _lastCritDamage = damage;
        _lastMaxGil = maxGil;

        ZidaneHoverTipText.Render(
            _tipTargets,
            chance,
            damage,
            maxGil);
    }

    public override void _Process(double delta)
    {
        UpdateTexture();
        UpdateDisplay();
        RenderTipValues();
    }

    private void UpdateDisplay()
    {
        if (Player == null || _label == null)
            return;

        Relic ??=
            Player.Relics
                .OfType<ZidaneRelicBase>()
                .FirstOrDefault();

        decimal value = GetValue();
        
        _label.Visible = !ShouldHideLabel;

        if (value == _lastValue)
            return;

        decimal previous = _lastValue;
        _lastValue = value;

        if (previous != decimal.MinValue &&
            value > previous)
        {
            PlayGainAnimation();
        }

        _label.AddThemeColorOverride(
            "default_color",
            IsFull(value) ? FullColor : NormalColor);

        _label.Text =
            $"[center]{FormatValue(value)}[/center]";
    }

    private void PlayGainAnimation()
    {
        if (_label == null)
            return;

        _label.PivotOffset =
            _label.Size / 2f;

        _label.Scale = Vector2.One;

        Tween tween = CreateTween();

        tween.TweenProperty(
            _label,
            "scale",
            new Vector2(1.35f, 1.35f),
            0.08f);

        tween.TweenProperty(
            _label,
            "scale",
            Vector2.One,
            0.12f)
            .SetDelay(0.08f);
    }

    public override void _ExitTree()
    {
        if (_display != null)
        {
            _display.MouseEntered -= OnHovered;
            _display.MouseExited -= OnUnhovered;

            NHoverTipSet.Remove(_display);
        }

        ForgetTip();
        
        _lastTexturePath = null;
        Player = null;
        Relic = null;

        _display = null;
        _overlay = null;
        _label = null;
    }
}