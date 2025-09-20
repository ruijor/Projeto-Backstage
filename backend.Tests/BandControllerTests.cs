using Xunit;
using Moq;
using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace backend.Tests
{
    public class BandControllerTests
    {
        private readonly BandController _controller;
        private readonly Mock<BandService> _mockBandService;

        public BandControllerTests()
        {
            _mockBandService = new Mock<BandService>(MockBehavior.Strict, null!);
            _controller = new BandController(_mockBandService.Object);
        }

        private void SetUserClaim(int userId)
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim("userId", userId.ToString())
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public void GetAll_ReturnsOkResult()
        {
            var bands = new List<Band>();
            _mockBandService.Setup(service => service.GetAllBands()).Returns(bands);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public void GetById_ReturnsOkStatus_IfBandExists()
        {
            var band = new Band { ID = 5, Name = "Test Band" };
            _mockBandService.Setup(s => s.GetBandById(5)).Returns(band);

            var result = _controller.GetById(5) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
        }

        [Fact]
        public void GetById_ReturnsNotFound_IfBandDoesNotExist()
        {
            _mockBandService.Setup(s => s.GetBandById(99)).Returns((Band)null!);

            var result = _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Add_ReturnsOk_WhenUserIsAuthenticated()
        {
            var band = new BandPostPut { Name = "New Band", Description = "Test" };
            SetUserClaim(1);

            _mockBandService.Setup(s => s.AddBand(band, 1));

            var result = _controller.Add(band);

            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockBandService.Verify(s => s.AddBand(band, 1), Times.Once);
        }

        [Fact]
        public void Add_ReturnsUnauthorized_IfNoUserClaim()
        {
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var result = _controller.Add(new BandPostPut { Name = "Sem dono" });

            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Contains("Usuário não autenticado", unauthorized.Value.ToString());
        }

        [Fact]
        public void Update_ReturnsNoContent_WhenUserIsFounder()
        {
            var update = new BandPostPut { Name = "Updated", Description = "Updated Desc" };
            SetUserClaim(1);

            _mockBandService.Setup(s => s.IsUserFounderOfBand(1, 1)).Returns(true);
            _mockBandService.Setup(s => s.GetBandById(1)).Returns(new Band());
            _mockBandService.Setup(s => s.UpdateBand(1, update));

            var result = _controller.Update(1, update);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Update_Returns403_IfUserIsNotFounder()
        {
            var update = new BandPostPut { Name = "Updated", Description = "Updated Desc" };
            SetUserClaim(2);

            _mockBandService.Setup(s => s.IsUserFounderOfBand(2, 1)).Returns(false);

            var result = _controller.Update(1, update);

            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Delete_ReturnsOk_WhenUserIsFounder()
        {
            SetUserClaim(3);

            _mockBandService.Setup(s => s.IsUserFounderOfBand(3, 10)).Returns(true);
            _mockBandService.Setup(s => s.GetBandById(10)).Returns(new Band());
            _mockBandService.Setup(s => s.DeleteBand(10));

            var result = _controller.Delete(10);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("apagada", ok.Value!.ToString());
        }

        [Fact]
        public void Delete_Returns403_IfUserIsNotFounder()
        {
            SetUserClaim(4);
            _mockBandService.Setup(s => s.IsUserFounderOfBand(4, 99)).Returns(false);

            var result = _controller.Delete(99);

            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Delete_ReturnsNotFound_IfBandNotExists()
        {
            SetUserClaim(5);
            _mockBandService.Setup(s => s.IsUserFounderOfBand(5, 123)).Returns(true);
            _mockBandService.Setup(s => s.GetBandById(123)).Returns((Band)null!);

            var result = _controller.Delete(123);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("Banda não encontrada", notFound.Value!.ToString());
        }
    }
}
