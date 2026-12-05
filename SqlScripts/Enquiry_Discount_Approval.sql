/* ============================================================================
   Enquiry discount + approval.

   A discount negotiated during an enquiry is recorded against that enquiry.
   Enquiry staff can mark it allowed and enter the amount, but it stays
   Pending until an Admin / Super Admin approves it (an Admin who creates or
   edits the enquiry can approve it immediately).

   Stored in its own table so the existing Enquiry_Crud procedure and enquiry
   records are untouched.

   Safe to re-run.
   ============================================================================ */
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.Enquiry_Discount', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Enquiry_Discount
    (
        EnquiryID       INT NOT NULL CONSTRAINT PK_Enquiry_Discount PRIMARY KEY,
        SchoolID        INT NULL,
        AllowDiscount   BIT NOT NULL CONSTRAINT DF_Enquiry_Discount_Allow DEFAULT (0),
        DiscountAmount  DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Enquiry_Discount_Amount DEFAULT (0),
        Reason          NVARCHAR(500) NULL,
        Status          NVARCHAR(20) NOT NULL CONSTRAINT DF_Enquiry_Discount_Status DEFAULT ('None'),
        RequestedBy     NVARCHAR(256) NULL,
        RequestedOn     DATETIME NULL,
        ApprovedBy      NVARCHAR(256) NULL,
        ApprovedOn      DATETIME NULL,
        ApprovalRemarks NVARCHAR(500) NULL,
        UpdatedOn       DATETIME NULL
    );

    CREATE INDEX IX_Enquiry_Discount_School_Status
        ON dbo.Enquiry_Discount (SchoolID, Status);
END
GO

PRINT 'Enquiry discount table is ready.';
GO
