using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using Zidane.ZidaneCode.Cards.Rare;
using Zidane.ZidaneCode.Cards.Token;
using Zidane.ZidaneCode.Extensions;
using Zidane.ZidaneCode.Mechanics;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Relics;

public abstract class ZidaneRelicBase : ZidaneRelic
{
    // =============================================================
    // CONFIGURATION
    // =============================================================

    protected virtual int AgilityPerAttack => 1;
    protected virtual int BaseCritChance => 25;
    protected virtual decimal BaseCritDamage => 0.35m;
    public virtual int MaxGil => 500;
    protected virtual decimal CritChancePerGil => 0.1m;
    protected virtual decimal CritDamagePerAgility => 0.01m;

    protected virtual decimal GoldConversionRate => 0.10m;

    // =============================================================
    // GIL
    // =============================================================

    [SavedProperty]
    public int StoredGil { get; internal set; }
    
    public event Action? GilChanged;
    public event Action? CriticalChanged;

    public int GilForReward;

    public override bool ShowCounter =>
        CombatManager.Instance.IsInProgress;

    public override int DisplayAmount => StoredGil;

    public void GainGil(int amount)
    {
        if (amount <= 0)
            return;

        SetGil(StoredGil + amount);
    }

    public void SpendGil(int amount)
    {
        if (amount <= 0)
            return;

        SetGil(StoredGil - amount);
    }

    public void SetGil(int amount)
    {
        amount = Math.Clamp(amount, 0, MaxGil);

        if (StoredGil == amount)
            return;

        StoredGil = amount;

        InvokeDisplayAmountChanged();

        GilChanged?.Invoke();
        CriticalChanged?.Invoke();
    }

    public int GetStealAmount(int baseAmount)
    {
        if (baseAmount <= 0)
            return 0;

        int amount = baseAmount + CurrentAgility;

        if (Owner.GetRelic<ThiefsGlove>() != null)
            amount += 10;

        if (Owner.Creature.HasPower<ThiefsPloyPower>())
            amount *= 2;

        return amount;
    }

    public void StealGil(int baseAmount)
    {
        GainGil(GetStealAmount(baseAmount));
    }
    
    public decimal CritChancePercent =>
        IsTranceActive ? 100m : CurrentCritChance;

    public decimal CritDamagePercent =>
        CurrentCritDamage * 100m;

    public decimal AgilityCritDamagePercent =>
        CurrentAgility * CritDamagePerAgility * 100m;
    
    public void NotifyCriticalChanged()
    {
        CriticalChanged?.Invoke();
    }


    // =============================================================
    // AGILITY
    // =============================================================

    public int CurrentAgility =>
        Owner.Creature.GetPowerAmount<AgilityPower>();

    public decimal AgilityCritDamageBonus =>
        CurrentAgility * CritDamagePerAgility;

    // =============================================================
    // CRITICAL
    // =============================================================

    private bool _critActivated;

    private decimal _bonusCritChance;
    private decimal _bonusCritDamage;

    public bool IsTranceActive =>
        Owner.Creature.HasPower<TrancePower>();

    public decimal CurrentCritChance
    {
        get
        {
            decimal critChance =
                BaseCritChance +
                StoredGil * CritChancePerGil +
                _bonusCritChance;

            if (Owner.Creature.HasPower<BrightEyesPower>())
                critChance *= 2m;

            return Math.Clamp(
                critChance,
                0m,
                100m);
        }
    }

    public decimal CurrentCritDamage =>
        BaseCritDamage +
        AgilityCritDamageBonus +
        _bonusCritDamage +
        Owner.Creature.GetPowerAmount<LevelUpPower>() / 100m;

    public decimal CurrentCritMultiplier =>
        1m + CurrentCritDamage;

    public decimal EffectiveCritChance =>
        IsTranceActive ? 100m : CurrentCritChance;

    public void AddCriticalChance(decimal amount)
    {
        if (amount <= 0m)
            return;

        _bonusCritChance += amount;
        CriticalChanged?.Invoke();
    }

    public void AddCriticalDamage(decimal amount)
    {
        if (amount <= 0m)
            return;

        _bonusCritDamage += amount;
        CriticalChanged?.Invoke();
    }

    public void RemoveCriticalChance(decimal amount)
    {
        if (amount <= 0m)
            return;
    
        _bonusCritChance -= amount;
        CriticalChanged?.Invoke();
    }

    public void ResetCriticalBonuses()
    {
        _bonusCritChance = 0m;
        _bonusCritDamage = 0m;

        CriticalChanged?.Invoke();
    }

    // =============================================================
    // COMBAT STATISTICS
    // =============================================================

    public int CriticalHitsThisTurn { get; private set; }
    public int CriticalHitsThisCombat { get; private set; }

    public bool HasCritThisTurn =>
        CriticalHitsThisTurn > 0;

    public bool HasCritThisCombat =>
        CriticalHitsThisCombat > 0;

    // =============================================================
    // COMBAT START
    // =============================================================

    public override Task BeforeCombatStart()
    {
        SetGil(0);

        _critActivated = false;

        CriticalHitsThisTurn = 0;
        CriticalHitsThisCombat = 0;

        ResetCriticalBonuses();

        var room = Owner.RunState.CurrentRoom;

        if (!room.RoomType.IsCombatRoom())
            return Task.CompletedTask;
        
        BattleTheme.Play(
            RunManager.Instance.NetService.NetId,
            Owner.RunState.CurrentActIndex + 1,
            room.RoomType);

        return Task.CompletedTask;
    }

    // =============================================================
    // TURN START
    // =============================================================

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != Owner.Creature.Side)
            return Task.CompletedTask;

        CriticalHitsThisTurn = 0;

        return Task.CompletedTask;
    }

    // =============================================================
    // BEFORE ATTACK
    // =============================================================

    public override Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != Owner.Creature)
            return Task.CompletedTask;

        Rng rng = Owner.RunState.Rng.CombatTargets;

        _critActivated =
            IsTranceActive ||
            rng.NextInt(1, 10001) <=
            EffectiveCritChance * 100m;

        return Task.CompletedTask;
    }

    // =============================================================
    // CRITICAL DAMAGE
    // =============================================================

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner.Creature)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        if (!_critActivated)
            return 1m;

        decimal critDamage = CurrentCritDamage;

        // TEMPEST: +25% CRITICAL DAMAGE
        if (cardSource is Tempest)
            critDamage += 0.25m;

        // WHAT'S THAT: DOUBLE CRITICAL BONUS
        decimal critDamageMultiplier =
            target?.HasPower<WhatsThatPower>() == true
                ? 2m
                : 1m;

        // SCOOP ART: DOUBLE CRITICAL BONUS
        if (cardSource is ScoopArt)
            critDamageMultiplier *= 2m;

        return 1m + critDamage * critDamageMultiplier;
    }

    // =============================================================
    // AFTER ATTACK
    // =============================================================

    public override Task AfterAttack(
        PlayerChoiceContext choiceContext,
        AttackCommand command)
    {
        if (command.Attacker != Owner.Creature)
            return Task.CompletedTask;

        if (_critActivated)
        {
            CriticalHitsThisTurn++;
            CriticalHitsThisCombat++;
        }

        _critActivated = false;

        return Task.CompletedTask;
    }
    
    // =============================================================
// CRITICAL DAMAGE / VFX
// =============================================================

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!_critActivated)
            return Task.CompletedTask;

        if (dealer != Owner.Creature)
            return Task.CompletedTask;

        if (!props.IsPoweredAttack())
            return Task.CompletedTask;

        if (result.UnblockedDamage <= 0)
            return Task.CompletedTask;

        // =========================================================
        // TRANCE GENERATION
        // =========================================================

        TranceManager.GainTrance(Owner, 3);

        // =========================================================
        // CRITICAL HIT VFX
        // =========================================================

        if (Owner.Character is Character.Zidane zidane)
        {
            zidane.PlayVfxOnTarget(
                target,
                "res://Zidane/scenes/vfx.tscn",
                "critical_hit");
        }

        return Task.CompletedTask;
    }

    // =============================================================
    // AFTER CARD PLAYED
    // =============================================================

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;

        if (card.Owner != Owner)
            return;

        bool isAttack = card.Type == CardType.Attack;
        bool isSteal = card is IStealCard;
        bool isThievery = card is IThieveryCard;
        bool isDyne = card is IDyneCard;

        if (!isDyne && (isAttack || isSteal || isThievery))
        {
            int tranceGain =
                Owner.GetRelic<UltimaWeapon>() != null
                    ? 7
                    : 5;

            TranceManager.GainTrance(
                Owner,
                tranceGain);
        }


        // Agility only increases from Attack cards.
        if (isAttack)
        {
            await PowerCmd.Apply<AgilityPower>(
                choiceContext,
                Owner.Creature,
                AgilityPerAttack,
                Owner.Creature,
                card,
                true);
        }
        
        await TranceManager.CheckTranceReady(
            Owner.Creature,
            choiceContext,
            Owner.Creature,
            card);
    }
    
    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner)
            TranceManager.GainTrance(Owner, 3);
        
        await TranceManager.CheckTranceReady(
            Owner.Creature,
            choiceContext,
            Owner.Creature,
            null);
    }

    // =============================================================
    // COMBAT VICTORY
    // =============================================================

    public override async Task AfterCombatVictory(CombatRoom room)
    {
        Creature? creature = Owner?.Creature;
        
        GilForReward = StoredGil;
        
        SetGil(0);
    
        if (creature == null)
            return;
    
        // Only the client controlling Tidus runs local visuals/audio.
        if (!LocalContext.IsMe(creature))
            return;
        
        // Only boss combats play the fanfare and delay Tidus's rewards.
        bool isBoss =
            room.RoomType == RoomType.Boss;
        
        BattleTheme.PlayVictoryFanfare(
            RunManager.Instance.NetService.NetId,
            isBoss);
    }
    
    // =============================================================
// GIL COMBAT REWARD
// =============================================================

    public override bool TryModifyRewards(
        Player player,
        List<Reward> rewards,
        AbstractRoom? room)
    {
        if (player != Owner)
            return false;

        if (room == null)
            return false;

        if (!room.RoomType.IsCombatRoom())
            return false;

        decimal conversionRate = GoldConversionRate;

        int bonusPercent =
            Owner.Creature.GetPowerAmount<ChocographPower>();

        conversionRate += bonusPercent / 100m;

        int gold = (int)Math.Floor(
            GilForReward * conversionRate);
        
        if (gold <= 0)
            return false;

        rewards.Add(
            new GoldReward(
                gold,
                player));

        return true;
    }
}