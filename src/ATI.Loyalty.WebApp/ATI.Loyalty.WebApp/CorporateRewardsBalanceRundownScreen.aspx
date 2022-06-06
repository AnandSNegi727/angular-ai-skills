<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CorporateRewardsBalanceRundownScreen.aspx.cs" Inherits="ATI.Loyalty.WebApp.CorporateRewardsBalanceRundownScreen" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <script type="text/javascript">

        function ClosePopUp() {

            $('.window #close').click(function () {

                $('#mask').hide();
                $('.window').hide();
            });
        }

        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }


        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }


        function StopParent() {
            parent.idStopTimer.click();
        }
        function isNumberKey(evt) {

            var regex = new RegExp("^[0-9-]+$");
            var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
            if (!regex.test(str)) {
                return false;
            }
        }
        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "HideModelPopUp", "HideModelPopUp('divAdjustmtDtlsPopup');", true);

        //ScriptManager.RegisterStartupScript(Page, this.GetType(), "LaunchRedemptionPopUp", "LaunchRedemptionPopUp('Redemption Details');", true);

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function LaunchAdjustBlncePopUp(title) {
            $("#divAdjustBalancePopup .modal-title").html(title);
            $("#divAdjustBalancePopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchAuthenticatoinPopUp(title) {
            $("#divAuthorisationPopup .modal-title").html(title);
            $("#divAuthorisationPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchAdjustmtDtlsPopUp(title) {
            $("#divAdjustmtDtlsPopup .modal-title").html(title);
            $("#divAdjustmtDtlsPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchEarningDtlsPopUp(title) {
            $("#divEarningDtlsPopup .modal-title").html(title);
            $("#divEarningDtlsPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchRedemptionPopUp(title) {
            $("#divRedemptionDtlsPopup .modal-title").html(title);
            $("#divRedemptionDtlsPopup").modal({ backdrop: 'static', keyboard: false });
        }

    </script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('.ig-dialog .ig_Header').addClass('bg-color');
        })
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager2" runat="server">
        </asp:ScriptManager>

        <div id="dvProgress" style="position: absolute; top: 40%; left: 40%; width: 127px; height: auto; z-index: 500; display: none;">
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body" style="height: 500px;">

                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <asp:Panel ID="pnlRewardsBalance" runat="server">
                                <ig:WebDataGrid ID="wdgRewardsBalance" runat="server" Width="100%" Height="500px" Border="0"
                                    CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="TransactionDateTime" Key="TransactionDateTime" Width="20%" DataFormatString="{0: MM/dd/yyyy hh:mm:ss tt}">
                                            <Header Text="Transaction Date/Time"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="TransactionType" Key="TransactionType" Width="14%">
                                            <Header Text="TransactionType"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="PatronId" Key="PatronId" Width="13%">
                                            <Header Text="Player/UserID"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Location" Key="Location" Width="12%">
                                            <Header Text="Location"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Amount" Key="Amount" Width="15%" DataFormatString="{0:C}">
                                            <Header Text="Amount"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Balance" Key="Balance" Width="15%" DataFormatString="{0:C}">
                                            <Header Text="Balance"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Paging PageSize="10">
                                        </ig:Paging>
                                        <ig:Filtering EnableInheritance="True">
                                        </ig:Filtering>
                                        <ig:Selection CellClickAction="Row" SelectedCellCssClass="cellClass" Enabled="True"
                                            RowSelectType="Single" CellSelectType="None">
                                        </ig:Selection>
                                        <ig:ColumnResizing Enabled="true">
                                        </ig:ColumnResizing>
                                    </Behaviors>
                                    <EmptyRowsTemplate>
                                        <span>No Records Found</span>
                                    </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </asp:Panel>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="card-footer text-right">
                    <asp:Button ID="btnAdjustBalance" CssClass="btn btn-sm btn-info" runat="server" OnClientClick="doTimerSync();"
                        Text="Adjust Balance" OnClick="btnAdjustBalance_Click" />
                    <asp:Button ID="btnViewTransaction" CssClass="btn btn-sm btn-success" runat="server" OnClientClick="doTimerSync();"
                        Text="View Transaction" OnClick="btnViewTransaction_Click" />
                </div>
            </div>
        </div>

        <div id="divRedemptionDtlsPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Redemption Details</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblRedemptionLocation" runat="server" Text="Redemption Location"></asp:Label>
                                <asp:TextBox ID="txtRedemptionLocation" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblAmount" Text="Amount" Style="margin-left: 10px;" runat="server"></asp:Label>
                                <asp:TextBox ID="txtAmount" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblPlayerID" Text="Player ID" runat="server"></asp:Label>
                                <asp:TextBox ID="txtPlayerID" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>

                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblTransactionDateTime" Text="Transaction Date/Time" runat="server"></asp:Label>
                                <asp:TextBox ID="txtTransDateTime" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblOutletID" runat="server" Text="Outlet ID"></asp:Label>
                                <asp:TextBox ID="txtOutletID" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblGamingDate" runat="server" Text="Gaming Date"></asp:Label>
                                <asp:TextBox ID="txtGamingDate" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="divEarningDtlsPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Earning Details</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblEarningPlayerID" Text="Player ID" runat="server"></asp:Label>
                                <asp:TextBox ID="txtEarningPlayerID" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblEarningAmount" runat="server" Text="Amount"></asp:Label>
                                <asp:TextBox ID="txtEarningAmount" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblRewardsRuleID" Text="Rewards Rule ID" runat="server"></asp:Label>
                                <asp:TextBox ID="txtRewardsRuleID" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>

                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblEarningTransDateTime" runat="server" Text="Transaction Date/Time"></asp:Label>
                                <asp:TextBox ID="txtEarningTransDateTime" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblEarningGamingDate" runat="server" Text="Gaming Date"></asp:Label>
                                <asp:TextBox ID="txtEarningGamingDate" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="divAdjustmtDtlsPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Balance Adjustment Details</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblAdjustmentLocation" runat="server" Text="Adjustment Location"></asp:Label>
                                <asp:TextBox ID="txtAdjustmentLocation" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount" DataFormatString="${0:F2}"></asp:Label>
                                <asp:TextBox ID="txtAdjustmentAmount" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblUserID" Text="UserID" runat="server"></asp:Label>
                                <asp:TextBox ID="txtUserID" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>

                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblAdjustmentTransDateTime" runat="server" Text="Transaction Date/Time"></asp:Label>
                                <asp:TextBox ID="txtAdjustmentTransDateTime" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblAdjustmentGamingDate" runat="server" Text="Gaming Date"></asp:Label>
                                <asp:TextBox ID="txtAdjustmentGamingDate" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Label ID="lblWorkstation" runat="server" Text="Workstation"></asp:Label>
                                <asp:TextBox ID="txtWorkstation" CssClass="form-control form-control-sm" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="divAdjustBalancePopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Adjust Balance</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="updAdjustBlnce" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label AssociatedControlID="txtAdjustAmount" ID="Label9" Text="Enter the amount to adjust" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtAdjustAmount" MaxLength="10" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" runat="server" />
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="modal-footer">
                                <div class="row pt-2">
                                    <div class="col-12">
                                        <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" data-dismiss="modal"/>
                                        <asp:Button ID="btnSaveAdjustment" CssClass="btn btn-sm btn-info" runat="server" Text="Save" OnClick="btnSaveAdjustment_Click" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="divAuthorisationPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">AUTHORIZATION</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Panel runat="server" ID="ValidatePasswordPanel">
                                    <asp:Label ID="PasswordRequired" CssClass="required" runat="server" Text="Password"></asp:Label>
                                    <asp:TextBox ID="TxtAuthorisationPwd" CssClass="form-control form-control-sm" runat="server" TextMode="Password"></asp:TextBox><br />
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Panel runat="server" ID="ValidateReasonPanel">
                                    <asp:Label ID="ReasonRequired" CssClass="required" runat="server" Text="Reason"></asp:Label>
                                    <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control form-control-sm" DataTextField="OverrideReason"
                                        DataValueField="ID">
                                    </asp:DropDownList>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-6 col-md-6">
                                <asp:Panel runat="server" ID="ValidateCommentPanel">
                                    <asp:Label ID="CommentRequired" CssClass="required" runat="server" Text="Comment"></asp:Label>
                                    <asp:TextBox ID="TxtAuthComment" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblErrorAuthrazion" runat="server" ForeColor="Red"></asp:Label>
                            </div>
                        </div>

                    </div>

                    <div class="modal-footer">
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnPopupOK" CssClass="btn btn-sm btn-info" runat="server" Text="Submit" OnClick="btnPopupOK_Click" />
                                <asp:Button ID="btnPopupCancel" CssClass="btn btn-sm btn-secondary" runat="server" data-dismiss="modal" Text="Cancel" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
