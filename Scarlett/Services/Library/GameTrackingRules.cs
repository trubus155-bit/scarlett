using Scarlett.Models;
using System;
using System.IO;

namespace Scarlett.Services.Library
{
    internal enum FolderTrackingSplashAction
    {
        Keep,
        Dismiss,
        YieldToLauncher,
    }

    public static class GameTrackingRules
    {
        public static bool IsValidInitialDelay(int milliseconds) => milliseconds >= 0;
        public static bool IsValidFrequency(int milliseconds) => milliseconds > 0;
        public static bool IsDelayElapsed(DateTime startedAt, int delayMs, DateTime now) =>
            IsValidInitialDelay(delayMs) && now - startedAt >= TimeSpan.FromMilliseconds(delayMs);

        internal static FolderTrackingSplashAction GetFolderTrackingSplashAction(bool folderTracking,
            bool launchedProcessWindowVisible, TimeSpan elapsed, TimeSpan visibilityTimeout)
        {
            if (!folderTracking) return FolderTrackingSplashAction.Keep;
            if (launchedProcessWindowVisible) return FolderTrackingSplashAction.YieldToLauncher;
            return elapsed >= visibilityTimeout ? FolderTrackingSplashAction.Dismiss : FolderTrackingSplashAction.Keep;
        }

        public static bool TryNormalizeFolder(string? folder, out string normalized)
        {
            normalized = "";
            if (string.IsNullOrWhiteSpace(folder)) return false;
            try
            {
                var full = Path.GetFullPath(folder.Trim());
                if (!Directory.Exists(full)) return false;
                normalized = Path.TrimEndingDirectorySeparator(full);
                return normalized.Length > 0;
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or UnauthorizedAccessException
                or NotSupportedException or System.Security.SecurityException)
            {
                return false;
            }
        }

        public static bool IsProcessInsideFolder(string? processPath, string? folder)
        {
            if (string.IsNullOrWhiteSpace(processPath) || !TryNormalizeFolder(folder, out var normalized)) return false;
            return IsProcessInsideNormalizedFolder(processPath, normalized);
        }

        public static string? ExecutableFolder(string? executablePath)
        {
            if (string.IsNullOrWhiteSpace(executablePath)) return null;
            try
            {
                var full = Path.GetFullPath(executablePath);
                var directory = Path.GetDirectoryName(full);
                return TryNormalizeFolder(directory, out var normalized) ? normalized : null;
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException)
            {
                return null;
            }
        }

        internal static bool IsProcessInsideNormalizedFolder(string? processPath, string normalized)
        {
            if (string.IsNullOrWhiteSpace(processPath)) return false;
            try
            {
                var executable = Path.GetFullPath(processPath);
                var prefix = normalized.EndsWith(Path.DirectorySeparatorChar) || normalized.EndsWith(Path.AltDirectorySeparatorChar)
                    ? normalized
                    : normalized + Path.DirectorySeparatorChar;
                return executable.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception ex) when (ex is ArgumentException or IOException or NotSupportedException)
            {
                return false;
            }
        }

        public static bool Matches(Game game, GameTrackingMode mode, string? trackingFolder, string? directory,
            System.Collections.Generic.IReadOnlyList<string> programs, string? processPath, string? family, bool exactManual = false) =>
            mode == GameTrackingMode.Folder
                ? IsProcessInsideFolder(processPath, trackingFolder)
                : LaunchIdentity.Matches(game, directory, programs, processPath, family, exactManual);
    }
}
