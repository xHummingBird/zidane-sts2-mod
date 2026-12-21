using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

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