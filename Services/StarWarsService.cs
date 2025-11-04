using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Extensions.Options;
using StarWarsMCPServer.Tools;
using System.Linq;

namespace StarWarsMCPServer.Services
{
    public class StarWarsService : IStarWarsService
    {
        private readonly HttpClient _httpClient;
        private readonly StarWarsMCPServerConfiguration _config;
        private readonly List<Person> _peopleCache;

        public StarWarsService(
            HttpClient httpClient,
            IOptions<StarWarsMCPServerConfiguration> options,
            List<Person> peopleCache)
        {
            _httpClient = httpClient;
            _config = options.Value;
            _peopleCache = peopleCache ?? new List<Person>();

            // Ensure BaseAddress ends with a single slash
            _httpClient.BaseAddress = new Uri(_config.SwapiBaseUrl.TrimEnd('/') + "/");
        }

        // ----- Character by ID -----
        public async Task<Person?> GetPersonByIdAsync(int id)
        {
            if (id <= 0) return null;

            try
            {
                var response = await _httpClient.GetAsync($"people/{id}/");
                if (!response.IsSuccessStatusCode) return null;

                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<Person>(json, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
            }
            catch
            {
                return null;
            }
        }

        // ----- Planet by Name -----
        public async Task<Planet?> GetPlanetByNameAsync(string name)
        {
            name = name?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) return null;

            try
            {
                var response = await _httpClient.GetStringAsync($"planets/?search={Uri.EscapeDataString(name)}");
                var result = JsonSerializer.Deserialize<SwapiResult<Planet>>(response, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
                return result?.Results?.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        // ----- Starship by Name -----
        public async Task<Starship?> GetStarshipByNameAsync(string name)
        {
            name = name?.Trim() ?? "";
            if (string.IsNullOrEmpty(name)) return null;

            try
            {
                var response = await _httpClient.GetStringAsync($"starships/?search={Uri.EscapeDataString(name)}");
                var result = JsonSerializer.Deserialize<SwapiResult<Starship>>(response, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
                return result?.Results?.FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        // ---- Helper class for deserializing SWAPI results ----
        private class SwapiResult<T>
        {
            public int Count { get; set; }
            public string? Next { get; set; }
            public string? Previous { get; set; }
            public List<T> Results { get; set; } = new List<T>();
        }
    }
}
