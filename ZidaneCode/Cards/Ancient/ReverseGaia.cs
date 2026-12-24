using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Ancient;

public class ReverseGaia()
    : ZidaneCard(
        0,
        CardType.Attack,
        CardRarity.Ancient,
        TargetType.AnyEnemy),
        IDyneCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Retain
    ];

    
    // =============================================================
    // CONFIGURATION
    // =============================================================

    private const string SwingSfx =
        "res://Zidane/sfx/imported/swing_2.wav";

    private const string FinalSwingSfx =
        "res://Zidane/sfx/imported/swift_attack_swing.wav";

    private const string VfxScene =
        "res://Zidane/scenes/vfx.tscn";

    // =============================================================
    // THIEF SKILL COUNT
    // =============================================================

    private static int GetThiefSkillCount(CardModel card)
    {
        if (card.Owner == null)
            return 0;

        return CombatManager.Instance.History.CardPlaysFinished.Count(
            entry =>
                entry.CardPlay.Card.Owner == card.Owner &&
                entry.CardPlay.Card is IThieveryCard);
    }

    // =============================================================
    // DYNAMIC DAMAGE
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(20m),
        new ExtraDamageVar(2m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
                static (CardModel card, Creature? target) =>
                    GetThiefSkillCount(card))
    ];

    // =============================================================
    // TIMING HELPER
    // =============================================================

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner.Creature;
        var target = play.Target;

        if (target == null)
            return;
        CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
        if (Owner.Character is Character.Zidane zidane)
        {
            // =====================================================
            // INITIAL DISAPPEAR
            // =====================================================

            AudioHelper.PlayVoice(
                "reverse_gaia_before.wav");

            zidane.PlayAnimation(
                ownerCreature,
                "disappear");

            var initialTimer = Stopwatch.StartNew();

            // =====================================================
            // FIRST MOVEMENT - 500MS
            // =====================================================

            await WaitUntil(initialTimer, 500);

            zidane.DashTo(ownerCreature, target, durationSeconds: 0.1f, distance: 310f, overrideAnim: null);

            // =====================================================
            // INITIAL SWING - 550MS
            // =====================================================

            await WaitUntil(initialTimer, 550);

            SfxCmd.Play(SwingSfx, 0.6f);

            // =====================================================
            // GAIA ANIMATION - 600MS
            // =====================================================

            await WaitUntil(initialTimer, 600);

            zidane.PlayAnimation(ownerCreature, "gaia");
            await FakeHit(zidane, ownerCreature, target);
            // All following timings are relative to Gaia.
            var timer = Stopwatch.StartNew();

            // =====================================================
            // FIRST FAKE HIT
            // =====================================================

            await WaitUntil(timer, 350);

            SfxCmd.Play(
                SwingSfx,
                0.6f);

            await WaitUntil(timer, 400);

            await FakeHit(zidane, ownerCreature, target);

            // =====================================================
            // SECOND FAKE HIT
            // =====================================================

            await WaitUntil(timer, 750);

            SfxCmd.Play(
                SwingSfx,
                0.6f);

            await WaitUntil(timer, 800);

            await FakeHit(
                zidane,
                ownerCreature,
                target);

            // =====================================================
            // THIRD FAKE HIT
            // =====================================================

            await WaitUntil(timer, 950);

            SfxCmd.Play(
                SwingSfx,
                0.6f);

            await WaitUntil(timer, 1000);

            await FakeHit(
                zidane,
                ownerCreature,
                target);

            // =====================================================
            // FOURTH FAKE HIT
            // =====================================================

            await WaitUntil(timer, 1150);

            SfxCmd.Play(
                SwingSfx,
                0.6f);

            await WaitUntil(timer, 1200);

            await FakeHit(
                zidane,
                ownerCreature,
                target);

            // =====================================================
            // REVERSE GAIA ANIMATION
            // =====================================================

            AudioHelper.PlayVoice(
                "reverse_gaia_after.wav");

            // =====================================================
            // FINAL SWING - 1650MS
            // =====================================================

            await WaitUntil(timer, 1650);

            SfxCmd.Play(
                FinalSwingSfx,
                0.7f);

            // =====================================================
            // SECOND DISAPPEAR - 1680MS
            // =====================================================

            await WaitUntil(timer, 1680);

            var node =
                NCombatRoom.Instance?
                    .GetCreatureNode(ownerCreature);

            var targetNode =
                NCombatRoom.Instance?
                    .GetCreatureNode(target);

            if (node != null && targetNode != null)
            {
                // Move to the opposite side of the enemy.
                bool currentlyLeft =
                    node.Position.X < targetNode.Position.X;

                Vector2 oppositeDirection =
                    currentlyLeft
                        ? Vector2.Right
                        : Vector2.Left;

                Vector2 destination =
                    targetNode.Position +
                    oppositeDirection * 300f;

                // Move in 10ms without awaiting.
                var tween = node.CreateTween();

                tween.TweenProperty(
                        node,
                        "position",
                        destination,
                        0.01f)
                    .SetTrans(Tween.TransitionType.Linear);
            }

            // =====================================================
            // REAL HIT - 1700MS
            // =====================================================

            await WaitUntil(timer, 1700);

            await DamageCmd.Attack(DynamicVars.CalculatedDamage)
                .FromCard(this, play)
                .Targeting(target)
                .WithNoAttackerAnim()
                .Execute(choiceContext);

            // =====================================================
            // RETREAT - 2200MS
            // =====================================================

            await WaitUntil(timer, 2200);

            await zidane.Retreat(
                ownerCreature,
                duration: 0.2f);

            // Landing animation.
            await Task.Delay(50);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.CalculatedDamage)
                .FromCard(this, play)
                .Targeting(target)
                .Execute(choiceContext);
        }
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
        // =========================================================
        // REMOVE TRANCE
        // =========================================================

        if (Owner.Creature.HasPower<TrancePower>())
        {
            await PowerCmd.Remove<TrancePower>(
                Owner.Creature);

            TranceManager.Reset(Owner);
        }
    }

    // =============================================================
    // FAKE HIT
    // =============================================================

    private static async Task FakeHit(
        Character.Zidane zidane,
        Creature attacker,
        Creature target)
    {
        zidane.PlayVfxOnTarget(
            target,
            VfxScene,
            "hit_trance");

        await CreatureCmd.TriggerAnim(
            target,
            "Hit",
            0f);
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(4m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}