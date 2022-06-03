<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportViewerShoppingList.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ReportViewerShoppingList" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
     <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        function ReportError(msg, title) {

            var dvtitle = window.parent.document.getElementById("dvpopupheader");
            var ele = window.parent.document.getElementById("dvpopup");
            var dvmsg = window.parent.document.getElementById("dvpopupmsg");
            ele.style.display = "block";
            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;
        }  
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div>
        <rsweb:ReportViewer ID="rptViewer" Height="550" runat="server" Width="100%">
        </rsweb:ReportViewer>
    </div>
    </form>
</body>
</html>
