USE InventoryManagementDB;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    CREATE TABLE dbo.StockDocuments
    (
        DocumentId INT IDENTITY(1,1) NOT NULL,
        DocumentNumber NVARCHAR(50) NOT NULL,
        DocumentType NVARCHAR(3) NOT NULL,
        DocumentDate DATETIME2 NOT NULL,
        WarehouseId INT NOT NULL,
        SupplierId INT NULL,
        CustomerId INT NULL,
        UserId INT NOT NULL,
        Description NVARCHAR(500) NULL,
        Status NVARCHAR(20) NOT NULL,
        CreatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_StockDocuments_CreatedAt DEFAULT SYSDATETIME(),

        CONSTRAINT PK_StockDocuments PRIMARY KEY (DocumentId),
        CONSTRAINT UQ_StockDocuments_DocumentNumber UNIQUE (DocumentNumber),
        CONSTRAINT CK_StockDocuments_DocumentType
            CHECK (DocumentType IN (N'IN', N'OUT')),
        CONSTRAINT CK_StockDocuments_Status
            CHECK (Status IN (N'Draft', N'Confirmed', N'Cancelled')),
        CONSTRAINT CK_StockDocuments_PartyByDocumentType
            CHECK
            (
                (DocumentType = N'IN' AND SupplierId IS NOT NULL AND CustomerId IS NULL)
                OR
                (DocumentType = N'OUT' AND CustomerId IS NOT NULL AND SupplierId IS NULL)
            ),
        CONSTRAINT FK_StockDocuments_Warehouses
            FOREIGN KEY (WarehouseId) REFERENCES dbo.Warehouses(WarehouseId),
        CONSTRAINT FK_StockDocuments_Suppliers
            FOREIGN KEY (SupplierId) REFERENCES dbo.Suppliers(SupplierId),
        CONSTRAINT FK_StockDocuments_Customers
            FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(CustomerId),
        CONSTRAINT FK_StockDocuments_Users
            FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.StockDocumentItems
    (
        DocumentItemId INT IDENTITY(1,1) NOT NULL,
        DocumentId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity DECIMAL(18,3) NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        Discount DECIMAL(18,2) NOT NULL
            CONSTRAINT DF_StockDocumentItems_Discount DEFAULT (0),
        TotalPrice AS CONVERT(DECIMAL(18,2), (Quantity * UnitPrice) - Discount) PERSISTED,

        CONSTRAINT PK_StockDocumentItems PRIMARY KEY (DocumentItemId),
        CONSTRAINT UQ_StockDocumentItems_Document_Product UNIQUE (DocumentId, ProductId),
        CONSTRAINT CK_StockDocumentItems_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_StockDocumentItems_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT CK_StockDocumentItems_Discount CHECK (Discount >= 0),
        CONSTRAINT CK_StockDocumentItems_DiscountLimit CHECK (Discount <= Quantity * UnitPrice),
        CONSTRAINT FK_StockDocumentItems_StockDocuments
            FOREIGN KEY (DocumentId) REFERENCES dbo.StockDocuments(DocumentId),
        CONSTRAINT FK_StockDocumentItems_Products
            FOREIGN KEY (ProductId) REFERENCES dbo.Products(ProductId)
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
