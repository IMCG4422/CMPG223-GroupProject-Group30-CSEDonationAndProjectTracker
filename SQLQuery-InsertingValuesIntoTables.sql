INSERT INTO VOLUNTEER (Volunteer_FirstName, Volunteer_LastName, Volunteer_Email)
VALUES
('Jane',  'Smith', 'jane.smith@example.com'),
('Mike',  'Brown', 'mike.brown@example.com'),
('Sarah', 'Lee',   'sarah.lee@example.com'),
('Emily', 'Davis', 'emily.davis@example.com'),
('Tom',   'Wilson','tom.wilson@example.com');

INSERT INTO SPONSOR (Sponsor_FirstName, Sponsor_LastName, Sponsor_Email)
VALUES
('ABC',  'Corp', 'abccorp@example.com'),
('John',  'Doe', 'john.doe@example.com'),
('XYZ', 'Charity',   'charoty@xyz.com'),
('Green', 'Earth', 'contact@greenearth.com'),
('Tech',   'Innovators','tech@example.com');

INSERT INTO EVENT (Event_Name, Event_Date, Event_Attendance, Event_Description)
VALUES
('Charity Run', '2025-09-15', 500, 'Annual charity run with hostel sleep'),
('Fundraiser Gala', '2025-10-20', 300, 'Gala dinner for fundraising'),
('Book Drive', '2025-11-05', 200, 'Collecting books for disadvantaged schools'),
('Barefoot Day', '2025-12-10', 150, 'Raise awareness for children who cannot afford shoes'),
('Health Fair', '2026-01-15', 400, 'Free health check-ups from nursing students');

INSERT INTO DONATION_TYPE (Type_Name, Qty_Stored, Type_Description)
VALUES
('Food', 150, 'Any item that is edible'),
('Clothes', 200, 'Items of clothing that are still able to be worn'),
('Money', 8000, 'Monetary donations'),
('Books', 50, 'Books of various reading levels');

