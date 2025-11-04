namespace StarWarsMCPServer;

/// <summary>
/// Configuration settings for the StarWars MCP Server
/// </summary>
public class StarWarsMCPServerConfiguration
{
    public const string SectionName = "StarWarsMCPServer";

    /// <summary>
    /// Optional: path to a local people cache JSON file (can be empty)
    /// </summary>
    public string PeopleCachePath { get; set; } = string.Empty;

    /// <summary>
    /// Base URL to use for SWAPI (overrideable via appsettings)
    /// </summary>
    public string SwapiBaseUrl { get; set; } = "https://swapi.dev/api";
}
