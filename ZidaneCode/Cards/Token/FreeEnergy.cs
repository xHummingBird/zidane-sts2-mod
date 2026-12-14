using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Token;

public class FreeEnergy() : ZidaneCard(1, CardType.Attack,
    CardRarity.Token, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(14, ValueProp.Move)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null && Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomPhrase();
            zidane.PlayAnimation(ownerCreature, "cast");
            SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
            SfxCmd.Play("res://Zidane/sfx/free_energy.wav", 0.7f);
            await Task.Delay(200);
            zidane.PlayVfxOnTarget
            (
                play.Target,
                "res://Zidane/scenes/vfx.tscn",
                "free_energy"
            );
            SfxCmd.Play("res://Zidane/sfx/imported/Free_enegy_blast.wav", 0.7f);
        }
        await CommonActions.CardAttack(this, play.Target)
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(4m);
    }
}