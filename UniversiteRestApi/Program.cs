using Microsoft.AspNetCore.Identity;
using System.Data.Common;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using UniversiteDomain.DataAdapters.DataAdaptersFactory;
using UniversiteDomain.JeuxDeDonnees;
using UniversiteEFDataProvider.Data;
using UniversiteEFDataProvider.Identity;
using UniversiteEFDataProvider.RepositoryFactories;
using UniversiteRestApi.Controllers;

var builder = WebApplication.CreateBuilder(args);
var localDemo = builder.Environment.IsDevelopment()
    && string.Equals(builder.Configuration["urls"], "http://localhost:5000", StringComparison.OrdinalIgnoreCase);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT"
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference { Id = "Bearer", Type = ReferenceType.SecurityScheme } }] =
            Array.Empty<string>()
    });
});
builder.Services.AddLogging(options => { options.ClearProviders(); options.AddConsole(); });

var connectionString = builder.Configuration.GetConnectionString("MySqlConnection")
    ?? throw new InvalidOperationException("Connection string 'MySqlConnection' not found.");
if (localDemo)
{
    // Keep the Chapter 6 database intact.
    var connection = new DbConnectionStringBuilder { ConnectionString = connectionString };
    connection["database"] = "universitedb_td7";
    connectionString = connection.ConnectionString;
}
builder.Services.AddDbContext<UniversiteDbContext>(options => options.UseMySQL(connectionString));
builder.Services.AddScoped<IRepositoryFactory, RepositoryFactory>();
builder.Services.AddIdentityCore<UniversiteUser>(options => options.User.RequireUniqueEmail = true)
    .AddRoles<UniversiteRole>().AddEntityFrameworkStores<UniversiteDbContext>().AddSignInManager();

const string issuer = "UniversiteRestApi";
const string audience = "Universite";
var configuredKey = builder.Configuration["Jwt:SigningKey"];
var keyBytes = !string.IsNullOrWhiteSpace(configuredKey)
    ? Encoding.UTF8.GetBytes(configuredKey)
    : builder.Environment.IsDevelopment() ? RandomNumberGenerator.GetBytes(32)
        : throw new InvalidOperationException("Configure Jwt:SigningKey outside Development.");
if (keyBytes.Length < 32)
    throw new InvalidOperationException("Jwt:SigningKey must contain at least 32 bytes.");
var jwt = new JwtSettings(new SymmetricSecurityKey(keyBytes), issuer, audience);
builder.Services.AddSingleton(jwt);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = issuer,
        ValidateAudience = true, ValidAudience = audience,
        ValidateLifetime = true, ValidateIssuerSigningKey = true, IssuerSigningKey = jwt.Key,
        NameClaimType = ClaimTypes.Email, RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});
builder.Services.AddAuthorization();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    if (localDemo)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UniversiteDbContext>();
        await context.Database.EnsureCreatedAsync();
        var factory = scope.ServiceProvider.GetRequiredService<IRepositoryFactory>();
        BdBuilder seed = new BasicBdBuilder(factory, "Td7-Demo-Only!42");
        if (!await context.Etudiants.AnyAsync() && !await context.Parcours.AnyAsync() && !await context.Ues.AnyAsync())
            await seed.BuildUniversiteBdAsync();
        await seed.BuildIdentitesAsync();
    }
}
else
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
