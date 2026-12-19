using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Basic;

public class StrikeZidane()
    : ZidaneCard(1, CardType.Attack,
        CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        if (ownerCreature != null &&
            Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomAttack();
            
            var distance = 250f;
            if (Owner.Creature.HasPower<TrancePower>())
                distance = 320f;

            _ = zidane.DashTo(
                ownerCreature, play.Target,
                0.2f, distance, false, "attack");

            await Task.Delay(150);

            zidane.PlaySwingSfx(ownerCreature);

            await Task.Delay(50);

            zidane.PlayHitVfx(ownerCreature, play.Target);

            await CommonActions.CardAttack(this, play.Target)
                .Execute(choiceContext);

            await Task.Delay(50);

            await zidane.Retreat(
                ownerCreature, duration: 0.2f);

            await Task.Delay(50);
        }
        else
        {
            await CommonActions.CardAttack(this, play.Target)
                .WithHitFx(
                    "vfx/vfx_attack_slash",
                    "res://Zidane/sfx/hit_1.wav")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}