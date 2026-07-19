using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using ProjetoOff.Api.Infrastructure.Data;
using ProjetoOff.Api.Infrastructure.Security;
using ProjetoOff.Api.Features.Products;
using ProjetoOff.Api.Features.Clients;
using ProjetoOff.Api.Features.Suppliers;
using ProjetoOff.Api.Features.Ufs;
using ProjetoOff.Api.Features.Cnaes;

var builder = WebApplication.CreateBuilder(args);

// 1. Infrastructure Services
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=projetooff.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<ISecurityService, SecurityService>();

// 2. CORS
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 3. Validation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// 3. Security (JWT)
var secret = builder.Configuration["Jwt:Secret"] ?? "a-very-long-and-secure-secret-key-1234567890";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "ProjetoOff",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "ProjetoOff",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret))
        };
    });

builder.Services.AddAuthorization();

// 4. API Docs
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();

    if (!dbContext.Ufs.Any())
    {
        dbContext.Ufs.AddRange(
            new Uf { Id = "RS", Nome = "Rio Grande do Sul" },
            new Uf { Id = "SC", Nome = "Santa Catarina" },
            new Uf { Id = "PR", Nome = "Paraná" },
            new Uf { Id = "SP", Nome = "São Paulo" },
            new Uf { Id = "RJ", Nome = "Rio de Janeiro" },
            new Uf { Id = "MG", Nome = "Minas Gerais" },
            new Uf { Id = "ES", Nome = "Espírito Santo" },
            new Uf { Id = "BA", Nome = "Bahia" },
            new Uf { Id = "PE", Nome = "Pernambuco" },
            new Uf { Id = "CE", Nome = "Ceará" }
        );
    }

    if (!dbContext.Cnaes.Any())
    {
        dbContext.Cnaes.AddRange(
            new Cnae { Id = "4711302", Nome = "Comércio varejista de alimentos em geral" },
            new Cnae { Id = "4721102", Nome = "Padaria e confeitaria com predominância de revenda de alimentos" },
            new Cnae { Id = "4722901", Nome = "Comércio varejista de carnes e alimentos derivados" },
            new Cnae { Id = "4723700", Nome = "Comércio varejista de bebidas e alimentos" },
            new Cnae { Id = "4724500", Nome = "Comércio varejista de hortifrutigranjeiros e alimentos frescos" },
            new Cnae { Id = "4729699", Nome = "Comércio varejista especializado de alimentos não especificados anteriormente" },
            new Cnae { Id = "5611201", Nome = "Restaurantes e similares com preparo de alimentos" },
            new Cnae { Id = "5620101", Nome = "Fornecimento de alimentos preparados preponderantemente para empresas" },
            new Cnae { Id = "5620102", Nome = "Serviços de alimentação para eventos e recepções" },
            new Cnae { Id = "1099699", Nome = "Fabricação de outros produtos alimentícios" }
        );
    }

        if (dbContext.ChangeTracker.HasChanges())
    {
        dbContext.SaveChanges();
    }
}

// 5. Middleware Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// 6. Feature Endpoints
app.MapProductEndpoints();
app.MapClientEndpoints();
app.MapSupplierEndpoints();
app.MapUfEndpoints();
app.MapCnaeEndpoints();

// Auth endpoint for testing
app.MapPost("/api/auth/login", (string username, ISecurityService security) => 
    Results.Ok(new { token = security.GenerateJwtToken(username) }))
    .WithTags("Auth");

app.Run();

public partial class Program { }
