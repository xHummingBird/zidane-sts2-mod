using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class Annoy()
    : ZidaneCard(
        1,
        CardType.Skill,
        CardRarity.Uncommon,
        TargetType.AnyEnemy),
        IThieveryCard
{
    private bool HasPlayedDyneThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry =>
                entry.HappenedThisTurn(CombatState) &&
                entry.CardPlay.Card.Owner == Owner &&
                entry.CardPlay.Card is IDyneCard);

    private bool CanActivateDyne =>
        Owner?.Creature.HasPower<TrancePower>() == true &&
        !HasPlayedDyneThisTurn;

    private bool IsOnlyEnemy =>
        CombatState?.Creatures.Count(
            c => c.Monster != null && c.IsAlive) == 1;

    protected override bool ShouldGlowGoldInternal =>
        CanActivateDyne || IsOnlyEnemy;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<TroublePower>(2),
        new PowerVar<WeakPower>(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.ThiefSkill,
        HoverTipFactory.FromCard<StellarCircle>(IsUpgraded),
        HoverTipFactory.FromPower<TroublePower>(),
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (CanActivateDyne)
        {
            var card =
                CombatState.CreateCard<StellarCircle>(Owner);

            if (IsUpgraded)
                CardCmd.Upgrade(card);

            await CardCmd.AutoPlay(
                choiceContext,
                card,
                play.Target);

            return;
        }

        if (play.Target == null)
            return;

        bool onlyEnemy = IsOnlyEnemy;

        await PowerCmd.Apply<TroublePower>(
            choiceContext,
            play.Target,
            DynamicVars.Power<TroublePower>().BaseValue,
            Owner.Creature,
            this);

        if (onlyEnemy)
        {
            await PowerCmd.Apply<WeakPower>(
                choiceContext,
                play.Target,
                DynamicVars.Power<WeakPower>().BaseValue,
                Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<TroublePower>()
            .UpgradeValueBy(1);

        DynamicVars.Power<WeakPower>()
            .UpgradeValueBy(1);
    }
}