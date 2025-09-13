<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="ASP_Application.Home.Home" %>
<%@ Register Src="../Home/Header.ascx" TagName="Header" TagPrefix="uc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">

    <title>Home</title>
    
   <link rel="stylesheet" href="../TemplateFiles/style.css " type="text/css" />
    <style>
      
        .categories{
            display: flex;
  justify-content: center;
        }
        
      .category-list {
            margin-bottom: 20px;
        }
        .category-list a {
            margin-right: 10px;
            cursor: pointer;
            text-decoration: underline;
            color: blue;
        }
        
        .categories a:hover {
            background-color: #f0f0f0;
        }

        .product-container {

            display: flex;
            flex-wrap: wrap;
             /*justify-content: center;
             max-height: 500px;  Променете височината според вашите нужди 
    overflow-y: auto;  Добавете вертикален скролбар при необходимост */
              overflow-y: auto;
            gap: 20px;
        }
        .product-item {
            flex: 1 1 calc(33.333% - 20px);
            box-sizing: border-box;
            border: 1px solid #ccc;
            padding: 10px;
            margin: 10px 0;
            text-align: center;
        }
        .product-item img {
            max-width: 100%;
            height: auto;
            width: 100%;
            max-width: 150px;
           /* width: 150px; */
            height: 150px; 
            object-fit: cover; 
        }
        
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <uc:Header ID="Header" runat="server" />

        <div class="box form-box">

             <div class="categories">


</div>
           

            <div class="product-container">

                <asp:Repeater ID="ProductsRepeater" runat="server">
                    <ItemTemplate>
                        <div class="product-item">
                            <img src='<%# Eval("ImageUrl") %>' alt='<%# Eval("Name") %>' />
                            <h4><%# Eval("Name") %></h4>
                            <p>Price: <%# Eval("Price") %> lv</p>
                            <asp:Button ID="AddToCartButton" runat="server" Text="Add to Cart" OnClick="AddToCartButton_Click" CssClass="btn" CommandArgument='<%# Eval("ProductID") %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

    </form>


    <script>
        const categoryButtons = document.querySelectorAll('.category-button');
        const products = document.querySelectorAll('.product-item');

        categoryButtons.forEach(button => {
            button.addEventListener('click', () => {
                const selectedCategory = button.getAttribute('data-category');
                products.forEach(product => {
                    const productCategory = product.getAttribute('data-category');
                    if (selectedCategory === 'all' || productCategory === selectedCategory) {
                        product.style.display = 'block';
                    } else {
                        product.style.display = 'none';
                    }
                });
            });
        });
    </script>
</body>
</html>
