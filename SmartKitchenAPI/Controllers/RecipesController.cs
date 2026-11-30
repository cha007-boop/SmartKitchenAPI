using KitchenLib.Interfaces;
using Microsoft.AspNetCore.Mvc;
using KitchenLib.Models;

namespace SmartKitchenAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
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
        public async Task<ActionResult<IEnumerable<Recipe>>> Get()
        {
            var recipes = (await _recipeRepository.GetAllAsync()).ToList();

            if (recipes.Count == 0)
            {
                return NotFound();
            }

            return Ok(recipes);
        }

        // GET: api/recipes/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Recipe>> Get(int id)
        {
            var recipe = await _recipeRepository.GetByIdAsync(id);

            if (recipe is null)
            {
                return NotFound();
            }

            return Ok(recipe);
        }

        // POST: api/recipes
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Recipe>> Post([FromBody] Recipe recipe)
        {
            try
            {
                var createdRecipe = await _recipeRepository.AddAsync(recipe);

                return CreatedAtAction(
                    nameof(Get),
                    new { id = createdRecipe.Id },
                    createdRecipe);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/recipes/5
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Recipe>> Put(
            int id,
            [FromBody] Recipe recipe)
        {
            try
            {
                var updatedRecipe = await _recipeRepository.UpdateAsync(id, recipe);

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
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Recipe>> Delete(int id)
        {
            var deletedRecipe = await _recipeRepository.DeleteAsync(id);

            if (deletedRecipe is null)
            {
                return NotFound();
            }

            return Ok(deletedRecipe);
        }
    }
}

