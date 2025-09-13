<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="../Home/Cart.aspx.cs" Inherits="ASP_Application.Cart" %>
 <%@ Register Src="../Home/Header.ascx" TagName="Header" TagPrefix="uc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Cart</title>
     <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <uc:Header ID="Header" runat="server" />
        <div class="container">
    <div class="box form-box">
        <header>Cart</header>
        <asp:Label ID="ErrorMessageLabel" runat="server" CssClass="error-message" Visible="false"></asp:Label>
        <div class="cart-items">
                <asp:Repeater ID="CartRepeater" runat="server">
                    <ItemTemplate>
                        <div class="cart-item">
                            <p><%# Eval("Product.Name") %> (x<%# Eval("Quantity") %>) - <%# Convert.ToDecimal(Eval("Product.Price")) * Convert.ToInt32(Eval("Quantity")) %> lv</p>
                            <asp:Button ID="RemoveOneFromCartButton" runat="server" Text="RemoveOne" OnClick="RemoveOneCartButton_Click" CssClass="btn" CommandArgument='<%# Eval("Product.ProductID") %>' />
                            <asp:Button ID="RemoveFromCartButton" runat="server" Text="RemoveAll" OnClick="RemoveFromCartButton_Click" CssClass="btn" CommandArgument='<%# Eval("Product.ProductID") %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            <div class="cart-total">
                <asp:Button ID="PayButton" runat="server" Text="Go To Pay" OnClick="PayButton_Click" CssClass="btn" CommandArgument='<%# Eval("Product.ProductID") %>' /><h6>Total: <asp:Literal ID="CartTotalLiteral" runat="server" />lv</h6>
            </div>
        </div>
            </div>
    </form>
</body>
</html>

