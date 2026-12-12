using MegaCrit.Sts2.Core.Entities.Relics;

namespace Zidane.ZidaneCode.Relics;

public class UltimaWeapon : ZidaneRelicBase
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    protected override int AgilityPerAttack => 2;

    public override int MaxGil => 750;
}
