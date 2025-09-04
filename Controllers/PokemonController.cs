using ActividadAutonoma.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ActividadAutonoma.Controllers
{
    public class PokemonController : Controller
    {
        private readonly PokemonService _pokemonService;

        public PokemonController(PokemonService pokemonService)
        {
            _pokemonService = pokemonService;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 12;
            int offset = (page - 1) * pageSize;

            var pokemons = await _pokemonService.GetPokemons(pageSize, offset);

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPokemons = 1000;

            return View(pokemons);
        }

        public async Task<IActionResult> Details(string name)
        {
            var pokemon = await _pokemonService.GetPokemonByName(name);
            if (pokemon == null) return NotFound();
            return View(pokemon);
        }
    }
}


