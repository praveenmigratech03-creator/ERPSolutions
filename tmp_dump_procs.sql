SET NOCOUNT ON;
DECLARE @names TABLE (ProcName NVARCHAR(200));
INSERT INTO @names (ProcName) VALUES
 ('BloodGroup_Crud'),('Category_Crud'),('City_Crud'),('cmspAdmissionCategory_Crud'),
 ('cmspBoard_Crud'),('cmspClass_Crud'),('cmspHouseMaster_Crud'),('cmspReligionMaster_Crud'),
 ('cmspSection_Crud'),('cmspSessionMaster_Crud'),('cmspStream_Crud'),('cmspTitleMaster_Crud'),
 ('Country_Crud'),('DocumentType_Crud'),('Occupation_Crud'),('Qualification_Crud'),('State_Crud'),
 ('PickupPoint_Crud'),('Route_Crud'),('TransportStop_Crud'),('Vehicle_Crud'),
 ('SubCategory_Crud'),('BloodGroup_Crud');

DECLARE @out NVARCHAR(MAX) = N'';
DECLARE @p NVARCHAR(200), @def NVARCHAR(MAX), @pos INT, @tail NVARCHAR(MAX);

DECLARE c CURSOR FOR SELECT ProcName FROM @names;
OPEN c;
FETCH NEXT FROM c INTO @p;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @def = (SELECT m.definition FROM sys.objects o JOIN sys.sql_modules m ON m.object_id = o.object_id
                WHERE o.name = @p AND o.type = 'P');
    IF @def IS NULL
    BEGIN
        SET @out = @out + N'#### ' + @p + N' -- NOT FOUND' + CHAR(13) + CHAR(10);
    END
    ELSE
    BEGIN
        SET @pos = CHARINDEX(N'DELETE FROM', UPPER(@def));
        IF @pos = 0 SET @pos = CHARINDEX(N'delete from', @def);
        IF @pos = 0
            SET @out = @out + N'#### ' + @p + N' -- no delete statement' + CHAR(13) + CHAR(10);
        ELSE
        BEGIN
            SET @tail = SUBSTRING(@def, @pos, 700);
            SET @out = @out + N'#### ' + @p + CHAR(13) + CHAR(10) + @tail + CHAR(13) + CHAR(10) + CHAR(13) + CHAR(10);
        END
    END
    FETCH NEXT FROM c INTO @p;
END
CLOSE c; DEALLOCATE c;

PRINT @out;
