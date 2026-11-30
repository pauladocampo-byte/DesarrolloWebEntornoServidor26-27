IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Entradas] (
    [Id] int NOT NULL IDENTITY,
    [PrecioBase] decimal(6,2) NOT NULL,
    [TipoEntrada] nvarchar(8) NOT NULL,
    CONSTRAINT [PK_Entradas] PRIMARY KEY ([Id])
);

CREATE TABLE [Peliculas] (
    [Id] int NOT NULL IDENTITY,
    [Titulo] nvarchar(150) NOT NULL,
    [Descripcion] nvarchar(1000) NULL,
    [Genero] nvarchar(50) NOT NULL,
    [Anio] int NOT NULL,
    [Duracion] int NOT NULL,
    [Precio] decimal(6,2) NOT NULL,
    [Foto] varbinary(max) NULL,
    [FotoMimeType] nvarchar(max) NULL,
    CONSTRAINT [PK_Peliculas] PRIMARY KEY ([Id])
);

CREATE TABLE [Usuarios] (
    [Id] int NOT NULL IDENTITY,
    [NombreUsuario] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Rol] nvarchar(30) NOT NULL,
    CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id])
);

CREATE TABLE [Salas] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(50) NOT NULL,
    [Aforo] int NOT NULL,
    [PeliculaId] int NULL,
    CONSTRAINT [PK_Salas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Salas_Peliculas_PeliculaId] FOREIGN KEY ([PeliculaId]) REFERENCES [Peliculas] ([Id]) ON DELETE SET NULL
);

CREATE TABLE [Reservas] (
    [Id] int NOT NULL IDENTITY,
    [UsuarioId] int NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [Total] decimal(8,2) NOT NULL,
    CONSTRAINT [PK_Reservas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Reservas_Usuarios_UsuarioId] FOREIGN KEY ([UsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [DetallesReserva] (
    [Id] int NOT NULL IDENTITY,
    [ReservaId] int NOT NULL,
    [PeliculaId] int NOT NULL,
    [Cantidad] int NOT NULL,
    [EntradaId] int NULL,
    [PrecioUnitario] decimal(6,2) NOT NULL,
    CONSTRAINT [PK_DetallesReserva] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DetallesReserva_Entradas_EntradaId] FOREIGN KEY ([EntradaId]) REFERENCES [Entradas] ([Id]),
    CONSTRAINT [FK_DetallesReserva_Peliculas_PeliculaId] FOREIGN KEY ([PeliculaId]) REFERENCES [Peliculas] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_DetallesReserva_Reservas_ReservaId] FOREIGN KEY ([ReservaId]) REFERENCES [Reservas] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Anio', N'Descripcion', N'Duracion', N'Foto', N'FotoMimeType', N'Genero', N'Precio', N'Titulo') AND [object_id] = OBJECT_ID(N'[Peliculas]'))
    SET IDENTITY_INSERT [Peliculas] ON;
INSERT INTO [Peliculas] ([Id], [Anio], [Descripcion], [Duracion], [Foto], [FotoMimeType], [Genero], [Precio], [Titulo])
VALUES (1, 2024, N'Las emociones vuelven con nuevas aventuras.', 100, NULL, NULL, N'Animación', 8.5, N'Inside Out 2'),
(2, 2024, N'Paul Atreides y los Fremen en Arrakis.', 165, NULL, NULL, N'Ciencia ficción', 9.0, N'Dune: Parte Dos');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Anio', N'Descripcion', N'Duracion', N'Foto', N'FotoMimeType', N'Genero', N'Precio', N'Titulo') AND [object_id] = OBJECT_ID(N'[Peliculas]'))
    SET IDENTITY_INSERT [Peliculas] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Aforo', N'Nombre', N'PeliculaId') AND [object_id] = OBJECT_ID(N'[Salas]'))
    SET IDENTITY_INSERT [Salas] ON;
INSERT INTO [Salas] ([Id], [Aforo], [Nombre], [PeliculaId])
VALUES (3, 80, N'Sala 3', NULL),
(1, 120, N'Sala 1', 1),
(2, 100, N'Sala 2', 2);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Aforo', N'Nombre', N'PeliculaId') AND [object_id] = OBJECT_ID(N'[Salas]'))
    SET IDENTITY_INSERT [Salas] OFF;

CREATE INDEX [IX_DetallesReserva_EntradaId] ON [DetallesReserva] ([EntradaId]);

CREATE INDEX [IX_DetallesReserva_PeliculaId] ON [DetallesReserva] ([PeliculaId]);

CREATE INDEX [IX_DetallesReserva_ReservaId] ON [DetallesReserva] ([ReservaId]);

CREATE INDEX [IX_Reservas_UsuarioId] ON [Reservas] ([UsuarioId]);

CREATE INDEX [IX_Salas_PeliculaId] ON [Salas] ([PeliculaId]);

CREATE UNIQUE INDEX [IX_Usuarios_NombreUsuario] ON [Usuarios] ([NombreUsuario]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261118101930_Inicial2026', N'10.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261118102503_MigracionAjuste', N'10.0.0');

COMMIT;
GO

