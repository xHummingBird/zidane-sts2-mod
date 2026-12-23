using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;

namespace Zidane.ZidaneCode.Cards.Token;

public class TidalFlame()
    : ZidaneCard(
        0,
        CardType.Attack,
        CardRarity.Token,
        TargetType.AllEnemies),
        IDyneCard
{
    public override bool CanBeGeneratedInCombat => false;
    // =============================================================
    // DYNAMIC DAMAGE
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(27m, ValueProp.Move),
        new PowerVar<VulnerablePower>(2m),
        new PowerVar<WeakPower>(2m)
    ];

    // =============================================================
    // PLAY
    // =============================================================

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
            
            await Task.Delay(400);
            
            var enemies = CombatState.HittableEnemies;

            if (enemies.Count > 0)
            {
                int middleIndex =
                    (enemies.Count - 1) / 2;

                zidane.PlayVfxOnTarget(
                    enemies[middleIndex],
                    "res://Zidane/scenes/vfx.tscn",
                    "tidal_flame");
            }
        }
        await CommonActions.CardAttack(this, play.Target)
            .WithHitFx(null, "res://Zidane/sfx/from_tifa/meteostrike_3.wav")
            .Execute(choiceContext);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, CombatState.HittableEnemies, 2, Owner.Creature, this);
        await PowerCmd.Apply<WeakPower>(choiceContext, CombatState.HittableEnemies, 2, Owner.Creature, this);
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6m);
    }
}