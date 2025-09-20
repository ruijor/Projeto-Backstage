using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace backend.IntegrationTests
{

    namespace backend.Tests.Integration
    {
        public class MessageIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
        {
            private readonly HttpClient _client;
            private readonly WebApplicationFactory<Program> _factory;

            public MessageIntegrationTests(WebApplicationFactory<Program> factory)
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
                var response = await _client.GetAsync("/api/message");

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }

            [Fact]
            public async Task GetPrivate_ShouldReturnOk()
            {
                await SetAuthenticationHeaderAsync();
                var user1 = 4;
                var user2 = 5;
                var response = await _client.GetAsync($"/api/message/private/{user1}/{user2}");

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }

            [Fact]
            public async Task GetBandMessages_ShouldReturnOk()
            {
                await SetAuthenticationHeaderAsync();
                var bandId = 5;
                var response = await _client.GetAsync($"/api/message/band/{bandId}");

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }

            [Fact]
            public async Task SendMessage_ShouldReturnOk_WhenValidMessage()
            {
                await SetAuthenticationHeaderAsync();

                var message = new MessagePostPut
                {
                    UserId = 4,
                    Content = "Mensagem de Teste",
                    UserRecipient = 5 
                };

                var response = await _client.PostAsJsonAsync("/api/message", message);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }

            [Fact]
            public async Task SendMessage_ShouldReturnBadRequest_WhenInvalidMessage()
            {
                await SetAuthenticationHeaderAsync();

                var message = new MessagePostPut
                {
                    UserId = 4, 
                    Content = "" 
                };

                var response = await _client.PostAsJsonAsync("/api/message", message);
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            }
        }
    }

}
