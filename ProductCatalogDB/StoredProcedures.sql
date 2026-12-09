USE ProductCatalogDB 
GO

CREATE PROC sp_GetAllProducts
AS
BEGIN
    SELECT * FROM Products
END
GO

CREATE PROC sp_InsertProduct
    @Id varchar(20),
    @Name nvarchar(100),
    @Quantity int,
    @UnitPrice real, 
    @Unit nvarchar(50)
AS
BEGIN
    INSERT INTO Products (Id, Name, Quantity, UnitPrice, Unit)
    VALUES (@Id, @Name, @Quantity, @UnitPrice, @Unit)
END
GO

CREATE PROC sp_DeleteProduct
    @Id varchar(20)
AS
BEGIN
    DELETE FROM Products
    WHERE Id = @Id
END
GO

CREATE PROC sp_UpdateProduct
    @Id varchar(20),
    @Name nvarchar(100),
    @Quantity int,
    @UnitPrice real,
    @Unit nvarchar(50)
AS
BEGIN
    UPDATE Products
    SET Name = @Name,
        Quantity = @Quantity,
        UnitPrice = @UnitPrice,
        Unit = @Unit
    WHERE Id = @Id
END
GO

CREATE PROC sp_SearchProductByName
    @Name nvarchar(100)
AS
BEGIN
    SELECT * FROM Products
    WHERE Name LIKE N'%' + @Name + N'%'
END
GO

CREATE PROC sp_CheckProductExists
    @Id varchar(20)
AS
BEGIN
    SELECT * FROM Products
    WHERE Id = @Id
END
GO

USE ProductCatalogDB;
SELECT * FROM sys.tables; -- Xem tên bảng thật dưới DB là Products hay Product
EXEC sp_helptext 'sp_GetAllProducts'; -- Xem nội dung thật đang lưu trong DB