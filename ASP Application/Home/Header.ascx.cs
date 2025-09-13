using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace ASP_Application.Home
{
    public partial class Header : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Id"] != null)
                {
                    string loggedInUserID = Session["Id"].ToString();
                    ltUsername.Text = loggedInUserID;
                    
                    lblUsername.Visible = true;
                    userMenu.Visible = true;
                    loginButton.Visible = false;

                }
                else
                {
                    lblUsername.Visible = false;
                    userMenu.Visible = false;
                    loginButton.Visible = true;
                }
            }

        }

        protected void btnCart_Click(object sender, EventArgs e)
        {
            if (Session["Id"] != null)
            {
                
                Response.Redirect("../Home/Cart.aspx");
            }
            else { 
                Response.Redirect("../Login and Register/Login.aspx");
            }
            
            
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("../Login and Register/Login.aspx");
        }

        protected void btnComplain_Click(object sender, EventArgs e)
        {
            
            string currentPage = Request.Url.AbsolutePath;
            if (currentPage.Contains("../Home/Update"))
            {
                Response.Redirect("../Home/Complain.aspx");
            }
            else
            {
                Response.Redirect("../Home/Complain.aspx");
            }
        }
        protected void btnLogout_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("../Login and Register/Login.aspx");
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            
            Response.Redirect("../Home/Update.aspx");
        }
    }
}