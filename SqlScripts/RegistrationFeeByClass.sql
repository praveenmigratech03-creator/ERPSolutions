/* ============================================================================
   Class-wise registration fee master.

   Admins / Super Admins maintain one registration fee per class (per session).
   The registration form and the registration fee receipt read the amount from
   here. When no row exists for a class, the old behaviour (fee coming from the
   admission-category setup) is kept, so nothing breaks for classes that were
   never configured.

   Safe to re-run.
   ============================================================================ */
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.RegistrationFeeClassMaster', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RegistrationFeeClassMaster
    (
        RegistrationFeeClassID INT IDENTITY(1,1)
            CONSTRAINT PK_RegistrationFeeClassMaster PRIMARY KEY,
        SchoolID        INT NOT NULL,
        SessionID       INT NOT NULL,
        ClassID         INT NOT NULL,
        Amount          DECIMAL(18,2) NOT NULL
            CONSTRAINT DF_RegFeeClass_Amount DEFAULT (0),
        IsActive        BIT NOT NULL
            CONSTRAINT DF_RegFeeClass_Active DEFAULT (1),
        EnteredBy       NVARCHAR(256) NULL,
        EnteredDate     DATETIME NULL,
        UpdatedBy       NVARCHAR(256) NULL,
        UpdatedDate     DATETIME NULL,
        CONSTRAINT UQ_RegistrationFeeClassMaster UNIQUE (SchoolID, SessionID, ClassID)
    );

    CREATE INDEX IX_RegistrationFeeClassMaster_School
        ON dbo.RegistrationFeeClassMaster (SchoolID, SessionID, IsActive);
END
GO

PRINT 'RegistrationFeeClassMaster is ready.';
GO
