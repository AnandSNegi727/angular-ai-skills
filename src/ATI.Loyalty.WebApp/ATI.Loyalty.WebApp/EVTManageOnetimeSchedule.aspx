<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="EVTManageOnetimeSchedule.aspx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTManageOnetimeSchedule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Src="~/Event Management/ucViewEventSchedule.ascx" TagPrefix="uc1" TagName="ucViewEventSchedule" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>


<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">

        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});
            $('.datePicker').datetimepicker({
                format: 'L'
            });
        }

        $(document).ready(function () {
            $('.datePicker').datetimepicker({
                format: 'L'
            });

            $(function () {
                $('.searchable').select2({});
            });
        });
    </script>

    <style type="text/css">
        #divEventBlockPopup .modal-dialog {
            max-width: 800px;
        }

        #divAddChangeModalPopup .modal-dialog {
            max-width: 800px;
        }

    </style>
    <script type="text/javascript" language="javascript">

        function LaunchEventManagePopUp(title) {
            $("#divEventBlockPopup .modal-title").html(title);
            $("#divEventBlockPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function AddChangePopup(title) {
            $("#divAddChangeModalPopup .modal-title").html(title);
            $("#divAddChangeModalPopup").modal({ backdrop: 'static', keyboard: false });
        }


    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>
  
    <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="modal-body">
                <div class="row">
                    <uc1:ucViewEventSchedule runat="server" ID="ucViewEventSchedule" />
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    

    <div id="divEventBlockPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Event Block - New</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlManageCompRedeemModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <uc1:ucEventBlock runat="server" ID="ucEventBlock" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div id="divAddChangeModalPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Offer Search</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlOfferSearch" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                 <uc1:ucEventOfferSearch runat="server" ID="ucEventOfferSearch" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

</asp:Content>
