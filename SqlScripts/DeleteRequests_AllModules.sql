/*
===============================================================================
 DeleteRequests_AllModules.sql
 Purpose : One deletion-request log for every module that must never be hard
           deleted (Enquiry, Registration, Admission).

           A user supplies a reason -> the request is Pending -> an Admin gives
           permission (approve) or denies it. Approval only soft-deletes the
           record (IsActive = 0), so the details always stay readable in the
           deletion log.

           Existing rows of EnquiryDeleteRequests are copied over so the
           enquiry history is preserved.

 Idempotent : safe to run multiple times.
===============================================================================
*/

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.DeleteRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DeleteRequests
    (
        RequestID          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DeleteRequests PRIMARY KEY,
        Module             NVARCHAR(30)      NOT NULL,          -- Enquiry / Registration / Admission
        RecordID           INT                NOT NULL,          -- EnquiryID / RegistrationID / AdmissionID
        SchoolID           INT                NULL,
        RequestedByUserId  NVARCHAR(450)      NULL,
        RequestedByEmail   NVARCHAR(256)      NOT NULL,
        Reason             NVARCHAR(1000)     NOT NULL,
        Status             NVARCHAR(20)       NOT NULL CONSTRAINT DF_DeleteRequests_Status DEFAULT 'Pending',
        RequestedOn        DATETIME           NOT NULL CONSTRAINT DF_DeleteRequests_RequestedOn DEFAULT (GETDATE()),
        ReviewedByEmail    NVARCHAR(256)      NULL,
        ReviewedOn         DATETIME           NULL,
        ReviewRemarks      NVARCHAR(500)      NULL
    );

    CREATE INDEX IX_DeleteRequests_School_Module_Status
        ON dbo.DeleteRequests (SchoolID, Module, Status)
        INCLUDE (RecordID, RequestedByEmail, Reason, RequestedOn);
END
GO

/* Only one Pending request per record. */
IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_DeleteRequests_PendingRecord'
      AND object_id = OBJECT_ID('dbo.DeleteRequests')
)
BEGIN
    CREATE UNIQUE INDEX UX_DeleteRequests_PendingRecord
        ON dbo.DeleteRequests (Module, RecordID)
        WHERE Status = 'Pending';
END
GO

/* Copy the enquiry requests created before this table existed. */
IF OBJECT_ID('dbo.EnquiryDeleteRequests', 'U') IS NOT NULL
BEGIN
    INSERT INTO dbo.DeleteRequests
        (Module, RecordID, SchoolID, RequestedByUserId, RequestedByEmail, Reason,
         Status, RequestedOn, ReviewedByEmail, ReviewedOn, ReviewRemarks)
    SELECT 'Enquiry', dr.EnquiryID, dr.SchoolID, dr.RequestedByUserId, dr.RequestedByEmail, dr.Reason,
           dr.Status, dr.RequestedOn, dr.ReviewedByEmail, dr.ReviewedOn, dr.ReviewRemarks
    FROM dbo.EnquiryDeleteRequests dr
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.DeleteRequests x
        WHERE x.Module = 'Enquiry' AND x.RecordID = dr.EnquiryID
          AND x.RequestedOn = dr.RequestedOn
    );
END
GO

/* Log page now covers every module: refresh its menu label. */
UPDATE dbo.SidebarMenu
SET SubMenuItem = 'Deletion Log', UpdatedBy = 'system', UpdatedDate = GETDATE()
WHERE Controller = 'Enquiry' AND Action = 'EnquiryDeleteLog';
GO

/* Helpers for the log joins. */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_RegistrationDetails_RegID_Active'
               AND object_id = OBJECT_ID('dbo.RegistrationDetails'))
    CREATE INDEX IX_RegistrationDetails_RegID_Active
        ON dbo.RegistrationDetails (RegistrationID, IsActive)
        INCLUDE (RegistrationNo, SchoolID);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AdmissionDetails_AdmissionID_Active'
               AND object_id = OBJECT_ID('dbo.AdmissionDetails'))
    CREATE INDEX IX_AdmissionDetails_AdmissionID_Active
        ON dbo.AdmissionDetails (AdmissionID, IsActive)
        INCLUDE (AdmissionNumber, SchoolID, StudentID);
GO

PRINT 'DeleteRequests setup complete.';
GO
