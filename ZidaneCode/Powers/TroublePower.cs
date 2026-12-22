using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Common;
using Zidane.ZidaneCode.Cards.Rare;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Powers;

public class TroublePower : ZidanePower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target != Owner)
            return;

        if (result.UnblockedDamage <= 0)
            return;

        if (!props.IsPoweredAttack())
            return;

        var otherEnemies = CombatState
            .GetTeammatesOf(Owner)
            .Where(enemy =>
                enemy != Owner &&
                enemy.IsHittable)
            .ToList();

        if (otherEnemies.Count == 0)
            return;

        Flash();
        foreach (var enemy in otherEnemies)
            await CreatureCmd.Damage(
                choiceContext,
                enemy,
                result.UnblockedDamage,
                ValueProp.Unpowered,
                null,
                null);
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target != Owner)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        if (dealer?.Player == null)
            return 1m;

        decimal bonus = 0m;

        int vigilanteAmount =
            dealer.GetPowerAmount<VigilantePower>();

        bonus += vigilanteAmount / 100m;

        if (dealer.Player.GetRelic<TheaterTicket>() != null)
            bonus += 0.25m;
        
        if (cardPlay?.Card is Vortex)
            bonus += 0.50m;

        return 1m + bonus;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
        {
            await PowerCmd.TickDownDuration(this);
        }
    }
}