-- ==============================================================================
-- COMP1551: Application Development - Coursework
-- Task 2: Database Schema (databasescheme.sql)
-- System: Music Festival Operations Management System
-- Database Engine: MySQL / MariaDB
-- ==============================================================================

-- 1. Create Database
DROP DATABASE IF EXISTS FestivalDB;
CREATE DATABASE FestivalDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE FestivalDB;

-- 2. Persons Table (Base entity for all roles)
-- Stores common attributes: PersonID, Name, Telephone, Email, Role
CREATE TABLE Persons (
    PersonID INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(100) NOT NULL,
    Telephone VARCHAR(20) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Role ENUM('Performer', 'Crew', 'Vendor') NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT CHK_Person_Email CHECK (Email LIKE '%_@__%.__%')
) ENGINE=InnoDB;

-- 3. Performers Table (Derived entity from Person)
-- Stores role-specific attribute: Fee
CREATE TABLE Performers (
    PersonID INT PRIMARY KEY,
    Fee DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_Performer_Person FOREIGN KEY (PersonID) 
        REFERENCES Persons(PersonID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT CHK_Performer_Fee CHECK (Fee >= 0)
) ENGINE=InnoDB;

-- 4. Genres Master Table
CREATE TABLE Genres (
    GenreID INT AUTO_INCREMENT PRIMARY KEY,
    GenreName VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 5. PerformerGenres Link Table (Bridge table supporting M:N relationship)
-- Allows one performer to have multiple genres
CREATE TABLE PerformerGenres (
    PersonID INT NOT NULL,
    GenreID INT NOT NULL,
    PRIMARY KEY (PersonID, GenreID),
    CONSTRAINT FK_PG_Performer FOREIGN KEY (PersonID) 
        REFERENCES Performers(PersonID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_PG_Genre FOREIGN KEY (GenreID) 
        REFERENCES Genres(GenreID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 6. Crew Table (Derived entity from Person)
-- Stores role-specific attributes: HourlyRate, EmploymentType, WeeklyHours
-- Includes check constraint to enforce business logic for FullTime (25-40) and PartTime (1-24)
CREATE TABLE Crew (
    PersonID INT PRIMARY KEY,
    HourlyRate DECIMAL(8, 2) NOT NULL,
    EmploymentType ENUM('FullTime', 'PartTime') NOT NULL,
    WeeklyHours INT NOT NULL,
    CONSTRAINT FK_Crew_Person FOREIGN KEY (PersonID) 
        REFERENCES Persons(PersonID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT CHK_Crew_Rate CHECK (HourlyRate > 0),
    CONSTRAINT CHK_Crew_Hours CHECK (
        (EmploymentType = 'FullTime' AND WeeklyHours BETWEEN 25 AND 40) OR
        (EmploymentType = 'PartTime' AND WeeklyHours BETWEEN 1 AND 24)
    )
) ENGINE=InnoDB;

-- 7. Vendors Table (Derived entity from Person)
-- Stores role-specific attribute: StallName / VendorName
CREATE TABLE Vendors (
    PersonID INT PRIMARY KEY,
    StallName VARCHAR(100) NOT NULL,
    CONSTRAINT FK_Vendor_Person FOREIGN KEY (PersonID) 
        REFERENCES Persons(PersonID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

-- 8. Categories Master Table
CREATE TABLE Categories (
    CategoryID INT AUTO_INCREMENT PRIMARY KEY,
    CategoryName VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

-- 9. VendorCategories Link Table (Bridge table supporting M:N relationship)
-- Allows one vendor to have multiple product categories
CREATE TABLE VendorCategories (
    PersonID INT NOT NULL,
    CategoryID INT NOT NULL,
    PRIMARY KEY (PersonID, CategoryID),
    CONSTRAINT FK_VC_Vendor FOREIGN KEY (PersonID) 
        REFERENCES Vendors(PersonID) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT FK_VC_Category FOREIGN KEY (CategoryID) 
        REFERENCES Categories(CategoryID) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;
