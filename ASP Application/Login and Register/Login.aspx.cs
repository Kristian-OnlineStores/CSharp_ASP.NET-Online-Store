using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace ASP_Application
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
          
        }
        
        protected void Button1_Click(object sender, EventArgs e)
        {
            
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");
            con.Open();
            string UsersQuery = "SELECT COUNT(*) FROM Users WHERE email=@email AND password=@password";
            SqlCommand cmd = new SqlCommand(UsersQuery, con); 
            cmd.Parameters.AddWithValue("@email", Email.Text);
            cmd.Parameters.AddWithValue("@password", Password.Text);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            string email = Email.Text;
            if (count > 0)
            {
                Session["id"] = Email.Text;
                string username = GetUsernameByEmail(email);
                Session["Id"] = username;
                int Id = GetIdByEmail(email);
                Session["Email"] = Id;
                
                Response.Redirect("../Home/Home.aspx");
            }
            else
             {
                ErrorMessageLabel.Text = "<span style=\"color: red;\">Invalid Email or password </span>";
                ErrorMessageLabel.Visible = true;
                
            }
        }
        string GetUsernameByEmail(string email)
            {
            string username = string.Empty;
            
           /* using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True"))*/
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"))
            {
                    string query = "SELECT Username FROM Users WHERE Email = @Email";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);

                    try
                    {
                        conn.Open();
                        username = cmd.ExecuteScalar() as string;
                    }
                    catch (Exception ex)
                    {
                        
                    }
                }
                return username;
            }
        int GetIdByEmail(string email)
        {
            int Id = 0;

            /* using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True"))*/
            using (SqlConnection conn = new SqlConnection("Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True"))
            {
                string query = "SELECT Id FROM Users WHERE Email = @Email";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);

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