using Xunit;
using Moq;
using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace backend.Tests.Controllers
{
    public class UserControllerTests
    {
        private readonly Mock<UserService> _userServiceMock;
        private readonly UserController _controller;

        public UserControllerTests()
        {
            _userServiceMock = new Mock<UserService>(null);
            _controller = new UserController(_userServiceMock.Object);
        }

        private void SetUserContextWithUserId(int userId)
        {
            var claims = new List<Claim>
            {
                new Claim("userId", userId.ToString())
            };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var principal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        [Fact]
        public void GetAll_ReturnsOkResult_WithListOfUsers()
        {
            var users = new List<User> { new User { ID = 1, Username = "john" } };
            _userServiceMock.Setup(service => service.GetAllUsers()).Returns(users);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<List<User>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public void GetById_UserExists_ReturnsOkResult()
        {
            var user = new User { ID = 1, Username = "john" };
            _userServiceMock.Setup(service => service.GetUserById(1)).Returns(user);

            var result = _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsType<User>(okResult.Value);
            Assert.Equal("john", returnValue.Username);
        }

        [Fact]
        public void GetById_UserDoesNotExist_ReturnsNotFound()
        {
            _userServiceMock.Setup(service => service.GetUserById(99)).Returns((User)null);

            var result = _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Update_UserIdMatches_ReturnsNoContent()
        {
            var userId = 1;
            SetUserContextWithUserId(userId);

            var existingUser = new User { ID = userId, Username = "john" };
            var updateModel = new UserPostPut { Username = "john", Password = "pass" };

            _userServiceMock.Setup(s => s.GetUserById(userId)).Returns(existingUser);

            var result = _controller.Update(userId, updateModel);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Update_UnauthorizedUser_ReturnsUnauthorized()
        {
            SetUserContextWithUserId(2); // ID diferente
            var updateModel = new UserPostPut { Username = "john", Password = "pass" };

            var result = _controller.Update(1, updateModel);

            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Você não tem permissão para atualizar este user.", unauthorized.Value);
        }

        [Fact]
        public void Update_UserNotFound_ReturnsNotFound()
        {
            var userId = 1;
            SetUserContextWithUserId(userId);

            var updateModel = new UserPostPut { Username = "john", Password = "pass" };
            _userServiceMock.Setup(service => service.GetUserById(userId)).Returns((User)null);

            var result = _controller.Update(userId, updateModel);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("User não encontrado.", notFound.Value);
        }

        [Fact]
        public void Delete_UserIdMatches_ReturnsNoContent()
        {
            var userId = 1;
            SetUserContextWithUserId(userId);

            var user = new User { ID = userId, Username = "john" };
            _userServiceMock.Setup(s => s.GetUserById(userId)).Returns(user);

            var result = _controller.Delete(userId);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Delete_UnauthorizedUser_ReturnsUnauthorized()
        {
            SetUserContextWithUserId(99); // ID diferente

            var result = _controller.Delete(1);

            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Você não tem permissão para apagar este user.", unauthorized.Value);
        }

        [Fact]
        public void Delete_UserNotFound_ReturnsNotFound()
        {
            var userId = 1;
            SetUserContextWithUserId(userId);
            _userServiceMock.Setup(service => service.GetUserById(userId)).Returns((User)null);

            var result = _controller.Delete(userId);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("User não encontrado.", notFound.Value);
        }
    }
}
