using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Windows.ApplicationModel;

namespace Scarlett;

internal static class AppData
{
    private static readonly Package? Packaged = TryGetPackage();
    private static readonly string PortableRoot = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Scarlett.Portable");

    public static bool IsPackaged => Packaged != null;
    public static Package? Package => Packaged;
    public static string PackageName => Packaged?.Id.Name ?? "";
    public static string PublisherId => Packaged?.Id.PublisherId ?? "";
    public static Version Version
    {
        get
        {
            if (Packaged?.Id.Version is { } version)
                return new Version(version.Major, version.Minor, version.Build, version.Revision);
            return Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(0, 0, 0, 0);
        }
    }

    public static Data Current { get; } = new();

    private static Package? TryGetPackage()
    {
        try { return Package.Current; }
        catch (InvalidOperationException) { return null; }
    }

    private static string EnsurePortableFolder(string name)
    {
        var path = Path.Combine(PortableRoot, name);
        Directory.CreateDirectory(path);
        return path;
    }

    internal sealed class Data
    {
        private readonly Windows.Storage.ApplicationData? _packagedData = TryGetApplicationData();
        private readonly Dictionary<string, object> _portableSettings = new();

        public Folder LocalFolder => new(_packagedData?.LocalFolder.Path ?? EnsurePortableFolder("LocalState"));
        public Folder LocalCacheFolder => new(_packagedData?.LocalCacheFolder.Path ?? EnsurePortableFolder("LocalCache"));
        public Folder TemporaryFolder => new(_packagedData?.TemporaryFolder.Path ?? EnsurePortableFolder("TempState"));
        public Settings LocalSettings => new(_packagedData is null
            ? _portableSettings
            : (IDictionary<string, object>)_packagedData.LocalSettings.Values);

        public Folder GetPublisherCacheFolder(string name) =>
            new(_packagedData?.GetPublisherCacheFolder(name).Path ?? EnsurePortableFolder(Path.Combine("PublisherCache", name)));

        private static Windows.Storage.ApplicationData? TryGetApplicationData()
        {
            try { return Windows.Storage.ApplicationData.Current; }
            catch (InvalidOperationException) { return null; }
        }
    }

    internal sealed class Folder(string path)
    {
        public string Path { get; } = path;
    }

    internal sealed class Settings(IDictionary<string, object> values)
    {
        public IDictionary<string, object> Values { get; } = values;
    }
}
