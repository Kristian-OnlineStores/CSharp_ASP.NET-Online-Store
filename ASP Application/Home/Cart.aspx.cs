using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ASP_Application.Models;
using ASP_Application.Services;

namespace ASP_Application
{
    public partial class Cart : Page
    {
        private readonly CartService _cartService = new CartService(System.Web.HttpContext.Current);

        protected void Page_Load(object sender, EventArgs e)
        {
            DatabaseCreate.CreateCartsTable();
            if (!IsPostBack)
            {
                BindCartItems();
            }
        }

        private void BindCartItems()
        {
            var cartItems = _cartService.GetCartItems();
            CartRepeater.DataSource = cartItems;
            CartRepeater.DataBind();

            CartTotalLiteral.Text = _cartService.GetTotal().ToString("F");
        }

        protected void RemoveFromCartButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int productId = Convert.ToInt32(button.CommandArgument);
            _cartService.RemoveFromCart(productId);
            BindCartItems();
        }
        protected void RemoveOneCartButton_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            int productId = Convert.ToInt32(button.CommandArgument);
            var cartItems = _cartService.GetCartItems();
            _cartService.RemoveOneFromCart(cartItems, productId); 
            BindCartItems();
        }

        public int GetProductIdByName(string productName)
        {
            int Id = 0;

            /* using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True"))*/
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"))
            {
                string query = "SELECT ProductId FROM Products WHERE  Name= @name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", productName);

                try
                {
                    conn.Open();
                    Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    
                }
            }
            return Id;
        }

        protected void PayButton_Click(object sender, EventArgs e)
        {
            
            if (Session["Id"] != null)
            {
                var cartItems = _cartService.GetCartItems();
                //int quantity = cartItems.Select(item => item.Product).Distinct().Count();
                int quantity = cartItems.Sum(item => item.Quantity);

                var productString = string.Join(",", cartItems.Select(item => item.Product));
                int productId = GetProductIdByName(productString);

                if (cartItems.Count == 0)
            {
                ErrorMessageLabel.Text = "<span style=\"color: red;\">Your cart is empty. Please add products before proceeding to checkout</span>";
                ErrorMessageLabel.Visible = true;
            }
            else {

                    Session["Products"] = productId;
                    Session["Quanity"] = quantity;
                    Response.Redirect("../Payment/Pay.aspx");
                }
            }
            else
            {
                Response.Redirect("../Login and Register/Login.aspx");
            }
            
        }
    }
}
