using System.ComponentModel;
using mf.instantlearn.Template.Configuration;

namespace mf.instantlearn.Configuration;

/// <summary>
/// User-configurable options for mf.instantlearn, shown in the Reloaded-II
/// mod configuration screen. Changes apply on next game launch because the
/// script patch is generated once at startup.
/// </summary>
public class Config : Configurable<Config>
{
    /// <summary>
    /// Skip the "learn archetype for X MAG?" yes/no prompt so selecting an
    /// archetype learns it instantly. MAG is still spent.
    /// </summary>
    [DisplayName("Skip Learn Confirmation")]
    [Description("Skip the 'learn archetype for X MAG?' yes/no prompt. Selecting an archetype learns it instantly (MAG is still spent). Applies on next game launch.")]
    public bool SkipConfirmPrompt { get; set; }

    /// <summary>
    /// Show the system message popup when an archetype is learned.
    /// </summary>
    [DisplayName("Show 'Archetype Learned' Popup")]
    [Description("Show the system message popup when an archetype is learned. Applies on next game launch.")]
    public bool ShowLearnedPopup { get; set; }
}
