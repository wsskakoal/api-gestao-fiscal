using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Data;
using Npgsql;
using GestaoFiscal.Infrastructure.Database;

public partial class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        // Swagger Config
        builder.Services.AddSwaggerGen();

        // Cache
        builder.Services.AddMemoryCache();

        // Dapper / DbConnection
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(connectionString));
        // Database migrator (infrastructure)
        builder.Services.AddScoped<GestaoFiscal.Infrastructure.Database.DatabaseMigrator>();

        // Injeção de Dependências - Repositórios e Serviços
        builder.Services.AddScoped<GestaoFiscal.Domain.Interfaces.IUserRepository, GestaoFiscal.Infrastructure.Repositories.UserRepository>();
        builder.Services.AddScoped<GestaoFiscal.Domain.Interfaces.IRoleRepository, GestaoFiscal.Infrastructure.Repositories.RoleRepository>();
        builder.Services.AddScoped<GestaoFiscal.Domain.Interfaces.ICompanyRepository, GestaoFiscal.Infrastructure.Repositories.CompanyRepository>();
        builder.Services.AddScoped<GestaoFiscal.Domain.Interfaces.ILicenseRepository, GestaoFiscal.Infrastructure.Repositories.LicenseRepository>();
        builder.Services.AddScoped<GestaoFiscal.Domain.Interfaces.IFiscalEntryRepository, GestaoFiscal.Infrastructure.Repositories.FiscalEntryRepository>();

        builder.Services.AddScoped<GestaoFiscal.Application.Services.ITokenService, GestaoFiscal.Application.Services.TokenService>();
        builder.Services.AddScoped<GestaoFiscal.Application.Interfaces.IAuthService, GestaoFiscal.Application.Services.AuthService>();
        builder.Services.AddScoped<GestaoFiscal.Application.Interfaces.ICompanyService, GestaoFiscal.Application.Services.CompanyService>();
        builder.Services.AddScoped<GestaoFiscal.Application.Interfaces.IFiscalEntryService, GestaoFiscal.Application.Services.FiscalEntryService>();
        builder.Services.AddScoped<GestaoFiscal.Application.Interfaces.IFiscalReportService, GestaoFiscal.Application.Services.FiscalReportService>();



        // CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });

        // JWT Authentication
        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        var secret = jwtSettings.GetValue<string>("Secret");

        if (!string.IsNullOrEmpty(secret))
        {
            var key = Encoding.ASCII.GetBytes(secret);
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.GetValue<string>("Issuer"),
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.GetValue<string>("Audience"),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });
            builder.Services.AddAuthorization();
        }

        var app = builder.Build();

        // Execute DB migrations on startup (development only)
        using (var scope = app.Services.CreateScope())
        {
            try
            {
                var migrator = scope.ServiceProvider.GetRequiredService<DatabaseMigrator>();
                migrator.Migrate();
            }
            catch (Exception ex)
            {
                // Log and continue - do not stop the app for migration failures here
                Console.WriteLine($"Database migration failed: {ex.Message}");
            }
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseCors("AllowAll");
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}