using backend.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace backend.Tests.Integration
{
    public class CustomWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint>
    where TEntryPoint : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {

            builder.ConfigureAppConfiguration((context, configBuilder) =>
            {
                configBuilder.AddJsonFile("appsettings.json");
            });


            builder.ConfigureServices(services =>
            {
                // Remove o contexto real
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<EfApiContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Adiciona o contexto em memória
                services.AddDbContext<EfApiContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryTestDb");
                });

                // Garante que o banco de dados é criado
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<EfApiContext>();
                db.Database.EnsureCreated();
            });
        }
    }
}
