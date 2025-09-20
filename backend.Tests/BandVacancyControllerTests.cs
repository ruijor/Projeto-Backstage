using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using System.Security.Claims;
using Xunit;

namespace backend.Tests
{
    public class BandVacancyControllerTests
    {
        private readonly BandVacancyController _controller;
        private readonly Mock<BandVacancyService> _mockVacancyService;
        private readonly Mock<BandMemberService> _mockMemberService;

        public BandVacancyControllerTests()
        {
            _mockVacancyService = new Mock<BandVacancyService>(null!);
            _mockMemberService = new Mock<BandMemberService>(null!);
            _controller = new BandVacancyController(_mockVacancyService.Object, _mockMemberService.Object);
        }

        private void SetUserContext(int userId)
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
        public void Add_UserNotFounder_ReturnsForbidden()
        {
            SetUserContext(1);
            var vacancy = new BandVacancyPostPut { BandId = 99, Category = "Baixo", Instrument = "Baixo", Genre = "Jazz", Experience = 3 };
            _mockMemberService.Setup(s => s.IsUserFounderOfBand(1, 99)).Returns(false);

            var result = _controller.Add(vacancy);
            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Add_ValidFounder_ReturnsOk()
        {
            SetUserContext(1);
            var vacancy = new BandVacancyPostPut { BandId = 10, Category = "Guitarra", Instrument = "Guitarra", Genre = "Rock", Experience = 2 };
            _mockMemberService.Setup(s => s.IsUserFounderOfBand(1, 10)).Returns(true);

            var result = _controller.Add(vacancy);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(new { message = "Vaga de banda criada com sucesso!" }.ToString(), okResult.Value?.ToString());

        }

        [Fact]
        public void Update_UserNotAuthenticated_ReturnsNotFound()
        {
            var vacancy = new BandVacancyPostPut { BandId = 10, Category = "Voz", Instrument = "Voz", Genre = "Pop", Experience = 3 };
            var result = _controller.Update(1, vacancy);
            Assert.IsType<NotFoundObjectResult>(result);
        }


        [Fact]
        public void Update_UserNotFounder_ReturnsForbidden()
        {
            SetUserContext(2);
            var vacancy = new BandVacancyPostPut { BandId = 20, Category = "Voz", Instrument = "Voz", Genre = "Pop", Experience = 4 };

            _mockVacancyService.Setup(s => s.GetById(1)).Returns(new BandVacancy { BandId = 20 });
            _mockMemberService.Setup(s => s.IsUserFounderOfBand(2, 20)).Returns(false);

            var result = _controller.Update(1, vacancy);
            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Update_ValidFounder_ReturnsNoContent()
        {
            SetUserContext(1);
            var vacancy = new BandVacancyPostPut { BandId = 10, Category = "Voz", Instrument = "Voz", Genre = "Pop", Experience = 3 };
            _mockVacancyService.Setup(s => s.GetById(1)).Returns(new BandVacancy { BandId = 10 });
            _mockMemberService.Setup(s => s.IsUserFounderOfBand(1, 10)).Returns(true);

            var result = _controller.Update(1, vacancy);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Delete_UserNotAuthenticated_ReturnsNotFound()
        {
            var result = _controller.Delete(1);
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void Delete_UserNotFounder_ReturnsForbidden()
        {
            SetUserContext(3);
            _mockVacancyService.Setup(s => s.GetById(1)).Returns(new BandVacancy { BandId = 30 });
            _mockMemberService.Setup(s => s.IsUserFounderOfBand(3, 30)).Returns(false);

            var result = _controller.Delete(1);
            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Delete_ValidFounder_ReturnsNoContent()
        {
            SetUserContext(1);
            _mockVacancyService.Setup(s => s.GetById(1)).Returns(new BandVacancy { BandId = 30 });
            _mockMemberService.Setup(s => s.IsUserFounderOfBand(1, 30)).Returns(true);

            var result = _controller.Delete(1);
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void GetAll_ReturnsAllVacancies()
        {
            var vacancies = new List<BandVacancy>
            {
                new BandVacancy { Id = 1, BandId = 1, Category = "Bateria", Instrument = "Bateria", Genre = "Rock", Experience = 3 },
                new BandVacancy { Id = 2, BandId = 1, Category = "Guitarra", Instrument = "Guitarra", Genre = "Pop", Experience = 2 }
            };
            _mockVacancyService.Setup(s => s.GetAll()).Returns(vacancies);

            var result = _controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(vacancies, result.Value);
        }

        [Fact]
        public void GetById_ValidId_ReturnsVacancy()
        {
            var vacancy = new BandVacancy { Id = 1, BandId = 1, Category = "Baixo", Instrument = "Baixo", Genre = "Jazz", Experience = 5 };
            _mockVacancyService.Setup(s => s.GetById(1)).Returns(vacancy);

            var result = _controller.GetById(1) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(vacancy, result.Value);
        }

        [Fact]
        public void GetById_InvalidId_ReturnsNotFound()
        {
            _mockVacancyService.Setup(s => s.GetById(999)).Returns((BandVacancy?)null);

            var result = _controller.GetById(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void GetByBandId_Valid_ReturnsVacancies()
        {
            var vacancies = new List<BandVacancy>
            {
                new BandVacancy { Id = 1, BandId = 3, Category = "Vocal", Instrument = "Voz", Genre = "Metal", Experience = 4 }
            };
            _mockVacancyService.Setup(s => s.GetByBandId(3)).Returns(vacancies);

            var result = _controller.GetByBandId(3) as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(vacancies, result.Value);
        }

        [Fact]
        public void GetByBandId_NotFound_ReturnsNotFound()
        {
            _mockVacancyService.Setup(s => s.GetByBandId(999)).Returns((List<BandVacancy>?)null);

            var result = _controller.GetByBandId(999);

            Assert.IsType<NotFoundObjectResult>(result);
        }

    }
}
