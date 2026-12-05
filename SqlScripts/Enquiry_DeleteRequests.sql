/*
===============================================================================
 Enquiry_DeleteRequests.sql
 Purpose : Enables the "request deletion -> admin approval" flow on the
           Enquiry module.

           A user can no longer delete an enquiry directly. He must supply a
           reason, which is stored here as a Pending request. An Admin (role
           'Admin' or 'SuperAdmin') then approves or rejects the request and
           only an approval soft-deletes the enquiry (EnquiryDetails.IsActive = 0).

           One enquiry can have at most ONE pending request (filtered unique
           index below), so double submissions are rejected at the DB level too.
 Idempotent : safe to run multiple times.
===============================================================================
*/

/* The filtered unique index below requires these SET options. SSMS turns them
   on by default, but sqlcmd/scheduled jobs may not, so set them explicitly. */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.EnquiryDeleteRequests', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EnquiryDeleteRequests
    (
        RequestID          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EnquiryID          INT               NOT NULL,
        SchoolID           INT               NULL,
        RequestedByUserId  NVARCHAR(450)     NULL,
        RequestedByEmail   NVARCHAR(256)     NOT NULL,
        Reason             NVARCHAR(1000)    NOT NULL,
        Status             NVARCHAR(20)      NOT NULL DEFAULT 'Pending',   -- Pending / Approved / Rejected
        RequestedOn        DATETIME          NOT NULL DEFAULT GETDATE(),
        ReviewedByEmail    NVARCHAR(256)     NULL,
        ReviewedOn         DATETIME          NULL,
        ReviewRemarks      NVARCHAR(500)     NULL
    );

    CREATE INDEX IX_EnquiryDeleteRequests_School_Status
        ON dbo.EnquiryDeleteRequests (SchoolID, Status)
        INCLUDE (EnquiryID, RequestedByEmail, Reason, RequestedOn);

    CREATE INDEX IX_EnquiryDeleteRequests_RequestedBy
        ON dbo.EnquiryDeleteRequests (RequestedByEmail, Status);
END
GO

/* Only one Pending request per enquiry. */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_EnquiryDeleteRequests_PendingEnquiry'
      AND object_id = OBJECT_ID('dbo.EnquiryDeleteRequests')
)
BEGIN
    CREATE UNIQUE INDEX UX_EnquiryDeleteRequests_PendingEnquiry
        ON dbo.EnquiryDeleteRequests (EnquiryID)
        WHERE Status = 'Pending';
END
GO

/* Speed up the join back to EnquiryDetails for the admin request list. */
IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_EnquiryDetails_EnquiryID_Active'
      AND object_id = OBJECT_ID('dbo.EnquiryDetails')
)
BEGIN
    CREATE INDEX IX_EnquiryDetails_EnquiryID_Active
        ON dbo.EnquiryDetails (EnquiryID, IsActive)
        INCLUDE (EnquiryNo, SchoolID);
END
GO

PRINT 'Enquiry_DeleteRequests.sql completed successfully.';
