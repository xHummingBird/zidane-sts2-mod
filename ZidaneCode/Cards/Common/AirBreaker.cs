using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Common;

public class AirBreaker() : ZidaneCard(
    2,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    private const string VfxScene =
        "res://Zidane/scenes/vfx.tscn";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11m, ValueProp.Move)
    ];

    // =============================================================
    // STEAL CONDITION
    // =============================================================

    private bool HasStolenThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry =>
                entry.HappenedThisTurn(CombatState) &&
                entry.CardPlay.Card.Owner == Owner &&
                entry.CardPlay.Card is IStealCard);


    protected override bool ShouldGlowGoldInternal =>
        HasStolenThisTurn;
    
    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card != this)
            return false;

        if (!HasStolenThisTurn)
            return false;

        modifiedCost = 0m;
        return true;
    }

    // =============================================================
    // TIMING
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
        var creature = Owner.Creature;
        var target = play.Target;

        if (target == null)
            return;

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (Owner.Character is Character.Zidane zidane)
            {
                bool isTrance =
                    creature.HasPower<TrancePower>();

                float distance =
                    isTrance ? 350f : 250f;

                int retreatTime =
                    isTrance ? 650 : 800;

                var timer = Stopwatch.StartNew();

                // =================================================
                // 0MS: PHRASE + DASH
                // =================================================

                AudioHelper.PlayRandomPhrase();

                Task dash = zidane.DashTo(
                    creature,
                    target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: isTrance ? "dash" : "air");

                // =================================================
                // 200MS: AIR ANIMATION + FIRST SWING
                // =================================================

                await WaitUntil(timer, 200);
                await dash;

                if (isTrance)
                {
                    zidane.PlayAnimation(
                        creature,
                        "air");
                }

                zidane.PlaySwingSfx(creature);

                // =================================================
                // 250MS: FAKE HIT
                // =================================================

                await WaitUntil(timer, 250);

                if (!isTrance)
                {
                    zidane.PlayVfxOnTarget(
                        target,
                        VfxScene,
                        "hit_trance");
                }

                await CreatureCmd.TriggerAnim(
                    target,
                    "Hit",
                    0f);

                // =================================================
                // 400MS: SECOND SWING
                // =================================================
                if (isTrance)
                {
                    await WaitUntil(timer, 400);

                    zidane.PlaySwingSfx(creature);

                    // =================================================
                    // 450MS: REAL HIT
                    // =================================================

                    await WaitUntil(timer, 450);

                    zidane.PlayVfxOnTarget(
                        target,
                        VfxScene,
                        "hit_trance");
                }

                else
                {
                    await WaitUntil(timer, 567);

                    zidane.PlaySwingSfx(creature);

                    // =================================================
                    // 450MS: REAL HIT
                    // =================================================

                    await WaitUntil(timer, 617);

                    zidane.PlayVfxOnTarget(
                        target,
                        VfxScene,
                        "hit_trance");
                }

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .FromCard(this, play)
                    .Targeting(target)
                    .WithNoAttackerAnim()
                    .WithHitVfxNode(_ => null)
                    .Execute(choiceContext);
                

                // =================================================
                // RETREAT
                // NORMAL: 800MS
                // TRANCE: 650MS
                // =================================================

                await WaitUntil(
                    timer,
                    retreatTime);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);
            }
            else
            {
                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .FromCard(this, play)
                    .Targeting(target)
                    .Execute(choiceContext);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}