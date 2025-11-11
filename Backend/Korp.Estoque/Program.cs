using Microsoft.EntityFrameworkCore;
using Korp.Estoque.Data;
using Korp.Estoque.Repositories;
using Korp.Estoque.Services;

var builder = WebApplication.CreateBuilder(args);

// ==== Configurações básicas ====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==== Banco de dados (InMemory) ====
builder.Services.AddDbContext<StockDbContext>(options =>
    options.UseInMemoryDatabase("EstoqueDB"));

// ==== Injeção de dependências ====
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ProductService>();

// ==== Configuração dinâmica do CORS ====
var faturamentoBaseUrl = builder.Configuration["FaturamentoBaseUrl"]
    ?? "http://localhost:5002";
var frontendBaseUrl = builder.Configuration["FrontendBaseUrl"]
    ?? "http://localhost:4200";

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFaturamentoAndFrontend", policy =>
    {
        policy.WithOrigins(faturamentoBaseUrl, frontendBaseUrl)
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
app.UseCors("AllowFaturamentoAndFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();