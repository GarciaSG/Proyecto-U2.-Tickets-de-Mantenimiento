using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SistemaReportes_API.Data;
using SistemaReportes_API.Repositories;
using SistemaReportes_API.Services;
using SIstemaReportes_Core.Validators;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

 builder.Services.AddDbContext<SistemareportesmantenimientoContext> (options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var jwt = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwt["SecretKey"]!);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.FromSeconds(0)
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<CuentaRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();
builder.Services.AddScoped<LugarRepository>();
builder.Services.AddScoped<TipoProblemaRepository>();
builder.Services.AddScoped<ReporteRepository>();

builder.Services.AddScoped<ReporteService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DepartamentoService>();
builder.Services.AddScoped<LugarService>();
builder.Services.AddScoped<TipoProblemaService>();


builder.Services.AddScoped<CreateLugarValidator>();
builder.Services.AddScoped<LoginValidator>();
builder.Services.AddScoped<CreateDepartamentoValidator>();
builder.Services.AddScoped<RestablecerPasswordValidator>();
builder.Services.AddScoped<CambiarPasswordValidator>();
builder.Services.AddScoped<CreateTipoProblemaValidator>();
builder.Services.AddScoped<CreateReporteValidator>();
builder.Services.AddScoped<CreateComentarioValidator>();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SistemareportesmantenimientoContext>();
    var cuentasIniciales = new[]
    {
        (Nombre: "Planeacion", Tipo: 1, Clave: "Seed:PlaneacionPassword"),
        (Nombre: "Mantenimiento", Tipo: 2, Clave: "Seed:MantenimientoPassword")
    };
    foreach (var cuenta in cuentasIniciales)
    {
        if (await context.Cuenta.AnyAsync(c => c.TipoCuenta == cuenta.Tipo))
            continue;

        var password = app.Configuration[cuenta.Clave];

        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException($"Falta configurar {cuenta.Clave}.");

        var hash = BCrypt.Net.BCrypt.HashPassword(password);

        await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO `cuenta`
                (`Identificador`, `PasswordHash`, `TipoCuenta`, `Activo`, `DebeCambiarPassword`)
            VALUES
                ({cuenta.Nombre}, {hash}, {cuenta.Tipo}, 1, 0)
            """);
    }
}


app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();