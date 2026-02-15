using System.Text;
using Serilog;
using Serilog.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using FluentValidation;
using MediatR;
using ClinicPOS.Application.Behaviors;
using ClinicPOS.Application.Interfaces;
using ClinicPOS.Application.Models;
using ClinicPOS.Application.Patients.Commands;
using ClinicPOS.Infrastructure.Persistence;
using ClinicPOS.Infrastructure.Services;
using ClinicPOS.WebAPI.Middleware;
using ClinicPOS.WebAPI.Services;
using Scalar.AspNetCore;

// ── Serilog Bootstrap ─────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} " +
        "{Properties:j}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting Clinic POS Web API");

    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog ───────────────────────────────────────────────────────────
    builder.Host.UseSerilog();

    // ── Database ──────────────────────────────────────────────────────────
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Host=localhost;Port=5432;Database=clinicpos;Username=clinicpos;Password=clinicpos_secret";

    builder.Services.AddDbContext<ClinicPosDbContext>(options =>
        options.UseNpgsql(connectionString));

    // Register IApplicationDbContext for Clean Architecture handlers
    builder.Services.AddScoped<IApplicationDbContext>(sp =>
        sp.GetRequiredService<ClinicPosDbContext>());

    // ── JWT Settings ──────────────────────────────────────────────────────
    var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()
        ?? new JwtSettings
        {
            Secret = "ClinicPOS_SuperSecret_Key_2026_MinLength32Bytes!",
            Issuer = "ClinicPOS",
            Audience = "ClinicPOS.Client",
            ExpirationMinutes = 60
        };

    builder.Services.Configure<JwtSettings>(opts =>
    {
        opts.Secret = jwtSettings.Secret;
        opts.Issuer = jwtSettings.Issuer;
        opts.Audience = jwtSettings.Audience;
        opts.ExpirationMinutes = jwtSettings.ExpirationMinutes;
    });

    // ── Authentication (JWT Bearer) ───────────────────────────────────────
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    });

    // ── Authorization Policies ────────────────────────────────────────────
    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("AdminPolicy", p => p.RequireRole("Admin"));
        options.AddPolicy("UserPolicy", p => p.RequireRole("Admin", "User"));
        options.AddPolicy("ViewerPolicy", p => p.RequireRole("Admin", "User", "Viewer"));
    });

    // ── Tenant Provider (JWT-based) ───────────────────────────────────────
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ITenantProvider, JwtTenantProvider>();

    // ── MediatR + FluentValidation ────────────────────────────────────────
    builder.Services.AddMediatR(cfg =>
        cfg.RegisterServicesFromAssemblyContaining<CreatePatientCommand>());
    builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientCommand>();
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

    // ── Infrastructure Services ───────────────────────────────────────────
    builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
    builder.Services.AddScoped<ICacheService, RedisCacheService>();
    builder.Services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();

    // ── Redis ─────────────────────────────────────────────────────────────
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration["Redis:Connection"] ?? "localhost:6379";
        options.InstanceName = "clinicpos:";
    });

    // ── Controllers ───────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ── CORS ──────────────────────────────────────────────────────────────
    builder.Services.AddCors(options =>
    {
        options.AddDefaultPolicy(policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // ── Swagger / OpenAPI ─────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    // builder.Services.AddOpenApi();

    var app = builder.Build();

    // ── Middleware Pipeline ────────────────────────────────────────────────
    app.UseMiddleware<CorrelationIdMiddleware>();
    app.UseMiddleware<GlobalExceptionMiddleware>();

    app.UseCors();

    // ── API Documentation (Scalar UI) ─────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options.WithTitle("Clinic POS API");
            options.WithDefaultHttpClient(Scalar.AspNetCore.ScalarTarget.CSharp,
                Scalar.AspNetCore.ScalarClient.HttpClient);
        });
    }

    app.UseAuthentication();
    app.UseAuthorization();

    app.UseMiddleware<TenantLogEnrichmentMiddleware>();

    // ── Map Controllers ───────────────────────────────────────────────────
    app.MapControllers();

    // ── Database Initialization & Seeding ─────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ClinicPosDbContext>();

        // In Development: drop & recreate for clean seed data
        if (app.Environment.IsDevelopment())
        {
            await dbContext.Database.EnsureDeletedAsync();
        }

        await dbContext.Database.EnsureCreatedAsync();
        Log.Information("Database initialized successfully");

        // Run data seeder (get ILogger from DI, not Serilog's static Log.Logger)
        var seederLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("DataSeeder");
        await DataSeeder.SeedAsync(dbContext, seederLogger);
    }

    // ── Health Check Endpoint ─────────────────────────────────────────────
    app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }))
        .WithTags("Health");

    app.MapGet("/", () => Results.Ok(new
    {
        Name = "Clinic POS API",
        Version = "1.0.0",
        Status = "Running"
    }));

    app.Run();
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex);
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }
