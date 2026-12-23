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

public class MeoTwister() : ZidaneCard(0, CardType.Attack,
    CardRarity.Token, TargetType.AllEnemies)
{
    public override bool CanBeGeneratedInCombat => false;
    protected override IEnumerable<DynamicVar> CanonicalVars => 
        [
            new DamageVar(20, ValueProp.Move),
            new ExtraDamageVar(10m),
            new CardsVar(2)
        ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        List<CardModel> discardedCards =
            (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(
                    SelectionScreenPrompt,
                    0,
                    DynamicVars.Cards.IntValue),
                context: choiceContext,
                player: Owner,
                filter: null,
                source: this))
            .ToList();

        foreach (CardModel card in discardedCards)
        {
            await CardCmd.Discard(choiceContext, card);
        }

        decimal totalDamage =
            DynamicVars.Damage.BaseValue +
            DynamicVars.ExtraDamage.BaseValue * discardedCards.Count;
        
        var ownerCreature = Owner?.Creature;
        CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
        if (ownerCreature != null && Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomPhrase();
            zidane.PlayAnimation(ownerCreature, "cast");
            SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
            await Task.Delay(200);
            var enemies = CombatState.HittableEnemies;
            if (enemies.Count > 0)
            {
                int middleIndex = (enemies.Count - 1) / 2;

                zidane.PlayVfxOnTarget(
                    enemies[middleIndex],
                    "res://Zidane/scenes/vfx.tscn",
                    "meo_twister");
            }
            SfxCmd.Play("res://Zidane/sfx/from_killia/charge_thunder (2).wav");
            SfxCmd.Play("res://Zidane/sfx/from_killia/fire_charge.wav");
            await Task.Delay(800);
            SfxCmd.Play("res://Zidane/sfx/from_tifa/explode.wav");
            await Task.Delay(100);
        }
        await DamageCmd.Attack(totalDamage)
            .WithValueProp(ValueProp.Move)
            .FromCard(this, play)
            .TargetingAllOpponents(CombatState)
            .Execute(choiceContext);
        CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
    }
}