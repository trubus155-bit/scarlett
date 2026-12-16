using System;
using System.Collections.Generic;
using System.Linq;

namespace Scarlett.Services.Library
{
    /// <summary>Display names and ids from Playnite's Emulation/Platforms.yaml for manually added games.</summary>
    internal sealed record ManualPlatform(string Id, string Name);

    internal static class ManualPlatforms
    {
        public static readonly IReadOnlyList<ManualPlatform> All = new[]
        {
            new ManualPlatform("3do", "3DO Interactive Multiplayer"),
            new ManualPlatform("adobe_flash", "Adobe Flash"),
            new ManualPlatform("amstrad_cpc", "Amstrad CPC"),
            new ManualPlatform("apple_2", "Apple II"),
            new ManualPlatform("arcade", "Arcade"),
            new ManualPlatform("arduboy", "Arduboy"),
            new ManualPlatform("atari_2600", "Atari 2600"),
            new ManualPlatform("atari_5200", "Atari 5200"),
            new ManualPlatform("atari_7800", "Atari 7800"),
            new ManualPlatform("atari_8bit", "Atari 8-bit"),
            new ManualPlatform("atari_falcon030", "Atari Falcon030"),
            new ManualPlatform("atari_jaguar", "Atari Jaguar"),
            new ManualPlatform("atari_lynx", "Atari Lynx"),
            new ManualPlatform("atari_st", "Atari ST/STE"),
            new ManualPlatform("bandai_wonderswan_color", "Bandai WonderSwan Color"),
            new ManualPlatform("bandai_wonderswan", "Bandai WonderSwan"),
            new ManualPlatform("coleco_vision", "Coleco ColecoVision"),
            new ManualPlatform("commodore_64", "Commodore 64"),
            new ManualPlatform("commodore_amiga_cd32", "Commodore Amiga CD32"),
            new ManualPlatform("commodore_amiga", "Commodore Amiga"),
            new ManualPlatform("commodore_cbm5x0", "Commodore CBM-5x0"),
            new ManualPlatform("commodore_cbm2", "Commodore CBM-II"),
            new ManualPlatform("commodore_pet", "Commodore PET"),
            new ManualPlatform("commodore_plus4", "Commodore Plus/4"),
            new ManualPlatform("commodore_vci20", "Commodore VIC20"),
            new ManualPlatform("fairchild_channelf", "Fairchild Channel F"),
            new ManualPlatform("vectrex", "GCE Vectrex"),
            new ManualPlatform("macintosh", "Macintosh"),
            new ManualPlatform("magnavox_odyssey_2", "Magnavox Odyssey 2"),
            new ManualPlatform("mattel_intellivision", "Mattel Intellivision"),
            new ManualPlatform("megaduck", "Mega Duck"),
            new ManualPlatform("microsoft_msx", "Microsoft MSX"),
            new ManualPlatform("microsoft_msx2", "Microsoft MSX2"),
            new ManualPlatform("xbox360", "Microsoft Xbox 360"),
            new ManualPlatform("xbox_one", "Microsoft Xbox One"),
            new ManualPlatform("xbox_series", "Microsoft Xbox Series"),
            new ManualPlatform("xbox", "Microsoft Xbox"),
            new ManualPlatform("nec_pc88", "NEC PC-88"),
            new ManualPlatform("nec_pc98", "NEC PC-98"),
            new ManualPlatform("nec_pcfx", "NEC PC-FX"),
            new ManualPlatform("nec_supergrafx", "NEC SuperGrafx"),
            new ManualPlatform("nec_turbografx_16", "NEC TurboGrafx 16"),
            new ManualPlatform("nec_turbografx_cd", "NEC TurboGrafx-CD"),
            new ManualPlatform("nintendo_3ds", "Nintendo 3DS"),
            new ManualPlatform("nintendo_64", "Nintendo 64"),
            new ManualPlatform("nintendo_ds", "Nintendo DS"),
            new ManualPlatform("nintendo_dsi", "Nintendo DSi"),
            new ManualPlatform("nintendo_nes", "Nintendo Entertainment System"),
            new ManualPlatform("nintendo_famicom_disk", "Nintendo Family Computer Disk System"),
            new ManualPlatform("nintendo_gameandwatch", "Nintendo Game & Watch"),
            new ManualPlatform("nintendo_gameboyadvance", "Nintendo Game Boy Advance"),
            new ManualPlatform("nintendo_gameboycolor", "Nintendo Game Boy Color"),
            new ManualPlatform("nintendo_gameboy", "Nintendo Game Boy"),
            new ManualPlatform("nintendo_gamecube", "Nintendo GameCube"),
            new ManualPlatform("nintendo_super_nes", "Nintendo SNES"),
            new ManualPlatform("nintendo_switch", "Nintendo Switch"),
            new ManualPlatform("nintendo_switch2", "Nintendo Switch 2"),
            new ManualPlatform("nintendo_virtualboy", "Nintendo Virtual Boy"),
            new ManualPlatform("nintendo_wiiu", "Nintendo Wii U"),
            new ManualPlatform("nintendo_wii", "Nintendo Wii"),
            new ManualPlatform("pc_dos", "PC (DOS)"),
            new ManualPlatform("pc_linux", "PC (Linux)"),
            new ManualPlatform("pc_windows", "PC (Windows)"),
            new ManualPlatform("sega_32x", "Sega 32X"),
            new ManualPlatform("sega_cd", "Sega CD"),
            new ManualPlatform("sega_dreamcast", "Sega Dreamcast"),
            new ManualPlatform("sega_gamegear", "Sega Game Gear"),
            new ManualPlatform("sega_genesis", "Sega Genesis"),
            new ManualPlatform("sega_mastersystem", "Sega Master System"),
            new ManualPlatform("sega_saturn", "Sega Saturn"),
            new ManualPlatform("sega_sg1000", "Sega SG-1000"),
            new ManualPlatform("sharp_x1", "Sharp X1"),
            new ManualPlatform("sharp_x68000", "Sharp X68000"),
            new ManualPlatform("sinclair_zxspectrum3", "Sinclair ZX Spectrum +3"),
            new ManualPlatform("sinclair_zxspectrum", "Sinclair ZX Spectrum"),
            new ManualPlatform("sinclair_zx81", "Sinclair ZX81"),
            new ManualPlatform("snk_neogeo_aes", "SNK Neo Geo AES"),
            new ManualPlatform("snk_neogeo_cd", "SNK Neo Geo CD"),
            new ManualPlatform("snk_neogeopocket_color", "SNK Neo Geo Pocket Color"),
            new ManualPlatform("snk_neogeopocket", "SNK Neo Geo Pocket"),
            new ManualPlatform("sony_playstation2", "Sony PlayStation 2"),
            new ManualPlatform("sony_playstation3", "Sony PlayStation 3"),
            new ManualPlatform("sony_playstation4", "Sony PlayStation 4"),
            new ManualPlatform("sony_playstation5", "Sony PlayStation 5"),
            new ManualPlatform("sony_psp", "Sony PlayStation Portable"),
            new ManualPlatform("sony_vita", "Sony PlayStation Vita"),
            new ManualPlatform("sony_playstation", "Sony PlayStation"),
            new ManualPlatform("ti_83", "Texas Instruments TI-83"),
            new ManualPlatform("thomson_mo5", "Thomson MO5"),
            new ManualPlatform("thomson_to7", "Thomson TO7"),
            new ManualPlatform("tic_80", "TIC-80"),
            new ManualPlatform("uzebox", "Uzebox"),
            new ManualPlatform("wasm4", "WASM-4"),
            new ManualPlatform("watara_supervision", "Watara Supervision"),
            new ManualPlatform("philips_cdi", "Philips CD-i"),
            new ManualPlatform("pokemon_mini", "Pokémon mini"),
        };

        private static readonly Dictionary<string, ManualPlatform> ById =
            All.ToDictionary(platform => platform.Id, StringComparer.OrdinalIgnoreCase);

        private static readonly Dictionary<string, ManualPlatform> ByName =
            All.GroupBy(platform => Normalize(platform.Name), StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

        private static readonly Dictionary<string, string> Aliases = new(StringComparer.Ordinal)
        {
            ["windows"] = "pc_windows",
            ["microsoftwindows"] = "pc_windows",
            ["pc"] = "pc_windows",
            ["ps1"] = "sony_playstation",
            ["psx"] = "sony_playstation",
            ["playstation1"] = "sony_playstation",
            ["ps2"] = "sony_playstation2",
            ["playstation2"] = "sony_playstation2",
            ["ps3"] = "sony_playstation3",
            ["playstation3"] = "sony_playstation3",
            ["ps4"] = "sony_playstation4",
            ["playstation4"] = "sony_playstation4",
            ["ps5"] = "sony_playstation5",
            ["playstation5"] = "sony_playstation5",
            ["psp"] = "sony_psp",
            ["playstationportable"] = "sony_psp",
            ["psvita"] = "sony_vita",
            ["playstationvita"] = "sony_vita",
        };

        public static ManualPlatform? Get(string? id) =>
            id != null && ById.TryGetValue(id, out var platform) ? platform : null;

        public static ManualPlatform? Match(string? name)
        {
            string key = Normalize(name);
            if (key.Length == 0) return null;
            if (Aliases.TryGetValue(key, out string? id)) return Get(id);
            if (ByName.TryGetValue(key, out var exact)) return exact;

            ManualPlatform? closest = null;
            int bestDistance = int.MaxValue;
            foreach (var candidate in All)
            {
                int distance = EditDistance(key, Normalize(candidate.Name));
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                closest = candidate;
            }
            return closest;
        }

        private static string Normalize(string? value) =>
            value == null ? "" : string.Concat(value.Where(char.IsLetterOrDigit)).ToLowerInvariant();

        private static int EditDistance(string left, string right)
        {
            var previous = new int[right.Length + 1];
            var current = new int[right.Length + 1];
            for (int j = 0; j <= right.Length; j++) previous[j] = j;
            for (int i = 1; i <= left.Length; i++)
            {
                current[0] = i;
                for (int j = 1; j <= right.Length; j++)
                {
                    int substitution = previous[j - 1] + (left[i - 1] == right[j - 1] ? 0 : 1);
                    current[j] = Math.Min(substitution, Math.Min(previous[j] + 1, current[j - 1] + 1));
                }
                (previous, current) = (current, previous);
            }
            return previous[right.Length];
        }
    }
}
