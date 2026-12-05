/* ============================================================
   Pickup Point + Month-wise Transport Fees
   ------------------------------------------------------------
   1. PickupPoint_Crud      - CRUD for dbo.PickupPoint (Create,
                              Update, Delete, ListData, GetPickupPointData)
   2. PickupPointFees       - month-wise fee per pickup point
   3. PickupPointFees_Crud  - ListFees / SaveFee / DeleteByPickupPoint

   Safe to re-run (DROP + CREATE). No existing tables are altered.
   ============================================================ */

SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.PickupPointFees_Crud', 'P') IS NOT NULL
    DROP PROCEDURE dbo.PickupPointFees_Crud;
GO

IF OBJECT_ID('dbo.PickupPoint_Crud', 'P') IS NOT NULL
    DROP PROCEDURE dbo.PickupPoint_Crud;
GO

IF OBJECT_ID('dbo.PickupPointFees', 'U') IS NOT NULL
    DROP TABLE dbo.PickupPointFees;
GO

/* ---------- 1. PickupPoint_Crud ---------- */
CREATE PROCEDURE dbo.PickupPoint_Crud
    @PickupPointId INT = NULL,
    @RouteId INT = NULL,
    @PickupPointName NVARCHAR(400) = NULL,
    @VehicleId INT = NULL,
    @Distance DECIMAL(18, 2) = NULL,
    @TransportFees DECIMAL(18, 2) = NULL,
    @PickupTime NVARCHAR(20) = NULL,
    @SchoolId INT = NULL,
    @EnteredBy NVARCHAR(400) = NULL,
    @ModifyBy NVARCHAR(400) = NULL,
    @Mode NVARCHAR(50) = 'ListData',
    @msgOut NVARCHAR(250) = NULL OUTPUT,
    @Result INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Mode = 'ListData')
    BEGIN
        SELECT pp.PickupPointId,
               pp.RouteId,
               r.RouteName,
               pp.PickupPointName,
               pp.VehicleId,
               v.VehicleName AS VehicleName,
               pp.Distance,
               pp.TransportFees,
               pp.PickupTime
        FROM dbo.PickupPoint pp
        INNER JOIN dbo.RouteMaster r     ON r.RouteId = pp.RouteId
        INNER JOIN dbo.VehicleMaster v   ON v.VehicleId = pp.VehicleId
        WHERE pp.SchoolId = @SchoolId
          AND pp.IsActive = 1
        ORDER BY pp.PickupPointName;
    END

    IF (@Mode = 'GetPickupPointData')
    BEGIN
        SELECT PickupPointId, RouteId, PickupPointName, VehicleId,
               Distance, TransportFees, PickupTime
        FROM dbo.PickupPoint
        WHERE PickupPointId = @PickupPointId;
    END

    IF (@Mode = 'Create')
    BEGIN
        INSERT INTO dbo.PickupPoint
            (RouteId, PickupPointName, VehicleId, Distance, TransportFees,
             PickupTime, SchoolId, EnteredBy, CreatedDate, IsActive)
        VALUES
            (@RouteId, @PickupPointName, @VehicleId, @Distance, @TransportFees,
             @PickupTime, @SchoolId, @EnteredBy, GETDATE(), 1);

        SET @Result = SCOPE_IDENTITY();
        SET @msgOut = 'Record saved successfully';
    END

    IF (@Mode = 'Update')
    BEGIN
        UPDATE dbo.PickupPoint
        SET RouteId        = @RouteId,
            PickupPointName = @PickupPointName,
            VehicleId      = @VehicleId,
            Distance       = @Distance,
            TransportFees  = @TransportFees,
            PickupTime     = @PickupTime,
            ModifyBy       = @ModifyBy,
            ModifiedDate   = GETDATE()
        WHERE PickupPointId = @PickupPointId;

        SET @Result = @@ROWCOUNT;
        SET @msgOut = 'Record updated successfully';
    END

    IF (@Mode = 'Delete')
    BEGIN
        DELETE FROM dbo.PickupPoint WHERE PickupPointId = @PickupPointId;
        SET @Result = 1;
        SET @msgOut = 'Record Deleted successfully';
    END

    IF @msgOut IS NULL SET @msgOut = 'Done';
END;
GO

/* ---------- 2. PickupPointFees table ---------- */
CREATE TABLE dbo.PickupPointFees
(
    PickupPointFeeId INT IDENTITY(1, 1) NOT NULL CONSTRAINT PK_PickupPointFees PRIMARY KEY,
    PickupPointId    INT NOT NULL,
    SchoolId         INT NOT NULL,
    FeeMonth         INT NOT NULL,              -- 1 = January ... 12 = December (UI order: April-March)
    TransportFees    DECIMAL(18, 2) NOT NULL,
    EnteredBy        NVARCHAR(400) NULL,
    ModifyBy         NVARCHAR(400) NULL,
    EnteredOn        DATETIME NULL,
    ModifiedOn       DATETIME NULL
);
GO

/* ---------- 3. PickupPointFees_Crud ---------- */
CREATE PROCEDURE dbo.PickupPointFees_Crud
    @PickupPointFeeId INT = NULL,
    @PickupPointId INT = NULL,
    @SchoolId INT = NULL,
    @FeeMonth INT = NULL,
    @TransportFees DECIMAL(18, 2) = NULL,
    @EnteredBy NVARCHAR(400) = NULL,
    @ModifyBy NVARCHAR(400) = NULL,
    @Mode NVARCHAR(50) = 'ListFees',
    @msgOut NVARCHAR(250) = NULL OUTPUT,
    @Result INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF (@Mode = 'ListFees')
    BEGIN
        SELECT PickupPointFeeId, PickupPointId, SchoolId, FeeMonth, TransportFees
        FROM dbo.PickupPointFees
        WHERE PickupPointId = @PickupPointId
        ORDER BY CASE WHEN FeeMonth >= 4 THEN FeeMonth - 4 ELSE FeeMonth + 8 END; -- April..March
    END

    IF (@Mode = 'SaveFee')
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.PickupPointFees
                   WHERE PickupPointId = @PickupPointId AND FeeMonth = @FeeMonth)
        BEGIN
            UPDATE dbo.PickupPointFees
            SET TransportFees = @TransportFees,
                ModifyBy      = @ModifyBy,
                ModifiedOn    = GETDATE()
            WHERE PickupPointId = @PickupPointId AND FeeMonth = @FeeMonth;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.PickupPointFees
                (PickupPointId, SchoolId, FeeMonth, TransportFees, EnteredBy, EnteredOn)
            VALUES
                (@PickupPointId, @SchoolId, @FeeMonth, @TransportFees, @EnteredBy, GETDATE());
        END
        SET @Result = 1;
    END

    IF (@Mode = 'DeleteByPickupPoint')
    BEGIN
        DELETE FROM dbo.PickupPointFees WHERE PickupPointId = @PickupPointId;
        SET @Result = @@ROWCOUNT;
    END

    IF (@Mode = 'DeleteByMonth')
    BEGIN
        DELETE FROM dbo.PickupPointFees
        WHERE PickupPointId = @PickupPointId AND FeeMonth = @FeeMonth;
        SET @Result = @@ROWCOUNT;
    END

    IF @msgOut IS NULL SET @msgOut = 'Done';
END;
GO
