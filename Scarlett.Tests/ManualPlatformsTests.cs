using Scarlett.Services.Library;
using Scarlett.Models;
using System.Text.Json;
using Xunit;

namespace Scarlett.Tests
{
    public sealed class ManualPlatformsTests
    {
        [Theory]
        [InlineData("sony_playstation4", "Sony PlayStation 4")]
        [InlineData("nintendo_switch", "Nintendo Switch")]
        [InlineData("pc_windows", "PC (Windows)")]
        public void FindsPlatformNamesByStableId(string id, string name) =>
            Assert.Equal(name, ManualPlatforms.Get(id)?.Name);

        [Fact]
        public void PlatformIdsAreCaseInsensitiveAndUnknownIdsHaveNoLabel()
        {
            Assert.Equal("Sony PlayStation 4", ManualPlatforms.Get("SONY_PLAYSTATION4")?.Name);
            Assert.Null(ManualPlatforms.Get(null));
            Assert.Null(ManualPlatforms.Get("not-a-platform"));
        }

        [Theory]
        [InlineData("Sony PlayStation 4", "sony_playstation4")]
        [InlineData("Windows", "pc_windows")]
        [InlineData("Microsoft Windows", "pc_windows")]
        [InlineData("Nintendo Switch 2 Console", "nintendo_switch2")]
        public void MatchesLaunchBoxPlatformsToManualPlatforms(string name, string expectedId) =>
            Assert.Equal(expectedId, ManualPlatforms.Match(name)?.Id);

        [Fact]
        public void EmptyLaunchBoxPlatformDoesNotMatchAnything()
        {
            Assert.Null(ManualPlatforms.Match(null));
            Assert.Null(ManualPlatforms.Match("  "));
        }

        [Fact]
        public void AManualGameKeepsItsPlatformWhenSerialized()
        {
            var game = new Game { Source = GameSource.Manual, ManualPlatform = "sony_playstation4" };
            var restored = JsonSerializer.Deserialize<Game>(JsonSerializer.Serialize(game));

            Assert.Equal(game.ManualPlatform, restored?.ManualPlatform);
        }
    }
}
