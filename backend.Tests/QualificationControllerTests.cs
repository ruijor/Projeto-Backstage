using Xunit;
using Moq;
using backend.Controllers;
using backend.Services;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using Microsoft.AspNetCore.Http;

namespace backend.Tests.Controllers
{
    public class QualificationControllerTests
    {
        private readonly Mock<QualificationService> _mockService;
        private readonly QualificationController _controller;

        public QualificationControllerTests()
        {
            _mockService = new Mock<QualificationService>(null!);
            _controller = new QualificationController(_mockService.Object);
        }

        private void SetUser(int userId)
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
        public void GetAll_ReturnsOkResult_WithListOfQualifications()
        {
            var mockData = new List<Qualification>
            {
                new Qualification { Id = 1, SkillId = 1, Company = "Empresa A" },
                new Qualification { Id = 2, SkillId = 2, Company = "Empresa B" }
            };

            _mockService.Setup(s => s.GetAll()).Returns(mockData);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(mockData, okResult.Value);
        }

        [Fact]
        public void GetById_ExistingId_ReturnsOkResult()
        {
            var mockItem = new Qualification { Id = 1, SkillId = 1, Company = "Empresa X" };
            _mockService.Setup(s => s.GetById(1)).Returns(mockItem);

            var result = _controller.GetById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(mockItem, okResult.Value);
        }

        [Fact]
        public void GetById_NonExistingId_ReturnsNotFound()
        {
            _mockService.Setup(s => s.GetById(99)).Returns((Qualification)null!);

            var result = _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Add_ValidQualification_UserOwnsSkill_ReturnsOk()
        {
            var qualification = new QualificationPostPut { SkillId = 1, Company = "Empresa Z" };
            SetUser(10);

            _mockService.Setup(s => s.IsSkillOwnedByUser(1, 10)).Returns(true);

            var result = _controller.Add(qualification);

            Assert.IsType<OkObjectResult>(result);

            _mockService.Verify(s => s.Add(qualification), Times.Once);
        }


        [Fact]
        public void Add_SkillNotOwnedByUser_Returns403()
        {
            var qualification = new QualificationPostPut { SkillId = 2, Company = "Empresa Y" };
            SetUser(20);

            _mockService.Setup(s => s.IsSkillOwnedByUser(2, 20)).Returns(false);

            var result = _controller.Add(qualification);

            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, statusCodeResult.StatusCode);
        }

        [Fact]
        public void Update_ValidUpdate_ReturnsOk()
        {
            var qualification = new QualificationPostPut { SkillId = 1, Company = "Nova Empresa" };
            SetUser(10);

            _mockService.Setup(s => s.GetById(1)).Returns(new Qualification { Id = 1, SkillId = 1, Company = "Old" });
            _mockService.Setup(s => s.IsSkillOwnedByUser(1, 10)).Returns(true);

            var result = _controller.Update(1, qualification);

            Assert.IsType<OkObjectResult>(result);

            _mockService.Verify(s => s.Update(1, qualification), Times.Once);
        }


        [Fact]
        public void Delete_QualificationExistsAndOwnedByUser_ReturnsOk()
        {
            SetUser(10);

            _mockService.Setup(s => s.GetById(1)).Returns(new Qualification { Id = 1, SkillId = 1, Company = "Empresa Y" });
            _mockService.Setup(s => s.IsSkillOwnedByUser(1, 10)).Returns(true);

            var result = _controller.Delete(1);

            Assert.IsType<OkObjectResult>(result);

            _mockService.Verify(s => s.Delete(1), Times.Once);
        }


        [Fact]
        public void Delete_QualificationNotFound_ReturnsNotFound()
        {
            SetUser(10);

            _mockService.Setup(s => s.GetById(1)).Returns((Qualification?)null);

            var result = _controller.Delete(1);

            Assert.IsType<NotFoundObjectResult>(result);
        }

    }
}
