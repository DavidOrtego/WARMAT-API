using Microsoft.EntityFrameworkCore;
using WarmatApi.Models;

namespace WarmatApi.Data;

public static class DbInitializer
{
    public static void Seed(WarmatDbContext context)
    {
        // Aplica las migraciones pendientes automáticamente
        context.Database.Migrate();

        // Si ya hay datos, no volvemos a insertar
        if (context.Disciplinas.Any())
        {
            return;
        }

        // 1. Disciplinas
        var disciplinas = new List<Disciplina>
        {
            new() { Nombre = "MMA", Descripcion = "Artes marciales mixtas combinando golpeo y lucha en suelo." },
            new() { Nombre = "Brazilian Jiu-Jitsu", Descripcion = "Arte marcial centrado en el combate en suelo, palancas y estrangulaciones." },
            new() { Nombre = "Muay Thai", Descripcion = "Boxeo tailandés con uso de puños, codos, rodillas y tibias." },
            new() { Nombre = "Boxeo", Descripcion = "Deporte de combate centrado exclusivamente en técnicas de golpeo con puños." },
            new() { Nombre = "Grappling", Descripcion = "Lucha sin kimono (No-Gi) enfocada en derribos, control y sumisiones." },
            new() { Nombre = "Kickboxing", Descripcion = "Deporte de combate que combina técnicas de boxeo con patadas." }
        };
        context.Disciplinas.AddRange(disciplinas);

        // 2. Marcas
        var marcas = new List<Marca>
        {
            new() { Nombre = "Venum", Pais = "Francia" },
            new() { Nombre = "Fairtex", Pais = "Tailandia" },
            new() { Nombre = "Hayabusa", Pais = "Canadá" },
            new() { Nombre = "Everlast", Pais = "Estados Unidos" },
            new() { Nombre = "Twins Special", Pais = "Tailandia" },
            new() { Nombre = "Tatami Fightwear", Pais = "Reino Unido" }
        };
        context.Marcas.AddRange(marcas);

        // Guardar para obtener los ID de Disciplinas y Marcas
        context.SaveChanges();

        // 3. Productos 
        var productos = new List<Producto>
        {
            new()
            {
                Nombre = "Guantillas MMA Challenger 4oz",
                Talla = "M",
                Precio = 49.99m,
                Stock = 25,
                EsHomologado = true,
                DisciplinaId = disciplinas[0].Id, 
                MarcaId = marcas[0].Id            
            },
            new()
            {
                Nombre = "Kimono BJJ Nova Absolute",
                Talla = "A2",
                Precio = 109.90m,
                Stock = 14,
                EsHomologado = true,
                DisciplinaId = disciplinas[1].Id, 
                MarcaId = marcas[5].Id            
            },
            new()
            {
                Nombre = "Espinilleras Muay Thai SP5",
                Talla = "L",
                Precio = 89.50m,
                Stock = 18,
                EsHomologado = true,
                DisciplinaId = disciplinas[2].Id, 
                MarcaId = marcas[1].Id            
            },
            new()
            {
                Nombre = "Guantes de Boxeo T3 14oz",
                Talla = "14oz",
                Precio = 159.00m,
                Stock = 9,
                EsHomologado = true,
                DisciplinaId = disciplinas[3].Id, 
                MarcaId = marcas[2].Id            
            },
            new()
            {
                Nombre = "Rashguard Manga Larga No-Gi",
                Talla = "L",
                Precio = 44.95m,
                Stock = 30,
                EsHomologado = false,
                DisciplinaId = disciplinas[4].Id, 
                MarcaId = marcas[0].Id            
            },
            new()
            {
                Nombre = "Shorts Kickboxing Pro Satin",
                Talla = "M",
                Precio = 54.00m,
                Stock = 20,
                EsHomologado = false,
                DisciplinaId = disciplinas[5].Id, 
                MarcaId = marcas[4].Id            
            },
            new()
            {
                Nombre = "Vendas de Boxeo 4.5m",
                Talla = "Única",
                Precio = 12.50m,
                Stock = 60,
                EsHomologado = true,
                DisciplinaId = disciplinas[3].Id, 
                MarcaId = marcas[3].Id            
            }
        };
        context.Productos.AddRange(productos);

        // 4. Clientes
        var clientes = new List<Cliente>
        {
            new()
            {
                Nombre = "Ilia Navarro",
                Email = "ilia.navarro@warmat.es",
                FechaNacimiento = new DateTime(1997, 1, 21, 0, 0, 0, DateTimeKind.Utc),
                EsCompetidor = true
            },
            new()
            {
                Nombre = "Laura Mendoza",
                Email = "laura.mendoza@warmat.es",
                FechaNacimiento = new DateTime(1995, 6, 14, 0, 0, 0, DateTimeKind.Utc),
                EsCompetidor = true
            },
            new()
            {
                Nombre = "Carlos Ruiz",
                Email = "carlos.ruiz@warmat.es",
                FechaNacimiento = new DateTime(1990, 11, 3, 0, 0, 0, DateTimeKind.Utc),
                EsCompetidor = false
            },
            new()
            {
                Nombre = "Marta Serrano",
                Email = "marta.serrano@warmat.es",
                FechaNacimiento = new DateTime(2001, 4, 28, 0, 0, 0, DateTimeKind.Utc),
                EsCompetidor = true
            },
            new()
            {
                Nombre = "Javier López",
                Email = "javier.lopez@warmat.es",
                FechaNacimiento = new DateTime(1988, 9, 17, 0, 0, 0, DateTimeKind.Utc),
                EsCompetidor = false
            },
            new()
            {
                Nombre = "Sofía Domínguez",
                Email = "sofia.dominguez@warmat.es",
                FechaNacimiento = new DateTime(1999, 12, 8, 0, 0, 0, DateTimeKind.Utc),
                EsCompetidor = false
            }
        };
        context.Clientes.AddRange(clientes);

        // Guardar para obtener los ID de Productos y Clientes
        context.SaveChanges();

        // 5. Pedidos
        var pedidos = new List<Pedido>
        {
            new()
            {
                FechaCompra = new DateTime(2026, 10, 5, 10, 30, 0, DateTimeKind.Utc),
                Total = 49.99m,
                Entregado = true,
                ClienteId = clientes[0].Id,
                ProductoId = productos[0].Id
            },
            new()
            {
                FechaCompra = new DateTime(2026, 10, 12, 16, 15, 0, DateTimeKind.Utc),
                Total = 109.90m,
                Entregado = true,
                ClienteId = clientes[1].Id,
                ProductoId = productos[1].Id
            },
            new()
            {
                FechaCompra = new DateTime(2026, 10, 20, 12, 0, 0, DateTimeKind.Utc),
                Total = 89.50m,
                Entregado = true,
                ClienteId = clientes[2].Id,
                ProductoId = productos[2].Id
            },
            new()
            {
                FechaCompra = new DateTime(2026, 11, 2, 18, 45, 0, DateTimeKind.Utc),
                Total = 159.00m,
                Entregado = false,
                ClienteId = clientes[3].Id,
                ProductoId = productos[3].Id
            },
            new()
            {
                FechaCompra = new DateTime(2026, 11, 10, 9, 20, 0, DateTimeKind.Utc),
                Total = 44.95m,
                Entregado = true,
                ClienteId = clientes[0].Id,
                ProductoId = productos[4].Id
            },
            new()
            {
                FechaCompra = new DateTime(2026, 11, 15, 20, 5, 0, DateTimeKind.Utc),
                Total = 54.00m,
                Entregado = false,
                ClienteId = clientes[4].Id,
                ProductoId = productos[5].Id
            },
            new()
            {
                FechaCompra = new DateTime(2026, 11, 22, 14, 10, 0, DateTimeKind.Utc),
                Total = 25.00m,
                Entregado = false,
                ClienteId = clientes[5].Id,
                ProductoId = productos[6].Id
            }
        };
        context.Pedidos.AddRange(pedidos);
        context.SaveChanges();
    }
}