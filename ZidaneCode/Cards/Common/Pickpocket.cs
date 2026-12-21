using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Common;

public class Pickpocket()
    : ZidaneCard(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.AnyEnemy),
        IStealCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new GilVar(30),
        new PowerVar<WeakPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ZidaneStaticHoverTips.Gil,
        ZidaneStaticHoverTips.Steal,
        HoverTipFactory.FromPower<WeakPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var relic = Owner.GetRelic<ZidaneRelicBase>();
        AudioHelper.PlayRandomSteal();
        SfxCmd.Play(PlayerCmd.goldMediumSfx);
        SfxCmd.Play("res://Zidane/sfx/steal.wav", 0.7f);

        relic?.StealGil(
            DynamicVars["Gil"].IntValue);

        if (play.Target == null)
            return;

        await PowerCmd.Apply<WeakPower>(
            choiceContext,
            play.Target,
            DynamicVars["WeakPower"].IntValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Gil"].UpgradeValueBy(10);
        DynamicVars["WeakPower"].UpgradeValueBy(1m);
    }
}
