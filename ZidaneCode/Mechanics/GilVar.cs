using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Mechanics;

public class GilVar : DynamicVar
{
    public GilVar(int amount) : base("Gil", amount)
    {
    }

    public override void UpdateCardPreview(
        CardModel card,
        CardPreviewMode previewMode,
        Creature? target,
        bool runGlobalHooks)
    {
        PreviewValue = BaseValue;

        if (!runGlobalHooks)
            return;

        if (card.Owner == null)
            return;

        int agility =
            card.Owner.Creature.GetPowerAmount<AgilityPower>();

        PreviewValue = BaseValue + agility;
    }
}