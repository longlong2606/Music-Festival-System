-- ==============================================================================
-- COMP1551: Application Development - Coursework
-- Task 2: Sample Data Script (sampledata.sql)
-- System: Music Festival Operations Management System
-- Minimum required:
--   - 2 Performers (each with at least 2 genres)
--   - 2 Crew members (testing FullTime & PartTime rules)
--   - 2 Vendors (each with at least 3 categories)
-- ==============================================================================

USE FestivalDB;

-- 1. Insert Master Lookup Data for Genres
INSERT INTO Genres (GenreName) VALUES 
('Electronic / EDM'),
('Rock / Alternative'),
('Indie Pop'),
('Hip-Hop / Rap'),
('Jazz Fusion');

-- 2. Insert Master Lookup Data for Product Categories
INSERT INTO Categories (CategoryName) VALUES 
('Street Food & BBQ'),
('Craft Beer & Beverages'),
('Vegan & Vegetarian'),
('Official Band Merchandise'),
('Festival Clothing & Accessories'),
('Handmade Crafts');

-- 3. Insert Performers (Requirement: At least 2 performers, each with 2 genres)
-- Performer 1: Martin Garrix (DJ / Electronic & Indie Pop)
INSERT INTO Persons (PersonID, Name, Telephone, Email, Role) VALUES 
(1, 'Martin Garrix', '0912345678', 'martin.garrix@festival.com', 'Performer');

INSERT INTO Performers (PersonID, Fee) VALUES 
(1, 15000.00);

-- 2 genres for Performer 1
INSERT INTO PerformerGenres (PersonID, GenreID) VALUES 
(1, 1), -- Electronic / EDM
(1, 3); -- Indie Pop

-- Performer 2: Imagine Dragons (Band / Rock & Indie Pop)
INSERT INTO Persons (PersonID, Name, Telephone, Email, Role) VALUES 
(2, 'Imagine Dragons', '0987654321', 'contact@imaginedragons.com', 'Performer');

INSERT INTO Performers (PersonID, Fee) VALUES 
(2, 25000.00);

-- 2 genres for Performer 2
INSERT INTO PerformerGenres (PersonID, GenreID) VALUES 
(2, 2), -- Rock / Alternative
(2, 3); -- Indie Pop


-- 4. Insert Crew Members (Requirement: At least 2 crew members)
-- Crew 1: Alice Johnson - Sound Engineer (FullTime, 35 hrs/wk, valid range 25-40)
INSERT INTO Persons (PersonID, Name, Telephone, Email, Role) VALUES 
(3, 'Alice Johnson', '0933112233', 'alice.sound@festivalcrew.org', 'Crew');

INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES 
(3, 28.50, 'FullTime', 35);

-- Crew 2: Bob Smith - Stage Setup / Volunteer (PartTime, 18 hrs/wk, valid range 1-24)
INSERT INTO Persons (PersonID, Name, Telephone, Email, Role) VALUES 
(4, 'Bob Smith', '0944556677', 'bob.volunteer@festivalcrew.org', 'Crew');

INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours) VALUES 
(4, 16.00, 'PartTime', 18);


-- 5. Insert Vendors (Requirement: At least 2 vendors, each with 3 categories)
-- Vendor 1: David Nguyen (Burger & Drinks Stall - 3 categories)
INSERT INTO Persons (PersonID, Name, Telephone, Email, Role) VALUES 
(5, 'David Nguyen', '0977889900', 'david@tastybites.vn', 'Vendor');

INSERT INTO Vendors (PersonID, StallName) VALUES 
(5, 'Tasty Bites Food & Bar');

-- 3 categories for Vendor 1
INSERT INTO VendorCategories (PersonID, CategoryID) VALUES 
(5, 1), -- Street Food & BBQ
(5, 2), -- Craft Beer & Beverages
(5, 3); -- Vegan & Vegetarian

-- Vendor 2: Emma Watson (Festival Gear & Merch - 3 categories)
INSERT INTO Persons (PersonID, Name, Telephone, Email, Role) VALUES 
(6, 'Emma Watson', '0966554433', 'emma@festgear.com', 'Vendor');

INSERT INTO Vendors (PersonID, StallName) VALUES 
(6, 'Boho Vibes Apparel');

-- 3 categories for Vendor 2
INSERT INTO VendorCategories (PersonID, CategoryID) VALUES 
(6, 4), -- Official Band Merchandise
(6, 5), -- Festival Clothing & Accessories
(6, 6); -- Handmade Crafts
