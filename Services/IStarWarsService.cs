using System.Threading.Tasks;
using StarWarsMCPServer.Tools;

namespace StarWarsMCPServer.Services
{
    public interface IStarWarsService
    {
        // Only the three tools you want
        Task<Person?> GetPersonByIdAsync(int id);
        Task<Planet?> GetPlanetByNameAsync(string name);
        Task<Starship?> GetStarshipByNameAsync(string name);
    }
}
