/*
===============================================================================
 EnquiryStaffAssignment_Notifications.sql
 Purpose : Enables "Assign Staff" on the Enquiry module.
           1) Adds assignment tracking columns to EnquiryDetails.
           2) Creates the EnquiryNotifications table used by the topbar bell
              to notify the assigned staff member.
 Idempotent : safe to run multiple times.
===============================================================================
*/

/* ---------------------------------------------------------------
   1) EnquiryDetails: assignment columns
   --------------------------------------------------------------- */
IF COL_LENGTH('dbo.EnquiryDetails', 'AssignedToUserId') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD AssignedToUserId NVARCHAR(450) NULL;
GO

IF COL_LENGTH('dbo.EnquiryDetails', 'AssignedBy') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD AssignedBy NVARCHAR(256) NULL;
GO

IF COL_LENGTH('dbo.EnquiryDetails', 'AssignedOn') IS NULL
    ALTER TABLE dbo.EnquiryDetails ADD AssignedOn DATETIME NULL;
GO

/* ---------------------------------------------------------------
   2) EnquiryNotifications table
   --------------------------------------------------------------- */
IF OBJECT_ID('dbo.EnquiryNotifications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EnquiryNotifications
    (
        NotificationID    INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EnquiryID         INT               NOT NULL,
        AssignedToUserId  NVARCHAR(450)     NULL,
        AssignedToEmail   NVARCHAR(256)     NULL,
        AssignedByEmail   NVARCHAR(256)     NULL,
        StudentName       NVARCHAR(300)     NULL,
        Message           NVARCHAR(500)     NULL,
        IsRead            BIT               NOT NULL DEFAULT 0,
        CreatedOn         DATETIME          NOT NULL DEFAULT GETDATE()
    );

    CREATE INDEX IX_EnquiryNotifications_AssignedToEmail
        ON dbo.EnquiryNotifications (AssignedToEmail, IsRead)
        INCLUDE (EnquiryID, StudentName, Message, AssignedByEmail, CreatedOn);

    CREATE INDEX IX_EnquiryNotifications_AssignedToUserId
        ON dbo.EnquiryNotifications (AssignedToUserId, IsRead);
END
GO

PRINT 'EnquiryStaffAssignment_Notifications.sql completed successfully.';
