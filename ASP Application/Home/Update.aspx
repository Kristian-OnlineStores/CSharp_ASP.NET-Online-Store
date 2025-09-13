<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Update.aspx.cs" Inherits="ASP_Application.Update" %>
<%@ Register Src="../Home/Header.ascx" TagName="Header" TagPrefix="uc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update</title>
    <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <uc:Header ID="Header" runat="server" />
<div class="box form-box">
        <div class="container">
    
        
            <header>Update Profile</header>
            <div class="field input">
                <asp:TextBox ID="Name" runat="server" Placeholder="Name" CssClass="form-control" ></asp:TextBox>
                <!--<input type="text" name="Name" id="Name" value="Name" placeholder="Name" autocomplete="off" required>-->
            </div>

            <div class="field input">
                <asp:TextBox ID="Username" runat="server" Placeholder="UserName" CssClass="form-control" ></asp:TextBox>

                
            </div>

            <div class="field input">
                <asp:TextBox ID="Email" runat="server" Placeholder="Email" CssClass="form-control" ></asp:TextBox>

                
            </div>
        <div class="field input">
            <asp:TextBox ID="Phone" runat="server" Placeholder="Phone Number" CssClass="form-control" ></asp:TextBox>
             

        </div>
            <div class="field">
                <!--<input type="submit" class="btn" name="submit" value="Update" required>-->
                <asp:Button CssClass="btn" ID="Button1" runat="server" Text="Update" OnClick="Button1_Click" />
            </div>
        
    </div>
</div>
    </form>
</body>
</html>
