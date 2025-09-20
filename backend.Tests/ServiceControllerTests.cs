using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;
using System.Security.Principal;

namespace backend.Tests.Controllers
{
    public class ServiceControllerTests
    {
        private readonly Mock<ServiceService> _mockService;
        private readonly ServiceController _controller;

        public ServiceControllerTests()
        {
            _mockService = new Mock<ServiceService>(null!);
            _controller = new ServiceController(_mockService.Object);
        }

        private void SetUser(int userId)
        {
            var identity = new GenericIdentity("user");
            identity.AddClaim(new Claim("userId", userId.ToString()));
            var principal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = principal }
            };
        }

        [Fact]
        public void GetAllServices_ReturnsList()
        {
            var services = new List<Service> { new Service { Id = 1, Owner = 1, Price = 100, Description = "Test" } };
            _mockService.Setup(s => s.GetAllServices()).Returns(services);

            var result = _controller.GetAllServices();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(services, okResult.Value);
        }

        [Fact]
        public void GetServiceById_Exists_ReturnsService()
        {
            var service = new Service { Id = 1, Owner = 1, Price = 100, Description = "Test" };
            _mockService.Setup(s => s.GetServiceById(1)).Returns(service);

            var result = _controller.GetServiceById(1);

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(service, okResult.Value);
        }

        [Fact]
        public void GetServiceById_NotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetServiceById(1)).Returns((Service?)null);

            var result = _controller.GetServiceById(1);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void AddService_Valid_ReturnsOk()
        {
            var service = new ServicePostPut { Owner = 1, Price = 100, Description = "Test" };

            var result = _controller.AddService(service);

            Assert.IsType<OkObjectResult>(result);
            _mockService.Verify(s => s.AddService(service), Times.Once);
        }

        [Fact]
        public void UpdateService_ValidOwner_ReturnsOk()
        {
            var service = new ServicePostPut { Owner = 10, Price = 200, Description = "Updated" };
            SetUser(10);
            _mockService.Setup(s => s.GetServiceById(1)).Returns(new Service { Id = 1, Owner = 10 });

            var result = _controller.UpdateService(1, service);

            Assert.IsType<OkObjectResult>(result);
            _mockService.Verify(s => s.UpdateService(1, service), Times.Once);
        }

        [Fact]
        public void UpdateService_UnauthorizedUser_Returns403()
        {
            var service = new ServicePostPut { Owner = 11, Price = 200, Description = "Updated" };
            SetUser(10);
            _mockService.Setup(s => s.GetServiceById(1)).Returns(new Service { Id = 1, Owner = 11 });

            var result = _controller.UpdateService(1, service);

            var status = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, status.StatusCode);
        }

        [Fact]
        public void UpdateService_NotFound_ReturnsNotFound()
        {
            var service = new ServicePostPut { Owner = 10, Price = 100, Description = "Update" };
            _mockService.Setup(s => s.GetServiceById(1)).Returns((Service?)null);

            var result = _controller.UpdateService(1, service);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void DeleteService_ValidOwner_ReturnsOk()
        {
            SetUser(10);
            _mockService.Setup(s => s.GetServiceById(1)).Returns(new Service { Id = 1, Owner = 10 });

            var result = _controller.DeleteService(1);

            Assert.IsType<OkObjectResult>(result);
            _mockService.Verify(s => s.DeleteService(1), Times.Once);
        }

        [Fact]
        public void DeleteService_UnauthorizedUser_Returns403()
        {
            SetUser(10);
            _mockService.Setup(s => s.GetServiceById(1)).Returns(new Service { Id = 1, Owner = 11 });

            var result = _controller.DeleteService(1);

            var status = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, status.StatusCode);
        }

        [Fact]
        public void DeleteService_NotFound_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetServiceById(1)).Returns((Service?)null);

            var result = _controller.DeleteService(1);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}
