using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Collections.Generic;
using Xunit;

namespace backend.Tests.Controllers
{
    public class RatingControllerTests
    {
        private readonly Mock<RatingService> _mockService;
        private readonly RatingController _controller;

        public RatingControllerTests()
        {
            _mockService = new Mock<RatingService>(null); // null porque o construtor exige ApiContext, mas não será usado
            _controller = new RatingController(_mockService.Object);
        }

        [Fact]
        public void GetAllRatings_ReturnsListOfRatings()
        {
            // Arrange
            var mockRatings = new List<Rating>
            {
                new Rating { Id = 1, BookingId = 101, RatingScore = 4, Comment = "Muito bom" },
                new Rating { Id = 2, BookingId = 102, RatingScore = 5, Comment = "Excelente" }
            };
            _mockService.Setup(s => s.GetAllRatings()).Returns(mockRatings);

            // Act
            var result = _controller.GetAllRatings();

            // Assert
            var okResult = Assert.IsType<ActionResult<List<Rating>>>(result);
            Assert.Equal(mockRatings, okResult.Value);
        }

        [Fact]
        public void GetByBookingId_ReturnsRating_WhenFound()
        {
            // Arrange
            int bookingId = 123;
            var mockRating = new Rating { Id = 1, BookingId = bookingId, RatingScore = 5, Comment = "Top" };
            _mockService.Setup(s => s.GetRatingByBookingId(bookingId)).Returns(mockRating);

            // Act
            var result = _controller.GetByBookingId(bookingId);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Rating>>(result);
            Assert.Equal(mockRating, actionResult.Value);
        }

        [Fact]
        public void GetByBookingId_ReturnsNotFound_WhenRatingNotFound()
        {
            // Arrange
            int bookingId = 999;
            _mockService.Setup(s => s.GetRatingByBookingId(bookingId)).Returns((Rating)null);

            // Act
            var result = _controller.GetByBookingId(bookingId);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public void CreateRating_ReturnsOkResult()
        {
            // Arrange
            var rating = new RatingPostPut { BookingId = 1, RatingScore = 5, Comment = "Muito bom" };

            // Act
            var result = _controller.CreateRating(rating);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("Avaliação criada com sucesso", okResult.Value.ToString());
            _mockService.Verify(s => s.AddRating(rating), Times.Once);
        }

        [Fact]
        public void UpdateRating_ReturnsOkResult()
        {
            // Arrange
            int id = 1;
            var rating = new RatingPostPut { BookingId = 1, RatingScore = 4, Comment = "Atualizado" };

            // Act
            var result = _controller.UpdateRating(id, rating);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("Avaliação atualizada com sucesso", okResult.Value.ToString());
            _mockService.Verify(s => s.UpdateRating(id, rating), Times.Once);
        }

        [Fact]
        public void DeleteRating_ReturnsOkResult()
        {
            // Arrange
            int bookingId = 1;

            // Act
            var result = _controller.DeleteRating(bookingId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Contains("Avaliação eliminada com sucesso", okResult.Value.ToString());
            _mockService.Verify(s => s.DeleteRating(bookingId), Times.Once);
        }
    }
}
