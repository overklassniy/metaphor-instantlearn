using System.Text;
using MF.Toolkit.Interfaces.Metaphor;
using Reloaded.Mod.Interfaces;
using Reloaded.Mod.Interfaces.Internal;
using mf.instantlearn.Configuration;

namespace mf.instantlearn.Template;

/// <summary>
/// The instant-learn mod. Generates the Squirrel script patch from the current
/// configuration and registers it with MF.Toolkit.Reloaded via
/// <see cref="IMetaphorToolkit.AddFolder"/>.
/// </summary>
public class Mod : ModBase
{
    private readonly IModLoader _modLoader;
    private readonly ILogger _logger;
    private readonly IModConfig _modConfig;
    private Config _configuration;

    /// <summary>
    /// Initializes the mod: acquires the <see cref="IMetaphorToolkit"/> controller
    /// and registers the generated script patch.
    /// </summary>
    /// <param name="context">Loader, logger, mod config, owner, and configuration.</param>
    public Mod(ModContext context)
    {
        _modLoader = context.ModLoader;
        _logger = context.Logger;
        _modConfig = context.ModConfig;
        _configuration = context.Configuration;

        WeakReference<IMetaphorToolkit>? toolkitRef;
        try
        {
            toolkitRef = ((IModLoaderV1)_modLoader).GetController<IMetaphorToolkit>();
        }
        catch (Exception ex)
        {
            _logger.WriteLine($"[{ModId}] Failed to get IMetaphorToolkit controller: {ex.Message}");
            return;
        }

        if (toolkitRef == null || !toolkitRef.TryGetTarget(out var toolkit))
        {
            _logger.WriteLine($"[{ModId}] IMetaphorToolkit controller not found - is MF.Toolkit.Reloaded enabled?");
            return;
        }

        try
        {
            RegisterPatch(toolkit);
        }
        catch (Exception ex)
        {
            _logger.WriteLine($"[{ModId}] Failed to register script patch: {ex}");
        }
    }

    private string ModId => ((IModConfigV1)_modConfig).ModId;

    /// <summary>
    /// Creates a placeholder instance used before <see cref="Startup.StartEx"/>
    /// runs; the working instance is constructed with a <see cref="ModContext"/>.
    /// </summary>
    public Mod()
    {
    }

    private void RegisterPatch(IMetaphorToolkit toolkit)
    {
        var modDir = ((IModLoaderV2)_modLoader).GetDirectoryForModId(ModId);
        var generatedRoot = Path.Combine(modDir, "Generated");
        var nutPath = Path.Combine(generatedRoot, "COMMON", "ui", "academia", "academeia_tree_talk.nut");
        Directory.CreateDirectory(Path.GetDirectoryName(nutPath)!);
        File.WriteAllText(nutPath, BuildNut(_configuration));

        toolkit.AddFolder(ModId, generatedRoot);
        _logger.WriteLine($"[{ModId}] Registered instant-learn patch " +
                          $"(SkipConfirmPrompt={_configuration.SkipConfirmPrompt}, " +
                          $"ShowLearnedPopup={_configuration.ShowLearnedPopup})");
    }

    // This game's Squirrel dialect treats single quotes as char literals, so all
    // string literals in the generated script must be double-quoted.
    private static string BuildNut(Config config)
    {
        var sb = new StringBuilder();
        sb.AppendLine("function academeiaShowLearningClass(charaID, classID, isCtrlAcademeiaUI, isShortStage, isUseLocalData) {");
        sb.AppendLine("    local msgHandle = MsgOpen(\"message/field/common_0016_001_AKADEMEIA_01.msg\");");
        sb.AppendLine("    FldAcademeiaSetIsShowLearnState(true);");
        sb.AppendLine("    if (isCtrlAcademeiaUI) {");
        sb.AppendLine("        AcademiaLearnTalk_NotDispAcademia();");
        sb.AppendLine("    }");
        sb.AppendLine("    _wait_time(0.1);");
        sb.AppendLine("    if (!FldAcademeiaIsLearnedClass(classID)) {");
        sb.AppendLine("        FldAcademeiaSetIsLearnedClass(classID, true);");
        sb.AppendLine("    }");
        sb.AppendLine("    if (!isShortStage) {");
        sb.AppendLine("        AcademiaLearnTalk_SetVariableBufferClass(0, classID);");
        if (config.ShowLearnedPopup)
        {
            sb.AppendLine("        SYS_MSG(\"System_Academy_GET\");");
        }
        sb.AppendLine("        AcademeiaLearnedClassRateReward();");
        sb.AppendLine("    }");
        sb.AppendLine("    if (isCtrlAcademeiaUI) {");
        sb.AppendLine("        AcademiaLearnTalk_DispAcademia();");
        sb.AppendLine("    }");
        sb.AppendLine("    FldAcademeiaSetIsShowLearnState(false);");
        sb.AppendLine("    _wait_time(0.1);");
        sb.AppendLine("    FadeIn(0, 10);");
        sb.AppendLine("    try { MsgClose(msgHandle); } catch (e) { }");
        sb.AppendLine("    return 0;");
        sb.AppendLine("}");
        if (config.SkipConfirmPrompt)
        {
            sb.AppendLine();
            sb.AppendLine("function academeia_tree_is_decide() {");
            sb.AppendLine("    return true;");
            sb.AppendLine("}");
        }
        return sb.ToString();
    }

    /// <summary>
    /// Stores the new configuration. Changes apply on next game launch because
    /// the script patch is generated once during startup.
    /// </summary>
    /// <param name="configuration">The updated configuration.</param>
    public override void ConfigurationUpdated(Config configuration)
    {
        _configuration = configuration;
        _logger.WriteLine($"[{ModId}] Config updated - changes apply on next game launch.");
    }
}
