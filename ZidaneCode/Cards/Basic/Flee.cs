using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Basic;

public class Flee() : ZidaneCard(1, CardType.Skill,
    CardRarity.Basic, TargetType.Self), IThieveryCard
{
    private bool HasPlayedDyneThisTurn =>
        CombatManager.Instance.History.CardPlaysFinished.Any(
            entry =>
                entry.HappenedThisTurn(CombatState) &&
                entry.CardPlay.Card.Owner == Owner &&
                entry.CardPlay.Card is IDyneCard);
    
    public override TargetType TargetType =>
        CanActivateDyne
            ? TargetType.AnyEnemy
            : TargetType.Self;

    private bool CanActivateDyne =>
        !IsCanonical &&
        Owner?.Creature.HasPower<TrancePower>() == true &&
        !HasPlayedDyneThisTurn;

    protected override bool ShouldGlowGoldInternal =>
        CanActivateDyne;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.ThiefSkill, 
        HoverTipFactory.FromCard<FreeEnergy>(IsUpgraded),
        HoverTipFactory.FromPower<AgilityPower>()
    ];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new BlockVar(7, ValueProp.Move),
            new PowerVar<AgilityPower>(2)
        ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        if (CanActivateDyne)
        {
            var card = CombatState.CreateCard<FreeEnergy>(Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(card);
            card.AddKeyword(CardKeyword.Exhaust);
            await CardCmd.AutoPlay(choiceContext, card, play.Target);
            return;
        }
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<AgilityPower>(choiceContext, Owner.Creature, DynamicVars["AgilityPower"].IntValue, Owner.Creature, this, false);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["AgilityPower"].UpgradeValueBy(1m);
    }
}