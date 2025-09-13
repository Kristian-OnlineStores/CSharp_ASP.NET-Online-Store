<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pay.aspx.cs" Inherits="ASP_Application.Payment.Pay" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="../TemplateFiles/style.css" type="text/css" />
    <title>Payment</title>
    <style>
        .form-container {
            margin: 50px;
            padding: 20px;
            border: 1px solid #ccc;
            border-radius: 5px;
            width: 300px;
            display: flex;
            flex-direction: column;
            padding: 15px 25px;
            position: absolute;
            top: 32%;
            left: 46%;
            transform: translate(-50%, -50%);
        }

        .form-group {
            margin-bottom: 15px;
        }

            .form-group label {
                display: block;
                margin-bottom: 5px;
            }

            .form-group input, .form-group select {
                width: 100%;
                padding: 8px;
                box-sizing: border-box;
            }

            .form-group button {
                width: 100%;
                padding: 10px;
                background-color: #4CAF50;
                color: white;
                border: none;
                border-radius: 5px;
                cursor: pointer;
            }

                .form-group button:hover {
                    background-color: #45a049;
                }

        .hidden {
            display: none;
        }
    </style>

    <script type="text/javascript">
        function togglePaymentFields() {
            var paymentMode = document.getElementById('<%= DropDownList.ClientID %>').value;

            var payment = document.getElementById('paymentFields');
            var cardNumber = document.getElementById('<%= CardNumber.ClientID %>');
            var expirationDate = document.getElementById('<%= ExpirationDate.ClientID %>');
            var cvv = document.getElementById('<%= CVV.ClientID %>');
            var cardHolderName = document.getElementById('<%= CardHolderName.ClientID %>');
            var adress = document.getElementById('<%=  Adress.ClientID %>');

            if (paymentMode)
            {
                if (paymentMode == 'Payment_on_Delivery')
                {
                    adress.value = "Adress";
                    adress.classList.add('placeholder');
                    paymentFields.classList.add('hidden');
                }
                else
                {
                    payment.classList.remove('hidden');
                    cardNumber.value = "Card Number";
                    cardNumber.classList.add('placeholder');
                    expirationDate.value = "Expiration Date";
                    expirationDate.classList.add('placeholder');
                    cvv.value = "Cvv";
                    cvv.classList.add('placeholder');
                    cardHolderName.value = "Card Holder Name";
                    cardHolderName.classList.add('placeholder');
                    adress.value = "Adress";
                    adress.classList.add('placeholder');

                }
            }
            else {
                paymentFields.classList.add('hidden');

            }
        }

        function handleFocus(input, placeholderText) {
            if (input.value === placeholderText) {
                input.value = '';
                input.classList.remove('placeholder');
            }
        }

        function handleBlur(input, placeholderText) {
            if (input.value === '') {
                input.value = placeholderText;
                input.classList.add('placeholder');
            }
        }

        function formatCardNumber(input) {
            var value = input.value.replace(/\s/g, '').replace(/[^0-9]/g, '');
            if (value.length > 0) {
                input.value = value.match(/.{1,4}/g).join(' ');
            }
        }

        function formatExpirationDate(input) {
            var value = input.value.replace(/[^0-9]/g, '');
            if (value.length === 2) {
                input.value = value + '/';
            } else if (value.length > 2) {
                input.value = value.slice(0, 2) + '/' + value.slice(2, 4);
            }

        }
    </script>
</head>
<body>
    <form id="creditCardForm" runat="server">

        <div class="form-container">
            <asp:Label ID="ErrorMessageLabel" runat="server" CssClass="error-message" Visible="false"></asp:Label>

            <div class="form-group">
                
                <asp:TextBox ID="Adress" runat="server" placeholder=" ul. „Ivan Denkoglu“ 24, 1000 Sofia"
                    onfocus="handleFocus(this, 'Adress')" onblur="handleBlur(this, 'Adress')" required="required"></asp:TextBox>
            </div>

            <div class="form-group">
                <label for="PaymentMode">Payment Method</label>
                <asp:DropDownList ID="DropDownList" runat="server" AutoPostBack="true" OnSelectedIndexChanged="PaymentMode_SelectedIndexChanged">
                    <asp:ListItem Text="Select Payment Mode" Value="" />
                    <asp:ListItem Text="Visa" Value="Visa" />
                    <asp:ListItem Text="MasterCard" Value="MasterCard" />
                    <asp:ListItem Text="Payment on delivery" Value="Payment_on_Delivery" />
                </asp:DropDownList>
            </div>
            <div id="paymentFields" class="hidden">

                <div class="form-group">


                    <asp:TextBox ID="CardNumber" runat="server" MaxLength="19" placeholder="0000 0000 0000 0000"
                        onfocus="handleFocus(this, 'Card Number')" onblur="handleBlur(this, 'Card Number')"
                        oninput="formatCardNumber(this)"></asp:TextBox>

                </div>

                <div class="form-group">

                    <asp:TextBox ID="ExpirationDate" runat="server" MaxLength="7" placeholder="MM/YY"
                        onfocus="handleFocus(this, 'Expiration Date')" onblur="handleBlur(this, 'Expiration Date')"
                        oninput="formatExpirationDate(this)"></asp:TextBox>
                </div>

                <div class="form-group">
                    <!--<label for="cvv">CVV:</label>-->
                    <asp:TextBox ID="CVV" runat="server" MaxLength="3" placeholder="000"
                        onfocus="handleFocus(this,'Cvv')" onblur="handleBlur(this,'Cvv')"></asp:TextBox>
                </div>

                <!--<div class="form-group">
                    <label for="address">Address:</label>
                    <asp:TextBox ID="Address" runat="server" placeholder="Your address"></asp:TextBox>
                </div>-->
                <div class="form-group">

                    <asp:TextBox ID="CardHolderName" runat="server" placeholder="John Doe"
                        onfocus="handleFocus(this, 'Card Holder Name')" onblur="handleBlur(this, 'Card Holder Name')"></asp:TextBox>
                </div>


            </div>
            <div id="paymentFieldsMaster" class="hidden">
            </div>

            <div class="form-group">
                <asp:Button ID="submitButton" runat="server" Text="Submit" OnClick="SubmitButton_Click" />
            </div>
        </div>
    </form>
    <script type="text/javascript">
        document.getElementById('<%= DropDownList.ClientID %>').addEventListener('change', togglePaymentFields);
        window.onload = togglePaymentFields;
    </script>
</body>
</html>
