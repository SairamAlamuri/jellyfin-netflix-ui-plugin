using MediaBrowser.Model.Plugins;

namespace JellyfinNetflixUi.Configuration;

public class PluginConfiguration : BasePluginConfiguration
{
    public bool EnableNetflixTheme { get; set; } = true;
    public bool EnableHoverZoom { get; set; } = true;
    public string AccentColor { get; set; } = "#e50914";
}
