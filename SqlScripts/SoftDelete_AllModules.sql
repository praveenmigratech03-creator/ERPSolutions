/* ============================================================================
   Retained deletion archive for every module that can delete data.

   The ERP never loses a deleted record again. A DELETE trigger on each master
   table copies the complete row (as JSON) into dbo.RecordArchive before the
   row leaves the live table, together with the module name, record id, a
   readable label and when/who deleted it. Administrators and SuperAdmins read
   those rows from the "Deleted Records" viewer.

   Existing modules that already soft delete (enquiry, registration, admission,
   leaves, gate pass, circular templates) keep their IsDeleted flag and are
   matched by the same viewer - this script only adds coverage for modules that
   still physically deleted rows.

   Safe to run again: tables that already have the archive trigger are skipped.
   ============================================================================ */
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.RecordArchive', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RecordArchive
    (
        ArchiveID   BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RecordArchive PRIMARY KEY,
        SchoolID    INT NULL,
        Module      NVARCHAR(100) NOT NULL,
        RecordID    NVARCHAR(100) NULL,
        RecordLabel NVARCHAR(400) NULL,
        RecordJson  NVARCHAR(MAX) NULL,
        DeletedBy   NVARCHAR(256) NULL,
        DeletedOn   DATETIME NOT NULL CONSTRAINT DF_RecordArchive_DeletedOn DEFAULT (GETDATE()),
        DeleteReason NVARCHAR(500) NULL
    );

    CREATE INDEX IX_RecordArchive_Module_DeletedOn
        ON dbo.RecordArchive (Module, DeletedOn DESC);
END
GO

DECLARE @map TABLE (TableName SYSNAME NOT NULL PRIMARY KEY, Module NVARCHAR(100) NOT NULL);

INSERT INTO @map (TableName, Module) VALUES
    ('LastSchoolData',              N'Student History'),
    ('SiblingData',                 N'Sibling'),
    ('BloodGroup',                  N'Blood Group'),
    ('Category',                    N'Category'),
    ('City',                        N'City'),
    ('AdmissionCategory',           N'Admission Category'),
    ('Board',                       N'Board'),
    ('Class',                       N'Class'),
    ('HouseMaster',                 N'House'),
    ('AspnetPermissions',           N'Permission'),
    ('ReligionMaster',              N'Religion'),
    ('AspNetRoles',                 N'Role'),
    ('Section',                     N'Section'),
    ('SessionMaster',               N'Session'),
    ('Stream',                      N'Stream'),
    ('TitleMaster',                 N'Title'),
    ('Country',                     N'Country'),
    ('DocumentConfig',              N'Document Config'),
    ('DocumentType',                N'Document Type'),
    ('TransactionLog',              N'Fee Transaction Log'),
    ('Occupation',                  N'Occupation'),
    ('PickupPoint',                 N'Pickup Point'),
    ('Qualification',               N'Qualification'),
    ('RouteMaster',                 N'Route'),
    ('State',                       N'State'),
    ('RouteDetails',                N'Transport Stop'),
    ('ConcessionPolicyDetail',      N'Concession Policy'),
    ('VehicleMaster',               N'Vehicle'),
    ('VehicleDocuments',            N'Vehicle Document'),
    ('Wing',                        N'Wing'),
    ('SectionAllocation',           N'Section Allocation');

DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT TableName, Module FROM @map WHERE OBJECT_ID(TableName, 'U') IS NOT NULL ORDER BY TableName;

DECLARE @t SYSNAME, @module NVARCHAR(100);
DECLARE @pkCols NVARCHAR(MAX), @pkJoin NVARCHAR(MAX), @pkExpr NVARCHAR(MAX);
DECLARE @labelCol SYSNAME, @labelExpr NVARCHAR(MAX);
DECLARE @schoolCol SYSNAME, @schoolExpr NVARCHAR(MAX);
DECLARE @jsonExpr NVARCHAR(MAX), @rowSelect NVARCHAR(MAX);
DECLARE @triggerName SYSNAME, @sql NVARCHAR(MAX);

OPEN cur;
FETCH NEXT FROM cur INTO @t, @module;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @triggerName = N'TR_Archive_' + @t;
    SET @pkCols = NULL;
    SET @pkJoin = NULL;
    SET @labelCol = NULL;
    SET @schoolCol = NULL;

    -- Existing trigger with the same name? Skip (the script has run before).
    IF OBJECT_ID(N'dbo.' + @triggerName, 'TR') IS NOT NULL
    BEGIN
        FETCH NEXT FROM cur INTO @t, @module;
        CONTINUE;
    END

    -- Primary key columns, in key order.
    SELECT @pkCols = STRING_AGG(QUOTENAME(c.name), ',') WITHIN GROUP (ORDER BY ic.key_ordinal)
    FROM sys.indexes i
    INNER JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE i.object_id = OBJECT_ID(@t) AND i.is_primary_key = 1;

    IF @pkCols IS NULL
        SELECT TOP 1 @pkCols = QUOTENAME(name)
        FROM sys.columns WHERE object_id = OBJECT_ID(@t) AND is_identity = 1;

    IF @pkCols IS NULL
        SELECT TOP 1 @pkCols = QUOTENAME(name)
        FROM sys.columns WHERE object_id = OBJECT_ID(@t) ORDER BY column_id;

    -- Join expression that finds the same row inside the "deleted" pseudo table.
    SET @pkJoin = N'';
    SELECT @pkJoin = @pkJoin + CASE WHEN @pkJoin = N'' THEN N'' ELSE N' AND ' END +
                     N'd2.' + QUOTENAME(c.name) + N' = d.' + QUOTENAME(c.name)
    FROM sys.indexes i
    INNER JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    INNER JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE i.object_id = OBJECT_ID(@t) AND i.is_primary_key = 1;

    IF @pkJoin = N''
    BEGIN
        -- No primary key: fall back to the single identity/first column.
        SET @pkJoin = N'd2.' + @pkCols + N' = d.' + @pkCols;
    END

    SET @pkExpr = N'CONVERT(NVARCHAR(100), d.' + @pkCols + N')';

    -- A readable label: the first name/title/number-like text column.
    SELECT TOP 1 @labelCol = c.name
    FROM sys.columns c
    INNER JOIN sys.types ty ON ty.user_type_id = c.user_type_id
    WHERE c.object_id = OBJECT_ID(@t)
      AND ty.name IN ('nvarchar','varchar','nchar','char')
      AND (c.name LIKE '%Name%' OR c.name LIKE '%Title%' OR c.name LIKE '%No%' OR c.name LIKE '%Number%')
    ORDER BY CASE WHEN c.name LIKE '%Name%' THEN 0 WHEN c.name LIKE '%Title%' THEN 1 ELSE 2 END, c.column_id;

    IF @labelCol IS NOT NULL
        SET @labelExpr = N'CONVERT(NVARCHAR(400), d.' + QUOTENAME(@labelCol) + N')';
    ELSE
        SET @labelExpr = @pkExpr;

    -- School scope, when the table has one.
    SELECT TOP 1 @schoolCol = name
    FROM sys.columns
    WHERE object_id = OBJECT_ID(@t) AND LOWER(name) = 'schoolid';

    IF @schoolCol IS NOT NULL
        SET @schoolExpr = N'd.' + QUOTENAME(@schoolCol);
    ELSE
        SET @schoolExpr = N'NULL';

    SET @jsonExpr = N'(SELECT d2.* FROM deleted d2 WHERE ' + @pkJoin +
                    N' FOR JSON PATH, WITHOUT_ARRAY_WRAPPER)';

    SET @sql = N'CREATE TRIGGER dbo.' + QUOTENAME(@triggerName) + N' ON dbo.' + QUOTENAME(@t) + N'
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.RecordArchive
        (SchoolID, Module, RecordID, RecordLabel, RecordJson, DeletedBy, DeleteReason)
    SELECT ' + @schoolExpr + N',
           N''' + REPLACE(@module, '''', '''''') + N''',
           ' + @pkExpr + N',
           ' + @labelExpr + N',
           ' + @jsonExpr + N',
           COALESCE(CAST(SESSION_CONTEXT(N''AppUserEmail'') AS NVARCHAR(256)), SUSER_SNAME()),
           N''Deleted from ' + REPLACE(@module, '''', '''''') + N' master''
    FROM deleted d;
END;';

    BEGIN TRY
        EXEC sp_executesql @sql;
    END TRY
    BEGIN CATCH
        PRINT 'Could not add archive trigger on ' + @t + ': ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM cur INTO @t, @module;
END
CLOSE cur;
DEALLOCATE cur;
GO

PRINT 'RecordArchive and delete triggers are ready.';
GO
