using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using Zidane.ZidaneCode.Cards.Basic;
using Zidane.ZidaneCode.Cards.Common;
using Zidane.ZidaneCode.Cards.Uncommon;
using Zidane.ZidaneCode.Cards.Rare;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Cards.Ancient;

public class GenomeAwakening() : ZidaneCard(
    2,
    CardType.Skill,
    CardRarity.Ancient,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<TrancePower>(1)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        // =========================================================
        // ENTER TRANCE
        // =========================================================

        TranceManager.SetTrance(Owner, 100);

        if (Owner.Creature.HasPower<TranceReadyPower>())
        {
            await PowerCmd.Remove<TranceReadyPower>(
                Owner.Creature);
        }

        await PowerCmd.Apply<TrancePower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["TrancePower"].IntValue,
            Owner.Creature,
            this,
            true);

        // =========================================================
        // RANDOM THIEF SKILL
        // =========================================================

        Rng rng = Owner.RunState.Rng.CombatTargets;

        int selection = rng.NextInt(0, 8);

        CardModel card = selection switch
        {
            0 => CombatState.CreateCard<Flee>(Owner),
            1 => CombatState.CreateCard<Annoy>(Owner),
            2 => CombatState.CreateCard<Detect>(Owner),
            3 => CombatState.CreateCard<Sacrifice>(Owner),
            4 => CombatState.CreateCard<Thievery>(Owner),
            5 => CombatState.CreateCard<SoulBlade>(Owner),
            6 => CombatState.CreateCard<LuckySeven>(Owner),
            _ => CombatState.CreateCard<WhatsThat>(Owner)
        };

        // =========================================================
        // FREE THIS TURN
        // =========================================================

        card.SetToFreeThisTurn();

        await CardPileCmd.AddGeneratedCardToCombat(
            card,
            PileType.Hand,
            Owner);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}