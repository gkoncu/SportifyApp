using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Sportify.Api.Data;
using Sportify.Api.Identity;
using Sportify.Application.Services.Common;
using Sportify.Infrastructure.Persistence;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using Sportify.Infrastructure.Auth;
using Sportify.Shared.Constants;

var builder = WebApplication.CreateBuilder(args);

// -------------------- Trailing Slash Guard --------------------
var apiBaseUrl = builder.Configuration["ApiBaseUrl"];
if (string.IsNullOrWhiteSpace(apiBaseUrl)) apiBaseUrl = "https://localhost:7240/";
if (!apiBaseUrl.EndsWith("/")) apiBaseUrl += "/";


// -------------------- Serilog --------------------
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();
builder.Host.UseSerilog();

// -------------------- Services --------------------
builder.Services.AddProblemDetails();

builder.Services.AddControllers(opt =>
{
    opt.Filters.Add(new Sportify.Api.Filters.UtcDateTimeInputFilter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddAuthorization(options => 
options.AddPolicy(Policies.AdminOrCoach, policy => 
policy.RequireRole(RoleNames.Admin, RoleNames.Coach)));

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// -------------------- AutoMapper --------------------
builder.Services.AddSingleton<IMapper>(_ =>
{
    var config = new MapperConfiguration(cfg =>
    {
        cfg.AddMaps(typeof(Program).Assembly);
    });
    return config.CreateMapper();
});

// -------------------- Swagger --------------------
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Sportify API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header. Örnek: 'Bearer eyJhbGci...'"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// -------------------- DbContexts --------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<IdentityDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -------------------- Identity --------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<IdentityDb>()
.AddDefaultTokenProviders();

// -------------------- Authentication (JWT) --------------------
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = true;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],

        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],

        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),

        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.FromMinutes(2)
    };
});

// -------------------- Uygulama Servisleri --------------------
builder.Services.AddScoped(typeof(ICrudService<>), typeof(CrudService<>));

// CORS
// builder.Services.AddCors(opt =>
// {
//     opt.AddPolicy("Default", policy =>
//     {
//         policy
//             .AllowAnyHeader()
//             .AllowAnyMethod()
//             .AllowCredentials()
//             .WithOrigins("https://localhost:7160", "https://localhost:5001");
//     });
// });


var app = builder.Build();

// -------------------- Pipeline --------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    //// AutoMapper konfigurasyonunu doğrulama
    //app.Services.GetRequiredService<IMapper>()
    //    .ConfigurationProvider.AssertConfigurationIsValid();


    try
    {
        // Sadece doğrulamak istediğin profilleri ekle:
        var partialCfg = new AutoMapper.MapperConfiguration(c =>
        {
            c.AddProfile<Sportify.Api.Mapping.ClassProfile>();
            c.AddProfile<Sportify.Api.Mapping.AnnouncementProfile>();
            c.AddProfile<Sportify.Api.Mapping.NutritionPlanProfile>();
            c.AddProfile<Sportify.Api.Mapping.DocumentProfile>();
            c.AddProfile<Sportify.Api.Mapping.PaymentProfile>();
            c.AddProfile<Sportify.Api.Mapping.AttendanceProfile>();
            // Diğerlerini bitirdikçe buraya ekle
        });

        partialCfg.AssertConfigurationIsValid(); // parametresiz
    }
    catch (AutoMapper.AutoMapperConfigurationException ex)
    {
        Serilog.Log.Error(ex, "AutoMapper partial config invalid: {Message}", ex.Message);
        foreach (var err in ex.Errors)
        {
            Serilog.Log.Error("TypeMap: {TypeMap}; Unmapped: {Unmapped}",
                err.TypeMap, string.Join(", ", err.UnmappedPropertyNames));
        }
        throw;
    }
}

app.UseExceptionHandler(); // RFC 7807 ProblemDetails
app.UseSerilogRequestLogging(opts =>
{
    opts.EnrichDiagnosticContext = (diagCtx, httpCtx) =>
    {
        diagCtx.Set("UserName", httpCtx.User?.Identity?.Name ?? "anonymous");
        diagCtx.Set("ClientIP", httpCtx.Connection.RemoteIpAddress?.ToString());
        diagCtx.Set("Path", httpCtx.Request.Path);
    };
});

app.UseHttpsRedirection();

// app.UseCors("Default"); // CORS için

app.UseStaticFiles();

app.UseMiddleware<Sportify.Api.Middlewares.ProblemDetailsMiddleware>();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// -------------------- Seed (roller + admin) --------------------
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    await IdentityDataSeeder.SeedRolesAndAdminAsync(roleManager, userManager);
}

app.Run();
