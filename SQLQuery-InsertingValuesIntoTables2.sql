INSERT INTO EVENT_DONATION (Event_ID, Type_ID, Qty_Allocated)
VALUES
(1, 1, 5000),
(2, 2, 1000),
(3, 3, 2000),
(4, 1, 3000),
(5, 2, 4000);

INSERT INTO SPONSOR_DONATION (Sponsor_ID, Type_ID, Qty_Received, Date_Received)
VALUES
(1, 1, 5000, '2025-09-10'),
(2, 2, 1000, '2025-10-15'),
(3, 3, 2000, '2025-11-01'),
(4, 1, 3000, '2025-12-05'),
(5, 2, 4000, '2026-01-20');

INSERT INTO EVENT_VOLUNTEER (Event_ID, Volunteer_ID, Hrs_Volunteered)
VALUES
(1, 1, 5),
(2, 2, 10),
(3, 3, 8),
(4, 4, 6.5),
(5, 5, 7);