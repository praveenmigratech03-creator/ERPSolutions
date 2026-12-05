definition
----------

CREATE   PROCEDURE [dbo].[Vehicle_Crud](
    @Mode nvarchar(20) = null,
    @SchoolId int = null,
    @VehicleId int = null,

    @VehicleNo varchar(30) = null,
    @BusName varchar(50) = null,
    @VehicleModel varchar(50) = null,
    @YearModel varchar(
