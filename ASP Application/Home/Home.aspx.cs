// Home.aspx.cs
using ASP_Application.Models;
using ASP_Application.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace ASP_Application.Home
{
    public partial class Home : System.Web.UI.Page
    {
        private readonly CartService _cartService = new CartService(System.Web.HttpContext.Current);
        protected void Page_Load(object sender, EventArgs e)
        {
            DatabaseCreate.CreateCategoriesTable();
            DatabaseCreate.CreateProductsTable();

            if (!IsPostBack)
            {
                
                BindProducts();
                
            }
        }
       
        private void BindProducts(string category = "")
        {
            /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";*/
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            
            string query = "SELECT * FROM Products";

            
            if (!string.IsNullOrEmpty(category))
            {
                query += $" WHERE CategoryId = @Category";
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    
                    if (!string.IsNullOrEmpty(category))
                    {
                        command.Parameters.AddWithValue("@Category", category);
                    }

                    
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable productsTable = new DataTable();
                        adapter.Fill(productsTable);

                        
                        ProductsRepeater.DataSource = productsTable;
                        ProductsRepeater.DataBind();
                    }
                }
            }

        }

    
        protected void CategoriesRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "FilterByCategory")
            {
                string categoryId = e.CommandArgument.ToString();
                BindProducts(categoryId);
            }
        }
        protected void AddToCartButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int productId = Convert.ToInt32(button.CommandArgument);
            _cartService.AddToCart(productId, 1);
        }

        private List<Product> GetProducts()
        {
            var products = new List<Product>();
            string query = "SELECT * FROM Products";

            /*using (SqlConnection connection = new SqlConnection("Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=True;TrustServerCertificate=True"))*/
            using (SqlConnection connection = new SqlConnection("Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        var product = new Product
                        {
                            ProductID = (int)reader["ProductId"],
                            Name = (string)reader["Name"],
                            
                            Price = (decimal)reader["Price"],
                            ImageUrl = reader["ImageUrl"] != DBNull.Value ? (string)reader["ImageUrl"] : null // Извличане на ImageUrl
                            /*Description = reader["Description"] != DBNull.Value ? (string)reader["Description"] : null,
                            Quantity = (int)reader["Quantity"],
                            ImageUrl = reader["ImageUrl"] != DBNull.Value ? (string)reader["ImageUrl"] : null,
                            CategoryId = reader["CategoryId"] != DBNull.Value ? (int)reader["CategoryId"] : (int?)null,
                            CreatedDate = (DateTime)reader["CreatedDate"]*/
                        };
                        products.Add(product);
                    }
                    reader.Close();
                }
            }

            return products;
        }


    }
}
