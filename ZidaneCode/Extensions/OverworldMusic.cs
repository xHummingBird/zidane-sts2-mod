using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace Zidane.ZidaneCode.Extensions;

public static class OverworldMusic
{
    // ============================================================
    // CONFIGURATION
    // ============================================================

    private const float FadeDuration = 1.5f;

    private const float RestartThreshold = 15f;

    // Change these for your actual music.
    private sealed record MusicTrack(
        string Path,
        float VolumeDb,
        float LoopPoint);

    private static readonly MusicTrack Act1 =
        new(
            "res://Zidane/music/125 Crossing Those Hills.mp3",
            5f,
            20f);

    private static readonly MusicTrack Act2 =
        new(
            "res://Zidane/music/R09.mp3",
            -8f,
            5f);

    private static readonly MusicTrack Act3 =
        new(
            "res://Zidane/music/413 Place of Memory.mp3",
            5f,
            30f);

    // ============================================================
    // STATE
    // ============================================================

    private static AudioStreamPlayer? _player;

    private static Tween? _fadeTween;

    private static MusicTrack? _currentTrack;

    private static int _currentAct = -1;

    private static bool _wasPausedForCombat;

    private static bool _subscribed;

    // ============================================================
    // PLAYER CHECK
    // ============================================================

    private static bool CanPlay()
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
    // TRACK SELECTION
    // ============================================================

    private static MusicTrack GetTrack(int actIndex)
    {
        return actIndex switch
        {
            0 => Act1,
            1 => Act2,
            _ => Act3
        };
    }

    // ============================================================
    // VOLUME
    // ============================================================

    private static float GetTargetVolume()
    {
        float bgmVolume =
            SaveManager.Instance?
                .SettingsSave?
                .VolumeBgm ?? 1f;

        if (bgmVolume <= 0f)
            return -80f;

        float baseVolume =
            _currentTrack?.VolumeDb ?? 0f;

        float linear =
            Mathf.DbToLinear(baseVolume) *
            bgmVolume;

        return Mathf.LinearToDb(
            Math.Max(linear, 0.0001f));
    }

    public static void RefreshVolume()
    {
        if (_player == null ||
            !GodotObject.IsInstanceValid(_player))
            return;

        if (_fadeTween != null &&
            GodotObject.IsInstanceValid(_fadeTween) &&
            _fadeTween.IsRunning())
            return;

        _player.VolumeDb = GetTargetVolume();
    }

    // ============================================================
    // START / CHANGE ACT
    // ============================================================

    public static void UpdateTrack()
    {
        if (!CanPlay())
        {
            Stop();
            return;
        }

        var state =
            RunManager.Instance.DebugOnlyGetState();

        if (state == null)
            return;

        int actIndex = state.CurrentActIndex;

        if (_currentAct == actIndex &&
            _player != null &&
            GodotObject.IsInstanceValid(_player))
            return;

        StopPlayer();

        _currentAct = actIndex;

        _currentTrack = GetTrack(actIndex);

        AudioStream? stream =
            GD.Load<AudioStream>(_currentTrack.Path);

        if (stream == null)
        {
            GD.PrintErr(
                $"Failed to load overworld music: " +
                _currentTrack.Path);

            _currentAct = -1;
            _currentTrack = null;
            return;
        }

        // Normal looping from the beginning.
        if (stream is AudioStreamMP3 mp3)
            mp3.Loop = true;

        var player = new AudioStreamPlayer
        {
            Name = "ZidaneOverworldMusic",

            Stream = stream,

            Bus = "Master",

            VolumeDb = GetTargetVolume()
        };

        Node? parent = NRun.Instance;

        if (parent == null)
            parent = NGame.Instance;

        if (parent == null)
        {
            player.QueueFree();
            return;
        }

        parent.AddChild(player);

        _player = player;

        player.Play();

        _wasPausedForCombat = false;

        GD.Print(
            $"Playing Zidane overworld music: " +
            _currentTrack.Path);
    }

    // ============================================================
    // PAUSE FOR COMBAT
    // ============================================================

    public static void Pause()
    {
        if (_player == null ||
            !GodotObject.IsInstanceValid(_player))
            return;

        if (_player.StreamPaused)
            return;

        StopFade();

        _player.StreamPaused = true;

        _wasPausedForCombat = true;
    }

    // ============================================================
    // RESUME AFTER COMBAT
    // ============================================================

    public static void Resume()
    {
        if (!CanPlay())
            return;

        UpdateTrack();

        if (_player == null ||
            !GodotObject.IsInstanceValid(_player))
            return;

        // Only perform the special resume logic after combat.
        if (!_wasPausedForCombat)
            return;

        StopFade();

        float position =
            _player.GetPlaybackPosition();

        float length =
            (float)(_player.Stream?.GetLength() ?? 0);

        float remaining =
            length - position;

        // Only jump to the loop point when leaving combat
        // and the track is near its end.
        if (length > 0f &&
            remaining <= RestartThreshold &&
            _currentTrack != null)
        {
            float loopPoint =
                Math.Clamp(
                    _currentTrack.LoopPoint,
                    0f,
                    Math.Max(0f, length - 1f));

            _player.Seek(loopPoint);
        }

        _player.VolumeDb = -80f;

        _player.StreamPaused = false;

        _wasPausedForCombat = false;

        _fadeTween = _player.CreateTween();

        _fadeTween.TweenProperty(
            _player,
            "volume_db",
            GetTargetVolume(),
            FadeDuration);

        GD.Print(
            "Resumed Zidane overworld music.");
    }

    // ============================================================
    // FADE CLEANUP
    // ============================================================

    private static void StopFade()
    {
        if (_fadeTween != null &&
            GodotObject.IsInstanceValid(_fadeTween))
        {
            _fadeTween.Kill();
        }

        _fadeTween = null;
    }

    // ============================================================
    // STOP PLAYER
    // ============================================================

    private static void StopPlayer()
    {
        StopFade();

        var player = _player;

        _player = null;

        if (player == null ||
            !GodotObject.IsInstanceValid(player))
            return;

        player.Stop();
        player.QueueFree();
    }

    // ============================================================
    // CLEANUP
    // ============================================================

    public static void Stop()
    {
        StopPlayer();

        _currentTrack = null;
        _currentAct = -1;
        _wasPausedForCombat = false;
    }

    // ============================================================
    // RUN EVENTS
    // ============================================================

    public static void Initialize()
    {
        if (_subscribed)
            return;

        var manager = RunManager.Instance;

        manager.RoomEntered += OnRoomEntered;
        manager.ActEntered += OnActEntered;

        _subscribed = true;

        UpdateTrack();
        OnRoomEntered();
    }

    private static void OnActEntered()
    {
        if (!CanPlay())
            return;

        UpdateTrack();
        OnRoomEntered();
    }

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

        UpdateTrack();

        RoomType roomType =
            state.CurrentRoom.RoomType;

        if (roomType.IsCombatRoom())
        {
            Pause();
            return;
        }

        // Exploration room.
        Resume();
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
    typeof(NRun),
    "_Ready")]
public static class ZidaneOverworldInitializePatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        OverworldMusic.Initialize();
    }
}

// ================================================================
// SAVE & QUIT / RUN CLEANUP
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