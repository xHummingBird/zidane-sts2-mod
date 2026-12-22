using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Cards.Rare;

public class SwiftRaid()
    : ZidaneCard(
        1,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AllEnemies)
{
    protected override bool IsPlayable =>
        base.IsPlayable &&
        Owner?.GetRelic<ZidaneRelicBase>()?.StoredGil >= 10;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(0, ValueProp.Move),
        new DynamicVar("GilPercent", 10)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var relic = Owner.GetRelic<ZidaneRelicBase>();

        if (relic == null)
            return;

        int gilSpent = (int)Math.Floor(
            relic.StoredGil *
            DynamicVars["GilPercent"].BaseValue / 100m);

        if (gilSpent <= 0)
            return;

        // SPEND GIL
        SfxCmd.Play(PlayerCmd.goldMediumSfx);

        relic.SpendGil(gilSpent);

        // DEAL DAMAGE EQUAL TO GIL SPENT
        await ZidaneAttackAnimations.DashThrough(
            this,
            choiceContext,
            play,
            gilSpent);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}