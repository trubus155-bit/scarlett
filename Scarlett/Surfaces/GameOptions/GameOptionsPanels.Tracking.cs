using Scarlett.Controls;
using Scarlett.Models;
using Scarlett.Services;
using Scarlett.Services.Library;
using Scarlett.Surfaces.Themes;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Scarlett.Surfaces
{
    internal sealed partial class GameOptionsPanels
    {
        private void OpenTrackingOptions(Game game)
        {
            var panel = new PadPanel(PanelSide.Right, L10n.Get("ProcessTracking"), game.Name, 440);
            void ChangeMode(int direction)
            {
                var preferences = GameTrackingOptions.Get(game);
                preferences.Mode = direction < 0
                    ? preferences.Mode == GameTrackingMode.Folder ? GameTrackingMode.Default : GameTrackingMode.Folder
                    : preferences.Mode == GameTrackingMode.Default ? GameTrackingMode.Folder : GameTrackingMode.Default;
                if (ThemePreview.Holds(PreviewGate.SaveSetting)) return;
                GameTrackingOptions.Set(game, preferences);
                panel.List.SetRows(Rows());
            }

            List<PadRow> Rows()
            {
                var preferences = GameTrackingOptions.Get(game);
                var rows = new List<PadRow>
                {
                    new()
                    {
                        Label = L10n.Get("TrackingMode"),
                        Detail = L10n.Get("TrackingModeDescription"),
                        Value = () => TrackingModeValue(GameTrackingOptions.Get(game).Mode),
                        Adjust = ChangeMode,
                        Invoke = () => ChangeMode(1),
                    },
                };
                if (preferences.Mode == GameTrackingMode.Folder)
                {
                    rows.Add(new PadRow
                    {
                        Label = L10n.Get("TrackingPath"),
                        Detail = L10n.Get("TrackingPathDescription"),
                        Value = () => GameTrackingOptions.Get(game).TrackingPath
                            ?? GameTrackingOptions.Folder(game)
                            ?? L10n.Get("UseDefault"),
                        Invoke = () => EditTrackingPath(game, panel),
                    });
                    rows.Add(new PadRow
                    {
                        Label = L10n.Get("TrackingInitialDelay"),
                        Value = () => GameTrackingOptions.Get(game).InitialTrackingDelayMs.ToString(CultureInfo.InvariantCulture),
                        Invoke = () => EditTrackingNumber(game, panel, L10n.Get("TrackingInitialDelay"), "TrackingDelayHint",
                            p => p.InitialTrackingDelayMs, value => GameTrackingRules.IsValidInitialDelay(value),
                            () => L10n.Get("TrackingDelayInvalid"), (p, value) => p.InitialTrackingDelayMs = value, 0),
                    });
                    rows.Add(new PadRow
                    {
                        Label = L10n.Get("TrackingFrequency"),
                        Value = () => GameTrackingOptions.Get(game).TrackingFrequencyMs.ToString(CultureInfo.InvariantCulture),
                        Invoke = () => EditTrackingNumber(game, panel, L10n.Get("TrackingFrequency"), "TrackingFrequencyHint",
                            p => p.TrackingFrequencyMs, value => GameTrackingRules.IsValidFrequency(value),
                            () => L10n.Get("TrackingFrequencyInvalid"), (p, value) => p.TrackingFrequencyMs = value, 2000),
                    });
                }
                return rows;
            }

            panel.List.SetRows(Rows());
            panel.SetHints(("A", L10n.Get("Select")), ("B", L10n.Get("Back")));
            _host.OpenPanel(panel);
        }

        private void EditTrackingPath(Game game, PadPanel panel)
        {
            var preferences = GameTrackingOptions.Get(game);
            _textEntry.EditValidated(L10n.Get("TrackingPath"), L10n.Get("TrackingPathHint"), preferences.TrackingPath, value =>
            {
                preferences.TrackingPath = string.IsNullOrWhiteSpace(value) ? null
                    : GameTrackingRules.TryNormalizeFolder(value, out var normalized) ? normalized : value;
                GameTrackingOptions.Set(game, preferences);
                panel.List.RefreshValues();
            }, value => string.IsNullOrWhiteSpace(value) || GameTrackingRules.TryNormalizeFolder(value, out _)
                ? null : L10n.Get("TrackingPathInvalid"));
        }

        private void EditTrackingNumber(Game game, PadPanel panel, string title, string hintKey,
            Func<GameTrackingPreferences, int> read, Func<int, bool> valid, Func<string> error,
            Action<GameTrackingPreferences, int> write, int defaultValue)
        {
            var preferences = GameTrackingOptions.Get(game);
            string current = read(preferences).ToString(CultureInfo.InvariantCulture);
            string? Validate(string? value)
            {
                if (string.IsNullOrWhiteSpace(value)) return null;
                return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) && valid(parsed)
                    ? null : error();
            }
            _textEntry.EditValidated(title, L10n.Get(hintKey), current, value =>
            {
                int parsed = string.IsNullOrWhiteSpace(value) ? defaultValue : int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);
                var updated = GameTrackingOptions.Get(game);
                write(updated, parsed);
                GameTrackingOptions.Set(game, updated);
                panel.List.RefreshValues();
            }, Validate);
        }

        private static string TrackingModeValue(GameTrackingMode mode) =>
            L10n.Get(mode == GameTrackingMode.Folder ? "TrackingFolderMode" : "TrackingAutomaticMode");
    }
}
