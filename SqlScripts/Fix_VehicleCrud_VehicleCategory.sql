/* ============================================================================
   FIX: Vehicle_Crud 'Create' - insert VehicleCategory

   PROBLEM
   -------
   dbo.VehicleMaster.VehicleCategory is NOT NULL with no default, but the
   existing dbo.Vehicle_Crud 'Create' INSERT never supplied a value, so every
   vehicle create threw:
       Cannot insert the value NULL into column 'VehicleCategory'
   and the application silently swallowed it -> nothing was saved.

   FIX
   ---
   Add VehicleCategory to the Create INSERT with an empty string (N'').
   All other modes (ListData / Update / Delete / GetVehicleData /
   EditStatusVehicle) are unchanged.

   This is the only change; the rest of the procedure body is byte-for-byte
   the existing definition.
   ============================================================================ */

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

CREATE OR ALTER PROCEDURE [dbo].[Vehicle_Crud](
    @Mode nvarchar(20) = null,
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
    @msgOut nvarchar(250) = null output,
    @Result int = null output
)
AS
BEGIN
    IF(@Mode = 'ListData')
    BEGIN
        SELECT VehicleId, VehicleNo, VehicleName AS BusName, VehicleModel, YearModel,
               RegistrationNo, NoOfSeats AS SeatingCapacity, VehicleType, VehiclePhoto,
               DriverName, DriverLicense AS DriverLicence, DriverMobile AS DriverContact, DriverAadhar,
               HelperName, HelperMobile AS HelperContact, HelperAadhar,
               PollutionCertificate, PollutionExpiryDate,
               FitnessCertificate, FitnessExpiryDate,
               InsuranceCertificate, InsuranceExpiryDate
        FROM VehicleMaster WHERE SchoolId = @SchoolId
    END

    IF(@Mode = 'Create')
    BEGIN
        INSERT INTO VehicleMaster
            (SchoolId, VehicleNo, VehicleName, VehicleModel, YearModel, RegistrationNo,
             NoOfSeats, VehicleType, VehicleCategory, VehiclePhoto,
             DriverName, DriverLicense, DriverMobile, DriverAadhar,
             HelperName, HelperMobile, HelperAadhar,
             PollutionCertificate, PollutionExpiryDate,
             FitnessCertificate, FitnessExpiryDate,
             InsuranceCertificate, InsuranceExpiryDate,
             EnteredBy, EntryDate)
        VALUES
            (@SchoolId, @VehicleNo, @BusName, @VehicleModel, @YearModel, @RegistrationNo,
             @SeatingCapacity, @VehicleType, N'', @VehiclePhoto,
             @DriverName, @DriverLicence, @DriverContact, @DriverAadhar,
             @HelperName, @HelperContact, @HelperAadhar,
             @PollutionCertificate, @PollutionExpiryDate,
             @FitnessCertificate, @FitnessExpiryDate,
             @InsuranceCertificate, @InsuranceExpiryDate,
             @EnteredBy, GETDATE())

        SET @msgOut = 'Record created successfully';
        SET @Result = SCOPE_IDENTITY();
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
               HelperName, HelperMobile AS HelperContact, HelperAadhar,
               PollutionCertificate, PollutionExpiryDate,
               FitnessCertificate, FitnessExpiryDate,
               InsuranceCertificate, InsuranceExpiryDate,
               EnteredBy, EntryDate
        FROM VehicleMaster WHERE VehicleId = @VehicleId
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
            HelperName = @HelperName,
            HelperMobile = @HelperContact,
            HelperAadhar = @HelperAadhar,
            PollutionCertificate = @PollutionCertificate,
            PollutionExpiryDate = @PollutionExpiryDate,
            FitnessCertificate = @FitnessCertificate,
            FitnessExpiryDate = @FitnessExpiryDate,
            InsuranceCertificate = @InsuranceCertificate,
            InsuranceExpiryDate = @InsuranceExpiryDate,
            UpdatedBy = @ModifyBy,
            updatedDate = GETDATE()
        WHERE VehicleId = @VehicleId

        SET @msgOut = 'Record Updated successfully';
        SET @Result = 1;
    END

    IF(@Mode = 'EditStatusVehicle')
    BEGIN
        UPDATE VehicleMaster SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
        WHERE VehicleId = @VehicleId
        SET @msgOut = 'Record Updated successfully';
        SET @Result = 1;
    END
END
GO
