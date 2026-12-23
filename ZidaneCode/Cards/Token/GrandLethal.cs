using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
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

namespace Zidane.ZidaneCode.Cards.Token;

public class GrandLethal()
    : ZidaneCard(
        0,
        CardType.Attack,
        CardRarity.Ancient,
        TargetType.AllEnemies),
        IDyneCard
{
    public override bool CanBeGeneratedInCombat => false;
    // =============================================================
    // STEAL COUNT
    // =============================================================

    private static int GetStealCount(CardModel card)
    {
        return CombatManager.Instance.History.CardPlaysFinished.Count(
            entry =>
                entry.CardPlay.Card.Owner == card.Owner &&
                entry.CardPlay.Card is IStealCard);
    }

    // =============================================================
    // DYNAMIC DAMAGE
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(22m),
        new ExtraDamageVar(4m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
                (CardModel card, Creature? target) =>
                    GetStealCount(card))
    ];

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
        
        if (ownerCreature != null && Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayVoice("reverse_gaia_after.wav");

            zidane.PlayAnimation(ownerCreature, "grandlethal");

            SfxCmd.Play("res://Zidane/sfx/from_tifa/final_heaven_1.wav");

            await Task.Delay(500);
            
            SfxCmd.Play("res://Zidane/sfx/from_killia/fire_launch.wav", 1.1f);
            
            await Task.Delay(600);
            
            var enemies = CombatState.HittableEnemies;

            if (enemies.Count > 0)
            {
                int middleIndex =
                    (enemies.Count - 1) / 2;

                zidane.PlayVfxOnTarget(
                    enemies[middleIndex],
                    "res://Zidane/scenes/vfx.tscn",
                    "grand_lethal");
            }
        }
        await CommonActions.CardAttack(this, play.Target)
            .WithHitFx(null, "res://Zidane/sfx/from_tifa/meteostrike_3.wav")
            .Execute(choiceContext);
        await Task.Delay(1100);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(3m);
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
    }
}