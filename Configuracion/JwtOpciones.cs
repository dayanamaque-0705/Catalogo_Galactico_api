namespace Configuracion;

public sealed class JwtOpciones
{
    public const string Seccion = "Jwt";

    public string Clave { get; set; } = string.Empty;
    public string Emisor { get; set; } = string.Empty;
    public string Audiencia { get; set; } = string.Empty;
    public int MinutosExpiracion { get; set; } = 30;

    public byte[] ObtenerBytesClave()
    {
        if (string.IsNullOrWhiteSpace(Clave))
            throw new InvalidOperationException("Falta configurar Jwt:Clave en User Secrets o en variables de entorno.");

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(Clave);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("Jwt:Clave debe ser una clave Base64 válida.", exception);
        }

        if (bytes.Length < 32)
            throw new InvalidOperationException("Jwt:Clave debe contener al menos 32 bytes.");
        if (string.IsNullOrWhiteSpace(Emisor) || string.IsNullOrWhiteSpace(Audiencia))
            throw new InvalidOperationException("Jwt:Emisor y Jwt:Audiencia son obligatorios.");
        if (MinutosExpiracion <= 0)
            throw new InvalidOperationException("Jwt:MinutosExpiracion debe ser mayor que cero.");

        return bytes;
    }
}
