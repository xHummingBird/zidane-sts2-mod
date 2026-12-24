using System.Reflection;
using BaseLib.Config;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib.Audio;
using Zidane.ZidaneCode.Extensions;

namespace Zidane.ZidaneCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "Zidane";

    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        Harmony harmony = new(ModId);

        var assembly = Assembly.GetExecutingAssembly();

        Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);

        // ========================================================
        // FMOD REGISTRATION
        // ========================================================

        FmodStudioDeferredBankRegistration.RegisterBank(
            "res://Zidane/audio/fmod/ZidaneMusic.bank");

        FmodStudioDeferredBankRegistration.RegisterStudioGuidMappings(
            "res://Zidane/audio/fmod/GUIDs.txt");

        // ========================================================
        // HARMONY
        // ========================================================

        harmony.PatchAll();

        // ========================================================
        // CONFIG
        // ========================================================

        ModConfigRegistry.Register(
            ModId,
            new ZidaneConfig());
    }
}