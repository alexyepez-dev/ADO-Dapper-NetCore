CREATE DATABASE AdoDapperDB;
GO
USE [AdoDapperDb];
GO
CREATE TABLE [Product]
(
    [ProductId] INT IDENTITY(1,1) PRIMARY KEY,
    [Name] NVARCHAR(100) NOT NULL,
    [DESCRIPTION] NVARCHAR(3000) NOT NULL,
    [Price] DECIMAL(18,2) NOT NULL,
    [Status] NVARCHAR(100) NOT NULL,
);

SELECT *
FROM [Product];

INSERT INTO [Product]
    ([Name], [DESCRIPTION], [Price], [Status])
VALUES
    ('Laptop', 'Marca Genius, sencillo y cómodo para trabajar', 15.65, 'Active');
GO
INSERT INTO [Product]
    ([Name], [DESCRIPTION], [Price], [Status])
VALUES
    ('Mouse', 'Marca Logitech, resistente a 30 clicks por segundo', 17.99, 'Active');
GO

CREATE PROCEDURE [sp_GetAllProducts]
AS
BEGIN
    SELECT [ProductId], [Name], [Description], [Price], [Status]
    FROM [Product]
    WHERE [Status] = 'Active';
END;
GO
CREATE PROCEDURE [sp_GetProductById]
    @ProductId INT
AS
BEGIN
    SELECT [ProductId], [Name], [Description], [Price], [Status]
    FROM [Product]
    WHERE [ProductId] = @ProductId
END;
GO
CREATE PROCEDURE [sp_CreateProduct]
    @Name NVARCHAR(100),
    @Description NVARCHAR(3000),
    @Price DECIMAL(18,2)
AS
BEGIN
    INSERT INTO Product
        ([Name], [Description], [Price], [Status])
    VALUES
        (@Name, @Description, @Price, 'Active');

    SELECT CAST(SCOPE_IDENTITY() as int);
END;
GO
CREATE PROCEDURE [sp_UpdateProduct]
    @ProductId INT,
    @Name NVARCHAR(100),
    @Description NVARCHAR(3000),
    @Price DECIMAL(18,2),
    @Status NVARCHAR(100)
AS
BEGIN
    Update [Product]
    SET [Name] = @Name, 
        [Description] = @Description, 
        [Price] = @Price, 
        [Status] = @Status
    WHERE ProductId = @ProductId
END;
GO
CREATE PROCEDURE [sp_DeleteProduct]
    @ProductId INT
AS
BEGIN
    DELETE FROM Product
    WHERE ProductId = @ProductId
END;