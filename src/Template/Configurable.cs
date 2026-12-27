using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using Reloaded.Mod.Interfaces;

namespace mf.instantlearn.Template.Configuration;

public class Configurable<TParentType> : IUpdatableConfigurable, IConfigurable where TParentType : Configurable<TParentType>, new()
{
    [Browsable(false)]
    private static readonly object ReadLock = new();

    public static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        Converters = { new JsonStringEnumConverter() },
        WriteIndented = true
    };

    [JsonIgnore, Browsable(false)]
    public string? FilePath { get; private set; }

    [JsonIgnore, Browsable(false)]
    public string? ConfigName { get; private set; }

    [JsonIgnore, Browsable(false)]
    private FileSystemWatcher? ConfigWatcher { get; set; }

    [JsonIgnore, Browsable(false)]
    public Action? Save { get; private set; }

    [Browsable(false)]
    public event Action<IUpdatableConfigurable>? ConfigurationUpdated;

    private void Initialize(string filePath, string configName)
    {
        FilePath = filePath;
        ConfigName = configName;
        MakeConfigWatcher();
        Save = OnSave;
    }

    public void DisposeEvents()
    {
        ConfigWatcher?.Dispose();
        ConfigurationUpdated = null;
    }

    public static TParentType FromFile(string filePath, string configName)
    {
        return ReadFrom(filePath, configName);
    }

    private void MakeConfigWatcher()
    {
        ConfigWatcher = new FileSystemWatcher(Path.GetDirectoryName(FilePath)!, Path.GetFileName(FilePath));
        ConfigWatcher.Changed += delegate { OnConfigurationUpdated(); };
        ConfigWatcher.EnableRaisingEvents = true;
    }

    private void OnConfigurationUpdated()
    {
        lock (ReadLock)
        {
            var val = Utilities.TryGetValue(() => ReadFrom(FilePath!, ConfigName!), 250, 2);
            val.ConfigurationUpdated = ConfigurationUpdated;
            DisposeEvents();
            val.ConfigurationUpdated?.Invoke(val);
        }
    }

    private void OnSave()
    {
        var value = (TParentType)this;
        File.WriteAllText(FilePath!, JsonSerializer.Serialize(value, SerializerOptions));
    }

    private static TParentType ReadFrom(string filePath, string configName)
    {
        var obj = (File.Exists(filePath)
            ? JsonSerializer.Deserialize<TParentType>(File.ReadAllBytes(filePath), SerializerOptions)
            : new TParentType()) ?? new TParentType();
        obj.Initialize(filePath, configName);
        return obj;
    }
}
