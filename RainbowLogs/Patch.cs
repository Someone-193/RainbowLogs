using System;
using HarmonyLib;

namespace RainbowLogs
{
    [HarmonyPatch(typeof(ServerConsole))]
    public class Patch
    {
        private static readonly Random Random = new();

        [HarmonyPatch(nameof(ServerConsole.PrintFormattedString))]
        [HarmonyPrefix]
        public static void Prefix2(ref ConsoleColor defaultColor) => defaultColor = (ConsoleColor)Random.Next(0, 16);

        [HarmonyPatch(nameof(ServerConsole.PrintOnOutputs))]
        [HarmonyPrefix]
        public static void Prefix1(ref ConsoleColor color) => color = (ConsoleColor)Random.Next(0, 16);
    }
}