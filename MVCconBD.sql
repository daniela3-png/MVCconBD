USE [master]
GO

IF DB_ID('MVCconBD') IS NOT NULL
BEGIN
    ALTER DATABASE [MVCconBD] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [MVCconBD];
END
GO

CREATE DATABASE [MVCconBD]
GO

USE [MVCconBD]
GO

CREATE TABLE [dbo].[Pelicula](
    [Id] [int] NOT NULL PRIMARY KEY,
    [Titulo] [varchar](100) NOT NULL,
    [Anio] [date] NOT NULL,
    [Genero] [varchar](50) NOT NULL,
    [Recaudacion] [decimal](18, 2) NOT NULL,
    [Director] [varchar](100) NULL,
    [Sinopsis] [varchar](300) NULL,
    [Duracion] [int] NULL,
    [Calificacion] [decimal](3, 1) NULL
)
GO

INSERT INTO [dbo].[Pelicula] 
([Id], [Titulo], [Anio], [Genero], [Recaudacion], [Director], [Sinopsis], [Duracion], [Calificacion]) 
VALUES 
(1, 'Titanic', '1997-01-01', 'Romance', 22000000000.00, NULL, NULL, NULL, NULL),
(2, 'Avatar', '2009-08-21', 'Acción', 30000000000.00, NULL, 'pelicula de acción', NULL, 7.0)
GO
