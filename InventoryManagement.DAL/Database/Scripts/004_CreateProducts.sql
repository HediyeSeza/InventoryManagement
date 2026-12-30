USE InventoryManagementDB;
GO

CREATE TABLE Products
(
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductCode NVARCHAR(50) NOT NULL,
    ProductName NVARCHAR(150) NOT NULL,
    CategoryId INT NOT NULL,
    UnitId INT NOT NULL,
    Description NVARCHAR(500) NULL,
    MinStockLevel DECIMAL(18,3) NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT UQ_Products_ProductCode UNIQUE (ProductCode),

    CONSTRAINT FK_Products_Categories
        FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId),

    CONSTRAINT FK_Products_Units
        FOREIGN KEY (UnitId) REFERENCES Units(UnitId),

    CONSTRAINT CK_Products_MinStockLevel
        CHECK (MinStockLevel >= 0)
);
GO
