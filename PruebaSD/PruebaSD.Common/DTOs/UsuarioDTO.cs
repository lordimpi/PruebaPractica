namespace PruebaSD.Common.DTOs;

public class UsuarioDTO
{
    public int UsuId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string NombreCompleto => $"{Nombre} {Apellido}";
}