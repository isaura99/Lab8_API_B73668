using Lab8_B73668.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab8_B73668.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Contacto> Contactos => Set<Contacto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        SembrarContactos(modelBuilder);
    }

    private static void SembrarContactos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contacto>().HasData(
            new Contacto { Id = 1, Nombre = "Maria Rodriguez Vargas",       ContactoInfo = "8888-1234" },
            new Contacto { Id = 2, Nombre = "Carlos Jimenez Mora",          ContactoInfo = "carlos.jimenez@gmail.com" },
            new Contacto { Id = 3, Nombre = "Ana Patricia Solis Mata",      ContactoInfo = "7245-9087" },
            new Contacto { Id = 4, Nombre = "Jose Andres Castro Ramirez",   ContactoInfo = "jose.castro@ucr.ac.cr" },
            new Contacto { Id = 5, Nombre = "Laura Vanessa Mora Quiros",    ContactoInfo = "6112-4458" },
            new Contacto { Id = 6, Nombre = "Diego Alberto Fernandez Acuna", ContactoInfo = "diego.fernandez@hotmail.com" },
            new Contacto { Id = 7, Nombre = "Sofia Alejandra Brenes Nunez", ContactoInfo = "8390-7721" },
            new Contacto { Id = 8, Nombre = "Roberto Esteban Vega Cordero", ContactoInfo = "roberto.vega@outlook.com" }
        );
    }
}
