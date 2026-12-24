using System;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using Zidane.ZidaneCode.Relics;

namespace Zidane.ZidaneCode.Mechanics;

public class CritManager
{
    private static ZidaneRelicBase? FindZidaneRelic(Player player)
    {
        return player.Relics
            .OfType<ZidaneRelicBase>()
            .FirstOrDefault();
    }

    public static decimal GetCritical(Player player)
    {
        var relic = FindZidaneRelic(player);

        if (relic == null)
            return 0;

        return relic.CurrentCritChance;
    }

    // public static void AddCriticalChance(Player player, int amount)
    // {
    //     if (amount <= 0)
    //         return;
    //
    //     FindZidaneRelic(player)?.AddCriticalChance(amount);
    // }
    //
    // public static void RemoveCriticalChance(Player player, int amount)
    // {
    //     if (amount <= 0)
    //         return;
    //
    //     FindZidaneRelic(player)?.RemoveCriticalChance(amount);
    // }
    //
    // public static void RemoveCriticalChance(Player player, decimal amount)
    // {
    //     if (amount <= 0)
    //         return;
    //
    //     FindZidaneRelic(player)?.RemoveCriticalChance(amount);
    // }

    public static void AddCriticalDamage(Player player, decimal amount)
    {
        if (amount <= 0)
            return;

        FindZidaneRelic(player)?.AddCriticalDamage(amount);
    }

    public static void ResetCriticalBonuses(Player player)
    {
        FindZidaneRelic(player)?.ResetCriticalBonuses();
    }
}