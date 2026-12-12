using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Zidane.ZidaneCode.Extensions;

public static class ZidaneAssets
{
    private static PackedScene? _zidaneScene;
    private static PackedScene? _vfxScene;

    private const string ZidaneScenePath = "res://Zidane/scenes/zidane.tscn";
    private const string VfxPath = "res://Zidane/scenes/vfx.tscn";
    
    
    public static bool IsZidaneInRun(IRunState runState)
    {
        return runState?.Players?.Any(
            p => p?.Character is Zidane.ZidaneCode.Character.Zidane
        ) ?? false;
    }

    public static PackedScene? ZidaneScene
    {
        get
        {
            _zidaneScene = LoadOrReload(_zidaneScene, ZidaneScenePath, "Zidane scene");
            return _zidaneScene;
        }
    }

    public static PackedScene? VfxScene
    {
        get
        {
            _vfxScene = LoadOrReload(_vfxScene, VfxPath, "VFX");
            return _vfxScene;
        }
    }
    
    private static PackedScene? LoadOrReload(PackedScene? cachedScene, string path, string label)
    {
        if (cachedScene != null && GodotObject.IsInstanceValid(cachedScene))
            return cachedScene;

        GD.Print($"ZidaneAssets: Loading {label} from {path}");

        var scene = GD.Load<PackedScene>(path);

        if (scene == null)
        {
            GD.PrintErr($"ZidaneAssets: FAILED to load {label}: {path}");
            return null;
        }

        GD.Print($"ZidaneAssets: Loaded {label}");
        return scene;
    }

    public static void EnsurePreloaded()
    {
        _ = ZidaneScene;
        _ = VfxScene;

        GD.Print("ZidaneAssets: EnsurePreloaded finished");
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterActEntered))]
public static class ZidaneAfterActEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Zidane)
        //     return;
        if (!ZidaneAssets.IsZidaneInRun(runState))
            return;
        
        GD.Print("AfterActEntered: Zidane detected → preloading");

        ZidaneAssets.EnsurePreloaded();
    }
}


[HarmonyPatch(typeof(Hook), nameof(Hook.AfterRoomEntered))]
public static class ZidaneAfterRoomEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState, AbstractRoom room)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Zidane)
        //     return;
        if (!ZidaneAssets.IsZidaneInRun(runState))
            return;
        
        GD.Print($"AfterRoomEntered: Zidane detected → preloading. Room = {room.GetType().Name}");

        ZidaneAssets.EnsurePreloaded();
    }
}
