using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Zidane.ZidaneCode.Powers;

namespace Zidane.ZidaneCode.Mechanics;

public static class TranceManager
{
    public class TranceData
    {
        public int Value;
        public Action<int>? OnTranceChanged;
    }

    private static readonly Dictionary<Player, TranceData> _data = new();

    public const int MaxTrance = 100;

    // =============================================================
    // DATA
    // =============================================================

    private static TranceData GetData(Player player)
    {
        if (!_data.TryGetValue(player, out var data))
        {
            data = new TranceData
            {
                Value = 0
            };

            _data[player] = data;
        }

        return data;
    }

    // =============================================================
    // READ
    // =============================================================

    public static int GetTrance(Player player)
    {
        return GetData(player).Value;
    }

    public static bool IsFull(Player player)
    {
        return GetTrance(player) >= MaxTrance;
    }

    public static TranceData GetDataForUI(Player player)
    {
        return GetData(player);
    }

    // =============================================================
    // SET
    // =============================================================

    public static void SetTrance(Player player, int value)
    {
        var data = GetData(player);

        value = Math.Clamp(value, 0, MaxTrance);

        if (data.Value == value)
            return;

        data.Value = value;

        data.OnTranceChanged?.Invoke(value);
    }

    // =============================================================
    // GAIN
    // =============================================================

    public static void GainTrance(Player player, int amount)
    {
        if (amount <= 0)
            return;

        if (player.Creature.HasPower<TrancePower>())
            return;

        SetTrance(
            player,
            GetTrance(player) + amount);
    }

    // =============================================================
    // SPEND
    // =============================================================

    public static void SpendTrance(Player player, int amount)
    {
        if (amount <= 0)
            return;

        SetTrance(
            player,
            GetTrance(player) - amount);
    }

    // =============================================================
    // TRANCE READY
    // =============================================================

    public static async Task CheckTranceReady(
        Creature owner,
        PlayerChoiceContext? choiceContext,
        Creature? source,
        CardModel? card)
    {
        bool isFull = IsFull(owner.Player);

        bool alreadyReady =
            owner.HasPower<TranceReadyPower>();

        bool isTranceActive =
            owner.HasPower<TrancePower>();

        // Do not apply Ready while transformed.
        bool shouldBeReady =
            isFull && !isTranceActive;

        if (shouldBeReady && !alreadyReady)
        {
            await PowerCmd.Apply<TranceReadyPower>(
                choiceContext,
                owner,
                1m,
                source,
                card,
                false);
        }
        else if (!shouldBeReady && alreadyReady)
        {
            await PowerCmd.Remove<TranceReadyPower>(
                owner);
        }
    }

    // =============================================================
    // RESET
    // =============================================================

    public static void Reset(Player player)
    {
        SetTrance(player, 0);
    }
}