-- =====================================================================
-- ShopEase - Lab 09 (Login, Registration, Roles and Security)
-- Database schema + seed data  |  SQL Server
-- Author: Sabit Uzzaman (25-63865-3), CSC 2210 OOP2, Section P
-- =====================================================================

IF DB_ID('ShopEaseDB') IS NULL
    CREATE DATABASE ShopEaseDB;
GO

USE ShopEaseDB;
GO

-- ---------------------------------------------------------------------
-- Users: every person who can log in (SuperAdmin, ShopOwner, Customer)
-- PasswordHash = SHA-256 of the password, lowercase hex (64 chars)
-- ---------------------------------------------------------------------
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) NOT NULL,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL,
    PasswordHash NVARCHAR(64)  NOT NULL,
    Email        NVARCHAR(100) NOT NULL,
    Phone        NVARCHAR(20)  NULL,
    Role         NVARCHAR(20)  NOT NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Status DEFAULT ('Active'),
    CreatedAt    DATETIME      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (GETDATE()),
    CONSTRAINT PK_Users          PRIMARY KEY CLUSTERED (UserId),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email    UNIQUE (Email),
    CONSTRAINT CK_Users_Role     CHECK (Role   IN ('SuperAdmin', 'ShopOwner', 'Customer')),
    CONSTRAINT CK_Users_Status   CHECK (Status IN ('Active', 'Pending', 'Suspended'))
);
GO

-- ---------------------------------------------------------------------
-- Shops: one shop per ShopOwner (UNIQUE OwnerId)
-- ---------------------------------------------------------------------
CREATE TABLE dbo.Shops (
    ShopId   INT IDENTITY(1,1) NOT NULL,
    OwnerId  INT NOT NULL,
    ShopName NVARCHAR(100) NOT NULL,
    Location NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Shops       PRIMARY KEY CLUSTERED (ShopId),
    CONSTRAINT UQ_Shops_Owner UNIQUE (OwnerId),
    CONSTRAINT FK_Shops_Users FOREIGN KEY (OwnerId) REFERENCES dbo.Users (UserId)
);
GO

-- ---------------------------------------------------------------------
-- Seed data: one user per role. Password for all three = 1234
-- (stored only as a SHA-256 hash, lowercase hex, same format as the C# code)
-- ---------------------------------------------------------------------
INSERT INTO dbo.Users (FullName, Username, PasswordHash, Email, Phone, Role, Status)
VALUES
('Platform Owner', 'admin', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2)),
 'admin@shopease.com', '01700000000', 'SuperAdmin', 'Active'),
('Karim Uddin',    'karim', LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2)),
 'karim@techzone.com', '01711111111', 'ShopOwner', 'Active'),
('Rafi Ahmed',     'rafi',  LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2)),
 'rafi@gmail.com', '01811111111', 'Customer', 'Active');
GO

INSERT INTO dbo.Shops (OwnerId, ShopName, Location)
SELECT UserId, 'TechZone', 'Dhaka' FROM dbo.Users WHERE Username = 'karim';
GO

-- Quick check
SELECT UserId, Username, FullName, Role, Status, PasswordHash FROM dbo.Users;
GO
