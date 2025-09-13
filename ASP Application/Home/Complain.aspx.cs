using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP_Application
{
    public partial class Complain : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
            DatabaseCreate.CreateComplainsTable();

        }

        protected void SubmitButton_Click(object sender, EventArgs e)
        {
            
            string name = Name.Text;
            string email = Email.Text;
            string message = Message.Text;
            if (IsValidInput(name, email, message))
            {
                if (UserExists(email))
                {
                    /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
                    string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Complains (name, email, message) VALUES (@Name, @Email, @Message)";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Name", name);
                            command.Parameters.AddWithValue("@Email", email);
                            command.Parameters.AddWithValue("@Message", message);

                            connection.Open();
                            command.ExecuteNonQuery();
                        }
                    }
                    Response.Write("<script>alert('Complaint submitted successfully.'); window.location='../Home/Home.aspx';</script>");

                    
                }
                else { 
                
                ErrorMessageLabel.Text = "<span style=\"color: red;\">There is no user with this email. " +
                        "Try another one please!</span>";
                    ErrorMessageLabel.Visible = true;
                }
            }
            else
            {
                ErrorMessageLabel.Text = "<span style=\"color: red;\">Invalid data. Please enter valid data!</span>";

            }
        }
            private bool UserExists(string email)
            {
            /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            string query = "SELECT COUNT(*) FROM Users WHERE Email = @Email";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        connection.Open();
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            private bool IsValidInput(string name, string email, string message)
            {
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                    string.IsNullOrWhiteSpace(message))
                {
                    return false;
                }
            if (!IsValidEmail(email))
            {
                return false;
            }


            return true;
            }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        protected void GoBackButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("../Home/Home.aspx");
        }
    }
}