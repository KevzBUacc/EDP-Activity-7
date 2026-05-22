-- ==========================================
-- DATABASE CREATION
-- ==========================================
CREATE DATABASE IF NOT EXISTS LibraryEnhanced;
USE LibraryEnhanced;

-- ==========================================
-- 1. TABLE CREATION (Normalized)
-- ==========================================

CREATE TABLE Users (
    Username VARCHAR(50) PRIMARY KEY,
    Password VARCHAR(50) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Role VARCHAR(20) DEFAULT 'User',
    Status VARCHAR(20) DEFAULT 'Active'
);

CREATE TABLE Categories (
    CategoryID INT PRIMARY KEY AUTO_INCREMENT,
    CategoryName VARCHAR(50) NOT NULL
);

CREATE TABLE Authors (
    AuthorID INT PRIMARY KEY AUTO_INCREMENT,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL
);

CREATE TABLE Books (
    BookID INT PRIMARY KEY AUTO_INCREMENT,
    Title VARCHAR(100) NOT NULL,
    CategoryID INT,
    AuthorID INT,
    PublishedYear INT,
    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
    FOREIGN KEY (AuthorID) REFERENCES Authors(AuthorID)
);

CREATE TABLE Loans (
    LoanID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(50),
    BookID INT,
    BorrowDate DATE NOT NULL,
    ReturnDate DATE NULL,
    Status VARCHAR(20) DEFAULT 'Borrowed',
    FOREIGN KEY (Username) REFERENCES Users(Username),
    FOREIGN KEY (BookID) REFERENCES Books(BookID)
);

CREATE TABLE Sales (
    SaleID INT PRIMARY KEY AUTO_INCREMENT,
    ItemName VARCHAR(100),
    Quantity INT,
    UnitPrice DECIMAL(10,2),
    Total DECIMAL(10,2),
    SaleDate DATETIME
);

CREATE TABLE InventoryCounts (
    CountID INT PRIMARY KEY AUTO_INCREMENT,
    ItemName VARCHAR(100),
    CountedOn DATETIME,
    Count INT
);

-- ==========================================
-- 2. DATA INSERTION
-- ==========================================
INSERT INTO Users (Username, Password, FullName, Email, Role, Status) VALUES 
('admin', 'admin', 'Administrator', 'admin@library.com', 'Admin', 'Active'),
('user', 'user', 'Normal User', 'user@library.com', 'User', 'Active');

INSERT INTO Categories (CategoryName) VALUES 
('Science Fiction'), ('Fantasy'), ('Mystery'), ('Romance'), ('Thriller');

INSERT INTO Authors (FirstName, LastName) VALUES 
('Isaac', 'Asimov'), ('J.K.', 'Rowling'), ('Agatha', 'Christie'), ('Jane', 'Austen'), ('Stephen', 'King');

INSERT INTO Books (Title, CategoryID, AuthorID, PublishedYear) VALUES 
('Foundation', 1, 1, 1951), ('Harry Potter', 2, 2, 1997), ('Murder on the Orient Express', 3, 3, 1934);

-- ==========================================
-- 3. VIEWS
-- ==========================================

CREATE VIEW vw_BookCatalog AS
SELECT b.BookID, b.Title, a.FirstName AS AuthorFirst, a.LastName AS AuthorLast, c.CategoryName, b.PublishedYear
FROM Books b
JOIN Authors a ON b.AuthorID = a.AuthorID
JOIN Categories c ON b.CategoryID = c.CategoryID;

CREATE VIEW vw_ActiveLoans AS
SELECT l.LoanID, u.FullName, b.Title, l.BorrowDate, l.Status
FROM Loans l
JOIN Users u ON l.Username = u.Username
JOIN Books b ON l.BookID = b.BookID
WHERE l.Status = 'Borrowed';

CREATE VIEW vw_MemberBorrowingStats AS
SELECT u.Username, u.FullName, COUNT(l.LoanID) AS TotalBooksBorrowed
FROM Users u
LEFT JOIN Loans l ON u.Username = l.Username
WHERE u.Role = 'User'
GROUP BY u.Username, u.FullName;
