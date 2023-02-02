<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="PlayerDashBoard.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerDashBoard" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="UserControls/uc_PlayerDashBoardDetails.ascx" TagName="UcPlayerDashBoardDetails" TagPrefix="ucp" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>


<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/webapp-playerDashboard.css" type="text/css" />
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <script src="Scripts/webapp-playerDashboard.js" type="text/javascript"></script>
    <script type="text/javascript">
        //Hide Progress Bar

        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function StopProgressBar() {
            document.getElementById('dvProgressBar').style.display = "none";
        }
        //Set visibility of progress bar to Block
        function StartProgressBar() {
            document.getElementById('dvProgressBar').style.display = "block";
        }
        function openKioskManager() {
            if ("<%=Browser%>" == "iexplore") {
                var win = window.open("<%=KioskURL%>", '_blank');
                win.focus();
            }
            else {
                if ("<%=Browser%>" == "") {
                    showModelPopup('Alert', '', 'warn', 'Access denied for logged in user');
                }
                else {
                    try {
                        var shell = new window.ActiveXObject("WScript.Shell");
                        shell.run("<%=Browser%> <%=KioskURL%>");
                    }
                    catch (e) {
                        if (e.name === "TypeError" || e.name === "Error") {
                            showModelPopup('Alert', '', 'warn', 'ActiveX control is disabled. Please contact your IT Administrator to add  OasisLoyalty Web App Website as a Trusted Site under Internet Options\\Security Settings.');
                        }
                    }
                }

            }
        }
        function showLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("btnPopupSubmit").style.display = "none";
        }
        function ShowSpinner() {
            var spinner = document.getElementById("auth-page-spinner");
            spinner.style.display = "block";
        }
    </script>
    <style type="text/css">
        #dvProgressBar {
            position: absolute;
            top: 40%;
            left: 30%;
            width: 127px;
            height: auto;
            z-index: 500;
            display: none;
        }

        textarea {
            resize: none !important;
        }
         .modal-content[style*="width:700px;"] {
            width:900px !important;            
        }   
    </style>

</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <asp:LinkButton ID="lnkCompsPopulate" Style="display: none;" OnClick="lnkCompsPopulate_Click" runat="server"></asp:LinkButton>
    <asp:LinkButton ID="lnkPlPopulate" CssClass="Display1" runat="server" OnClick="lnkPlPopulate_Click"></asp:LinkButton>

    <div id="divContent" runat="server">
        <ucp:UcPlayerDashBoardDetails ID="UcPlayerDashBoardDetails" runat="server" />
    </div>
    <div>
        <asp:UpdatePanel ID="updPlayerDashboard" runat="server">
            <ContentTemplate>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>

    <div id="dvProgress">
        <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" alt="" />
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <div id="progressBar">
        <table style="width: 100%; margin-top: 45%">
            <tr>
                <td id="progressText"></td>
            </tr>
        </table>
    </div>
    <div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="main-contentcc" style="height: 809px; display: none;">
                    <table cellpadding="0" cellspacing="0" border="0" width="100%" height="100%" style="background-color: #ffffff;">
                        <tr>
                            <td valign="top" width="100%" height="80%">
                                <table width="100%" style="height: 100%">
                                    <tr>
                                        <td>
                                            <div id="dvPlayer" class="btn GoLeft M2" onclick="LoadTabPage(1,'ctl00_ContentPlaceHolder1_dvPlayer');" runat="server">
                                                Player Info
                                            </div>
                                            <div id="dvTrips" class="btn GoLeft M2" onclick="LoadTabPage(3,'ctl00_ContentPlaceHolder1_dvTrips');" runat="server">
                                                Trips
                                            </div>
                                            <div id="dvTierHistory" class="btn GoLeft M2" onclick="LoadTabPage(4,'ctl00_ContentPlaceHolder1_dvTierHistory');" runat="server">
                                                Tier
                                            History
                                            </div>
                                            <div id="dvTierPtEarn" class="btn GoLeft M2" onclick="LoadTabPage(5,'ctl00_ContentPlaceHolder1_dvTierPtEarn');" runat="server">
                                                <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %>
                                            Earnings
                                            </div>
                                            <div id="dvOffers" class="btn GoLeft M2" onclick="LoadTabPage(9,'ctl00_ContentPlaceHolder1_dvOffers');" runat="server">
                                                Offers
                                            </div>
                                            <div id="dvCompEarn" class="btn GoLeft M2" onclick="LoadTabPage(7,'ctl00_ContentPlaceHolder1_dvCompEarn');" runat="server">
                                                <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps %>
                                            Earnings
                                            </div>
                                            <div id="dvRunningBalance" class="btn GoLeft M2" onclick="LoadTabPage(11,'ctl00_ContentPlaceHolder1_dvRunningBalance');" runat="server">
                                                Running Balances
                                            </div>
                                            <div id="dvPromotion" class="btn GoLeft M2" onclick="LoadTabPage(8,'ctl00_ContentPlaceHolder1_dvPromotion');" runat="server">
                                                Promotions
                                            </div>
                                            <div id="dvPendingEarnings" class="btn GoLeft M2" onclick="LoadTabPage(12,'ctl00_ContentPlaceHolder1_dvPendingEarnings');" runat="server">
                                                Pending Earnings
                                            </div>
                                            <div id="dvGift" visible="false" class="btn GoLeft M2" onclick="LoadTabPage(13,'ctl00_ContentPlaceHolder1_dvGift');" runat="server">
                                                <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameGift%>
                                            Earnings
                                            </div>
                                            <div id="dvManagePlayerContactInfo" visible="false" class="btn GoLeft M2" onclick="LoadTabPage(14,'ctl00_ContentPlaceHolder1_dvManagePlayerContactInfo');" runat="server">
                                                Manage Player Contact Information
                                            </div>
                                            <div id="divBucketAward" class="btn GoLeft M2" onclick="LoadTabPage(15,'ctl00_ContentPlaceHolder1_divBucketAward');" runat="server">
                                                Awards
                                            </div>
                                            <div id="divOverflowEarning" class="btn GoLeft M2" onclick="LoadTabPage(16,'ctl00_ContentPlaceHolder1_divOverflowEarning');" runat="server">
                                                Overflow Earnings
                                            </div>
                                            <div id="divContactInformation" class="btn GoLeft M2" onclick="LoadTabPage(17,'ctl00_ContentPlaceHolder1_divContactInformation');" runat="server">
                                                Contact Information
                                            </div>
                                            <div id="dvDiscretionaryComps" class="btn GoLeft M2" onclick="LoadTabPage(18,'ctl00_ContentPlaceHolder1_dvDiscretionaryComps');" runat="server">
                                                Discretionary Comps
                                            </div>
                                            <div id="dvEventBlock" class="btn GoLeft M2" onclick="LoadTabPage(19,'ctl00_ContentPlaceHolder1_dvEventBlock');" runat="server">
                                                Event Block
                                            </div>
                                            <div id="dvPlayPlus" class="btn GoLeft M2" onclick="LoadTabPage(20,'ctl00_ContentPlaceHolder1_dvPlayPlus');" runat="server">
                                                Play+
                                            </div>
                                            <div id="dvDiscounts" class="btn GoLeft M2" onclick="LoadTabPage(21,'ctl00_ContentPlaceHolder1_dvDiscounts');" runat="server">
                                                Discounts
                                            </div>
                                            <div id="dvHALoPayPlus" class="btn GoLeft M2" onclick="LoadTabPage(22,'ctl00_ContentPlaceHolder1_dvHALoPayPlus');" runat="server">
                                                Loyalty Pay+
                                            </div>                                            
                                            <div id="divKioskPromotions" class="btn GoLeft M2" onclick="openKioskManager();" runat="server">
                                                Kiosk Promotions                                            
                                            </div>
                                            <div id="dvPBTDownload" class="btn GoLeft M2" onclick="LoadTabPage(24,'ctl00_ContentPlaceHolder1_dvPBTDownload');"
                                                runat="server">
                                                <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameBucket%> Transactions
                                            </div>
                                            <div id="dvCustomContent1" style="word-break: break-all" class="btn GoLeft M2" onclick="LoadTabPage(25,'ctl00_ContentPlaceHolder1_dvCustomContent1');" runat="server">
                                                <%--  Custom Content1--%>
                                            </div>
                                            <div id="dvCustomContent2" style="word-break: break-all" class="btn GoLeft M2" onclick="LoadTabPage(26,'ctl00_ContentPlaceHolder1_dvCustomContent2');" runat="server">
                                                <%-- Custom Content2--%>
                                            </div>
                                            <div id="dvCustomContent3" style="word-break: break-all" class="btn GoLeft M2" onclick="LoadTabPage(27,'ctl00_ContentPlaceHolder1_dvCustomContent3');" runat="server">
                                                <%-- Custom Content3--%>
                                            </div>
                                            <div id="dvCustomContent4" style="word-break: break-all" class="btn GoLeft M2" onclick="LoadTabPage(28,'ctl00_ContentPlaceHolder1_dvCustomContent4');" runat="server">
                                                <%--  Custom Content4--%>
                                            </div>
                                            <div id="dvCustomContent5" style="word-break: break-all" class="btn GoLeft M2" onclick="LoadTabPage(29,'ctl00_ContentPlaceHolder1_dvCustomContent5');" runat="server">
                                                <%-- Custom Content5--%>
                                            </div>
                                            <div id="dvCustomContent6" style="word-break: break-all" class="btn GoLeft M2" onclick="LoadTabPage(30,'ctl00_ContentPlaceHolder1_dvCustomContent6');" runat="server">
                                                <%--  Custom Content6--%>
                                            </div>
                                             <div id="dvPlayerEarnings" class="btn GoLeft M2" onclick="LoadTabPage(32,'ctl00_ContentPlaceHolder1_dvPlayerEarnings');" runat="server">
                                                Earnings
                                            </div>
                                           <div id="dvProfitability" class="btn GoLeft M2" onclick="LoadTabPage(33,'ctl00_ContentPlaceHolder1_dvProfitability');"  runat="server">
                                                Profitability
                                           </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" style="height: 98%; padding-top: 5px;">
                                            <iframe id="ifrContent" scrolling="no" runat="server" frameborder="0" style="height: 100%; width: 100%; border: 0"></iframe>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <div id="mask1">
    </div>
    <a id="IdRedeemOfferPopup" class="displayNone" onclick="LaunchRedeemOffer();"></a>
    <a id="IdTierPointpopup" class="displayNone" onclick="LaounchTierDetails();"></a>
    <a id="IdPointpopup" class="displayNone" onclick="LaounchPointDetails();"></a>
    <a id="IdCashbackpopup" class="displayNone" onclick="LaounchCashbackDetails();"></a>
    <a id="IdCompPopUp" class="displayNone" onclick="LaunchCompDetails();"></a>
    <a id="IdIssueComp" class="displayNone" onclick="LaounchTIssueComp();"></a>
    <a id="IdGiftpopup" class="displayNone" onclick="LaunchGiftDetails();"></a>
    <a id="IdCardPrint" class="displayNone" onclick="LaounchCardPrint();"></a>
    <asp:LinkButton runat="server" ID="lnkEditEnroll" CssClass="displayNone" OnClick="lnkEditEnroll_Click"></asp:LinkButton>
    <a id="IdOverflowpopup" class="displayNone" onclick="LaounchOverflowDetails();"></a>
    <a id="IdPromoAwardpopup" class="displayNone" onclick="LaunchPromoAwardDetails();"></a>
    <%-- <a id="IdPromoAwardpopup" cssclass="displayNone" onclick="LaunchPBTAwardDetails();"></a>--%>
    <a id="IdAchiever" class="displayNone" onclick="LaounchAchiever();"></a>
    <a id="IdDapInfo" class="displayNone" onclick="LaounchDisAccossiatedPerson();"></a>
    <a id="IdOldDapInfo" class="displayNone" onclick="LaunchOldDisAccossiatedPopUp();"></a>
    <a id="IdOldPropertyDapInfo" class="displayNone" onclick="LaunchPropertyDisAccossiatedPerson();"></a>
    <a id="IdPropertyDapInfo" class="displayNone" onclick="LaunchPropertyDisAccossiatedPerson();"></a>
    <a id="IdMergeSurvivor" class="displayNone" onclick="LaunchMergeSurvivorPerson();"></a>
    <a id="IdCommentInfo" class="displayNone" onclick="LaunchCommentDetails();"></a>
    <a id="IdHostsInfo" class="displayNone" onclick="LaunchHostsDetails();"></a>
    <a id="IdInterests" class="displayNone" onclick="LaunchInterestsWindow();"></a>
    <a id="IdBadpopup" class="displayNone" onclick="LaunchBadProfileWindow();"></a>
    <a id="IdDonotContactpopup" class="displayNone" onclick="LaunchDonotContactWindow();"></a>
    <a id="IdDeceasedPlayerpopup" class="displayNone" onclick="LaunchDeceasedPlayerWindow();"></a>
    <a id="TransportationGroupPopup" class="displayNone" onclick="LaunchTransportationGroupWindow();"></a>
    <a id="SAPreferredPopup" class="displayNone" onclick="LaunchSAFlagWindow();"></a>
    <a id="RefreshOffers" style="display: none;" onclick="dvRefreshOffers();"></a>
    <asp:LinkButton runat="server" ID="btnMergeSurvivor" class="displayNone" OnClick="btnMergeSurvivor_Click"></asp:LinkButton>
    <a id="IdAdjustTierpoints" class="displayNone" onclick="Authentication();"></a>
    <a id="IdPlayerDetails" class="displayNone" onclick="PopulatePlayerDetails();"></a>
    <a id="AdjustPlayer" class="displayNone" onclick="Authentication();"></a>
    <a id="IdCompsDetails" style="display: none;" onclick="PopulateCompsDetails();"></a>
    <a id="IdStopTimer" style="display: none;" onclick="dvProgressHide();"></a>
    <a id="IdPatronDetails" style="display: none;" onclick="LaunchPatronDetails();"></a>
    <a id="IDPlayPlusPopup" class="displayNone" onclick="LaunchPlayPlusInformation();"></a>
    <a id="IDCreditPopup" class="displayNone" onclick="LaunchCreditInformation();"></a>
    <a id="IDLimitedPopup" class="displayNone" onclick="LaunchLimitedInformation();"></a>
    <a id="IdViewAvailableDiscountDetails" class="displayNone" onclick="LaunchAvailableDiscountDetails();"></a>
    <a id="IdViewDiscountHistoryDetails" class="displayNone" onclick="LaunchDiscountHistoryDetails();"></a>
    <a id="IdViewActiveEvent" style="display: none;" onclick="LaunchViewActiveEventSchedule();"></a>
    <a id="IdExclusionInfo" class="displayNone" onclick="LaunchExclusionDetails();"></a>
    <a id="IdLinkEncoreAccount" class="displayNone" onclick="LaunchLinkEncoreAccount();"></a>
    <a id="IdUnlockPin" class="displayNone" onclick="LaunchResetPin();"></a>
    <input type="hidden" name="hdnIssueCompId" value="" />
    <input type="hidden" id="hdnTierDetailId" name="hdnTierDetailId" value="0" />
    <input type="hidden" id="hdnIsAdjusted" name="hdnIsAdjusted" value="0" />
    <input type="hidden" id="hdnPBTId" name="hdnPBTId" value="0" />
    <input type="hidden" id="hdnPromoTransactionType" name="hdnPromoTransactionType" value="0" />
    <asp:HiddenField ID="hidkey" Value="" runat="server" />
    <asp:HiddenField ID="hidplayer" Value="" runat="server" />
    <asp:HiddenField ID="hidStndCardPrint" Value="" runat="server" />
    <asp:HiddenField ID="hidPlayerName" Value="" runat="server" />
    <asp:HiddenField ID="hidTierExpiration" Value="" runat="server" />
    <asp:HiddenField ID="hidCanPrint" Value="" runat="server" />
    <asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
    <asp:HiddenField ID="hdnTabName" Value="0" runat="server" />
    <asp:HiddenField ID="hdnCommentHeader" Value="0" runat="server" />
    <asp:HiddenField runat="server" ID="hdnHostDetailHeader" Value="0" />
    <asp:HiddenField runat="server" ID="hdnPlayerID" Value="1" />
    <asp:HiddenField runat="server" ID="hdnPlayerNameUniversal" />
    <asp:HiddenField ID="hdnOverrideTypeID" Value="0" runat="server" />
    <asp:HiddenField ID="hdnTierDisplayName" Value="" runat="server" />
    <asp:HiddenField ID="hidUserName" Value="" runat="server" />
    <asp:HiddenField ID="hidUserDefaultProp" Value="" runat="server" />
    <div id="divAuthorize" class="bootstrap-iso">
        <div id="dvProgressBar" style="display: none">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" alt="" />
                        </td>
                    </tr>
                </table>
            </center>
        </div>
        <div id="progress" style="display: none">
            <table style="width: 100%; margin-top: 45%">
                <tr>
                    <td id="progressData"></td>
                </tr>
            </table>
        </div>
    </div>

    

    <uc1:ucMessage ID="ucAlert" runat="server" />

    <script type="text/javascript">
        $(function () {

            //Initialize Select2 Elements
            $('.select2bs4').select2({
                theme: 'bootstrap4'
            })

            //Initialize Select2 Elements
            $('.select2').select2()
        });


        $('#txtBalanceSearch').keyup(function () {
            var index = 0;
            var searchTerm = $(this).val().toLowerCase();
            $('#tblBalanceSummary tr').each(function () {
                if (index > 0) {
                    $(this).css('display', '');
                    var bucketName = $.trim($(this)[0].children[1].innerText).toLowerCase();
                    if (bucketName.indexOf(searchTerm) < 0) {
                        $(this).css('display', 'none')
                    }
                    else {
                        $(this).css('display', '')
                    }
                }
                index++;
            });
        });

        function ShowAlertModalPopup(type, title, msg) {
            $("#dvSuccessCommonModalPopup .modal-title").html(title);
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            //loadTheoWinGraph();
        }

    </script>


</asp:Content>

<asp:Content runat="server" ID="scripts" ContentPlaceHolderID="cpScripts">
    <!--javascript resources-->

</asp:Content>
