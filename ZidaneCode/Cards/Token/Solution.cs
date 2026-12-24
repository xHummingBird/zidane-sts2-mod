using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Token;

public class Solution() : ZidaneCard(
    0,
    CardType.Attack,
    CardRarity.Token,
    TargetType.AnyEnemy),
    IDyneCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(25m, ValueProp.Move)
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
        var target = play.Target;

        if (target == null)
            return;

        var ownerCreature = Owner?.Creature;

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (ownerCreature != null &&
                Owner?.Character is Character.Zidane zidane)
            {
                var timer = Stopwatch.StartNew();

                // =================================================
                // 0MS: CAST
                // =================================================

                AudioHelper.PlayRandomPhrase();

                zidane.PlayAnimation(
                    ownerCreature,
                    "cast");

                SfxCmd.Play(
                    "res://Zidane/sfx/magic_cast.mp3",
                    1.1f);

                // =================================================
                // 0MS: SOLUTION ANIMATION
                // =================================================

                zidane.PlayVfxOnTarget(
                    target,
                    "res://Zidane/scenes/vfx.tscn",
                    "solution");

                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_charge.wav");

                // =================================================
                // 400MS: FIRST IMPACT SFX
                // =================================================

                await WaitUntil(timer, 400);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_impact (2).wav",
                    1.2f);

                // =================================================
                // 600MS: SECOND IMPACT + FAKE HIT
                // =================================================

                await WaitUntil(timer, 600);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_impact (2).wav",
                    1.2f);

                await CreatureCmd.TriggerAnim(
                    target,
                    "Hit",
                    0f);

                // =================================================
                // 800MS: THIRD IMPACT + FAKE HIT
                // =================================================

                await WaitUntil(timer, 800);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_impact (2).wav",
                    1.2f);

                await CreatureCmd.TriggerAnim(
                    target,
                    "Hit",
                    0f);

                // =================================================
                // 1000MS: FOURTH IMPACT + FAKE HIT
                // =================================================

                await WaitUntil(timer, 1000);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_impact (2).wav",
                    1.2f);

                await CreatureCmd.TriggerAnim(
                    target,
                    "Hit",
                    0f);

                // =================================================
                // 1200MS: FIFTH IMPACT + FAKE HIT
                // =================================================

                await WaitUntil(timer, 1200);

                SfxCmd.Play(
                    "res://Zidane/sfx/from_killia/fire_impact (2).wav",
                    1.2f);

                await CreatureCmd.TriggerAnim(
                    target,
                    "Hit",
                    0f);

                // =================================================
                // 1400MS: REAL HIT
                // =================================================

                await WaitUntil(timer, 1400);

                await DealSolutionDamage(
                    choiceContext,
                    play,
                    target);

                await Task.Delay(100);
            }
            else
            {
                await DealSolutionDamage(
                    choiceContext,
                    play,
                    target);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    // =============================================================
    // DAMAGE
    // =============================================================

    private async Task DealSolutionDamage(
        PlayerChoiceContext choiceContext,
        CardPlay play,
        Creature target)
    {
        decimal damage =
            DynamicVars.Damage.BaseValue;

        // 50% more damage if the enemy has Block.
        if (target.Block > 0)
            damage *= 1.5m;

        await DamageCmd.Attack(damage)
            .WithValueProp(ValueProp.Move)
            .FromCard(this, play)
            .Targeting(target)
            .WithNoAttackerAnim()
            .BeforeDamage(async () =>
            {
                SfxCmd.Play(
                    "event:/sfx/characters/attack_fire");

                var vfx =
                    NGroundFireVfx.Create(target);

                if (vfx != null &&
                    NCombatRoom.Instance != null)
                {
                    NCombatRoom.Instance
                        .CombatVfxContainer
                        .AddChildSafely(vfx);
                }

                await Task.CompletedTask;
            })
            .Execute(choiceContext);
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}