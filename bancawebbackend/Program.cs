using BancaWeb.Api.Interfaces;
using BancaWeb.Api.Middleware;
using BancaWeb.Api.Repositories;
using BancaWeb.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Controladores y serialización JSON camelCase
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 2. CORS para frontend Angular (bancawebfront)
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200", "https://localhost:4200"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("BancaWebFrontPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 3. HttpClientFactory para APIs externas (mindicador.cl, Finnhub, BuscaFondos/CMF)
builder.Services.AddHttpClient("MindicadorClient", client =>
{
    var baseUrl = builder.Configuration["ExternalApis:Mindicador:BaseUrl"] ?? "https://mindicador.cl/api/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHttpClient("FinnhubClient", client =>
{
    var baseUrl = builder.Configuration["ExternalApis:Finnhub:BaseUrl"] ?? "https://finnhub.io/api/v1/";
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHttpClient("BuscaFondosCmfClient", client =>
{
    client.BaseAddress = new Uri("https://www.cmfchile.cl/");
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) BancaWeb/1.0");
    client.Timeout = TimeSpan.FromSeconds(25);
});

builder.Services.AddHttpClient("YahooFinanceClient", client =>
{
    client.BaseAddress = new Uri("https://query1.finance.yahoo.com/");
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) BancaWeb/1.0");
    client.Timeout = TimeSpan.FromSeconds(20);
});

// 4. Inyección de Dependencias: Infraestructura Dapper, Repositorios y Servicios
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

builder.Services.AddScoped<IInversionRepository, InversionRepository>();
builder.Services.AddScoped<IIndicadorRepository, IndicadorRepository>();

builder.Services.AddScoped<IInversionService, InversionService>();
builder.Services.AddScoped<IAnalisisFinancieroService, AnalisisFinancieroService>();
builder.Services.AddScoped<IExternalMarketService, ExternalMarketService>();

var app = builder.Build();

// 5. Pipeline HTTP
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "BancaWeb Financial API v1");
    });
}

app.UseCors("BancaWebFrontPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();
