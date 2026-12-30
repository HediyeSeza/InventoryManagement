USE InventoryManagementDB;
GO

CREATE TABLE Warehouses
(
    WarehouseId INT IDENTITY(1,1) PRIMARY KEY,
    WarehouseCode NVARCHAR(30) NOT NULL,
    WarehouseName NVARCHAR(150) NOT NULL,
    Location NVARCHAR(250) NULL,
    Description NVARCHAR(500) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT UQ_Warehouses_WarehouseCode UNIQUE (WarehouseCode)
);
GO
