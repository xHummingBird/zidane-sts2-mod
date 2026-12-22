using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Rare;

public class Vortex() : ZidaneCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{
    // =============================================================
    // CONFIGURATION
    // =============================================================

    private const string VfxScene =
        "res://Zidane/scenes/vfx.tscn";

    // =============================================================
    // DYNAMIC VARS
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11m, ValueProp.Move)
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

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (Owner.Character is Character.Zidane zidane)
            {
                bool isTrance =
                    ownerCreature.HasPower<TrancePower>();

                float distance =
                    isTrance ? 350f : 250f;

                int attackVoiceTime =
                    isTrance ? 350 : 400;

                int secondSwingTime =
                    isTrance ? 400 : 450;

                int realHitTime =
                    isTrance ? 450 : 500;

                int retreatTime =
                    isTrance ? 650 : 750;

                var timer = Stopwatch.StartNew();

                // =================================================
                // 0MS: PHRASE AND DASH
                // =================================================

                AudioHelper.PlayRandomPhrase();

                Task dash = zidane.DashTo(
                    ownerCreature,
                    target,
                    durationSeconds: 0.2f,
                    distance: distance,
                    overrideAnim: "dash");

                // =================================================
                // 200MS: VORTEX ANIMATION + SWING
                // =================================================

                await WaitUntil(timer, 200);

                await dash;

                zidane.PlayAnimation(
                    ownerCreature,
                    "vortex");

                zidane.PlaySwingSfx(ownerCreature);

                // =================================================
                // 250MS: FAKE HIT
                // =================================================

                await WaitUntil(timer, 250);

                await FakeHit(
                    zidane,
                    ownerCreature,
                    target,
                    isTrance);

                // =================================================
                // RANDOM ATTACK VOICE
                // NORMAL: 400MS
                // TRANCE: 350MS
                // =================================================

                await WaitUntil(
                    timer,
                    attackVoiceTime);

                AudioHelper.PlayRandomAttack();

                // =================================================
                // SECOND SWING
                // NORMAL: 450MS
                // TRANCE: 400MS
                // =================================================

                await WaitUntil(
                    timer,
                    secondSwingTime);

                zidane.PlaySwingSfx(ownerCreature);

                // =================================================
                // REAL HIT
                // NORMAL: 500MS
                // TRANCE: 450MS
                // =================================================

                await WaitUntil(
                    timer,
                    realHitTime);

                zidane.PlayHitVfx(
                    ownerCreature,
                    target);

                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                    .FromCard(this, play)
                    .Targeting(target)
                    .WithNoAttackerAnim()
                    .WithHitVfxNode(_ => null)
                    .Execute(choiceContext);

                // =================================================
                // RETREAT
                // NORMAL: 750MS
                // TRANCE: 650MS
                // =================================================

                await WaitUntil(
                    timer,
                    retreatTime);

                if (isTrance)
                {
                    await zidane.Retreat(
                        ownerCreature,
                        duration: 0.2f);
                }
                else
                {
                    await zidane.Retreat(
                        ownerCreature,
                        duration: 0.25f,
                        animation: "vortex");
                }

                await Task.Delay(50);
            }
            else
            {
                // Fallback without custom animation.
                await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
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

    // =============================================================
    // FAKE HIT
    // =============================================================

    private static async Task FakeHit(
        Character.Zidane zidane,
        Creature attacker,
        Creature target,
        bool isTrance)
    {
        // Normal: fake hit has VFX.
        // Trance: fake hit has no VFX.

        if (!isTrance)
        {
            zidane.PlayVfxOnTarget(
                target,
                VfxScene,
                "hit_normal");
        }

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
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}