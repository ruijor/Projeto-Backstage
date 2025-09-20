using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using backend.Models;
using backend.Tests.Integration.Helpers;
using backend.Tests.Integration;

namespace backend.IntegrationTests
{
    public class BandVacancyIntegrationTests : IClassFixture<CustomWebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public BandVacancyIntegrationTests(CustomWebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();

            var token = TokenHelper.GenerateFakeJwtToken("4"); // ID do user fundador da banda
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task AddVacancy_ReturnsOk()
        {
            var newVacancy = new BandVacancyPostPut
            {
                BandId = 29,
                Category = "instrumental",
                Instrument = "Guitarra",
                Genre = "Rock",
                Experience = 3
            };

            var response = await _client.PostAsJsonAsync("/api/BandVacancy", newVacancy);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetVacancyById_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/BandVacancy/5");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetVacanciesByBandId_ReturnsOk()
        {
            var response = await _client.GetAsync("/api/BandVacancy/band/29");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateVacancy_ReturnsNoContent()
        {
            var updateData = new BandVacancyPostPut
            {
                BandId = 29,
                Category = "Baterista",
                Instrument = "Bateria",
                Genre = "Jazz",
                Experience = 5
            };

            var response = await _client.PutAsJsonAsync("/api/BandVacancy/5", updateData);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
