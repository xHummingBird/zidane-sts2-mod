using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Basic;

public class SwiftAttack()
    : ZidaneCard(
        1,
        CardType.Attack,
        CardRarity.Basic,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4, ValueProp.Move),
        new HitCountVar(2),
        new PowerVar<AgilityPower>(2)
    ];

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null &&
            Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomAttack();

            int hitIndex = 0;

            Creature? currentTarget = null;

            var timer = Stopwatch.StartNew();

            // Start dash without awaiting.
            _ = zidane.DashTo(
                ownerCreature,
                play.Target,
                durationSeconds: 0.2f,
                distance: 200f,
                overrideAnim: "swift");

            // Schedule the two swing sounds.
            Task swingSounds = PlaySwingSounds(timer);

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(
                    DynamicVars.HitCount.IntValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0f, 0f)
                .WithHitVfxNode(target =>
                {
                    currentTarget = target;
                    return null;
                })
                .BeforeDamage(async () =>
                {
                    hitIndex++;

                    await WaitUntil(
                        timer,
                        hitIndex == 1 ? 200 : 400);

                    if (currentTarget != null)
                    {
                        zidane.PlayVfxOnTarget(
                            currentTarget,
                            "res://Zidane/scenes/vfx.tscn",
                            "hit_trance");
                    }
                })
                .Execute(choiceContext);

            await swingSounds;

            // Retreat at 0.6 seconds, or after
            // the Attack has finished resolving.
            await WaitUntil(timer, 600);

            await zidane.Retreat(
                ownerCreature,
                duration: 0.2f);

            // Allow the landing animation to finish.
            await Task.Delay(50);
        }
        else
        {
            await CommonActions.CardAttack(
                    this,
                    play.Target,
                    hitCount: DynamicVars.HitCount.IntValue)
                .Execute(choiceContext);
        }
        await PowerCmd.Apply<AgilityPower>(choiceContext, Owner.Creature, DynamicVars["AgilityPower"].IntValue, Owner.Creature, this, false);
    }

    private static async Task PlaySwingSounds(
        Stopwatch timer)
    {
        await WaitUntil(timer, 150);

        SfxCmd.Play(
            "res://Zidane/sfx/imported/swift_attack_swing.wav",
            0.6f);

        await WaitUntil(timer, 350);

        SfxCmd.Play(
            "res://Zidane/sfx/imported/swift_attack_swing.wav",
            0.6f);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["AgilityPower"].UpgradeValueBy(1);
    }
}
