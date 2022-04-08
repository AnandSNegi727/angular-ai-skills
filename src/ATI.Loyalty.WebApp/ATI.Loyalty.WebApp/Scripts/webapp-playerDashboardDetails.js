function SetTimer() {
}

function iframeclick() {
    document.getElementById("theiframe").contentWindow.document.body.onclick = function () {
        if (this.innerText !== "No Activity") {
            return parent.showModelPopup(document.getElementById('hdnPieChartTitle').value, 'PlayerDashboardTheoWinZoomChart.aspx?1=1', '', '', 'lg', '365px');
        }
    }
}

function ShowLineGraphMessage() {
    if (document.getElementById('dvMsg') != null) {
        document.getElementById('dvMsg').style.display = 'block';
    }
}

function CallPopUp(Title) {
    switch (Title) {
        case 'ISSUECOMP':
            parent.IdIssueComp.click();
            break;
        case 'CARDPRINT':
            parent.IdCardPrint.click();
            break;
        case 'ACHIEVER':
            parent.IdAchiever.click();
            break;
        case 'DAPINFO':
            parent.IdDapInfo.click();
            break;
        case 'OLDDAPINFO':
            parent.IdOldDapInfo.click();
            break;
        case 'OLDPROPERTYDAPINFO':
            parent.IdOldPropertyDapInfo.click();
            break;
        case 'PROPERTYDAPINFO':
            parent.IdPropertyDapInfo.click();
            break;
        case 'MERGEINFO':
            parent.IdMergeSurvivor.click();
            break;
        case 'COMMENTINFO':
            parent.IdCommentInfo.click();
            break;
        case 'HOSTINFO':
            parent.IdHostsInfo.click();
            break;
        case 'HOTELRESERVATION':
            parent.CallHotelReservation();
            break;
        case 'PLAYERINTEREST':
            parent.IdInterests.click();
            break;
        case 'INTERESTS':
            parent.IdInterests.click();
            break
        case 'BADPLAYERPROFILE':
            parent.IdBadpopup.click();
            break
        case 'DONOTCONTACT':
            parent.IdDonotContactpopup.click();
            break
        case 'SAPREFERRED':
            parent.SAPreferredPopup.click();
            break
        case 'DECEASED':
            parent.IdDeceasedPlayerpopup.click();
            break
        case 'TRANSGROUP':
            parent.TransportationGroupPopup.click();
            break
        case 'PayPlus':
            parent.IDPlayPlusPopup.click();
            break
        case 'Credit':
            parent.IDCreditPopup.click();
            break
        case 'Limited':
            parent.IDLimitedPopup.click();
            break
        case 'CorporateRewards':
            parent.CallCorporateReward();
            break
        case 'Exclusions':
            parent.IdExclusionInfo();
            break
        case 'LINKENCOREACCOUNT':
            parent.IdLinkEncoreAccount.click();
            break
        case 'RESETPIN':
            parent.IdUnlockPin.click();
            break

    }
}

function StopParent() {
    parent.IdStopTimer.click();
}

function DateCheck() {
    var StartDate = document.getElementById('txtfrom')?.value;
    var EndDate = document.getElementById('txtTo')?.value;

    if (StartDate == '' || StartDate == '') {
        alert("Invalid dates. Please reselect.");
        return false;
    }

    var eDate = new Date(EndDate);
    var sDate = new Date(StartDate);
    if (StartDate != '' && StartDate != '' && sDate > eDate) {
        alert("Invalid dates. Please reselect.");
        return false;
    }
}

function RedirectParent() {
    parent.RedirectToAddEditEnrollment();
}

function LoadPopup_UrlTheo(headerName) {
    document.getElementById("popupheader3").innerHTML = headerName + "<a id='close' title='Close' tabindex='' class='close-link'>Close</a>";
}

function LoadPopup_Url(headerName) {
    document.getElementById("popupheader").innerHTML = headerName + "<a id='close' title='Close' tabindex='' class='close-link'>Close</a>";
}

function hidebutton(btnname) {
    if (navigator.appName != 'Microsoft Internet Explorer') {
        document.getElementById(btnname).style.display = 'none';
    }
}

function PopUpCancel() {
    document.getElementById("mask").style.display = "none";
    document.getElementById("dialog2").style.display = "none";
}

function setBG(gridId) {
    var id = "#" + gridId;
    var css = $('#btnDap').attr("class");
    if (css != null && css == "bgRow")
        $(id).addClass("norRow").removeClass("bgRow");
    else if (css != null && css == "norRow")
        $(id).addClass("bgRow").removeClass("norRow");
    setTimeout("setBG('" + gridId + "')", 500); //1000 is equal to one second and call function every one second.
}

function PlayerInfoVisibility(index) {
    switch (index) {
        case '0':
            document.getElementById('tbPlayerInfo').style.display = 'block';
            document.getElementById('tbClubInfo').style.display = 'none';
            document.getElementById('tbPlayerImages').style.display = 'none';
            break;
        case '1':
            document.getElementById('tbPlayerInfo').style.display = 'none';
            document.getElementById('tbClubInfo').style.display = 'none';
            document.getElementById('tbPlayerImages').style.display = 'none';
            break;
        case '2':
            document.getElementById('tbPlayerInfo').style.display = 'none';
            document.getElementById('tbClubInfo').style.display = 'block';
            document.getElementById('tbPlayerImages').style.display = 'none';
            break;
        case '3':
            document.getElementById('tbPlayerInfo').style.display = 'none';
            document.getElementById('tbClubInfo').style.display = 'none';
            document.getElementById('tbPlayerImages').style.display = 'block';
            break;
    }
}

function isDateWithValidYear(dateStr) {
    var datePat = /^(\d{1,2})(\/|-)(\d{1,2})\2(\d{2}|\d{4})$/;

    var matchArray = dateStr.match(datePat); // is the format ok?
    if (matchArray == null) {
        //alert("Date is not in a valid format.")
        return false;
    }

    month = matchArray[1]; // parse date into variables
    day = matchArray[3];
    year = matchArray[4];

    if (month < 1 || month > 12) { // check month range
        //alert("Month must be between 1 and 12.");
        return false;
    }

    if (day < 1 || day > 31) {
        //alert("Day must be between 1 and 31.");
        return false;
    }

    if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
        //alert("Month "+month+" doesn't have 31 days!")
        return false
    }

    if (month == 2) {
        // check for february 29th
        var isleap = (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0));
        if (day > 29 || (day == 29 && !isleap)) {
            //alert("February " + year + " doesn't have " + day + " days!");
            return false;
        }
    }
    return true;  // date is valid
}

// TODO: Remove global vars
var itr1 = 0;
function PumaMessage(msg, title) {

    document.getElementById("msg1").value = msg;
    document.getElementById("title1").value = title;
    if (itr1 == 0) {

        var id = '#dialog2';
        //Get the screen height and width
        var maskHeight = $(document).height();
        var maskWidth = $(window).width();

        //Set heigth and width to mask to fill up the whole screen
        $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

        //transition effect		
        $('#mask').fadeIn(500);
        $('#mask').fadeTo("slow", 0.5);

        //Get the window height and width
        var winH = $(window).height();
        var winW = $(window).width();

        $(id).css('top', (winH + 150) / 2 - $(id).height());
        $(id).css('left', winW / 2 - $(id).width() / 2);

        //transition effect
        $(id).fadeIn(2000);
        itr1 = 0;
        var dvtitle = document.getElementById("popupheader2");

        var dvmsg = document.getElementById("dvpopupmsg1");

        dvmsg.innerHTML = msg;
        dvtitle.innerHTML = title;

        $('.window #close').click(function () {

            $('#mask').hide();
            $('.window').hide();
        });

        $('.window #button').click(function () {
            $('#mask').hide();
            $('.window').hide();
        });
    }
}

//This is new Pop Up window designed to Show Error/Success Message.
function ShowMasterModalWindow(key, title, body) {
    var hash = "#";
    var modalId = hash.concat(key);
    $(modalId + " .modal-title").html(title);
    $(modalId + " .modal-body").html(body);
    $(modalId).modal({ backdrop: 'static', keyboard: false });
}


// TODO: Remove global vars
var itr1 = 0, itr = 0;
function launchWindow(id, headerName, PlayerId, DvID) {
    document.getElementById(DvID).style.display = "block";
    document.getElementById(id).style.display = "block";

    if (DvID == 'dvPlayer') {
        document.getElementById("dvCard").style.display = "none";
    }
    if (DvID == 'dvCard')
        document.getElementById("dvPlayer").style.display = "none";

    document.getElementById(DvID).style.display = "block";
    if (itr == 0) {

        if (PlayerId != 0) {
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            if (DvID == "dvTheowinChart") {
                LoadPopup_UrlTheo(headerName)
            }
            else {
                LoadPopup_Url(headerName);
            }

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH + 150) / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);
            if (DvID == "dvTheowinChart") {
                document.getElementById(id).style.left = 75;
            }

            //transition effect
            $(id).fadeIn(2000);
            itr = 0;
        }

        if (itr != 0 && !$("#ctl00_FramePopUp1").is(":visible")) {
            $('#mask').hide();
            $('.window').hide();
        }

        $('.window #close').click(function () {
            $('#mask').hide();
            $('.window').hide();
        });

        $('.window #button').click(function () {
            $('#mask').hide();
            $('.window').hide();
        });
    }
    return false;
}

function ImagePopUpCancel() {
    document.getElementById("mask").style.display = "none";
    document.getElementById("dialog1").style.display = "none";
    document.getElementById("dialog2").style.display = "none";

    $('#mask').hide();
    $('.window').hide();
    return false;
}

function patrondetail() {
    window.location.href = "ATI.Loyalty.Assist:[Patron Details] [" + document.getElementById('hidEnrollID').value + "]";
}

function set_str_date1(sender, args) {
    var vardate = new String(args.get_dates()[0]);
    var Dt = args.get_dates()[0];
    document.getElementById('txtfrom').focus();
    document.getElementById('txtfrom').value = Dt.format("MM/dd/yyyy");
    document.getElementById('CalendarViewmaster').style.display = 'none';
    document.getElementById('btnLineGraph').style.display = 'block';
}

function set_str_date2(sender, args) {
    var vardate = new String(args.get_dates()[0]);
    var Dt = args.get_dates()[0];
    document.getElementById('txtTo').focus();
    document.getElementById('txtTo').value = Dt.format("MM/dd/yyyy");
    document.getElementById('WebMonthCalendar1').style.display = 'none';
    document.getElementById('btnLineGraph').style.display = 'block';

}

function DisplayRefresh() {
    if (document.getElementById('btnLineGraph') != null)
        document.getElementById('btnLineGraph').style.display = 'block';
}

function HideRefresh() {
    if (document.getElementById('btnLineGraph') != null)
        document.getElementById('btnLineGraph').style.display = 'none';
}

function AskConfirmation1() {
    document.getElementById('WebMonthCalendar1').style.display = 'none';
    if (document.getElementById('CalendarViewmaster').style.display == 'block') {
        document.getElementById('CalendarViewmaster').style.display = 'none';
    }
    else {
        document.getElementById('CalendarViewmaster').style.display = 'block';
    }
}

function AskConfirmation2() {
    document.getElementById('CalendarViewmaster').style.display = 'none';
    if (document.getElementById('WebMonthCalendar1').style.display == 'block') {
        document.getElementById('WebMonthCalendar1').style.display = 'none';
    }
    else {
        document.getElementById('WebMonthCalendar1').style.display = 'block';
    }
}

function VoidMessage() {
    var msg = document.getElementById('hidMessage');
    PumaMessage(msg, "");
}

function ValidateInputs() {
    var preSetViewvalue = $('#ddlPreSetView').val();
    if (preSetViewvalue != "10") return true;

    var txtto = document.getElementById('txtTo');
    var txtfrom = document.getElementById('txtfrom');
    var valuetxt = "";
    if (txtfrom != null && txtfrom.value != "") {
        if (!isDateWithValidYear(txtfrom.value)) {
            PumaMessage("Invalid Date Format", "")
            valuetxt = "";
            txtfrom.value = "";
            return false;
        }
        else {
            valuetxt = txtfrom.value;
            //return true;
        }
    }
    if (txtto != null && txtto.value != "") {
        if (!isDateWithValidYear(txtto.value)) {
            PumaMessage("Invalid Date Format", "")
            valuetxt = "";
            txtto.value = "";
            return false;
        }
        else {
            valuetxt = txtto.value;
            //return true;
        }
    }

    return DateCheck();
    if (valuetxt != "")
        return true;
}

function launchTheoWindow() {
    document.getElementById('hdnTheoId').value = "dialog3";
    document.getElementById('hdnTheoPlayerId').value = "25";
    document.getElementById('hdnTheoDvId').value = "dvTheowinChart";
    document.getElementById('lnkTheoWindow').click();

    return false;
}

function launchcard() {
    if (document.getElementById('hdnDAPPlayer').value == 'true') {
        // parent.ShowMasterModalWindow('ErrorModalMaster', 'Print Card', document.getElementById('hdnExclusionMessage').value);
        parent.showModelPopup('Print Card', '', 'warn', document.getElementById('hdnExclusionMessage').value, 'Alert');
    }
    else {
        //parent.launchWindow('#dialog1', 'SelectPrintCardNumber_Popup.aspx?Child=1000034', 'Print Card', document.getElementById('hdnPlayerID').value);
        parent.showModelPopup('Print Card', 'SelectPrintCardNumber_Popup.aspx?Child=1000034', '', '', '', '265px');
    }
}

function launchreissuecard() {
    if (document.getElementById('hdnDAPPlayer').value == 'true') {
        //parent.ShowMasterModalWindow('ErrorModalMaster', 'Reissue Card', document.getElementById('hdnExclusionMessage').value);
        parent.showModelPopup('Reissue Card', '', 'warn', document.getElementById('hdnExclusionMessage').value, 'Alert');
    }
    else {
        //parent.launchWindow('#dialog1', 'SelectPrintCardNumber_Popup.aspx?Child=1000034&Action=ReissueCard', 'Reissue Card', document.getElementById('hdnPlayerID').value);
        parent.showModelPopup('Reissue Card', 'SelectPrintCardNumber_Popup.aspx?Child=1000034', '', '', '', '265px');

    }
}

function displayBucket_OnClick() {
    parent.launchWindow('#dialog1', 'ViewBucketBalances_Popup.aspx?Child=1000034&ID=1', 'VIEW BUCKET BALANCE', document.getElementById('hdnPlayerID').value);
}


function setBucketToCookie(cvalue, isRemove, exdays) {
    var cname = "playerdashboard_bucket_balances";
    exdays = (exdays == '') ? 30 : exdays;
    var d = new Date();
    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
    var expires = "expires=" + d.toGMTString();

    var buckets = [];
    var bkts = getCookie(cname);
    if (bkts != "") {
        buckets = bkts.split(',');
        if (isRemove) {
            var index = buckets.indexOf(cvalue);
            if (index !== -1) {
                buckets.splice(index, 1);
            }
        }
        else if (!isRemove && buckets.indexOf(cvalue) == -1) {
            buckets.push(cvalue);
        }
    }
    else {
        buckets.push(cvalue);
    }
    document.cookie = cname + "=" + buckets + ";" + expires + ";path=/";

}


function getCookie(cname) {
    var name = cname + "=";
    var decodedCookie = decodeURIComponent(document.cookie);
    var ca = decodedCookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}

$('#txtBalanceSearch').keyup(function () {
    searchPlayerBalances();
});

$("#dv-btn-search").click(function () {
    searchPlayerBalances();
});


function searchPlayerBalances() {
    var searchTerm = $.trim($('#txtBalanceSearch').val()).toLowerCase();
    searchBucketBalances('tbl-pin-bucket', searchTerm);
    searchBucketBalances('tbl-buckets', searchTerm);
    searchBucketBalances('tbl-award-buckets', searchTerm);
    searchBucketBalances('tbl-earned-today-buckets', searchTerm);
}

function searchBucketBalances(controlId, searchTerm) {
    $('#tr-' + controlId).hide();
    if (searchTerm == '') {
        $('#btnRefreshBalanceTab').click();
    }
    var counter = 0;
    $('#' + controlId + ' .bv-name').each(function () {
        $('#' + $(this)[0].parentNode.id).show();
        var bktViewName = $.trim($(this)[0].title).toLowerCase();
        if (bktViewName != '') {
            var parentRowId = $(this)[0].parentNode.id;
            var childRowId = $('#' + parentRowId).next()[0] != null ? $('#' + parentRowId).next()[0].id : '';
            var childTableId = '';
            if (childRowId != '') {
                childTableId = $('#' + childRowId).find('table')[0] != null ? $('#' + childRowId).find('table')[0].id : '';
            }
            if ((bktViewName.indexOf(searchTerm) < 0)) {
                $('#' + parentRowId).hide();
                if (childTableId != '') {
                    var isBucketFound = searchBcuekts(childTableId, searchTerm, parentRowId, childRowId);
                    console.log('child bucket found -' + isBucketFound);
                    if (isBucketFound) counter++;
                }
            }
            else {
                $('#' + parentRowId).show();
                counter++;
            }
        }
    });

    console.log('bucket count -' + counter);
    if (counter == 0) {
        $('#tr-' + controlId).show();
    }
}


function searchBcuekts(childTableId, searchTerm, parentRowId, parentRowChildId) {
    $('#' + parentRowChildId).show();
    var isBucketFound = false;
    var counter = 0;
    $('#' + childTableId + ' .bucketname').each(function () {
        var bktName = $.trim($(this)[0].title).toLowerCase();
        if (bktName.indexOf(searchTerm) < 0) {
            $('#' + $(this)[0].parentNode.id).hide();
        }
        else {
            $('#' + $(this)[0].parentNode.id).show();
            counter++;
        }
    });

    if (counter > 0) {
        $('#' + parentRowChildId).show();
        $('#' + parentRowId).show();
        isBucketFound = true;
    }
    else {
        $('#' + parentRowChildId).hide();
        $('#' + parentRowId).hide();
        isBucketFound = false;
    }
    return isBucketFound;
}

Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
function EndRequestHandler(sender, args) {
    $('#txtBalanceSearch').keyup(function () {
        searchPlayerBalances();
    });
    //$('.searchable').select2({});
}
