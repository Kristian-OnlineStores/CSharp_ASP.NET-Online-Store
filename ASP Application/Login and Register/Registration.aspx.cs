using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Input;
using ASP_Application;


namespace ASP_Application
{
    public partial class Registration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DatabaseCreate.CreateUsersTable();
        }

        protected void RegisterButton_Click(object sender, EventArgs e)
        {
            string name = Name.Text;
            string username = Username.Text;
            string email = Email.Text;
            string phone = Phone.Text;
            string password = Password.Text;
            string confirmPassword = ConfirmPassword.Text;

            if (IsValidInput(name, username, email, phone, password, confirmPassword))
            {
                if (UserExists(email))
                {
                    /* Response.Write("This email is used, Try another One Please!");*/
                    ErrorMessageLabel.Text = "<span style=\"color: red;\">This email is used. Try another one please!</span>";

                    ErrorMessageLabel.Visible = true;
                }
                else
                {
                    if (RegisterUser(name,username, email, phone, password))
                    {
                        Response.Write("<script>alert('Registration is successful'); window.location='../Login and Register/Login.aspx';</script>");
                        /*Response.Redirect("Login.aspx?message=success");*/
                        /*Session["RegistrationSuccess"] = true; */

                    }
                    else
                    {
                        /*Response.Write("Registration error. Please, try again.");*/
                        ErrorMessageLabel.Text = "<span style=\"color: red;\">Registration error. Please, try again!</span>";

                        ErrorMessageLabel.Visible = true;
                    }
                }
            }
            else
            {
                /* Response.Write("Invalid data. Please enter valid data."); */
                ErrorMessageLabel.Text = "<span style=\"color: red;\">Invalid data. Please enter valid data!</span>";

                ErrorMessageLabel.Visible = true;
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

        private bool RegisterUser(string name, string username, string email, string phone, string password)
        {
            /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
            string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            string query = "INSERT INTO Users (Name, Username, Email, Phone, Password) VALUES (@name, @username, @email, @phone_number, @password)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    /*string hashedPassword = HashPassword(password);*/

                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@username", username);
                   command.Parameters.AddWithValue("@email", email);
                   command.Parameters.AddWithValue("@phone_number", phone);
                   command.Parameters.AddWithValue("@password", password);

                   connection.Open();
                   int rowsAffected = command.ExecuteNonQuery();
                   return rowsAffected > 0;
               }
           }
       }

      /* private string HashPassword(string password)
       {
           using (SHA256 sha256Hash = SHA256.Create())
           {
               byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
               StringBuilder builder = new StringBuilder();
               for (int i = 0; i < bytes.Length; i++)
               {
                   builder.Append(bytes[i].ToString("x2"));
               }
               return builder.ToString();
           }
       }*/

         private bool IsValidInput(string name, string username, string email, string phone, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                return false;
            }

            if (!IsValidEmail(email))
            {
                return false;
            }

            if (!IsValidPhone(phone))
            {
                return false;
            }

            if (password != confirmPassword)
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

        private bool IsValidPhone(string phone)
        {
            return IsDigitsOnly(phone) && (phone.Length >= 10 && phone.Length <= 12);
        }

        private bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }
}