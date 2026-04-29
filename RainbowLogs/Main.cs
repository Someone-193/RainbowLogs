using System;
using HarmonyLib;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;
using LabApi.Loader.Features.Plugins.Enums;

namespace RainbowLogs
{
    public class Main : Plugin
    {
        public static Harmony Harmony { get; private set; } = null!;

        public override string Name => "Rainbow Logs";

        public override string Description => "Makes your logs rainbow!";

        public override string Author => "@Someone";

        public override Version Version { get; } = new(1, 0, 0);

        public override Version RequiredApiVersion { get; } = new Version(LabApiProperties.CompiledVersion);

        public override LoadPriority Priority => LoadPriority.Highest;

        public override void Enable()
        {
            Harmony = new Harmony("@Someone.RainbowLogs");
            Harmony.PatchAll();
        }

        public override void Disable()
        {
            Harmony.UnpatchAll();
        }
    }
}