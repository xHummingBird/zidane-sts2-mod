using System.Globalization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Zidane.ZidaneCode.Mechanics;

public class DecimalVar : DynamicVar
{
    public DecimalVar(string name, decimal value)
        : base(name, value)
    {
    }

    public override string ToString()
    {
        return PreviewValue.ToString(
            "0.#",
            CultureInfo.InvariantCulture);
    }
}