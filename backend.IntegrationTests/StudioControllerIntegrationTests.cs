using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;
using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Collections.Generic;

namespace backend.Tests.Integration
{
    using System.Net.Http.Headers;
    using System.Net.Http.Json;
    using System.Threading.Tasks;
    using backend.Models;
    using Microsoft.AspNetCore.Mvc.Testing;
    using Xunit;

    public class StudioControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public StudioControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();

            // Login com utilizador admin/admin
            var loginPayload = new
            {
                username = "admin",
                password = "admin"
            };

            var response = _client.PostAsJsonAsync("/api/auth/login", loginPayload).Result;
            response.EnsureSuccessStatusCode();

            var responseBody = response.Content.ReadFromJsonAsync<LoginResponse>().Result;
            var token = responseBody.Token;

            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        private class LoginResponse
        {
            public string Token { get; set; }
        }

        [Fact]
        public async Task AddStudio_ReturnsSuccess()
        {
            var newStudio = new StudioPostPut
            {
                Type = "Test Studio",
                PriceCoverage = 100,
                LocationId = 1,
                Owner = 4 // ID do utilizador logado (admin)
            };

            var response = await _client.PostAsJsonAsync("/api/studio", newStudio);

            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetAllStudios_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/studio");

            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetStudioById_ReturnsStudio()
        {
            // Primeiro cria um estúdio
            var newStudio = new StudioPostPut
            {
                Type = "Temp Studio",
                PriceCoverage = 200,
                LocationId = 1,
                Owner = 4
            };

            await _client.PostAsJsonAsync("/api/studio", newStudio);

            var studios = await _client.GetFromJsonAsync<List<Studio>>("/api/studio");
            var createdStudio = studios.Last(); // Assumindo que foi o último adicionado

            var response = await _client.GetAsync($"/api/studio/{createdStudio.Id}");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task UpdateStudio_ReturnsSuccess()
        {
            // Criar um estúdio
            var newStudio = new StudioPostPut
            {
                Type = "Studio to Update",
                PriceCoverage = 300,
                LocationId = 1,
                Owner = 4
            };

            await _client.PostAsJsonAsync("/api/studio", newStudio);
            var studios = await _client.GetFromJsonAsync<List<Studio>>("/api/studio");
            var createdStudio = studios.Last();

            // Atualizar
            var updatedStudio = new StudioPostPut
            {
                Type = "Updated Studio",
                PriceCoverage = 350,
                LocationId = 1,
                Owner = 4
            };

            var response = await _client.PutAsJsonAsync($"/api/studio/{createdStudio.Id}", updatedStudio);
            response.EnsureSuccessStatusCode();
        }
    }

}
