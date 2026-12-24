using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Uncommon;

public class Bribe()
    : ZidaneCard(
        0,
        CardType.Skill,
        CardRarity.Uncommon,
        TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("GilSpent",40),
        new EnergyVar(2),
        new CardsVar(2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil
    ];

    protected override bool IsPlayable =>
        base.IsPlayable &&
        Owner?.GetRelic<ZidaneRelicBase>()?.StoredGil >=
        DynamicVars["GilSpent"].IntValue;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var relic = Owner.GetRelic<ZidaneRelicBase>();

        if (relic == null)
            return;

        SfxCmd.Play(PlayerCmd.goldMediumSfx);

        relic.SpendGil(
            DynamicVars["GilSpent"].IntValue);

        await PlayerCmd.GainEnergy(
            DynamicVars.Energy.IntValue,
            Owner);

        await CardPileCmd.Draw(
            choiceContext,
            DynamicVars.Cards.IntValue,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["GilSpent"].UpgradeValueBy(-20);
    }
}