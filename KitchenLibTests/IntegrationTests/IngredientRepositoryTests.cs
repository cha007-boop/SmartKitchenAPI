using KitchenLib.Interfaces.Repositories;
using KitchenLib.Repositories;

namespace KitchenLibTests.IntegrationTests
{
    [DoNotParallelize]
    [TestClass]
    public sealed class IngredientRepositoryTests
    {
        private IIngredientRepository _ingredientRepository;

        [TestInitialize]
        public void TestInitialize()
        {
            _ingredientRepository = new IngredientRepository();
        }

        [TestMethod]
        public async Task GetAllAsync_ReturnsIngredientsFromDatabase()
        {
            IEnumerable<KitchenLib.Models.Ingredient> ingredients =
                await _ingredientRepository.GetAllAsync();

            Assert.IsNotNull(ingredients);
            Assert.IsTrue(ingredients.Any());
        }

        [TestMethod]
        public async Task GetByIdAsync_ExistingIngredient_ReturnsMappedIngredient()
        {
            List<KitchenLib.Models.Ingredient> ingredients =
                (await _ingredientRepository.GetAllAsync()).ToList();
            Assert.IsTrue(ingredients.Any(), "The ingredient database must contain at least one ingredient.");

            KitchenLib.Models.Ingredient expected = ingredients.First();

            KitchenLib.Models.Ingredient? result =
                await _ingredientRepository.GetByIdAsync(expected.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(expected.Id, result.Id);
            Assert.AreEqual(expected.Name, result.Name);
            Assert.AreEqual(expected.Description, result.Description);
            Assert.AreEqual(expected.ThumbnailUrl, result.ThumbnailUrl);
            Assert.AreEqual(expected.Type, result.Type);
        }

        [TestMethod]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            KitchenLib.Models.Ingredient? result =
                await _ingredientRepository.GetByIdAsync(int.MaxValue);

            Assert.IsNull(result);
        }
    }
}
