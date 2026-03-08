using Microsoft.EntityFrameworkCore;
using Nomina.API.Middlewares;
using Nomina.Datos;
using Nomina.Datos.Auth;
using Nomina.Datos.Data;
using Nomina.Logica;
using Nomina.Logica.Auth;
using Nomina.Logica.Interfaces;
using Nomina.Logica.Seg;
using Nomina.Logica.Servicios;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

//--Cadena de conexión a la base de datos
var connectionString = builder.Configuration.GetConnectionString("AD.Conexion");

// Registrar la implementación del repositorio
builder.Services.AddScoped<IFiscalRepository, FiscalRepository>();

builder.Services.AddScoped<Nomina.Datos.Interfaces.IFiscalSQLRepository>(sp => new FiscalSQLRepository(connectionString));

builder.Services.AddDbContext<NominaDbContext>(options =>
    options.UseSqlServer(connectionString)
);

//Autenticación
builder.Services.AddScoped<IUsuarioRepository>(sp => new UsuarioRepository(connectionString));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IBitacoraService, BitacoraService>();

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuerSigningKey = true, //Que valide la firma del emisor del token
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])), //Que la llave del emisor la tome de appsettings.json
            ValidateIssuer = false, //Que no valide el emisor del token
            ValidateAudience = false  //Que no valide a quien recibe el token
        };
    });

builder.Services.AddAuthorization();


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Portal Nómina 360")
        .WithTheme(ScalarTheme.Default);
    });

}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
