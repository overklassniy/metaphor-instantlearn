using System.Diagnostics;
using System.Runtime.CompilerServices;
using Reloaded.Mod.Interfaces;
using mf.instantlearn.Configuration;

namespace mf.instantlearn.Template.Configuration;

public class Configurator : IConfiguratorV3, IConfiguratorV2, IConfiguratorV1
{
    private static readonly ConfiguratorMixin Mixin = new();

    private IUpdatableConfigurable[]? _configurations;

    public string? ModFolder { get; private set; }

    public string? ConfigFolder { get; private set; }

    public ConfiguratorContext Context { get; private set; }

    public IUpdatableConfigurable[] Configurations => _configurations ?? MakeConfigurations();

    private IUpdatableConfigurable[] MakeConfigurations()
    {
        _configurations = Mixin.MakeConfigurations(ConfigFolder!);
        for (var i = 0; i < Configurations.Length; i++)
        {
            var xCopy = i;
            Configurations[i].ConfigurationUpdated += configurable => Configurations[xCopy] = configurable;
        }
        return _configurations;
    }

    public Configurator()
    {
    }

    public Configurator(string configDirectory) : this()
    {
        ConfigFolder = configDirectory;
    }

    public void Migrate(string oldDirectory, string newDirectory) => Mixin.Migrate(oldDirectory, newDirectory);

    public TType GetConfiguration<TType>(int index) => (TType)(object)Configurations[index];

    public void SetConfigDirectory(string configDirectory) => ConfigFolder = configDirectory;

    public void SetContext(in ConfiguratorContext context) => Context = context;

    public IConfigurable[] GetConfigurations() => Configurations.Cast<IConfigurable>().ToArray();

    public bool TryRunCustomConfiguration() => Mixin.TryRunCustomConfiguration(this);

    public void SetModDirectory(string modDirectory) => ModFolder = modDirectory;

    void IConfiguratorV3.SetContext(in ConfiguratorContext context) => SetContext(in context);
}

public class ConfiguratorMixinBase
{
    public virtual IUpdatableConfigurable[] MakeConfigurations(string configFolder)
    {
        return new IUpdatableConfigurable[]
        {
            Configurable<Config>.FromFile(Path.Combine(configFolder, "Config.json"), "Default Config")
        };
    }

    public virtual bool TryRunCustomConfiguration(Configurator configurator) => false;

    public virtual void Migrate(string oldDirectory, string newDirectory)
    {
    }
}

public class ConfiguratorMixin : ConfiguratorMixinBase
{
    public override void Migrate(string oldDirectory, string newDirectory)
    {
    }
}

public static class Utilities
{
    public static T TryGetValue<T>(Func<T> getValue, int timeout, int sleepTime, CancellationToken token = default) where T : new()
    {
        var stopwatch = Stopwatch.StartNew();
        var flag = false;
        var result = new T();
        while (stopwatch.ElapsedMilliseconds < timeout)
        {
            if (token.IsCancellationRequested)
            {
                return result;
            }
            try
            {
                result = getValue();
                flag = true;
            }
            catch
            {
                Thread.Sleep(sleepTime);
                continue;
            }
            break;
        }
        if (!flag)
        {
            throw new Exception($"Timeout limit {timeout} exceeded.");
        }
        return result;
    }
}
