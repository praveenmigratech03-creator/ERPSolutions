/* ============================================================================
   Monthly transport-fee exemption.

   A student may have transport in their admission setup but not use it in a
   particular month. While collecting that month's fees the counter staff can
   remove the transport fee; this table records exactly which month was
   exempted and for how much, so:
     - the month's due no longer includes transport,
     - no transport payment row is created for that month,
     - transport is charged again automatically from the next month.

   Safe to re-run.
   ============================================================================ */
SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.Fees_TransportExemption', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Fees_TransportExemption
    (
        ExemptionID       INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_Fees_TransportExemption PRIMARY KEY,
        StudentId         INT NOT NULL,
        AcademicSessionId INT NOT NULL,
        MonthId           INT NOT NULL,
        TransportAmount   DECIMAL(18, 2) NOT NULL CONSTRAINT DF_Fees_TransportExemption_Amount DEFAULT (0),
        Reason            NVARCHAR(500) NULL,
        ExemptedBy        NVARCHAR(256) NULL,
        ExemptedOn        DATETIME NOT NULL CONSTRAINT DF_Fees_TransportExemption_On DEFAULT (GETDATE()),
        CONSTRAINT UQ_Fees_TransportExemption_Student_Month
            UNIQUE (StudentId, AcademicSessionId, MonthId)
    );

    CREATE INDEX IX_Fees_TransportExemption_Student
        ON dbo.Fees_TransportExemption (StudentId, AcademicSessionId);
END
GO

PRINT 'Monthly transport exemption table is ready.';
GO
