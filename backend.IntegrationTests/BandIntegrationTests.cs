using System.Net;
using System.Net.Http.Json;
using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Xunit;
using backend.Tests.Integration.Helpers;
using System.Net.Http.Headers;
using backend.Tests.Integration;

namespace backend.IntegrationTests
{
    public class BandIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BandIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllBands_ReturnsSuccess()
        {
            var client = _client;

            var token = TokenHelper.GenerateFakeJwtToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("/api/Band");
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Status code: " + response.StatusCode);
            Console.WriteLine("Response: " + responseBody);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task AddBand_WithoutAuth_ReturnsUnauthorized()
        {
            var newBand = new BandPostPut
            {
                Name = "Teste",
                Description = "Banda de testes"
            };

            var response = await _client.PostAsJsonAsync("/api/Band", newBand);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetById_ReturnsBand_IfExists()
        {
            var client = _client;

            var token = TokenHelper.GenerateFakeJwtToken();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            // Seed data
            var newBand = new BandPostPut { Name = "Nova Banda", Description = "Descrição" };
            var postResponse = await client.PostAsJsonAsync("/api/Band", newBand);
            postResponse.EnsureSuccessStatusCode();

            // Buscar a lista e pegar o ID
            var getAll = await client.GetFromJsonAsync<List<Band>>("/api/Band");
            var createdBand = getAll.Last();

            var response = await client.GetAsync($"/api/Band/{createdBand.ID}");
            var returnedBand = await response.Content.ReadFromJsonAsync<Band>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("Nova Banda", returnedBand.Name);
        }

        [Fact]
        public async Task UpdateBand_IfFounder_ReturnsNoContent()
        {
            var client = _client;

            var token = TokenHelper.GenerateFakeJwtToken("4"); // mesmo ID usado para criar
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var newBand = new BandPostPut { Name = "Atualizar", Description = "Antiga" };
            var postResponse = await client.PostAsJsonAsync("/api/Band", newBand);
            postResponse.EnsureSuccessStatusCode();

            var getAll = await client.GetFromJsonAsync<List<Band>>("/api/Band");
            var createdBand = getAll.Last();

            var updatedData = new BandPostPut { Name = "Atualizada", Description = "Nova descrição" };
            var response = await client.PutAsJsonAsync($"/api/Band/{createdBand.ID}", updatedData);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

    }
}
