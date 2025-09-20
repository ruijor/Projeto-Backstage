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
    public class LocationControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;

        public LocationControllerTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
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
            var token = doc.RootElement.GetProperty("token").GetString();
            return token!;
        }

        private async Task SetAuthenticationHeaderAsync()
        {
            var token = await AuthenticateAsync();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        [Fact]
        public async Task GetAll_ShouldReturnOk()
        {
            await SetAuthenticationHeaderAsync();
            var response = await _client.GetAsync("/api/location");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetById_ShouldReturnOk_WhenLocationExists()
        {
            await SetAuthenticationHeaderAsync();
            var locationId = 1; // ID de localização existente
            var response = await _client.GetAsync($"/api/location/{locationId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetById_ShouldReturnNotFound_WhenLocationDoesNotExist()
        {
            await SetAuthenticationHeaderAsync();
            var locationId = 999; // ID de localização inexistente
            var response = await _client.GetAsync($"/api/location/{locationId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // Erro 429 – Too Many Requests da api GEOAPI

        //[Fact]
        //public async Task Add_ShouldReturnCreated_WhenValidLocation()
        //{
        //    await SetAuthenticationHeaderAsync();

        //    var location = new LocationPostPut
        //    {
        //        postcode = "4765-552",

        //        district = "Porto",
        //        municipality = "Matosinhos",
        //        locality = "Leça do Balio",
        //        street = "Rua de Exemplo"
        //    };

        //    var response = await _client.PostAsJsonAsync("/api/location", location);

        //    var content = await response.Content.ReadAsStringAsync(); // Para depuração
        //    Assert.True(response.IsSuccessStatusCode, $"Status: {response.StatusCode}, Content: {content}");
        //    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        //}


        [Fact]
        public async Task Add_ShouldReturnBadRequest_WhenInvalidLocation()
        {
            await SetAuthenticationHeaderAsync();

            var location = new LocationPostPut
            {
                postcode = "",
            };

            var response = await _client.PostAsJsonAsync("/api/location", location);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // Erro 429 – Too Many Requests da api GEOAPI

        //[Fact]
        //public async Task Update_ShouldReturnNoContent_WhenLocationUpdated()
        //{
        //    await SetAuthenticationHeaderAsync();

        //    var locationId = 25; // ID de localização existente
        //    var updatedLocation = new LocationPostPut
        //    {
        //        postcode = "4765-552",

        //        district = "Porto",
        //        municipality = "Matosinhos",
        //        locality = "Leça do Balio",
        //        street = "Rua Atualizada"
        //    };

        //    var response = await _client.PutAsJsonAsync($"/api/location/{locationId}", updatedLocation);

        //    var content = await response.Content.ReadAsStringAsync(); // Para depuração
        //    Assert.True(response.IsSuccessStatusCode, $"Status: {response.StatusCode}, Content: {content}");
        //    Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        //}

        [Fact]
        public async Task Update_ShouldReturnNotFound_WhenLocationDoesNotExist()
        {
            await SetAuthenticationHeaderAsync();

            var locationId = 999;
            var updatedLocation = new LocationPostPut
            {
                postcode = "4765-552",
            };

            var response = await _client.PutAsJsonAsync($"/api/location/{locationId}", updatedLocation);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
