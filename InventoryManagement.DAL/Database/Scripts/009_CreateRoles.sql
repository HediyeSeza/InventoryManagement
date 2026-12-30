USE InventoryManagementDB;
GO

CREATE TABLE Roles
(
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL,
    IsActive BIT NOT NULL DEFAULT 1,

    CONSTRAINT UQ_Roles_RoleName UNIQUE (RoleName)
);
GO
