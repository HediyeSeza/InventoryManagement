USE InventoryManagementDB;
GO

/*
    Adds the database objects used by authentication, first administrator setup, and audit logging.

    Running the script again:
      - Every object exists and is valid: prints a message and changes nothing.
      - No object exists:                 installs everything in one transaction.
      - Any other state:                  raises error 51002, lists the problems, and changes nothing.

    MustChangePassword:
      - The default is 1, so every new user must replace the password set by an administrator.
      - The first administrator chooses the password personally, so that insert sets 0 explicitly.

    Audit log limits:
      - TR_AuditLogs_AppendOnly blocks ordinary UPDATE and DELETE statements.
      - It does not stop db_owner or sysadmin, who can disable the trigger, or truncate or drop the table.
      - MachineName is supplied by the client and is not proof of identity.
*/

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Only one session can check and install at a time.
    DECLARE @LockResult INT;
    EXEC @LockResult = sys.sp_getapplock
        @Resource = N'InventoryManagement.Migration016',
        @LockMode = N'Exclusive',
        @LockOwner = N'Transaction',
        @LockTimeout = 10000;

    IF @LockResult < 0
        THROW 51000, N'Another session is running migration 016. Try again later.', 1;

    IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
        THROW 51001, N'dbo.Users was not found. Check the selected database and run the earlier scripts first.', 1;

    -- 1. Describe the expected objects.
    DECLARE @Columns TABLE
    (
        TableName NVARCHAR(128) NOT NULL,
        ColumnName NVARCHAR(128) NOT NULL,
        TypeName NVARCHAR(128) NOT NULL,
        MaxLength SMALLINT NULL,            -- In bytes, for NVARCHAR only.
        IsNullable BIT NOT NULL,
        PRIMARY KEY (TableName, ColumnName)
    );

    INSERT INTO @Columns (TableName, ColumnName, TypeName, MaxLength, IsNullable)
    VALUES
        (N'Users', N'MustChangePassword', N'bit', NULL, 0),
        (N'Users', N'FailedLoginCount', N'int', NULL, 0),
        (N'Users', N'LockoutEndAt', N'datetime2', NULL, 1),
        (N'SystemSetup', N'SetupId', N'tinyint', NULL, 0),
        (N'SystemSetup', N'FirstAdminUserId', N'int', NULL, 0),
        (N'SystemSetup', N'CompletedAt', N'datetime2', NULL, 0),
        (N'AuditLogs', N'AuditLogId', N'bigint', NULL, 0),
        (N'AuditLogs', N'OccurredAt', N'datetime2', NULL, 0),
        (N'AuditLogs', N'ActorUserId', N'int', NULL, 1),
        (N'AuditLogs', N'ActorUsername', N'nvarchar', 100, 1),
        (N'AuditLogs', N'Action', N'nvarchar', 100, 0),
        (N'AuditLogs', N'Succeeded', N'bit', NULL, 0),
        (N'AuditLogs', N'EntityType', N'nvarchar', 100, 1),
        (N'AuditLogs', N'EntityId', N'int', NULL, 1),
        (N'AuditLogs', N'Details', N'nvarchar', 4000, 1),
        (N'AuditLogs', N'MachineName', N'nvarchar', 256, 1),
        (N'AuditLogs', N'DatabaseLogin', N'nvarchar', 256, 0);

    DECLARE @Objects TABLE
    (
        ObjectName NVARCHAR(128) NOT NULL PRIMARY KEY,
        ObjectType NVARCHAR(2) NOT NULL,    -- U: table, D: default, C: check, PK, F: foreign key, TR: trigger.
        ParentName NVARCHAR(128) NULL
    );

    INSERT INTO @Objects (ObjectName, ObjectType, ParentName)
    VALUES
        (N'SystemSetup', N'U', NULL),
        (N'AuditLogs', N'U', NULL),
        (N'DF_Users_MustChangePassword', N'D', N'Users'),
        (N'DF_Users_FailedLoginCount', N'D', N'Users'),
        (N'CK_Users_FailedLoginCount', N'C', N'Users'),
        (N'PK_SystemSetup', N'PK', N'SystemSetup'),
        (N'CK_SystemSetup_SingleRow', N'C', N'SystemSetup'),
        (N'DF_SystemSetup_CompletedAt', N'D', N'SystemSetup'),
        (N'FK_SystemSetup_Users', N'F', N'SystemSetup'),
        (N'PK_AuditLogs', N'PK', N'AuditLogs'),
        (N'DF_AuditLogs_OccurredAt', N'D', N'AuditLogs'),
        (N'DF_AuditLogs_MachineName', N'D', N'AuditLogs'),
        (N'DF_AuditLogs_DatabaseLogin', N'D', N'AuditLogs'),
        (N'FK_AuditLogs_Users', N'F', N'AuditLogs'),
        (N'TR_AuditLogs_AppendOnly', N'TR', N'AuditLogs');

    -- 2. Compare the expected objects with the database.
    DECLARE @Checks TABLE
    (
        CheckName NVARCHAR(260) NOT NULL PRIMARY KEY,
        IsPresent BIT NOT NULL,
        IsValid BIT NOT NULL
    );

    INSERT INTO @Checks (CheckName, IsPresent, IsValid)
    SELECT
        expected.TableName + N'.' + expected.ColumnName,
        CASE WHEN actual.column_id IS NULL THEN 0 ELSE 1 END,
        CASE
            WHEN TYPE_NAME(actual.user_type_id) COLLATE DATABASE_DEFAULT = expected.TypeName COLLATE DATABASE_DEFAULT
             AND actual.is_nullable = expected.IsNullable
             AND (expected.MaxLength IS NULL OR actual.max_length = expected.MaxLength)
            THEN 1 ELSE 0
        END
    FROM @Columns AS expected
    LEFT JOIN sys.columns AS actual
        ON actual.object_id = OBJECT_ID(N'dbo.' + expected.TableName, N'U')
       AND actual.name COLLATE DATABASE_DEFAULT = expected.ColumnName COLLATE DATABASE_DEFAULT;

    INSERT INTO @Checks (CheckName, IsPresent, IsValid)
    SELECT
        expected.ObjectName,
        CASE WHEN actual.object_id IS NULL THEN 0 ELSE 1 END,
        CASE
            WHEN actual.type COLLATE DATABASE_DEFAULT = expected.ObjectType COLLATE DATABASE_DEFAULT
             AND (expected.ParentName IS NULL
                  OR actual.parent_object_id = OBJECT_ID(N'dbo.' + expected.ParentName, N'U'))
             AND COALESCE(checkConstraint.is_disabled, foreignKey.is_disabled, tableTrigger.is_disabled, 0) = 0
            THEN 1 ELSE 0
        END
    FROM @Objects AS expected
    LEFT JOIN sys.objects AS actual
        ON actual.object_id = OBJECT_ID(N'dbo.' + expected.ObjectName)
    LEFT JOIN sys.check_constraints AS checkConstraint ON checkConstraint.object_id = actual.object_id
    LEFT JOIN sys.foreign_keys AS foreignKey ON foreignKey.object_id = actual.object_id
    LEFT JOIN sys.triggers AS tableTrigger ON tableTrigger.object_id = actual.object_id;

    INSERT INTO @Checks (CheckName, IsPresent, IsValid)
    SELECT
        expected.IndexName,
        CASE WHEN actual.index_id IS NULL THEN 0 ELSE 1 END,
        CASE WHEN actual.is_disabled = 0 THEN 1 ELSE 0 END
    FROM (VALUES (N'IX_AuditLogs_OccurredAt'), (N'IX_AuditLogs_Actor')) AS expected (IndexName)
    LEFT JOIN sys.indexes AS actual
        ON actual.object_id = OBJECT_ID(N'dbo.AuditLogs', N'U')
       AND actual.name COLLATE DATABASE_DEFAULT = expected.IndexName COLLATE DATABASE_DEFAULT;

    -- The security meaning of this default matters, so its value is checked as well.
    UPDATE @Checks
    SET IsValid = 0
    WHERE CheckName = N'DF_Users_MustChangePassword'
      AND NOT EXISTS
      (
          SELECT 1
          FROM sys.default_constraints
          WHERE object_id = OBJECT_ID(N'dbo.DF_Users_MustChangePassword', N'D')
            AND parent_column_id = COLUMNPROPERTY(OBJECT_ID(N'dbo.Users', N'U'), N'MustChangePassword', 'ColumnId')
            AND REPLACE(REPLACE(definition, N'(', N''), N')', N'') = N'1'
      );

    -- 3. Decide what to do.
    IF NOT EXISTS (SELECT 1 FROM @Checks WHERE IsPresent = 0 OR IsValid = 0)
    BEGIN
        COMMIT TRANSACTION;
        PRINT N'Migration 016 is already installed. No changes were made.';
        RETURN;
    END;

    IF EXISTS (SELECT 1 FROM @Checks WHERE IsPresent = 1)
    BEGIN
        DECLARE @Problems NVARCHAR(1800) =
            STUFF(
                (
                    SELECT N', ' + CheckName + CASE WHEN IsPresent = 0 THEN N' (missing)' ELSE N' (invalid)' END
                    FROM @Checks
                    WHERE IsPresent = 0 OR IsValid = 0
                    ORDER BY CheckName
                    FOR XML PATH(N'')
                ), 1, 2, N'');
        DECLARE @Message NVARCHAR(2048) =
            N'Migration 016 is only partly installed. No changes were made. Problems: ' + @Problems;

        THROW 51002, @Message, 1;
    END;

    -- 4. Install everything.
    ALTER TABLE dbo.Users ADD
        MustChangePassword BIT NOT NULL
            CONSTRAINT DF_Users_MustChangePassword DEFAULT (1),
        FailedLoginCount INT NOT NULL
            CONSTRAINT DF_Users_FailedLoginCount DEFAULT (0)
            CONSTRAINT CK_Users_FailedLoginCount CHECK (FailedLoginCount >= 0),
        LockoutEndAt DATETIME2 NULL;

    CREATE TABLE dbo.SystemSetup
    (
        SetupId TINYINT NOT NULL,
        FirstAdminUserId INT NOT NULL,
        CompletedAt DATETIME2 NOT NULL
            CONSTRAINT DF_SystemSetup_CompletedAt DEFAULT SYSDATETIME(),

        CONSTRAINT PK_SystemSetup PRIMARY KEY (SetupId),
        CONSTRAINT CK_SystemSetup_SingleRow CHECK (SetupId = 1),
        CONSTRAINT FK_SystemSetup_Users
            FOREIGN KEY (FirstAdminUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE TABLE dbo.AuditLogs
    (
        AuditLogId BIGINT IDENTITY(1,1) NOT NULL,
        OccurredAt DATETIME2 NOT NULL
            CONSTRAINT DF_AuditLogs_OccurredAt DEFAULT SYSDATETIME(),
        ActorUserId INT NULL,
        ActorUsername NVARCHAR(50) NULL,
        Action NVARCHAR(50) NOT NULL,
        Succeeded BIT NOT NULL,
        EntityType NVARCHAR(50) NULL,
        EntityId INT NULL,
        Details NVARCHAR(2000) NULL,
        MachineName NVARCHAR(128) NULL
            CONSTRAINT DF_AuditLogs_MachineName DEFAULT HOST_NAME(),
        DatabaseLogin NVARCHAR(128) NOT NULL
            CONSTRAINT DF_AuditLogs_DatabaseLogin DEFAULT ORIGINAL_LOGIN(),

        CONSTRAINT PK_AuditLogs PRIMARY KEY (AuditLogId),
        CONSTRAINT FK_AuditLogs_Users
            FOREIGN KEY (ActorUserId) REFERENCES dbo.Users(UserId)
    );

    CREATE INDEX IX_AuditLogs_OccurredAt ON dbo.AuditLogs (OccurredAt);
    CREATE INDEX IX_AuditLogs_Actor ON dbo.AuditLogs (ActorUserId, OccurredAt);

    -- CREATE TRIGGER needs its own batch. EXEC provides one inside the same transaction.
    EXEC (N'
        CREATE TRIGGER dbo.TR_AuditLogs_AppendOnly
        ON dbo.AuditLogs
        INSTEAD OF UPDATE, DELETE
        AS
        BEGIN
            SET NOCOUNT ON;
            THROW 51010, N''Audit log records cannot be changed or deleted.'', 1;
        END;');

    COMMIT TRANSACTION;
    PRINT N'Migration 016 was installed successfully.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
