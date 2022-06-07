<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportViewer.aspx.cs" MasterPageFile="~/ATI.Loyalty.WebApp.Master" Inherits="ATI.Loyalty.WebApp.ReportViewer" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
	Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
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
	<style type="text/css">
        .clsreportviewer{overflow:auto;}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     
	<%--<asp:UpdatePanel ID ="upReport" runat="server"><ContentTemplate >--%>
	<div>
		<rsweb:ReportViewer ID="rptViewer" Height="1000" CssClass="clsreportviewer " runat="server" Width="100%" PromptAreaCollapsed="true" ShowPromptAreaButton="false">
		</rsweb:ReportViewer>
	</div>
	<%--</ContentTemplate>
</asp:UpdatePanel>--%>
</asp:Content>