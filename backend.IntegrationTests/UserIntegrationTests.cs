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
    public class UserIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public UserIntegrationTests(WebApplicationFactory<Program> factory)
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

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            return json.GetProperty("token").GetString();
        }

        [Fact]
        public async Task GetUserById_ReturnsUser_WhenUserExists()
        {
            // Autenticar
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/user/4");

            Assert.True(response.IsSuccessStatusCode);
            var user = await response.Content.ReadFromJsonAsync<User>();
            Assert.Equal(4, user.ID);
        }

        [Fact]
        public async Task GetUserById_ReturnsNotFound_WhenUserDoesNotExist()
        {
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/user/99999");

            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetAllUsers_ReturnsListOfUsers()
        {
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/user");

            Assert.True(response.IsSuccessStatusCode);
            var users = await response.Content.ReadFromJsonAsync<List<User>>();
            Assert.NotNull(users);
            Assert.True(users.Count >= 1);
        }

        [Fact]
        public async Task UpdateUser_ReturnsNoContent_WhenAuthorized()
        {
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var updatedUser = new UserPostPut
            {
                Username = "admin",
                Name = "NovoNome",
                Surname = "NovoSobrenome",
                Age = 30,
                Objective = "Aprender",
                Password = "admin",
                Description = "Atualizado",
                LocationId = 1
            };

            var response = await _client.PutAsJsonAsync("/api/user/4", updatedUser);

            Assert.Equal(System.Net.HttpStatusCode.NoContent, response.StatusCode);
        }



    }
}
