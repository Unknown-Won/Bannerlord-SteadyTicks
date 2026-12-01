using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace SteadyTicks
{
    public sealed class Settings : AttributeGlobalSettings<Settings>
    {
        public override string Id => "SteadyTicks_v1";
        public override string DisplayName => "Steady Ticks";
        public override string FolderName => "SteadyTicks";
        public override string FormatType => "json";

        private const string Spread = "{=SteadyTicks_GroupSpread}Spread Ticks";
        private const string Distant = "{=SteadyTicks_GroupDistant}Distant AI";
        private const string LessOften = "{=SteadyTicks_GroupLessOften}Less Frequent Work";
        private const string Profiler = "{=SteadyTicks_GroupProfiler}Profiler";

        [SettingPropertyBool("{=SteadyTicks_SpreadTicks}Spread Hourly and Daily Ticks", Order = 0, RequireRestart = false,
            HintText = "{=SteadyTicks_SpreadTicksHint}Runs the game's own hourly, daily and weekly tick work over the next frames instead of all in one frame. Other mods follow 'Spread Other Mods Too'. [ Default: ON ]")]
        [SettingPropertyGroup(Spread, GroupOrder = 0)]
        public bool SpreadTicks { get; set; } = true;

        [SettingPropertyFloatingInteger("{=SteadyTicks_TimePerFrame}Time Per Frame (ms)", 0.5f, 8f, "0.0", Order = 1, RequireRestart = false,
            HintText = "{=SteadyTicks_TimePerFrameHint}How much spread-out tick work may run in one frame. More is used when needed to finish before the next in-game hour. A listener that alone takes longer gets a frame to itself. [ Default: 2.0 ]")]
        [SettingPropertyGroup(Spread, GroupOrder = 0)]
        public float SpreadBudgetMs { get; set; } = 2f;

        [SettingPropertyBool("{=SteadyTicks_SpreadAllMods}Spread Other Mods Too", Order = 2, RequireRestart = false,
            HintText = "{=SteadyTicks_SpreadAllModsHint}Also spread other mods' hourly, daily and weekly work. It still runs once per tick, within the same in-game hour. To keep a mod exactly on the hour, untick it on the 'Steady Ticks: Mods' page (shown once a campaign is loaded). [ Default: ON ]")]
        [SettingPropertyGroup(Spread, GroupOrder = 0)]
        public bool SpreadAllMods { get; set; } = true;

        [SettingPropertyBool("{=SteadyTicks_HealHeroes}Heal Heroes Every 4 Hours", Order = 0, RequireRestart = false,
            HintText = "{=SteadyTicks_HealHeroesHint}Heroes outside a party heal every 4 hours by 4 hours' worth instead of every hour. Same healing per day. [ Default: ON ]")]
        [SettingPropertyGroup(LessOften, GroupOrder = 2)]
        public bool HealHeroesEvery4Hours { get; set; } = true;

        [SettingPropertyBool("{=SteadyTicks_DistantAi}Slow Down Distant AI", Order = 0, RequireRestart = false,
            HintText = "{=SteadyTicks_DistantAiHint}Parties well outside your sight rethink their plans less often. Nearby parties, armies, battles and sieges are never slowed. [ Default: OFF ]")]
        [SettingPropertyGroup(Distant, GroupOrder = 1)]
        public bool ThrottleDistantAi { get; set; } = false;

        [SettingPropertyInteger("{=SteadyTicks_RethinkSlowdown}Rethink Slowdown", 2, 4, "x0", Order = 1, RequireRestart = false,
            HintText = "{=SteadyTicks_RethinkSlowdownHint}How many times less often distant parties rethink. The game rethinks every 6 hours, so x2 means every 12 hours. [ Default: x2 ]")]
        [SettingPropertyGroup(Distant, GroupOrder = 1)]
        public int RethinkSlowdown { get; set; } = 2;

        [SettingPropertyFloatingInteger("{=SteadyTicks_SafetyMargin}Safety Margin (hours)", 0f, 24f, "0", Order = 2, RequireRestart = false,
            HintText = "{=SteadyTicks_SafetyMarginHint}A party counts as distant only if it could not reach your sight range within this many in-game hours, using both parties' current speeds. [ Default: 12 ]")]
        [SettingPropertyGroup(Distant, GroupOrder = 1)]
        public float MarginHours { get; set; } = 12f;

        [SettingPropertyBool("{=SteadyTicks_IncludeYourClan}Include Your Clan", Order = 3, RequireRestart = false,
            HintText = "{=SteadyTicks_IncludeYourClanHint}Also slow down your own clan's distant parties. [ Default: OFF ]")]
        [SettingPropertyGroup(Distant, GroupOrder = 1)]
        public bool ThrottlePlayerClan { get; set; } = false;

        [SettingPropertyBool("{=SteadyTicks_EnableProfiler}Enable Profiler", Order = 0, RequireRestart = false,
            HintText = "{=SteadyTicks_EnableProfilerHint}Writes FPS and campaign map timings to SteadyTicks.log and SteadyTicks.profile.csv in the game's ModLogs folder. [ Default: OFF ]")]
        [SettingPropertyGroup(Profiler, GroupOrder = 3)]
        public bool EnableProfiler { get; set; } = false;

        [SettingPropertyInteger("{=SteadyTicks_ReportEvery}Report Every (seconds)", 5, 60, "0", Order = 1, RequireRestart = false,
            HintText = "{=SteadyTicks_ReportEveryHint}Real seconds of map time per profiler report. [ Default: 10 ]")]
        [SettingPropertyGroup(Profiler, GroupOrder = 3)]
        public int ProfilerWindowSeconds { get; set; } = 10;

        /// <summary>Cached instance. MCM keeps the same object for the whole session.</summary>
        internal static Settings Current { get; private set; } = new();

        internal static void Load()
        {
            try
            {
                Current = Instance ?? Current;
            }
            catch (System.Exception e)
            {
                Log.Error("Settings", e);
            }
        }
    }
}
