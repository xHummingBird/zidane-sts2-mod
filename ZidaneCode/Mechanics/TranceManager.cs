using MegaCrit.Sts2.Core.Entities.Players;

namespace Zidane.ZidaneCode.Mechanics;

public static class TranceManager
{
    public class TranceData
    {
        public int Value;
        public Action<int>? OnTranceChanged;
    }

    private static readonly Dictionary<Player, TranceData> _data = new();

    private const int MaxTrance = 100;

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

    public static int GetTrance(Player player)
    {
        return GetData(player).Value;
    }

    public static void SetTrance(Player player, int value)
    {
        var data = GetData(player);
        int oldValue = data.Value;
        
        value = Math.Max(0, Math.Min(value, MaxTrance));

        if (data.Value == value)
            return;

        data.Value = value;
        
        data.OnTranceChanged?.Invoke(value);
    }
    
    public static void GainTrance(Player player, int amount)
    {
        SetTrance(player, GetTrance(player) + amount);
    }

    public static void SpendTrance(Player player, int amount)
    {
        SetTrance(player, GetTrance(player) - amount);
    }

    public static bool IsFull(Player player)
    {
        return GetTrance(player) >= MaxTrance;
    }

    public static TranceData GetDataForUI(Player player)
    {
        return GetData(player);
    }

    public static void Reset(Player player)
    {
        SetTrance(player, 0);
    }
}