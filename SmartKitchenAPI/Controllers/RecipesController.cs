using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SmartKitchenAPI.Controllers
{
    /// <summary>Provides authenticated recipe endpoints.</summary>
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly IRecipeRepository _recipeRepository;

        /// <summary>Initializes the recipes controller.</summary>
        public RecipesController(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        // GET: api/recipes
        /// <summary>Gets recipes available to the authenticated user.</summary>
        /// <response code="200">Returns the list of recipes</response>
        /// <response code="404">If no recipes are found</response>
        /// <response code="401">If the user is unauthorized</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<Recipe>>> Get()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var recipes = (await _recipeRepository.GetAllAsync(userId)).ToList();

            if (recipes.Count == 0)
            {
                return NotFound();
            }

            return Ok(recipes);
        }

        // GET: api/recipes/5
        /// <summary>Gets a recipe by identifier.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <response code="200">Returns the recipe</response>
        /// <response code="404">If the recipe is not found</response>
        /// <response code="401">If the user is unauthorized</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Recipe>> Get(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var recipe = await _recipeRepository.GetByIdAsync(id, userId);

            if (recipe is null)
            {
                return NotFound();
            }

            return Ok(recipe);
        }

        // POST: api/recipes
        /// <summary>Creates a recipe for the authenticated user.</summary>
        /// <param name="recipe">The recipe to create.</param>
        /// <response code="201">Returns the created recipe</response>
        /// <response code="400">If the recipe is invalid</response>
        /// <response code="401">If the user is unauthorized</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Recipe>> Post([FromBody] Recipe recipe)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var createdRecipe = await _recipeRepository.AddAsync(recipe);
            if (createdRecipe == null)
            {
                return NotFound();
            }
            return Created($"/api/Recipes/{createdRecipe.Id}", createdRecipe);
        }

        // PUT: api/recipes/5
        /// <summary>Updates a recipe for the authenticated user.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <param name="recipe">The updated recipe.</param>
        /// <response code="200">Returns the updated recipe</response>
        /// <response code="400">If the recipe is invalid</response>
        /// <response code="401">If the user is unauthorized</response>
        /// <response code="404">If the recipe is not found</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Recipe>> Put(int id, [FromBody] Recipe recipe)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                if (userId == 0)
                    return Unauthorized();

                var updatedRecipe = await _recipeRepository.UpdateAsync(id, userId, recipe);

                if (updatedRecipe is null)
                {
                    return NotFound();
                }
                return Ok(updatedRecipe);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/recipes/5
        /// <summary>Deletes a recipe for the authenticated user.</summary>
        /// <param name="id">The recipe identifier.</param>
        /// <response code="200">Returns the deleted recipe</response>
        /// <response code="401">If the user is unauthorized</response>
        /// <response code="404">If the recipe is not found</response>
        [HttpDelete("id")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Recipe>> Delete(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var deletedRecipe = await _recipeRepository.DeleteAsync(id, userId);

            if (deletedRecipe is null)
            {
                return NotFound();
            }
            return Ok(deletedRecipe);
        }
    }
}

