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

        function showModelPopupReport(title, url, type, msg) {
            if (type == '') {
                $("#modal-default .modal-title").html(title);
                $("#modal-default").modal({ backdrop: 'static', keyboard: false });
            } 
            else if (type == 'Success') {
                $("#success-modal-default-report .modal-title").html(title);
                $("#success-modal-default-report .modal-body").html(msg);
                $("#success-modal-default-report").modal({ backdrop: 'static', keyboard: false });
            }
            else if (type == 'Error') {
                $("#error-modal-default-report .modal-title").html(title);
                $("#error-modal-default-report .modal-body").html(msg);
                $("#error-modal-default-report").modal({ backdrop: 'static', keyboard: false });
            }
        }
    </script>
	<style type="text/css">
        .clsreportviewer{overflow:auto;}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="modal fade" id="error-modal-default-report">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header alert-danger">
                    <h4 class="modal-title" id="modelTitleReportError"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>        
    <div class="modal fade" id="success-modal-default-report">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header alert-success">
                    <h4 class="modal-title" id="modelTitleReportAlert"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
     	
	<div>
		<rsweb:ReportViewer ID="rptViewer" Height="1000" CssClass="clsreportviewer " runat="server" Width="100%" PromptAreaCollapsed="true" ShowPromptAreaButton="false">
		</rsweb:ReportViewer>
	</div>
</asp:Content>