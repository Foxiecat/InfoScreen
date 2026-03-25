IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'RG15Db')
BEGIN
    CREATE DATABASE RG15Db
END
GO

USE RG15Db
GO

IF NOT EXISTS (SELECT name FROM sys.schemas WHERE name = 'RG15')
BEGIN
    EXEC('CREATE SCHEMA RG15')
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Firma' AND schema_id = SCHEMA_ID('RG15'))
BEGIN
    CREATE TABLE RG15.[Firma] (
        [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
        [Navn] nvarchar(255) NOT NULL,
        [Etasje] nvarchar(255) NOT NULL,
        [Info] nvarchar(max) NOT NULL,
        [Epost] nvarchar(255) NOT NULL,
        [Telefon] nvarchar(50) NOT NULL,
        [LogoData] varbinary(max) NOT NULL,
        [LogoType] nvarchar(100) NOT NULL,
        [LogoName] nvarchar(255) NOT NULL,
        [KartData] varbinary(max) NOT NULL,
        [KartType] nvarchar(100) NOT NULL,
        [KartName] nvarchar(255) NOT NULL,
        CONSTRAINT [PK_Firma] PRIMARY KEY ([Id])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Admin' AND schema_id = SCHEMA_ID('RG15'))
BEGIN
    CREATE TABLE RG15.[Admin] (
        [Id] uniqueidentifier NOT NULL DEFAULT NEWID(),
        [Name] nvarchar(255) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Admin] PRIMARY KEY ([Id])
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Firma_Navn')
BEGIN
    CREATE INDEX IX_Firma_Navn
    ON RG15.[Firma] ([Navn]);
END
GO
