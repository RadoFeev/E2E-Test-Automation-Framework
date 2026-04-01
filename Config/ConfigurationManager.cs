using Microsoft.Extensions.Configuration;

namespace SeleniumAutomationFramework.Config;

public static class ConfigurationManager
{
    private static readonly Lazy<IConfigurationRoot> ConfigurationRoot = new(BuildConfiguration);
    private static readonly Lazy<TestSettings> TestSettingsLazy = new(() => BindSection<TestSettings>("TestSettings"));
    private static readonly Lazy<CredentialsSettings> CredentialsLazy = new(() => BindSection<CredentialsSettings>("Credentials"));
    private static readonly Lazy<ProductSettings> ProductsLazy = new(() => BindSection<ProductSettings>("Products"));

    public static TestSettings TestSettings => TestSettingsLazy.Value;

    public static CredentialsSettings Credentials => CredentialsLazy.Value;

    public static ProductSettings Products => ProductsLazy.Value;

    private static IConfigurationRoot BuildConfiguration()
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();
    }

    private static T BindSection<T>(string sectionName) where T : new()
    {
        var settings = new T();
        ConfigurationRoot.Value.GetSection(sectionName).Bind(settings);
        return settings;
    }
}
