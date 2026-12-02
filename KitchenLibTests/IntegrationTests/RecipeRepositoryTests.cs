using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using KitchenLib.Repositories;
using Microsoft.Data.SqlClient;

namespace KitchenLibTests.IntegrationTests
{
    [DoNotParallelize]
    [TestClass]
    public sealed class RecipeRepositoryTests
    {
        private const int UserId = 1;
        private const string ConnectionString = "Server=tcp:smartkitchenserver.database.windows.net,1433;Initial Catalog=test-db;Persist Security Info=False;User ID=smartkitchen;Password=Password123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
        private IRecipeRepository _recipeRepository;
        private string? _testRecipeNamePrefix;

        [TestInitialize]
        public void TestInitialize()
        {
            _recipeRepository = new RecipeRepository(ConnectionString);
        }

        [TestCleanup]
        public async Task TestCleanupAsync()
        {
            if (_testRecipeNamePrefix is null)
            {
                return;
            }

            await using SqlConnection connection = new(ConnectionString);
            await connection.OpenAsync();
            await using SqlCommand command = new(
                "DELETE FROM Recipes WHERE Name LIKE @NamePrefix",
                connection);
            command.Parameters.AddWithValue("@NamePrefix", $"{_testRecipeNamePrefix}%");
            await command.ExecuteNonQueryAsync();
        }

        [TestMethod]
        public async Task AddAsync_AndGetByIdAsync_ReturnsPersistedRecipe()
        {
            Recipe recipe = CreateRecipe();

            Recipe addedRecipe = await _recipeRepository.AddAsync(recipe);
            Recipe? result = await _recipeRepository.GetByIdAsync(addedRecipe.Id, UserId);

            Assert.IsTrue(addedRecipe.Id > 0);
            Assert.IsNotNull(result);
            AssertRecipeMatches(addedRecipe, result);
        }

        [TestMethod]
        public async Task GetAllAsync_ReturnsAddedRecipeForUser()
        {
            Recipe recipe = await AddTestRecipeAsync();

            IEnumerable<Recipe> recipes = await _recipeRepository.GetAllAsync(UserId);
            Recipe? result = recipes.SingleOrDefault(r => r.Id == recipe.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(recipe.Name, result.Name);
            Assert.AreEqual(recipe.UserId, result.UserId);
        }

        [TestMethod]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            Recipe? result = await _recipeRepository.GetByIdAsync(int.MaxValue, UserId);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task UpdateAsync_UpdatesPersistedRecipe()
        {
            Recipe recipe = await AddTestRecipeAsync();
            Recipe updatedRecipe = CreateRecipe("-updated");
            updatedRecipe.Id = recipe.Id;
            updatedRecipe.Category = "Updated category";
            updatedRecipe.IngredientStrings = ["Sugar"];
            updatedRecipe.Measures = ["1 cup"];

            Recipe? updateResult = await _recipeRepository.UpdateAsync(
                recipe.Id,
                UserId,
                updatedRecipe);
            Recipe? result = await _recipeRepository.GetByIdAsync(recipe.Id, UserId);

            Assert.IsNotNull(updateResult);
            Assert.IsNotNull(result);
            AssertRecipeMatches(updatedRecipe, result);
        }

        [TestMethod]
        public async Task UpdateAsync_NonExistentId_ReturnsNull()
        {
            Recipe? result = await _recipeRepository.UpdateAsync(
                int.MaxValue,
                UserId,
                CreateRecipe());

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task DeleteAsync_RemovesPersistedRecipe()
        {
            Recipe recipe = await AddTestRecipeAsync();

            Recipe? deletedRecipe = await _recipeRepository.DeleteAsync(recipe.Id, UserId);
            Recipe? result = await _recipeRepository.GetByIdAsync(recipe.Id, UserId);

            Assert.IsNotNull(deletedRecipe);
            Assert.AreEqual(recipe.Id, deletedRecipe.Id);
            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task DeleteAsync_NonExistentId_ReturnsNull()
        {
            Recipe? result = await _recipeRepository.DeleteAsync(int.MaxValue, UserId);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task AddAsync_EmptyName_ThrowsArgumentException()
        {
            Recipe recipe = CreateRecipe();
            recipe.Name = string.Empty;

            await Assert.ThrowsAsync<ArgumentException>(() => _recipeRepository.AddAsync(recipe));
        }

        private async Task<Recipe> AddTestRecipeAsync()
        {
            return await _recipeRepository.AddAsync(CreateRecipe());
        }

        private Recipe CreateRecipe(string suffix = "")
        {
            _testRecipeNamePrefix = $"integration-recipe-{Guid.NewGuid():N}";
            return new Recipe
            {
                Name = $"{_testRecipeNamePrefix}{suffix}",
                AlternateName = "Integration recipe",
                Category = "Test",
                Area = "Test area",
                Country = "Test country",
                Instructions = "Mix and cook.",
                ThumbnailUrl = "https://example.test/recipe.jpg",
                Tags = "integration,test",
                YoutubeUrl = "https://example.test/video",
                IngredientStrings = ["Flour", "Water"],
                Measures = ["1 cup", "2 cups"],
                UserId = UserId
            };
        }

        private static void AssertRecipeMatches(Recipe expected, Recipe actual)
        {
            Assert.AreEqual(expected.Id, actual.Id);
            Assert.AreEqual(expected.Name, actual.Name);
            Assert.AreEqual(expected.AlternateName, actual.AlternateName);
            Assert.AreEqual(expected.Category, actual.Category);
            Assert.AreEqual(expected.Area, actual.Area);
            Assert.AreEqual(expected.Country, actual.Country);
            Assert.AreEqual(expected.Instructions, actual.Instructions);
            Assert.AreEqual(expected.ThumbnailUrl, actual.ThumbnailUrl);
            Assert.AreEqual(expected.Tags, actual.Tags);
            Assert.AreEqual(expected.YoutubeUrl, actual.YoutubeUrl);
            Assert.AreEqual(expected.UserId, actual.UserId);
            CollectionAssert.AreEqual(expected.IngredientStrings, actual.IngredientStrings);
            CollectionAssert.AreEqual(expected.Measures, actual.Measures);
        }
    }
}
