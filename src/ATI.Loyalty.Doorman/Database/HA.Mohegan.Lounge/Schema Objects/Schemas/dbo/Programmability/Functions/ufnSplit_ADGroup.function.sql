CREATE FUNCTION [dbo].[ufnSplit_ADGroup](@list NVARCHAR(MAX))
   RETURNS @tbl TABLE (ID INT NOT NULL)
AS
BEGIN

   IF (@list IS NULL OR LEN(@list) = 0)
   BEGIN
		RETURN
   END	

   DECLARE @pos INT, @nextpos INT, @valuelen INT
   DECLARE @ActiveDirectoryGroupId BIGINT
   SELECT @pos = 0, @nextpos = 1

   WHILE @nextpos > 0
   BEGIN
      SET @nextpos = CHARINDEX(',', @list, @pos + 1)
      SET @valuelen = CASE WHEN @nextpos > 0 THEN @nextpos ELSE len(@list) + 1 END - @pos - 1
      INSERT @tbl (ID) SELECT ADGroupId from UC_U_ADGroup where ADGroupName=CONVERT(VARCHAR, SUBSTRING(@list, @pos + 1, @valuelen))
      SET @pos = @nextpos
   END
  RETURN
END