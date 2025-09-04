using System.Collections.Generic;

namespace ActividadAutonoma.Models
{
    public class Pokemon
    {
        public string name { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
        public string imageUrl { get; set; } = string.Empty;
        public int height { get; set; } = 0;
        public int weight { get; set; } = 0;
        public List<string> types { get; set; } = new List<string>();
        public List<string> abilities { get; set; } = new List<string>();
    }

    public class PokemonResponse
    {
        public int count { get; set; } = 0;
        public string? next { get; set; }
        public string? previous { get; set; }
        public List<Pokemon> results { get; set; } = new List<Pokemon>();
    }
}
