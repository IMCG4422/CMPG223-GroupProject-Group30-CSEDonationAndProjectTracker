
-- ADD
CREATE PROCEDURE usp_AddDonationType
    @typeName        varchar(50),
    @typeDescription varchar(200) = NULL
AS
BEGIN
    INSERT INTO DONATION_TYPE(Type_Name, Type_Description)
    VALUES (@typeName, @typeDescription);
END;
GO

-- UPDATE
CREATE PROCEDURE usp_UpdateDonationType
    @typeName        varchar(50),
    @quantity       int,
    @typeDescription varchar(200) = NULL
AS
BEGIN
    UPDATE DONATION_TYPE
    SET    Type_Name        = @typeName,
           Qty_Stored       = @quantity,
           Type_Description = @typeDescription
    WHERE  Type_Name = @typeName;
END;
GO

-- DELETE
CREATE PROCEDURE usp_DeleteDonationType
    @typeName varchar(30)
AS
BEGIN
    DELETE FROM DONATION_TYPE WHERE Type_Name = @typeName;
END;
GO

-- READ
CREATE PROCEDURE usp_DisplayDonationsType
AS
SELECT *
FROM   DONATION_TYPE
ORDER  BY Type_ID;
GO