namespace BancaWeb.Api.DTOs;

/// <summary>
/// Envoltorio estándar para todas las respuestas HTTP de BancaWeb API.
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public T? Datos { get; set; }
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

    public static ApiResponse<T> Ok(T datos, string mensaje = "Operación ejecutada correctamente.") =>
        new() { Exito = true, Mensaje = mensaje, Datos = datos, TimestampUtc = DateTime.UtcNow };

    public static ApiResponse<T> Error(string mensaje) =>
        new() { Exito = false, Mensaje = mensaje, Datos = default, TimestampUtc = DateTime.UtcNow };
}
