/* ============================================================================
   ONE-TIME MIGRATION: copy existing Pollution / Fitness / Insurance
   certificates from dbo.VehicleMaster into dbo.VehicleDocuments.

   WHEN TO RUN
   -----------
   Run ONCE, AFTER VehicleDocuments.sql, and BEFORE the updated application
   code is deployed (so the old certificates are captured before the UI stops
   writing them).

   SAFETY
   ------
   - Re-run safe: each (VehicleId, DocumentType) pair is inserted only if no
     VehicleDocuments record for that vehicle + type exists yet.
   - Wrapped in a transaction; on error everything is rolled back.
   - Does NOT modify dbo.VehicleMaster or its certificate columns
     (PollutionCertificate, PollutionExpiryDate, FitnessCertificate,
     FitnessExpiryDate, InsuranceCertificate, InsuranceExpiryDate).
   - Does NOT insert duplicates: guarded by NOT EXISTS per row.
   - Legacy IssueDate is unknown -> NULL. Notified = 0 so genuinely expiring
     legacy documents can still trigger one reminder.
   ============================================================================ */

-- Required for DML on VehicleDocuments (it carries a filtered index); sqlcmd
-- defaults to QUOTED_IDENTIFIER OFF.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.VehicleDocuments', N'U') IS NOT NULL
    BEGIN
        -- Pollution Certificate
        INSERT INTO dbo.VehicleDocuments (VehicleId, SchoolId, DocumentType, FilePath, IssueDate, ExpiryDate, Notified, EnteredBy, EnteredOn, IsActive)
        SELECT vm.VehicleId, vm.SchoolID, 'Pollution Certificate', vm.PollutionCertificate, NULL, vm.PollutionExpiryDate, 0, NULL, GETDATE(), 1
        FROM dbo.VehicleMaster vm
        WHERE vm.PollutionCertificate IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.VehicleDocuments vd
                          WHERE vd.VehicleId = vm.VehicleId
                            AND vd.DocumentType = 'Pollution Certificate');

        -- Fitness Certificate
        INSERT INTO dbo.VehicleDocuments (VehicleId, SchoolId, DocumentType, FilePath, IssueDate, ExpiryDate, Notified, EnteredBy, EnteredOn, IsActive)
        SELECT vm.VehicleId, vm.SchoolID, 'Fitness Certificate', vm.FitnessCertificate, NULL, vm.FitnessExpiryDate, 0, NULL, GETDATE(), 1
        FROM dbo.VehicleMaster vm
        WHERE vm.FitnessCertificate IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.VehicleDocuments vd
                          WHERE vd.VehicleId = vm.VehicleId
                            AND vd.DocumentType = 'Fitness Certificate');

        -- Insurance Certificate
        INSERT INTO dbo.VehicleDocuments (VehicleId, SchoolId, DocumentType, FilePath, IssueDate, ExpiryDate, Notified, EnteredBy, EnteredOn, IsActive)
        SELECT vm.VehicleId, vm.SchoolID, 'Insurance Certificate', vm.InsuranceCertificate, NULL, vm.InsuranceExpiryDate, 0, NULL, GETDATE(), 1
        FROM dbo.VehicleMaster vm
        WHERE vm.InsuranceCertificate IS NOT NULL
          AND NOT EXISTS (SELECT 1 FROM dbo.VehicleDocuments vd
                          WHERE vd.VehicleId = vm.VehicleId
                            AND vd.DocumentType = 'Insurance Certificate');
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
