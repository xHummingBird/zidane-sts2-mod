using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Token;

public class StellarCircle()
    : ZidaneCard(
        0,
        CardType.Attack,
        CardRarity.Token,
        TargetType.AnyEnemy)
{
    public override bool CanBeGeneratedInCombat => false;
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(24m),
        new ExtraDamageVar(12m),
        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier((CardModel card, Creature? target) =>
                target?.Powers.Any(ShouldCountPower) == true ? 1 : 0)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
        if (ownerCreature != null && Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomPhrase();
            zidane.PlayAnimation(ownerCreature, "cast");
            SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
            await Task.Delay(200);
            zidane.PlayVfxOnTarget
            (
                play.Target,
                "res://Zidane/scenes/vfx.tscn",
                "stellar_circle"
            );
            SfxCmd.Play("res://Zidane/sfx/wind.wav", 0.7f);
            await Task.Delay(550);
            SfxCmd.Play("res://Zidane/sfx/hit_spin.wav", 0.7f);
            await Task.Delay(50);
        }
        await CommonActions.CardAttack(this, play.Target)
            .Execute(choiceContext);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
        DynamicVars.CalculationBase.UpgradeValueBy(4m);
    }

    private static bool ShouldCountPower(PowerModel power)
    {
        return power.TypeForCurrentAmount == PowerType.Debuff &&
               power is not ITemporaryPower;
    }
}