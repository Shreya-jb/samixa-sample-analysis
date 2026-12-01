<%@ Page Language="C#" AutoEventWireup="true" Title="Up to 50%> off" CodeBehind="SaleBanner.aspx.cs" Inherits="SampleTasks.Web.SaleBanner" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Sale Banner</title>
</head>
<body>
    <form id="SaleForm" runat="server">
        <h1>Seasonal Sale</h1>
        <asp:Button ID="BuyButton" runat="server" Text="Buy now" OnClick="BuyButton_Click" />
        <asp:Label ID="SaleLabel" runat="server" Text="Hurry" />
    </form>
</body>
</html>

<!-- fresh re-analysis probe 20261201T055538Z -->
