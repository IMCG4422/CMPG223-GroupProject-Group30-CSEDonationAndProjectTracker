USE CSEDatabase;
GO


CREATE PROCEDURE AddVolunteer
    @FirstName VARCHAR(30),
    @LastName VARCHAR(30),
    @Email VARCHAR(40)
AS
BEGIN
    INSERT INTO dbo.VOLUNTEER (Volunteer_FirstName, Volunteer_LastName, Volunteer_Email)
    VALUES (@FirstName, @LastName, @Email);
END;
GO


CREATE PROCEDURE GetVolunteers
AS
BEGIN
    SELECT * FROM dbo.VOLUNTEER;
END;
GO


CREATE PROCEDURE UpdateVolunteer
    @FirstName VARCHAR(30),
    @LastName VARCHAR(30),
    @Email VARCHAR(40)
AS
BEGIN
    UPDATE dbo.VOLUNTEER
    SET Volunteer_FirstName = @FirstName,
        Volunteer_LastName = @LastName,
        Volunteer_Email = @Email
    WHERE Volunteer_FirstName = @FirstName;
END;
GO


CREATE PROCEDURE DeleteVolunteer
    @FirstName VARCHAR(30)
AS
BEGIN
    DELETE FROM dbo.VOLUNTEER
    WHERE Volunteer_FirstName = @FirstName;
END;
GO