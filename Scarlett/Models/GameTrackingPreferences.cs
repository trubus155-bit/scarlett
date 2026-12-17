namespace Scarlett.Models
{
    public enum GameTrackingMode { Default, Folder }

    public sealed class GameTrackingPreferences
    {
        public GameTrackingMode Mode { get; set; }
        public string? TrackingPath { get; set; }
        public int InitialTrackingDelayMs { get; set; }
        public int TrackingFrequencyMs { get; set; } = 2000;
    }
}
