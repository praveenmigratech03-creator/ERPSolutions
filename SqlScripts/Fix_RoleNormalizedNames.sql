/* ============================================================================
   ASP.NET Identity looks roles up by NormalizedName. A role inserted directly
   in SQL (for example the existing "Super Admin" row) can have a NULL
   NormalizedName; IsInRole / IsInRoleAsync then never matches it and the role
   cannot be used at login.

   Safe to re-run: only fills blank NormalizedName values.
   ============================================================================ */
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

UPDATE dbo.AspNetRoles
   SET NormalizedName = UPPER(Name)
 WHERE NormalizedName IS NULL
    OR LTRIM(RTRIM(NormalizedName)) = '';
GO

PRINT 'Role normalized names are ready.';
GO
