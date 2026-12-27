using Reloaded.Mod.Interfaces;
using mf.instantlearn.Configuration;

namespace mf.instantlearn.Template;

public class ModBase
{
    public virtual bool CanSuspend() => false;
    public virtual bool CanUnload() => false;
    public virtual void Suspend() { }
    public virtual void Unload() { }
    public virtual void Disposing() { }
    public virtual void Resume() { }

    public virtual void ConfigurationUpdated(Config configuration)
    {
    }
}

public class ModContext
{
    public IModLoader ModLoader { get; set; } = null!;
    public ILogger Logger { get; set; } = null!;
    public Config Configuration { get; set; } = null!;
    public IModConfig ModConfig { get; set; } = null!;
    public IMod Owner { get; set; } = null!;
}
