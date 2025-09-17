using System.ComponentModel.DataAnnotations;

namespace PruebaSD.Common.Entities;

public class UsuarioEntity
{
    [Key]
    public int UsuId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
}