using System.Reflection;
using JellyfinNetflixUi.Configuration;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Model.Branding;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace JellyfinNetflixUi;

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    private const string ImportStatement = "@import url(\"/NetflixUi/theme.css\");";
    private readonly IServerConfigurationManager _serverConfigManager;

    public Plugin(
        IApplicationPaths applicationPaths,
        IXmlSerializer xmlSerializer,
        IServerConfigurationManager serverConfigManager)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
        _serverConfigManager = serverConfigManager;

        ApplyBrandingCss(Configuration.EnableNetflixTheme);
        ConfigurationChanged += (_, _) => ApplyBrandingCss(Configuration.EnableNetflixTheme);
    }

    public override string Name => "Netflix UI Theme";

    public override Guid Id => Guid.Parse("c4d9e8f1-3b7a-4c2d-9e6f-1a8b5c3d7e9f");

    public static Plugin? Instance { get; private set; }

    public void ApplyBrandingCss(bool enable)
    {
        var branding = (BrandingOptions)_serverConfigManager.GetConfiguration("branding");
        var currentCss = branding.CustomCss ?? string.Empty;

        if (enable)
        {
            if (!currentCss.Contains("/NetflixUi/theme.css", StringComparison.OrdinalIgnoreCase))
            {
                branding.CustomCss = string.IsNullOrWhiteSpace(currentCss)
                    ? ImportStatement
                    : $"{ImportStatement}\n{currentCss}";
                _serverConfigManager.SaveConfiguration("branding", branding);
            }
        }
        else
        {
            if (currentCss.Contains("/NetflixUi/theme.css", StringComparison.OrdinalIgnoreCase))
            {
                var cleanedLines = currentCss
                    .Split('\n')
                    .Where(line => !line.Contains("/NetflixUi/theme.css", StringComparison.OrdinalIgnoreCase));
                branding.CustomCss = string.Join('\n', cleanedLines).Trim();
                _serverConfigManager.SaveConfiguration("branding", branding);
            }
        }
    }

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

