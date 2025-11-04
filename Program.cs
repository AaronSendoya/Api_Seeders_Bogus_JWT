using Bogus;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using System.Text;

using myapi.Models;
using myapi.Models.Data;
using myapi.Models.Domain.Entities;
using myapi.Application.Seeding;

var builder = WebApplication.CreateBuilder(args);

// DB CONTEXT
builder.Services.AddDbContext<MyDBContext>(options =>
{
    var conn = builder.Configuration.GetConnectionString("conn");
    options.UseSqlServer(conn);

    if (builder.Environment.IsDevelopment())
    {
        options.EnableDetailedErrors();
        options.EnableSensitiveDataLogging();
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }
});

// MVC + SWAGGER
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Introduce el token Bearer",
    });

    option.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference  = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// JWT
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true
        };
    });

var app = builder.Build();

// SWAGGER
app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// MIGRACIONES + SEEDERS
using (var scope = app.Services.CreateScope())
{
    var logger = app.Logger;
    var context = scope.ServiceProvider.GetRequiredService<MyDBContext>();

    try
    {
        context.Database.Migrate();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error al aplicar migraciones. Se intentará EnsureCreated para desarrollo.");
        context.Database.EnsureCreated();
    }

    //SEED DE TICKETS
    if (!context.Tickets.Any())
    {
        var faker = new Faker<Ticket>()
            .RuleFor(t => t.Title, f => f.Lorem.Sentence())
            .RuleFor(t => t.Description, f => f.Lorem.Sentence())
            .RuleFor(t => t.LastModifiedDate, f => f.Date.Past(3))
            .RuleFor(t => t.CreatedDate, f => f.Date.Past(5));

        var tickets = faker.Generate(100);
        context.Tickets.AddRange(tickets);
        context.SaveChanges();
        logger.LogInformation("Seed: 100 Tickets generados.");
    }

    //SEED 
    var seedEnabled =
        Environment.GetEnvironmentVariable("SEED") == "1" ||
        builder.Configuration.GetValue<bool>("Seeding:Enabled");

    if (seedEnabled)
    {
        var reset = builder.Configuration.GetValue("Seeding:Reset", true);
        await DatabaseSeeder.SeedAsync(context, new DatabaseSeeder.Options
        {
            Reset = reset,
            RandomSeed = builder.Configuration.GetValue("Seeding:RandomSeed", 777),
            Users = builder.Configuration.GetValue("Seeding:Users", 200),
            Authors = builder.Configuration.GetValue("Seeding:Authors", 50),
            Books = builder.Configuration.GetValue("Seeding:Books", 500),
            Orders = builder.Configuration.GetValue("Seeding:Orders", 300)
        });

        logger.LogInformation("Seed grande ejecutado (Reset={Reset}).", reset);
    }

    //SEED DE PRODUCTOS (BOGUS)
    await ProductSeeder.SeedProductsAsync(context, 30, CancellationToken.None);
    logger.LogInformation("Seed de Products ejecutado.");
}



app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
