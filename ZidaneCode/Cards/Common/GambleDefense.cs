using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Common;

public class GambleDefense() : ZidaneCard(0, CardType.Skill,
    CardRarity.Common, TargetType.Self)
{
    private int GilCost => IsUpgraded ? 30 : 50;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(7, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil
    ];

    protected override bool IsPlayable =>
        base.IsPlayable &&
        (Owner?.GetRelic<ZidaneRelicBase>()?.StoredGil ?? 0) >= GilCost;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        Owner.GetRelic<ZidaneRelicBase>()?.SpendGil(GilCost);
        SfxCmd.Play(PlayerCmd.goldMediumSfx);

        await CommonActions.CardBlock(this, play);
    }

    protected override void OnUpgrade()
    {
    }
}
