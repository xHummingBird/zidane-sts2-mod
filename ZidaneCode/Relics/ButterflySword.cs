using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Relics;

public class ButterflySword : ZidaneRelic
{
    private bool _triggeredThisCombat;

    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    public override Task BeforeCombatStart()
    {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner || _triggeredThisCombat)
            return Task.CompletedTask;

        _triggeredThisCombat = true;

        Flash();

        TranceManager.GainTrance(
            Owner,
            20);

        return Task.CompletedTask;
    }
}
