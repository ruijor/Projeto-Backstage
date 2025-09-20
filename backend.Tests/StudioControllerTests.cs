using Xunit;
using Moq;
using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Reflection;

namespace backend.Tests.Controllers
{
    public class StudioControllerTests
    {
        private readonly Mock<StudioService> _mockService;
        private readonly StudioController _controller;

        public StudioControllerTests()
        {
            _mockService = new Mock<StudioService>(null);
            _controller = new StudioController(_mockService.Object);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim("userId", "2")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext()
            {
                HttpContext = new DefaultHttpContext() { User = user }
            };
        }

        [Fact]
        public void GetAllStudios_ReturnsOkResult()
        {
            var studios = new List<Studio> { new Studio { Id = 1, Type = "Música" } };
            _mockService.Setup(s => s.GetAllStudios()).Returns(studios);

            var actionResult = _controller.GetAllStudios();
            var result = Assert.IsType<ActionResult<List<Studio>>>(actionResult);
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var value = Assert.IsType<List<Studio>>(okResult.Value);
            Assert.Single(value);
        }

        [Fact]
        public void GetStudioById_ReturnsOk_IfExists()
        {
            var studio = new Studio { Id = 1, Type = "Música" };
            _mockService.Setup(s => s.GetStudioById(1)).Returns(studio);

            var result = _controller.GetStudioById(1);
            var actionResult = Assert.IsType<ActionResult<Studio>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var value = Assert.IsType<Studio>(okResult.Value);
            Assert.Equal("Música", value.Type);
        }

        [Fact]
        public void GetStudioById_ReturnsNotFound_IfNotExists()
        {
            _mockService.Setup(s => s.GetStudioById(99)).Returns((Studio)null);

            var result = _controller.GetStudioById(99);
            var actionResult = Assert.IsType<ActionResult<Studio>>(result);
            Assert.IsType<NotFoundResult>(actionResult.Result);
        }

        [Fact]
        public void AddStudio_ReturnsOk()
        {
            var postModel = new StudioPostPut
            {
                Type = "Música",
                PriceCoverage = 100,
                LocationId = 1,
                Owner = 2
            };

            var result = _controller.AddStudio(postModel);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode ?? 200);
            var message = GetAnonymousMessage(okResult.Value);
            Assert.Equal("Studio criado com sucesso!", message);

            _mockService.Verify(s => s.AddStudio(postModel), Times.Once);
        }

        [Fact]
        public void UpdateStudio_ReturnsOk_WhenStudioExists_AndUserIsOwner()
        {
            var update = new StudioPostPut { Type = "Nova", PriceCoverage = 50, LocationId = 3, Owner = 2 };
            _mockService.Setup(s => s.GetStudioById(1)).Returns(new Studio { Id = 1, Owner = 2 });

            var result = _controller.UpdateStudio(1, update);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode ?? 200);
            var message = GetAnonymousMessage(okResult.Value);
            Assert.Equal("Studio atualizado com sucesso!", message);

            _mockService.Verify(s => s.UpdateStudio(1, update), Times.Once);
        }

        [Fact]
        public void UpdateStudio_ReturnsNotFound_IfStudioDoesNotExist()
        {
            _mockService.Setup(s => s.GetStudioById(99)).Returns((Studio)null);

            var result = _controller.UpdateStudio(99, new StudioPostPut());
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal(404, notFoundResult.StatusCode);
        }

        [Fact]
        public void UpdateStudio_Returns403_IfUserIsNotOwner()
        {
            var studio = new Studio { Id = 1, Owner = 99 };
            _mockService.Setup(s => s.GetStudioById(1)).Returns(studio);

            var result = _controller.UpdateStudio(1, new StudioPostPut { Owner = 99 });

            var forbiddenResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbiddenResult.StatusCode);
            var message = GetAnonymousMessage(forbiddenResult.Value);
            Assert.Equal("Não tem permissão para atualizar este estúdio.", message);
        }

        [Fact]
        public void DeleteStudio_ReturnsOk_IfStudioExists_AndUserIsOwner()
        {
            _mockService.Setup(s => s.GetStudioById(1)).Returns(new Studio { Id = 1, Owner = 2 });

            var result = _controller.DeleteStudio(1);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode ?? 200);
            var message = GetAnonymousMessage(okResult.Value);
            Assert.Equal("Studio apagado com sucesso!", message);

            _mockService.Verify(s => s.DeleteStudio(1), Times.Once);
        }

        [Fact]
        public void DeleteStudio_ReturnsNotFound_IfStudioDoesNotExist()
        {
            _mockService.Setup(s => s.GetStudioById(99)).Returns((Studio)null);

            var result = _controller.DeleteStudio(99);
            var notFoundResult = Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void DeleteStudio_Returns403_IfUserIsNotOwner()
        {
            _mockService.Setup(s => s.GetStudioById(1)).Returns(new Studio { Id = 1, Owner = 99 });

            var result = _controller.DeleteStudio(1);
            var forbiddenResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbiddenResult.StatusCode);
            var message = GetAnonymousMessage(forbiddenResult.Value);
            Assert.Equal("Você não tem permissão para apagar este estúdio.", message);
        }
        private string GetAnonymousMessage(object obj)
        {
            return obj?.GetType().GetProperty("message", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)?.GetValue(obj)?.ToString();
        }
    }
}
