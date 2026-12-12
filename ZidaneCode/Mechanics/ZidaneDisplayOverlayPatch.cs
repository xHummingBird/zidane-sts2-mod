using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Zidane.ZidaneCode.Mechanics;

[HarmonyPatch(
    typeof(NEnergyCounter),
    nameof(NEnergyCounter._Ready))]
public static class ZidaneDisplayOverlayPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        NEnergyCounter __instance)
    {
        if (__instance == null)
            return;

        if (!GodotObject.IsInstanceValid(__instance))
            return;

        var state =
            CombatManager.Instance?.DebugOnlyGetState();

        Player? player =
            state?.Players.FirstOrDefault(
                p => LocalContext.IsMe(p));

        if (player?.Character is not Character.Zidane)
            return;

        if (__instance.GetNodeOrNull<TranceDisplay>(
                "TranceDisplay") == null)
        {
            __instance.AddChild(
                new TranceDisplay
                {
                    Name = "TranceDisplay"
                });
        }

        if (__instance.GetNodeOrNull<GilDisplay>(
                "GilDisplay") == null)
        {
            __instance.AddChild(
                new GilDisplay
                {
                    Name = "GilDisplay"
                });
        }

        if (__instance.GetNodeOrNull<CritDisplay>(
                "CritDisplay") == null)
        {
            __instance.AddChild(
                new CritDisplay
                {
                    Name = "CritDisplay"
                });
        }
    }
}