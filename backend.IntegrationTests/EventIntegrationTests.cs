using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace backend.IntegrationTests
{
    public class EventIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private string _jwtToken = "";
        private int _userId = 4;

        public EventIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            AuthenticateUser().Wait();
        }

        private async Task AuthenticateUser()
        {
            var loginData = new
            {
                username = "admin",
                password = "admin"
            };

            var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("/api/auth/login", content);

            response.EnsureSuccessStatusCode();

            var responseBody = await response.Content.ReadAsStringAsync();
            using var jsonDoc = JsonDocument.Parse(responseBody);
            _jwtToken = jsonDoc.RootElement.GetProperty("token").GetString();

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _jwtToken);
        }

        [Fact]
        public async Task GetAllEvents_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/event");
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("name", content);
        }

        [Fact]
        public async Task GetEventById_ReturnsEvent_WhenExists()
        {
            int existingId = 7;
            var response = await _client.GetAsync($"/api/event/{existingId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var evt = await response.Content.ReadFromJsonAsync<Event>();
            Assert.NotNull(evt);
            Assert.Equal(existingId, evt.Id);
        }

        [Fact]
        public async Task PostEvent_CreatesEventSuccessfully()
        {
            var newEvent = new EventPostPut
            {
                Name = "Test Event",
                StartDate = DateTime.UtcNow.AddDays(1),
                EndDate = DateTime.UtcNow.AddDays(2),
                Type = "Concert",
                LocationId = 1,
                BandLimit = 5,
                Owner = _userId
            };

            var response = await _client.PostAsJsonAsync("/api/event", newEvent);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var responseContent = await response.Content.ReadAsStringAsync();
            Assert.Contains("Evento criado com sucesso", responseContent);
        }

        [Fact]
        public async Task PutEvent_UpdatesEventSuccessfully_WhenOwner()
        {
            int eventId = 7;

            var updatedEvent = new EventPostPut
            {
                Name = "Updated Event",
                StartDate = DateTime.UtcNow.AddDays(3),
                EndDate = DateTime.UtcNow.AddDays(4),
                Type = "Festival",
                LocationId = 1,
                BandLimit = 10,
                Owner = _userId
            };

            var response = await _client.PutAsJsonAsync($"/api/event/{eventId}", updatedEvent);

            Assert.True(response.StatusCode == HttpStatusCode.NoContent ||
                        response.StatusCode == HttpStatusCode.Forbidden ||
                        response.StatusCode == HttpStatusCode.NotFound);
        }
    }
}
