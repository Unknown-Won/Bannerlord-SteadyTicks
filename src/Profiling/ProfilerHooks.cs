using System;

using HarmonyLib;

namespace SteadyTicks.Profiling
{
    /// <summary>
    /// The profiler's timing patches exist only while the profiler is on. They sit on core campaign map methods (the map
    /// frame, the campaign tick, battles, sieges), so leaving them in place while the profiler is off would put Steady Ticks
    /// in the stack trace of nearly every campaign map crash. They use their own Harmony id, so removing them never touches
    /// the mod's other patches on the same methods.
    /// </summary>
    internal static class ProfilerHooks
    {
        internal const string HarmonyId = "steadyticks.bannerlord.profiler";

        private static Harmony? _harmony;

        public static bool Installed { get; private set; }

        /// <summary>Every timing patch. Also called by tools\PatchCheck with its own Harmony instance to check the targets.</summary>
        internal static void Apply(Harmony harmony)
        {
            ProfilerPatches.Apply(harmony);
            ListenerProfiler.Apply(harmony);
        }

        public static void Set(bool on)
        {
            if (on == Installed)
            {
                return;
            }

            try
            {
                _harmony ??= new Harmony(HarmonyId);
                if (on)
                {
                    Apply(_harmony);
                }
                else
                {
                    _harmony.UnpatchAll(HarmonyId);
                }

                Installed = on;
                Log.Write(on ? "Profiler: timing patches installed" : "Profiler: timing patches removed");
            }
            catch (Exception e)
            {
                Log.Error("Profiler: timing patches", e);
            }
        }
    }
}
