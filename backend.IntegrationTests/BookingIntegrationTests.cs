using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using backend.Models;
using backend.Tests.Integration.Helpers;
using backend.Tests.Integration;

namespace backend.IntegrationTests
{
    public class BookingIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BookingIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            var token = TokenHelper.GenerateFakeJwtToken("4");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        
    //    "id": 8,
    //"entityId": 3,
    //"entityType": "service",
    //"clientId": 4,
    //"clientType": "user",
    //"startDate": "2025-05-01T14:39:59",
    //"endDate": "2025-05-01T14:39:59",
    //"canceled": false

        [Fact]
        public async Task CreateBooking_ReturnsOk()
        {
            var booking = new BookingPostPut
            {
                EntityId = 3,
                ClientId = 4,
                EntityType = "service",
                ClientType = "user",
                StartDate = DateTime.UtcNow.AddHours(1),
                EndDate = DateTime.UtcNow.AddHours(2),
                Canceled = false
            };

            var response = await _client.PostAsJsonAsync("/api/Booking", booking);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task GetBookingsByStudio_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/Booking/studio/5");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetBookingsByService_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/Booking/service/3");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetBookingsByUser_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/Booking/user/4");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateBooking_ReturnsOk()
        {
            var bookingUpdate = new BookingPostPut
            {
                EntityId = 3,
                ClientId = 4,
                EntityType = "service",
                ClientType = "user",
                StartDate = DateTime.UtcNow.AddHours(2),
                EndDate = DateTime.UtcNow.AddHours(3),
                Canceled = false
            };

            var response = await _client.PutAsJsonAsync("/api/Booking/8", bookingUpdate);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task DecideBooking_ReturnsOk()
        {
            var response = await _client.PutAsync("/api/Booking/8/decision?cancel=true", null);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
