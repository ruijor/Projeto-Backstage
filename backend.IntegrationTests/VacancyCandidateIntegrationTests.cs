using System.Net;
using System.Net.Http.Json;
using backend.Models;
using backend.Tests.Integration.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Headers;
using Xunit;

namespace backend.Tests.Integration
{
    public class VacancyCandidateIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public VacancyCandidateIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetAllCandidates_WithAuth_ReturnsSuccess()
        {
            var token = TokenHelper.GenerateFakeJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _client.GetAsync("/api/VacancyCandidate");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task AddCandidate_WithoutAuth_ReturnsUnauthorized()
        {
            var candidate = new VacancyCandidatePost
            {
                VacancyId = 3,
                UserId = 4,
                Approved = false
            };

            var response = await _client.PostAsJsonAsync("/api/VacancyCandidate", candidate);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task AddCandidate_WithAuth_ReturnsSuccessOrConflict()
        {
            var token = TokenHelper.GenerateFakeJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var candidate = new VacancyCandidatePost
            {
                VacancyId = 3,
                UserId = 4,
                Approved = false
            };

            var response = await _client.PostAsJsonAsync("/api/VacancyCandidate", candidate);

            // Pode ser Ok ou Conflict dependendo da existência dos dados
            Assert.True(
                response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.Conflict
            );
        }

        [Fact]
        public async Task UpdateCandidate_WithAuth_ReturnsSuccessOrNotFound()
        {
            var token = TokenHelper.GenerateFakeJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var updatedCandidate = new VacancyCandidatePost
            {
                VacancyId = 3,
                UserId = 4,
                Approved = true
            };

            var response = await _client.PutAsJsonAsync("/api/VacancyCandidate", updatedCandidate);

            Assert.True(
                response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.NotFound
            );
        }

        [Fact]
        public async Task DeleteCandidate_WithAuth_ReturnsNoContent()
        {
            var token = TokenHelper.GenerateFakeJwtToken();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var vacancyId = 3;
            var userId = 4;

            var response = await _client.DeleteAsync($"/api/VacancyCandidate/{vacancyId}/{userId}");

            Assert.True(
                response.StatusCode == HttpStatusCode.NoContent ||
                response.StatusCode == HttpStatusCode.NotFound
            );
        }
    }
}
