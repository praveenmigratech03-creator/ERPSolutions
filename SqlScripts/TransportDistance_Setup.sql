/* ============================================================================
   Transport distance: pickup point address + coordinates and the school
   (route origin) address. Distance is calculated by TransportController through
   the free OpenStreetMap Nominatim geocoder and the OSRM driving router.
   ============================================================================ */
SET NOCOUNT ON;
GO

IF COL_LENGTH('dbo.PickupPoint', 'Address') IS NULL
    ALTER TABLE dbo.PickupPoint ADD Address NVARCHAR(500) NULL;
GO
IF COL_LENGTH('dbo.PickupPoint', 'Latitude') IS NULL
    ALTER TABLE dbo.PickupPoint ADD Latitude DECIMAL(9,6) NULL;
GO
IF COL_LENGTH('dbo.PickupPoint', 'Longitude') IS NULL
    ALTER TABLE dbo.PickupPoint ADD Longitude DECIMAL(9,6) NULL;
GO

IF OBJECT_ID('dbo.TransportOrigin', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TransportOrigin
    (
        SchoolID      INT NOT NULL CONSTRAINT PK_TransportOrigin PRIMARY KEY,
        OriginAddress NVARCHAR(500) NULL,
        Latitude      DECIMAL(9,6) NULL,
        Longitude     DECIMAL(9,6) NULL,
        UpdatedBy     NVARCHAR(256) NULL,
        UpdatedOn     DATETIME NULL
    );
END
GO

SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER PROCEDURE dbo.PickupPoint_Crud
    @PickupPointId INT = NULL,
    @RouteId INT = NULL,
    @PickupPointName NVARCHAR(400) = NULL,
    @VehicleId INT = NULL,
    @Distance DECIMAL(18, 2) = NULL,
    @TransportFees DECIMAL(18, 2) = NULL,
    @PickupTime NVARCHAR(20) = NULL,
    @DropTime NVARCHAR(20) = NULL,
    @SchoolId INT = NULL,
    @EnteredBy NVARCHAR(400) = NULL,
    @ModifyBy NVARCHAR(400) = NULL,
    @Address NVARCHAR(500) = NULL,
    @Latitude DECIMAL(9,6) = NULL,
    @Longitude DECIMAL(9,6) = NULL,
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
               pp.Address,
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
               Distance, TransportFees, PickupTime,
               Address, Latitude, Longitude
        FROM dbo.PickupPoint
        WHERE PickupPointId = @PickupPointId;
    END

    IF (@Mode = 'Create')
    BEGIN
        INSERT INTO dbo.PickupPoint
            (RouteId, PickupPointName, VehicleId, Distance, TransportFees,
             PickupTime, DropTime, SchoolId, EnteredBy, CreatedDate, IsActive,
             Address, Latitude, Longitude)
        VALUES
            (@RouteId, @PickupPointName, @VehicleId, @Distance, @TransportFees,
             @PickupTime, @DropTime, @SchoolId, @EnteredBy, GETDATE(), 1,
             @Address, @Latitude, @Longitude);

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
            DropTime       = @DropTime,
            Address        = @Address,
            Latitude       = @Latitude,
            Longitude      = @Longitude,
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
