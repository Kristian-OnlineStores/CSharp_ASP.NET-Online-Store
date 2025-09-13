using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Data.SqlClient;
using ASP_Application.Services;
using ASP_Application.Models;

namespace ASP_Application.Payment
{
    public partial class Pay : System.Web.UI.Page
    {
        private readonly CartService _cartService = new CartService(System.Web.HttpContext.Current);

        protected void Page_Load(object sender, EventArgs e)
        {
            DatabaseCreate.CreateUsersTable();
            DatabaseCreate.CreateOrdersTable();
            DatabaseCreate.CreatePaymentTable();

            if (!IsPostBack)
            {

            }
        }
        protected void PaymentMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            string cardHolderName = CardHolderName.Text;
            string cardNumber = CardNumber.Text.Replace(" ", ""); 
            string expirationDate = ExpirationDate.Text;
            string cvv = CVV.Text;
            string adress = Adress.Text;
            string paymentMode = DropDownList.SelectedValue;

            if (string.IsNullOrEmpty(paymentMode))
            {
                ErrorMessageLabel.Text = "<span style=\"color: red;\">Please select a payment mode.</span>";
                ErrorMessageLabel.Visible = true;
                return;
            }
            else
            {
                if (paymentMode == "Payment_on_Delivery") 
                {
                    if (ValidateAdressInfo(adress))
                    {
                        if (AdressPayment( adress, paymentMode))
                        {
                            ClearCart();
                            Order(GetSession(), adress);
                            Response.Write("<script>alert('Package will be sent to the address within 60 min'); window.location='../Home/Home.aspx';</script>");
                        }
                    }
                    else 
                    { 
                        ErrorMessageLabel.Text = "<span style=\"color: red;\">Invalid Adress information. " +
                            "Please try agen !</span>";
                        ErrorMessageLabel.Visible = true;
                    }
                } 
                    else 
                    { 

                if (!IsValidInput(cardNumber, cardHolderName, expirationDate, cvv, adress))
            {
                
                ErrorMessageLabel.Text = "<span style=\"color: red;\">Invalid Credit Card information" +
                        "Try agen please!</span>";
                ErrorMessageLabel.Visible = true;
                
            }
            else
            {
                   
                if (RegisterPaymentDetails(cardHolderName, cardNumber, expirationDate, cvv, adress, paymentMode))
                {
                        if (PaymentSuccessful())
                        {
                            ClearCart();

                            Response.Write("<script>alert('Credit card information submitted successfully.Payment reseved.'); window.location='../Home/Home.aspx';</script>");

                        }
                        else
                        {
                                
                                ErrorMessageLabel.Text = "<span style=\"color: red;\">Payment failed. Please try again!</span>";

                                ErrorMessageLabel.Visible = true;
                            }
                    }
                else
                {
                    
                    ErrorMessageLabel.Text = "<span style=\"color: red;\">Invalide Information. Please, try again!</span>";

                    ErrorMessageLabel.Visible = true;
                }
                }
            }
             }

        }
        private bool PaymentSuccessful()
        {
           
            return true;
        }
        private void ClearCart()
        {
            
            Session["CartSessionKey"] = null;
        }

        private bool IsValidInput(string cardNumber, string cardHolderName, string expirationDate, string cvv, string adress)
        {
            
            if (string.IsNullOrWhiteSpace(cardHolderName) ||
                string.IsNullOrWhiteSpace(cardNumber) ||
                string.IsNullOrWhiteSpace(expirationDate) ||
                string.IsNullOrWhiteSpace(cvv)|| 
                string.IsNullOrWhiteSpace(adress))
            {
                return false;
            }

            return true;
        }
        private bool ValidateAdressInfo( string adress)
        {
            if (string.IsNullOrWhiteSpace(adress) )
            {
                return false;
            }
return true;
            
        }
            private bool RegisterPaymentDetails(string Name, string CardNo, string ExpiryDate, string CvvNo, string Address, string PaymentMode)
        {
            /* string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            
            string query = "INSERT INTO Payment (Name, CardNo,  ExpiryDate, CvvNo, Address, PaymentMode) " +
                "VALUES (@name, @cardNo, @expiryDate, @cvvNo, @adress, @paymentMode)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    

                    command.Parameters.AddWithValue("@name", Name);
                    command.Parameters.AddWithValue("@cardNo", CardNo);
                    command.Parameters.AddWithValue("@expiryDate", ExpiryDate);
                    command.Parameters.AddWithValue("@cvvNo", CvvNo);
                    command.Parameters.AddWithValue("@adress", Address);
                    command.Parameters.AddWithValue("@paymentMode", PaymentMode);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        private bool AdressPayment(string Address, string PaymentMode)
        {
            
            /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            string query = "INSERT INTO Payment (Address, PaymentMode) " +
                "VALUES (@adress, @paymentMode)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@adress", Address);
                    command.Parameters.AddWithValue("@paymentMode", PaymentMode);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }


        }

        private System.Web.SessionState.HttpSessionState GetSession()
        {
            return Session;
        }

        private bool  Order(System.Web.SessionState.HttpSessionState session, string Adress)
        {
            string OrderNumber = Guid.NewGuid().ToString();
            
            int Product = (int)session["Products"];
            int Quanity = (int)session["Quanity"];
            int Setion= (int)session["Email"];
            string Status;
            int Payment = GetPaymentIdByName(Adress);

            if (PaymentSuccessful())
            {
                 Status="Active";  
            }
            else
            {
                Status = "Inactive";
            }


            
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
              
        DateTime OrderDate = DateTime.Now;
            string query = "INSERT INTO Orders ( OrderNo, ProductId, Quantity, Id, Status, PaymentId, OrderDate) " +
                "VALUES ( @orderNumber, @product, @Quanity, @id, @status, @paymentMode, @orderDate)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@orderNumber", OrderNumber);
                    command.Parameters.AddWithValue("@product", Product);
                    command.Parameters.AddWithValue("@quanity", Quanity);
                    command.Parameters.AddWithValue("@id", Setion);


                    command.Parameters.AddWithValue("@status", Status);
                    command.Parameters.AddWithValue("@paymentMode", Payment);
                    command.Parameters.AddWithValue("@orderDate", OrderDate);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }

        public int GetPaymentIdByName(string PaymentMode)
        {
            int Id = 0;

            /* using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True"))*/
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"))
            {
                string query = "SELECT PaymentId FROM Payment WHERE  Address= @paymentMode";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@paymentMode", PaymentMode);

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


    }

}