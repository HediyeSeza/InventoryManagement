USE InventoryManagementDB;
GO

CREATE TABLE Customers
(
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerCode NVARCHAR(30) NOT NULL,
    CustomerName NVARCHAR(150) NOT NULL,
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

    CONSTRAINT UQ_Customers_CustomerCode UNIQUE (CustomerCode),
    CONSTRAINT CK_Customers_PartyType CHECK (PartyType IN (1, 2))
);
GO
