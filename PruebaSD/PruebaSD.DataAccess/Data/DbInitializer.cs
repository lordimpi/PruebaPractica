using PruebaSD.Common.Entities;

namespace PruebaSD.DataAccess.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Usuarios.Any())
            return;

        var nombres = new[]
        {
                "Juan","Ana","Carlos","María","Luis","Sofía","Pedro","Laura","Jorge","Elena",
                "Andrés","Paula","Fernando","Camila","Ricardo","Valentina","Diego","Isabela","Óscar","Gabriela"
            };

        var apellidos = new[]
        {
                "Pérez","Torres","Ruiz","Gómez","Fernández","López","Martínez","Castro","Ramírez","Ortiz",
                "Rodríguez","Vargas","Morales","Mendoza","Guerrero","Cordero","Suárez","Navarro","Rojas","Hernández"
            };

        var usuarios = new List<UsuarioEntity>();
        int totalUsuarios = 0;

        foreach (var nombre in nombres)
        {
            foreach (var apellido in apellidos)
            {
                usuarios.Add(new UsuarioEntity { Nombre = nombre, Apellido = apellido });
                totalUsuarios++;
                if (totalUsuarios >= 100) break;
            }
            if (totalUsuarios >= 100) break;
        }

        context.Usuarios.AddRange(usuarios);
        context.SaveChanges();
    }
}