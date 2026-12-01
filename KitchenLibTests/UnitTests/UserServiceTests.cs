using KitchenLib.Models;
using KitchenLib.Services;
using KitchenLibTests.Fakes;
using System;
using System.Collections.Generic;
using System.Text;

namespace KitchenLibTests.UnitTests
{
    [TestClass]
    public class UserServiceTests
    {
        [TestMethod]
        public async Task RegisterAsync_ValidUser_ReturnsUser()
        {
            // Arrange
            var repository = new FakeUserRepository();
            var service = new UserService(repository);

            // Act
            User result = await service.RegisterAsync(
                "testuser",
                "password123",
                "test@example.com"
            );

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
            Assert.AreEqual("testuser", result.Username);
            Assert.AreEqual("test@example.com", result.Email);
            Assert.AreNotEqual("password123", result.PasswordHash);

            Assert.IsTrue(
                BCrypt.Net.BCrypt.Verify("password123", result.PasswordHash)
            );
        }
    }
}
