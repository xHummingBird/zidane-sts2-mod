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
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Token;

public class ScoopArt()
    : ZidaneCard(
        0,
        CardType.Attack,
        CardRarity.Token,
        TargetType.AnyEnemy),
        IDyneCard
{
    public override bool CanBeGeneratedInCombat => false;
    private const string VfxScene =
        "res://Zidane/scenes/vfx.tscn";

    private const string HitSfx =
        "res://Zidane/sfx/free_energy.wav";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11, ValueProp.Move),
        new HitCountVar(2)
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
            // =====================================================
            // CAST
            // =====================================================

            AudioHelper.PlayRandomPhrase();

            zidane.PlayAnimation(
                ownerCreature,
                "cast");

            SfxCmd.Play(
                "res://Zidane/sfx/magic_cast.mp3",
                1.1f);

            await Task.Delay(200);
            
            SfxCmd.Play(
                "res://Zidane/sfx/energy_hit.wav",
                0.7f);

            // =====================================================
            // SCOOP ART VFX
            // =====================================================

            zidane.PlayVfxOnTarget(
                play.Target,
                VfxScene,
                "scoop_art");

            var timer = Stopwatch.StartNew();

            int hitIndex = 0;
            Creature? currentTarget = null;

            // Schedule hit sounds independently.
            Task hitSounds = PlayHitSounds(timer);

            // =====================================================
            // MULTI-HIT ATTACK
            // =====================================================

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
                        hitIndex == 1 ? 67 : 333);

                    if (currentTarget != null)
                    {
                        zidane.PlayVfxOnTarget(
                            currentTarget,
                            VfxScene,
                            "scoop_art_hit");
                    }
                })
                .Execute(choiceContext);

            await hitSounds;
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(
                    DynamicVars.HitCount.IntValue)
                .FromCard(this, play)
                .Targeting(play.Target)
                .Execute(choiceContext);
        }
    }

    // =============================================================
    // HIT SOUNDS
    // =============================================================

    private static async Task PlayHitSounds(
        Stopwatch timer)
    {
        // First sound at 0ms.
        SfxCmd.Play(HitSfx, 0.7f);

        // Second sound at 266ms.
        await WaitUntil(timer, 266);

        SfxCmd.Play(HitSfx, 0.7f);
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}