using BaseLib.Config;

namespace Zidane.ZidaneCode.Extensions;

public enum VoiceLanguage
{
    English,
    Japanese
}

public sealed class ZidaneConfig : SimpleModConfig
{
    [ConfigSection("Audio")]
    public static bool EnableCustomBattleMusic { get; set; } = true;

    public static bool EnableCustomOverworldMusic { get; set; } = true;

    public static bool EnableCustomVictoryMusic { get; set; } = true;

    public static bool EnableCustomGameOverMusic { get; set; } = true;

    public static bool EnableVoice { get; set; } = true;

    [ConfigSection("Voice")]
    public static VoiceLanguage Voice { get; set; } = VoiceLanguage.Japanese;
}