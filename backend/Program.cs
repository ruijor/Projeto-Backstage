using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using backend.Data;
using backend.Services;
using backend.OAuth;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.FileProviders;


var builder = WebApplication.CreateBuilder(args);

// 🔹 Obtendo a conexão com a base de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddSingleton(new ApiContext(connectionString));

// Adicionar o CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configurações do JwtSettings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

builder.Services.AddSingleton<JwtTokenGenerator>(sp =>
{
    var jwtSettings = sp.GetRequiredService<IOptions<JwtSettings>>().Value;
    return new JwtTokenGenerator(jwtSettings);
});

// 🔹 Adicionando suporte para `HttpClientFactory`
builder.Services.AddHttpClient();

// 🔹 Configuração do Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Configuração do JWT no Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configuração de autenticação JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        ClockSkew = TimeSpan.Zero // Para evitar discrepâncias de tempo pequenas
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"Token inválido: {context.Exception}");
            Console.WriteLine($"Token recebido: {context.Request.Headers["Authorization"]}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine("Token válido.");
            return Task.CompletedTask;
        },
    };

});

builder.Services.AddAuthorization();

builder.Services.AddScoped<LocationService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<SkillService>();
builder.Services.AddScoped<MediaService>();
builder.Services.AddScoped<EventService>();
builder.Services.AddScoped<BandMemberService>();
builder.Services.AddScoped<BandService>();
builder.Services.AddScoped<BandVacancyService>();
builder.Services.AddScoped<BandMeetingService>();
builder.Services.AddScoped<VacancyCandidateService>();
builder.Services.AddScoped<MessageService>();
builder.Services.AddScoped<EventParticipantService>();
builder.Services.AddScoped<StudioService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddScoped<QualificationService>();
builder.Services.AddScoped<RatingService>();
builder.Services.AddScoped<ServiceService>();

// 🔹 Adicionando suporte a Controllers
builder.Services.AddControllers();

// Configuração do tamanho máximo de ficheiros
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 100 * 1024 * 1024; // 100 MB
});

builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 100 * 1024 * 1024; // 100 MB
});

// 🔹 Construindo a aplicação
var app = builder.Build();

var filesPath = Path.Combine(Directory.GetCurrentDirectory(), "files");
if (Directory.Exists(filesPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(filesPath),
        RequestPath = "/files"
    });
}

// 🔹 Configuração do pipeline de requisição
app.UseSwagger();
app.UseSwaggerUI();

// Ativar o cors
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

namespace backend
{
    public partial class Program { } // Necessário para WebApplicationFactory
}