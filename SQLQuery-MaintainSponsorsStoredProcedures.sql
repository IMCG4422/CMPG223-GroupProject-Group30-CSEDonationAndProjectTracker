USE CSEDatabase;
GO

-- 1. Get all sponsors
CREATE PROCEDURE GetSponsor
AS
BEGIN
    SELECT * FROM dbo.SPONSOR;
END
GO

-- 2. Add sponsor
CREATE PROCEDURE AddSponsor
    @FirstName VARCHAR(30),
    @LastName VARCHAR(30),
    @Email VARCHAR(40)
AS
BEGIN
    INSERT INTO dbo.SPONSOR (Sponsor_FirstName, Sponsor_LastName, Sponsor_Email)
    VALUES (@FirstName, @LastName, @Email);
END
GO

-- 3. Update sponsor
CREATE PROCEDURE UpdateSponsor
    @SponsorID INT,
    @FirstName VARCHAR(30),
    @LastName VARCHAR(30),
    @Email VARCHAR(40)
AS
BEGIN
    UPDATE dbo.SPONSOR
    SET Sponsor_FirstName = @FirstName,
        Sponsor_LastName  = @LastName,
        Sponsor_Email     = @Email
    WHERE Sponsor_ID = @SponsorID;
END
GO

-- 4. Delete sponsor
CREATE PROCEDURE DeleteSponsor
    @SponsorID INT
AS
BEGIN
    DELETE FROM dbo.SPONSOR
    WHERE Sponsor_ID = @SponsorID;
END
GO
