using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Configuracion;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Models;

namespace Services;

public interface ITokenService
{
    LoginResponse Generar(Usuario usuario);
}

public sealed class TokenService : ITokenService
{
    private readonly JwtOpciones _opciones;
    private readonly SigningCredentials _credenciales;

    public TokenService(IOptions<JwtOpciones> opciones)
    {
        _opciones = opciones.Value;
        _credenciales = new SigningCredentials(
            new SymmetricSecurityKey(_opciones.ObtenerBytesClave()),
            SecurityAlgorithms.HmacSha256);
    }

    public LoginResponse Generar(Usuario usuario)
    {
        var expira = DateTimeOffset.UtcNow.AddMinutes(_opciones.MinutosExpiracion);
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Correo),
                new Claim("role", usuario.Rol),
                new Claim("name", usuario.Correo)
            ]),
            Expires = expira.UtcDateTime,
            Issuer = _opciones.Emisor,
            Audience = _opciones.Audiencia,
            SigningCredentials = _credenciales
        };

        return new LoginResponse(new JwtSecurityTokenHandler().CreateEncodedJwt(descriptor), expira);
    }
}
