using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Relics;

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

        var relic =
            card.Owner.GetRelic<ZidaneRelicBase>();

        if (relic == null)
            return;

        PreviewValue =
            relic.GetStealAmount(
                (int)BaseValue);
    }
}