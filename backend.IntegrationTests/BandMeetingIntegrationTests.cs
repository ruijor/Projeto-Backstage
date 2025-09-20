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
    public class BandMeetingIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BandMeetingIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetMeetingsByBandId_ReturnsOk()
        {
            var token = TokenHelper.GenerateFakeJwtToken("7");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var bandId = 5; // Usa um ID válido da tua BD
            var response = await _client.GetAsync($"/api/BandMeeting/{bandId}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task AddMeeting_ReturnsOk()
        {
            var token = TokenHelper.GenerateFakeJwtToken(userId: "7");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var meeting = new BandMeetingPostPut
            {
                BandId = 5,
                CreatedBy = 7,
                LocationId = 1,
                StartDate = DateTime.UtcNow.AddDays(10),
                EndDate = DateTime.UtcNow.AddDays(10),
                Public = true,
            };

            var response = await _client.PostAsJsonAsync("/api/BandMeeting", meeting);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateMeeting_ReturnsOk()
        {
            var token = TokenHelper.GenerateFakeJwtToken(userId: "7");
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var Id = 7;

            var meeting = new BandMeetingPostPut
            {
                BandId = 5,
                CreatedBy = 7,
                LocationId = 1,
                StartDate = DateTime.UtcNow.AddDays(5),
                EndDate = DateTime.UtcNow.AddDays(5),
                Public = true,
    };

            var response = await _client.PutAsJsonAsync($"/api/BandMeeting/{Id}", meeting);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
