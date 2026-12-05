/* ============================================================================
   Fees collection - head-wise (partial) payments + discount authorization
   ----------------------------------------------------------------------------
   1. Fees_CollectionDiscount table: every discount granted at the collection
      counter, with WHO authorized it, so reports can show the authorizer.
   2. Fees_Collection_CRUD:
        - Detail      : 3rd result set now also returns PaidAmount per fee head,
                        so the Collect Payment modal can show "paid / balance"
                        for each head and accept a partial amount.
        - CollectPayment : new optional @Allocations JSON
                        [{"monthId":1,"feeTypeId":3,"amount":1000}]
                        When supplied, each head-month is collected with the
                        amount entered at the counter (existing rows are topped
                        up, so a later visit can clear the balance). When NULL
                        the old behaviour (collect full month) is kept.
                        Discount rows are written with the authorizer.
        - Paid status now counts granted discounts as paid, so a month whose
          balance was waived does not stay "Partial" forever.
   Idempotent: table guarded, procedure CREATE OR ALTER.
   ============================================================================ */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID(N'dbo.Fees_CollectionDiscount', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Fees_CollectionDiscount
    (
        Id                 INT IDENTITY(1,1) NOT NULL,
        StudentId          INT NOT NULL,
        AcademicSessionId  INT NOT NULL,
        MonthId            INT NULL,                     -- NULL when the discount spans several months
        MonthsLabel        NVARCHAR(100) NULL,           -- e.g. 'Apr, May'
        Amount             DECIMAL(18,2) NOT NULL,
        AuthorizedById     NVARCHAR(450) NULL,           -- AspNetUsers.Id of the authorizer
        AuthorizedByName   NVARCHAR(200) NULL,           -- display name / email shown in reports
        Remarks            NVARCHAR(500) NULL,
        EnteredBy          NVARCHAR(200) NULL,
        EnteredOn          DATETIME NOT NULL DEFAULT GETDATE(),
        IsCancelled        BIT NOT NULL DEFAULT 0,
        CONSTRAINT PK_Fees_CollectionDiscount PRIMARY KEY CLUSTERED (Id ASC)
    );

    CREATE NONCLUSTERED INDEX IX_Fees_CollectionDiscount_Student
        ON dbo.Fees_CollectionDiscount (StudentId, AcademicSessionId, IsCancelled);
END
GO

CREATE OR ALTER PROCEDURE [dbo].[Fees_Collection_CRUD]
(
    @Mode              VARCHAR(30),
    @StudentId         INT = NULL,
    @AcademicSessionId INT = NULL,
    @SchoolId          INT = NULL,

    -- CollectPayment params
    @MonthNos          dbo.MonthListTVP READONLY,   -- column is MonthId
    @PaymentMethod     VARCHAR(50) = NULL,
    @Remarks           NVARCHAR(500) = NULL,
    @TransactionId     NVARCHAR(100) = NULL,
    @UserId            NVARCHAR(100) = NULL,

    -- NEW: head-wise collection + discount authorization
    @Allocations       NVARCHAR(MAX) = NULL,        -- JSON [{"monthId":1,"feeTypeId":3,"amount":1000}]
    @DiscountAmount    DECIMAL(18,2) = 0,
    @DiscountAuthorizedBy   NVARCHAR(200) = NULL,
    @DiscountAuthorizedById NVARCHAR(450) = NULL,
    @DiscountMonthsLabel    NVARCHAR(100) = NULL,

    @msgOut            VARCHAR(250) OUTPUT,
    @Result            INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    /* ================= DETAIL =================
       Returns: student header row + one row per month (Apr..Mar) with
       TotalFees (from wizard structure), Paid (from monthly payments +
       granted discounts), TotalDue, Status, PLUS a 3rd result set with the
       fee-type-wise breakdown per month (amount, already paid, balance).
    */
    IF @Mode = 'Detail'
    BEGIN
        DECLARE @ClassId INT;

        SELECT TOP 1
            @ClassId = ad.Class
        FROM dbo.AdmissionDetails ad
        WHERE ad.StudentID = @StudentId
          AND ad.Session = @AcademicSessionId
          AND ad.IsActive = 1;

        -- Header row
        SELECT TOP 1
            s.StudentID,
            LTRIM(RTRIM(
                s.FirstName + ' ' +
                ISNULL(s.MiddleName + ' ', '') +
                s.LastName
            )) AS StudentName,
            ad.AdmissionNumber AS AdmissionNo,
            c.ClassName,
            sec.SectionName,
            se.SessionName
        FROM dbo.StudentDetails s
        INNER JOIN dbo.AdmissionDetails ad ON ad.StudentID = s.StudentID
             AND ad.Session = @AcademicSessionId
             AND ad.IsActive = 1
        LEFT JOIN dbo.Class c          ON c.classId     = ad.Class
        LEFT JOIN dbo.Section sec      ON sec.SectionID = ad.Section
        LEFT JOIN dbo.SessionMaster se ON se.SessionID  = ad.Session
        WHERE s.StudentID = @StudentId;

        -- Month-wise rows: 1=Apr .. 12=Mar
        ;WITH MonthNums AS (
            SELECT 1 AS MonthId, 'Apr' AS MonthName UNION ALL
            SELECT 2, 'May' UNION ALL SELECT 3, 'Jun' UNION ALL SELECT 4, 'Jul' UNION ALL
            SELECT 5, 'Aug' UNION ALL SELECT 6, 'Sep' UNION ALL SELECT 7, 'Oct' UNION ALL
            SELECT 8, 'Nov' UNION ALL SELECT 9, 'Dec' UNION ALL SELECT 10, 'Jan' UNION ALL
            SELECT 11, 'Feb' UNION ALL SELECT 12, 'Mar'
        ),
        FeesByMonth AS (
            SELECT d.MonthId, SUM(d.Amount) AS TotalFees
            FROM dbo.Fees_FeeStructureWizardDetail d
            WHERE d.IsDeleted = 0
              AND d.AcademicSessionId = @AcademicSessionId
              AND d.ClassId = @ClassId
              AND d.SchoolId = ISNULL(@SchoolId, (SELECT TOP 1 SchoolID FROM AdmissionDetails WHERE StudentID = @StudentId))
            GROUP BY d.MonthId
        ),
        PaidByMonth AS (
            SELECT p.MonthId, SUM(p.AmountPaid) AS Paid
            FROM dbo.Fees_StudentMonthlyPayment p
            WHERE p.StudentId = @StudentId
              AND p.AcademicSessionId = @AcademicSessionId
              AND p.IsCancelled = 0
            GROUP BY p.MonthId
        ),
        DiscountByMonth AS (
            SELECT d.MonthId, SUM(d.Amount) AS Discounted
            FROM dbo.Fees_CollectionDiscount d
            WHERE d.StudentId = @StudentId
              AND d.AcademicSessionId = @AcademicSessionId
              AND d.IsCancelled = 0
              AND d.MonthId IS NOT NULL
            GROUP BY d.MonthId
        )
        SELECT
            mn.MonthId               AS MonthNo,
            mn.MonthName,
            ISNULL(f.TotalFees, 0)   AS TotalFees,
            ISNULL(pm.Paid, 0) + ISNULL(db.Discounted, 0) AS Paid,
            ISNULL(f.TotalFees, 0) - (ISNULL(pm.Paid, 0) + ISNULL(db.Discounted, 0)) AS TotalDue,
            CASE
                WHEN ISNULL(f.TotalFees, 0) = 0 THEN 'NA'
                WHEN (ISNULL(pm.Paid, 0) + ISNULL(db.Discounted, 0)) >= ISNULL(f.TotalFees, 0) THEN 'Paid'
                WHEN (ISNULL(pm.Paid, 0) + ISNULL(db.Discounted, 0)) > 0 THEN 'Partial'
                ELSE 'Pending'
            END AS Status,
            CASE WHEN mn.MonthId = (
                    -- current academic month, Apr=1..Mar=12
                    ((MONTH(GETDATE()) + 8) % 12) + 1
                 ) THEN 1 ELSE 0 END AS IsCurrentMonth
        FROM MonthNums mn
        LEFT JOIN FeesByMonth f ON f.MonthId = mn.MonthId
        LEFT JOIN PaidByMonth pm ON pm.MonthId = mn.MonthId
        LEFT JOIN DiscountByMonth db ON db.MonthId = mn.MonthId
        ORDER BY mn.MonthId;

        -- ============================================================
        -- 3rd result set - fee-type-wise breakdown per month.
        -- PaidAmount lets the Collect Payment modal show the remaining
        -- balance for each head and collect a partial amount.
        -- ============================================================
        SELECT
            d.MonthId  AS MonthNo,
            d.FeeTypeId,
            SUM(d.Amount) AS Amount,
            ISNULL((
                SELECT SUM(p.AmountPaid)
                FROM dbo.Fees_StudentMonthlyPayment p
                WHERE p.StudentId = @StudentId
                  AND p.AcademicSessionId = @AcademicSessionId
                  AND p.MonthId = d.MonthId
                  AND p.FeeTypeId = d.FeeTypeId
                  AND p.IsCancelled = 0
            ), 0) AS PaidAmount
        FROM dbo.Fees_FeeStructureWizardDetail d
        WHERE d.IsDeleted = 0
          AND d.AcademicSessionId = @AcademicSessionId
          AND d.ClassId = @ClassId
          AND d.SchoolId = ISNULL(@SchoolId, (SELECT TOP 1 SchoolID FROM AdmissionDetails WHERE StudentID = @StudentId))
        GROUP BY d.MonthId, d.FeeTypeId
        ORDER BY d.MonthId, d.FeeTypeId;

        SET @Result = 1;
        SET @msgOut = 'Success';
    END

    /* ================= COLLECTPAYMENT =================
       With @Allocations: collect the amount entered per fee head (top-up an
       existing row, insert otherwise). Without it: the old behaviour, one
       full-amount row per month x fee type.
       Discounts are written to Fees_CollectionDiscount with the authorizer.
    */
    ELSE IF @Mode = 'CollectPayment'
    BEGIN
        BEGIN TRY
            BEGIN TRANSACTION;

            DECLARE @ClassId2 INT;
            SELECT TOP 1 @ClassId2 = ad.Class
            FROM dbo.AdmissionDetails ad
            WHERE ad.StudentID = @StudentId
              AND ad.Session = @AcademicSessionId
              AND ad.IsActive = 1;

            IF @Allocations IS NOT NULL AND LTRIM(RTRIM(@Allocations)) <> ''
            BEGIN
                ;WITH A AS (
                    SELECT monthId, feeTypeId, amount
                    FROM OPENJSON(@Allocations)
                    WITH (
                        monthId    INT            '$.monthId',
                        feeTypeId  INT            '$.feeTypeId',
                        amount     DECIMAL(18,2)  '$.amount'
                    )
                    WHERE amount > 0
                )
                UPDATE p
                SET p.AmountPaid    = p.AmountPaid + a.amount,
                    p.PaymentMethod = @PaymentMethod,
                    p.Remarks       = @Remarks,
                    p.TransactionId = @TransactionId,
                    p.PaymentDate   = GETDATE(),
                    p.EnteredBy     = ISNULL(@UserId, p.EnteredBy)
                FROM dbo.Fees_StudentMonthlyPayment p
                INNER JOIN A a ON a.monthId = p.MonthId AND a.feeTypeId = p.FeeTypeId
                WHERE p.StudentId = @StudentId
                  AND p.AcademicSessionId = @AcademicSessionId
                  AND p.IsCancelled = 0;

                INSERT INTO dbo.Fees_StudentMonthlyPayment
                    (StudentId, AcademicSessionId, ClassId, FeeTypeId, MonthId, AmountPaid,
                     PaymentMethod, Remarks, TransactionId, EnteredBy, PaymentDate)
                SELECT
                    @StudentId,
                    @AcademicSessionId,
                    ISNULL(@ClassId2, 0),
                    a.feeTypeId,
                    a.monthId,
                    a.amount,
                    @PaymentMethod,
                    @Remarks,
                    @TransactionId,
                    @UserId,
                    GETDATE()
                FROM (SELECT DISTINCT monthId, feeTypeId, amount FROM OPENJSON(@Allocations)
                      WITH (
                          monthId    INT            '$.monthId',
                          feeTypeId  INT            '$.feeTypeId',
                          amount     DECIMAL(18,2)  '$.amount'
                      )
                      WHERE amount > 0) a
                WHERE NOT EXISTS (
                    SELECT 1 FROM dbo.Fees_StudentMonthlyPayment ex
                    WHERE ex.StudentId = @StudentId
                      AND ex.AcademicSessionId = @AcademicSessionId
                      AND ex.MonthId = a.monthId
                      AND ex.FeeTypeId = a.feeTypeId
                      AND ex.IsCancelled = 0
                );
            END
            ELSE
            BEGIN
                INSERT INTO dbo.Fees_StudentMonthlyPayment
                    (StudentId, AcademicSessionId, ClassId, FeeTypeId, MonthId, AmountPaid,
                     PaymentMethod, Remarks, TransactionId, EnteredBy, PaymentDate)
                SELECT
                    @StudentId,
                    @AcademicSessionId,
                    @ClassId2,
                    d.FeeTypeId,
                    d.MonthId,
                    d.Amount,
                    @PaymentMethod,
                    @Remarks,
                    @TransactionId,
                    @UserId,
                    GETDATE()
                FROM dbo.Fees_FeeStructureWizardDetail d
                INNER JOIN @MonthNos mn ON mn.MonthId = d.MonthId
                WHERE d.IsDeleted = 0
                  AND d.AcademicSessionId = @AcademicSessionId
                  AND d.ClassId = @ClassId2
                  AND d.SchoolId = ISNULL(@SchoolId, (SELECT TOP 1 SchoolID FROM AdmissionDetails WHERE StudentID = @StudentId))
                  AND NOT EXISTS (
                        SELECT 1 FROM dbo.Fees_StudentMonthlyPayment ex
                        WHERE ex.StudentId = @StudentId
                          AND ex.AcademicSessionId = @AcademicSessionId
                          AND ex.MonthId = d.MonthId
                          AND ex.FeeTypeId = d.FeeTypeId
                          AND ex.IsCancelled = 0
                  );
            END

            -- Discount authorized at the counter (recorded so reports can show who approved it)
            IF ISNULL(@DiscountAmount, 0) > 0
            BEGIN
                INSERT INTO dbo.Fees_CollectionDiscount
                    (StudentId, AcademicSessionId, MonthId, MonthsLabel, Amount,
                     AuthorizedById, AuthorizedByName, Remarks, EnteredBy, EnteredOn)
                VALUES
                    (@StudentId, @AcademicSessionId, NULL, @DiscountMonthsLabel, @DiscountAmount,
                     @DiscountAuthorizedById, @DiscountAuthorizedBy, @Remarks, @UserId, GETDATE());
            END

            COMMIT TRANSACTION;
            SET @Result = 1;
            SET @msgOut = 'Payment collected successfully';
        END TRY
        BEGIN CATCH
            IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
            SET @Result = 0;
            SET @msgOut = ERROR_MESSAGE();
        END CATCH
    END

    /* ================= PAYMENTHISTORY ================= */
    ELSE IF @Mode = 'PaymentHistory'
    BEGIN
        ;WITH MonthNums AS (
            SELECT 1 AS MonthId, 'Apr' AS MonthName UNION ALL
            SELECT 2, 'May' UNION ALL SELECT 3, 'Jun' UNION ALL SELECT 4, 'Jul' UNION ALL
            SELECT 5, 'Aug' UNION ALL SELECT 6, 'Sep' UNION ALL SELECT 7, 'Oct' UNION ALL
            SELECT 8, 'Nov' UNION ALL SELECT 9, 'Dec' UNION ALL SELECT 10, 'Jan' UNION ALL
            SELECT 11, 'Feb' UNION ALL SELECT 12, 'Mar'
        )
        SELECT
            mn.MonthName,
            p.AmountPaid   AS Amount,
            p.PaymentMethod,
            p.TransactionId AS TransactionId,
            p.Remarks AS Remarks,
            CONVERT(VARCHAR(20), p.PaymentDate, 106) AS PaymentDate
        FROM dbo.Fees_StudentMonthlyPayment p
        INNER JOIN MonthNums mn ON mn.MonthId = p.MonthId
        WHERE p.StudentId = @StudentId
          AND p.AcademicSessionId = @AcademicSessionId
          AND p.IsCancelled = 0
        ORDER BY p.PaymentDate DESC;

        SET @Result = 1;
        SET @MsgOut = 'Success';
    END
END
GO
