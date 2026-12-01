<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HoverCard.aspx.cs" Inherits="SampleTasks.Web.HoverCard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Hover Card</title>
</head>
<body>
    <form id="HoverForm" runat="server">
        <h1>Hover Card</h1>
        <asp:Button ID="HoverBtn" runat="server" Text="Hi"
                    OnClick="HoverBtn_Click"
                    OnMouseOver="clientHover"
                    OnKeyPress="clientKey" />
    </form>
</body>
</html>

<!-- fresh re-analysis probe -->
