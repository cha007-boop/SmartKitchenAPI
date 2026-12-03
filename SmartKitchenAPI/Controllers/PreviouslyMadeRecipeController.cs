using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SmartKitchenAPI.Controllers
{
    /// <summary>Provides access to recipes previously prepared by a user.</summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PreviouslyMadeRecipeController : Controller
    {
        private readonly IRecipeRepository _recipeRepository;

        /// <summary>Initializes the controller.</summary>
        public PreviouslyMadeRecipeController(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        // GET: api/PreviouslyMadeRecipe
        /// <summary>Gets previously prepared recipes.</summary>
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
        /// <summary>Records a recipe as previously prepared.</summary>
        /// <param name="recipeId">The recipe identifier.</param>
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
