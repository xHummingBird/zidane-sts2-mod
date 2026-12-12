using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Basic;

public class Steal() : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Basic,
        TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(40),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null &&
            Owner?.Character is Character.Zidane zidane)
        {
            // =====================================================
            // FIRST DASH
            // =====================================================

            await zidane.DashTo(
                ownerCreature,
                play.Target,
                durationSeconds: 0.2f,
                distance: 250f);

            // =====================================================
            // STEAL VOICE
            // =====================================================

            AudioHelper.PlayRandomSteal();

            // =====================================================
            // COIN SFX / VFX
            // =====================================================

            SfxCmd.Play(PlayerCmd.goldMediumSfx);

            VfxCmd.PlayOnCreatureCenter(
                play.Target,
                VfxCmd.coinExplosionRegularPath);

            // =====================================================
            // SECOND DASH
            // =====================================================

            await zidane.DashPast(
                ownerCreature,
                play.Target,
                attackAnim: null,
                durationSeconds: 0.05f,
                behindDistance: 250f);

            // =====================================================
            // STEAL GIL
            // =====================================================

            var relic =
                Owner.GetRelic<ZidaneRelicBase>();
            
            SfxCmd.Play("res://Zidane/sfx/steal.wav", 0.7f);
            
            await CreatureCmd.TriggerAnim(play.Target, "Hit", 0f);

            if (play.Target.Monster?.HasHurtSfx == true)
                SfxCmd.Play(play.Target.Monster.HurtSfx);

            relic?.StealGil(DynamicVars["Gil"].IntValue);
            
            await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
            await zidane.Retreat(ownerCreature, duration: 0.2f);
            await Task.Delay(50);
        }
        else
        {
            var relic =
                Owner.GetRelic<ZidaneRelicBase>();

            relic?.StealGil(
                DynamicVars["Gil"].IntValue);

            await CardPileCmd.Draw(
                choiceContext,
                DynamicVars.Cards.IntValue,
                Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
