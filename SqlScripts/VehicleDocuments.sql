/* ============================================================================
   Vehicle Documents
   ----------------------------------------------------------------------------
   Integrates with the EXISTING vehicle architecture:
   - VehicleDocuments.VehicleId references dbo.VehicleMaster.VehicleId at the
     stored-procedure level (NO SQL foreign key - matches the project's
     PickupPoint.VehicleId convention).
   - Display joins use dbo.VehicleMaster and select v.VehicleName AS BusName
     (mirrors what the existing Vehicle_Crud returns).
   - dbo.VehicleMaster, dbo.Vehicle_Crud and the legacy certificate columns
     (PollutionCertificate, FitnessCertificate, InsuranceCertificate, ...) are
     NOT touched by this script.
   - dbo.Vehicles is NOT created.

   Duplicate protection: one ACTIVE document per (VehicleId, DocumentType).
   - Unique filtered index UX_VehicleDocuments_Active enforces it in the DB.
   - VehicleDocument_Crud 'Create' deactivates any existing active document of
     the same type before inserting (replace semantics).
   - VehicleDocument_Crud 'Update' refuses to move a document onto a type that
     another active document already holds.

   Idempotent: table creation is guarded by IF OBJECT_ID IS NULL, the procedure
   uses CREATE OR ALTER. Safe to re-run. Does NOT modify any data.
   ============================================================================ */

-- Required for the filtered index (UX_VehicleDocuments_Active) and for DML on
-- tables that carry it - sqlcmd defaults to QUOTED_IDENTIFIER OFF.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* ---------------------------------------------------------------------------
   1. VehicleDocuments table
   Metadata for every uploaded vehicle document. The actual file lives under
   wwwroot/uploads/vehicle-documents/ and FilePath stores the web path.
   --------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.VehicleDocuments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.VehicleDocuments
    (
        VehicleDocumentId    INT IDENTITY(1,1) NOT NULL,
        VehicleId            INT NOT NULL,               -- -> dbo.VehicleMaster.VehicleId (no SQL FK)
        SchoolId             INT NOT NULL,
        DocumentType         NVARCHAR(100) NOT NULL,     -- Pollution / Fitness / Insurance / Aadhar / RC / Other
        DocumentName         NVARCHAR(255) NULL,
        FilePath             NVARCHAR(500) NOT NULL,     -- web path, e.g. /uploads/vehicle-documents/xxx.pdf
        IssueDate            DATE NULL,
        ExpiryDate           DATE NULL,
        Notified             BIT NOT NULL DEFAULT 0,     -- email dedupe for upcoming expiry
        NotificationSentOn   DATETIME NULL,
        EnteredBy            NVARCHAR(255) NULL,
        EnteredOn            DATETIME NULL DEFAULT GETDATE(),
        ModifyBy             NVARCHAR(255) NULL,
        ModifiedOn           DATETIME NULL,
        IsActive             BIT NOT NULL DEFAULT 1,
        CONSTRAINT PK_VehicleDocuments PRIMARY KEY CLUSTERED (VehicleDocumentId ASC)
    );

    CREATE NONCLUSTERED INDEX IX_VehicleDocuments_VehicleId
        ON dbo.VehicleDocuments (VehicleId ASC, IsActive ASC);

    CREATE NONCLUSTERED INDEX IX_VehicleDocuments_Expiry
        ON dbo.VehicleDocuments (SchoolId ASC, ExpiryDate ASC, Notified ASC, IsActive ASC);

    /* One ACTIVE document per (VehicleId, DocumentType) - DB-level backstop. */
    CREATE UNIQUE NONCLUSTERED INDEX UX_VehicleDocuments_Active
        ON dbo.VehicleDocuments (VehicleId ASC, DocumentType ASC)
        WHERE IsActive = 1;
END
GO

/* ---------------------------------------------------------------------------
   2. VehicleDocument_Crud stored procedure (separate from Vehicle_Crud)
   Modes:
     Create        - insert a new document; deactivates any existing active
                     document of the same (VehicleId, DocumentType) first, so
                     the new record becomes the current document
     Update        - update the document in place (resets Notified so a renewed
                     document can trigger a fresh expiry reminder); errors if
                     the new DocumentType is held by another active document
     Delete        - hard delete the row (physical file is removed by the app)
     ListData      - all documents of a school (joined with VehicleMaster)
     ListByVehicle - documents of one vehicle
     GetDocument   - single document by id
     GetExpiring   - documents expiring within the next 30 days
                     (@IncludeNotified=0: only un-notified, for email;
                      @IncludeNotified=1: all, for the topbar)
     GetExpired    - documents whose expiry date has passed
     MarkNotified  - flag a document as notified (used after email is sent)
   --------------------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.VehicleDocument_Crud
    @VehicleDocumentId INT = NULL,
    @VehicleId INT = NULL,
    @SchoolId INT = NULL,
    @DocumentType NVARCHAR(100) = NULL,
    @DocumentName NVARCHAR(255) = NULL,
    @FilePath NVARCHAR(500) = NULL,
    @IssueDate DATE = NULL,
    @ExpiryDate DATE = NULL,
    @EnteredBy NVARCHAR(255) = NULL,
    @ModifyBy NVARCHAR(255) = NULL,
    @Mode NVARCHAR(50) = 'ListData',
    @IncludeNotified BIT = 0,
    @msgOut NVARCHAR(250) = NULL OUTPUT,
    @Result INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @Mode = 'Create'
    BEGIN
        /* Replace semantics: only one ACTIVE document per (VehicleId, DocumentType).
           Deactivate the old one first, then insert the new current document. */
        UPDATE dbo.VehicleDocuments
        SET IsActive = 0,
            ModifyBy = @EnteredBy,
            ModifiedOn = GETDATE()
        WHERE VehicleId = @VehicleId
          AND DocumentType = @DocumentType
          AND IsActive = 1;

        INSERT INTO dbo.VehicleDocuments
            (VehicleId, SchoolId, DocumentType, DocumentName, FilePath,
             IssueDate, ExpiryDate, Notified, EnteredBy, EnteredOn, IsActive)
        VALUES
            (@VehicleId, @SchoolId, @DocumentType, @DocumentName, @FilePath,
             @IssueDate, @ExpiryDate, 0, @EnteredBy, GETDATE(), 1);

        SET @Result = SCOPE_IDENTITY();
        SET @msgOut = 'Document saved successfully.';
    END
    ELSE IF @Mode = 'Update'
    BEGIN
        /* Do not allow moving this document onto a type that another ACTIVE
           document of the same vehicle already holds. */
        IF EXISTS (SELECT 1 FROM dbo.VehicleDocuments
                   WHERE VehicleId = @VehicleId
                     AND DocumentType = @DocumentType
                     AND IsActive = 1
                     AND VehicleDocumentId <> @VehicleDocumentId)
        BEGIN
            SET @Result = -1;
            SET @msgOut = 'An active document of this type already exists for this vehicle.';
        END
        ELSE
        BEGIN
            UPDATE dbo.VehicleDocuments
            SET VehicleId      = @VehicleId,
                DocumentType   = @DocumentType,
                DocumentName   = @DocumentName,
                FilePath       = ISNULL(@FilePath, FilePath),
                IssueDate      = @IssueDate,
                ExpiryDate     = @ExpiryDate,
                Notified       = 0,                          -- renewed doc may need a fresh reminder
                NotificationSentOn = NULL,
                ModifyBy       = @ModifyBy,
                ModifiedOn     = GETDATE()
            WHERE VehicleDocumentId = @VehicleDocumentId;

            SET @Result = @@ROWCOUNT;
            SET @msgOut = 'Document updated successfully.';
        END
    END
    ELSE IF @Mode = 'Delete'
    BEGIN
        DELETE FROM dbo.VehicleDocuments WHERE VehicleDocumentId = @VehicleDocumentId;
        SET @Result = @@ROWCOUNT;
        SET @msgOut = 'Document deleted successfully.';
    END
    ELSE IF @Mode = 'ListData'
    BEGIN
        SELECT vd.VehicleDocumentId, vd.VehicleId, vd.SchoolId,
               vd.DocumentType, vd.DocumentName, vd.FilePath,
               vd.IssueDate, vd.ExpiryDate, vd.Notified, vd.NotificationSentOn,
               vd.EnteredBy, vd.EnteredOn, vd.ModifyBy, vd.ModifiedOn,
               v.VehicleName AS BusName,
               DATEDIFF(DAY, CAST(GETDATE() AS DATE), vd.ExpiryDate) AS DaysToExpiry
        FROM dbo.VehicleDocuments vd
        INNER JOIN dbo.VehicleMaster v ON v.VehicleId = vd.VehicleId
        WHERE vd.SchoolId = @SchoolId AND vd.IsActive = 1
        ORDER BY vd.ExpiryDate ASC;
    END
    ELSE IF @Mode = 'ListByVehicle'
    BEGIN
        SELECT vd.VehicleDocumentId, vd.VehicleId, vd.SchoolId,
               vd.DocumentType, vd.DocumentName, vd.FilePath,
               vd.IssueDate, vd.ExpiryDate, vd.Notified, vd.NotificationSentOn,
               v.VehicleName AS BusName,
               DATEDIFF(DAY, CAST(GETDATE() AS DATE), vd.ExpiryDate) AS DaysToExpiry
        FROM dbo.VehicleDocuments vd
        INNER JOIN dbo.VehicleMaster v ON v.VehicleId = vd.VehicleId
        WHERE vd.VehicleId = @VehicleId AND vd.IsActive = 1
        ORDER BY vd.ExpiryDate ASC;
    END
    ELSE IF @Mode = 'GetDocument'
    BEGIN
        SELECT vd.VehicleDocumentId, vd.VehicleId, vd.SchoolId,
               vd.DocumentType, vd.DocumentName, vd.FilePath,
               vd.IssueDate, vd.ExpiryDate, vd.Notified, vd.NotificationSentOn,
               v.VehicleName AS BusName,
               DATEDIFF(DAY, CAST(GETDATE() AS DATE), vd.ExpiryDate) AS DaysToExpiry
        FROM dbo.VehicleDocuments vd
        INNER JOIN dbo.VehicleMaster v ON v.VehicleId = vd.VehicleId
        WHERE vd.VehicleDocumentId = @VehicleDocumentId;
    END
    ELSE IF @Mode = 'GetExpiring'
    BEGIN
        /* Expiring within the next 30 days (inclusive). @IncludeNotified = 0
           returns only documents not yet emailed (dedupe); = 1 returns all
           for the topbar. */
        SELECT vd.VehicleDocumentId, vd.VehicleId, vd.SchoolId,
               vd.DocumentType, vd.DocumentName, vd.FilePath,
               vd.IssueDate, vd.ExpiryDate, vd.Notified, vd.NotificationSentOn,
               v.VehicleName AS BusName,
               DATEDIFF(DAY, CAST(GETDATE() AS DATE), vd.ExpiryDate) AS DaysToExpiry
        FROM dbo.VehicleDocuments vd
        INNER JOIN dbo.VehicleMaster v ON v.VehicleId = vd.VehicleId
        WHERE vd.SchoolId = @SchoolId
          AND vd.IsActive = 1
          AND vd.ExpiryDate IS NOT NULL
          AND vd.ExpiryDate >= CAST(GETDATE() AS DATE)
          AND vd.ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE))
          AND (vd.Notified = 0 OR @IncludeNotified = 1)
        ORDER BY vd.ExpiryDate ASC;
    END
    ELSE IF @Mode = 'GetExpired'
    BEGIN
        SELECT vd.VehicleDocumentId, vd.VehicleId, vd.SchoolId,
               vd.DocumentType, vd.DocumentName, vd.FilePath,
               vd.IssueDate, vd.ExpiryDate, vd.Notified, vd.NotificationSentOn,
               v.VehicleName AS BusName,
               DATEDIFF(DAY, CAST(GETDATE() AS DATE), vd.ExpiryDate) AS DaysToExpiry
        FROM dbo.VehicleDocuments vd
        INNER JOIN dbo.VehicleMaster v ON v.VehicleId = vd.VehicleId
        WHERE vd.SchoolId = @SchoolId
          AND vd.IsActive = 1
          AND vd.ExpiryDate IS NOT NULL
          AND vd.ExpiryDate < CAST(GETDATE() AS DATE)
        ORDER BY vd.ExpiryDate ASC;
    END
    ELSE IF @Mode = 'MarkNotified'
    BEGIN
        UPDATE dbo.VehicleDocuments
        SET Notified = 1, NotificationSentOn = GETDATE()
        WHERE VehicleDocumentId = @VehicleDocumentId;
        SET @Result = @@ROWCOUNT;
    END

    IF @msgOut IS NULL SET @msgOut = 'Done';
    IF @Result IS NULL SET @Result = 0;
END
GO
