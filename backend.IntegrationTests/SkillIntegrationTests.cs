using System.Net.Http.Headers;
using System.Net.Http.Json;
using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using System.Text.Json;
using System.Text;

namespace backend.Tests.Integration
{
    public class SkillControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private string _jwtToken = "";
        private int _userId = 4;

        public SkillControllerIntegrationTests(WebApplicationFactory<Program> factory)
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
        public async Task GetAllSkills_ReturnsSuccess()
        {
            var response = await _client.GetAsync("/api/skill");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task GetSkillsByUserId_ReturnsSuccess()
        {
            var response = await _client.GetAsync($"/api/skill/user/{_userId}");
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task AddSkill_ReturnsSuccess()
        {
            var newSkill = new SkillPostPut
            {
                UserId = _userId,
                Category = "Guitarra",
                Instrument = "Elétrica",
                Genre = "Rock",
                Experience = 5
            };

            var response = await _client.PostAsJsonAsync("/api/skill", newSkill);
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task UpdateSkill_ReturnsSuccess()
        {
            var newSkill = new SkillPostPut
            {
                UserId = _userId,
                Category = "Piano",
                Instrument = "Clássico",
                Genre = "Jazz",
                Experience = 3
            };

            await _client.PostAsJsonAsync("/api/skill", newSkill);

            var skills = await _client.GetFromJsonAsync<List<Skill>>($"/api/skill/user/{_userId}");
            var createdSkill = skills.Last();

            var updatedSkill = new SkillPostPut
            {
                UserId = _userId,
                Category = "Piano Atualizado",
                Instrument = "Digital",
                Genre = "Jazz Fusion",
                Experience = 6
            };

            var response = await _client.PutAsJsonAsync($"/api/skill/{createdSkill.Id}", updatedSkill);
            response.EnsureSuccessStatusCode();
        }

        [Fact]
        public async Task DeleteSkill_ReturnsSuccess()
        {
            var newSkill = new SkillPostPut
            {
                UserId = _userId,
                Category = "Violino",
                Instrument = "Acústico",
                Genre = "Clássica",
                Experience = 2
            };

            await _client.PostAsJsonAsync("/api/skill", newSkill);

            var skills = await _client.GetFromJsonAsync<List<Skill>>($"/api/skill/user/{_userId}");
            var createdSkill = skills.Last();

            var response = await _client.DeleteAsync($"/api/skill/{createdSkill.Id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
