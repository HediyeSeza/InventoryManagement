USE InventoryManagementDB;
GO

CREATE TABLE Permissions
(
    PermissionId INT IDENTITY(1,1) PRIMARY KEY,
    PermissionCode NVARCHAR(100) NOT NULL,
    PermissionName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(300) NULL,

    CONSTRAINT UQ_Permissions_PermissionCode UNIQUE (PermissionCode)
);
GO
