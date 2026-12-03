using Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Services;

public interface IAuthService
{
    Task<LoginResponse?> IniciarSesionAsync(LoginRequest request, CancellationToken ct);
}

public sealed class AuthService(
    GalaxiaDb db,
    IPasswordHasher<Usuario> passwordHasher,
    ITokenService tokenService) : IAuthService
{
    private static readonly Lazy<string> HashFicticio = new(() =>
        new PasswordHasher<Usuario>().HashPassword(
            new Usuario { Correo = "inexistente", PasswordHash = string.Empty },
            Guid.NewGuid().ToString()));

    public async Task<LoginResponse?> IniciarSesionAsync(LoginRequest request, CancellationToken ct)
    {
        var correo = request.Correo.Trim().ToLowerInvariant();
        var usuario = await db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo, ct);
        if (usuario is null)
        {
            passwordHasher.VerifyHashedPassword(
                new Usuario { Correo = correo, PasswordHash = string.Empty },
                HashFicticio.Value,
                request.Contrasena);
            return null;
        }

        var resultado = passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, request.Contrasena);
        if (resultado == PasswordVerificationResult.Failed)
            return null;

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.PasswordHash = passwordHasher.HashPassword(usuario, request.Contrasena);
            await db.SaveChangesAsync(ct);
        }

        return tokenService.Generar(usuario);
    }
}
