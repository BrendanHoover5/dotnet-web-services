<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebBrowserApp._Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Simple Web Browser with Calculator and Temperature Display</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <label for="txtUrl">Enter URL:</label>
            <asp:TextBox ID="txtUrl" runat="server" Width="400px"></asp:TextBox>
            <asp:Button ID="btnGo" runat="server" Text="Go" OnClick="btnGo_Click" />
        </div>
        <br />
        <label for="txtHtmlContent">Page HTML Content:</label>
        <asp:TextBox ID="txtHtmlContent" runat="server" TextMode="MultiLine" Rows="30" Width="100%" ReadOnly="true" />

        <br /><br />
        <!-- Temperature Display section -->
         <section>
            <h2>Current Weather</h2>

            <!-- Label where temperature will be displayed -->
            <asp:Label ID="lblTemperature" runat="server" Text="97 Degrees Fahrenheit" CssClass="text-success"></asp:Label>
        </section>
        <!-- Calculator section -->
        <section class="row" aria-labelledby="calculatorTitle">
            <h2 id="calculatorTitle">Simple Calculator</h2>
            <p>Enter two numbers and choose an operation:</p>

            <label for="txtNum1">First Number:</label>
            <asp:TextBox ID="txtNum1" runat="server" CssClass="form-control"></asp:TextBox><br />

            <label for="txtNum2">Second Number:</label>
            <asp:TextBox ID="txtNum2" runat="server" CssClass="form-control"></asp:TextBox><br />

            <asp:Button ID="btnAdd" runat="server" Text="+" OnClick="btnAdd_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnSubtract" runat="server" Text="-" OnClick="btnSubtract_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnMultiply" runat="server" Text="*" OnClick="btnMultiply_Click" CssClass="btn btn-primary" />
            <asp:Button ID="btnDivide" runat="server" Text="/" OnClick="btnDivide_Click" CssClass="btn btn-primary" /><br /><br />

            <asp:Label ID="lblCalcResult" runat="server" Text="" CssClass="text-success"></asp:Label>
        </section>

    </form>
</body>
</html>

