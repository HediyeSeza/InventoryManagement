USE InventoryManagementDB;
GO

CREATE TABLE UserWarehouses
(
    UserId INT NOT NULL,
    WarehouseId INT NOT NULL,
    AssignedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),

    CONSTRAINT PK_UserWarehouses PRIMARY KEY (UserId, WarehouseId),
    CONSTRAINT FK_UserWarehouses_Users FOREIGN KEY (UserId)
        REFERENCES Users(UserId),
    CONSTRAINT FK_UserWarehouses_Warehouses FOREIGN KEY (WarehouseId)
        REFERENCES Warehouses(WarehouseId)
);
GO
