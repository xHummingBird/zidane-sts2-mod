using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Audio;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using STS2RitsuLib.Audio;

namespace Zidane.ZidaneCode.Extensions;

public static class OverworldMusic
{
    // ============================================================
    // FMOD EVENTS
    // ============================================================

    private const string Act1 =
        "event:/music/zidane/act1";

    private const string Act2 =
        "event:/music/zidane/act2";

    private const string Act3 =
        "event:/music/zidane/act3";

    // ============================================================
    // STATE
    // ============================================================

    private static GodotObject? _event;
    private static GodotObject? _fmodServer;

    private static int _currentAct = -1;

    private static bool _paused;
    private static bool _subscribed;

    public static bool IsActive =>
        _event != null &&
        GodotObject.IsInstanceValid(_event);

    public static bool IsPlaying =>
        IsActive && !_paused;

    // ============================================================
    // LOCAL PLAYER CHECK
    // ============================================================

    public static bool CanPlay()
    {
        if (!ZidaneConfig.EnableCustomOverworldMusic)
            return false;

        var manager = RunManager.Instance;

        if (!manager.IsInProgress ||
            manager.IsCleaningUp)
            return false;

        var state = manager.DebugOnlyGetState();

        if (state == null)
            return false;

        var player = LocalContext.GetMe(state);

        return player?.Character is Character.Zidane;
    }

    // ============================================================
    // FMOD SERVER
    // ============================================================

    private static GodotObject? GetServer()
    {
        if (_fmodServer != null &&
            GodotObject.IsInstanceValid(_fmodServer))
        {
            return _fmodServer;
        }

        _fmodServer =
            Engine.GetSingleton("FmodServer");

        return _fmodServer;
    }

    // ============================================================
    // TRACK SELECTION
    // ============================================================

    private static string GetTrack(int actIndex)
    {
        return actIndex switch
        {
            0 => Act1,
            1 => Act2,
            _ => Act3
        };
    }

    // ============================================================
    // CREATE FMOD EVENT
    // ============================================================

    private static bool CreateEvent(int actIndex)
    {
        string path = GetTrack(actIndex);

        GodotObject? instance =
            FmodStudioEventInstances.TryCreate(path);

        if (instance == null)
        {
            GD.PrintErr(
                $"Zidane: Failed to create FMOD event: {path}");

            return false;
        }

        if (!FmodStudioEventInstances.TryStart(instance))
        {
            GD.PrintErr(
                $"Zidane: Failed to start FMOD event: {path}");

            FmodStudioEventInstances.TryRelease(instance);

            return false;
        }

        _event = instance;
        _currentAct = actIndex;
        _paused = false;

        GD.Print(
            $"Playing Zidane FMOD overworld: {path}");

        return true;
    }

    // ============================================================
    // PAUSE
    // ============================================================

    public static void Pause()
    {
        if (!IsActive || _paused)
            return;

        _event!.Call("set_paused", true);

        _paused = true;
    }

    // ============================================================
    // RESUME
    // ============================================================

    public static void Resume()
    {
        if (!CanPlay())
            return;

        if (!IsActive)
            return;

        if (!_paused)
            return;

        _event!.Call("set_paused", false);

        _paused = false;
    }

    // ============================================================
    // STOP FMOD EVENT
    // ============================================================

    private static void StopEvent()
    {
        GodotObject? instance = _event;

        _event = null;
        _currentAct = -1;
        _paused = false;

        if (instance == null ||
            !GodotObject.IsInstanceValid(instance))
        {
            return;
        }

        FmodStudioEventInstances.TryStop(
            instance,
            allowFadeOut: false);

        FmodStudioEventInstances.TryRelease(instance);
    }


    // ============================================================
    // CHANGE ACT
    // ============================================================

    public static bool UpdateTrack()
    {
        if (!CanPlay())
        {
            Stop();
            return false;
        }

        var state =
            RunManager.Instance.DebugOnlyGetState();

        if (state == null)
            return false;

        int actIndex = state.CurrentActIndex;

        if (IsActive && _currentAct == actIndex)
            return true;

        StopEvent();

        return CreateEvent(actIndex);
    }

    // ============================================================
    // VANILLA MUSIC CONTROL
    // ============================================================

    private static void SuppressVanilla()
    {
        BattleTheme.RefreshVanillaMusicStop();
    }

    private static void RestoreVanilla(
        RoomType roomType)
    {
        BattleTheme.ResumeVanillaMusic();

        NRunMusicController.Instance?
            .UpdateTrack(roomType);
    }

    // ============================================================
    // ROOM TRANSITIONS
    // ============================================================

    private static void OnRoomEntered()
    {
        if (!CanPlay())
        {
            Stop();
            return;
        }

        var state =
            RunManager.Instance.DebugOnlyGetState();

        if (state?.CurrentRoom == null)
            return;

        RoomType roomType =
            state.CurrentRoom.RoomType;

        // ========================================================
        // COMBAT
        // ========================================================

        if (roomType.IsCombatRoom())
        {
            Pause();
            return;
        }

        // ========================================================
        // SHOP / REST SITE
        // ========================================================

        if (roomType == RoomType.Shop ||
            roomType == RoomType.RestSite)
        {
            Pause();

            RestoreVanilla(roomType);

            return;
        }

        // ========================================================
        // EXPLORATION
        // ========================================================

        if (!UpdateTrack())
        {
            // Leave vanilla music alone if the custom event
            // cannot be created.
            BattleTheme.ResumeVanillaMusic();
            return;
        }

        SuppressVanilla();

        Resume();
    }

    // ============================================================
    // ACT TRANSITIONS
    // ============================================================

    private static void OnActEntered()
    {
        OnRoomEntered();
    }

    // ============================================================
    // PROCEED
    // ============================================================

    public static void OnProceed()
    {
        if (!CanPlay())
            return;

        var state =
            RunManager.Instance.DebugOnlyGetState();

        if (state?.CurrentRoom == null)
            return;

        RoomType roomType =
            state.CurrentRoom.RoomType;

        if (!roomType.IsCombatRoom())
            return;

        // BattleTheme's Proceed patch handles stopping
        // battle and victory music.

        if (!UpdateTrack())
            return;

        SuppressVanilla();

        Resume();
    }

    // ============================================================
    // INITIALIZATION
    // ============================================================

    public static void Initialize()
    {
        if (!_subscribed)
        {
            var manager = RunManager.Instance;

            manager.RoomEntered += OnRoomEntered;
            manager.ActEntered += OnActEntered;

            _subscribed = true;
        }

        // Synchronize immediately if a room is already loaded.
        var state =
            RunManager.Instance.DebugOnlyGetState();

        if (state?.CurrentRoom != null)
        {
            OnRoomEntered();
        }
    }

    // ============================================================
    // CLEANUP
    // ============================================================

    public static void Stop()
    {
        StopEvent();
    }

    public static void CleanUp()
    {
        if (_subscribed)
        {
            var manager = RunManager.Instance;

            manager.RoomEntered -= OnRoomEntered;
            manager.ActEntered -= OnActEntered;

            _subscribed = false;
        }

        Stop();
    }
}

// ================================================================
// RUN INITIALIZATION
// ================================================================

[HarmonyPatch(
    typeof(RunManager),
    nameof(RunManager.Launch))]
public static class ZidaneOverworldInitializePatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        OverworldMusic.Initialize();
    }
}

// ================================================================
// RUN CLEANUP
// ================================================================

[HarmonyPatch(
    typeof(RunManager),
    nameof(RunManager.CleanUp))]
public static class ZidaneOverworldCleanupPatch
{
    [HarmonyPrefix]
    public static void Prefix()
    {
        OverworldMusic.CleanUp();

        BattleTheme.Stop();
    }
}