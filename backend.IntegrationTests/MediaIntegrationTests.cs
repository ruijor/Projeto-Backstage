using backend.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;

namespace backend.IntegrationTests
{
    public class MediaIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;
        private readonly WebApplicationFactory<Program> _factory;

        public MediaIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        private string GetMediaTestFilePath(string fileName)
        {
            var basePath = AppContext.BaseDirectory;
            var fullPath = Path.Combine(basePath, "mediatest", fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"Ficheiro de teste não encontrado: {fullPath}");

            return fullPath;
        }

        private string CopyFileToTemp(string fileName)
        {
            // Copiar o arquivo para o diretório temporário
            var originalPath = GetMediaTestFilePath(fileName);
            var tempPath = Path.Combine(Path.GetTempPath(), Path.GetFileName(originalPath));

            // Aguardar um curto período de tempo para garantir que o arquivo possa ser copiado
            Thread.Sleep(100);  // Aguarda 100 ms

            File.Copy(originalPath, tempPath, true);

            return tempPath;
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
        public async Task ViewMedia_ShouldReturnNotFound_WhenMediaDoesNotExist()
        {
            await SetAuthenticationHeaderAsync();
            var mediaId = 999;
            var response = await _client.GetAsync($"/api/media/view?id={mediaId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetMediaUrl_ShouldReturnNotFound_WhenMediaDoesNotExist()
        {
            await SetAuthenticationHeaderAsync();
            var mediaId = 999;
            var response = await _client.GetAsync($"/api/media/url?id={mediaId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetAllMedia_ShouldReturnOk()
        {
            await SetAuthenticationHeaderAsync();
            var entityId = 5;
            var entityType = "user-media";
            var response = await _client.GetAsync($"/api/media/list?entityId={entityId}&entityType={entityType}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateMedia_ShouldReturnNotFound_WhenMediaDoesNotExist()
        {
            await SetAuthenticationHeaderAsync();
            var filePath = CopyFileToTemp("backstageIcon.png");
            Assert.True(File.Exists(filePath), $"Arquivo não encontrado: {filePath}");

            var mediaUpdate = new MultipartFormDataContent
            {
                { new StringContent("image/png"), "mediaType" },
                { new StreamContent(new FileStream(filePath, FileMode.Open)), "file", "backstageIcon.png" }
            };

            var mediaId = 999;
            var response = await _client.PutAsync($"/api/media/{mediaId}", mediaUpdate);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            // Apagar o ficheiro temporário após o teste
            TryDeleteFile(filePath);
        }

        // Método para tentar apagar o ficheiro temporário
        private void TryDeleteFile(string filePath)
        {
            try
            {
                // Aguardar um curto período de tempo para garantir que o arquivo seja desbloqueado
                Thread.Sleep(100);
                File.Delete(filePath);
            }
            catch (IOException ex)
            {
                // Em caso de erro, logar a falha (não lançamos exceção para não interromper o teste)
                Console.WriteLine($"Falha ao apagar o ficheiro: {filePath}. Erro: {ex.Message}");
            }
        }
    }
}
