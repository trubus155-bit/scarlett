using Windows.Gaming.Input;

namespace Scarlett.Services
{
    internal enum MenuButtonChordPreset
    {
        ViewMenu,
        ViewLeftStick,
        ViewRightStick,
        MenuLeftStick,
        MenuRightStick,
    }

    internal static class MenuButtonShortcutRules
    {
        internal static readonly MenuButtonChordPreset[] Presets =
        [
            MenuButtonChordPreset.ViewMenu,
            MenuButtonChordPreset.ViewLeftStick,
            MenuButtonChordPreset.ViewRightStick,
            MenuButtonChordPreset.MenuLeftStick,
            MenuButtonChordPreset.MenuRightStick,
        ];

        internal static MenuButtonChordPreset FromId(string? id) => id switch
        {
            "view-l3" => MenuButtonChordPreset.ViewLeftStick,
            "view-r3" => MenuButtonChordPreset.ViewRightStick,
            "menu-l3" => MenuButtonChordPreset.MenuLeftStick,
            "menu-r3" => MenuButtonChordPreset.MenuRightStick,
            _ => MenuButtonChordPreset.ViewMenu,
        };

        internal static string Id(MenuButtonChordPreset preset) => preset switch
        {
            MenuButtonChordPreset.ViewLeftStick => "view-l3",
            MenuButtonChordPreset.ViewRightStick => "view-r3",
            MenuButtonChordPreset.MenuLeftStick => "menu-l3",
            MenuButtonChordPreset.MenuRightStick => "menu-r3",
            _ => "view-menu",
        };

        internal static GamepadButtons Buttons(MenuButtonChordPreset preset) => preset switch
        {
            MenuButtonChordPreset.ViewLeftStick => GamepadButtons.View | GamepadButtons.LeftThumbstick,
            MenuButtonChordPreset.ViewRightStick => GamepadButtons.View | GamepadButtons.RightThumbstick,
            MenuButtonChordPreset.MenuLeftStick => GamepadButtons.Menu | GamepadButtons.LeftThumbstick,
            MenuButtonChordPreset.MenuRightStick => GamepadButtons.Menu | GamepadButtons.RightThumbstick,
            _ => GamepadButtons.View | GamepadButtons.Menu,
        };

        internal static bool IsDown(GamepadButtons buttons, MenuButtonChordPreset preset)
        {
            var chord = Buttons(preset);
            return (buttons & chord) == chord;
        }

        internal static string Name(MenuButtonChordPreset preset)
        {
            var (first, second) = preset switch
            {
                MenuButtonChordPreset.ViewLeftStick => ("DesktopButtonView", "LeftStickClick"),
                MenuButtonChordPreset.ViewRightStick => ("DesktopButtonView", "RightStickClick"),
                MenuButtonChordPreset.MenuLeftStick => ("DesktopButtonMenu", "LeftStickClick"),
                MenuButtonChordPreset.MenuRightStick => ("DesktopButtonMenu", "RightStickClick"),
                _ => ("DesktopButtonView", "DesktopButtonMenu"),
            };
            return $"{L10n.Get(first)} + {L10n.Get(second)}";
        }

        internal static string Name(string? id) => Name(FromId(id));
    }

    /// <summary>Fires once per press, after a released state has been observed.</summary>
    internal sealed class ControllerMenuShortcut
    {
        private bool _armed;

        internal void Reset() => _armed = false;

        internal bool Poll(bool down)
        {
            if (!down)
            {
                _armed = true;
                return false;
            }
            if (!_armed) return false;
            _armed = false;
            return true;
        }
    }

    /// <summary>
    /// Fires when a button is let go after a short press. The Xbox button uses this: Windows keeps its long presses
    /// (Task View, turning the controller off), so only a tap is Scarlett's.
    /// </summary>
    internal sealed class ControllerTapShortcut
    {
        internal const int LongPressMs = 500;
        private bool _armed;
        private long? _downAt;

        internal void Reset()
        {
            _armed = false;
            _downAt = null;
        }

        internal bool Poll(bool down, long now)
        {
            if (down)
            {
                if (_armed) _downAt ??= now;
                return false;
            }
            bool tapped = _downAt is { } at && now - at < LongPressMs;
            _armed = true;
            _downAt = null;
            return tapped;
        }
    }

    /// <summary>What <see cref="ControllerPressOrHold"/> saw on a poll.</summary>
    internal enum ButtonGesture { None, Tap, Hold }

    /// <summary>
    /// Tells a tap of a button from a hold, for the Xbox Allys' Xbox button once it has a press or a hold of
    /// Scarlett's. A tap is reported when the button is let go before <see cref="ControllerTapShortcut.LongPressMs"/>;
    /// a hold once that time passes while it is still down, so the hold runs while the button is held (as the other
    /// device buttons' holds do) rather than on release, and the release after it is nothing. The button must be seen
    /// up first, so a press already down when watching starts counts for nothing.
    /// </summary>
    internal sealed class ControllerPressOrHold
    {
        private bool _armed, _held;
        private long? _downAt;

        internal void Reset()
        {
            _armed = false;
            _held = false;
            _downAt = null;
        }

        internal ButtonGesture Poll(bool down, long now)
        {
            if (!down)
            {
                bool tapped = _downAt != null && !_held;
                _armed = true;
                _held = false;
                _downAt = null;
                return tapped ? ButtonGesture.Tap : ButtonGesture.None;
            }
            if (!_armed) return ButtonGesture.None;
            _downAt ??= now;
            if (_held || now - _downAt.Value < ControllerTapShortcut.LongPressMs) return ButtonGesture.None;
            _held = true;
            return ButtonGesture.Hold;
        }
    }
}
