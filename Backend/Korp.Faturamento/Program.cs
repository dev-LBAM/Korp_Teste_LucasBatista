using Korp.Faturamento.Data;
using Korp.Faturamento.Repositories;
using Korp.Faturamento.Services;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ==== Configuração do QuestPDF ====
QuestPDF.Settings.License = LicenseType.Community;

// ==== Configurações padrão ====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==== Banco em memória ====
builder.Services.AddDbContext<FaturamentoDbContext>(options =>
    options.UseInMemoryDatabase("FaturamentoDB"));

// ==== Injeção de dependência ====
builder.Services.AddScoped<INotaRepository, NotaRepository>();
builder.Services.AddScoped<NotaService>();

// ==== Configuração do HttpClient para o serviço de Estoque ====
builder.Services.AddHttpClient("estoque", client =>
{
    string estoqueBaseUrl = builder.Configuration.GetValue<string>("EstoqueBaseUrl")
        ?? "http://localhost:5001";
    client.BaseAddress = new Uri(estoqueBaseUrl);
});

// ==== Configurações do CORS ====
var frontendBaseUrl = builder.Configuration.GetValue<string>("FrontendBaseUrl")
    ?? "http://localhost:4200";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(frontendBaseUrl)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// ==== Swagger para desenvolvimento ====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ==== Middlewares principais ====
app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();