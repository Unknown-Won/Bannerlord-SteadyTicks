# Changelog

## 1.0.6

- Slow Down Distant AI now installs its patch only while the setting is on. With default settings Steady Ticks patches 11 game methods, and no longer appears in crash reports from the game's hourly AI.

## 1.0.5

- The profiler's timing patches are now installed only while Enable Profiler is on. With the profiler off, Steady Ticks patches far fewer game methods (12 instead of 39), so it shows up in far fewer crash reports for crashes it has nothing to do with.
- All texts in the settings can now be translated (see TRANSLATING.md).

## 1.0.4

- Slow Down Distant AI: parties that a quest is using are never slowed, even when the quest lets them make their own decisions.
- Settings: the Spread Hourly and Daily Ticks hint no longer says other mods always run on the hour.

## 1.0.3

- Built for Bannerlord v1.5.7, and still works on v1.4.8. No changes in how the mod works.

## 1.0.2

- Spread ticks: when a mod object removes its hourly, daily or weekly listener (for example a quest that just ended), a copy already waiting in the queue no longer runs afterwards. The game skips removed listeners at once, and Steady Ticks now does the same.
- Hero healing: a hero who moves to another clan while outside a party is now healed for exactly the hours since the last heal, instead of up to 4 hours too many or too few.
- Profiler: listeners that their owners removed (ended quests, destroyed parties) are no longer kept in memory while the profiler is on.

## 1.0.1

- Hero healing: a hero who joins or leaves a party between two 4-hour heals now gets exactly the hours spent outside a party, instead of all or nothing.

## 1.0.0

First public release.

- Spread the game's hourly, daily and weekly tick listeners over the following frames, finishing within the same in-game hour and before saves.
- Spread other mods' tick listeners too (on by default), with a per-mod opt-out page in MCM.
- Learned per-listener costs: heavy listeners get their own frame; the budget grows when needed to finish before the next hour.
- Heroes outside a party heal every 4 hours by 4 hours' worth.
- Optional: slower routine rethinks for parties far outside the player's sight.
- Optional profiler: FPS, campaign systems, every event listener by mod, world growth and memory, session summaries.
- No files are written unless the profiler is on or something goes wrong.
