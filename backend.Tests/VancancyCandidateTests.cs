using Xunit;
using Moq;
using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace backend.Tests.Controllers
{
    public class VacancyCandidateControllerTests
    {
        private readonly Mock<VacancyCandidateService> _mockService;
        private readonly VacancyCandidateController _controller;

        public VacancyCandidateControllerTests()
        {
            _mockService = new Mock<VacancyCandidateService>(null);
            _controller = new VacancyCandidateController(_mockService.Object);
        }

        [Fact]
        public void GetAll_ReturnsOkResult_WithCandidatesList()
        {
            var candidates = new List<VacancyCandidate>
            {
                new VacancyCandidate { VacancyId = 1, UserId = 2, Approved = false }
            };
            _mockService.Setup(s => s.GetAll()).Returns(candidates);

            var result = _controller.GetAll();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnedList = Assert.IsType<List<VacancyCandidate>>(okResult.Value);
            Assert.Single(returnedList);
        }

        [Fact]
        public void Add_ValidModel_ReturnsOk()
        {
            var post = new VacancyCandidatePost { VacancyId = 1, UserId = 2 };
            var result = _controller.Add(post);

            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockService.Verify(s => s.Add(post), Times.Once);
        }

        [Fact]
        public void Add_ThrowsException_ReturnsConflict()
        {
            var post = new VacancyCandidatePost { VacancyId = 99, UserId = 88 };
            _mockService.Setup(s => s.Add(post)).Throws(new Exception("Erro ao adicionar"));

            var result = _controller.Add(post);

            var conflict = Assert.IsType<ConflictObjectResult>(result);
            Assert.Contains("Erro ao adicionar", conflict.Value.ToString());
        }

        [Fact]
        public void Update_ValidModel_ReturnsOk()
        {
            var post = new VacancyCandidatePost { VacancyId = 1, UserId = 2, Approved = true };

            var result = _controller.Update(post);

            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockService.Verify(s => s.Update(post), Times.Once);
        }

        [Fact]
        public void Update_ThrowsException_ReturnsNotFound()
        {
            var post = new VacancyCandidatePost { VacancyId = 1, UserId = 2, Approved = true };
            _mockService.Setup(s => s.Update(post)).Throws(new Exception("Candidatura não encontrada"));

            var result = _controller.Update(post);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Contains("Candidatura não encontrada", notFound.Value.ToString());
        }

        [Fact]
        public void Delete_CallsService_ReturnsNoContent()
        {
            var result = _controller.Delete(1, 2);

            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.Delete(1, 2), Times.Once);
        }
    }
}
