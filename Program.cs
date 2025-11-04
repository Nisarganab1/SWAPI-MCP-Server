using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using StarWarsMCPServer;
using StarWarsMCPServer.Services;
using StarWarsMCPServer.Tools;

var builder = WebApplication.CreateBuilder(args);

// Configure the Star Wars MCP Server settings
builder.Services.Configure<StarWarsMCPServerConfiguration>(
    builder.Configuration.GetSection(StarWarsMCPServerConfiguration.SectionName));

// Load optional local cache and register as singleton (list of Person)
var peopleCache = await LoadPeopleCacheAsync(builder.Configuration);
builder.Services.AddSingleton(peopleCache);

// Register the Star Wars service
builder.Services.AddHttpClient<IStarWarsService, StarWarsService>();
builder.Services.AddScoped<IStarWarsService, StarWarsService>();

// Add the MCP services: the transport to use (HTTP) and the tools to register.
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

var app = builder.Build();

// Configure the application to use the MCP server
app.MapMcp();

// Run the application
app.Run();

static async Task<List<Person>> LoadPeopleCacheAsync(IConfiguration configuration)
{
    try
    {
        var cfg = configuration.GetSection(StarWarsMCPServerConfiguration.SectionName)
            .Get<StarWarsMCPServerConfiguration>();

        if (cfg == null || string.IsNullOrEmpty(cfg.PeopleCachePath))
        {
            Console.WriteLine("StarWars configuration or PeopleCachePath not found. Using empty people list.");
            return new List<Person>();
        }

        if (!File.Exists(cfg.PeopleCachePath))
        {
            Console.WriteLine($"People cache file not found at: {cfg.PeopleCachePath}. Using empty people list.");
            return new List<Person>();
        }

        var jsonContent = await File.ReadAllTextAsync(cfg.PeopleCachePath);
        var people = JsonSerializer.Deserialize<List<Person>>(jsonContent, GetJsonOptions());

        Console.WriteLine($"Loaded {people?.Count ?? 0} people from file: {cfg.PeopleCachePath}");
        return people ?? new List<Person>();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error loading people cache: {ex.Message}. Using empty people list.");
        return new List<Person>();
    }
}

static JsonSerializerOptions GetJsonOptions()
{
    return new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}
