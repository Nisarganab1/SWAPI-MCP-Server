using System.Collections.Generic;
using System.Threading.Tasks;
using StarWarsMCPServer.Services;
using StarWarsMCPServer.Tools;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace StarWarsMCPServer
{
    [McpServerToolType]
    internal class StarWarsTools
    {
        private readonly IStarWarsService _service;

        public StarWarsTools(IStarWarsService service)
        {
            _service = service;
        }

        [McpServerTool]
        [Description("Get a character by ID")]
        public async Task<PersonCollection> GetCharacterById(
            [Description("ID of the character")] int id)
        {
            var person = await _service.GetPersonByIdAsync(id);
            return new PersonCollection
            {
                People = person != null ? new List<Person> { person } : new List<Person>()
            };
        }

        [McpServerTool]
        [Description("Get a planet by name")]
        public async Task<PlanetCollection> GetPlanetByName(
            [Description("Name of the planet")] string name)
        {
            var planet = await _service.GetPlanetByNameAsync(name);
            return new PlanetCollection
            {
                Planets = planet != null ? new List<Planet> { planet } : new List<Planet>()
            };
        }

        [McpServerTool]
        [Description("Get a starship by name")]
        public async Task<StarshipCollection> GetStarshipByName(
            [Description("Name of the starship")] string name)
        {
            var starship = await _service.GetStarshipByNameAsync(name);
            return new StarshipCollection
            {
                Starships = starship != null ? new List<Starship> { starship } : new List<Starship>()
            };
        }
    }
}
