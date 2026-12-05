using System.Reflection;
using JellyfinNetflixUi.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace JellyfinNetflixUi;

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }

    public override string Name => "Netflix UI Theme";

    public override Guid Id => Guid.Parse("c4d9e8f1-3b7a-4c2d-9e6f-1a8b5c3d7e9f");

    public static Plugin? Instance { get; private set; }

    public string GetActiveCss()
    {
        if (!Configuration.EnableNetflixTheme)
        {
            return string.Empty;
        }

        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream($"{GetType().Namespace}.Web.netflix.css");
        if (stream == null) return string.Empty;

        using var reader = new StreamReader(stream);
        var css = reader.ReadToEnd();

        if (!string.IsNullOrWhiteSpace(Configuration.AccentColor))
        {
            css = css.Replace("#e50914", Configuration.AccentColor, StringComparison.OrdinalIgnoreCase);
        }

        if (!Configuration.EnableHoverZoom)
        {
            css += "\n.card:hover .cardBox, .card:focus .cardBox { transform: none !important; }";
        }

        return css;
    }

    public IEnumerable<PluginPageInfo> GetPages()
    {
        return new[]
        {
            new PluginPageInfo
            {
                Name = Name,
                EmbeddedResourcePath = $"{GetType().Namespace}.Configuration.configPage.html"
            }
        };
    }
}
