using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;

namespace ASP_Application
{
    public partial class Forgot_Password : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
        }
        protected void ResetPasswordButton_Click(object sender, EventArgs e)
        {
            string email = Request.Form["email"];
           

            if (UserExists(email))
            {

                Response.Write("<script>alert('Password reset email sent successfully.'); window.location='../Login and Register/Login.aspx';</script>");
            }
            else
            {

                ErrorMessageLabel.Text = "<span style=\"color: red;\">User with this email does not exist. Please, try again!</span>";

                 ErrorMessageLabel.Visible = true;
                  
            }
        }
        private bool UserExists(string email)
        {
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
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
        
    }
}


