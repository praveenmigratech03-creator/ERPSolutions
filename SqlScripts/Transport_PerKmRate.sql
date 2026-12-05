/* ============================================================================
   Transport - Per Kilometer charges (admin)
   ----------------------------------------------------------------------------
   Run this against the application database (e.g. EduStringsDemo).

   Creates:
     1. TransportPerKmRate - one active "rate per km" per school, used by the
                              Pickup Point Master to calculate
                              Transport Fees = Distance (Km) x Rate per Km
   Adds sidebar menu entry & permission:
     - Transport -> Per Km Charges  (Admin, SuperAdmin)

   SAFE TO RE-RUN.
   ============================================================================ */

SET NOCOUNT ON;
GO

/* ------------------------------------------------------------------
   1) Rate per km
   ------------------------------------------------------------------ */
IF OBJECT_ID('dbo.TransportPerKmRate', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TransportPerKmRate
    (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TransportPerKmRate PRIMARY KEY,
        SchoolID      INT             NOT NULL,
        RatePerKm     DECIMAL(18,2)   NOT NULL CONSTRAINT DF_TransportPerKmRate_RatePerKm DEFAULT (0),
        EffectiveFrom DATE            NULL,
        EnteredBy     NVARCHAR(256)   NULL,
        ModifyBy      NVARCHAR(256)   NULL,
        CreatedDate   DATETIME        NOT NULL CONSTRAINT DF_TransportPerKmRate_CreatedDate DEFAULT (GETDATE()),
        ModifiedDate  DATETIME        NULL,
        IsActive      BIT             NOT NULL CONSTRAINT DF_TransportPerKmRate_IsActive DEFAULT (1)
    );
END
GO

/* One active rate per school (older rows are kept with IsActive = 0 as history). */
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_TransportPerKmRate_School_Active'
                 AND object_id = OBJECT_ID('dbo.TransportPerKmRate'))
    CREATE UNIQUE INDEX UX_TransportPerKmRate_School_Active
        ON dbo.TransportPerKmRate (SchoolID) WHERE IsActive = 1;
GO


/* ------------------------------------------------------------------
   2) Permission + role grant (Admin / SuperAdmin)
   ------------------------------------------------------------------ */
IF NOT EXISTS (SELECT 1 FROM dbo.AspNetPermissions WHERE PermissionName = 'Transport.Per Km Charges')
    INSERT INTO dbo.AspNetPermissions (PermissionName, EnteredBy, EntryDate)
    VALUES ('Transport.Per Km Charges', 'system', GETDATE());

DECLARE @PermissionId BIGINT =
    (SELECT Id FROM dbo.AspNetPermissions WHERE PermissionName = 'Transport.Per Km Charges');

INSERT INTO dbo.AspnetRolePermission (RoleId, PermissionId, EnteredBy, EntryDate)
SELECT r.Id, @PermissionId, 'system', GETDATE()
FROM dbo.AspNetRoles r
WHERE r.Name IN ('Admin', 'SuperAdmin')
  AND NOT EXISTS (SELECT 1 FROM dbo.AspnetRolePermission rp
                  WHERE rp.RoleId = r.Id AND rp.PermissionId = @PermissionId);


/* ------------------------------------------------------------------
   3) Sidebar: Transport -> Per Km Charges
   ------------------------------------------------------------------ */
IF NOT EXISTS (SELECT 1 FROM dbo.SidebarMenu WHERE Controller = 'Transport' AND Action = 'KmRate')
    INSERT INTO dbo.SidebarMenu (MainMenu, SubMenuItem, Controller, Action, Permission, Icon, UpdatedBy, UpdatedDate, SortOrder)
    VALUES ('Transport', 'Per Km Charges', 'Transport', 'KmRate', @PermissionId, 'fa fa-road', 'system', GETDATE(), 51);
GO

PRINT 'TransportPerKmRate setup complete.';
GO
