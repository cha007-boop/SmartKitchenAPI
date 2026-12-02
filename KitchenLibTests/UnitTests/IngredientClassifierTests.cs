using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using KitchenLib.Services;
using KitchenLibTests.Fakes;

namespace KitchenLibTests.UnitTests
{
    [TestClass]
    public class IngredientClassifierTests
    {
        private IngredientClassifier _classifier;
        private IIngredientRepository _ingredientRepository;

        [TestInitialize]
        public void TestInitialize()
        {
            _ingredientRepository = new FakeIngredientCatalog();
            _classifier = new IngredientClassifier(_ingredientRepository);
        }

        [TestMethod]
        [DataRow("Whole Milk ", "en:Milk", "Milk")]
        [DataRow("6 piece chicken breast", "en:chicken", "Chicken")]
        [DataRow("Fresh Tomatos 100g", "tomato", "Tomato")]
        [DataRow("Fresh Tomatos 100g", "tomatoes", "Tomato")]
        [DataRow("Whole Milk ", "Milks", "Milk")]
        [DataRow("", "en:olive-oil", "Olive Oil")]

        public async Task ClassifyAsync_MatchesByCategoryString(string productName, string productCategories, string ingredientName)
        {
            // Arrange
            var product = new ProductInfo
            {
                Name = productName,
                Categories = productCategories
            };

            // Act
            Ingredient? result = await _classifier.ClassifyAsync(product);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(ingredientName, result.Name);
        }

        [TestMethod]
        public async Task ClassifyAsync_MatchesByProductName_WhenCategoryDoesNotMatch()
        {
            Ingredient? result = await _classifier.ClassifyAsync(new ProductInfo
            {
                Name = "Olive Oil",
                Categories = "Cooking ingredient"
            });

            Assert.IsNotNull(result);
            Assert.AreEqual("Olive Oil", result.Name);
        }

        [TestMethod]
        public async Task ClassifyAsync_ThrowsArgumentException_WhenNoIngredientMatches()
        {
            ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(() =>
                _classifier.ClassifyAsync(new ProductInfo
                {
                    Name = "Unknown product",
                    Categories = "Unknown category"
                }));

            StringAssert.Contains(exception.Message, "Unknown product");
        }

        [TestMethod]
        public async Task ClassifyAsync_ThrowsArgumentNullException_WhenProductInfoIsNull()
        {
            await Assert.ThrowsAsync<ArgumentNullException>(() => _classifier.ClassifyAsync(null!));
        }

        [TestMethod]
        public void Constructor_ThrowsArgumentNullException_WhenRepositoryIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => new IngredientClassifier(null!));
        }


    }
}
