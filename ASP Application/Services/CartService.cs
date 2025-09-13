using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using ASP_Application.Models;

namespace ASP_Application.Services
{
    public class CartService
    {
        private readonly HttpContext _httpContext;
        /*private readonly string _connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";*/
        private readonly string _connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
        public CartService(HttpContext httpContext)
        {
            _httpContext = httpContext;
        }

        public List<CartItem> GetCartItems()
        {
            var cartItems = _httpContext.Session["CartSessionKey"] as List<CartItem>;
            if (cartItems == null)
            {
                cartItems = new List<CartItem>();
                _httpContext.Session["CartSessionKey"] = cartItems;
            }
            return cartItems;
        }

        public void AddToCart(int productId, int quantity)
        {
            // Fetch product details from database
            var product = GetProductById(productId);

            if (product != null)
            {
                var cart = GetCartItems();
                var cartItem = cart.FirstOrDefault(c => c.Product.ProductID == product.ProductID);

                if (cartItem != null)
                {
                    cartItem.Quantity += quantity;
                }
                else
                {
                    cart.Add(new CartItem { Product = product, Quantity = quantity });
                }

                _httpContext.Session["CartSessionKey"] = cart;
            }
        }

        public void RemoveFromCart(int productId)
        {
            var cart = GetCartItems();
            var cartItem = cart.FirstOrDefault(c => c.Product.ProductID == productId);

            if (cartItem != null)
            {
                cart.Remove(cartItem);
                _httpContext.Session["CartSessionKey"] = cart;
            }
        }
        public void RemoveOneFromCart(List<CartItem> cartItems, int productId)
        {
            var cart = GetCartItems();
            var cartItem = cartItems.FirstOrDefault(item => item.Product.ProductID == productId);

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    
                    cartItem.Quantity--;
                }
                else
                {
                    
                    cartItems.Remove(cartItem);
                }
            }
        }

        public decimal GetTotal()
        {
            return GetCartItems().Sum(c => c.Product.Price * c.Quantity);
        }

        private Product GetProductById(int productId)
        {
            Product product = null;
            string query = "SELECT * FROM Products WHERE ProductId = @ProductId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ProductId", productId);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        product = new Product
                        {
                            ProductID = (int)reader["ProductId"],
                            Name = (string)reader["Name"],
                            Price = (decimal)reader["Price"]
                            
                        };
                    }
                    reader.Close();
                }
            }
            return product;
        }

        
    }
   
}

