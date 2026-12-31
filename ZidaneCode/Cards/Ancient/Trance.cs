using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Ancient;

public class Trance() : ZidaneCard(0, CardType.Skill,
    CardRarity.Ancient, TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => 
    [
        new PowerVar<TrancePower>(3)
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Retain,
        CardKeyword.Exhaust
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<ReverseGaia>(
            !IsCanonical &&
            Owner.GetRelic<UltimaWeapon>() != null)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        TranceManager.SetTrance(Owner, 100);
        if (Owner.Creature.HasPower<TranceReadyPower>())
            await PowerCmd.Remove<TranceReadyPower>(Owner.Creature);
        await PowerCmd.Apply<TrancePower>(choiceContext, Owner.Creature, DynamicVars["TrancePower"].IntValue, Owner.Creature, this, true);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["TrancePower"].UpgradeValueBy(1m);
    }
}