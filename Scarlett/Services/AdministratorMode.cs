using Scarlett.Surfaces;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel;

namespace Scarlett.Services
{
    /// <summary>Switches the current Scarlett session between standard and administrator privileges.</summary>
    internal static class AdministratorMode
    {
        private const string StandardReadySignal = @"Local\Scarlett.AdministratorMode.StandardReady";
        private const string AdministratorReadySignal = @"Local\Scarlett.AdministratorMode.AdministratorReady";
        private static bool _switching;

        public static bool IsElevated =>
            new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

        public static async void Toggle(IShellHost host)
        {
            if (_switching) return;
            _switching = true;
            try
            {
                bool targetElevated = !IsElevated;
                using var ready = new EventWaitHandle(false, EventResetMode.ManualReset, ReadySignal(targetElevated));
                if (targetElevated) StartElevated();
                else StartStandard();
                bool started = await Task.Run(() => ready.WaitOne(TimeSpan.FromSeconds(20)));
                if (!started)
                {
                    DebugLogger.Log($"[Administrator] {(targetElevated ? "elevated" : "standard")} Scarlett did not signal that its window was ready");
                    host.ShowToast(L10n.Get("AdministratorLaunchFailed"), NoticeKind.Error);
                    return;
                }
                App.ExitApp();
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
            {
                host.ShowToast(L10n.Get("AdministratorLaunchCancelled"), NoticeKind.Info);
            }
            catch (Exception ex)
            {
                DebugLogger.Log($"[Administrator] Scarlett could not be restarted: {ex}");
                host.ShowToast(L10n.Get("AdministratorLaunchFailed"), NoticeKind.Error);
            }
            finally
            {
                _switching = false;
            }
        }

        private static void StartElevated()
        {
            string aumid = Package.Current.Id.FamilyName + "!App";
            Process.Start(new ProcessStartInfo(@"shell:AppsFolder\" + aumid)
            {
                UseShellExecute = true,
                Verb = "runas",
            })?.Dispose();
        }

        private static void StartStandard()
        {
            string aumid = Package.Current.Id.FamilyName + "!App";
            using var process = Process.Start(new ProcessStartInfo("explorer.exe", @"shell:AppsFolder\" + aumid)
            {
                UseShellExecute = false,
            }) ?? throw new InvalidOperationException("Windows did not start standard Scarlett.");
        }

        private static string ReadySignal(bool elevated) => elevated ? AdministratorReadySignal : StandardReadySignal;

        /// <summary>Called after Scarlett's window is activated, so the previous process only exits after its replacement is ready.</summary>
        public static void SignalReady()
        {
            try
            {
                if (EventWaitHandle.TryOpenExisting(ReadySignal(IsElevated), out var ready))
                    using (ready) ready.Set();
            }
            catch (Exception ex)
            {
                DebugLogger.Log($"[Administrator] startup handoff signal failed: {ex.Message}");
            }
        }
    }
}
