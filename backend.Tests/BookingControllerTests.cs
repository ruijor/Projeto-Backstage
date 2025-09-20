using backend.Controllers;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using Xunit;

namespace backend.Tests
{
    public class BookingControllerTests
    {
        private readonly BookingController _controller;
        private readonly Mock<BookingService> _mockService;

        public BookingControllerTests()
        {
            _mockService = new Mock<BookingService>(null!);
            _controller = new BookingController(_mockService.Object);
        }

        [Fact]
        public void GetAll_ReturnsAllBookings()
        {
            var bookings = new List<Booking>
            {
                new Booking { Id = 1, ClientId = 1, ClientType = "user", EntityId = 2, EntityType = "studio", StartDate = DateTime.Now, EndDate = DateTime.Now.AddHours(2), Canceled = false }
            };

            _mockService.Setup(s => s.GetAllBookings()).Returns(bookings);

            var result = _controller.GetAll() as ActionResult<List<Booking>>;

            Assert.NotNull(result);
            Assert.Equal(bookings, result.Value);
        }

        [Fact]
        public void GetByStudioId_ReturnsBookings()
        {
            var bookings = new List<Booking> { new Booking { Id = 1 } };
            _mockService.Setup(s => s.GetStudioBookings(5)).Returns(bookings);

            var result = _controller.GetByStudioId(5);

            Assert.NotNull(result);
            Assert.Equal(bookings, result.Value);
        }

        [Fact]
        public void GetByServiceId_ReturnsBookings()
        {
            var bookings = new List<Booking> { new Booking { Id = 2 } };
            _mockService.Setup(s => s.GetServiceBookings(3)).Returns(bookings);

            var result = _controller.GetByServiceId(3);

            Assert.NotNull(result);
            Assert.Equal(bookings, result.Value);
        }

        [Fact]
        public void GetByUserId_ReturnsBookings()
        {
            var bookings = new List<Booking> { new Booking { Id = 3 } };
            _mockService.Setup(s => s.GetUserBookings(7)).Returns(bookings);

            var result = _controller.GetByUserId(7);

            Assert.NotNull(result);
            Assert.Equal(bookings, result.Value);
        }

        [Fact]
        public void GetByBandId_ReturnsBookings()
        {
            var bookings = new List<Booking> { new Booking { Id = 4 } };
            _mockService.Setup(s => s.GetBandBookings(9)).Returns(bookings);

            var result = _controller.GetByBandId(9);

            Assert.NotNull(result);
            Assert.Equal(bookings, result.Value);
        }

        [Fact]
        public void Create_ValidBooking_CreatesAndReturnsCreatedResult()
        {
            var booking = new BookingPostPut
            {
                ClientId = 1,
                ClientType = "user",
                EntityId = 2,
                EntityType = "studio",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(1),
                Canceled = false
            };

            _mockService.Setup(s => s.AddBooking(booking));

            var result = _controller.Create(booking);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(_controller.GetAll), createdResult.ActionName);
            _mockService.Verify(s => s.AddBooking(booking), Times.Once);
        }

        [Fact]
        public void Update_ValidBooking_UpdatesAndReturnsNoContent()
        {
            var booking = new BookingPostPut
            {
                ClientId = 1,
                ClientType = "band",
                EntityId = 3,
                EntityType = "service",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddHours(2),
                Canceled = false
            };

            _mockService.Setup(s => s.UpdateBooking(1, booking));

            var result = _controller.Update(1, booking);

            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.UpdateBooking(1, booking), Times.Once);
        }

        [Fact]
        public void Decision_ValidCall_UpdatesCanceledFlag()
        {
            var bookingId = 10;
            var cancel = true;

            _mockService.Setup(s => s.SetBookingDecision(bookingId, cancel));

            var result = _controller.Decision(bookingId, cancel);

            Assert.IsType<NoContentResult>(result);
            _mockService.Verify(s => s.SetBookingDecision(bookingId, cancel), Times.Once);
        }
    }
}
