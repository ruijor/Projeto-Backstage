using backend.Models;
using backend.Tests.Integration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;

namespace backend.IntegrationTests
{
    public class QualificationIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;

        public QualificationIntegrationTests(WebApplicationFactory<Program> factory)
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
            var response = await _client.GetAsync("/api/qualification");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetById_ShouldReturnOkOrNotFound()
        {
            await SetAuthenticationHeaderAsync();
            var response = await _client.GetAsync("/api/qualification/1");

            Assert.True(
                response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.NotFound
            );
        }

        [Fact]
        public async Task AddQualification_ShouldReturnOk_IfSkillOwnedByAdmin()
        {
            await SetAuthenticationHeaderAsync();

            var qualification = new QualificationPostPut
            {
                SkillId = 18,
                Company = "Empresa Teste"
            };

            var response = await _client.PostAsJsonAsync("/api/qualification", qualification);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateQualification_ShouldReturnOkOrForbiddenOrNotFound()
        {
            await SetAuthenticationHeaderAsync();

            var update = new QualificationPostPut
            {
                SkillId = 38,
                Company = "Empresa Atualizada"
            };

            var response = await _client.PutAsJsonAsync("/api/qualification/25", update);

            Assert.True(
                response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.Forbidden ||
                response.StatusCode == HttpStatusCode.NotFound
            );
        }
    }
}
