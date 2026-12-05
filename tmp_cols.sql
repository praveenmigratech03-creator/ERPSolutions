SET NOCOUNT ON;
DECLARE @out NVARCHAR(MAX) = N'';

SELECT @out = @out + t.name + N'  ->  ' +
  STUFF((SELECT N', ' + c.name + N' ' + ty.name
         FROM sys.columns c JOIN sys.types ty ON ty.user_type_id = c.user_type_id
         WHERE c.object_id = t.object_id
           AND (c.name LIKE '%Delete%' OR c.name LIKE '%Active%' OR c.name LIKE '%Reason%' OR c.name LIKE '%Removed%')
         ORDER BY c.name
         FOR XML PATH('')), 1, 2, N'') + CHAR(13) + CHAR(10)
FROM sys.tables t
WHERE t.name IN ('Class','Section','Board','Stream','SessionMaster','AdmissionCategory','HouseMaster',
                 'ReligionMaster','TitleMaster','Category','SubCategory','Qualification','Occupation',
                 'Country','State','City','BloodGroup','DocumentType','RouteMaster','PickupPoint',
                 'Vehicle','TransportStop','FeeHead','FeeType','DocumentConfig','Document')
ORDER BY t.name;

PRINT @out;
