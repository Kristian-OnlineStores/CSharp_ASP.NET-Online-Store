using System;
using System.Web;
using System.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;

using System.Web.Services.Description;
using System.Xml.Linq;
using System.Configuration;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;

namespace ASP_Application
{
    public static class DatabaseCreate
    {
        /*private static readonly string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
        private static readonly string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        public static void CreateUsersTable()
        {
            string createTableQuery = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
Name VARCHAR(100) NOT NULL,
                    Username VARCHAR(100) NOT NULL,
                    Email VARCHAR(100) NOT NULL,
                    Phone NVARCHAR(20) NOT NULL,
                    Password VARCHAR(1000) NOT NULL
                )";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void CreateComplainsTable()
        {
            string createTableQuery = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Complains' and xtype='U')
            CREATE TABLE Complains(
    id INT IDENTITY(1, 1) PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    email VARCHAR(255) NOT NULL,
    message TEXT NOT NULL
)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void CreateCategoriesTable()
        {
            string createTableQuery = @" 
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' and xtype='U')
CREATE TABLE Categories(	
CategoryId INT IDENTITY(1,1) PRIMARY KEY,
	Name VARCHAR(255) NOT NULL,
	ImageUrl VARCHAR(max) NULL,
	IsActive BIT NULL,
	CreatedDate DATETIME NULL)";


                    string insertRecordsQuery = @"
    IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Pizza')
    BEGIN
        INSERT INTO Categories (Name, ImageUrl, IsActive, CreatedDate)
        VALUES ('Pizza', 'https://media1.popsugar-assets.com/files/thumbor/oYivacUQxsjybVn80tgpJo2bahw/fit-in/2048xorig/filters:format_auto-!!-:strip_icc-!!-/2015/06/10/017/n/1922398/bc378e5c_shutterstock_93720934.jpg', 'True', GETDATE())
    END

    IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Burger')
    BEGIN
        INSERT INTO Categories (Name, ImageUrl, IsActive, CreatedDate)
        VALUES ('Burger', 'https://cdn.pixabay.com/photo/2024/05/10/10/51/ai-generated-8752901_1280.jpg', 'True', GETDATE())
    END";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand createTableCommand = new SqlCommand(createTableQuery, connection))
                {
                    createTableCommand.ExecuteNonQuery();
                }

                using (SqlCommand insertRecordsCommand = new SqlCommand(insertRecordsQuery, connection))
                {
                    insertRecordsCommand.ExecuteNonQuery();
                }
            }
        }



        public static void CreateProductsTable()
        {
            string createTableQuery = @"
    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' and xtype='U')
    CREATE TABLE Products(    
        ProductId INT IDENTITY(1,1) PRIMARY KEY,
        Name VARCHAR(255) NOT NULL,
        Description VARCHAR(MAX) NULL,
        Price DECIMAL(18, 2) NULL,
        Quantity INT NULL,
        ImageUrl VARCHAR(MAX) NULL,
        CategoryId INT NULL,
        CreatedDate DATETIME NULL)";

            string insertRecordsQuery = @"
    IF NOT EXISTS (SELECT * FROM Products WHERE Name = 'Pizza Peperone')
    BEGIN
        INSERT INTO Products (Name, Description, Price, Quantity, ImageUrl, CategoryId, CreatedDate)
        VALUES ('Pizza Peperone', 'Pizza with peperone', 10.00, 100, 'https://media1.popsugar-assets.com/files/thumbor/oYivacUQxsjybVn80tgpJo2bahw/fit-in/2048xorig/filters:format_auto-!!-:strip_icc-!!-/2015/06/10/017/n/1922398/bc378e5c_shutterstock_93720934.jpg', 1, GETDATE())
    END

    IF NOT EXISTS (SELECT * FROM Products WHERE Name = 'Pizza with five difrent cheese')
    BEGIN
        INSERT INTO Products (Name, Description, Price, Quantity, ImageUrl, CategoryId, CreatedDate)
        VALUES ('Pizza with five difrent cheese', 'Pizza with five difrent cheese', 20.00, 100, 'https://cdn.pixabay.com/photo/2017/12/10/14/47/pizza-3010062_1280.jpg', 1, GETDATE())
    END

    IF NOT EXISTS (SELECT * FROM Products WHERE Name = 'Pizza Margarita')
    BEGIN
        INSERT INTO Products (Name, Description, Price, Quantity, ImageUrl, CategoryId, CreatedDate)
        VALUES ('Pizza Margarita', 'Pizza with tomatoes, mozzarella, basil and mushrooms', 15.00, 100, 'https://cdn.pixabay.com/photo/2024/04/23/09/32/ai-generated-8714524_960_720.jpg', 1, GETDATE())
    END

    IF NOT EXISTS (SELECT * FROM Products WHERE Name = 'Burger')
    BEGIN
        INSERT INTO Products (Name, Description, Price, Quantity, ImageUrl, CategoryId, CreatedDate)
        VALUES ('Burger', 'Burger with meet from Bull', 12.00, 100, 'https://cdn.pixabay.com/photo/2024/05/10/10/51/ai-generated-8752901_1280.jpg', 2, GETDATE())
    END";


       /*    string addForeignKeyQuery = @"
    ALTER TABLE Products
    ADD CONSTRAINT FK_Products_Categories
    FOREIGN KEY (CategoryId) REFERENCES Categories(CategoryId);
";*/ 

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand createTableCommand = new SqlCommand(createTableQuery, connection))
                {
                    createTableCommand.ExecuteNonQuery();
                }

                using (SqlCommand insertRecordsCommand = new SqlCommand(insertRecordsQuery, connection))
                {
                    insertRecordsCommand.ExecuteNonQuery();
                }

                /*using (SqlCommand addForeignKeyCommand = new SqlCommand(addForeignKeyQuery, connection))
                {
                    addForeignKeyCommand.ExecuteNonQuery();
                }*/
            }
        }


        public static void CreatePaymentTable()
         {
             string createTableQuery = @"
                 IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Payment' and xtype='U')
                 CREATE TABLE Payment (
                     	PaymentId INT IDENTITY(1,1) PRIMARY KEY,
	Name VARCHAR(50) NULL,
	CardNo VARCHAR(50) NULL,
	ExpiryDate VARCHAR(50) NULL,
	CvvNo INT NULL,
	Address VARCHAR(max) NULL,
	PaymentMode VARCHAR(50) NULL,
                 )";

             using (SqlConnection connection = new SqlConnection(connectionString))
             {
                 using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                 {
                     connection.Open();
                     command.ExecuteNonQuery();
                 }
             }
         }

        public static void CreateOrdersTable()
        {
            string createTableQuery = @"
                 IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' and xtype='U')
                 CREATE TABLE Orders (
                     	OrderDetailsId INT IDENTITY(1,1) PRIMARY KEY,
	OrderNo VARCHAR(max) NULL,
	ProductId INT NULL,
	Quantity INT NULL,
	Id INT NULL,
	Status VARCHAR(50) NULL,
	PaymentId INT NULL,
OrderDate DATETIME NULL,
                 )";

            /*string addForeignKeyQuery = @"
ALTER TABLE Orders
ADD CONSTRAINT FK_Orders_Products
FOREIGN KEY (ProductId) REFERENCES Products(ProductId);

ALTER TABLE Orders
ADD CONSTRAINT FK_Orders_Users
FOREIGN KEY (UserId) REFERENCES Users(UserId);

ALTER TABLE Orders
ADD CONSTRAINT FK_Orders_Payment
FOREIGN KEY (PaymentId) REFERENCES Payment(PaymentId);
";*/


            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                {
                    
                    command.ExecuteNonQuery();
                }
              /*  using (SqlCommand addForeignKeyCommand = new SqlCommand(addForeignKeyQuery, connection))
                {
                    addForeignKeyCommand.ExecuteNonQuery();
                }
                */
            }
        }

        public static void CreateCartsTable()
        {
            string createTableQuery = @"
                 IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Carts' and xtype='U')
                 CREATE TABLE Carts (
                     	CartId INT IDENTITY(1,1) PRIMARY KEY,
ProductId INT NULL,
Quantity INT NULL,
Id INT NULL,   
)";

    /*     string addForeignKeyQuery = @"
    ALTER TABLE Carts
    ADD CONSTRAINT FK_Carts_Products
    FOREIGN KEY (ProductId) REFERENCES Products(ProductId);

           
ALTER TABLE Carts
 ADD CONSTRAINT FK_Carts_Users
    FOREIGN KEY (Id) REFERENCES Users(Id);
";*/   



            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(createTableQuery, connection))
                {
                    
                    command.ExecuteNonQuery();
                }
              /*  using (SqlCommand addForeignKeyCommand = new SqlCommand(addForeignKeyQuery, connection))
                {
                    addForeignKeyCommand.ExecuteNonQuery();
                }
                using (SqlCommand addForeignKeyCommand = new SqlCommand(addUsersForeignKeyQuery, connection))
                {
                    addForeignKeyCommand.ExecuteNonQuery();
                }
              */
            }
        }

    }




}



