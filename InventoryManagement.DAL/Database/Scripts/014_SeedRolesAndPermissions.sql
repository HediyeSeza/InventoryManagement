USE InventoryManagementDB;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @Roles TABLE
    (
        RoleName NVARCHAR(100) NOT NULL PRIMARY KEY,
        Description NVARCHAR(300) NULL
    );

    INSERT INTO @Roles (RoleName, Description)
    VALUES
        (N'SystemAdmin', N'Full access to system administration and business operations.'),
        (N'WarehouseManager', N'Manages warehouse operations and inventory documents.'),
        (N'WarehouseOperator', N'Creates and maintains warehouse inventory documents.'),
        (N'ProductionOperator', N'Manages production orders and requests material issue.'),
        (N'Accountant', N'Views inventory, production cost, and financial reports.');

    INSERT INTO dbo.Roles (RoleName, Description)
    SELECT source.RoleName, source.Description
    FROM @Roles AS source
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Roles AS existing
        WHERE existing.RoleName = source.RoleName
    );

    DECLARE @Permissions TABLE
    (
        PermissionCode NVARCHAR(100) NOT NULL PRIMARY KEY,
        PermissionName NVARCHAR(150) NOT NULL,
        Description NVARCHAR(300) NULL
    );

    INSERT INTO @Permissions (PermissionCode, PermissionName, Description)
    VALUES
        (N'categories.view', N'View categories', N'View category records.'),
        (N'categories.manage', N'Manage categories', N'Create, edit, and deactivate categories.'),
        (N'units.view', N'View units', N'View units of measurement.'),
        (N'units.manage', N'Manage units', N'Create, edit, and deactivate units.'),
        (N'products.view', N'View products', N'View product records and product stock thresholds.'),
        (N'products.manage', N'Manage products', N'Create, edit, and deactivate products.'),
        (N'suppliers.view', N'View suppliers', N'View supplier records.'),
        (N'suppliers.manage', N'Manage suppliers', N'Create, edit, and deactivate suppliers.'),
        (N'customers.view', N'View customers', N'View customer records.'),
        (N'customers.manage', N'Manage customers', N'Create, edit, and deactivate customers.'),
        (N'warehouses.view', N'View warehouses', N'View warehouse records and locations.'),
        (N'warehouses.manage', N'Manage warehouses', N'Create, edit, and deactivate warehouses.'),
        (N'inventory.entries.view', N'View inventory entries', N'View inventory entry documents.'),
        (N'inventory.entries.create', N'Create inventory entries', N'Create inventory entry documents.'),
        (N'inventory.entries.edit', N'Edit inventory entries', N'Edit draft inventory entry documents.'),
        (N'inventory.entries.confirm', N'Confirm inventory entries', N'Confirm inventory entry documents.'),
        (N'inventory.entries.cancel', N'Cancel inventory entries', N'Cancel confirmed inventory entry documents using the approved correction process.'),
        (N'inventory.exits.view', N'View inventory exits', N'View inventory exit documents.'),
        (N'inventory.exits.create', N'Create inventory exits', N'Create inventory exit documents, including production material issues.'),
        (N'inventory.exits.edit', N'Edit inventory exits', N'Edit draft inventory exit documents.'),
        (N'inventory.exits.confirm', N'Confirm inventory exits', N'Confirm inventory exit documents.'),
        (N'inventory.exits.cancel', N'Cancel inventory exits', N'Cancel confirmed inventory exit documents using the approved correction process.'),
        (N'production.orders.view', N'View production orders', N'View production orders and their operational details.'),
        (N'production.orders.create', N'Create production orders', N'Create production orders.'),
        (N'production.orders.edit', N'Edit production orders', N'Edit production orders that are eligible for editing.'),
        (N'production.orders.approve', N'Approve production orders', N'Approve production orders without automatically changing inventory.'),
        (N'production.orders.cancel', N'Cancel production orders', N'Cancel production orders using the approved process.'),
        (N'reports.inventory.view', N'View inventory reports', N'View current inventory and inventory by warehouse.'),
        (N'reports.movement.view', N'View movement reports', N'View inventory entry, exit, and product movement reports.'),
        (N'reports.production-cost.view', N'View production cost reports', N'View production material, operation, and total cost reports.'),
        (N'users.view', N'View users', N'View user accounts.'),
        (N'users.manage', N'Manage users', N'Create, edit, and deactivate user accounts.'),
        (N'roles.view', N'View roles', N'View roles and their assigned permissions.'),
        (N'roles.manage', N'Manage roles', N'Create, edit, and deactivate roles.'),
        (N'permissions.view', N'View permissions', N'View system permissions.'),
        (N'permissions.manage', N'Manage permissions', N'Manage permission definitions and role assignments.');

    INSERT INTO dbo.Permissions (PermissionCode, PermissionName, Description)
    SELECT source.PermissionCode, source.PermissionName, source.Description
    FROM @Permissions AS source
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Permissions AS existing
        WHERE existing.PermissionCode = source.PermissionCode
    );

    DECLARE @RolePermissionCodes TABLE
    (
        RoleName NVARCHAR(100) NOT NULL,
        PermissionCode NVARCHAR(100) NOT NULL,
        PRIMARY KEY (RoleName, PermissionCode)
    );

    -- SystemAdmin receives every permission defined by this seed.
    INSERT INTO @RolePermissionCodes (RoleName, PermissionCode)
    SELECT N'SystemAdmin', PermissionCode
    FROM @Permissions;

    INSERT INTO @RolePermissionCodes (RoleName, PermissionCode)
    VALUES
        (N'WarehouseManager', N'categories.view'),
        (N'WarehouseManager', N'categories.manage'),
        (N'WarehouseManager', N'units.view'),
        (N'WarehouseManager', N'units.manage'),
        (N'WarehouseManager', N'products.view'),
        (N'WarehouseManager', N'products.manage'),
        (N'WarehouseManager', N'suppliers.view'),
        (N'WarehouseManager', N'suppliers.manage'),
        (N'WarehouseManager', N'customers.view'),
        (N'WarehouseManager', N'customers.manage'),
        (N'WarehouseManager', N'warehouses.view'),
        (N'WarehouseManager', N'warehouses.manage'),
        (N'WarehouseManager', N'inventory.entries.view'),
        (N'WarehouseManager', N'inventory.entries.create'),
        (N'WarehouseManager', N'inventory.entries.edit'),
        (N'WarehouseManager', N'inventory.entries.confirm'),
        (N'WarehouseManager', N'inventory.entries.cancel'),
        (N'WarehouseManager', N'inventory.exits.view'),
        (N'WarehouseManager', N'inventory.exits.create'),
        (N'WarehouseManager', N'inventory.exits.edit'),
        (N'WarehouseManager', N'inventory.exits.confirm'),
        (N'WarehouseManager', N'inventory.exits.cancel'),
        (N'WarehouseManager', N'production.orders.view'),
        (N'WarehouseManager', N'reports.inventory.view'),
        (N'WarehouseManager', N'reports.movement.view'),
        (N'WarehouseManager', N'users.view'),
        (N'WarehouseManager', N'roles.view'),
        (N'WarehouseOperator', N'categories.view'),
        (N'WarehouseOperator', N'units.view'),
        (N'WarehouseOperator', N'products.view'),
        (N'WarehouseOperator', N'suppliers.view'),
        (N'WarehouseOperator', N'customers.view'),
        (N'WarehouseOperator', N'warehouses.view'),
        (N'WarehouseOperator', N'inventory.entries.view'),
        (N'WarehouseOperator', N'inventory.entries.create'),
        (N'WarehouseOperator', N'inventory.entries.edit'),
        (N'WarehouseOperator', N'inventory.exits.view'),
        (N'WarehouseOperator', N'inventory.exits.create'),
        (N'WarehouseOperator', N'inventory.exits.edit'),
        (N'WarehouseOperator', N'reports.inventory.view'),
        (N'WarehouseOperator', N'reports.movement.view'),
        (N'ProductionOperator', N'units.view'),
        (N'ProductionOperator', N'products.view'),
        (N'ProductionOperator', N'warehouses.view'),
        (N'ProductionOperator', N'inventory.exits.view'),
        (N'ProductionOperator', N'inventory.exits.create'),
        (N'ProductionOperator', N'inventory.exits.edit'),
        (N'ProductionOperator', N'production.orders.view'),
        (N'ProductionOperator', N'production.orders.create'),
        (N'ProductionOperator', N'production.orders.edit'),
        (N'ProductionOperator', N'reports.inventory.view'),
        (N'Accountant', N'categories.view'),
        (N'Accountant', N'units.view'),
        (N'Accountant', N'products.view'),
        (N'Accountant', N'suppliers.view'),
        (N'Accountant', N'customers.view'),
        (N'Accountant', N'warehouses.view'),
        (N'Accountant', N'inventory.entries.view'),
        (N'Accountant', N'inventory.exits.view'),
        (N'Accountant', N'production.orders.view'),
        (N'Accountant', N'reports.inventory.view'),
        (N'Accountant', N'reports.movement.view'),
        (N'Accountant', N'reports.production-cost.view');

    INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
    SELECT roleRow.RoleId, permissionRow.PermissionId
    FROM @RolePermissionCodes AS mapping
    INNER JOIN dbo.Roles AS roleRow
        ON roleRow.RoleName = mapping.RoleName
    INNER JOIN dbo.Permissions AS permissionRow
        ON permissionRow.PermissionCode = mapping.PermissionCode
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.RolePermissions AS existing
        WHERE existing.RoleId = roleRow.RoleId
          AND existing.PermissionId = permissionRow.PermissionId
    );

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
