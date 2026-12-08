/*
    Run this script in SQL Server Management Studio.
    It creates the RestaurantDB database and the tables used by this project.
    If RestaurantDB already exists, the database is not deleted.
*/
IF DB_ID('RestaurantDB') IS NULL
BEGIN
    CREATE DATABASE RestaurantDB;
END
GO

USE RestaurantDB;
GO

IF OBJECT_ID('dbo.Food', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Food
    (
        FoodID INT IDENTITY(1,1) PRIMARY KEY,
        FoodName NVARCHAR(100) NOT NULL,
        Price INT NOT NULL CHECK (Price >= 0)
    );
END
GO

IF OBJECT_ID('dbo.Drink', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Drink
    (
        DrinkID INT IDENTITY(1,1) PRIMARY KEY,
        DrinkName NVARCHAR(100) NOT NULL,
        Price INT NOT NULL CHECK (Price >= 0)
    );
END
GO

IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        OrderID INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName NVARCHAR(100) NOT NULL,
        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
        TotalAmount DECIMAL(10,2) NOT NULL CHECK (TotalAmount >= 0)
    );
END
GO

IF OBJECT_ID('dbo.OrderDetails', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderDetails
    (
        OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
        OrderID INT NOT NULL,
        FoodID INT NULL,
        DrinkID INT NULL,
        Quantity INT NOT NULL CHECK (Quantity > 0),
        UnitPrice DECIMAL(10,2) NOT NULL CHECK (UnitPrice >= 0),
        CONSTRAINT FK_OrderDetails_Orders
            FOREIGN KEY (OrderID) REFERENCES dbo.Orders(OrderID),
        CONSTRAINT FK_OrderDetails_Food
            FOREIGN KEY (FoodID) REFERENCES dbo.Food(FoodID),
        CONSTRAINT FK_OrderDetails_Drink
            FOREIGN KEY (DrinkID) REFERENCES dbo.Drink(DrinkID),
        CONSTRAINT CK_OrderDetails_OneItemType
            CHECK (
                (FoodID IS NOT NULL AND DrinkID IS NULL)
                OR
                (FoodID IS NULL AND DrinkID IS NOT NULL)
            )
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Food)
BEGIN
    INSERT INTO dbo.Food (FoodName, Price)
    VALUES
    ('Chicken Burger', 300),
    ('Beef Burger', 400),
    ('Pizza', 600),
    ('Pepperoni Pizza', 700),
    ('Chicken Shawarma', 800),
    ('Beef Shawarma', 350),
    ('Fries', 450),
    ('Garlic Bread', 100);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Drink)
BEGIN
    INSERT INTO dbo.Drink (DrinkName, Price)
    VALUES
    ('7up', 100),
    ('Pepsi', 120),
    ('Coke', 120),
    ('Water', 60);
END
GO
