-- ============================================================================
-- Soft delete for the main record tables
-- ----------------------------------------------------------------------------
-- EnquiryDetails / RegistrationDetails / AdmissionDetails had no delete marker
-- of their own: approving a delete request only flipped IsActive = 0, which is
-- the same flag used for "student left the school". A deleted record was
-- therefore indistinguishable from an inactive student, and it kept showing up
-- in the inactive students list.
--
-- These columns keep the two states apart:
--   IsDeleted = 1  -> removed through the delete-request workflow
--   IsActive  = 0  -> inactive student (left the school, can rejoin)
--
-- Nothing is ever hard deleted: the row always stays and the deletion details
-- (who / when / why) remain readable from the Deletion Log.
--
-- Idempotent: safe to run more than once.
-- ============================================================================

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ---------------------------------------------------------------------------
-- Flags
-- ---------------------------------------------------------------------------
IF COL_LENGTH('dbo.EnquiryDetails', 'IsDeleted') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD IsDeleted BIT NOT NULL CONSTRAINT DF_EnquiryDetails_IsDeleted DEFAULT (0);
GO
IF COL_LENGTH('dbo.EnquiryDetails', 'DeletedBy') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD DeletedBy NVARCHAR(256) NULL;
GO
IF COL_LENGTH('dbo.EnquiryDetails', 'DeletedOn') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD DeletedOn DATETIME NULL;
GO
IF COL_LENGTH('dbo.EnquiryDetails', 'DeleteReason') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD DeleteReason NVARCHAR(1000) NULL;
GO

IF COL_LENGTH('dbo.RegistrationDetails', 'IsDeleted') IS NULL
    ALTER TABLE dbo.RegistrationDetails ADD IsDeleted BIT NOT NULL CONSTRAINT DF_RegistrationDetails_IsDeleted DEFAULT (0);
GO
IF COL_LENGTH('dbo.RegistrationDetails', 'DeletedBy') IS NULL
    ALTER TABLE dbo.RegistrationDetails ADD DeletedBy NVARCHAR(256) NULL;
GO
IF COL_LENGTH('dbo.RegistrationDetails', 'DeletedOn') IS NULL
    ALTER TABLE dbo.RegistrationDetails ADD DeletedOn DATETIME NULL;
GO
IF COL_LENGTH('dbo.RegistrationDetails', 'DeleteReason') IS NULL
    ALTER TABLE dbo.RegistrationDetails ADD DeleteReason NVARCHAR(1000) NULL;
GO

IF COL_LENGTH('dbo.AdmissionDetails', 'IsDeleted') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD IsDeleted BIT NOT NULL CONSTRAINT DF_AdmissionDetails_IsDeleted DEFAULT (0);
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'DeletedBy') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD DeletedBy NVARCHAR(256) NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'DeletedOn') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD DeletedOn DATETIME NULL;
GO
IF COL_LENGTH('dbo.AdmissionDetails', 'DeleteReason') IS NULL
    ALTER TABLE dbo.AdmissionDetails ADD DeleteReason NVARCHAR(1000) NULL;
GO

-- ---------------------------------------------------------------------------
-- Backfill: records whose delete request was already approved before the
-- flags existed are marked deleted (and stop appearing as inactive students).
-- ---------------------------------------------------------------------------
UPDATE e
SET e.IsDeleted    = 1,
    e.DeletedBy    = dr.ReviewedByEmail,
    e.DeletedOn    = dr.ReviewedOn,
    e.DeleteReason = dr.Reason
FROM dbo.EnquiryDetails e
CROSS APPLY (
    SELECT TOP 1 x.Reason, x.ReviewedByEmail, x.ReviewedOn
    FROM dbo.DeleteRequests x
    WHERE x.Module = 'Enquiry' AND x.RecordID = e.EnquiryID AND x.Status = 'Approved'
    ORDER BY x.RequestID DESC
) dr
WHERE e.IsDeleted = 0
  AND ISNULL(e.IsActive, 1) = 0;
GO

UPDATE r
SET r.IsDeleted    = 1,
    r.DeletedBy    = dr.ReviewedByEmail,
    r.DeletedOn    = dr.ReviewedOn,
    r.DeleteReason = dr.Reason
FROM dbo.RegistrationDetails r
CROSS APPLY (
    SELECT TOP 1 x.Reason, x.ReviewedByEmail, x.ReviewedOn
    FROM dbo.DeleteRequests x
    WHERE x.Module = 'Registration' AND x.RecordID = r.RegistrationID AND x.Status = 'Approved'
    ORDER BY x.RequestID DESC
) dr
WHERE r.IsDeleted = 0
  AND ISNULL(r.IsActive, 1) = 0;
GO

UPDATE a
SET a.IsDeleted    = 1,
    a.DeletedBy    = dr.ReviewedByEmail,
    a.DeletedOn    = dr.ReviewedOn,
    a.DeleteReason = dr.Reason
FROM dbo.AdmissionDetails a
CROSS APPLY (
    SELECT TOP 1 x.Reason, x.ReviewedByEmail, x.ReviewedOn
    FROM dbo.DeleteRequests x
    WHERE x.Module = 'Admission' AND x.RecordID = a.AdmissionID AND x.Status = 'Approved'
    ORDER BY x.RequestID DESC
) dr
WHERE a.IsDeleted = 0
  AND ISNULL(a.IsActive, 1) = 0;
GO

-- ---------------------------------------------------------------------------
-- Helpers for the "deleted records" listings
-- ---------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AdmissionDetails_IsDeleted'
               AND object_id = OBJECT_ID('dbo.AdmissionDetails'))
    CREATE INDEX IX_AdmissionDetails_IsDeleted ON dbo.AdmissionDetails (SchoolID, IsDeleted);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RegistrationDetails_IsDeleted'
               AND object_id = OBJECT_ID('dbo.RegistrationDetails'))
    CREATE INDEX IX_RegistrationDetails_IsDeleted ON dbo.RegistrationDetails (SchoolID, IsDeleted);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_EnquiryDetails_IsDeleted'
               AND object_id = OBJECT_ID('dbo.EnquiryDetails'))
    CREATE INDEX IX_EnquiryDetails_IsDeleted ON dbo.EnquiryDetails (SchoolID, IsDeleted);
GO

PRINT 'Soft delete flags are ready.';
GO
