using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace SmartKitchenAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class RecipesController : ControllerBase
    {
        private readonly IRecipeRepository _recipeRepository;

        public RecipesController(IRecipeRepository recipeRepository)
        {
            _recipeRepository = recipeRepository;
        }

        // GET: api/recipes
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
        [HttpGet("recipes/{id}")]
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

        // POST: api/recipes/Manuel
        [HttpPost("Manuel")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Recipe>> ManuelPost([FromBody] Recipe recipe)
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

