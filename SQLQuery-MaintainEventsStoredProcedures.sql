USE CSEDatabase;
GO

CREATE PROCEDURE AddEvent
    @EventName        VARCHAR(40),
    @EventDate        DATE,
    @EventDescription VARCHAR(100) = NULL,
    @EventAttendance  INT = 0
AS
BEGIN
    INSERT INTO dbo.EVENT (Event_Name, Event_Date, Event_Description, Event_Attendance)
    VALUES (@EventName, @EventDate, @EventDescription, @EventAttendance);
END;
GO

CREATE PROCEDURE GetEvents
AS
BEGIN
    SELECT * FROM dbo.EVENT ORDER BY Event_Date DESC;
END;
GO

CREATE PROCEDURE UpdateEvent
    @EventID          INT,
    @EventName        VARCHAR(40),
    @EventDate        DATE,
    @EventDescription VARCHAR(100) = NULL,
    @EventAttendance  INT = 0
AS
BEGIN
    UPDATE dbo.EVENT
    SET Event_Name        = @EventName,
        Event_Date        = @EventDate,
        Event_Description = @EventDescription
    WHERE Event_ID = @EventID;
END;
GO

CREATE PROCEDURE DeleteEvent
    @EventID INT
AS
BEGIN
    DELETE FROM dbo.EVENT
    WHERE Event_ID = @EventID;
END;
GO