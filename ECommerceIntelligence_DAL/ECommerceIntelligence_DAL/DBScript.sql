DROP DATABASE IF EXISTS ECommerceIntelligenceDB;
GO
CREATE DATABASE ECommerceIntelligenceDB;
GO

USE ECommerceIntelligenceDB;
GO

-------------------------------------------------
-- ✅ ROLES TABLE
-------------------------------------------------
CREATE TABLE Roles (
    RoleId INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

-------------------------------------------------
-- ✅ USERS TABLE (WITH JWT LOGIN SUPPORT)
-------------------------------------------------
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    RoleId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId)
    REFERENCES Roles(RoleId)
);

-------------------------------------------------
-- ✅ PRODUCTS TABLE
-------------------------------------------------
CREATE TABLE Products (
    ProductId INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(150) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    BasePrice DECIMAL(10,2) NOT NULL,
    CurrentPrice DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL,
    ReorderThreshold INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-------------------------------------------------
-- ✅ ORDERS TABLE ✅ (WITH STATUS + PAYMENT)
-------------------------------------------------
CREATE TABLE Orders (
    OrderId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),

    Status NVARCHAR(30) NOT NULL DEFAULT 'Pending',        -- Pending / Confirmed / Paid / Rejected
    PaymentMethod NVARCHAR(30) NULL,                       -- COD / Online
    PaymentStatus NVARCHAR(30) NOT NULL DEFAULT 'NotPaid', -- NotPaid / Paid

    CONSTRAINT FK_Orders_User FOREIGN KEY (UserId)
    REFERENCES Users(UserId)
);

-------------------------------------------------
-- ✅ ORDER ITEMS TABLE
-------------------------------------------------
CREATE TABLE OrderItems (
    OrderItemId INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    PriceAtPurchase DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_OrderItems_Order FOREIGN KEY (OrderId)
    REFERENCES Orders(OrderId),

    CONSTRAINT FK_OrderItems_Product FOREIGN KEY (ProductId)
    REFERENCES Products(ProductId)
);

-------------------------------------------------
-- ✅ USER ACTIVITY TABLE (FOR RECOMMENDATIONS & DEMAND)
-------------------------------------------------
CREATE TABLE UserActivities (
    ActivityId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    ProductId INT NOT NULL,
    ActivityType NVARCHAR(50) NOT NULL,  -- View, AddToCart, Purchase, Wishlist
    ActivityDate DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_UserActivities_User FOREIGN KEY (UserId)
    REFERENCES Users(UserId),

    CONSTRAINT FK_UserActivities_Product FOREIGN KEY (ProductId)
    REFERENCES Products(ProductId)
);
-------------------------------------------------
-- ✅ 2. CREATE PAYMENTS TABLE
-------------------------------------------------
CREATE TABLE Payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT NOT NULL,
    UserId INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    PaymentMethod NVARCHAR(50),   -- UPI, Card, NetBanking
    PaymentStatus NVARCHAR(50) NOT NULL, -- Pending, Paid, Failed
    PaymentDate DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_Payments_Order FOREIGN KEY (OrderId)
    REFERENCES Orders(OrderId),

    CONSTRAINT FK_Payments_User FOREIGN KEY (UserId)
    REFERENCES Users(UserId)
);
GO
-------------------------------------------------
-- ✅ INVENTORY FORECAST TABLE
-------------------------------------------------
CREATE TABLE InventoryForecasts (
    ForecastId INT PRIMARY KEY IDENTITY(1,1),
    ProductId INT NOT NULL,
    ForecastPeriodDays INT NOT NULL,
    ForecastedDemand INT NOT NULL,
    SuggestedReorderQty INT NOT NULL,
    CreatedDate DATETIME DEFAULT GETDATE(),

    CONSTRAINT FK_InventoryForecasts_Product FOREIGN KEY (ProductId)
    REFERENCES Products(ProductId)
);

-------------------------------------------------
-- ✅ SEED ROLES
-------------------------------------------------
INSERT INTO Roles (RoleName)
VALUES 
('Customer'), 
('Admin'), 
('InventoryManager');

-------------------------------------------------
-- ✅ SEED USERS (LOGIN READY)
-------------------------------------------------
INSERT INTO Users (FullName, Email, PasswordHash, RoleId)
VALUES 
('Arun', 'arun@gmail.com', 'arun123', 1),
('Raj Kumar', 'raj@gmail.com', '12345', 1),        
('Admin User', 'admin@gmail.com', 'admin123', 2), 
('Stock Manager', 'stock@gmail.com', 'stock123', 3); 

-------------------------------------------------
-- ✅ SEED PRODUCTS
-------------------------------------------------
INSERT INTO Products (Name, Category, BasePrice, CurrentPrice, Stock, ReorderThreshold)
VALUES 
('iPhone 15', 'Electronics', 80000, 80000, 10, 5),
('Laptop Dell', 'Electronics', 60000, 60000, 8, 4),
('Bluetooth Headset', 'Electronics', 3000, 3000, 25, 10),
('Running Shoes', 'Footwear', 5000, 5000, 15, 6);



INSERT INTO OrderItems (OrderId, ProductId, Quantity, PriceAtPurchase)
VALUES (1, 1, 1, 80000);

-------------------------------------------------
-- ✅ SEED USER ACTIVITIES
-------------------------------------------------
INSERT INTO UserActivities (UserId, ProductId, ActivityType)
VALUES
(1, 1, 'View'),
(1, 2, 'AddToCart'),
(1, 1, 'Purchase'),
(2, 4, 'View');

-------------------------------------------------
-- ✅ FINAL DATA CHECK
-------------------------------------------------
SELECT * FROM Roles;
SELECT * FROM Users;
SELECT * FROM Products;

SELECT * FROM Orders;
SELECT * FROM Payments;

SELECT * FROM OrderItems;
SELECT * FROM UserActivities;
SELECT * FROM InventoryForecasts;


ALTER TABLE Orders ADD DeliveryAddress NVARCHAR(255);
ALTER TABLE Orders ADD ContactNumber NVARCHAR(20);
