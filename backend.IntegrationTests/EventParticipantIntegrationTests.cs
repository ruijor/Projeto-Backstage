using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.IntegrationTests
{
    public class EventParticipantControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public EventParticipantControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        private async Task<string> AuthenticateAsync()
        {
            var loginData = new
            {
                username = "admin",
                password = "admin"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/login", loginData);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("token").GetString()!;
        }

        private async Task SetAuthHeaderAsync()
        {
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk()
        {
            await SetAuthHeaderAsync();

            var response = await _client.GetAsync("/api/eventparticipant");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetSpecificParticipant_ShouldReturnOk_WhenExists()
        {
            await SetAuthHeaderAsync();

            var response = await _client.GetAsync("/api/eventparticipant/4/7/user"); // ajustar IDs conforme a BD
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetParticipantsByEventId_ShouldReturnOk()
        {
            await SetAuthHeaderAsync();

            var response = await _client.GetAsync("/api/eventparticipant/event/1");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetEventsByEntity_ShouldReturnOk()
        {
            await SetAuthHeaderAsync();

            var response = await _client.GetAsync("/api/eventparticipant/entity/1/user");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task AddParticipant_ShouldReturnOk_WhenValid()
        {
            await SetAuthHeaderAsync();

            var newParticipant = new EventParticipant
            {
                EventId = 7,
                EntityId = 19,
                EntityType = "user",
                Accepted = false,
                Public = true
            };

            var response = await _client.PostAsJsonAsync("/api/eventparticipant", newParticipant);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateParticipant_ShouldReturnOk_WhenExists()
        {
            await SetAuthHeaderAsync();

            var updatedParticipant = new EventParticipant
            {
                EventId = 4,
                EntityId = 7,
                EntityType = "user",
                Accepted = true,
                Public = false
            };

            var url = "/api/eventparticipant?eventId=4&entityId=7&entityType=user";
            var response = await _client.PutAsJsonAsync(url, updatedParticipant);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateParticipant_ShouldReturnNotFound_WhenDoesNotExist()
        {
            await SetAuthHeaderAsync();

            var updatedParticipant = new EventParticipant
            {
                EventId = 10000,
                EntityId = 10000,
                EntityType = "user",
                Accepted = true,
                Public = true
            };

            var url = "/api/eventparticipant?eventId=10000&entityId=10000&entityType=user";
            var response = await _client.PutAsJsonAsync(url, updatedParticipant);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
