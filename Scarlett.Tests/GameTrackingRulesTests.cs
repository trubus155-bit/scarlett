using Scarlett.Models;
using Scarlett.Services;
using Scarlett.Services.Library;
using System;
using System.IO;
using Xunit;

namespace Scarlett.Tests
{
    public sealed class GameTrackingRulesTests
    {
        [Fact]
        public void DefaultModeKeepsDirectLaunchIdentityMatching()
        {
            var defaults = new GameTrackingPreferences();
            Assert.Equal(GameTrackingMode.Default, defaults.Mode);
            Assert.Equal(0, defaults.InitialTrackingDelayMs);
            Assert.Equal(2000, defaults.TrackingFrequencyMs);

            var game = new Game
            {
                Source = GameSource.Manual,
                LaunchKind = LaunchKind.Exe,
                LaunchTarget = @"C:\Games\Launcher\Launcher.exe",
            };
            var directory = LaunchIdentity.InstallDir(game);

            Assert.True(GameTrackingRules.Matches(game, GameTrackingMode.Default, null, directory,
                LaunchIdentity.Programs(game), game.LaunchTarget, null, exactManual: true));
            Assert.False(GameTrackingRules.Matches(game, GameTrackingMode.Folder, null, directory,
                LaunchIdentity.Programs(game), game.LaunchTarget, null, exactManual: true));
        }

        [Fact]
        public void FolderModeMatchesNestedExecutablesCaseInsensitivelyButNotSiblingFolders()
        {
            using var temp = new TemporaryFolder();
            var nested = Path.Combine(temp.Path, "Binaries", "Win64", "game.exe");
            var sibling = Path.Combine(temp.Path + "Extra", "game.exe");

            Assert.True(GameTrackingRules.IsProcessInsideFolder(nested, temp.Path.ToUpperInvariant()));
            Assert.False(GameTrackingRules.IsProcessInsideFolder(sibling, temp.Path));
        }

        [Fact]
        public void CustomTrackingFolderCanBeDifferentFromTheLaunchersFolder()
        {
            using var temp = new TemporaryFolder();
            var launchFolder = Directory.CreateDirectory(Path.Combine(temp.Path, "Launcher")).FullName;
            var trackingFolder = Directory.CreateDirectory(Path.Combine(temp.Path, "Game", "Binaries", "Win64")).FullName;
            var game = new Game
            {
                Source = GameSource.Manual,
                LaunchKind = LaunchKind.Exe,
                LaunchTarget = Path.Combine(launchFolder, "Launcher.exe"),
            };
            var trackingPath = Path.Combine(trackingFolder, "Game.exe");

            Assert.False(GameTrackingRules.Matches(game, GameTrackingMode.Folder, trackingFolder, null,
                Array.Empty<string>(), game.LaunchTarget, null, exactManual: true));
            Assert.True(GameTrackingRules.Matches(game, GameTrackingMode.Folder, trackingFolder, null,
                Array.Empty<string>(), trackingPath, null, exactManual: true));
        }

        [Fact]
        public void EmptyTrackingPathDefaultsToTheLaunchExecutableDirectory()
        {
            using var temp = new TemporaryFolder();
            var executable = Path.Combine(temp.Path, "Launcher.exe");

            Assert.Equal(Path.GetFullPath(temp.Path), GameTrackingRules.ExecutableFolder(executable));
        }

        [Fact]
        public void DelayAndFrequencyRejectInvalidIntervals()
        {
            Assert.True(GameTrackingRules.IsValidInitialDelay(0));
            Assert.True(GameTrackingRules.IsValidInitialDelay(250));
            Assert.False(GameTrackingRules.IsValidInitialDelay(-1));
            Assert.True(GameTrackingRules.IsValidFrequency(2000));
            Assert.False(GameTrackingRules.IsValidFrequency(0));
            Assert.False(GameTrackingRules.IsValidFrequency(-10));
        }

        [Fact]
        public void FolderPollingDoesNotStartBeforeTheInitialDelay()
        {
            var startedAt = new DateTime(2026, 12, 17, 0, 0, 0, DateTimeKind.Utc);

            Assert.False(GameTrackingRules.IsDelayElapsed(startedAt, 1500, startedAt.AddMilliseconds(1499)));
            Assert.True(GameTrackingRules.IsDelayElapsed(startedAt, 1500, startedAt.AddMilliseconds(1500)));
        }

        [Fact]
        public void FolderTrackingYieldsSplashToVisibleLaunchedProcessWindow()
        {
            Assert.Equal(FolderTrackingSplashAction.YieldToLauncher,
                GameTrackingRules.GetFolderTrackingSplashAction(true, true, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(15)));
        }

        [Fact]
        public void FolderTrackingDismissesSplashAfterVisibilityTimeoutWithoutYieldingFocus()
        {
            Assert.Equal(FolderTrackingSplashAction.Keep,
                GameTrackingRules.GetFolderTrackingSplashAction(true, false, TimeSpan.FromSeconds(14), TimeSpan.FromSeconds(15)));
            Assert.Equal(FolderTrackingSplashAction.Dismiss,
                GameTrackingRules.GetFolderTrackingSplashAction(true, false, TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(15)));
            Assert.Equal(FolderTrackingSplashAction.Keep,
                GameTrackingRules.GetFolderTrackingSplashAction(false, false, TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(15)));
        }

        [Fact]
        public void MissingOrInvalidFoldersDoNotMatchProcesses()
        {
            using var temp = new TemporaryFolder();
            var missing = Path.Combine(temp.Path, "does-not-exist");
            Assert.False(GameTrackingRules.TryNormalizeFolder(missing, out _));
            Assert.False(GameTrackingRules.IsProcessInsideFolder(Path.Combine(missing, "game.exe"), missing));
            Assert.False(GameTrackingRules.IsProcessInsideFolder("not a valid path \0", temp.Path));
            Assert.False(GameTrackingRules.IsProcessInsideFolder(Path.Combine(temp.Path, "game.exe"), null));
        }

        private sealed class TemporaryFolder : IDisposable
        {
            public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            public TemporaryFolder() => Directory.CreateDirectory(Path);
            public void Dispose() => Directory.Delete(Path, recursive: true);
        }
    }
}
