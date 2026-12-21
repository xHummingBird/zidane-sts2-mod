using System;
using MegaCrit.Sts2.Core.Commands;

namespace Zidane.ZidaneCode.Extensions;

public static class AudioHelper
{
    private static readonly Random rng = new Random();

    private const float VoiceVolume = 0.8f;

    // =============================================================
    // VOICE CONFIGURATION
    // =============================================================

    private static bool VoiceEnabled =>
        ZidaneConfig.EnableVoice;

    private static string VoiceFolder()
    {
        return ZidaneConfig.Voice switch
        {
            VoiceLanguage.Japanese => "jp",
            _ => "eng"
        };
    }

    private static string GetVoicePath(string fileName)
    {
        return $"res://Zidane/sounds/{VoiceFolder()}/{fileName}";
    }

    // =============================================================
    // VOICE POOLS
    // =============================================================
    private static readonly string[] attackSfx =
    {
        "attack (1).wav",
        "attack (2).wav",
        "attack (3).wav",
        "attack (4).wav",
        "attack (5).wav",
        "attack (6).wav"
    };

    private static readonly string[] phraseSfx =
    {
        "phrase (1).wav",
        "phrase (2).wav",
        "phrase (3).wav",
        "phrase (4).wav",
        "phrase (5).wav",
        "phrase (6).wav",
        "phrase (7).wav",
        "phrase (8).wav",
        "phrase (9).wav",
        "phrase (10).wav",
        "phrase (11).wav",
        "phrase (12).wav",
        "phrase (13).wav",
        "phrase (14).wav",
    };

    private static readonly string[] damagedSfx =
    {
        "hit-low (1).wav",
        "hit-low (2).wav",
        "hit-low (3).wav",
    };

    private static readonly string[] highDamagedSfx =
    {
        "hit-high (1).wav",
        "hit-high (2).wav",
        "hit-high (3).wav",
    };

    private static readonly string[] criticalDamagedSfx =
    {
        "hit-critical (1).wav",
        "hit-critical (2).wav",
        "hit-critical (3).wav",
    };

    private static readonly string[] tidalFlameSfx =
    {
        "tidal_flame_1.wav",
        "tidal_flame_2.wav",
        "tidal_flame_3.wav",
    };

    private static readonly string[] tranceSfx =
    {
        "trance_1.wav",
        "trance_2.wav",
        "trance_3.wav",
        "trance_4.wav",
        "trance_5.wav",
        "steal (3).wav",
    };
    

    private static readonly string[] victorySfx =
    {
        "victory (1).wav",
        "victory (2).wav",
        "victory (3).wav",
        "victory (4).wav",
    };
    
    private static readonly string[] stealSfx =
    {
        "steal (1).wav",
        "steal (2).wav",
        "steal (4).wav",
        "steal (5).wav",
        "steal (6).wav",
        "steal (7).wav",
        "steal (8).wav",
    };

    private static readonly string[] gameoverSfx =
    {
        "gameover (1).wav",
        "gameover (2).wav",
    };

    // =============================================================
    // DIRECT VOICE PLAYBACK
    // =============================================================

    public static void PlayVoice(string fileName)
    {
        if (!VoiceEnabled)
            return;

        if (string.IsNullOrWhiteSpace(fileName))
            return;

        SfxCmd.Play(
            GetVoicePath(fileName),
            VoiceVolume);
    }

    // =============================================================
    // RANDOM VOICE PLAYBACK
    // =============================================================

    public static void PlayRandom(string[] pool)
    {
        if (!VoiceEnabled)
            return;

        if (pool == null || pool.Length == 0)
            return;

        int index = rng.Next(pool.Length);

        SfxCmd.Play(
            GetVoicePath(pool[index]),
            VoiceVolume);
    }
    
    // =============================================================
    // ATTACK
    // =============================================================

    public static void PlayRandomAttack()
    {
        PlayRandom(attackSfx);
    }

    // =============================================================
    // MAGIC
    // =============================================================

    public static void PlayRandomPhrase()
    {
        PlayRandom(phraseSfx);
    }

    // =============================================================
    // BUFF
    // =============================================================

    public static void PlayRandomTidalFlame()
    {
        PlayRandom(tidalFlameSfx);
    }

    // =============================================================
    // DAMAGED
    // =============================================================

    public static void PlayRandomDamaged()
    {
        PlayRandom(damagedSfx);
    }

    // =============================================================
    // HIGH DAMAGE
    // =============================================================

    public static void PlayRandomDamagedHigh()
    {
        PlayRandom(highDamagedSfx);
    }

    // =============================================================
    // CRITICAL DAMAGE
    // =============================================================

    public static void PlayRandomDamagedCritical()
    {
        PlayRandom(criticalDamagedSfx);
    }

    public static void PlayRandomTrance()
    {
        PlayRandom(tranceSfx);
    }

    // =============================================================
    // VICTORY
    // =============================================================

    public static void PlayRandomVictory()
    {
        PlayRandom(victorySfx);
    }

    // =============================================================
    // GAME OVER
    // =============================================================

    public static void PlayRandomGameover()
    {
        PlayRandom(gameoverSfx);
    }
    
    public static void PlayRandomSteal()
    {
        PlayRandom(stealSfx);
    }
}