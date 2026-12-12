using BaseLib.Abstracts;
using Zidane.ZidaneCode.Extensions;
using Godot;

namespace Zidane.ZidaneCode.Character;

public class ZidaneRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => Zidane.Color;

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}