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
    /// <summary>Provides authenticated grocery and ingredient endpoints.</summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class GroceriesController : ControllerBase
    {
        private readonly IGroceryService _groceryService;
        private readonly IRecipeRepository _recipeRepository;
        private readonly IIngredientRepository _ingredientRepository;
        private readonly IGroceryRepository _groceryRepository;

        /// <summary>Initializes the groceries controller.</summary>
        public GroceriesController(IGroceryService groceryService, IRecipeRepository recipeRepository, IIngredientRepository ingredientRepository, IGroceryRepository groceryRepository)
        {
            _groceryService = groceryService;
            _recipeRepository = recipeRepository;
            _ingredientRepository = ingredientRepository;
            _groceryRepository = groceryRepository;
        }

        // GET: api/<GroceriesController>
        /// <summary>Gets all groceries for the authenticated user.</summary>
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
        /// <summary>Gets all available ingredients.</summary>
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
        /// <summary>Gets an ingredient by identifier.</summary>
        /// <param name="id">The ingredient identifier.</param>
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

        // GET api/<GroceriesController>/5
        /// <summary>Gets a grocery by identifier.</summary>
        /// <param name="id">The grocery identifier.</param>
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
        /// <summary>Processes a scanned grocery barcode.</summary>
        /// <param name="scanRequestDto">The barcode and inventory operation.</param>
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
        /// <summary>Adds a grocery from manually entered values.</summary>
        /// <param name="request">The grocery details.</param>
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
        /// <summary>Updates a grocery owned by the authenticated user.</summary>
        /// <param name="id">The grocery identifier.</param>
        /// <param name="groceryDTO">The updated grocery values.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<Grocery>> Put(int id, [FromBody] GroceryDTO groceryDTO)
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
        /// <summary>Deletes a grocery owned by the authenticated user.</summary>
        /// <param name="id">The grocery identifier.</param>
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
