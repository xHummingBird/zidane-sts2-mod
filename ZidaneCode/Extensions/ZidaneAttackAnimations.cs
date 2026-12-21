using System;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Runs;
using Zidane.ZidaneCode.Cards;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneAttackAnimations
{
    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    public static async Task<AttackCommand> Strike(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play,
        int hitCount = 1,
        bool stealVfx = false)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            AttackCommand attack;

            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                AudioHelper.PlayRandomAttack();

                float distance =
                    creature.HasPower<TrancePower>()
                        ? 350f
                        : 250f;

                _ = zidane.DashTo(
                    creature,
                    play.Target,
                    0.2f,
                    distance,
                    false,
                    "attack");

                await Task.Delay(150);

                zidane.PlaySwingSfx(creature);

                await Task.Delay(50);

                zidane.PlayHitVfx(
                    creature,
                    play.Target);

                if (stealVfx)
                {
                    SfxCmd.Play(PlayerCmd.goldMediumSfx);

                    VfxCmd.PlayOnCreatureCenter(
                        play.Target,
                        VfxCmd.coinExplosionRegularPath);
                }

                attack = await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: hitCount)
                    .Execute(context);

                await Task.Delay(50);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);
            }
            else
            {
                attack = await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: hitCount)
                    .Execute(context);
            }

            return attack;
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    public static async Task Swift(
        ZidaneCard card,
        PlayerChoiceContext context,
        CardPlay play)
    {
        var creature = card.Owner?.Creature;
        ulong netId = RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (creature != null &&
                card.Owner?.Character is Character.Zidane zidane)
            {
                AudioHelper.PlayRandomAttack();

                int hitIndex = 0;
                Creature? currentTarget = null;

                float distance =
                    creature.HasPower<TrancePower>()
                        ? 350f
                        : 200f;

                var timer = Stopwatch.StartNew();

                _ = zidane.DashTo(
                    creature,
                    play.Target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "swift");

                Task sounds = PlaySwiftSounds(timer);

                await CommonActions.CardAttack(
                        card,
                        play,
                        hitCount: 2)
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
                            zidane.PlayHitVfx(
                                creature,
                                currentTarget);
                    })
                    .Execute(context);


                await sounds;

                await WaitUntil(timer, 600);

                await zidane.Retreat(
                    creature,
                    duration: 0.2f);

                await Task.Delay(50);
            }
            else
            {
                await CommonActions.CardAttack(
                        card,
                        play.Target,
                        hitCount: 2)
                    .Execute(context);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    private static async Task PlaySwiftSounds(
        Stopwatch timer)
    {
        const string sfx =
            "res://Zidane/sfx/imported/swift_attack_swing.wav";

        await WaitUntil(timer, 150);
        SfxCmd.Play(sfx, 0.6f);

        await WaitUntil(timer, 350);
        SfxCmd.Play(sfx, 0.6f);
    }
}