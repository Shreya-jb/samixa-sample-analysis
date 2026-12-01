<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="SampleTasks.Web.Dashboard" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Dashboard</title>
    <script type="text/javascript">
        function loadCount() {
            $.post('TaskApi.asmx/GetOpenCount', {}, function (d) { });
        }
        function addQuick() {
            var url = 'TaskApi.asmx/AddQuick';
            $.ajax({ url: url, type: 'POST', data: { title: 'x' } });
        }
        function exportCsv() {
            var x = new XMLHttpRequest();
            x.open('GET', 'Export.ashx');
            x.send();
        }
        function brokenCall() {
            $.post('TaskApi.asmx/NoSuchMethod', {});
        }
    </script>
</head>
<body>
    <form id="DashForm" runat="server">
        <button type="button" id="CountBtn" onclick="loadCount()">Count</button>
        <button type="button" id="QuickBtn" onclick="addQuick()">Quick add</button>
        <button type="button" id="ExportBtn" onclick="exportCsv()">Export</button>
        <button type="button" id="BrokenBtn" onclick="brokenCall()">Broken</button>
    </form>
</body>
</html>
