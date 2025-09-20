using Xunit;
using Moq;
using backend.Controllers;
using backend.Services;
using backend.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Generic;

namespace backend.Tests
{
    public class BandMemberControllerTests
    {
        private readonly Mock<BandMemberService> _serviceMock;
        private readonly BandMemberController _controller;

        public BandMemberControllerTests()
        {
            _serviceMock = new Mock<BandMemberService>(null);
            _controller = new BandMemberController(_serviceMock.Object);
        }

        private void SetUserClaims(int? userId)
        {
            var claims = new List<Claim>();
            if (userId != null)
            {
                claims.Add(new Claim("userId", userId.ToString()));
            }

            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var user = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Fact]
        public void Add_ReturnsUnauthorized_WhenNoUserClaim()
        {
            // Arrange
            SetUserClaims(null);
            var member = new BandMemberPost { BandId = 1, UserId = 2 };

            // Act
            var result = _controller.Add(member);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal(401, unauthorizedResult.StatusCode);
        }

        [Fact]
        public void Add_ReturnsForbidden_WhenUserNotFounder()
        {
            // Arrange
            SetUserClaims(1);
            var member = new BandMemberPost { BandId = 1, UserId = 2 };

            _serviceMock.Setup(s => s.IsUserFounderOfBand(1, 1)).Returns(false);

            // Act
            var result = _controller.Add(member);

            // Assert
            var forbidden = Assert.IsType<ObjectResult>(result);
            Assert.Equal(403, forbidden.StatusCode);
        }

        [Fact]
        public void Add_ReturnsOk_WhenUserIsFounder()
        {
            // Arrange
            SetUserClaims(1);
            var member = new BandMemberPost { BandId = 1, UserId = 2 };

            _serviceMock.Setup(s => s.IsUserFounderOfBand(1, 1)).Returns(true);
            _serviceMock.Setup(s => s.Add(member));

            // Act
            var result = _controller.Add(member);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
        }
    }
}
