CREATE DATABASE ProductCatalogDB;
GO
USE ProductCatalogDB;
GO

CREATE TABLE Users (
    UserName VARCHAR(225) PRIMARY KEY,
    PasswordHash VARCHAR(225) NOT NULL
);
GO

CREATE TABLE Products (
    ID VARCHAR(50) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL,
    Unit NVARCHAR(36) NOT NULL
);
GO

ALTER TABLE Products
ADD CONSTRAINT ck_ValidNumber CHECK (Quantity >= 0 AND UnitPrice >= 0);
GO

INSERT INTO Users (UserName, PasswordHash)
VALUES ('admin', '123456');
GO

INSERT INTO Products (ID, Name, Quantity, UnitPrice, Unit)
VALUES 
    ('SP001', N'Timemore C5 ESP Coffee Grinder', 100, 1600000, N'Cái'),
    ('SP002', N'Gemilai Espresso Maker', 50, 10000000, N'Cái'),
    ('SP003', N'V60 Pour over paper filter', 1000, 50000, N'Hộp');
GO

SELECT * FROM Users
SELECT * FROM Products

