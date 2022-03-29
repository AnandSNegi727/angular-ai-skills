function SetTimer() { }

function doTimer() {
    $('#dvProgress').show();
    var remainderTimer;
    remainderTimer = setTimeout("TierAdjustClick()", 5000);
}

function PrintOpenDataCard(PrintData, printerName, cnt) {
    alert("Printing Started");
    var twc = document.getElementById("PrinterListener");
    alert(twc.PrintData);
    twc.PrintData = PrintData;
    twc.PrinterName = printerName;
    twc.Copies = cnt;
    twc.printerConnect(); //Open Card Print function name in ActiveX
    SetPrintedStatus();
}

function ValidateText(i) {
    if (i.value.length > 0) {
        i.value = i.value.replace(/[^\d.]+/g, '');
    }
}

function TierAdjustClick() {
    $('#hdnLnkPlayer').get(0).click();
}

function printPartOfPage(elementId, strMsg) {
    //var printContent = document.getElementById('divPrint');
    var windowUrl = 'about:blank';
    var uniqueName = new Date();
    var windowName = 'Print' + uniqueName.getTime();
    var printWindow = window.open(windowUrl, windowName, 'left=50000,top=50000,width=0,height=0');
    if (printWindow != null) {
        $('#dvProgress').show();
        // printWindow.document.write(printContent.innerHTML);
        printWindow.document.close();
        // printWindow.focus();
        // printWindow.print();
        printWindow.close();
    }
    DisplayStatus(5, strMsg);
}

function Cancel() {
    parent.FramePopUp1.src = "about:blank";
    parent.dialog1.style.display = 'None';
    parent.mask.style.display = 'None';
    $('#dvProgress').hide();
    $(parent.dialog1).find('.popup-content-page-issuePage').removeClass('popup-content-page-issuePage');
    $(parent.dialog1).removeClass('windowdisassociated');

    var PlayerDashBoardUrl = parent.document.URL;
    self.parent.location = PlayerDashBoardUrl;

}

function Success() {
    parent.IdPlayerDetails.click();
    parent.FramePopUp1.src = "about:blank";
    parent.dialog1.style.display = 'None';
    parent.mask.style.display = 'None';
    $('#dvProgress').hide();
}

function Success1() {
    $('#tbstatus, #dvProgress').hide();
    $('#dvContent').show();
    $('#lnkReload').get(0).click();
}

function CalculateCompsReamin(i) {
    if (i.value.length > 0) {
        $('#hdnCompVal').val(i.value);
        $('#lnkReload').get(0).click();
    }
    else {
        i.value = 0;
        $('#hdnCompVal').val(0);
    }
}

function Success2() {
    parent.FramePopUp1.src = "about:blank";
    parent.dialog1.style.display = 'None';
    parent.mask.style.display = 'None';
    $('#dvProgress').hide();
}

function ShowNegIssue() {
    $('#dvstatusComments, #btnproceed').hide();
    $('#dvcomment, #BtnNegIssue').show();
    return false;
}

function DisplayStatus(TimeExpired, VarMsg) {
    $('#mask, #dvContent, #dvProgress, #divCommand').hide();
    $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
    $('#tbstatus').show();

    parent.FramePopUp1.src = "about:blank";
    var remainderTimer;
    clearTimeout(remainderTimer);
    var miliExpTime = 5 * 1000;

    $('#lblstatusOverlay').html(VarMsg);

    remainderTimer = setTimeout("Success()", miliExpTime);
}

function Display_Neg_Failure_Status(VarMsg) {
    alert(VarMsg);

    $('#dvContent, #dvProgress').hide();
    $('#tbstatus').show();

    var remainderTimer;
    clearTimeout(remainderTimer);
    var miliExpTime = 20 * 1000;

    $('#lblstatusOverlay').innerText = VarMsg;

    remainderTimer = setTimeout("Success1()", miliExpTime);
}

function Display_Neg_Failure_Status1(VarMsg) {
    $('#mask, #dvContent, #dvProgress').hide();
    $('#tbstatus').show();

    parent.FramePopUp1.src = "about:blank";
    var remainderTimer;
    clearTimeout(remainderTimer);
    var miliExpTime = 8 * 1000;

    $('#lblstatusOverlay').innerText = VarMsg;

    remainderTimer = setTimeout("Success2()", miliExpTime);
}

function Display_Neg_Failure_Status2(VarMsg) {
    $('#mask, #dvContent, #dvProgress').hide();
    $('#tbstatus').show();

    parent.FramePopUp1.src = "about:blank";
    var remainderTimer;
    clearTimeout(remainderTimer);
    var miliExpTime = 20 * 1000;

    $('#lblstatusOverlay').innerText = VarMsg;

    remainderTimer = setTimeout("Cancel()", miliExpTime);
}

function DisplayNegativeStatus(VarMsg, strMsg) {
    $('#tbstatus, #dvContent, #dvProgress').hide();
    $('#dvnegcomp').show();
    $('#lblcompExeption').html(VarMsg);
    $('#lblCompMsg').html(strMsg);
}

function DisNegNsg(varMsg) {
    $('#lblCompMsg').innerText = varMsg;
}

function ShowValidationSummary(message) {
    alert('Mandatory Fields are : ' + message);
}

function _onunload() {
    var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabGroupTier_tmpl1_lnkTab2');
    nTab.click();
}

function PumaMessage(msg, title) {
    var id = parent.document.getElementById("dialog2");

    //Get the screen height and width
    var maskHeight = $(parent.document).height();
    var maskWidth = $(parent.window).width();

    //Set heigth and width to mask to fill up the whole screen
    parent.$('#mask').css({ 'width': maskWidth, 'height': maskHeight });

    //transition effect
    parent.$('#mask').fadeIn(500);
    parent.$('#mask').fadeTo("slow", 0.5);

    //Get the window height and width
    var winH = $(parent.window).height();
    var winW = $(parent.window).width();

    //Set the popup window to center
    $(id).css('top', winH / 2 - $(id).height());
    $(id).css('left', winW / 2 - $(id).width() / 2);

    //transition effect
    $(id).fadeIn(2000);
    var dvtitle = parent.document.getElementById("popupheader2");

    var dvmsg = parent.document.getElementById("dvpopupmsg1");

    var hdmsg = parent.document.getElementById("ctl00_msg1");

    var hdtitle = parent.document.getElementById("ctl00_title1");

    hdmsg.value = msg;

    hdtitle.value = title;

    var dvtitle = parent.document.getElementById("popupheader2");

    var dvmsg = parent.document.getElementById("dvpopupmsg1");

    dvmsg.innerHTML = msg;
    dvtitle.innerHTML = title;

    parent.$('.window #close').click(function () {
        parent.$('#mask').hide();
        parent.$('.window').hide();
    });

    parent.$('.window #button').click(function () {
        parent.$('#mask').hide();
        parent.$('.window').hide();
    });
}

function SaveClick() {
    $('#dvProgress').hide();
    document.getElementById("hdnLnk").click();
}

function DisableTimer() {
    $('#dvProgress').hide();
    document.getElementById('mask').style.display = "none";
}

function StartTimer() {
    $('#dvProgress').show();
}

function launchWindow2() {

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
}

function ShowMsg() {
    $('#msgdiv').show();
}

function ValidateCompCount(txtCompCount) {
    var compCount = txtCompCount.value || '';
    if (isValidValue(compCount)) {
        setCompFields(parseInt(compCount));
        return true;
    } else {
        DisplayUserLogin(1);
        setCompFields(0);
        return false;
    }
}

function setCompFields(compCount) {
    var compsAvailable = getFixedValue($('#hdnCompAvailability').val());
    var compsTotal = compCount > 0 ? getFixedValue($('#hdnCompValue').val()) * compCount : 0;
    var compsRemaining = compsAvailable - compsTotal;
    $('#btnIssueComp').attr('disabled', compCount < 1);
    $('#txtTotalCompValue').val(getCurrencyString(compsTotal));
    $('#lblCompsRemaining').text(getCurrencyString(compsRemaining)).css('color', compsRemaining < 0 ? 'Red' : 'Black');
}

function DisplayUserLogin(flag) {
    if (flag == "1") {
        $('#txtUserId, #txtPwd, #TxtAuthComment').css('border-color', 'red').attr('disabled', false);
        $('#dvProgress').hide();
    }
}

function HideCalender() {
    $('#CalendarIssuedDate').hide();
}

function isKeyPressValid() {
    return isValidValue(String.fromCharCode(event.keyCode));
}

function isValidValue(value) {
    var regEx = new RegExp('[-+]?([0-9]*\.[0-9]+|[0-9]+)');
    return regEx.test(value);
}

function getFixedValue(value) {
    var val = Number((value || '0').toString().replace(/[^0-9\.\-]+/g, ''));
    return Number(val.toFixed(2));
}

function getCurrencyString(value) {
    var fixedVal = getFixedValue(value),
        localeVal = Math.abs(fixedVal).toLocaleString(undefined, { minimumFractionDigits: 2, maximumFractionDigits: 2 });

    if (fixedVal < 0) {
        return '($' + localeVal + ')';
    } else {
        return '$' + localeVal;
    }
}

function AskConfirmation() {
    $('#CalendarIssuedDate').toggle();
}

function set_str_dateIssued(sender, args) {
    var vardate = new String(args.get_dates()[0]);
    var Dt = args.get_dates()[0];
    HideCalender();
    $('#txtIssuedDate').val(Dt.format("MM/dd/yyyy")).focus();
}

$(document).ready(function () {
    HideCalender();
});
