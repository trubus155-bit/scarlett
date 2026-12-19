using Scarlett.Surfaces;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;
using Windows.ApplicationModel;

namespace Scarlett.Services
{
    /// <summary>Switches the current Scarlett session between standard and administrator privileges.</summary>
    internal static class AdministratorMode
    {
        public static bool IsElevated =>
            new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);

        public static void Toggle(IShellHost host)
        {
            try
            {
                if (IsElevated) StartStandard();
                else StartElevated();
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
        }

        private static void StartElevated()
        {
            string executable = Environment.ProcessPath
                ?? throw new InvalidOperationException("Scarlett's executable path is unavailable.");
            using var process = Process.Start(new ProcessStartInfo(executable)
            {
                UseShellExecute = true,
                Verb = "runas",
            }) ?? throw new InvalidOperationException("Windows did not start elevated Scarlett.");
        }

        private static void StartStandard()
        {
            string aumid = Package.Current.Id.FamilyName + "!App";
            using var process = Process.Start(new ProcessStartInfo("explorer.exe", @"shell:AppsFolder\" + aumid)
            {
                UseShellExecute = false,
            }) ?? throw new InvalidOperationException("Windows did not start standard Scarlett.");
        }
    }
}
