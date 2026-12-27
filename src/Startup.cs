using Reloaded.Mod.Interfaces;
using Reloaded.Mod.Interfaces.Internal;
using mf.instantlearn.Configuration;
using mf.instantlearn.Template;
using mf.instantlearn.Template.Configuration;

namespace mf.instantlearn;

/// <summary>
/// Mod entry point. Loads the configuration and wires a <see cref="Template.Mod"/>
/// instance into the Reloaded-II lifecycle.
/// </summary>
public class Startup : IMod, IModV1, IModV2
{
    private ILogger _logger = null!;
    private IModLoader _modLoader = null!;
    private Config _configuration = null!;
    private IModConfig _modConfig = null!;
    private ModBase _mod = new Mod();

    /// <summary>
    /// Action invoked when the mod begins disposing.
    /// </summary>
    public Action Disposing => () => _mod.Disposing();

    /// <summary>
    /// Starts the mod: resolves loader and config APIs, loads
    /// <see cref="Configuration.Config"/>, and constructs the mod instance.
    /// </summary>
    /// <param name="loaderApi">Reloaded-II mod loader API.</param>
    /// <param name="modConfig">This mod's manifest data.</param>
    public void StartEx(IModLoaderV1 loaderApi, IModConfigV1 modConfig)
    {
        _modLoader = (IModLoader)loaderApi;
        _modConfig = (IModConfig)modConfig;
        _logger = (ILogger)((IModLoaderV1)_modLoader).GetLogger();

        var configurator = new Configurator(((IModLoaderV3)_modLoader).GetModConfigDirectory(((IModConfigV1)_modConfig).ModId));
        _configuration = configurator.GetConfiguration<Config>(0);
        _configuration.ConfigurationUpdated += OnConfigurationUpdated;

        _mod = new Mod(new ModContext
        {
            Logger = _logger,
            ModLoader = _modLoader,
            ModConfig = _modConfig,
            Owner = this,
            Configuration = _configuration
        });
    }

    private void OnConfigurationUpdated(IConfigurable obj)
    {
        _configuration = (Config)obj;
        _mod.ConfigurationUpdated(_configuration);
    }

    /// <summary>Forwards suspend to the mod instance.</summary>
    public void Suspend() => _mod.Suspend();

    /// <summary>Forwards resume to the mod instance.</summary>
    public void Resume() => _mod.Resume();

    /// <summary>Forwards unload to the mod instance.</summary>
    public void Unload() => _mod.Unload();

    /// <summary>Reports whether the mod can be unloaded.</summary>
    public bool CanUnload() => _mod.CanUnload();

    /// <summary>Reports whether the mod can be suspended.</summary>
    public bool CanSuspend() => _mod.CanSuspend();
}
