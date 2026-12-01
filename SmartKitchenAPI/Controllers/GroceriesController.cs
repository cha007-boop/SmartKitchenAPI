using KitchenLib.Interfaces.Repositories;
using KitchenLib.Interfaces.Services;
using KitchenLib.Models;
using KitchenLib.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartKitchenAPI.Models;
using System.Security.Claims;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SmartKitchenAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GroceriesController : ControllerBase
    {
        private readonly IGroceryService _groceryService;
        private readonly IRecipeRepository _recipeRepository;
        private readonly IIngredientRepository _ingredientRepository;
        private readonly IGroceryRepository _groceryRepository;

        public GroceriesController(IGroceryService groceryService, IRecipeRepository recipeRepository, IIngredientRepository ingredientRepository, IGroceryRepository groceryRepository)
        {
            _groceryService = groceryService;
            _recipeRepository = recipeRepository;
            _ingredientRepository = ingredientRepository;
            _groceryRepository = groceryRepository;
        }

        // GET: api/<GroceriesController>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<IEnumerable<Grocery>>> Get()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var groceries = (await _groceryService.GetAllAsync(userId)).ToList();
            if (groceries.Count == 0)
            {
                return NotFound();
            }
            return Ok(groceries);
        }

        // Get api/<GroceriesController>/ingredients
        [HttpGet("ingredients")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<Ingredient>> GetIngredients()
        {
            var ingredients = _ingredientRepository.GetAllAsync().Result.ToList();
            if (ingredients.Count == 0)
            {
                return NotFound();
            }
            return Ok(ingredients);
        }

        // Get api/<GroceriesController>/ingredients/{id}
        [HttpGet("ingredients/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Ingredient> GetIngredient(int id)
        {
            var ingredient = _ingredientRepository.GetByIdAsync(id).Result;
            if (ingredient == null)
            {
                return NotFound();
            }
            return Ok(ingredient);
        }

        // Get api/<GroceriesController>/recipes
        [HttpGet("recipes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<Recipe>> GetRecipes()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var recipes = _recipeRepository.GetAllAsync(userId).Result.ToList();
            if (recipes.Count == 0)
            {
                return NotFound();
            }
            return Ok(recipes);
        }

        // Get api/<GroceriesController>/recipes/{id}
        [HttpGet("recipes/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Recipe> GetRecipe(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var recipe = _recipeRepository.GetByIdAsync(id, userId).Result;
            if (recipe == null)
            {
                return NotFound();
            }
            return Ok(recipe);
        }

        // GET api/<GroceriesController>/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Grocery>> Get(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var grocery = await _groceryService.GetByIdAsync(id, userId);
            if (grocery == null)
            {
                return NotFound();
            }
            return Ok(grocery);
        }

        // POST api/<GroceriesController/scan>
        [HttpPost("scan")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Grocery>> Post([FromBody] ScanRequestDTO scanRequestDto)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                if (userId == 0)
                    return Unauthorized();

                var grocery = await _groceryService.ProcessScanAsync(scanRequestDto.Barcode, scanRequestDto.Mode, userId);
                return Ok(grocery);
            }
            catch (HttpRequestException ex)
            {
                if (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound($"Product with barcode {scanRequestDto.Barcode} not found.");
                }
                if (ex.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    return BadRequest($"Bad request for barcode {scanRequestDto.Barcode}: {ex.Message}");
                }
                throw; 
            }
            catch (Exception ex)
            {
                return BadRequest($"An error occurred: {ex.Message}");
            }

        }

        // POST api/<GroceriesController/Manuel
        [HttpPost("Manuel")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Grocery>> ManuelPost([FromBody] ManualGroceryRequestDTO request)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            var grocery = await _groceryService.ManuelAddAsync(request.Name, request.Ingredient, request.Quantity, userId);
            if (grocery == null)
            {
                return NotFound();
            }
            return Ok(grocery);
        }

        // PUT api/<GroceriesController>/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async  Task<ActionResult<Grocery>> Put(int id, [FromBody] GroceryDTO groceryDTO)
        {
            try
            {
                int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                if (userId == 0)
                    return Unauthorized();
                
                Grocery? grocery = await _groceryService.UpdateAsync(id, new Grocery
                {
                    Id = id,
                    Name = groceryDTO.Name,
                    Barcode = groceryDTO.Barcode,
                    Quantity = groceryDTO.Quantity,
                    Ingredient = groceryDTO.Ingredient
                }, userId);
                if (grocery == null)
                {
                    return NotFound();
                }
                return Ok(grocery);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<GroceriesController>/5
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Grocery>> Delete(int id)
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (userId == 0)
                return Unauthorized();

            Grocery? grocery = await _groceryRepository.DeleteAsync(id, userId);
            if (grocery == null)
            {
                return NotFound();
            }
            return Ok(grocery);
        }

        //// PUT api/<GroceriesController>/5/add
        //[HttpPut("{id}/add")]
        //public ActionResult<Grocery> AddQuantity(int id)
        //{
        //    Grocery? grocery = _groceryService.AddQuantity(id).Result;
        //    if (grocery == null)
        //    {
        //        return NotFound();
        //    }
        //    return Ok(grocery);
        //}
    }
}
