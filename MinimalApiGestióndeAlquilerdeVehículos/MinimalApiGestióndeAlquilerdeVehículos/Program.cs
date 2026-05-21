using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MinimalApiGestióndeAlquilerdeVehículos;
using MinimalApiGestióndeAlquilerdeVehículos.Endpoints;
using MinimalApiGestióndeAlquilerdeVehículos.Entidades;
//using MinimalApiGestióndeAlquilerdeVehículos.Migrations;
using MinimalApiGestióndeAlquilerdeVehículos.Repositorios;
using System.Runtime.ConstrainedExecution;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

var builder = WebApplication.CreateBuilder(args);
var origenesPermitidos = builder.Configuration.GetValue<string>("originesPermitidos")!;
//Inicio de area de los servicios

// ?? Configuración de conexión a BD
builder.Services.AddDbContext<ApplicationDbContext>(opciones => opciones.UseSqlServer("name=DefaultConnection"));

// ?? Configuración de CORS
// ?? Configuración de CORS
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("ReactApp", configuracion =>
    {
        configuracion.WithOrigins("http://localhost:3000") // origen de tu frontend React
                     .AllowAnyHeader()
                     .AllowAnyMethod();
    });

    opciones.AddPolicy("libre", configuracion =>
    {
        configuracion.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
    });
});




// ?? Configuración de autenticación JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        //eer configuración JWT desde appsettings.json
        var jwtKey = builder.Configuration["Jwt:Key"]
                     ?? throw new InvalidOperationException("Jwt:Key no está configurado");
        var jwtIssuer = builder.Configuration["Jwt:Issuer"]
                     ?? throw new InvalidOperationException("Jwt:Issuer no está configurado");
        var jwtAudience = builder.Configuration["Jwt:Audience"]
                     ?? throw new InvalidOperationException("Jwt:Audience no está configurado");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

//eer configuración JWT desde appsettings.json
var jwtKey = builder.Configuration["Jwt:Key"] 
             ?? throw new InvalidOperationException("Jwt:Key no está configurado");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] 
             ?? throw new InvalidOperationException("Jwt:Issuer no está configurado");
var jwtAudience = builder.Configuration["Jwt:Audience"] 
             ?? throw new InvalidOperationException("Jwt:Audience no está configurado");



// ?? Servicios adicionales

builder.Services.AddOutputCache();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "MinimalApiAlquiler", Version = "v1" });

    // ?? Configuración de seguridad JWT
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Introduce el token JWT en el campo: Bearer {tu token}"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

//Fin //builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddScoped<IRepositorioVehiculos, RepositorioVehiculos>();
builder.Services.AddScoped<IRepositorioAlquiler, RepositorioAlquiler>();

builder.Services.AddAutoMapper(typeof(Program));






//Fin del area de los Servicios
var app = builder.Build();

//Inicio de area de los middleware

//if (builder.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();

//}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("ReactApp");
//app.UseCors("libre");
app.UseAuthentication();
app.UseAuthorization();




app.UseCors();
app.UseOutputCache();


//inicio endpoint
app.MapGet("/", () => "Hello World!");
//var endpointClientes = app.MapGroup("/clientes").MapClientes();
app.MapGroup("/clientes").MapClientes();
app.MapGroup("/vehiculos").MapVehiculos();
app.MapGroup("/api/auth").MapAuth();
//fin endpoint
//Fin de area de los middleware
app.Run();



