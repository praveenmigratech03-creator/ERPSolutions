-- ============================================================================
-- FeesCollection_AddTransactionId.sql
-- Adds Transaction ID support to Fees Collection (Collect Payment modal).
--
-- 1) New column Fees_StudentMonthlyPayment.TransactionId NVARCHAR(100) NULL
--    (Remarks already existed on the table and was already saved.)
-- 2) Fees_Collection_CRUD:
--      - new @TransactionId parameter
--      - CollectPayment stores it
--      - PaymentHistory returns TransactionId + Remarks
--
-- Safe to re-run (guarded ALTER TABLE; CREATE OR ALTER for the proc).
-- ============================================================================

SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.Fees_StudentMonthlyPayment','TransactionId') IS NULL
    ALTER TABLE dbo.Fees_StudentMonthlyPayment ADD TransactionId NVARCHAR(100) NULL;
GO

PRINT '=== Updating Fees_Collection_CRUD (add @TransactionId) ===';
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

    @msgOut            VARCHAR(250) OUTPUT,
    @Result            INT OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    /* ================= DETAIL =================
       Returns: student header row + one row per month (Apr..Mar) with
       TotalFees (from wizard structure), Paid (from monthly payments),
       TotalDue, Status, PLUS (NEW) a 3rd result set with the fee-type-wise
       breakdown per month, used to render "Tuition Fee ?3,000 + Transport
       Fee ?2,000" instead of a single lump amount in the Collect Payment
       modal and the printed receipt.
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
        )
        SELECT
            mn.MonthId               AS MonthNo,
            mn.MonthName,
            ISNULL(f.TotalFees, 0)   AS TotalFees,
            ISNULL(pm.Paid, 0)       AS Paid,
            ISNULL(f.TotalFees, 0) - ISNULL(pm.Paid, 0) AS TotalDue,
            CASE
                WHEN ISNULL(f.TotalFees, 0) = 0 THEN 'NA'
                WHEN ISNULL(pm.Paid, 0) >= ISNULL(f.TotalFees, 0) THEN 'Paid'
                WHEN ISNULL(pm.Paid, 0) > 0 THEN 'Partial'
                ELSE 'Pending'
            END AS Status,
            CASE WHEN mn.MonthId = (
                    -- current academic month, Apr=1..Mar=12
                    ((MONTH(GETDATE()) + 8) % 12) + 1
                 ) THEN 1 ELSE 0 END AS IsCurrentMonth
        FROM MonthNums mn
        LEFT JOIN FeesByMonth f ON f.MonthId = mn.MonthId
        LEFT JOIN PaidByMonth pm ON pm.MonthId = mn.MonthId
        ORDER BY mn.MonthId;

        -- ============================================================
        -- NEW: 3rd result set - fee-type-wise breakdown per month.
        -- Feeds the Collect Payment modal + receipt so it shows, e.g.,
        -- "Tuition Fee ?3,000 + Transport Fee ?2,000" instead of one
        -- lump "Month Fees: ?5,000" line. FeeTypeName is resolved on the
        -- C# side (FeeHead_Crud_Query 'List'), same pattern already used
        -- by GetFeeType, since the Mst_FeeType join returns NULLs here.
        -- ============================================================
        SELECT
            d.MonthId  AS MonthNo,
            d.FeeTypeId,
            SUM(d.Amount) AS Amount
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
       Inserts one payment row per (month x feeType-with-due) so partial
       fee-type collection later stays possible. Skips rows already paid.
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

            INSERT INTO dbo.Fees_StudentMonthlyPayment
                (StudentId, AcademicSessionId, ClassId, FeeTypeId, MonthId, AmountPaid, PaymentMethod, Remarks, TransactionId, EnteredBy, PaymentDate)
            SELECT
                @StudentId,
                @AcademicSessionId,
                @ClassId2,
                d.FeeTypeId,
                d.MonthId,
                d.Amount,          -- full month-fee-type amount; adjust if partial collection needed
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
        SET @msgOut = 'Success';
    END
END

GO

PRINT '=== Done ===';
GO
