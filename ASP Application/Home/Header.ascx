<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="../Home/Header.ascx.cs" Inherits="ASP_Application.Home.Header" %>

<link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
<!--<link rel="stylesheet" href="../TemplateFiles/css/style.css" type="text/css" />-->
<div class="nav">
    <div class="logo">
      <p><a href="../Home/Home.aspx"><img src="../TemplateFiles/images/favicon.png" alt="No img" width="40" height="30"></a> </p>
  </div>
    <div class="right-links">
    <div class="user_option">
        <asp:Button CssClass="btn" ID="Button2" runat="server" Text="Cart" OnClick="btnCart_Click" />
         <asp:Button CssClass="btn" ID="Button1" runat="server" Text="Complain" OnClick="btnComplain_Click" />
 <asp:Label ID="lblUsername" runat="server" Visible="false" CssClass="username-label"></asp:Label>
 <asp:PlaceHolder ID="userMenu" runat="server" Visible="false">
     <div class="dropdown">
         <button class="dropbtn"><b><asp:Literal ID="ltUsername" runat="server"></asp:Literal></b></button>
         <div class="dropdown-content">
              <a href="../Home/Update.aspx?Id=<%# Session["res_id"] %>">Update Profile</a>
             <a href="../Login and Register/Login.aspx">Log Out</a>
             
         </div>
     </div>
 </asp:PlaceHolder>
 <asp:PlaceHolder ID="loginButton" runat="server" Visible="false">
    <!-- <a href="Login.aspx"><button class="btn" >Log in</button></a>-->
     <asp:Button CssClass="btn" ID="Login" runat="server" Text="Login" OnClick="btnLogin_Click" />
 </asp:PlaceHolder>

           </div>
</div>
    </div>