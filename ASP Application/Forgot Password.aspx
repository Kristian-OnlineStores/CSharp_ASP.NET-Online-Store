<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Forgot Password.aspx.cs" Inherits="ASP_Application.Forgot_Password" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
    <title>Forgot Password</title>
</head>
<body>
    
        <div class="container">
        <div class="box form-box">
            <header>Forgot Password</header>

            <form id="form1" runat="server" action="" method="post">
                <asp:Label ID="ErrorMessageLabel" runat="server" CssClass="error-message" Visible="false"></asp:Label>
                <div class="field input">
                    <asp:TextBox ID="Email" runat="server" Placeholder="Email"></asp:TextBox>
                    
                </div>

                <div class="field">
                    <asp:Button ID="ResetPasswordButton" runat="server" Text="Reset Password" OnClick="ResetPasswordButton_Click" CssClass="btn" />
                    <asp:Label ID="ResetMessageLabel" runat="server" Text="" CssClass="reset-message"></asp:Label>

                </div>
            </form>
        </div>
       
    </div>
    
</body>
</html>
