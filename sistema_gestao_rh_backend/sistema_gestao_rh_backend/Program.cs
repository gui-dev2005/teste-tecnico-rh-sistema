using sistema_gestao_rh_backend.Data;
using sistema_gestao_rh_backend.Services.FuncionarioService;
using sistema_gestao_rh_backend.Services.DepartamentoService;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==================================================================
// 1. ÁREA DE CONFIGURAÇÃO DE SERVIÇOS (Builder)
// ==================================================================

// 1.1 Configuração do Banco de Dados (MySQL)
var connectionString = "server=localhost;database=sistema_gestao_rh;user=root;password=admin";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 1.2 Injeção de Dependência dos Serviços
builder.Services.AddScoped<IFuncionarioInterface, FuncionarioService>();
builder.Services.AddScoped<IDepartamentoInterface, DepartamentoService>();

// 1.3 Configuração do CORS (Permitir que o Angular acesse o Backend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // URL do Angular
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// 1.4 Controladores e Swagger
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Força camelCase (minúsculo)
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==================================================================
// 2. CONSTRUÇÃO DO APP
// ==================================================================
var app = builder.Build();

// ==================================================================
// 3. CONFIGURAÇÃO DO PIPELINE (Middleware)
// ==================================================================

// 3.1 Swagger (apenas em desenvolvimento)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 3.2 Ativar o CORS (DEVE vir antes de StaticFiles e MapControllers)
app.UseCors("AllowAngular");

app.UseStaticFiles();

// 3.4 Mapear os Controladores
app.MapControllers();

app.Run();