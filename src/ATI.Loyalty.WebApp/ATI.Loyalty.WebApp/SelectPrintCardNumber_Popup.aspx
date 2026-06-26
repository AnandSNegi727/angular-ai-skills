<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SelectPrintCardNumber_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.SelectPrintCardNumber_Popup" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    
    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script  type="text/javascript" src="JS/utility.js"></script>   

    <style type="text/css">
        .Visibility {
            display: none;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function Cancel() {
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "none";
            parent.hideModalPopup('lgCommonModalPopup1');
        }
        function DisplayStatus(TimeExpired) {
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "block";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }

        function DisplayNoOfCards() {
            document.getElementById('dvselectNumber').style.display = "block";
            document.getElementById('tbstatus').style.display = "none";
        }

        function DisplayAjax() {
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "none";
            document.getElementById('dvAjax').style.display = "block";
        }

        function PrintMessage() {
            document.getElementById('dvPrintMessage').style.display = "block";
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "none";
            document.getElementById('dvAjax').style.display = "none";
        }

        function LogoutToMain() {
            Cancel();
            parent.RedirectToLogin();
        }

        function validateCardCount() {
            var maxCardValue = document.getElementById("<%= hdnMaxCardCount.ClientID %>").value;
            var activeCardCount = document.getElementById("<%= hdnActiveCardCount.ClientID %>").value;
            var isReIssue = document.getElementById("<%= hdnIsReIssue.ClientID %>").value;
            var printCardValue = document.getElementById("<%= txtNumberOfCard.ClientID %>").value;
            var lblError = document.getElementById("<%= lblMaxCardPrintException.ClientID %>");
            if (printCardValue == "" || parseInt(printCardValue) == 0) {
                lblError.innerHTML = (isReIssue == "True") ? "<%= Localize("NumberOfCardsReIssueValidation")%>" : "<%= Localize("NumberOfCardsPrintValidation")%>";
                document.getElementById("<%= btnPrint.ClientID %>").disabled = true;
            }
            else if (parseInt(maxCardValue) > 0 && printCardValue != "" && parseInt(printCardValue) > parseInt(maxCardValue)) {
                lblError.innerHTML = "<%= Localize("MaxCardValidation") %> " + maxCardValue;
                document.getElementById("<%= btnPrint.ClientID %>").disabled = true;
            }
            else if (isReIssue == "False" && parseInt(maxCardValue) > 0 && (parseInt(printCardValue) > (parseInt(maxCardValue) - parseInt(activeCardCount)))) {
                var remainingCount = parseInt(maxCardValue) - parseInt(activeCardCount);
                if (remainingCount == 0) {
                    lblError.innerHTML = "<%= Localize("PrintLimitReachedMessage") %>";
                }
                else {
                    lblError.innerHTML = "<%= Localize("SwitchToReissueButtonMessage") %> " + remainingCount;
                }
                document.getElementById("<%= btnPrint.ClientID %>").disabled = true;
            }
            else {
                lblError.innerHTML = "";
                document.getElementById("<%= btnPrint.ClientID %>").disabled = false;
            }
        }

        function ShowConfirmPopup() {
            if (isBackForwardNavigation()) {
                return;
            }

            $("#confirmPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function HideConfirmPopup() {
            $('#confirmPopup').modal('hide');
            closeModalPopup();
        }

        function isBackForwardNavigation() {
            if (!window.performance) {
                return false;
            }

            if (typeof window.performance.getEntriesByType === "function") {
                var navigationEntries = window.performance.getEntriesByType("navigation");
                if (navigationEntries.length > 0) {
                    return navigationEntries[0].type === "back_forward";
                }
            }

            return window.performance.navigation &&
                window.performance.navigation.type === window.performance.navigation.TYPE_BACK_FORWARD;
        }

        window.addEventListener("pageshow", function (event) {
            if (event.persisted || isBackForwardNavigation()) {
                $("#confirmPopup").modal("hide");
            }
        });

        function ReDirectToReIssue() {
           
           var isReIssueCardPermitted = document.getElementById("<%= hdnIsReIssueCardPermitted.ClientID %>").value;
           if(isReIssueCardPermitted == "False"){
             var lblError = document.getElementById("<%= lblMaxCardPrintException.ClientID %>");
             lblError.innerHTML = "<%= Localize("DoNotHaveReissuePermission") %>";
           }
           else{
               parent.showModelPopup("<%= Localize("ReissueCard") %>", 'SelectPrintCardNumber_Popup.aspx?Child=0&Action=ReissueCard', '', '', '', '265px')
           }
        }

        $(document).ready(function () {
            isNumber();
         });


    </script>


</head>
<body>
    <form id="form1" runat="server">
        <table width="100%" id="tbstatus" style="display: none">
            <tr style="height: 125px;">

                <td align="left"></td>
            </tr>
            <tr height="100px" valign="top">
                <td align="center">
                    <asp:Label ID="lblStatus" Font-Bold="true" runat="server"></asp:Label>
                </td>
            </tr>
            <tr style="height: 125px">
                <td></td>
            </tr>
            <tr>
                <td colspan="2" align="center" style="width: 550px;">
                    <asp:Button ID="btnStatusOk" runat="server" Text="Ok" CssClass="btn small GoRight" OnClick="btnStatusOk_Click" />
                </td>
            </tr>
        </table>
        <div id="dvselectNumber" >
            <div class="modal-body">
                <div class="row form-group m-1">
                    <div class="col col-md">
                        <asp:Image ID="imgTier" Height="159px" Width="234px" runat="server" AlternateText="Next" />
                    </div>
                    <div class="col col-md">
                        <div class="row ">
                            <div class="col mt-3">
                                <div id="divActiveCards" runat="server"><%= Localize("NumberOfActiveCards") %>: <asp:Label ID="lblActiveCards" runat="server" Font-Bold="true"></asp:Label></div>  
                                <div class="row row mt-1">
                                    <div class="col">
                                    <%= Localize("NumbersOfCardsToPrint") %>: <asp:TextBox ID="txtNumberOfCard" runat="server" CssClass="numeric" Width="35%"  Font-Bold="true" MaxLength="9" 
                                        Style="text-align: center; height: 22px;" onblur="return validateCardCount();"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row mt-1">
                                    <div class="col">
                                        <%= Localize("MaximumNumberOfCardsAllows") %>: <asp:Label ID="lblMaxNumberOfCard" runat="server" Font-Bold="true"></asp:Label>
                                        <asp:HiddenField ID="hdnMaxCardCount" runat="server"/> 
                                        <asp:HiddenField ID="hdnActiveCardCount" runat="server"/> 
                                        <asp:HiddenField ID="hdnIsReIssue" runat="server"/> 
                                        <asp:HiddenField ID="hdnIsReIssueCardPermitted" runat="server"/> 
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                 </div>
               
                <div class="row">
                    <div class="col col-md text-center" style="height:20px">
                        <asp:Label ID="lblMaxCardPrintException" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <div id="btnPopUp" class="popup-button">
                    <asp:Button ID="BtnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClientClick="Cancel();" />
                    <input type="button" value="<%$Resources:Global, ReIssue %>" id="btnReIssue" runat="server" class="btn btn-sm btn-info" onclick="ReDirectToReIssue();"/>
                    <asp:Button ID="btnPrint" runat="server" Text="<%$Resources:Global, Print %>" CssClass="btn btn-sm btn-info" OnClick="btnPrint_Click"/>
                    <asp:Literal ID="ltrPrinter" runat="server"></asp:Literal>
                </div>
            </div>
        </div>
        <%--  style="display:none;"--%>
        <div id="dvAjax" style="display: none;">
            <div class="modal-body">
                <div class="row form-group mt-4">
                    <div class="col col-md text-center">
                        <%= Localize("PrintingFinishesMessage") %>
                    </div>
                </div>
                <div class="row ">
                    <div class="col col-md text-center">
                        <asp:Button ID="ImageButton3" OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" />
                    </div>
                </div>
            </div>
            <%-- <div id="dvAjax" >--%>
        </div>

        <div id="dvPrintMessage" style="display: none;">
            <div class="modal-body">
                <div class="row form-group mt-4">
                    <div class="col col-md text-center">
                        <asp:Label Text="<%$ Resources:InsufficientPatronData %>" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
                <div class="row form-group">
                    <div class="col col-md text-center">
                        <asp:Button ID="btnCancelPrintMessage" OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" />
                    </div>
                </div>
            </div>
        </div>        

        <div id="confirmPopup" class="modal fade border-warning p-2" role="dialog">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header alert-warning">
                        <h4 class="modal-title font-weight-bold"><%= Globalize("ConfirmPopupHeader") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideConfirmPopup();">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                            <div class="modal-body">
                                <asp:Label ID="lblConfirmMsg" runat="server" Text="<%$Resources:DeactivatingOlderCardMessage %>"></asp:Label>
                            </div>
                            <div class="modal-footer justify-content-center">
                                <asp:Button ID="btnConfirmCancel" runat="server" CssClass="btn btn-secondary" Text="<%$Resources:Global, Cancel %>" OnClientClick="HideConfirmPopup()" />
                                <asp:Button ID="btnConfirmOk" runat="server" class="btn btn-warning h-auto" Text="<%$Resources:Global, Ok %>" OnClick="btnConfirmOk_Click"/>
                            </div>
                </div>
            </div>
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>
</body>
</html>
