using KitchenLib.Interfaces.Repositories;
using KitchenLib.Interfaces.Services;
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
        private IUserService _userService;

        [TestInitialize]
        public void TestInitialize()
        {
            var userRepository = new FakeUserRepository();
            _userService = new UserService(userRepository);
        }

        [TestMethod]
        [DataRow("testuser", "password123", "test@example.com")]
        [DataRow("testuser3", "VerySecUrEasda", "")]
        public async Task RegisterAsync_ValidUser_ReturnsUser(string username, string password, string email)
        {
            // Arrange
            User userToAdd = new User
            {
                Username = username,
                Email = email
            };

            // Act
            User result = await _userService.RegisterAsync(userToAdd.Username, password, userToAdd.Email);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
            Assert.AreEqual(username, result.Username);
            Assert.AreEqual(email, result.Email);
        }

        [TestMethod]
        public async Task RegisterAsync_TakenUsername_ThrowsInvalidOperationException()
        {
            // Arrange
            User user1 = new User
            {
                Username = "Test",
                Email = "test@example.com"
            };
            User user2 = new User
            {
                Username = user1.Username,
                Email = "test@example.com"
            };
            string password1 = "password";
            string password2 = "betterPassword";

            await _userService.RegisterAsync(user1.Username, password1, user1.Email);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _userService.RegisterAsync(user2.Username, password2, user2.Email));
        }

        [TestMethod]
        public async Task RegisterAsync_TakenEmail_ThrowsInvalidOperationException()
        {
            // Arrange
            User user1 = new User
            {
                Username = "Test",
                Email = "test@example.com"
            };
            User user2 = new User
            {
                Username = "Test2",
                Email = user1.Email
            };
            string password1 = "password";
            string password2 = "betterPassword";

            await _userService.RegisterAsync(user1.Username, password1, user1.Email);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            await _userService.RegisterAsync(user2.Username, password2, user2.Email));
        }

        [TestMethod]
        [DataRow("password")]
        public async Task RegisterAsync_PasswordIsHashed(string password)
        {
            // Act
            User result = await _userService.RegisterAsync("testuser", password, "example@example.com");

            // Assert
            Assert.AreNotEqual(password, result.PasswordHash);
            Assert.IsTrue(BCrypt.Net.BCrypt.Verify(password, result.PasswordHash));
        }

        [TestMethod]
        public async Task RegisterAsync_WithoutEmail_UsesEmptyEmail()
        {
            User result = await _userService.RegisterAsync("no-email-user", "password");

            Assert.AreEqual("no-email-user", result.Username);
            Assert.AreEqual(string.Empty, result.Email);
            Assert.IsFalse(string.IsNullOrWhiteSpace(result.PasswordHash));
        }

        [TestMethod]
        [DataRow("username", "password")]
        public async Task AuthenticateAsync_ValidCredentials_ReturnsUser(string username, string password)
        {
            // Arrange
            await _userService.RegisterAsync(username, password);

            // Act
            User? user = await _userService.AuthenticateAsync(username, password);

            // Assert
            Assert.IsNotNull(user);
            Assert.AreEqual(username, user.Username);

        }

        [TestMethod]
        public async Task AuthenticateAsync_IncorrectPassword_ReturnsNull()
        {
            // Arrange 
            string username = "username";
            string password = "password";
            await _userService.RegisterAsync(username, password);

            // Act 
            User? user = await _userService.AuthenticateAsync(username, password + "WRONG");

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public async Task AuthenticateAsync_IncorrectUsername_ReturnsNull()
        {
            // Arrange 
            string username = "username";
            string password = "password";
            await _userService.RegisterAsync(username, password);

            // Act 
            User? user = await _userService.AuthenticateAsync(username + "WRONG", password);

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public async Task AuthenticateAsync_UnknownUsername_ReturnsNull()
        {
            User? user = await _userService.AuthenticateAsync("missing-user", "password");

            Assert.IsNull(user);
        }

        [TestMethod]
        public async Task AuthenticateAsync_UsernameComparisonIsCaseInsensitive()
        {
            await _userService.RegisterAsync("CaseSensitiveUser", "password");

            User? user = await _userService.AuthenticateAsync("casesensitiveuser", "password");

            Assert.IsNotNull(user);
            Assert.AreEqual("CaseSensitiveUser", user.Username);
        }

        [TestMethod]
        public async Task DeleteAsync_ExistingUser_ReturnsTrueAndRemovesUser()
        {
            User registeredUser = await _userService.RegisterAsync("user-to-delete", "password");

            bool deleted = await _userService.DeleteAsync(registeredUser.Id);

            Assert.IsTrue(deleted);
            Assert.IsNull(await _userService.AuthenticateAsync("user-to-delete", "password"));
        }

        [TestMethod]
        public async Task DeleteAsync_UnknownUser_ReturnsFalse()
        {
            bool deleted = await _userService.DeleteAsync(999);

            Assert.IsFalse(deleted);
        }
    }
}
