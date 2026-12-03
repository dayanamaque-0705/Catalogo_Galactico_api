namespace Models;

public static class RolesAplicacion
{
    public const string Administrador = "Administrador";
    public const string Usuario = "Usuario";
}

public sealed class Usuario
{
    public int Id { get; set; }
    public required string Correo { get; set; }
    public required string PasswordHash { get; set; }
    public string Rol { get; set; } = RolesAplicacion.Usuario;
    public DateTimeOffset CreadoEn { get; set; }
    public ICollection<Personaje> Personajes { get; } = new List<Personaje>();
}
