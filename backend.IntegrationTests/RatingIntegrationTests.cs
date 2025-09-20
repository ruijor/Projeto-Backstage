using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace backend.IntegrationTests
{
    public class RatingIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private string _jwtToken = "";
        private int _userId = 4;

        public RatingIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
            AuthenticateUser().Wait();
        }

        // Função para autenticar o admin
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

        // Teste de obtenção de todas as avaliações
        [Fact]
        public async Task GetAllRatings_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/rating");
            response.EnsureSuccessStatusCode();
        }

        // Teste de obtenção de avaliação por bookingId
        [Fact]
        public async Task GetByBookingId_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/rating/booking/5");
            response.EnsureSuccessStatusCode();
        }

        // Teste de criação de uma nova avaliação
        [Fact]
        public async Task CreateRating_ReturnsSuccess()
        {
            var newRating = new RatingPostPut
            {
                BookingId = 5,
                RatingScore = 4,
                Comment = "Excelente serviço!"
            };

            var response = await _client.PostAsJsonAsync("/api/rating", newRating);
            response.EnsureSuccessStatusCode();
        }

        // Teste de atualização de uma avaliação existente
        [Fact]
        public async Task UpdateRating_ReturnsSuccess()
        {
            var newRating = new RatingPostPut
            {
                BookingId = 1,
                RatingScore = 4,
                Comment = "Excelente serviço!"
            };

            // Primeiro cria uma avaliação
            await _client.PostAsJsonAsync("/api/rating", newRating);

            // Pega o ID da avaliação criada
            var ratings = await _client.GetFromJsonAsync<List<Rating>>("/api/rating");
            var createdRating = ratings.Last();

            // Atualiza a avaliação
            var updatedRating = new RatingPostPut
            {
                BookingId = 1,
                RatingScore = 5,
                Comment = "Serviço excelente, recomendo!"
            };

            var response = await _client.PutAsJsonAsync($"/api/rating/{createdRating.Id}", updatedRating);
            response.EnsureSuccessStatusCode();
        }
    }
}
