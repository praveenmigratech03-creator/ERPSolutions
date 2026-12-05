-- ============================================================================
-- VehicleDraft_Setup.sql
-- Driver Licence upload (PNG/JPG/PDF) + Vehicle draft workflow:
--   1) VehicleMaster: DriverLicenceDoc (file path) + IsDraft / DraftReason
--   2) Vehicle_Crud: licence doc in Create/Update/Get/ListData,
--      new 'ListDraftVehicles' and 'RemoveFromDraft' modes
--   3) Sidebar: Transport > Draft Vehicles (admin-only permission)
--
-- Draft rule (set by the app on save):
--   Documents are NOT proper when the driver licence document is missing, or
--   any of Pollution / Fitness / Insurance certificates is missing or expired.
--   Admin can review drafts under Transport > Draft Vehicles and remove them
--   from draft (the record then shows everywhere as a normal vehicle).
--
-- Safe to re-run (all inserts are guarded).
-- ============================================================================

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

PRINT '=== 1) VehicleMaster columns ===';
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.VehicleMaster') AND name = 'DriverLicenceDoc')
    ALTER TABLE dbo.VehicleMaster ADD DriverLicenceDoc NVARCHAR(1000) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.VehicleMaster') AND name = 'IsDraft')
    ALTER TABLE dbo.VehicleMaster ADD IsDraft BIT NOT NULL DEFAULT 0;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.VehicleMaster') AND name = 'DraftReason')
    ALTER TABLE dbo.VehicleMaster ADD DraftReason NVARCHAR(500) NULL;
GO

PRINT '=== 2) Vehicle_Crud ===';
GO
IF OBJECT_ID('dbo.Vehicle_Crud') IS NOT NULL
    DROP PROCEDURE dbo.Vehicle_Crud;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE PROCEDURE [dbo].[Vehicle_Crud](
    @Mode nvarchar(30) = null,
    @SchoolId int = null,
    @VehicleId int = null,

    @VehicleNo varchar(30) = null,
    @BusName varchar(50) = null,
    @VehicleModel varchar(50) = null,
    @YearModel varchar(10) = null,
    @RegistrationNo varchar(30) = null,
    @SeatingCapacity int = null,
    @VehicleType varchar(50) = null,
    @VehiclePhoto varchar(250) = null,

    @DriverName varchar(50) = null,
    @DriverLicence varchar(50) = null,
    @DriverContact varchar(20) = null,
    @DriverAadhar varchar(250) = null,
    @DriverLicenceDoc varchar(1000) = null,

    @HelperName varchar(50) = null,
    @HelperContact varchar(20) = null,
    @HelperAadhar varchar(250) = null,

    @PollutionCertificate varchar(250) = null,
    @PollutionExpiryDate date = null,
    @FitnessCertificate varchar(250) = null,
    @FitnessExpiryDate date = null,
    @InsuranceCertificate varchar(250) = null,
    @InsuranceExpiryDate date = null,

    @EnteredBy varchar(100) = null,
    @ModifyBy varchar(100) = null,
    @IsDraft bit = null,
    @DraftReason nvarchar(500) = null,
    @msgOut nvarchar(250) = null output,
    @Result int = null output
)
AS
BEGIN
    IF(@Mode = 'ListData')
    BEGIN
        -- Drafts are included so admin can fix their documents on the main
        -- page too; the UI badges them as DRAFT. DraftReason explains why.
        SELECT VehicleId, VehicleNo, VehicleName AS BusName, VehicleModel, YearModel,
               RegistrationNo, NoOfSeats AS SeatingCapacity, VehicleType, VehiclePhoto,
               DriverName, DriverLicense AS DriverLicence, DriverMobile AS DriverContact, DriverAadhar,
               DriverLicenceDoc,
               HelperName, HelperMobile AS HelperContact, HelperAadhar,
               PollutionCertificate, PollutionExpiryDate,
               FitnessCertificate, FitnessExpiryDate,
               InsuranceCertificate, InsuranceExpiryDate,
               IsDraft, DraftReason
        FROM VehicleMaster WHERE SchoolId = @SchoolId
    END

    IF(@Mode = 'ListDraftVehicles')
    BEGIN
        SELECT VehicleId, VehicleNo, VehicleName AS BusName, VehicleModel, YearModel,
               RegistrationNo, NoOfSeats AS SeatingCapacity, VehicleType, VehiclePhoto,
               DriverName, DriverLicense AS DriverLicence, DriverMobile AS DriverContact, DriverAadhar,
               DriverLicenceDoc,
               HelperName, HelperMobile AS HelperContact, HelperAadhar,
               PollutionCertificate, PollutionExpiryDate,
               FitnessCertificate, FitnessExpiryDate,
               InsuranceCertificate, InsuranceExpiryDate,
               IsDraft, DraftReason
        FROM VehicleMaster WHERE SchoolId = @SchoolId AND IsDraft = 1
    END

    IF(@Mode = 'Create')
    BEGIN
        INSERT INTO VehicleMaster
            (SchoolId, VehicleNo, VehicleName, VehicleModel, YearModel, RegistrationNo,
             NoOfSeats, VehicleType, VehicleCategory, VehiclePhoto,
             DriverName, DriverLicense, DriverMobile, DriverAadhar, DriverLicenceDoc,
             HelperName, HelperMobile, HelperAadhar,
             PollutionCertificate, PollutionExpiryDate,
             FitnessCertificate, FitnessExpiryDate,
             InsuranceCertificate, InsuranceExpiryDate,
             IsDraft, DraftReason,
             EnteredBy, EntryDate)
        VALUES
             (@SchoolId, @VehicleNo, @BusName, @VehicleModel, @YearModel, @RegistrationNo,
             @SeatingCapacity, @VehicleType, N'', @VehiclePhoto,
             @DriverName, @DriverLicence, @DriverContact, @DriverAadhar, @DriverLicenceDoc,
             @HelperName, @HelperContact, @HelperAadhar,
             @PollutionCertificate, @PollutionExpiryDate,
             @FitnessCertificate, @FitnessExpiryDate,
             @InsuranceCertificate, @InsuranceExpiryDate,
             ISNULL(@IsDraft, 0), @DraftReason,
             @EnteredBy, GETDATE())

        SET @msgOut = 'Record created successfully';
        SET @Result = SCOPE_IDENTITY();
    END

    IF(@Mode = 'Update')
    BEGIN
        UPDATE VehicleMaster SET
            VehicleNo = @VehicleNo,
            VehicleName = @BusName,
            VehicleModel = @VehicleModel,
            YearModel = @YearModel,
            RegistrationNo = @RegistrationNo,
            NoOfSeats = @SeatingCapacity,
            VehicleType = @VehicleType,
            VehiclePhoto = @VehiclePhoto,
            DriverName = @DriverName,
            DriverLicense = @DriverLicence,
            DriverMobile = @DriverContact,
            DriverAadhar = @DriverAadhar,
            DriverLicenceDoc = @DriverLicenceDoc,
            HelperName = @HelperName,
            HelperMobile = @HelperContact,
            HelperAadhar = @HelperAadhar,
            PollutionCertificate = @PollutionCertificate,
            PollutionExpiryDate = @PollutionExpiryDate,
            FitnessCertificate = @FitnessCertificate,
            FitnessExpiryDate = @FitnessExpiryDate,
            InsuranceCertificate = @InsuranceCertificate,
            InsuranceExpiryDate = @InsuranceExpiryDate,
            IsDraft = ISNULL(@IsDraft, 0),
            DraftReason = @DraftReason,
            UpdatedBy = @ModifyBy,
            updatedDate = GETDATE()
        WHERE VehicleId = @VehicleId

        SET @msgOut = 'Record Updated successfully';
        SET @Result = 1;
    END

    IF(@Mode = 'Delete')
    BEGIN
        DELETE FROM VehicleMaster WHERE VehicleId = @VehicleId
        SET @msgOut = 'Record Deleted successfully';
        SET @Result = 1;
    END

    IF(@Mode = 'GetVehicleData')
    BEGIN
        SELECT SchoolId, VehicleId, VehicleNo, VehicleName AS BusName, VehicleModel, YearModel,
               RegistrationNo, NoOfSeats AS SeatingCapacity, VehicleType, VehiclePhoto,
               DriverName, DriverLicense AS DriverLicence, DriverMobile AS DriverContact, DriverAadhar,
               DriverLicenceDoc,
               HelperName, HelperMobile AS HelperContact, HelperAadhar,
               PollutionCertificate, PollutionExpiryDate,
               FitnessCertificate, FitnessExpiryDate,
               InsuranceCertificate, InsuranceExpiryDate,
               IsDraft, DraftReason,
               EnteredBy, EntryDate
        FROM VehicleMaster WHERE VehicleId = @VehicleId
    END

    IF(@Mode = 'EditStatusVehicle')
    BEGIN
        UPDATE VehicleMaster SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
        WHERE VehicleId = @VehicleId
        SET @msgOut = 'Record Updated successfully';
        SET @Result = 1;
    END

    -- Admin action from Transport > Draft Vehicles:
    -- clears the draft flag; the vehicle then shows as a normal record.
    IF(@Mode = 'RemoveFromDraft')
    BEGIN
        UPDATE VehicleMaster SET
            IsDraft = 0,
            DraftReason = NULL,
            UpdatedBy = @ModifyBy,
            updatedDate = GETDATE()
        WHERE VehicleId = @VehicleId AND IsDraft = 1

        IF @@ROWCOUNT > 0
        BEGIN
            SET @msgOut = 'Vehicle removed from draft successfully';
            SET @Result = 1;
        END
        ELSE
        BEGIN
            SET @msgOut = 'Vehicle not found in draft';
            SET @Result = 0;
        END
    END
END
GO

PRINT '=== 3) Transport > Draft Vehicles menu (admin only) ===';
GO
DECLARE @permId BIGINT;

IF NOT EXISTS (SELECT 1 FROM AspNetPermissions WHERE PermissionName = N'Transport.Draft Vehicles')
    INSERT INTO AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES (N'Transport.Draft Vehicles', N'system', GETDATE());

SELECT @permId = Id FROM AspNetPermissions WHERE PermissionName = N'Transport.Draft Vehicles';

IF NOT EXISTS (SELECT 1 FROM SidebarMenu WHERE Controller = 'Transport' AND Action = 'DraftVehicles')
    INSERT INTO SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, SortOrder, UpdatedBy, UpdatedDate)
    SELECT N'Transport', N'Draft Vehicles', 'Transport', 'DraftVehicles', @permId,
           N'fa fa-file-text-o', ISNULL(MAX(SortOrder), 0) + 1, N'system', GETDATE()
    FROM SidebarMenu;

-- Admin role gets the new permission (draft review is an admin authority)
INSERT INTO AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.RoleId, @permId, N'system', GETDATE()
FROM (SELECT DISTINCT RoleId FROM AspnetRolePermission WHERE PermissionId = 7) r   -- 'Transport' module permission
WHERE NOT EXISTS (SELECT 1 FROM AspnetRolePermission x
                  WHERE x.RoleId = r.RoleId AND x.PermissionId = @permId);

PRINT '=== Done ===';
GO
