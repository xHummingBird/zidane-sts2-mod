using MegaCrit.Sts2.Core.Entities.Relics;

namespace Zidane.ZidaneCode.Relics;

public class UltimaWeapon : ZidaneRelicBase
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    public override int MaxGil => 750;
}