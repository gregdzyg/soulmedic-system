using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using SoulMedic.Api.Data;
using SoulMedic.Api.Domain.Entities;
using SoulMedic.Api.Providers.AppointmentNotes;
using SoulMedic.Api.Providers.AppointmentRecommendations;
using SoulMedic.Api.Providers.Appointments;
using SoulMedic.Api.Providers.AvailabilitySlots;
using SoulMedic.Api.Providers.Patients;
using SoulMedic.Api.Providers.Rooms;
using SoulMedic.Api.Providers.Services;
using SoulMedic.Api.Providers.Specialists;
using SoulMedic.Api.Providers.SpecialistServices;
using SoulMedic.Api.Providers.Spercializations;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

AddServices(builder);

var app = builder.Build();

// Uruchom migracje i seeda przed wystartowaniem aplikacji
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Jeśli używasz migracji EF Core:
        await context.Database.MigrateAsync();
        var passwordHasher = services.GetRequiredService<IPasswordHasher<User>>();
        await DataSeeder.SeedAsync(context, passwordHasher);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Błąd podczas migracji/seeda bazy danych.");
        throw;
    }
}

ConfigurePipeline(app);

app.Run();



// ==========================
// METODY POMOCNICZE
// ==========================
void AddServices(WebApplicationBuilder builder)
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

    // Rejestracja MediatR (obsługa handlerów w tej samej aplikacji)
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

    var jwtKey = builder.Configuration["Jwt:Key"];
    var jwtIssuer = builder.Configuration["Jwt:Issuer"];
    var jwtAudience = builder.Configuration["Jwt:Audience"];

    if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
    {
        throw new InvalidOperationException(
            "Jwt:Key must be configured and contain at least 32 bytes. " +
            "For local development use the Jwt__Key environment variable.");
    }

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

            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!))
        };
    });

    builder.Services.AddAuthorization();
    builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddScoped<ISpecialistProvider, SpecialistProvider>();
    builder.Services.AddScoped<ISpecializationProvider, SpecializationProvider>();
    builder.Services.AddScoped<IServicesProvider, ServicesProvider>();
    builder.Services.AddScoped<ISpecialistServicesProvider, SpecialistServicesProvider>();
    builder.Services.AddScoped<IRoomsProvider, RoomsProvider>();
    builder.Services.AddScoped<IPatientsProvider, PatientsProvider>();
    builder.Services.AddScoped<IAvailabilitySlotsProvider, AvailabilitySlotsProvider>();
    builder.Services.AddScoped<IAppointmentProvider, AppointmentProvider>();
    builder.Services.AddScoped<IAppointmentNotesProvider, AppointmentNotesProvider>();
    builder.Services.AddScoped<IAppointmentRecommendationsProvider, AppointmentRecommendationsProvider>();
}

void ConfigurePipeline(WebApplication app)
{
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.UseStaticFiles();
}
