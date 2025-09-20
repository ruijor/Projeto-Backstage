using System.Net;
using System.Net.Http.Json;
using backend.Models;
using backend.Tests.Integration.Helpers;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Headers;
using Xunit;
using Swashbuckle.Swagger;

namespace backend.Tests.Integration
{
    public class BandMemberIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BandMemberIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();

            var token = TokenHelper.GenerateFakeJwtToken("4"); // Assumindo userId 4
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task GetAllBandMembers_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/BandMember");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeleteBandMember_ReturnsNoContent()
        {
            // Arrange
            var client = _client;
            var token = TokenHelper.GenerateFakeJwtToken("4"); // ID do utilizador fundador
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int bandId = 30;
            int userId = 5;

            var deleteResponse = await client.DeleteAsync($"/api/BandMember?bandId={bandId}&userId={userId}");


            var content = await deleteResponse.Content.ReadAsStringAsync();

            Console.WriteLine("Status: " + deleteResponse.StatusCode);
            Console.WriteLine("Body: " + content);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        }

        [Fact]
        public async Task AddBandMember_ReturnsOk()
        {
            var newMember = new BandMember
            {
                BandId = 30,
                UserId = 5,
                Founder = false
            };

            var response = await _client.PostAsJsonAsync("/api/BandMember", newMember);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetBandMembers_ByBandId_ReturnsOk()
        {
            // Arrange
            var client = _client;
            var token = TokenHelper.GenerateFakeJwtToken("7"); // ID do fundador da banda 1
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            int bandId = 5;

            // Act
            var response = await client.GetAsync($"/api/BandMember/{bandId}");
            var content = await response.Content.ReadAsStringAsync();

            Console.WriteLine("Status: " + response.StatusCode);
            Console.WriteLine("Body: " + content);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }


    }
}
