-- Memory Cards database schema (SQL Server / LocalDB)
-- The application creates this database and the tables automatically on first run;
-- this script is provided for manual setup and inspection.

IF DB_ID(N'MemoryCardsDb') IS NULL
    CREATE DATABASE [MemoryCardsDb];
GO

USE [MemoryCardsDb];
GO

IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users
(
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash NVARCHAR(128) NOT NULL,
    CreatedAt    DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

IF OBJECT_ID('dbo.GameResults', 'U') IS NULL
CREATE TABLE dbo.GameResults
(
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    UserId   INT      NOT NULL FOREIGN KEY REFERENCES dbo.Users(Id),
    Level    INT      NOT NULL,
    Score    INT      NOT NULL,
    Moves    INT      NOT NULL,
    Seconds  INT      NOT NULL,
    PlayedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO
