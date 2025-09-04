using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ActividadAutonoma.Models;
using System.Collections.Generic;

namespace ActividadAutonoma.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Pokemon>> GetPokemons(int limit = 20, int offset = 0)
        {
            var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?limit={limit}&offset={offset}");
            var pokemonResponse = JsonConvert.DeserializeObject<PokemonResponse>(response) ?? new PokemonResponse();

            var pokemons = new List<Pokemon>();

            foreach (var p in pokemonResponse.results)
            {
                var detailsJson = await _httpClient.GetStringAsync(p.url);
                dynamic details = JsonConvert.DeserializeObject(detailsJson);

                var types = new List<string>();
                if (details?.types != null)
                    foreach (var t in details.types)
                        types.Add((string?)t.type.name ?? "");

                var abilities = new List<string>();
                if (details?.abilities != null)
                    foreach (var a in details.abilities)
                        abilities.Add((string?)a.ability.name ?? "");

                pokemons.Add(new Pokemon
                {
                    name = p.name ?? "Desconocido",
                    url = p.url ?? "",
                    imageUrl = details?.sprites?.other?["official-artwork"]?.front_default ?? "",
                    height = details?.height ?? 0,
                    weight = details?.weight ?? 0,
                    types = types,
                    abilities = abilities
                });
            }

            return pokemons;
        }

        public async Task<Pokemon?> GetPokemonByName(string name)
        {
            try
            {
                var detailsJson = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{name.ToLower()}");
                dynamic details = JsonConvert.DeserializeObject(detailsJson);

                var types = new List<string>();
                if (details?.types != null)
                    foreach (var t in details.types)
                        types.Add((string?)t.type.name ?? "");

                var abilities = new List<string>();
                if (details?.abilities != null)
                    foreach (var a in details.abilities)
                        abilities.Add((string?)a.ability.name ?? "");

                return new Pokemon
                {
                    name = details?.name ?? "Desconocido",
                    url = $"https://pokeapi.co/api/v2/pokemon/{name.ToLower()}",
                    imageUrl = details?.sprites?.other?["official-artwork"]?.front_default ?? "",
                    height = details?.height ?? 0,
                    weight = details?.weight ?? 0,
                    types = types,
                    abilities = abilities
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
