using KitchenLib.Interfaces.Repositories;
using KitchenLib.Models;
using KitchenLib.Repositories;
using Microsoft.Data.SqlClient;

namespace KitchenLibTests.IntegrationTests
{
    [DoNotParallelize]
    [TestClass]
    public sealed class UserRepositoryTests
    {
        private const string ConnectionString = "Server=tcp:smartkitchenserver.database.windows.net,1433;Initial Catalog=test-db;Persist Security Info=False;User ID=smartkitchen;Password=Password123;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
        private IUserRepository _userRepository;
        private string? _testUsername;

        [TestInitialize]
        public void TestInitialize()
        {
            _userRepository = new UserRepository(ConnectionString);
        }

        [TestCleanup]
        public async Task TestCleanupAsync()
        {
            if (_testUsername is null)
            {
                return;
            }

            await using SqlConnection connection = new(ConnectionString);
            await connection.OpenAsync();
            await using SqlCommand command = new(
                "DELETE FROM Users WHERE Username = @Username",
                connection);
            command.Parameters.AddWithValue("@Username", _testUsername);
            await command.ExecuteNonQueryAsync();
        }

        [TestMethod]
        public async Task AddAsync_AndGetByIdAsync_ReturnsPersistedUser()
        {
            User user = CreateUser();

            User addedUser = await _userRepository.AddAsync(user);
            User? result = await _userRepository.GetByIdAsync(addedUser.Id);

            Assert.IsTrue(addedUser.Id > 0);
            Assert.IsNotNull(result);
            Assert.AreEqual(addedUser.Id, result.Id);
            Assert.AreEqual(user.Username, result.Username);
            Assert.AreEqual(user.Email, result.Email);
            Assert.AreEqual(user.PasswordHash, result.PasswordHash);
        }

        [TestMethod]
        public async Task GetByUsernameAsync_ReturnsPersistedUser()
        {
            User user = await AddTestUserAsync();

            User? result = await _userRepository.GetByUsernameAsync(user.Username);

            Assert.IsNotNull(result);
            Assert.AreEqual(user.Id, result.Id);
            Assert.AreEqual(user.Email, result.Email);
        }

        [TestMethod]
        public async Task GetByEmailAsync_ReturnsPersistedUser()
        {
            User user = await AddTestUserAsync();

            User? result = await _userRepository.GetByEmailAsync(user.Email);

            Assert.IsNotNull(result);
            Assert.AreEqual(user.Id, result.Id);
            Assert.AreEqual(user.Username, result.Username);
        }

        [TestMethod]
        public async Task GetByIdAsync_NonExistentId_ReturnsNull()
        {
            User? result = await _userRepository.GetByIdAsync(int.MaxValue);

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task GetByUsernameAsync_NonExistentUsername_ReturnsNull()
        {
            User? result = await _userRepository.GetByUsernameAsync(
                $"missing-user-{Guid.NewGuid():N}");

            Assert.IsNull(result);
        }

        [TestMethod]
        public async Task GetByEmailAsync_NonExistentEmail_ReturnsNull()
        {
            User? result = await _userRepository.GetByEmailAsync(
                $"missing-{Guid.NewGuid():N}@example.com");

            Assert.IsNull(result);
        }

        private async Task<User> AddTestUserAsync()
        {
            User user = CreateUser();
            return await _userRepository.AddAsync(user);
        }

        private User CreateUser()
        {
            _testUsername = $"integration-user-{Guid.NewGuid():N}";
            return new User
            {
                Username = _testUsername,
                Email = $"{_testUsername}@example.com",
                PasswordHash = "integration-test-hash"
            };
        }
    }
}
