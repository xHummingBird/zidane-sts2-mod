using BaseLib.Abstracts;
using BaseLib.Utils;
using Zidane.ZidaneCode.Character;

namespace Zidane.ZidaneCode.Potions;

[Pool(typeof(ZidanePotionPool))]
public abstract class ZidanePotion : CustomPotionModel;