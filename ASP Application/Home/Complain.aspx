<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Complain.aspx.cs" Inherits="ASP_Application.Complain" %>
<%@ Register Src="../Home/Header.ascx" TagPrefix="uc" TagName="Header" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Complain</title>
    <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
    <script type="text/javascript">

        function clearMessage() {
            document.getElementById('<%= Message.ClientID %>').value = '';
        }

        function goToHomePage() {
            window.location.href = '../Home/Home.aspx';
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        
        <uc:Header ID="Header" runat="server" />
        <div class="box form-box">
        <div class="container">
            
                <header>Complain</header>
                
                <!--<asp:Label ID="StatusLabel" runat="server" Text="" CssClass="status-label"></asp:Label>-->
                <asp:Label ID="ErrorMessageLabel" runat="server" CssClass="error-message" Visible="false"></asp:Label>
                <div class="field input">
                    <asp:TextBox ID="Name" runat="server" Placeholder="Name" CssClass="form-control" ></asp:TextBox>
                </div>

                <div class="field input">
                    <asp:TextBox ID="Email" runat="server" Placeholder="Email" CssClass="form-control" ></asp:TextBox>
                </div>

                <div class="field input">
                    <asp:TextBox ID="Message" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" Placeholder="Message" ></asp:TextBox>
                </div>

                <div class="field">
                    <asp:Button ID="SubmitButton" runat="server" Text="Submit" CssClass="btn" OnClick="SubmitButton_Click" />
                    <asp:Button ID="ClearButton" runat="server" Text="Clear" CssClass="btn" OnClientClick="clearMessage(); return false;" />
                    <asp:Button ID="GoBackButton" runat="server" Text="Go back" CssClass="btn" OnClientClick="goToHomePage(); return false;" />
                </div>

            </div>
        </div>
    </form>

</body>
</html>
