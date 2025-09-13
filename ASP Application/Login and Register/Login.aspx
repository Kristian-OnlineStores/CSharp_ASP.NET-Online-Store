<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ASP_Application.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
</head>
<body>
   

        <div class="box form-box">
            <div class="container">
<header>Sign In</header>
                <asp:Label ID="ErrorMessageLabel" runat="server" CssClass="error-message" Visible="false"></asp:Label>
                <form id="form1"  method="post" runat="server">
       
                    
                    <div class="field input">
                        <asp:TextBox ID="Email" runat="server" Placeholder="Email"></asp:TextBox>
                    </div>

                    <div class="field input">
                        <asp:TextBox ID="Password" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox>
                    </div>

                    <input class="checkbox" type="checkbox" onchange="document.getElementById('Password').type=this.checked? 'text': 'password' " /> Show Password
                    
                    <div class="field">
                        <asp:Button CssClass="btn" ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" />

                        <asp:Button CssClass="btn" ID="Button2" runat="server" Text="Cancel" />
                    </div>

                    <div class="links">
                        Don't have account? <a href="../Login and Register/Registration.aspx">Sign Up</a><br>
                        <a href="../Forgot Password.aspx">Forgot Password?</a>
                    </div>
                </form>
    </div>
</div> 
            
    
</body>
</html>
