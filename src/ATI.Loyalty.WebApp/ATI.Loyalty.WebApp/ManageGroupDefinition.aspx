<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroupDefinition.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroupDefinition" %>

<%@ Register Src="~/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>

<asp:Content ID="ManageGroupDefinition" ContentPlaceHolderID="head" runat="server">
    <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />
    <script type="text/javascript">

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function ShowPopUp() {
            $("#ViewReinstatingModal .modal-title").html("ERROR!");
            $("#ViewReinstatingModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HidePopUp() {
            $('#ViewReinstatingModal').modal('hide');
        }

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function HideProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "none";
        }

        function setTooltip(ev, obj) {
            var text = $(obj).val();
            obj.title = text;
        }

        function ToggleCard(postback) {
            var className = $('#toggleButton')[0].children[0].className;
            if (postback == 'false') {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').removeAttr("style");
                }
                else {
                    //Add Style
                    $('#expandCard').attr('style', 'overflow-y:auto;height:90vh;overflow-x:hidden');
                }
            }
            else {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').attr('style', 'overflow-y:auto;height:90vh;overflow-x:hidden');
                }
                else {
                    //Add Style
                    $('#expandCard').removeAttr("style");
                }
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Group Definition </h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updGroupDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageGroups" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                   
                                    <div class="col-12 col-md-12">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-11 col-md-11">
                                                        <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                             
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info"/>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:HiddenField ID="hidID" runat="server" />

                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>

                    </ContentTemplate>

                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%--Modal for Reinstating--%>
    <div class="bootstrap-iso">
        <div id="ViewReinstatingModal" class="modal fade border-success modal-lg" role="dialog" style="margin-left: 650px; margin-top: 100px;">
            <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                <div class="modal-content" style="width: 400px; height: 220px;">
                    <div class="modal-header alert-danger" style="font-size: small">
                        <h6 class="modal-title font-weight-bold text-dark"></h6>
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                    <div class="modal-body">
                        <div>
                            <div class="row">
                                <div class="col">
                                    <asp:Label ID="lblMessage" Font-Size="Small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row pt-6">
                                <div class="col" style="margin-top: 40px; margin-left: 130px;">
                                    <asp:Button ID="btnCancelMessage" Font-Size="Small" Width="100px" Height="40px" CssClass="btn btn-danger" runat="server" Text="Ok"/>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divAlertPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title">Warning</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="form-group col-12 col-md-12 text-center">
                            <asp:Label ID="lblInactivityDays" ClientIDMode="Static" runat="server" ForeColor="Red" Text="Inactivity Days value should not be greater than Max # of days in a Trip."></asp:Label>
                            <asp:Label ID="lblTripNotSelected" ClientIDMode="Static" runat="server" ForeColor="Red" Text="Please select a trip definition to proceed." CssClass="displayNone"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <button id="btnClose" value="OK" class="btn btn-sm btn-info" data-dismiss="modal">OK</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">

        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };
       
    </script>
</asp:Content>
