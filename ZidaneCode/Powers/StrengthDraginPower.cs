using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Zidane.ZidaneCode.Cards.Uncommon;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Powers;

public class StrengthDrainPower :
    TemporaryStrengthPower,
    ICustomModel
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<StrengthDrain>();

    protected override bool IsPositive => true;

    public string? CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigBetaIconPath => null;
}
