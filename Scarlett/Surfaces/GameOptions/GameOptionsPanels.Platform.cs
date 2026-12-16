using Scarlett.Controls;
using Scarlett.Models;
using Scarlett.Services;
using Scarlett.Services.Library;
using Scarlett.Surfaces.Themes;
using System.Collections.Generic;
using System.Linq;

namespace Scarlett.Surfaces
{
    internal sealed partial class GameOptionsPanels
    {
        private void OpenManualPlatformPicker(Game game)
        {
            if (ThemePreview.Holds(PreviewGate.SaveSetting)) return;

            var panel = new PadPanel(PanelSide.Right, L10n.Get("Platform"), game.Name);
            var platforms = ManualPlatforms.All.OrderBy(platform => platform.Name).ToList();
            var rows = new List<PadRow>
            {
                new PadRow
                {
                    Label = L10n.Get("AddedByYou"),
                    Value = () => game.ManualPlatform == null ? "✓" : "",
                    Invoke = () => ChooseManualPlatform(null),
                },
            };
            rows.AddRange(platforms.Select(platform => new PadRow
            {
                Label = platform.Name,
                Value = () => game.ManualPlatform == platform.Id ? "✓" : "",
                Invoke = () => ChooseManualPlatform(platform.Id),
            }));

            int current = platforms.FindIndex(platform => platform.Id == game.ManualPlatform);
            panel.List.SetRows(rows, current >= 0 ? current + 1 : 0);
            _host.OpenPanel(panel);

            void ChooseManualPlatform(string? platformId)
            {
                LibraryService.SetManualPlatform(game, platformId);
                panel.List.RefreshValues();
            }
        }
    }
}
