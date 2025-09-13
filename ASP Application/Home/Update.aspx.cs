using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
/*using System.Web.Helpers;
using System.Web.Mvc;*/
using System.Web.Services.Description;
using System.Xml.Linq;
using System.Configuration;
using System.Collections;
using System.Drawing;

namespace ASP_Application
{
    public partial class Update : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            DatabaseCreate.CreateUsersTable();
            if (!IsPostBack)
            {
                if (Session["id"] == null)
                {
                    Response.Redirect("../Login and Register/Login.aspx");
                }
                else
                {
                    /*string connectionString = ConfigurationManager.ConnectionStrings["DESKTOP-296M1MU\\PC"].ConnectionString;*/
                    /* string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
                    string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
                     using (SqlConnection connection = new SqlConnection(connectionString))
                     {
                         string query = "SELECT * FROM Users WHERE Email = @id";
                         using (SqlCommand command = new SqlCommand(query, connection))
                         {
                             command.Parameters.AddWithValue("@id", Session["id"]);
                             connection.Open();
                            
                            using (SqlDataReader reader = command.ExecuteReader())
                             {
                                 if (reader.Read())
                                 {
                                     Name.Text = reader["Name"].ToString();
                                     Username.Text = reader["Username"].ToString();
                                     Email.Text = reader["Email"].ToString();
                                     Phone.Text = reader["Phone"].ToString();
                                 }
                             }

                         }
                     }
                 }
             }
         }

         protected void Button1_Click(object sender, EventArgs e)
         {
             /*string name = Name.Text;
             string username = Username.Text;
             string email = Email.Text;
             string phone = Phone.Text;*/

                    /*string connectionString = "Data Source=DESKTOP-296M1MU\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;TrustServerCertificate=True";*/
                    string connectionString = "Data Source=DESKTOP-6BMUTNA\\SQLEXPRESS;Initial Catalog=ASP;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET Name = @name, Username = @userName, Email = @email, Phone = @phone WHERE Email = @id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@name", Name.Text);
                    cmd.Parameters.AddWithValue("@userName", Username.Text);
                    cmd.Parameters.AddWithValue("@email", Email.Text);
                    cmd.Parameters.AddWithValue("@phone", Phone.Text);
                    cmd.Parameters.AddWithValue("@id", Session["id"]);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            Response.Write("<script>alert('Profile updated successfully.'); window.location='../Home/Home.aspx';</script>");
        }
    }
}
   