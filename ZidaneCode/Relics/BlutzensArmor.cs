using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Relics;

public class BlutzensArmor : ZidaneRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Uncommon;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return;

        if (cardPlay.Card is not IThieveryCard)
            return;

        Flash();

        await CreatureCmd.GainBlock(
            Owner.Creature,
            3m,
            ValueProp.Unpowered,
            cardPlay);
    }
}