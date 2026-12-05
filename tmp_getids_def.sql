definition
----------

CREATE proc [dbo].[GetIDs](
@optMode nvarchar(100)=null,
@userid  nvarchar(100)=null,
@result int = null out,
@userName nvarchar(100) = null,
@schoolName nvarchar(200)=null out,
@schoolID int = null
)
AS
begin
if(@optMode = 'getSchoolId')
begi
