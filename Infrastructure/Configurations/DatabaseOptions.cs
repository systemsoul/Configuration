namespace Intek_BackofficeConfig.Infrastructure.Configurations;

public sealed class DatabaseOptions
{
    public string Provider { get; set; } = "SqlServer";
    public bool AutoCreate { get; set; } = true;
}

public sealed class ConfigurationSeedOptions
{
    public bool Enabled { get; set; } = true;
    public string Version { get; set; } = "1.0.0";
}
