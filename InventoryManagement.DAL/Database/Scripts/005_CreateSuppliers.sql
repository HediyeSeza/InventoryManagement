USE InventoryManagementDB;
GO

CREATE TABLE Suppliers
(
    SupplierId INT IDENTITY(1,1) PRIMARY KEY,
    SupplierCode NVARCHAR(30) NOT NULL,
    SupplierName NVARCHAR(150) NOT NULL,
    PartyType TINYINT NOT NULL,
    NationalId NVARCHAR(20) NULL,
    EconomicCode NVARCHAR(20) NULL,
    Phone NVARCHAR(20) NULL,
    Mobile NVARCHAR(20) NULL,
    Email NVARCHAR(150) NULL,
    Address NVARCHAR(500) NULL,
    Description NVARCHAR(500) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT UQ_Suppliers_SupplierCode UNIQUE (SupplierCode),
    CONSTRAINT CK_Suppliers_PartyType CHECK (PartyType IN (1, 2))
);
GO
