<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="GroupBalanceRundown.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupBalanceRundown" %>

<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>

<%@ Register Src="~/UserControls/uc_EarningTransactionPopup.ascx" TagPrefix="uc2" TagName="uc_EarningTransactionPopup" %>

<%@ Register Src="~/UserControls/uc_AdjustmentTransactionPopup.ascx" TagPrefix="uc3" TagName="uc_AdjustmentTransactionPopup" %>

<%@ Register Src="~/UserControls/uc_RedemptionTransactionPopup.ascx" TagPrefix="uc4" TagName="uc_RedemptionTransactionPopup" %>
<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>

<asp:Content ID="GroupBalanceRundown" ContentPlaceHolderID="head" runat="server">
    <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />
    <script type="text/javascript">       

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
        function reloadGrpupTransactions() {
            window.location.reload();
        }

        function ShowCompModalPopup(popupType, title) {
            if (popupType == "redeem") {
                $("#redeemCompModalPopup .modal-title").html(title);
                $("#redeemCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == "void") {
                $("#voidCompModalPopup .modal-title").html(title);
                $("#voidCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == 'alert') {
                $('#voidCompModalPopup').modal('hide');
            }
        }
    function allowOnlyDecimal(object, e) {
            var regex = new RegExp("^[0-9\.]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            e.preventDefault();
            return false;
        }
    function ActualAmountToRedeem(e) {
            if ($("#lblActualIssueCompValue").length > 0 && $("#lblActualIssueCompValue").text().length > 0 && e.value.length > 0 && e.value != ".") {
                var numericCurrencySymbol = $.trim($("#hdnRedeemNumericCurrency").val());
                var numericDataPrecision = $.trim($("#hdnRedeemDataPrecision").val());
                var numericCoversionRate = $.trim($("#hdnRedeemCoversionRate").val());
                var amount = parseFloat(e.value) * parseFloat(numericCoversionRate);
                var param = "{'currency': '" + numericCurrencySymbol + "','amount': '" + amount + "','precision': '" + numericDataPrecision + "'}";
                try {
                    $.ajax({
                        type: "POST",
                        url: 'DashboardPlayerTransaction.aspx/GetFormattedAmount',
                        data: param,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.d != null) {
                                $('#lblActualAmountToRedeem').text(data.d);
                            }
                        }
                    });
                }
                catch (e) {
                }
            }
        }   
 function formatedRedeemAmount(object) {
            var curSymbol = $.trim($("#hdnRedeemCurSymbol").val());
            if (curSymbol != ""
                && object.value.indexOf(curSymbol) < 0) {
                object.value = curSymbol + object.value;
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("GROUPBALANCERUNDOWN")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <em class="fas fa-expand"></em>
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
                                                    <div class="col-12 col-md-12">
                                                        <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlGroup" runat="server">
                                                    <div class="card-body" style="min-height: 450px;">
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblUniversalPlayerId" runat="server" Text='<%$Resources:UNIVERSALID%>'></asp:Label>
                                                                <asp:TextBox ID="txtUniversalPlayerId" CssClass="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblTransactionType" runat="server" Text='<%$Resources:TRANSACTIONTYPE %>'></asp:Label>
                                                                <asp:DropDownList ID="ddlTransactionType" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3 mt-3 pt-1">
                                                                <asp:Button ID="btnSearch" runat="server" Text="<%$Resources:SEARCH %>" CssClass="btn btn-sm btn-info" OnClick="btnSearch_Click" />
                                                            </div>
                                                        </div>
                                                        <div class="row p-1">
                                                            <div class="col GoLeft">
                                                                <uc1:uc_CustomGridview ID="grid_GroupBalance" runat="server"
                                                                    ActionVisible="false"
                                                                    OnNegetiveClicking   ="grid_GroupBalance_NegetiveClicking"
                                                                    OnRowDataBound="grid_GroupBalance_RowDataBound"
                                                                    PositiveActionVisible="false"
                                                                    NegativeActionVisible="false" OnPositiveClicking ="grid_GroupBalance_RedeemClicking"
                                                                    OnPageIndexChanging="grid_GroupBalance_OnPageIndexChanging"
                                                                    EmptyDataText="<%$Resources:NOTRANSACTIONSFOUND %>"
                                                                    PageSize="10"
                                                                    CheckBoxVisible="false"
                                                                    OnlnkDownloadClick="grid_GroupBalance_lnkDownloadClick"
                                                                    ShowFooter="false"
                                                                    DownloadFileName="BalanceRundown.xls" />
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblGroupBucketView" runat="server" Text='<%$Resources:GROUPBUCKETVIEW %>'></asp:Label>
                                                                <asp:TextBox ID="txtGroupBucketView" CssClass="form-control form-control-sm" Enabled="false" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblAdjustmentAmount" runat="server" Text='<%$Resources:AMOUNT %>'></asp:Label>
                                                                <asp:TextBox ID="txtAdjustmentAmount" CssClass="form-control form-control-sm" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3 mt-3 pt-1">
                                                                <asp:Button ID="btnAdjustGroupBalance" runat="server" Text="<%$Resources:ADJUSTGROUPBALANCE %>" CssClass="btn btn-sm btn-info"
                                                                    OnClick="btnAdjustGroupBalance_Click" />
                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-12 col-md-12 mt-3 text-center">
                                                                <asp:Label ID="lblMessageGroup" ForeColor="Red" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <%--Modal for View Earning Details--%>
                        <uc2:uc_EarningTransactionPopup runat="server" ID="uc_EarningTransactionPopup" />

                        <%--Modal for View Detail button Non Comp--%>
                        <uc3:uc_AdjustmentTransactionPopup runat="server" ID="uc_AdjustmentTransactionPopup" />

                        <%--Modal for View Detail button Redemption--%>
                        <uc4:uc_RedemptionTransactionPopup runat="server" ID="uc_RedemptionTransactionPopup" />

                        <asp:HiddenField ID="hidID" runat="server" />
                        <asp:HiddenField ID="hdnScalingLength" runat="server" />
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
    <%-- Model for void comp --%>
    <div id="voidCompModalPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlVoidCompModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <asp:Panel ID="pnlVoidInfo" runat="server" Width="75%" Style="margin-left: 50px;">
                                    <table>
                                        <caption style="display:none">Hidden fields</caption>
                                        <tr style="display:none">
                                            <th>

                                            </th>
                                        </tr>
                                        <tr>
                                            <td>
                                                <input type="hidden" id="lblTransStatusType" runat="server" />
                                                <input type="hidden" id="hdnVoidTransactionId" runat="server" />
                                                <input type="hidden" id="hdnVoidCompValue" runat="server" />
                                                <input type="hidden" id="hdnNonComp" runat="server" />
                                                <input type="hidden" id="hdnUniversalPlayerId" runat="server" />
                                                <input type="hidden" id="hdnPropertyId" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCompDesc" runat="server"></asp:Label>
                                            </td>
                                        </tr>

                                    </table>
                                </asp:Panel>
                                <asp:Panel ID="pnlPopupValidation" runat="server" Width="100%" Style="margin-left: 50px; margin-top: 20px;" Visible="false">
                                    <table style="vertical-align: top; margin: 0 auto; width: 100%"
                                        border="0">
                                        <tr id="trPassword" runat="server" visible="false">
                                            <td style="vertical-align: top; min-height: 40px;">
                                                <%=Localize("LBL_PASSWORD_COLON") %>
                                            </td>
                                            <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="300px" TextMode="Password"></asp:TextBox>
                                                <asp:Label ID="PasswordRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                            </td>
                                        </tr>

                                        <tr id="trReason" runat="server" visible="false">
                                            <td style="vertical-align: top; min-height: 40px;">
                                                <%=Localize("REASON_COLON") %>
                                            </td>
                                            <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                <asp:DropDownList ID="ddlReason" runat="server" Width="300px" Height="28" DataTextField="Reason"
                                                    DataValueField="ID">
                                                </asp:DropDownList>
                                                <asp:Label ID="ReasonRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                            </td>
                                        </tr>

                                        <tr id="trComment" runat="server" visible="false">
                                            <td style="vertical-align: top;">
                                                <%=Localize("COMMENT_COLON") %>
                                            </td>
                                            <td style="vertical-align: top; padding-bottom: 15px;">
                                                <asp:TextBox ID="TxtAuthComment" runat="server" Width="300px" TextMode="MultiLine" Height="70px"></asp:TextBox>
                                                <asp:Label ID="CommentRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                            </td>
                                        </tr>

                                    </table>
                                </asp:Panel>
                            </div>
                            <div class="row pt-2" style="padding-left: 40px;">
                                <div class="col text-danger">
                                    <asp:Label ID="lblVoidError" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnVoidCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                            <asp:Button ID="btnVoidOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="BtnVoidOK_Click" UseSubmitBehavior="False" Text="<%$Resources:VOID %>" />
                            <button class="btn btn-success w-auto h-auto" id="authorizing" style="display: none;" disabled>
                                <span class="spinner-border spinner-border-sm"></span>
                                <%=Localize("VOID") %>
                            </button>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

                        <%-- Model for redeem comp --%>

                        <div id="redeemCompModalPopup" class="modal fade">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header  bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="pnlRedeemCompModalPopup" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row">
                                                <asp:Panel ID="redeemcomp" runat="server" Width="75%" Height="100%" Style="margin-left: 50px;">
                                                    <div>
                                                        <input type="hidden" id="hdnTransactionID" runat="server" />
                                                        <input type="hidden" id="hdnRedeemCompItem" runat="server" />
                                                        <input type="hidden" id="hdnGroupCompValue" runat="server" />
                                                        <input type="hidden" id="hdnTranPropertyId" runat="server" />
                                                        <input type="hidden" id="hdnSelectedUniversalPlayerId" runat="server" />
                                                        <asp:Label ID="lblRedeemCompItem" runat="server"></asp:Label>
                                                    </div>
                                                    <table class="grid width-auto" style="margin-top: 30px; width: 100%">
                                                        <tr>
                                                            <td style="width: 150px;">
                                                                <%=Localize("LBL_COST_TO_PLAYER") %>
                                                            </td>
                                                            <td>

                                                                <div class="input-group">
                                                                    <div class="input-group-prepend">
                                                                        <asp:Label ID="lblActualIssueCompValue" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                                    </div>
                                                                    <asp:TextBox ID="txtrCompValue" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" Enabled="false"></asp:TextBox>
                                                                </div>
                                                                <input type="hidden" id="hdnRedeemCurSymbol" runat="server" />
                                                                <input type="hidden" id="hdnRedeemDataPrecision" runat="server" />
                                                                <input type="hidden" id="hdnRedeemCompValue" runat="server" />
                                                                <input type="hidden" id="hdnRedeemNumericCurrency" runat="server" />
                                                                <input type="hidden" id="hdnRedeemCoversionRate" runat="server" />
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="width: 150px; padding-top: 20px;">
                                                                <%=Localize("LBL_AMOUNT_TO_REDEEM") %>
                                                            </td>
                                                            <td style="padding-top: 20px;">
                                                                <div class="input-group">
                                                                    <div class="input-group-prepend">
                                                                        <asp:Label ID="lblActualAmountToRedeem" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                                    </div>
                                                                    <asp:TextBox ID="txtAmounttoRedeem" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" MaxLength="10" onfocusout="return formatedRedeemAmount(this);"
                                                                        onpaste="return allowOnlyDecimal(this,event);" onkeypress="return allowOnlyDecimal(this,event);" onkeyup="return ValidateDeciamlScale(this);" onchange="return ActualAmountToRedeem(this);"></asp:TextBox>
                                                                </div>

                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <div align="left" style="padding-top: 5px">
                                                        <asp:Label ID="lblRedeemError" runat="server" ForeColor="Red">
                                                        </asp:Label>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                        <div class="modal-footer">
                                            <asp:Button ID="btnRedeemCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                                            <asp:Button ID="btnRedeemOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnRedeemOK_Click" Text="<%$Resources:LBL_REDEEM_OK %>" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

    <asp:UpdatePanel runat="server" ID="upAlertMessage">
        <ContentTemplate>
            <uc1:ucMessage ID="ucAlert" runat="server" OnProceed="ucAlertProceed_Click" />
        </ContentTemplate>
    </asp:UpdatePanel>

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
                                    <asp:Button ID="btnCancelMessage" Font-Size="Small" Width="100px" Height="40px" CssClass="btn btn-danger" runat="server" Text="Ok" />
                                </div>
                            </div>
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
