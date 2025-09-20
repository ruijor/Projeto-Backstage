using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using Xunit;

namespace backend.Tests
{
    public class BandMeetingControllerTests
    {
        private readonly BandMeetingController _controller;
        private readonly Mock<BandMeetingService> _mockService;

        public BandMeetingControllerTests()
        {
            _mockService = new Mock<BandMeetingService>(null!);
            _controller = new BandMeetingController(_mockService.Object);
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
        public void GetAll_ReturnsAllMeetings()
        {
            var expectedMeetings = new List<BandMeeting>
            {
                new BandMeeting { Id = 1, BandId = 1, CreatedBy = 1, LocationId = 1, StartDate = DateTime.Now, EndDate = DateTime.Now.AddHours(1), Public = true }
            };

            _mockService.Setup(s => s.GetAll()).Returns(expectedMeetings);

            var result = _controller.GetAll() as OkObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            Assert.Equal(expectedMeetings, result.Value);
        }

        [Fact]
        public void Add_ReturnsUnauthorized_WhenNoUserClaim()
        {
            var result = _controller.Add(new BandMeetingPostPut { BandId = 1 });

            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Contains("Usuário não autenticado", unauthorized.Value!.ToString());
        }

        [Fact]
        public void Add_ReturnsForbidden_WhenUserIsNotFounder()
        {
            SetUserClaim(2);
            var meeting = new BandMeetingPostPut { BandId = 10 };

            _mockService.Setup(s => s.IsUserFounderOfBand(2, 10)).Returns(false);

            var result = _controller.Add(meeting);

            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Add_ReturnsOk_WhenUserIsFounder()
        {
            SetUserClaim(1);
            var meeting = new BandMeetingPostPut
            {
                BandId = 10,
                CreatedBy = 1,
                LocationId = 5,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(2),
                Public = true
            };

            _mockService.Setup(s => s.IsUserFounderOfBand(1, 10)).Returns(true);
            _mockService.Setup(s => s.Add(meeting));

            var result = _controller.Add(meeting);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("Reunião criada com sucesso", ok.Value!.ToString());
        }

        [Fact]
        public void Update_ReturnsUnauthorized_WhenNoUserClaim()
        {
            var result = _controller.Update(1, new BandMeetingPostPut());

            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public void Update_ReturnsNotFound_WhenMeetingNotExists()
        {
            SetUserClaim(3);
            _mockService.Setup(s => s.GetById(99)).Returns((BandMeeting)null!);

            var result = _controller.Update(99, new BandMeetingPostPut());

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void Update_ReturnsForbidden_WhenUserNotFounder()
        {
            SetUserClaim(2);
            var meeting = new BandMeeting { Id = 1, BandId = 20 };

            _mockService.Setup(s => s.GetById(1)).Returns(meeting);
            _mockService.Setup(s => s.IsUserFounderOfBand(2, 20)).Returns(false);

            var result = _controller.Update(1, new BandMeetingPostPut());

            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Update_ReturnsNoContent_WhenValid()
        {
            SetUserClaim(1);
            var meeting = new BandMeeting { Id = 1, BandId = 20 };

            _mockService.Setup(s => s.GetById(1)).Returns(meeting);
            _mockService.Setup(s => s.IsUserFounderOfBand(1, 20)).Returns(true);
            _mockService.Setup(s => s.Update(1, It.IsAny<BandMeetingPostPut>()));

            var result = _controller.Update(1, new BandMeetingPostPut());

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Delete_ReturnsUnauthorized_WhenNoUserClaim()
        {
            var result = _controller.Delete(1);

            var unauthorized = Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public void Delete_ReturnsNotFound_WhenMeetingNotExists()
        {
            SetUserClaim(5);
            _mockService.Setup(s => s.GetById(5)).Returns((BandMeeting)null!);

            var result = _controller.Delete(5);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public void Delete_ReturnsForbidden_WhenUserNotFounder()
        {
            SetUserClaim(7);
            var meeting = new BandMeeting { Id = 1, BandId = 999 };

            _mockService.Setup(s => s.GetById(1)).Returns(meeting);
            _mockService.Setup(s => s.IsUserFounderOfBand(7, 999)).Returns(false);

            var result = _controller.Delete(1);

            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Delete_ReturnsOk_WhenUserIsFounder()
        {
            SetUserClaim(10);
            var meeting = new BandMeeting { Id = 2, BandId = 100 };

            _mockService.Setup(s => s.GetById(2)).Returns(meeting);
            _mockService.Setup(s => s.IsUserFounderOfBand(10, 100)).Returns(true);
            _mockService.Setup(s => s.Delete(2));

            var result = _controller.Delete(2);

            var ok = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("apagada", ok.Value!.ToString());
        }
    }
}
