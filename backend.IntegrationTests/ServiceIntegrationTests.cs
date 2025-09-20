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
    public class ServiceControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private string _jwtToken = "";
        private int _userId = 4;

        public ServiceControllerIntegrationTests(WebApplicationFactory<Program> factory)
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

        // Teste de obtenção de todos os serviços
        [Fact]
        public async Task GetAllServices_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/service");
            response.EnsureSuccessStatusCode();
        }

        // Teste de obtenção de serviço por ID
        [Fact]
        public async Task GetServiceById_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/service/3");
            response.EnsureSuccessStatusCode();
        }

        // Teste de criação de serviço
        [Fact]
        public async Task AddService_ReturnsSuccess()
        {
            var newService = new ServicePostPut
            {
                Owner = _userId,
                Price = 100.00,
                Description = "Serviço de música"
            };

            var response = await _client.PostAsJsonAsync("/api/service", newService);
            response.EnsureSuccessStatusCode();
        }

        // Teste de atualização de serviço
        [Fact]
        public async Task UpdateService_ReturnsSuccess()
        {
            var newService = new ServicePostPut
            {
                Owner = _userId,
                Price = 200.00,
                Description = "Serviço de música atualizado"
            };

            // Primeiro cria um serviço
            await _client.PostAsJsonAsync("/api/service", newService);

            // Pega o ID do último serviço criado
            var services = await _client.GetFromJsonAsync<List<Service>>("/api/service");
            var createdService = services.Last();

            var updatedService = new ServicePostPut
            {
                Owner = _userId,
                Price = 250.00,
                Description = "Serviço de música atualizado novamente"
            };

            var response = await _client.PutAsJsonAsync($"/api/service/{createdService.Id}", updatedService);
            response.EnsureSuccessStatusCode();
        }
    }
}
