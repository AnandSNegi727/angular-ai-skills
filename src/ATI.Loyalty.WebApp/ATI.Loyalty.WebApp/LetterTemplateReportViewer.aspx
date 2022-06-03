<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LetterTemplateReportViewer.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.LetterTemplateReportViewer" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .reportViewerContainer > span
        {
            display: block;
            height: 100% !important;
        }
        
        .reportVwr
        {
            height: 100% !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div class="reportViewerContainer">
        <rsweb:ReportViewer ID="reportVwr" runat="server" ZoomMode="Percent" ZoomPercent="150" AsyncRendering="False"
            SizeToReportContent="True" />
    </div>
    </form>
</body>
</html>
