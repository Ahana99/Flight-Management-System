using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using UserService.Controllers;
using UserService.Data;
using UserService.DTOs;
using UserService.Models;

namespace UserService.Tests
{
    [TestClass]
    public class AuthControllerTests
    {

        private UserDbContext GetContext()
        {
            var options = new DbContextOptionsBuilder<UserDbContext>()
                .UseInMemoryDatabase(databaseName: "UserTestDb_" + System.Guid.NewGuid())
                .Options;

            return new UserDbContext(options);
        }

        // Helper method to create a configuration with a test JWT key
        private IConfiguration GetConfig()
        {
            var configData = new Dictionary<string, string>
            {
               { "Jwt:Key", "ThisIsASecretKeyForTesting_1234567890_LONG_ENOUGH" }
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(configData)
                .Build();
        }

        // Helper method to create the controller with the test context and configuration
        private AuthController GetController(UserDbContext context)
        {
            return new AuthController(context, GetConfig());
        }

        [TestMethod]
        public void Register_ValidUser_ReturnsOk()
        {
            var context = GetContext();
            var controller = GetController(context);

            var dto = new RegisterDto
            {
                Username = "testuser",
                Password = "123",
                Role = "Traveler"
            };

            var result = controller.Register(dto);

            Assert.IsInstanceOfType(result, typeof(OkObjectResult));
            Assert.AreEqual(1, context.Users.CountAsync().Result);
        }

        // Test Method to check if duplicate user registration returns BadRequest
        [TestMethod]
        public void Register_DuplicateUser_ReturnsBadRequest()
        {
            var context = GetContext();

            context.Users.Add(new User
            {
                Username = "testuser",
                PasswordHash = "123",
                Role = "Traveler"
            });
            context.SaveChanges();

            var controller = GetController(context);

            var dto = new RegisterDto
            {
                Username = "testuser",
                Password = "123",
                Role = "Traveler"
            };

            var result = controller.Register(dto);

            Assert.IsInstanceOfType(result, typeof(BadRequestObjectResult));
        }

        //Test Method to check if valid user login returns a JWT token
        [TestMethod]
        public void Login_ValidUser_ReturnsToken()
        {
            var context = GetContext();

            context.Users.Add(new User
            {
                Username = "testuser",
                PasswordHash = "123",
                Role = "Traveler"
            });
            context.SaveChanges();

            var controller = GetController(context);

            var dto = new LoginDto
            {
                Username = "testuser",
                Password = "123"
            };

            var result = controller.Login(dto) as OkObjectResult;

            Assert.IsNotNull(result);
            Assert.IsInstanceOfType(result.Value, typeof(string)); // JWT token string
        }

        //Test Method to check if invalid user login returns Unauthorized
        [TestMethod]
        public void Login_InvalidUser_ReturnsUnauthorized()
        {
            var context = GetContext();
            var controller = GetController(context);

            var dto = new LoginDto
            {
                Username = "wrong",
                Password = "wrong"
            };

            var result = controller.Login(dto);

            Assert.IsInstanceOfType(result, typeof(UnauthorizedObjectResult));
        }
    }
}