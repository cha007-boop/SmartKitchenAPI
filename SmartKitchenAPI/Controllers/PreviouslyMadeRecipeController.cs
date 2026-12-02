using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SmartKitchenAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PreviouslyMadeRecipeController : Controller
    {
        private readonly IRecipeRepository _recipeRepository;

        public PreviouslyMadeRecipeController(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        // GET: api/PreviouslyMadeRecipe
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<Recipe>>> Get()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
            {
                return Unauthorized();
            }

            var recipes = (await _recipeRepository.GetAllPreviouslyAsync(userId)).ToList();

            if (recipes.Count == 0)
            {
                return NotFound();
            }

            return Ok(recipes);
        }

        // POST: api/PreviouslyMadeRecipe
        [HttpPost("{recipeId}")]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult> Post(int recipeId)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
            {
                return Unauthorized();
            }

            await _recipeRepository.CreatePreviouslyEntryAsync(userId,recipeId);
            return Ok();
        }
    }
}
