using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Zidane.ZidaneCode.Extensions;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Character;

public class Zidane : PlaceholderCharacterModel
{
    public const string CharacterId = "Zidane";

    public static readonly Color Color = new("ffffff");
    private Vector2? _originalPosition;

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 67;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<StrikeIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>(),
        ModelDb.Card<DefendIronclad>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<BurningBlood>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<ZidaneCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<ZidaneRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<ZidanePotionPool>();

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    private const string CustomVisualScenePath = "res://Zidane/scenes/zidane.tscn";
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
    
    public override NCreatureVisuals? CreateCustomVisuals()
    {
        return NodeFactory<NCreatureVisuals>.CreateFromScene(CustomVisualScenePath);
    }
    
    private string GetIdleAnimation(Creature creature)
    {
        var mode = creature.IsTrance() ? "trance" : "normal";

        return $"idle_{mode}";
    }
    
    public (float total, float[] impacts) PlayAnimation(Creature creature, string trigger)
    {
        if (creature == null || string.IsNullOrEmpty(trigger))
            return (0f, Array.Empty<float>());

        var node = NCombatRoom.Instance?.GetCreatureNode(creature);
        if (node?.Visuals == null)
            return (0f, Array.Empty<float>());

        var animPlayer = node.Visuals.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
        if (animPlayer == null)
            return (0f, Array.Empty<float>());

        var t = trigger.ToLowerInvariant();
        var mode = creature.IsTrance() ? "trance" : "normal";

        string godotTrigger = t switch
        {

            "attack" => $"attack_{mode}",

            "block" => $"block_{mode}",
            
            "hit" => $"hit_{mode}",

            "dash" => $"dash_{mode}",

            ("idle") or ("idle_loop") => $"idle_{mode}",

            "dead" or "die" => "dead",

            "cast" => $"cast_{mode}",
            
            "retreat " => $"retreat_{mode}",

            _ => trigger
        };

        if (!animPlayer.HasAnimation(godotTrigger))
            return (0f, Array.Empty<float>());

        bool shouldRestartIfAlreadyPlaying =
            t == "attack" || t == "cast";


        if (shouldRestartIfAlreadyPlaying && animPlayer.CurrentAnimation == godotTrigger)
        {
            animPlayer.Seek(0, true);
        }

        else
        {
            animPlayer.Play(godotTrigger);
        }

        var anim = animPlayer.GetAnimation(godotTrigger);
        float totalLength = (float)anim.Length;

        if (godotTrigger is not ("die" or "dead"))
        {
            string nextIdle = GetIdleAnimation(creature);
            animPlayer.Queue(nextIdle);
        }

        return (totalLength, Array.Empty<float>());
    }
    
    public void RefreshIdle(Creature creature)
    {
	    var node = NCombatRoom.Instance?.GetCreatureNode(creature);
	    var animPlayer = node?.Visuals?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");

	    if (animPlayer == null)
		    return;

	    string idle = GetIdleAnimation(creature);

	    if (animPlayer.CurrentAnimation != idle)
		    animPlayer.Play(idle);
    }
    
    public void DoScreenShake(ShakeStrength strength = ShakeStrength.Medium,
		ShakeDuration duration = ShakeDuration.Short)
	{
		NGame.Instance?.ScreenShake(strength, duration);
	}

	public Node2D PlayVfxOnTarget(Creature target, string path, string animName)
	{
		var targetNode = NCombatRoom.Instance?.GetCreatureNode(target);
		if (targetNode?.Visuals == null)
			return null;

		var scene = GD.Load<PackedScene>(path);
		var vfx = scene.Instantiate<Node2D>();

		targetNode.Visuals.AddChild(vfx);
		vfx.Position = Vector2.Zero;

		var animPlayer = vfx.GetNode<AnimationPlayer>("AnimationPlayer");

		if (animPlayer.HasAnimation(animName))
			animPlayer.Play(animName);

		return vfx;
	}



	private string ResolveDashAnimation(Creature creature)
	{
		return creature.IsTrance() ? "dash_trance" : "dash_normal";
	}
	
	public async Task DashTo(
		Creature player,
		Creature target,
		float durationSeconds = 0.3f,
		float distance = 200f,
		bool dashBehind = false,
		string? overrideAnim = null)
	{
		var node = NCombatRoom.Instance?.GetCreatureNode(player);
		var targetNode = NCombatRoom.Instance?.GetCreatureNode(target);
		if (node == null || targetNode == null) return;

		if (!_originalPosition.HasValue)
			_originalPosition = node.GlobalPosition;

		string anim = overrideAnim ?? ResolveDashAnimation(player);
		PlayAnimation(player, anim);
		
		bool playerIsLeftOfTarget = node.GlobalPosition.X < targetNode.GlobalPosition.X;
		
		Vector2 offsetDir = playerIsLeftOfTarget ? Vector2.Left : Vector2.Right;
		
		if (dashBehind)
			offsetDir = -offsetDir;

		Vector2 targetPos = targetNode.GlobalPosition + offsetDir * distance;

		var tween = node.CreateTween();
		tween.TweenProperty(node, "global_position", targetPos, durationSeconds)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);

		await node.ToSignal(tween, Tween.SignalName.Finished);
	}

	


	public async Task DashPast(
		Creature player,
		Creature target,
		string attackAnim = null,
		float durationSeconds = 0.3f,
		float behindDistance = 200f,
		float overshoot = 0f)
	{
		var node = NCombatRoom.Instance?.GetCreatureNode(player);
		var targetNode = NCombatRoom.Instance?.GetCreatureNode(target);
		if (node == null || targetNode == null) return;

		if (!_originalPosition.HasValue)
			_originalPosition = node.GlobalPosition;

		Vector2 frontDir = (player.Side == CombatSide.Player) ? Vector2.Left : Vector2.Right;
		Vector2 behindDir = -frontDir;

		Vector2 endPos = targetNode.GlobalPosition + behindDir * (behindDistance + overshoot);

		PlayAnimation(player, attackAnim);

		var tween = node.CreateTween();
		tween.TweenProperty(node, "global_position", endPos, durationSeconds)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.Out);

		await node.ToSignal(tween, Tween.SignalName.Finished);
	}


	public async Task Retreat(Creature player)
	{
		var node = NCombatRoom.Instance?.GetCreatureNode(player);
		if (node == null || !_originalPosition.HasValue) return;

		PlayAnimation(player, "retreat");

		var tween = node.CreateTween();
		tween.TweenProperty(node, "global_position", _originalPosition.Value, 0.3f)
			.SetTrans(Tween.TransitionType.Quad)
			.SetEase(Tween.EaseType.InOut);

		await node.ToSignal(tween, Tween.SignalName.Finished);

		_originalPosition = null;

		var visuals = node.Visuals.GetNodeOrNull<Node2D>("Visuals");
		if (visuals != null)
			visuals.Position = Vector2.Zero;

		PlayAnimation(player, "idle");
	}

	[HarmonyPatch(typeof(NCreature), nameof(NCreature.SetAnimationTrigger))]
	public static class NCreatureSetTriggerPatch
	{
		[HarmonyPrefix]
		public static bool Prefix(NCreature __instance, string trigger)
		{
			if (__instance.Entity?.Player?.Character is Zidane character)
			{
				character.PlayAnimation(__instance.Entity, trigger);
				return false;
			}

			return true;
		}
	}

	[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
	public static class StartDeathAnimPatch
	{
		[HarmonyPostfix]
		public static void Postfix(NCreature __instance, ref float __result)
		{
			if (__instance.Entity?.Player?.Character is Zidane character)
			{
				AudioHelper.PlayRandomGameover();
				character.PlayAnimation(__instance.Entity, "die");

				var animPlayer = __instance.Visuals.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
				__result = animPlayer?.GetAnimation("die")?.Length ?? 1.5f;
			}
		}
	}

	[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatVictory))]
	public static class ZidaneVictoryAnimationPatch
	{
		[HarmonyPostfix]
		public static void Postfix(IRunState runState, CombatState? combatState)
		{

			var creatures = combatState?.Creatures?.Where(c => c.IsPlayer);

			if (creatures == null)
				return;

			foreach (var creature in creatures)
			{
				if (creature.Player?.Character is not Zidane)
					continue;

				var node = NCombatRoom.Instance?.GetCreatureNode(creature);
				var animPlayer = node?.Visuals?.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");

				TranceManager.SetTrance(creature.Player, 0);

				if (animPlayer == null)
					continue;

				if (animPlayer.HasAnimation("victory_before"))
				{
					AudioHelper.PlayRandomVictory();
					animPlayer.Play("victory_before");

					if (animPlayer.HasAnimation("victory"))
						animPlayer.Queue("victory");
				}
			}
		}

		[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageReceived))]
		public static class ZidaneDamageAnimationPatch
		{
			[HarmonyPostfix]
			public static void Postfix(Creature target, DamageResult result, ValueProp props, Creature? dealer)
			{
				if (target.Player?.Character is not Zidane character)
					return;
				
				if (dealer == null || dealer.Side != CombatSide.Enemy)
					return;
				
				if (props.HasFlag(ValueProp.SkipHurtAnim) || props.HasFlag(ValueProp.Unpowered))
					return;

				if (result.WasFullyBlocked && result.BlockedDamage > 0)
				{
					character.PlayAnimation(target, "block");
				}
				
				else if (result.UnblockedDamage > 0 && !target.IsDead)
				{
					character.PlayAnimation(target, "hit");
					if (target.CurrentHp < 20)
					{
						AudioHelper.PlayRandomDamagedCritical();
					}
					else if (result.UnblockedDamage < 10)
					{
						AudioHelper.PlayRandomDamaged();
					}
					else
					{
						AudioHelper.PlayRandomDamagedHigh();
					}
				}
			}
		}
	}
}