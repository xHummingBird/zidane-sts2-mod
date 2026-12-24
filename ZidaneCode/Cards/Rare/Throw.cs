using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode.Cards.Rare;

public class Throw() : ZidaneCard(
    1,
    CardType.Attack,
    CardRarity.Rare,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust)
    ];

    // =============================================================
    // EXHAUSTED CARD DAMAGE
    // =============================================================

    private decimal GetExtraDamage(CardModel card)
    {
        if (card.Type != CardType.Attack)
            return 0m;

        decimal damage;

        if (card.DynamicVars.ContainsKey("CalculatedDamage"))
        {
            damage = card.DynamicVars.CalculatedDamage.Calculate(null);
        }
        else if (card.DynamicVars.ContainsKey("Damage"))
        {
            damage = card.DynamicVars.Damage.BaseValue;
        }
        else if (card.DynamicVars.ContainsKey("OstyDamage"))
        {
            damage = card.DynamicVars.OstyDamage.BaseValue;
        }
        else
        {
            Log.Warn(
                $"{Id.Entry} exhausted Attack {card.Id.Entry} " +
                "without a supported damage variable.");

            return 0m;
        }

        return Hook.ModifyDamage(
            Owner.RunState,
            Owner.Creature.CombatState,
            null,
            Owner.Creature,
            damage,
            ValueProp.Move,
            card,
            null,
            ModifyDamageHookType.All,
            CardPreviewMode.None,
            out IEnumerable<AbstractModel> _);
    }

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target == null)
            return;

        decimal damage =
            DynamicVars.Damage.BaseValue;

        // =========================================================
        // SELECT UP TO 1 CARD
        // =========================================================

        List<CardModel> selectedCards =
            (await CardSelectCmd.FromHand(
                prefs: new CardSelectorPrefs(
                    SelectionScreenPrompt,
                    0,
                    1),
                context: choiceContext,
                player: Owner,
                filter: null,
                source: this))
            .ToList();

        CardModel? selectedCard =
            selectedCards.FirstOrDefault();

        // =========================================================
        // EXHAUST SELECTED CARD
        // =========================================================

        if (selectedCard != null)
        {
            decimal extraDamage =
                GetExtraDamage(selectedCard);

            await CardCmd.Exhaust(
                choiceContext,
                selectedCard);

            damage += extraDamage;
        }

        // =========================================================
        // ZIDANE ANIMATION
        // =========================================================

        if (Owner?.Character is Character.Zidane zidane)
        {
            AudioHelper.PlayRandomPhrase();
            zidane.PlayAnimation(Owner.Creature, "cast");
            SfxCmd.Play("res://Zidane/sfx/magic_cast.mp3", 1.1f);
            await Task.Delay(150);
            SfxCmd.Play("res://Zidane/sfx/hit_spin.wav", 0.7f);
            await Task.Delay(50);
            zidane.PlayVfxOnTarget(
                play.Target,
                "res://Zidane/scenes/vfx.tscn",
                "throw");
        }

        // =========================================================
        // DAMAGE
        // =========================================================

        await DamageCmd.Attack(damage)
            .WithValueProp(ValueProp.Move)
            .FromCard(this, play)
            .Targeting(play.Target)
            .WithNoAttackerAnim()
            .Execute(choiceContext);
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}