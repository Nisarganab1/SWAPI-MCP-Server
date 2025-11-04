using System.Collections.Generic;

namespace StarWarsMCPServer.Tools
{
    // Collection wrappers to match MCP return types
    public class PersonCollection
    {
        public List<Person> People { get; set; } = new();
    }

    public class PlanetCollection
    {
        public List<Planet> Planets { get; set; } = new();
    }

    public class StarshipCollection
    {
        public List<Starship> Starships { get; set; } = new();
    }

    // Models for Star Wars API objects
    public class Person
    {
        public string Name { get; set; } = "";
        public string Height { get; set; } = "";
        public string Mass { get; set; } = "";
        public string Hair_Color { get; set; } = "";
        public string Skin_Color { get; set; } = "";
        public string Eye_Color { get; set; } = "";
        public string Birth_Year { get; set; } = "";
        public string Gender { get; set; } = "";
        public string Url { get; set; } = "";
    }

    public class Planet
    {
        public string Name { get; set; } = "";
        public string Climate { get; set; } = "";
        public string Terrain { get; set; } = "";
        public string Population { get; set; } = "";
        public string Url { get; set; } = "";
    }

    public class Starship
    {
        public string Name { get; set; } = "";
        public string Model { get; set; } = "";
        public string Manufacturer { get; set; } = "";
        public string Crew { get; set; } = "";
        public string Url { get; set; } = "";
    }
}
