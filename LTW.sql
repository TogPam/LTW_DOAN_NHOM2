USE master;
GO

-- 1. RESET DATABASE
IF DB_ID('CinemaBookingDB') IS NOT NULL
BEGIN
    ALTER DATABASE CinemaBookingDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CinemaBookingDB;
END
GO

CREATE DATABASE CinemaBookingDB;
GO
USE CinemaBookingDB;
GO

/* ====================================================
   PHẦN 1: TẠO CẤU TRÚC BẢNG (SCHEMA)
   ==================================================== */

-- 1. Bảng Phim
CREATE TABLE Movie (
    MovieId INT IDENTITY(1,1) PRIMARY KEY,
    MovieName NVARCHAR(200) NOT NULL,
    Duration INT NOT NULL,
    ReleaseDate DATE NOT NULL,
    Description NVARCHAR(MAX),
    PosterUrl NVARCHAR(500),
    IsActive BIT DEFAULT 1,
    Director NVARCHAR(100),
    Actors NVARCHAR(500)
);

-- 2. Thể loại
CREATE TABLE Genre (
    GenreId INT IDENTITY(1,1) PRIMARY KEY,
    GenreName NVARCHAR(100) UNIQUE NOT NULL
);

CREATE TABLE Movie_Genre (
    MovieId INT,
    GenreId INT,
    PRIMARY KEY (MovieId, GenreId),
    FOREIGN KEY (MovieId) REFERENCES Movie(MovieId) ON DELETE CASCADE,
    FOREIGN KEY (GenreId) REFERENCES Genre(GenreId)
);

-- 3. Phòng & Ghế
CREATE TABLE Room (
    RoomId INT IDENTITY(1,1) PRIMARY KEY,
    RoomName NVARCHAR(50) UNIQUE NOT NULL,
    TotalSeats INT NOT NULL,
    Status NVARCHAR(20) DEFAULT N'Hoạt động'
);

CREATE TABLE Seat (
    SeatId INT IDENTITY(1,1) PRIMARY KEY,
    RoomId INT NOT NULL,
    SeatCode NVARCHAR(10) NOT NULL,
    SeatType NVARCHAR(20) DEFAULT N'Thường',
    FOREIGN KEY (RoomId) REFERENCES Room(RoomId) ON DELETE CASCADE,
    UNIQUE (RoomId, SeatCode)
);

-- 4. Lịch chiếu
CREATE TABLE Showtime (
    ShowtimeId INT IDENTITY(1,1) PRIMARY KEY,
    MovieId INT NOT NULL,
    RoomId INT NOT NULL,
    ShowDate DATE NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    BasePrice DECIMAL(18,2) NOT NULL,
    FOREIGN KEY (MovieId) REFERENCES Movie(MovieId),
    FOREIGN KEY (RoomId) REFERENCES Room(RoomId)
);

CREATE TABLE Seat_Showtime (
    ShowtimeId INT,
    SeatId INT,
    Status NVARCHAR(20) DEFAULT N'Trống',
    PRIMARY KEY (ShowtimeId, SeatId),
    FOREIGN KEY (ShowtimeId) REFERENCES Showtime(ShowtimeId) ON DELETE CASCADE,
    FOREIGN KEY (SeatId) REFERENCES Seat(SeatId)
);

-- 5. NGƯỜI DÙNG (CẬP NHẬT THEO YÊU CẦU)
CREATE TABLE Customer (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PhoneNumber NVARCHAR(15) UNIQUE NOT NULL,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    RegisterDate DATETIME DEFAULT GETDATE(),
    Note NVARCHAR(MAX) DEFAULT N'Trống' -- Thay MemberLevel thành Note, mặc định rỗng
);

CREATE TABLE [User] (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) CHECK (Role IN ('Admin', 'Staff')) NOT NULL,
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);

-- 6. Đặt vé & Thanh toán
CREATE TABLE Booking (
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    ShowtimeId INT NOT NULL,
    BookingDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 2) NOT NULL,
    BookingCode NVARCHAR(50) UNIQUE,
    Status NVARCHAR(50) DEFAULT N'Đã thanh toán',
    
    FOREIGN KEY (CustomerId) REFERENCES Customer(CustomerId),
    FOREIGN KEY (ShowtimeId) REFERENCES Showtime(ShowtimeId)
);

CREATE TABLE Ticket (
    TicketId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL,
    SeatId INT NOT NULL,
    Price DECIMAL(18, 2) NOT NULL,
    
    FOREIGN KEY (BookingId) REFERENCES Booking(BookingId) ON DELETE CASCADE,
    FOREIGN KEY (SeatId) REFERENCES Seat(SeatId)
);

CREATE TABLE Payment (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL UNIQUE,
    PaymentMethod NVARCHAR(50),
    Amount DECIMAL(18, 2) NOT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    TransactionId NVARCHAR(100),
    Status NVARCHAR(50),
    FOREIGN KEY (BookingId) REFERENCES Booking(BookingId)
);

-- 7. Menu động
CREATE TABLE NavigationMenu (
    MenuId INT IDENTITY(1,1) PRIMARY KEY,
    MenuName NVARCHAR(100) NOT NULL,
    ControllerName NVARCHAR(50),
    ActionName NVARCHAR(50),
    LinkUrl NVARCHAR(255),
    ParentId INT NULL,
    DisplayOrder INT DEFAULT 0,
    IsActive BIT DEFAULT 1,
    FOREIGN KEY (ParentId) REFERENCES NavigationMenu(MenuId)
);

/* ====================================================
   PHẦN 2: INSERT DỮ LIỆU (SEED DATA)
   ==================================================== */

-- A. THỂ LOẠI
INSERT INTO Genre (GenreName) VALUES 
(N'Hành động'), (N'Viễn tưởng'), (N'Hoạt hình'), (N'Kinh dị'), 
(N'Tình cảm'), (N'Phiêu lưu'), (N'Hài'), (N'Tâm lý');

-- B. PHIM
INSERT INTO Movie (MovieName, Duration, ReleaseDate, Description, PosterUrl, IsActive, Director, Actors) VALUES
(N'Dune: Part Two', 166, '2024-03-01', N'Hành trình Paul Atreides trả thù', '/assets/image/hinh1.jpg', 1, N'Denis Villeneuve', N'Timothée Chalamet, Zendaya, Rebecca Ferguson'),
(N'Godzilla x Kong', 115, '2024-03-29', N'Quái vật đối đầu', '/assets/image/hinh2.jpg', 1, N'Adam Wingard', N'Rebecca Hall, Brian Tyree Henry'),
(N'Kung Fu Panda 4', 94, '2024-03-08', N'Po trở lại tìm người kế vị', '/assets/image/hinh3.jpg', 1, N'Mike Mitchell', N'Jack Black, Awkwafina'),
(N'Avengers: Endgame', 181, '2019-04-26', N'Cuộc chiến cuối cùng', '/assets/image/hinh4.jpg', 1, N'Anthony Russo', N'Robert Downey Jr., Chris Evans'),
(N'Interstellar', 169, '2014-11-07', N'Hành trình xuyên không gian', '/assets/image/hinh5.jpg', 1, N'Christopher Nolan', N'Matthew McConaughey, Anne Hathaway'),
(N'Inception', 148, '2010-07-16', N'Giấc mơ trong mơ', '/assets/image/hinh6.jpg', 1, N'Christopher Nolan', N'Leonardo DiCaprio, Joseph Gordon-Levitt'),
(N'Avatar: The Way of Water', 192, '2022-12-16', N'Thế giới Pandora trở lại', '/assets/image/hinh7.jpg', 1, N'James Cameron', N'Sam Worthington, Zoe Saldana'),
(N'Fast X', 141, '2023-05-19', N'Gia đình là trên hết', '/assets/image/hinh8.jpg', 1, N'Louis Leterrier', N'Vin Diesel, Michelle Rodriguez'),
(N'John Wick 4', 169, '2023-03-24', N'Sát thủ trở lại', '/assets/image/hinh9.jpg', 1, N'Chad Stahelski', N'Keanu Reeves, Donnie Yen'),
(N'The Batman', 176, '2022-03-04', N'Hiệp sĩ bóng đêm', '/assets/image/hinh10.jpg', 1, N'Matt Reeves', N'Robert Pattinson, Zoë Kravitz'),
(N'Spider-Man: No Way Home', 148, '2021-12-17', N'Đa vũ trụ hỗn loạn', '/assets/image/hinh11.jpg', 1, N'Jon Watts', N'Tom Holland, Zendaya'),
(N'Doctor Strange 2', 126, '2022-05-06', N'Đa vũ trụ điên loạn', '/assets/image/hinh12.jpg', 1, N'Sam Raimi', N'Benedict Cumberbatch, Elizabeth Olsen'),
(N'Transformers: Rise of the Beasts', 127, '2023-06-09', N'Cuộc chiến robot', '/assets/image/hinh13.jpg', 1, N'Steven Caple Jr.', N'Anthony Ramos, Dominique Fishback');

INSERT INTO Movie_Genre (MovieId, GenreId) VALUES 
-- 1. Dune: Part Two (Hành động, Viễn tưởng, Phiêu lưu)
(1, 1), (1, 2), (1, 6),

-- 2. Godzilla x Kong (Hành động, Viễn tưởng, Phiêu lưu)
(2, 1), (2, 2), (2, 6),

-- 3. Kung Fu Panda 4 (Hoạt hình, Hành động, Hài, Phiêu lưu)
(3, 3), (3, 1), (3, 7), (3, 6),

-- 4. Avengers: Endgame (Hành động, Viễn tưởng, Phiêu lưu)
(4, 1), (4, 2), (4, 6),

-- 5. Interstellar (Viễn tưởng, Phiêu lưu, Tâm lý)
(5, 2), (5, 6), (5, 8),

-- 6. Inception (Hành động, Viễn tưởng, Tâm lý)
(6, 1), (6, 2), (6, 8),

-- 7. Avatar: The Way of Water (Hành động, Viễn tưởng, Phiêu lưu)
(7, 1), (7, 2), (7, 6),

-- 8. Fast X (Hành động, Phiêu lưu)
(8, 1), (8, 6),

-- 9. John Wick 4 (Hành động, Tâm lý - do yếu tố trả thù)
(9, 1), (9, 8),

-- 10. The Batman (Hành động, Tâm lý)
(10, 1), (10, 8),

-- 11. Spider-Man: No Way Home (Hành động, Viễn tưởng, Phiêu lưu)
(11, 1), (11, 2), (11, 6),

-- 12. Doctor Strange 2 (Hành động, Viễn tưởng, Kinh dị)
(12, 1), (12, 2), (12, 4),

-- 13. Transformers: Rise of the Beasts (Hành động, Viễn tưởng, Phiêu lưu)
(13, 1), (13, 2), (13, 6);

-- C. PHÒNG VÀ GHẾ
INSERT INTO Room (RoomName, TotalSeats, Status) VALUES 
(N'Phòng 1 (IMAX)', 40, N'Hoạt động'), 
(N'Phòng 2 (Standard)', 40, N'Hoạt động');

DECLARE @RoomId INT = 1;
WHILE @RoomId <= 2
BEGIN
    DECLARE @Row CHAR(1) = 'A';
    WHILE @Row <= 'E'
    BEGIN
        DECLARE @Num INT = 1;
        WHILE @Num <= 8
        BEGIN
            DECLARE @Type NVARCHAR(20) = CASE WHEN @Row IN ('D','E') THEN N'VIP' ELSE N'Thường' END;
            INSERT INTO Seat (RoomId, SeatCode, SeatType) VALUES (@RoomId, @Row + CAST(@Num AS NVARCHAR), @Type);
            SET @Num = @Num + 1;
        END
        SET @Row = CHAR(ASCII(@Row) + 1);
    END
    SET @RoomId = @RoomId + 1;
END

-- D. LỊCH CHIẾU
DECLARE @Tomorrow DATE = CAST(GETDATE() + 1 AS DATE);
DECLARE @DayAfter DATE = CAST(GETDATE() + 2 AS DATE);

INSERT INTO Showtime (MovieId, RoomId, ShowDate, StartTime, EndTime, BasePrice) VALUES
(1, 1, @Tomorrow, '09:00', '11:45', 100000), 
(2, 1, @Tomorrow, '13:00', '15:00', 95000),  
(3, 2, @Tomorrow, '10:00', '11:35', 85000),  
(4, 1, @DayAfter, '19:00', '22:00', 110000), 
(5, 2, @DayAfter, '20:00', '22:30', 90000);  

-- E. KHỞI TẠO TRẠNG THÁI GHẾ
INSERT INTO Seat_Showtime (ShowtimeId, SeatId, Status)
SELECT s.ShowtimeId, st.SeatId, N'Trống'
FROM Showtime s
JOIN Seat st ON s.RoomId = st.RoomId;

-- F. USER & CUSTOMER (Với cột Note mặc định rỗng)
INSERT INTO [User] (FullName, Role, Username, PasswordHash) VALUES 
(N'Quản Trị Viên', 'Admin', 'admin', '123'),
(N'Nhân Viên', 'Staff', 'staff', '123');

INSERT INTO Customer (FullName, Email, PhoneNumber, Username, PasswordHash) VALUES 
(N'Nguyễn Văn Khách', 'khach@gmail.com', '0909123456', 'user', '123'),
(N'Trần Thị B', 'b@gmail.com', '0909888777', 'user2', '123');

-- G. MENU ĐỘNG
INSERT INTO NavigationMenu (MenuName, ControllerName, ActionName, LinkUrl, ParentId, DisplayOrder) VALUES 
(N'Phim', NULL, NULL, '#', NULL, 2),          
(N'Thành Viên', NULL, NULL, '#', NULL, 4);

DECLARE @IdPhim INT = (SELECT MenuId FROM NavigationMenu WHERE MenuName = N'Phim');
DECLARE @IdThanhVien INT = (SELECT MenuId FROM NavigationMenu WHERE MenuName = N'Thành Viên');

INSERT INTO NavigationMenu (MenuName, ControllerName, ActionName, LinkUrl, ParentId, DisplayOrder) VALUES 
(N'Phim Đang Chiếu', 'Movies', 'Index', NULL, @IdPhim, 1),
(N'Phim Sắp Chiếu', 'Movies', 'ComingSoon', NULL, @IdPhim, 2),
(N'Thông Tin Tài Khoản', 'Users', 'Profile', NULL, @IdThanhVien, 1),
(N'Lịch Sử Đặt Vé', 'Users', 'BookingHistory', NULL, @IdThanhVien, 2),
(N'Đăng Xuất', 'Users', 'Logout', NULL, @IdThanhVien, 3);

/* ====================================================
   PHẦN 3: TẠO DỮ LIỆU ĐẶT VÉ MẪU (TEST ADMIN)
   ==================================================== */
DECLARE @CustId INT = 1;
DECLARE @ShowId INT = 1;
DECLARE @Total DECIMAL(18,2) = 200000;

-- Tạo Booking
INSERT INTO Booking (CustomerId, ShowtimeId, TotalAmount, BookingCode, Status)
VALUES (@CustId, @ShowId, @Total, 'ORD-' + CAST(NEWID() AS NVARCHAR(36)), N'Đã thanh toán');

DECLARE @NewBookingId INT = SCOPE_IDENTITY();

-- Tạo Ticket
DECLARE @SeatD4 INT = (SELECT SeatId FROM Seat WHERE SeatCode='D4' AND RoomId=1);
DECLARE @SeatD5 INT = (SELECT SeatId FROM Seat WHERE SeatCode='D5' AND RoomId=1);

INSERT INTO Ticket (BookingId, SeatId, Price) VALUES 
(@NewBookingId, @SeatD4, 100000),
(@NewBookingId, @SeatD5, 100000);

-- Tạo Payment
INSERT INTO Payment (BookingId, PaymentMethod, Amount, TransactionId, Status)
VALUES (@NewBookingId, N'Momo', @Total, 'MOMO123456789', N'Thành công');

-- Cập nhật ghế
UPDATE Seat_Showtime 
SET Status = N'Đã đặt' 
WHERE ShowtimeId = @ShowId AND SeatId IN (@SeatD4, @SeatD5);

PRINT N'✅ Đã cập nhật Database thành công (MemberLevel -> Note)!';


DELETE FROM NavigationMenu 
WHERE MenuName = N'TRANG CHỦ';

UPDATE NavigationMenu
SET MenuName = N'Thanh Toán Vé'
WHERE MenuName = N'Lịch Sử Đặt Vé';


SELECT * FROm Customer
SELECT * FROm Payment


