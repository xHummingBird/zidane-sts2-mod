using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using Zidane.ZidaneCode.Cards;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneStealAnimations
{
    public static async Task Steal(
        ZidaneCard card,
        CardPlay play,
        int gilAmount)
    {
        var ownerCreature = card.Owner?.Creature;
        var target = play.Target;

        if (ownerCreature == null ||
            target == null ||
            card.Owner?.Character is not Character.Zidane zidane)
        {
            card.Owner?
                .GetRelic<Relics.ZidaneRelicBase>()?
                .StealGil(gilAmount);

            return;
        }

        // FIRST DASH
        await zidane.DashTo(
            ownerCreature,
            target,
            durationSeconds: 0.2f,
            distance: 250f);

        // STEAL VOICE
        AudioHelper.PlayRandomSteal();

        // COIN SFX / VFX
        SfxCmd.Play(PlayerCmd.goldMediumSfx);

        VfxCmd.PlayOnCreatureCenter(
            target,
            VfxCmd.coinExplosionRegularPath);

        // SECOND DASH
        await zidane.DashTo(
            ownerCreature,
            target,
            durationSeconds: 0.05f,
            distance: -250f,
            false,
            "steal");

        // STEAL SFX
        SfxCmd.Play(
            "res://Zidane/sfx/steal.wav",
            0.7f);

        // ENEMY HIT REACTION
        await CreatureCmd.TriggerAnim(
            target,
            "Hit",
            0f);

        if (target.Monster?.HasHurtSfx == true)
            SfxCmd.Play(target.Monster.HurtSfx);

        // STEAL GIL
        card.Owner
            .GetRelic<Relics.ZidaneRelicBase>()?
            .StealGil(gilAmount);

        await Task.Delay(150);

        // RETREAT
        await zidane.Retreat(
            ownerCreature,
            duration: 0.2f);

        await Task.Delay(50);
    }
}