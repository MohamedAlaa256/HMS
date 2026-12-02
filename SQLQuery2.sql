USE HMSDB;

-- users-table
CREATE TABLE Users
(
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(30) NOT NULL
);

-- rooms-table
CREATE TABLE Rooms
(
    RoomID INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber INT NOT NULL UNIQUE,
    RoomType NVARCHAR(50) NOT NULL,
    Price DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Available'
);

-- guests-table
CREATE TABLE Guests
(
    GuestID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Status NVARCHAR(50) NOT NULL DEFAULT 'Registered'
);

-- bookings-table
CREATE TABLE Bookings
(
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    GuestID INT NOT NULL,
    RoomID INT NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Checked In',

    FOREIGN KEY (GuestID) REFERENCES Guests(GuestID),
    FOREIGN KEY (RoomID) REFERENCES Rooms(RoomID)
);

-- payment-table
CREATE TABLE Payments
(
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    BookingID INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod NVARCHAR(30) NOT NULL,
    PaymentStatus NVARCHAR(30) NOT NULL DEFAULT 'Pending',

    FOREIGN KEY (BookingID) REFERENCES Bookings(BookingID)
);
INSERT INTO Users (Username, PasswordHash, FullName, Role)
VALUES ('admin', 'admin12345', 'System Admin', 'Admin');

select * from Rooms;

INSERT INTO Guests (FullName, Phone, Email)
VALUES
('Ahmed Mohamed', '01012345678', 'ahmed@gmail.com'),
('Mohamed Ali', '01112345678', 'mohamed@gmail.com'),
('Sara Hassan', '01212345678', 'sara@gmail.com'),
('Omar Khaled', '01098765432', 'omar@gmail.com'),
('Nour Ahmed', '01198765432', 'nour@gmail.com'),
('Mariam Adel', '01298765432', 'mariam@gmail.com'),
('Youssef Samir', '01055556666', 'youssef@gmail.com'),
('Salma Mostafa', '01155556666', 'salma@gmail.com'),
('Ali Ibrahim', '01255556666', 'ali@gmail.com'),
('Farah Tarek', '01044445555', 'farah@gmail.com');

INSERT INTO Rooms (RoomNumber, RoomType, Price, Status)
VALUES
(101, 'Single', 500.00, 'Available'),
(102, 'Single', 500.00, 'Available'),
(103, 'Double', 800.00, 'Available'),
(104, 'Double', 800.00, 'Available'),
(107, 'Suite', 2000.00, 'Available'),
(108, 'Suite', 2000.00, 'Available'),
(109, 'Double', 800.00, 'Occupied'),
(110, 'Single', 500.00, 'Maintenance');
