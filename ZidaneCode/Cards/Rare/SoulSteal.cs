using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Rare;

public class SoulSteal()
    : ZidaneCard(
            2,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(60)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil,
        ZidaneStaticHoverTips.Steal
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var relic = Owner.GetRelic<ZidaneRelicBase>();

        if (relic == null)
            return;

        int baseGil =
            DynamicVars["Gil"].IntValue;

        int gilStolen =
            relic.GetStealAmount(baseGil);

        await ZidaneStealAnimations.Steal(
            choiceContext,
            this,
            play,
            baseGil);

        // HEAL 10% OF GIL STOLEN
        decimal healing =
            gilStolen / 10m;

        if (healing > 0)
        {
            await CreatureCmd.Heal(
                Owner.Creature,
                healing);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(20);
    }
}