<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="ASP_Application.Registration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register</title>
    <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
</head>
<body>
    
        <div class="box form-box">
            <div class="container">

                <!-- <div>
    <asp:Label ID="Label1" runat="server" Text="Sign Up" Font-Size="XX-Large" Font-Bold="true" ForeColor="#9900CC"></asp:Label>
</div>-->
                <header>Sign Up</header>
                <form  id="form1" runat="server" action="" method="post">
                    <asp:Label ID="ErrorMessageLabel" runat="server" CssClass="error-message" Visible="false"></asp:Label>
                    <div class="field input">
                        <asp:TextBox ID="Name" runat="server" Placeholder="Name"></asp:TextBox>
                    </div>
                    <div class="field input">
                        <asp:TextBox ID="Username" runat="server" Placeholder="Username"></asp:TextBox>
                    </div>
                    <div class="field input">
                        <asp:TextBox ID="Email" runat="server" Placeholder="Email"></asp:TextBox>
                    </div>

                    <div class="field input">
                        <asp:TextBox ID="Phone" MaxLength="10" runat="server" TextMode="Phone" Placeholder="Phone"></asp:TextBox>
                    </div>
                    <div class="field input">
                        <asp:TextBox ID="Password" runat="server" TextMode="Password" Placeholder="Password"></asp:TextBox>
                    </div>
                    <div class="field input">
                        <asp:TextBox ID="ConfirmPassword" runat="server" TextMode="Password" Placeholder="ConfirmPassword"></asp:TextBox>
                    </div>

                    <div class="field">
                        <asp:Button class="btn" CssClass="btn" ID="RegisterButton" runat="server" Text="Register" OnClick="RegisterButton_Click" />
                    </div>

                    <div class="links">You have account? <a href="../Login and Register/Login.aspx">Sign In</a><br>
                    </div>
                </form>
            </div>
        </div>
    
</body>
</html>
