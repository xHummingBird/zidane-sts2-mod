using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Basic;
using Zidane.ZidaneCode.Powers;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Character;

public class Zidane : PlaceholderCharacterModel
{
    public const string CharacterId = "Zidane";

    public static readonly Color Color = new("ffffff");

    private Vector2? _originalPosition;

    public override Color NameColor => Color;

    public override CharacterGender Gender =>
        CharacterGender.Neutral;

    public override int StartingHp => 77;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeZidane>(),
        ModelDb.Card<StrikeZidane>(),
        ModelDb.Card<StrikeZidane>(),
        ModelDb.Card<StrikeZidane>(),
        ModelDb.Card<StrikeZidane>(),
        ModelDb.Card<SwiftAttack>(),
        ModelDb.Card<Steal>(),
        ModelDb.Card<Flee>(),
        ModelDb.Card<DefendZidane>(),
        ModelDb.Card<DefendZidane>(),
        ModelDb.Card<DefendZidane>(),
        ModelDb.Card<DefendZidane>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<MageMasher>()
    ];

    public override CardPoolModel CardPool =>
        ModelDb.CardPool<ZidaneCardPool>();

    public override RelicPoolModel RelicPool =>
        ModelDb.RelicPool<ZidaneRelicPool>();

    public override PotionPoolModel PotionPool =>
        ModelDb.PotionPool<ZidanePotionPool>();

    // =============================================================
    // CHARACTER UI
    // =============================================================

    public override Control CustomIcon
    {
        get
        {
            var icon =
                NodeFactory<Control>.CreateFromResource(
                    CustomIconTexturePath);

            icon.SetAnchorsAndOffsetsPreset(
                Control.LayoutPreset.FullRect);

            return icon;
        }
    }

    public override CustomEnergyCounter? CustomEnergyCounter =>
        new(
            EnergyCounterPaths,
            new Color(0.2f, 0.2f, 0.2f),
            new Color(1f, 1f, 1f));

    private string EnergyCounterPaths(int i)
    {
        return i switch
        {
            1 => "charui/big_energy.png".ImagePath(),
            _ => "charui/blank.png".ImagePath()
        };
    }

    public override string CustomIconTexturePath =>
        "character_icon_zidane.png".CharacterUiPath();

    public override string CustomCharacterSelectIconPath =>
        "char_select_zidane.png".CharacterUiPath();

    public override string CustomCharacterSelectLockedIconPath =>
        "char_select_char_name_locked.png".CharacterUiPath();

    public override string CustomCharacterSelectBg =>
        "res://Zidane/images/charui/char_selection_bg_zidane.tscn";

    public override string CustomMapMarkerPath =>
        "map_marker_zidane.png".CharacterUiPath();
    
    public override string CustomRestSiteAnimPath =>
        "res://Zidane/scenes/zidane_rest_site.tscn";
    public override string CustomMerchantAnimPath =>
        "res://Zidane/scenes/zidane_merchant.tscn";
    
    public override string? CustomArmPointingTexturePath => "hand_zidane_point.png".CharacterUiPath();
    public override string? CustomArmRockTexturePath => "hand_zidane_rock.png".CharacterUiPath();
    public override string? CustomArmPaperTexturePath => "hand_zidane_paper.png".CharacterUiPath();
    public override string? CustomArmScissorsTexturePath => "hand_zidane_scissor.png".CharacterUiPath();

    public override string CharacterSelectSfx =>
        ZidaneConfig.Voice switch
        {
            VoiceLanguage.Japanese =>
                "res://Zidane/sounds/jp/run_start.wav",

            _ =>
                "res://Zidane/sounds/eng/run_start.wav"
        };

    private const string CustomVisualScenePath =
        "res://Zidane/scenes/zidane.tscn";

    public override NCreatureVisuals? CreateCustomVisuals()
    {
        ZidaneAssets.EnsurePreloaded();
        
        return NodeFactory<NCreatureVisuals>.CreateFromScene(
            CustomVisualScenePath);
    }

    // =============================================================
    // TRANCE ANIMATION
    // =============================================================

    private string GetAnimationMode(Creature creature)
    {
        return creature.IsTrance()
            ? "trance"
            : "normal";
    }

    private string GetIdleAnimation(Creature creature)
    {
        return $"idle_{GetAnimationMode(creature)}";
    }

    private string ResolveAnimation(
        Creature creature,
        string trigger)
    {
        string mode = GetAnimationMode(creature);

        string normalized =
            trigger.Trim().ToLowerInvariant();

        // These animations are shared between both forms.
        if (normalized is
            "die" or
            "dead")
        {
            return "die";
        }

        if (normalized is
            "victory" or
            "victory_before")
        {
            return normalized;
        }

        // Already explicitly specified.
        if (normalized.EndsWith("_normal") ||
            normalized.EndsWith("_trance"))
        {
            return normalized;
        }

        return normalized switch
        {
            "attack" => $"attack_{mode}",

            "block" => $"block_{mode}",

            "hit" or "hurt" => $"hit_{mode}",

            "dash" => $"dash_{mode}",

            "retreat" => $"retreat_{mode}",

            "idle" or "idle_loop" => $"idle_{mode}",

            "cast" => $"cast_{mode}",

            _ => $"{normalized}_{mode}"
        };
    }

    // =============================================================
    // ANIMATION
    // =============================================================

    public (
        float total,
        float[] impacts
    ) PlayAnimation(
        Creature creature,
        string trigger)
    {
        if (creature == null ||
            string.IsNullOrWhiteSpace(trigger))
        {
            return (
                0f,
                Array.Empty<float>());
        }

        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        if (node?.Visuals == null)
        {
            return (
                0f,
                Array.Empty<float>());
        }

        var animPlayer =
            node.Visuals.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer == null)
        {
            return (
                0f,
                Array.Empty<float>());
        }

        string godotTrigger =
            ResolveAnimation(
                creature,
                trigger);

        if (!animPlayer.HasAnimation(godotTrigger))
        {
            return (
                0f,
                Array.Empty<float>());
        }

        var animation =
            animPlayer.GetAnimation(godotTrigger);

        // Zidane has no Haste speed modifier.
        animPlayer.SpeedScale = 1f;

        bool restart =
            godotTrigger.StartsWith("attack_") ||
            godotTrigger.StartsWith("cast_");

        if (restart &&
            animPlayer.CurrentAnimation == godotTrigger)
        {
            animPlayer.Seek(0, true);
        }
        else
        {
            animPlayer.Play(godotTrigger);
        }

        // Queue the appropriate idle animation.
        if (godotTrigger != "die" &&
            godotTrigger != "victory" &&
            godotTrigger != "victory_before" &&
            !godotTrigger.StartsWith("idle_"))
        {
            string idle =
                GetIdleAnimation(creature);

            if (animPlayer.HasAnimation(idle))
            {
                animPlayer.Queue(idle);
            }
        }

        return (
            (float)animation.Length,
            Array.Empty<float>());
    }

    // =============================================================
    // REFRESH IDLE
    // =============================================================

    public void RefreshIdle(Creature creature)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        var animPlayer =
            node?
                .Visuals?
                .GetNodeOrNull<AnimationPlayer>(
                    "AnimationPlayer");

        if (animPlayer == null)
            return;

        string idle =
            GetIdleAnimation(creature);

        if (!animPlayer.HasAnimation(idle))
            return;

        if (animPlayer.CurrentAnimation != idle)
        {
            animPlayer.SpeedScale = 1f;
            animPlayer.Play(idle);
        }
    }

    // =============================================================
    // DASH TO
    // =============================================================

    public async Task DashTo(
        Creature player,
        Creature target,
        float durationSeconds = 0.3f,
        float distance = 200f,
        bool dashBehind = false,
        string? overrideAnim = "dash")
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (node == null ||
            targetNode == null)
        {
            return;
        }

        if (!_originalPosition.HasValue)
        {
            _originalPosition = node.Position;
        }

        if (!string.IsNullOrEmpty(overrideAnim))
        {
            PlayAnimation(
                player,
                overrideAnim);
        }

        bool playerIsLeftOfTarget =
            node.Position.X <
            targetNode.Position.X;

        Vector2 offsetDirection =
            playerIsLeftOfTarget
                ? Vector2.Left
                : Vector2.Right;

        if (dashBehind)
        {
            offsetDirection = -offsetDirection;
        }

        Vector2 targetPosition =
            targetNode.Position +
            offsetDirection * distance;

        if (durationSeconds <= 0f)
        {
            node.Position = targetPosition;
            return;
        }

        var tween = node.CreateTween();

        tween.TweenProperty(
                node,
                "position",
                targetPosition,
                durationSeconds)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await node.ToSignal(
            tween,
            Tween.SignalName.Finished);
    }

    // =============================================================
    // DASH PAST
    // =============================================================

    public async Task DashPast(
        Creature player,
        Creature target,
        string? attackAnim = null,
        float durationSeconds = 0.3f,
        float behindDistance = 200f,
        float overshoot = 0f)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (node == null ||
            targetNode == null)
        {
            return;
        }

        if (!_originalPosition.HasValue)
        {
            _originalPosition = node.Position;
        }

        Vector2 frontDirection =
            player.Side == CombatSide.Player
                ? Vector2.Left
                : Vector2.Right;

        Vector2 behindDirection =
            -frontDirection;

        Vector2 endPosition =
            targetNode.Position +
            behindDirection *
            (behindDistance + overshoot);

        if (!string.IsNullOrEmpty(attackAnim))
        {
            PlayAnimation(
                player,
                attackAnim);
        }

        if (durationSeconds <= 0f)
        {
            node.Position = endPosition;
            return;
        }

        var tween = node.CreateTween();

        tween.TweenProperty(
                node,
                "position",
                endPosition,
                durationSeconds)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await node.ToSignal(
            tween,
            Tween.SignalName.Finished);
    }

    // =============================================================
    // RETREAT
    // =============================================================

    public async Task Retreat(
        Creature player,
        string? animation = "retreat",
        bool goIdle = true,
        float duration = 0.3f)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        if (node == null ||
            !_originalPosition.HasValue)
        {
            return;
        }

        if (!string.IsNullOrEmpty(animation))
        {
            PlayAnimation(
                player,
                animation);
        }

        if (duration <= 0f)
        {
            node.Position =
                _originalPosition.Value;
        }
        else
        {
            var tween = node.CreateTween();

            tween.TweenProperty(
                    node,
                    "position",
                    _originalPosition.Value,
                    duration)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.InOut);

            await node.ToSignal(
                tween,
                Tween.SignalName.Finished);
        }

        _originalPosition = null;

        if (node.Visuals != null)
        {
            node.Visuals.Position =
                Vector2.Zero;
        }

        if (goIdle)
        {
            PlayAnimation(
                player,
                "idle");
        }
    }

    // =============================================================
    // ORIGINAL POSITION MANAGEMENT
    // =============================================================

    public void RememberCombatPosition(
        Creature creature)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        if (node == null)
            return;

        if (!_originalPosition.HasValue)
        {
            _originalPosition = node.Position;
        }
    }

    public void ForgetCombatPosition()
    {
        _originalPosition = null;
    }

    public Vector2? GetOriginalCombatPosition()
    {
        return _originalPosition;
    }

    // =============================================================
    // SCREEN SHAKE
    // =============================================================

    public void DoScreenShake(
        ShakeStrength strength =
            ShakeStrength.Medium,
        ShakeDuration duration =
            ShakeDuration.Short)
    {
        NGame.Instance?.ScreenShake(
            strength,
            duration);
    }

    // =============================================================
    // VFX
    // =============================================================

    public Node2D? PlayVfxOnTarget(
        Creature target,
        string path,
        string animName)
    {
        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (targetNode?.Visuals == null)
            return null;

        var scene =
            GD.Load<PackedScene>(path);

        if (scene == null)
            return null;

        var vfx =
            scene.Instantiate<Node2D>();

        targetNode.Visuals.AddChild(vfx);

        vfx.Position = Vector2.Zero;

        var animPlayer =
            vfx.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer != null &&
            animPlayer.HasAnimation(animName))
        {
            animPlayer.Play(animName);
        }

        return vfx;
    }

    // =============================================================
    // AUTOMATIC ANIMATION TRIGGERS
    // =============================================================

    [HarmonyPatch(
        typeof(NCreature),
        nameof(NCreature.SetAnimationTrigger))]
    public static class NCreatureSetTriggerPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(
            NCreature __instance,
            string trigger)
        {
            if (__instance.Entity?
                    .Player?
                    .Character
                is Zidane character)
            {
                character.PlayAnimation(
                    __instance.Entity,
                    trigger);

                return false;
            }

            return true;
        }
    }

    // =============================================================
    // DEATH ANIMATION
    // =============================================================

    [HarmonyPatch(
        typeof(NCreature),
        nameof(NCreature.StartDeathAnim))]
    public static class ZidaneStartDeathAnimPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            NCreature __instance,
            ref float __result)
        {
            if (__instance.Entity?
                    .Player?
                    .Character
                is not Zidane character)
            {
                return;
            }

            AudioHelper.PlayRandomGameover();

            BattleTheme.Stop();

            var animation =
                character.PlayAnimation(
                    __instance.Entity,
                    "die");

            __result =
                animation.total > 0f
                    ? animation.total
                    : 1.5f;
        }
    }

    // =============================================================
    // GAME OVER MUSIC
    // =============================================================

    [HarmonyPatch(
        typeof(NAudioManager),
        nameof(NAudioManager.PlayMusic))]
    public static class ZidaneGameOverMusicPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(string music)
        {
            if (music != "event:/temp/sfx/game_over")
                return true;

            if (RunManager.Instance == null)
                return true;

            var runState =
                RunManager.Instance.DebugOnlyGetState();

            if (runState == null)
                return true;

            var localPlayer =
                LocalContext.GetMe(runState);

            if (localPlayer?.Character is not Zidane)
                return true;

            BattleTheme.PlayGameOverTheme();

            return false;
        }
    }

    // =============================================================
    // VICTORY ANIMATION
    // =============================================================

    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.AfterCombatVictory))]
    public static class ZidaneVictoryAnimationPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            IRunState runState,
            CombatState? combatState)
        {
            var creatures =
                combatState?
                    .Creatures?
                    .Where(creature =>
                        creature.IsPlayer);

            if (creatures == null)
                return;

            foreach (var creature in creatures)
            {
                if (creature.Player?.Character
                    is not Zidane)
                {
                    continue;
                }

                TranceManager.SetTrance(
                    creature.Player,
                    0);

                var node =
                    NCombatRoom.Instance?
                        .GetCreatureNode(creature);

                var animPlayer =
                    node?
                        .Visuals?
                        .GetNodeOrNull<AnimationPlayer>(
                            "AnimationPlayer");

                if (animPlayer == null)
                    continue;

                animPlayer.SpeedScale = 1f;

                AudioHelper.PlayRandomVictory();

                if (animPlayer.HasAnimation(
                    "victory_before"))
                {
                    animPlayer.Play(
                        "victory_before");

                    if (animPlayer.HasAnimation(
                        "victory"))
                    {
                        animPlayer.Queue(
                            "victory");
                    }
                }
                else if (animPlayer.HasAnimation(
                    "victory"))
                {
                    animPlayer.Play(
                        "victory");
                }
            }
        }
    }
    
    public void PlayHitVfx(Creature attacker, Creature target)
    {
        PlayVfxOnTarget(
            target,
            "res://Zidane/scenes/vfx.tscn",
            attacker.IsTrance() ? "hit_trance" : "hit_normal");
    }

    public void PlaySwingSfx(Creature creature)
    {
        SfxCmd.Play(
            creature.HasPower<TrancePower>()
                ? "res://Zidane/sfx/imported/swift_attack_swing.wav"
                : "res://Zidane/sfx/imported/swing_1.wav",
            0.6f);
    }

    // =============================================================
    // DAMAGE ANIMATION
    // =============================================================

    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.AfterDamageReceived))]
    public static class ZidaneDamageAnimationPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            Creature target,
            DamageResult result,
            ValueProp props,
            Creature? dealer)
        {
            if (target.Player?.Character
                is not Zidane character)
            {
                return;
            }

            if (dealer == null ||
                dealer.Side != CombatSide.Enemy)
            {
                return;
            }

            if (props.HasFlag(
                    ValueProp.SkipHurtAnim) ||
                props.HasFlag(
                    ValueProp.Unpowered))
            {
                return;
            }

            if (result.WasFullyBlocked &&
                result.BlockedDamage > 0)
            {
                character.PlayAnimation(
                    target,
                    "block");

                return;
            }

            if (result.UnblockedDamage <= 0 ||
                target.IsDead)
            {
                return;
            }

            character.PlayAnimation(
                target,
                "hit");

            if (target.CurrentHp < 20)
            {
                AudioHelper
                    .PlayRandomDamagedCritical();
            }
            else if (result.UnblockedDamage < 10)
            {
                AudioHelper
                    .PlayRandomDamaged();
            }
            else
            {
                AudioHelper
                    .PlayRandomDamagedHigh();
            }
        }
    }
}