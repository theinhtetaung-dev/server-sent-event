CREATE DATABASE SSEDB;
GO

USE SSEDB;
GO

CREATE TABLE dbo.Tbl_Products (
    product_id INT IDENTITY(1,1) NOT NULL,
    product_name NVARCHAR(100) NOT NULL,
    description NVARCHAR(500) NULL,
    price DECIMAL(18,2) NOT NULL,
    stock_quantity INT NOT NULL,
    created_at DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    updated_at DATETIME2 NULL,
    CONSTRAINT PK_Tbl_Products PRIMARY KEY CLUSTERED (product_id ASC)
);
GO