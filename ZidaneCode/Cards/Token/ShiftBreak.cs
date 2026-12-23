using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Token;

public class ShiftBreak() : ZidaneCard(0, CardType.Attack,
    CardRarity.Token, TargetType.AllEnemies)
{
    public override bool CanBeGeneratedInCombat => false;
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new DamageVar(22, ValueProp.Move),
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
            
            
            var enemies = CombatState.HittableEnemies;
            foreach (var enemy in enemies)
            {
                await CreatureCmd.LoseBlock(choiceContext, enemy, enemy.Block, base.Owner.Creature);
                zidane.PlayVfxOnTarget(
                    enemy,
                    "res://Zidane/scenes/vfx.tscn",
                    "shift_break_1");
            }

            SfxCmd.Play("res://Zidane/sfx/water_2.wav");
            await Task.Delay(400);
            foreach (var enemy in enemies)
                zidane.PlayVfxOnTarget(
                    enemy,
                    "res://Zidane/scenes/vfx.tscn",
                    "shift_break_2");
            SfxCmd.Play("res://Zidane/sfx/from_killia/charged_thunder (2).wav");
        }
        await CommonActions.CardAttack(this, play.Target)
            .Execute(choiceContext);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}