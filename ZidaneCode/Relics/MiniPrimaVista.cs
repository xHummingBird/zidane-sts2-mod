using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Zidane.ZidaneCode.Relics;

public class MiniPrimaVista : ZidaneRelic
{
    private bool _triggeredThisCombat;

    public override RelicRarity Rarity =>
        RelicRarity.Common;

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

        Owner.GetRelic<ZidaneRelicBase>()?
            .GainGil(50);

        return Task.CompletedTask;
    }
}