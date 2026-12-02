using API.Filters;
using Database.Context;
using Database.Entities;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Model.Utilities;
using Services.Interfaces;
using Services.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var jwtSecretKey = builder.Configuration["JwtConfig:SecretKey"]!;

var connectionString = builder.Configuration.GetConnectionString("Connection");

builder.Services.AddDbContext<SSContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddControllers(f =>
{
    f.Filters.Add<ExceptionFilter>();
});

builder.Services.AddSwaggerGen(swagger =>
{
    //This is to generate the Default UI of Swagger Documentation    
    swagger.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "ASP.NET 5 Web API",
        Description = "Authentication and Authorization in ASP.NET 5 with JWT and Swagger"
    });
    // To Enable authorization using Swagger (JWT)    
    swagger.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\"",
    });
    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                          new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] {}
                    }
                });
});

//Jwt configuration starts here
// We load the data from appsettings.json and map it to the JwtConfig class
var key = jwtSecretKey;

builder.Services.Configure<JwtConfig>(options =>
{
    options.SecretKey = key;
});
// The application will expect a Jwt token in HTTP requests and will use JwtBearer authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwt =>
{
    var secretKey = jwtSecretKey;

    var key = Encoding.ASCII.GetBytes(secretKey);

    jwt.SaveToken = true;
    jwt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = false,
        RequireExpirationTime = false,
        ClockSkew = TimeSpan.Zero
    };
});
builder.Services.AddIdentity<User, IdentityRole<int>>(o =>
{
    o.SignIn.RequireConfirmedAccount = true;
    o.SignIn.RequireConfirmedEmail = false;
    o.User.RequireUniqueEmail = false;
    o.Password.RequiredLength = 6;
    o.Password.RequireDigit = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequiredUniqueChars = 1;
})
    .AddEntityFrameworkStores<SSContext>()
    .AddDefaultTokenProviders();
//Jwt configuration ends here

// Enable Mapster
builder.Services.AddMapster();

// Add services to the container.
builder.Services.AddScoped<ISecretSantaService, SecretSantaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ISecretSantaPairService, SecretSantaPairService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(
    options => options
        .SetIsOriginAllowed(x => _ = true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var dataContext = scope.ServiceProvider.GetRequiredService<SSContext>();

    var pendingMigrations = dataContext.Database.GetPendingMigrations();

    if (pendingMigrations.Any())
    {
        dataContext.Database.Migrate();
    }
}

app.Run();
