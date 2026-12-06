USE WarmatDB;
GO

IF NOT EXISTS (SELECT 1 FROM Disciplinas)
BEGIN
    INSERT INTO Disciplinas (Nombre, Descripcion) VALUES
    ('MMA', 'Artes marciales mixtas combinando golpeo y lucha en suelo.'),
    ('Brazilian Jiu-Jitsu', 'Arte marcial centrado en el combate en suelo, palancas y estrangulaciones.'),
    ('Muay Thai', 'Boxeo tailandés con uso de puños, codos, rodillas y tibias.'),
    ('Boxeo', 'Deporte de combate centrado exclusivamente en técnicas de golpeo con puños.'),
    ('Grappling', 'Lucha sin kimono (No-Gi) enfocada en derribos, control y sumisiones.'),
    ('Kickboxing', 'Deporte de combate que combina técnicas de boxeo con patadas.');

    INSERT INTO Marcas (Nombre, Pais) VALUES
    ('Venum', 'Francia'),
    ('Fairtex', 'Tailandia'),
    ('Hayabusa', 'Canadá'),
    ('Everlast', 'Estados Unidos'),
    ('Twins Special', 'Tailandia'),
    ('Tatami Fightwear', 'Reino Unido');

    INSERT INTO Productos (Nombre, Talla, Precio, Stock, EsHomologado, DisciplinaId, MarcaId) VALUES
    ('Guantillas MMA Challenger 4oz', 'M', 49.99, 25, 1, 1, 1),
    ('Kimono BJJ Nova Absolute', 'A2', 109.90, 14, 1, 2, 6),
    ('Espinilleras Muay Thai SP5', 'L', 89.50, 18, 1, 3, 2),
    ('Guantes de Boxeo T3 14oz', '14oz', 159.00, 9, 1, 4, 3),
    ('Rashguard Manga Larga No-Gi', 'L', 44.95, 30, 0, 5, 1),
    ('Shorts Kickboxing Pro Satin', 'M', 54.00, 20, 0, 6, 5),
    ('Vendas de Boxeo 4.5m', 'Única', 12.50, 60, 1, 4, 4);

    INSERT INTO Clientes (Nombre, Email, FechaNacimiento, EsCompetidor) VALUES
    ('Ilia Navarro', 'ilia.navarro@warmat.es', '1997-01-21', 1),
    ('Laura Mendoza', 'laura.mendoza@warmat.es', '1995-06-14', 1),
    ('Carlos Ruiz', 'carlos.ruiz@warmat.es', '1990-11-03', 0),
    ('Marta Serrano', 'marta.serrano@warmat.es', '2001-04-28', 1),
    ('Javier López', 'javier.lopez@warmat.es', '1988-09-17', 0),
    ('Sofía Domínguez', 'sofia.dominguez@warmat.es', '1999-12-08', 0);

    INSERT INTO Pedidos (FechaCompra, Total, Entregado, ClienteId, ProductoId) VALUES
    ('2026-10-05T10:30:00', 49.99, 1, 1, 1),
    ('2026-10-12T16:15:00', 109.90, 1, 2, 2),
    ('2026-10-20T12:00:00', 89.50, 1, 3, 3),
    ('2026-11-02T18:45:00', 159.00, 0, 4, 4),
    ('2026-11-10T09:20:00', 44.95, 1, 1, 5),
    ('2026-11-15T20:05:00', 54.00, 0, 5, 6),
    ('2026-11-22T14:10:00', 25.00, 0, 6, 7);
END
GO
