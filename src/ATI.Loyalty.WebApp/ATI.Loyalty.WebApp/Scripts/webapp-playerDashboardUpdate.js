var pageName = null;
var OverRideType = {
    "Adjustplayertier": 2,
    "IssueComp": 4,
    "AdjustChoiceCredit": 5,
    "Linkplayer": 6,
    "Unlinkplayer": 7,
    "RedeemChoiceCredit": 8,
    "ResetTier": 9,
    "AdjustEntries": 10015,
    "AdjustGift": 20021,
    "PendingEarnings": 20024,
    "DeleteDAP": 10,
    "AddProperty86": 50053,
    "DeleteProperty86": 50054,
    "AddExclusion": 50056,
    "DeleteExclusion": 60056,
    "InactiveAccountAuthorization": 60002,
    "AdjustBucketBalance": 61000
};

function LoadTabPage(TabIndex, tabId) {
    document.getElementById('hdnTabOrder').value = TabIndex;
    document.getElementById('hdnTabName').value = tabId;
    document.getElementById('lnkTabPage').click();
}

function NewAuthentication(overridetypeid, showpassword, showreason, showcomment, requirepassword, requirereason, requirecomment) {
    parent.FramePopUp1.src = "about:blank";
    parent.FramePopUp3.src = "about:blank";
    parent.dialog1.style.display = 'None';
    parent.dialog3.style.display = 'None';
    parent.mask.style.display = 'None';
    launchWindow2('#divAuthorize');
    document.getElementById('ddlLinkReason').style.display = "none";
    document.getElementById('ddlUnLinkReason').style.display = "none";
    document.getElementById('ddlTierReason').style.display = "none";
    document.getElementById('ddlAdjustBalance').style.display = "none";
    document.getElementById('ddlAdjustChoiceCredit').style.display = "none";
    document.getElementById('ddlAdjustGift').style.display = "none";
    document.getElementById('ddlAdjustEntriesReason').style.display = "none";
    document.getElementById('ddlPendingEarningReason').style.display = "none";
    document.getElementById('ddlDeleteDAPReason').style.display = "none";
    document.getElementById('ddlPropertyDAPReason').style.display = "none";
    document.getElementById('ddlDeleteProperty86').style.display = "none";
    document.getElementById('ddlExclusionReason').style.display = "none";
    document.getElementById('ddlDeleteExclusionReason').style.display = "none";
    document.getElementById('pnlReason').style.display = showreason ? 'block' : 'none';
    document.getElementById('pnlPass').style.display = showpassword ? 'block' : 'none';
    document.getElementById('pnlComment').style.display = showcomment ? 'block' : 'none';
    document.getElementById('reqReason').style.display = requirereason ? 'block' : 'none';
    document.getElementById('reqPass').style.display = requirepassword ? 'block' : 'none';
    document.getElementById('reqComment').style.display = requirecomment ? 'block' : 'none';

    switch (overridetypeid) {
        case OverRideType.AdjustBucketBalance:
            document.getElementById('ddlAdjustBalance').style.display = "block";
            document.getElementById('ddlAdjustBalance').selectedIndex = 0;
            break;
        case OverRideType.AdjustChoiceCredit:
            document.getElementById('ddlAdjustChoiceCredit').style.display = "block";
            document.getElementById('ddlAdjustChoiceCredit').selectedIndex = 0;
            break;
        case OverRideType.AdjustGift:
            document.getElementById('ddlAdjustGift').style.display = "block";
            document.getElementById('ddlAdjustGift').selectedIndex = 0;
            break;
        case OverRideType.Adjustplayertier:
            document.getElementById('ddlTierReason').style.display = "block";
            document.getElementById('ddlTierReason').selectedIndex = 0;
            break;
        case OverRideType.Linkplayer:
            document.getElementById('ddlLinkReason').style.display = "block";
            document.getElementById('ddlLinkReason').selectedIndex = 0;
            break;
        case OverRideType.Unlinkplayer:
            document.getElementById('ddlUnLinkReason').style.display = "block";
            document.getElementById('ddlUnLinkReason').selectedIndex = 0;
            break;
        case OverRideType.AdjustEntries:
            document.getElementById('ddlAdjustEntriesReason').style.display = "block";
            document.getElementById('ddlAdjustEntriesReason').selectedIndex = 0;
            break;
        case OverRideType.PendingEarnings:
            document.getElementById('ddlPendingEarningReason').style.display = "block";
            document.getElementById('ddlPendingEarningReason').selectedIndex = 0;
            break;
        case OverRideType.AddProperty86:
            document.getElementById('ddlPropertyDAPReason').style.display = "block";
            document.getElementById('ddlPropertyDAPReason').selectedIndex = 0;
            break;
        case OverRideType.DeleteProperty86:
            document.getElementById('ddlDeleteProperty86').style.display = "block";
            document.getElementById('ddlDeleteProperty86').selectedIndex = 0;
            break;
        case OverRideType.DeleteDAP:
            document.getElementById('ddlDeleteDAPReason').style.display = "block";
            document.getElementById('ddlDeleteDAPReason').selectedIndex = 0;
            break;
        case OverRideType.AddExclusion:
            document.getElementById('ddlExclusionReason').style.display = "block";
            document.getElementById('ddlExclusionReason').selectedIndex = 0;
            break;
        case OverRideType.DeleteExclusion:
            document.getElementById('ddlDeleteExclusionReason').style.display = "block";
            document.getElementById('ddlDeleteExclusionReason').selectedIndex = 0;
            break;
        default:
            document.getElementById('pnlReason').style.display = 'none';
            break;
    }
    document.getElementById('hdnOverrideTypeID').value = overridetypeid;
}

function PopulateCompsDetails() {
    document.getElementById('lnkCompsPopulate').click();
}

function PopulatePlayerDetails() {
    document.getElementById('lnkPlPopulate').click();
}

function dvRefreshOffers() {
    document.getElementById('dvOffers').click();
}

function dvRefreshOverflowEarning() {
    document.getElementById('divOverflowEarning').click();
}

function LaounchTierDetails() {
    launchWindow('#dialog1', 'DashBoardTierPointRatings_Popup.aspx?Child=0&TierDetailId=' + document.getElementById('hdnTierDetailId').value, document.getElementById('hdnTierDisplayName').value + ' Ratings', '001');
}

function LaunchGiftDetails() {
    launchWindow('#dialog1', 'DashboardGiftRatings_popup.aspx?Child=0&TierDetailId=' + document.getElementById('hdnTierDetailId').value + '&IsAdjusted=' + document.getElementById('hdnIsAdjusted').value, 'Inventory Cash Ratings', '001');
}

function LaounchCashbackDetails() {
    launchWindow('#dialog1', 'DashBoardCashbackRatings_Popup.aspx?Child=0&TierDetailId=' + document.getElementById('hdnTierDetailId').value, 'Point Earnings', '001');
}

function LaounchPointDetails() {
    launchWindow('#dialog1', 'DashBoardPointRatings_Popup.aspx?Child=0&TierDetailId=' + document.getElementById('hdnTierDetailId').value, document.getElementById('hdnTierDisplayName').value + ' Ratings', '001');
}

function LaounchTIssueComp() {
    launchWindow('#dialog1', 'IssueComp.aspx?Child=0', 'ISSUE COMP', 1);
}
function LaunchLinkEncoreAccount() {   
    launchWindow('#dialog1', 'LinkEncoreAccount_Popup.aspx?Child=0', 'Link Encore Account', 1);
}
function LaounchCardPrint() {
    launchWindow('#dialog1', 'SelectPrintCardNumber_Popup.aspx?Child=0', 'CARD PRINT', 1);
}

function LaunchResetPin() {
    launchWindow('#dialog1', 'PinEntry_Popup.aspx?Child=0', 'RESET PIN', 1);
}

function LaounchAchiever() {
    launchWindow('#dialog1', 'DashBoardAchiever_Popup.aspx?Child=0', 'VIEW AVAILABLE ACHIEVERS', 1);
}

function LaounchDisAccossiatedPerson() {
    launchWindow1('#dialog3', 'ViewExclusions_Popup.aspx?Child=0', 'Exclusions', 1);
}

function LaunchOldDisAccossiatedPopUp() {
    launchWindow1('#dialog3', 'ViewUniversalDisassosciatedPersons_Popup.aspx?Child=0', 'Disassociated Person Information', 1);
}

function LaunchPropertyDisAccossiatedPerson() {
    launchWindow1('#dialog3', 'ViewPropertyDisassosciatedPersons_Popup.aspx?Child=0', 'Property Disassociated Person Information', 1);
}

function LaunchPropertyDisAccossiatedPerson() {
    launchWindow('#dialog1', 'ViewPropertyDisassosciatedPersons_Popup.aspx?Child=0', 'Property Disassociated Person Information', 1);
}

function LaunchMergeSurvivorPerson() {
    document.getElementById('btnMergeSurvivor').click();
}

function LaunchCommentDetails() {
    launchWindow1('#dialog3', 'ViewComment_Popup.aspx?Child=0', document.getElementById('hdnCommentHeader').value, 1);
}

function LaunchHostsDetails() {
    launchHostDialog('#dialogHosts', 'HostIndicator_Popup.aspx?Child=0', document.getElementById('hdnHostDetailHeader').value, document.getElementById('hdnPlayerID').value);
}

function LaunchInterestsWindow() {
    launchWindow1('#dialog3', 'ManagePlayerInterests_Popup.aspx?Child=0', 'Manage Player Interests', 1);
}

function LaunchBadProfileWindow() {
    launchWindow('#dialog1', 'BadProfile_PopUp.aspx?Child=0', 'Bad Profile', 1);
}

function LaunchDonotContactWindow() {
    launchWindow('#dialog1', 'BadProfile_PopUp.aspx?Child=1', 'Do Not Contact', 1);
}

function LaunchDeceasedPlayerWindow() {
    launchWindow('#dialog1', 'BadProfile_PopUp.aspx?Child=2', 'Deceased/Inactive Player', 1);
}

function LaunchSAFlagWindow() {
    launchWindow('#dialog1', 'SecondaryInformationPopup.aspx?Child=0', 'SEASONAL ADDRESS INFORMATION', 1);
}

function LaunchTransportationGroupWindow() {
    launchWindow('#dialog1', 'TransportationGroupPopup.aspx?Child=0', 'TRANSPORTATION GROUP', document.getElementById('hdnPlayerID').value);
}

function LaunchCompDetails() {
    launchWindow('#dialog1', 'DashBoardCompRating_Popup.aspx?Child=0&TierDetailId=' + document.getElementById('hdnTierDetailId').value, document.getElementById('hdnTierDisplayName').value + ' Ratings', '001');
}

function LaunchUpdatePendingEarnings(BucketTypeId, ID) {
    launchWindow('#dialog1', 'DashBoardUpdatePendingEarnings_pupup.aspx?BucketTypeId=' + BucketTypeId + '&ID=' + ID, 'Update Pending Earning Status', 1);
}

function RefreshPendingEarningPage() {
    document.getElementById('ifrContent').contentWindow.location.reload(true);
}

function LaunchPlayPlusInformation() {
    launchWindow('#dialog1', 'PlayPlus_Popup.aspx?Child=0', 'PayPlus', 1);
}

function LaunchCreditInformation() {
    launchWindow('#dialog1', 'crFlagPopUp.aspx?Child=0', 'Credit', 1);
}

function LaunchLimitedInformation() {
    launchWindow('#dialog1', 'LtFlagPopUp.aspx?Child=0', 'Limited', 1);
}

function LaunchExclusionDetails() {
    launchWindow1('#dialog3', 'ViewExclusions_Popup.aspx?Child=0', 'Exclusions', 1);
}
function LaunchAvailableDiscountDetails() {
    launchWindow('#dialog1', 'ViewAvailableDiscountDetail.aspx?Child=0', 'Discount Details', 1);
    $("#dialog1").removeClass("windowDiscountHistoryUI");
    $("#dialog1").addClass("windowDiscountAvailableUI");
    $(".popup-content-page").addClass("popup-content-page-discount");
}

function LaunchDiscountHistoryDetails() {
    launchWindow('#dialog1', 'ViewDiscountHistoryDetail.aspx?Child=0', 'Discount History', 1);
    $("#dialog1").removeClass("windowDiscountAvailableUI");
    $("#dialog1").addClass("windowDiscountHistoryUI");
    $(".popup-content-page").addClass("popup-content-page-discount");

}

function Cancel() {
    parent.FramePopUp1.src = "about:blank";
    parent.FramePopUp3.src = "about:blank";
    divAuthorize.style.display = 'None';
    parent.mask.style.display = 'None';
}

function LaunchRedeemOffer() {
    launchWindow('#dialog1', 'RedeemOffer.aspx?Child=0', 'Redeem Offer', '001');
}

function LaunchPatronDetails() {

    $("#dialog1").css("width", "50%");
    var header = document.getElementById('hdnPlayerNameUniversal').value;
    launchWindow('#dialog1', 'ViewPatronDetails.aspx?Child=0', header, '001');
}


function LaunchViewActiveEventSchedule() {
    $("#dialog1").css("width", "50%");
    var header = document.getElementById('hdnPlayerNameUniversal').value;
    launchWindow('#dialog1', 'ViewPatronDetails.aspx?EventId=0', header, '001');
}

var numplus = '0123456789-.';
function Checknumplus(control) {
    for (var i = 0; i < control.value.length; i++) {
        temp = control.value.substring(i, i + 1);
        if (numplus.indexOf(temp) == -1) {
            return 1;
        }
    }
}

function checkDotNegative(pstrString, symbol) {
    var intLoop = 0;
    var i;
    i = 0;
    for (intLoop = 0; intLoop < pstrString.length; intLoop = intLoop + 1) {
        if (pstrString.charAt(intLoop) == symbol)

            i = i + 1;
    }
    return i;
}

function launchWindow2(id) {

    //Get the screen height and width
    var maskHeight = $(document).height();
    var maskWidth = $(window).width();

    //Set heigth and width to mask to fill up the whole screen
    $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

    //transition effect		
    $('#mask').fadeIn(1000);
    $('#mask').fadeTo("slow", 0.8);

    //Get the window height and width
    var winH = $(window).height();
    var winW = $(window).width();

    //Set the popup window to center
    $(id).css('top', (winH + 150) / 2 - $(id).height());
    $(id).css('left', winW / 2 - $(id).width() / 2);

    //transition effect
    $(id).fadeIn(2000);
}

function launchWindow3(id) {

    //Get the screen height and width
    var maskHeight = $(document).height();
    var maskWidth = $(window).width();

    //Set heigth and width to mask to fill up the whole screen
    $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

    //transition effect		
    $('#mask').fadeIn(1000);
    $('#mask').fadeTo("slow", 0.8);

    //Get the window height and width
    var winH = $(window).height();
    var winW = $(window).width();

    //Set the popup window to center
    $(id).css('top', winH / 2 - $(id).height());
    $(id).css('left', winW / 2 - $(id).width() / 2);

    //transition effect
    $(id).fadeIn(2000);
}

function launchintWindow1(id, url, headerName, PlayerId) {

    if (itr == 0) {
        PlayerId1 = PlayerId;
        id1 = id;
        url1 = url;
        headerName1 = headerName;
        if (PlayerId != 0) {
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            document.getElementById('ctl00_IframeInterests').src = "";
            document.getElementById('ctl00_IframeInterests').src = url + '&PlayerId=' + PlayerId;
            document.getElementById("popupHeaderInterests").innerHTML = "<span id='hd'>" + headerName + "</span><a id='close' title='Close' tabindex='' class='close-link'>Close</a>";

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH + 180) / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
            itr = 0;
        }

        if (itr != 0 && !$("#ctl00_IframeInterests").is(":visible")) {
            //e.preventDefault();
            $('#mask').hide();
            $('.window3').hide();
        }

        $('.window3 #close').click(function () {
            $('#mask').hide();
            $('.window3').hide();
            $('IframeInterests').attr("src", '');
        });

        $('.window3 #button').click(function () {
            $('#mask').hide();
            $('.window3').hide();
        });
    }
}

function doTimerDash() {
    document.getElementById('dvProgress').style.display = "block";
    var remainderTimer;
    clearTimeout(remainderTimer);
    remainderTimer = setTimeout("EnrollClick()", 5000);
}

function doTimerPlayer() {
    document.getElementById('dvProgress').style.display = "block";
    var remainderTimer;
    clearTimeout(remainderTimer);
    remainderTimer = setTimeout("PlayerAdjustClick()", 2000);
}

function dvProgressHide() {
    document.getElementById('dvProgress').style.display = "none";
}

function ChangeColor(tabId) {
    var tabEl = (document.getElementById(tabId) || document.getElementById(tabId.replace('ctl00_ContentPlaceHolder1_', '')));
    if (tabEl) {
        tabEl.className += ' ' + 'bg-color';
    }
}

function doTimerSync() {
    document.getElementById('dvProgress').style.display = "block";
}

function CallHotelReservation() {
    window.location.href = 'HotelReservationHistory.aspx';
}

function CallCorporateReward() {
    window.location.href = 'EditCorporateReward_Popup.aspx?Child=0';
}

function RedirectToLogin() {
    window.location.href = 'login.aspx';
}

function getQueryStringValue(key) {
    return unescape(window.location.search.replace(new RegExp("^(?:.*[&\\?]" + escape(key).replace(/[\.\+\*]/g, "\\$&") + "(?:\\=([^&]*))?)?.*$", "i"), "$1"));
}

function RedirectToAddEditEnrollment() {
    var urltoredirect = "EnrollNewPlayer.aspx?Child=1000127&Mode=Edit";
    window.location.href = urltoredirect;
}

function printCompSlip(printTemplate) {
    ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + printTemplate + "] [C]");
}

function printAchieverPrizeSlip(printTemplate) {
    ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + printTemplate + "] [P]");
}

function printcard(printQty) {    
    if (document.getElementById('hidStndCardPrint').value == 'N')
        ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + document.getElementById('hidplayer').value + "$" + document.getElementById('hidPlayerName').value + "$" + document.getElementById('hidTierExpiration').value + "$" + document.getElementById('hidCanPrint').value +"] [B] [" + printQty + "]");
    else {        
        ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + document.getElementById('hidplayer').value + "] [] [" + printQty + "] [" + document.getElementById('hidUserName').value + "] [" + document.getElementById('hidUserDefaultProp').value + "]");
    }
}

function reissuecard(printQty) {
    ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + document.getElementById('hidplayer').value + "] [R] [" + printQty + "] [" + document.getElementById('hidUserName').value + "] [" + document.getElementById('hidUserDefaultProp').value + "]");
}

function printticket(printTemplate) {
    ATILoyaltyAssistInie("ATI.Loyalty.Assist:PRN[" + document.getElementById('hidkey').value + "] [" + printTemplate + "] [T]");
}

function ShowLoader() {
    var pb = document.getElementById("progressBar");
    document.getElementById("progressText").innerHTML = '<span style="color: white; font-size: 20px; font-weight: bold;">Please wait...</span>';
    pb.style.width = '750px';
    pb.style.height = '800px';
    pb.style.display = 'block';
}

function EditPlayer() {
    ShowLoader();
    document.getElementById('lnkEditEnroll').click();
}

function redirectToContcatInfo() {

    document.getElementById('divContactInformation').click();
}