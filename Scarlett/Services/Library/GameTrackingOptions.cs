using Scarlett.Models;
using System;
using System.Collections.Concurrent;
using System.IO;

namespace Scarlett.Services.Library
{
    internal static class GameTrackingOptions
    {
        private static readonly object SettingsGate = new();
        private static readonly ConcurrentDictionary<string, DateTime> SessionStarts = new(StringComparer.OrdinalIgnoreCase);

        internal static GameTrackingPreferences Get(Game game)
        {
            lock (SettingsGate)
            {
                if (!SettingsStore.Data.GameTracking.TryGetValue(game.Key, out var saved))
                    return new GameTrackingPreferences();
                return Copy(saved);
            }
        }

        internal static void Set(Game game, GameTrackingPreferences preferences)
        {
            lock (SettingsGate)
            {
                var saved = SettingsStore.Data.GameTracking;
                if (preferences.Mode == GameTrackingMode.Default
                    && string.IsNullOrWhiteSpace(preferences.TrackingPath)
                    && preferences.InitialTrackingDelayMs == 0
                    && preferences.TrackingFrequencyMs == 2000)
                    saved.Remove(game.Key);
                else
                    saved[game.Key] = Copy(preferences);
                SettingsStore.Save();
            }
        }

        internal static bool Remove(Game game)
        {
            lock (SettingsGate)
            {
                bool removed = SettingsStore.Data.GameTracking.Remove(game.Key);
                if (removed) SettingsStore.Save();
                return removed;
            }
        }

        private static GameTrackingPreferences Copy(GameTrackingPreferences source) => new()
        {
            Mode = source.Mode == GameTrackingMode.Folder ? GameTrackingMode.Folder : GameTrackingMode.Default,
            TrackingPath = SettingsStore.Clean(source.TrackingPath),
            InitialTrackingDelayMs = GameTrackingRules.IsValidInitialDelay(source.InitialTrackingDelayMs) ? source.InitialTrackingDelayMs : 0,
            TrackingFrequencyMs = GameTrackingRules.IsValidFrequency(source.TrackingFrequencyMs) ? source.TrackingFrequencyMs : 2000,
        };

        internal static string? Folder(Game game)
        {
            var preferences = Get(game);
            var path = preferences.TrackingPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                if (game.LaunchKind == LaunchKind.Exe)
                {
                    var target = game.LaunchTarget;
                    if (LaunchIdentity.IsShortcut(target)) target = GameIdentity.ResolveShortcut(target) ?? "";
                    return GameTrackingRules.ExecutableFolder(target);
                }
                else path = GameIdentity.Folder(game);
            }
            return GameTrackingRules.TryNormalizeFolder(path, out var normalized) ? normalized : null;
        }

        internal static void BeginSession(Game game, DateTime startedAt) => SessionStarts[game.Key] = startedAt;
        internal static void EndSession(Game game) => SessionStarts.TryRemove(game.Key, out _);

        internal static bool IsReady(Game game, DateTime now)
        {
            var delay = Get(game).InitialTrackingDelayMs;
            if (!SessionStarts.TryGetValue(game.Key, out var startedAt)) return true;
            if (!GameTrackingRules.IsDelayElapsed(startedAt, delay, now)) return false;
            SessionStarts.TryRemove(game.Key, out _);
            return true;
        }
    }

}
