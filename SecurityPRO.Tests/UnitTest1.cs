
using Xunit;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SecurityPRO.ERP.Web.Models;
using SecurityPRO.ERP.Web.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SecurityPRO.Tests;

public class JwtServiceTests
{
    private const string Clave =
        "ClaveExclusivaParaPruebasSecurityPRO2026";

    private JwtService CrearServicio()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = Clave,
                ["Jwt:Issuer"] = "SecurityPRO",
                ["Jwt:Audience"] = "SecurityPRO.Tests",
                ["Jwt:ExpireMinutes"] = "60"
            })
            .Build();

        return new JwtService(config);
    }

    private Usuario CrearUsuario()
    {
        return new Usuario
        {
            IdUsuario = 1,
            Nombres = "Usuario de prueba",
            Email = "prueba@example.com",
            NombreRol = "Administrador"
        };
    }

    [Fact]
    public void GenerarToken_NoDebeEstarVacio()
    {
        var servicio = CrearServicio();

        var token = servicio.GenerarToken(CrearUsuario());

        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public void GenerarToken_DebeContenerIdUsuario()
    {
        var servicio = CrearServicio();
        var token = servicio.GenerarToken(CrearUsuario());

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(token);

        Assert.Contains(jwt.Claims,
            c => c.Type == ClaimTypes.NameIdentifier
            && c.Value == "1");
    }

    [Fact]
    public void GenerarToken_DebeContenerRol()
    {
        var servicio = CrearServicio();
        var token = servicio.GenerarToken(CrearUsuario());

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(token);

        Assert.Contains(jwt.Claims,
            c => c.Type == ClaimTypes.Role
            && c.Value == "Administrador");
    }

    [Fact]
    public void GenerarToken_DebeTenerExpiracion()
    {
        var servicio = CrearServicio();
        var token = servicio.GenerarToken(CrearUsuario());

        var jwt = new JwtSecurityTokenHandler()
            .ReadJwtToken(token);

        Assert.InRange(jwt.ValidTo,
            DateTime.UtcNow.AddMinutes(59),
            DateTime.UtcNow.AddMinutes(61));
    }

    [Fact]
    public void GenerarToken_DebeTenerFirmaValida()
    {
        var servicio = CrearServicio();
        var token = servicio.GenerarToken(CrearUsuario());

        var parametros = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "SecurityPRO",
            ValidateAudience = true,
            ValidAudience = "SecurityPRO.Tests",
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(Clave))
        };

        var resultado = new JwtSecurityTokenHandler()
            .ValidateToken(token, parametros, out _);

        Assert.NotNull(resultado);
    }
}
