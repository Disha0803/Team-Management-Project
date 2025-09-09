//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using TeamMgmtAPI.Models;
//using TeamMgmtAPI.Services;

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container
//builder.Services.AddControllers()
//.AddJsonOptions(options =>
//{
//options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
//options.JsonSerializerOptions.WriteIndented = true;
//});

//// Register EF Core DbContext
//builder.Services.AddDbContext<TeamMgmtContext>(options =>
//options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//builder.Services.AddIdentity\<IdentityUser, IdentityRole>()
//.AddEntityFrameworkStores<TeamMgmtContext>()
//.AddDefaultTokenProviders();

//// Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

//// Dependency Injection
//builder.Services.AddScoped\<IPlayerManager, PlayerManager>();
//builder.Services.AddScoped\<ITeamManager, TeamManager>();
//builder.Services.AddScoped\<IAuthService, AuthService>();

//// Identity
//builder.Services.AddIdentity\<ApplicationUser, IdentityRole>(options =>
//{
//options.Password.RequireDigit = true;
//options.Password.RequiredLength = 6;
//options.Password.RequireNonAlphanumeric = false;
//options.Password.RequireUppercase = true;
//options.Password.RequireLowercase = true;
//})
//.AddEntityFrameworkStores<TeamMgmtContext>()
//.AddDefaultTokenProviders();

//// JWT Authentication
//builder.Services.AddAuthentication(options =>
//{
//options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//.AddJwtBearer(options =>
//{
//options.TokenValidationParameters = new TokenValidationParameters
//{
//ValidateIssuer = true,
//ValidateAudience = true,
//ValidateLifetime = true,
//ValidateIssuerSigningKey = true,
//ValidIssuer = builder.Configuration\["Jwt\:Issuer"],
//ValidAudience = builder.Configuration\["Jwt\:Audience"],
//IssuerSigningKey = new SymmetricSecurityKey(
//Encoding.UTF8.GetBytes(builder.Configuration\["Jwt\:Key"]))
//};
//});

//// Authorization
//builder.Services.AddAuthorization();

//// CORS Policy (Angular dev app)
//builder.Services.AddCors(options =>
//{
//options.AddPolicy("AllowAngularApp", policy =>
//{
//policy.WithOrigins(
//"[http://localhost:4200](http://localhost:4200)",
//"[https://localhost:4200](https://localhost:4200)"
//)
//.AllowAnyHeader()
//.AllowAnyMethod()
//.AllowCredentials();
//});
//});
//builder.Services.AddScoped\<IPlayerManager, PlayerManager>();

//var app = builder.Build();

//// --- SEED ROLES + ADMIN USER ---
//using (var scope = app.Services.CreateScope())
//{
//var roleManager = scope.ServiceProvider.GetRequiredService\<RoleManager<IdentityRole>>();
//var userManager = scope.ServiceProvider.GetRequiredService\<UserManager<ApplicationUser>>();

//```
//await RoleSeeder.SeedRoles(roleManager);       // creates Admin, Coach, etc.
//await UserSeeder.SeedAdminUser(userManager);   // creates admin@example.com / Admin@123
//```

//}

//// --- Middleware ---
//if (app.Environment.IsDevelopment())
//{
//app.UseSwagger();
//app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseCors("AllowAngularApp");

//app.UseAuthentication();
//app.UseAuthorization();

//app.MapControllers();

//app.Run();


using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using TeamMgmtAPI.Models;
using TeamMgmtAPI.Services;
using Microsoft.Extensions.ML;
using TeamMgmtAPI.ML;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

// Controllers + JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// DbContext
builder.Services.AddDbContext<TeamMgmtContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity - REGISTER ONLY ONCE and use ApplicationUser (consistent with your services)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
.AddEntityFrameworkStores<TeamMgmtContext>()
.AddDefaultTokenProviders();

// Now register application services that depend on UserManager<ApplicationUser> etc.
builder.Services.AddScoped<IPlayerManager, PlayerManager>();
builder.Services.AddScoped<ITeamManager, TeamManager>();
builder.Services.AddScoped<IAuthService, AuthService>();

// --- ML model registration (optional, only if model file exists) ---
var mlModelPath = Path.Combine(builder.Environment.ContentRootPath, "Models", "health_model.zip");

if (File.Exists(mlModelPath))
{
    builder.Services.AddPredictionEnginePool<TeamMgmtAPI.ML.HealthModelInput, TeamMgmtAPI.ML.HealthModelPrediction>()
        .FromFile(modelName: "HealthModel", filePath: mlModelPath, watchForChanges: true);
}
else
{
    // optional: log info so you know model wasn't found at startup
    builder.Logging.AddConsole();
    var logger = LoggerFactory.Create(lb => lb.AddConsole()).CreateLogger("ModelLoader");
    logger.LogWarning("ML model not found at {Path}. PredictionEnginePool NOT registered. Place health_model.zip at /Models/ to enable ML.", mlModelPath);
}

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key not configured");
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
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

builder.Services.AddAuthorization();

// CORS Policy (Angular dev app) - use plain URLs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TeamMgmtAPI", Version = "v1" });

    var jwtScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter 'Bearer {token}'"
    };

    c.AddSecurityDefinition("Bearer", jwtScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

// --- SEED ROLES + ADMIN USER ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var db = services.GetRequiredService<TeamMgmtContext>(); // <- add this

    await RoleSeeder.SeedRoles(roleManager);
    await UserSeeder.SeedAdminUser(userManager);

    // pass DbContext so seeder can read Players table and update mappings
    await UserSeeder.SeedPlayersFromDb(userManager, db);
}


// --- Middleware ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();


