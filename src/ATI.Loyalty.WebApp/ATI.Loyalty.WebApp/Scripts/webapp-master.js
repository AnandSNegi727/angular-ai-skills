// TODO: Remove these from the global scope

function getLocaleDateString() {
    var format = $.trim($('#ctl00_hdnDateFormat').val());
    var dateFormat = format != '' ? format : "DD/MM/yyyy"
    return dateFormat;
}

var countInterval = null;

$(document).ready(function () {
    if (window.history && window.history.pushState) {
        $(window).on('popstate', function () {
            var hashLocation = location.hash;
            var hashSplit = hashLocation.split("#!/");
            var hashName = hashSplit[1];
            if (hashName !== '') {
                var hash = window.location.hash;
                if (hash === '') {
                    window.history.go(-1);
                    location.reload(true);
                }
            }
        });
        window.history.pushState('forward', null, null);
    }

    //if Close button is clicked
    $('.window #close').click(function () {
        $('#mask').hide();
        $('.window').hide();

    });

    $('.window #button').click(function () {
        $('#mask').hide();
        $('.window').hide();
    });

    //    $('.blink').each(function () {
    //        var elem = $(this);
    //        setInterval(function () {
    //            if (elem.css('visibility') == 'hidden') {
    //                elem.css('visibility', 'visible');
    //            } else {
    //                elem.css('visibility', 'hidden');
    //            }
    //        }, 500);
    //    });

    $('.exp').each(function () {
        var elem = $(this);
        alert("Hi");
        elem.css('color', '#BA0202');

    });
});


$(window).resize(function () {
    if (PlayerId1 != 0) {
        if ($("#ctl00_FramePopUp1").is(":visible")) {
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            // call the popup inside the iframe
            LoadPopup_Url(url1 + '&PlayerId=' + PlayerId1, headerName1);

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id1).css('top', (winH + 100) / 2 - $(id1).height());
            $(id1).css('left', winW / 2 - $(id1).width() / 2);

            //transition effect
            $(id1).fadeIn(2000);
            itr = 0;
        }
        else if (itr != 1) {
            //e.preventDefault();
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

    if ($("#dialog2").is(":visible")) {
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

        //Set the popup window to center
        $(id).css('top', (winH + 100) / 2 - $(id).height());
        $(id).css('left', winW / 2 - $(id).width() / 2);

        //transition effect
        $(id).fadeIn(2000);
        itr1 = 0;
        var dvtitle = document.getElementById("popupheader2");

        var dvmsg = document.getElementById("dvpopupmsg1");

        dvmsg.innerHTML = document.getElementById("ctl00_msg1").value;
        dvtitle.innerHTML = document.getElementById("ctl00_title1").value;
    }

    $('.window #close').click(function () {
        $('#mask').hide();
        $('.window').hide();
    });

    $('.window #button').click(function () {
        $('#mask').hide();
        $('.window').hide();
    });
});

function SetPopupHeader(headername) {
    $("#hd").text(headername);
}

function Redirect() {
    window.location.href = "Home.aspx";
}

function removeHead() {
    $("#popupheader").hide();
}

function showHead() {
    $("#popupheader").show();
}

function Update() {
    document.getElementById("ctl00_hdnLnkredirect").click();
}

function toggle() {
    var ele = document.getElementById("search-advance");
    var ico = document.getElementById("t-icon");
    var tico = document.getElementById("toggle-icon");

    if (ele.style.display == "block") {
        ele.style.display = "none";
        ico.style.background = 'url(images/icon-expand.png) no-repeat';
        tico.style.padding = "20px 0px 0px 0px";
    }
    else {
        ele.style.display = "block";
        ico.style.background = 'url(images/icon-collapse.png) no-repeat';
        tico.style.padding = "30px 0px 0px 0px";
    }
}

function isDateWithValidYear(dateStr) {
    var datePat = /^(\d{1,2})(\/|-)(\d{1,2})\2(\d{2}|\d{4})$/;

    // To require a 4 digit year entry, use this line instead:
    //var datePat = /^(\d{1,2})(\/|-)(\d{1,2})\2(\d{2})$/;

    var matchArray = dateStr.match(datePat); // is the format ok?
    if (matchArray == null) {
        return false;
    }

    month = matchArray[1]; // parse date into variables
    day = matchArray[3];
    year = matchArray[4];


    if (month < 1 || month > 12) { // check month range
        return false;
    }

    if (day < 1 || day > 31) {
        return false;
    }

    if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
        return false
    }

    if (month == 2) {
        // check for february 29th
        var isleap = (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0));
        if (day > 29 || (day == 29 && !isleap)) {
            return false;
        }
    }
    return true;  // date is valid
}

function ValidateSearch() {
    var values;
    var ele = document.getElementById("dvpopup");
    var msg = document.getElementById("dvpopupmsg");

    var hidAllowSearch = document.getElementById("ctl00_hidAllowSearch");
    if (hidAllowSearch.value != "1") {
        //PumaMessage("You do not have search permission!", "");

        ShowNoPlayerFoundPopUp("PLAYER SEARCH", "You do not have search permission!");
        $(".modal-footer button")[0].focus();

        return false;
    }
    var txtPlayerId = document.getElementById("ctl00_txtPlayerId");
    var txtcity = document.getElementById("ctl00_txtcity");
    var txtstate = document.getElementById("ctl00_txtstate");
    var txtdob = document.getElementById("ctl00_txtdob");

    var ddlProperty = document.getElementById("ctl00_ddlProperty");
    var ddlPropertyValue = ddlProperty.options[ddlProperty.selectedIndex].value;

    var txtEmail = document.getElementById("ctl00_txtEmail");
    var txtPhone = document.getElementById("ctl00_txtPhone");

    var ddlInHouse = document.getElementById("ctl00_ddlInHouse");
    var ddlInHouseValue = ddlInHouse.options[ddlInHouse.selectedIndex].value;

    if (txtdob.value != "" && txtdob.value != "Birthday") {
        if ((/^[a-zA-Z]+$/).test((txtdob.value))) {
            txtdob.value = "";
            ShowNoPlayerFoundPopUp("PATRON DOB", "Valid DOB must be entered!");
            $(".modal-footer button")[0].focus();
            return false;
        }
        else {
            values = values + txtdob.value;
            return true;
        }
    }
    else if (txtPlayerId.value != "" && txtPlayerId.value != "Player Id") {
        values = txtPlayerId.value;
        return true;
    }
    else if (txtcity.value != "" && txtcity.value != "City") {
        values = values + txtcity.value;
        return true;
    }
    else if (txtstate.value != "" && txtstate.value != "State") {
        values = values + txtstate.value;
        return true;
    }
    else if (ddlPropertyValue != "0") {
        values = values + ddlPropertyValue;
        return true;
    }
    else if (txtEmail.value != "" && txtEmail.value != "Email Address") {
        values = values + txtEmail.value;
        return true;
    }
    else if (txtPhone.value != "" && txtPhone.value != "Phone Number") {
        values = values + txtPhone.value;
        return true;
    }
    else if (ddlInHouseValue != "-1") {
        values = values + ddlInHouseValue;
        return true;
    }
    else {
        return false;
    }
}

function ValidateSearch1(title) {
    var dvtitle = document.getElementById("dvpopupheader");
    var ele = document.getElementById("dvpopup");
    var msg = document.getElementById("dvpopupmsg");
    var srch = document.getElementById("ctl00_hdnsearch");

    if (srch.value == "1") {
        srch.value = "0";
        ShowNoPlayerFoundPopUp(title, "Player not found");
    }
}

function checkkey(evt) {
    evt = (window.event) ? window.event : evt;
    keycode = (evt.charCode) ? evt.charCode : evt.keyCode;
    if (evt.ctrlKey && evt.altKey && keycode == 79) {
        var ele = document.getElementById("search-advance");
        var ico = document.getElementById("t-icon");
        var tico = document.getElementById("toggle-icon");
        ele.style.display = "block";
        ico.style.background = 'url(images/icon-collapse.png) no-repeat';
        tico.style.padding = "30px 0px 0px 0px";
        document.getElementById("ctl00_txtPlayerId").value = "";
        document.getElementById("ctl00_txtPlayerId").focus();
        return false; // Prevent any default browser behaviour
    }
}

function toggle1(navid, MenuName, first) {
    loadXMLDoc("AjaxUtility.aspx?MenuId=" + navid + "&Parent=" + navid, '', MenuName, '');

    var mainNav = $('#main_nav_' + navid);
    var subNav = $('#sub_nav_' + navid);
    var hdnPrev = $('#ctl00_hdnprevid')[0];
    var prevsId = hdnPrev.value;
    hdnPrev.value = navid;

    $('#main_nav_' + first).css({ borderTop: '5px solid' });
    mainNav.toggleClass('nav-expanded');
    subNav.toggle();
}

function togglesub(navid, MenuName) {
    loadXMLDoc("AjaxUtility.aspx?MenuId=" + navid + "&Sub=" + navid, '', MenuName, '');

    $('#main_nav_' + navid).toggleClass('nav-expanded');
    $('#sub_nav_' + navid).toggle();
    document.getElementById("ctl00_hdnsubid").value = navid;
}

function launchWindow(id, url, headerName, PlayerId) {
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

            LoadPopup_Url(url + '&PlayerId=' + PlayerId, headerName);

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH + 250) / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            if (url.indexOf("ViewDisassosciatedPersons_Popup.aspx") > -1) {
                $(id + ' .popup-content-page').addClass('popup-content-page-disassociated');
                $(id).addClass('windowdisassociated');
            }
            else {
                $(id + ' .popup-content-page').removeClass('popup-content-page-disassociated');
                $(id).removeClass('windowdisassociated');
            }
            //transition effect
            $(id).fadeIn(2000);
            itr = 0;
        }

        if (itr != 0 && !$("#ctl00_FramePopUp1").is(":visible")) {
            //e.preventDefault();
            $('#mask').hide();
            $('.window').hide();
        }

        $('.window #close').click(function () {
            //Clear All Sessions

            $.ajax({
                type: "POST",
                url: "AjaxUtility.aspx/ResetSessions",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (headerName == "DAP Status") {
                        parent.IdPlayerDetails.click();
                    }
                    // Do something interesting here.
                }
            });

            $('#mask').hide();
            $('.window').hide();

            if (headerName.toUpperCase() == "ISSUE COMP" || headerName.toUpperCase() == "ADJUST BUCKET VALUE") {
                var PlayerDashBoardUrl = parent.document.URL;
                self.parent.location = PlayerDashBoardUrl;
            }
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

function launchDialogBox(id, url, headerName, PlayerId) {
    if (itr == 0) {
        document.getElementById('ctl00_dlgIFrame').src = "about:blank";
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

            LoadDialog_Url(url + '&PlayerId=' + PlayerId, headerName);

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH + 180) / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            $(id + ' .dialog-content-page').removeClass('popup-content-page-disassociated');
            $(id).removeClass('windowdisassociated');

            //transition effect
            $(id).fadeIn(2000);
            itr = 0;
        }

        if (itr != 0 && !$("#ctl00_dlgIFrame").is(":visible")) {
            document.getElementById('ctl00_dlgIFrame').src = "about:blank";
            //e.preventDefault();
            $('#mask').hide();
            $('.dialog').hide();
        }

        $('.dialog #close').click(function () {
            //Clear All Sessions
            document.getElementById('ctl00_dlgIFrame').src = "about:blank";
            $.ajax({
                type: "POST",
                url: "AjaxUtility.aspx/ResetSessions",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    // Do something interesting here.
                }
            });
            $('#mask').hide();
            $('.dialog').hide();
        });

        $('.dialog #button').click(function () {
            $('#mask').hide();
            $('.dialog').hide();
        });
    }
}

function CloseDialogBox() {
    document.getElementById('ctl00_dlgIFrame').src = "about:blank"
    $('#mask').hide();
    $('.dialog').hide();
}

function CloseDialog1() {
    document.getElementById('ctl00_FramePopUp1').src = "about:blank"
    $('#mask').hide();
    $('.window').hide();
}

function doHourglass() {
    document.body.style.cursor = 'wait';
}

function setBG(gridId) {
    var id = "#" + gridId;
    var css = $('#btnDap').attr("class");
    if (css != null && css == "bgRow")
        $(id).addClass("norRow").removeClass("bgRow");
    else if (css != null && css == "norRow")
        $(id).addClass("bgRow").removeClass("norRow");
    setTimeout("setBG('" + gridId + "')", 1000); //1000 is equal to one second and call function every one second.
}

var id1, url1, headerName1, PlayerId1;
var itr = 0;
function launchWindow1(id, url, headerName, PlayerId) {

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

            // call the popup inside the iframe
            document.getElementById('ctl00_FramePopUp3').src = "";
            document.getElementById('ctl00_FramePopUp3').src = url + '&PlayerId=' + PlayerId;
            document.getElementById("popupheader3").innerHTML = "<span id='hd'>" + headerName + "</span><a id='close' title='Close' tabindex='' class='close-link'>Close</a>";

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
        if (itr != 0 && !$("#ctl00_FramePopUp3").is(":visible")) {
            $('#mask').hide();
            $('.window3').hide();
        }
        $('.window3 #close').click(function () {
            $('#mask').hide();
            $('.window3').hide();
            $('FramePopUp3').attr("src", '');
            var exclusion = headerName.indexOf("Exclusions");
            if (exclusion > -1) {
                parent.IdPlayerDetails.click();
            }
        });

        $('.window3 #button').click(function () {
            $('#mask').hide();
            $('.window3').hide();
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

//This is new Pop Up window designed to show the Player Functions menu as Pop Up Window.
function LaunchBootstrapModal(key, source, headerText, universalPlayerId, height) {
    var hash = "#";
    var modalId = hash.concat(key);
    $(modalId + " .modal-title").html(headerText);

    //Hide the Progress Bar once the Pop Up is Loaded Successfully
    var iframe = document.getElementById('ctl00_MasterModal');
    iframe.onload = function () {
        var spinner = document.getElementById("MasterPopUpSpinner");
        spinner.style.display = "none";
        this.style.visibility = "visible";
    };

    //Load the Modal Pop Up with URL
    iframe.src = "";
    iframe.src = source + '&PlayerId=' + universalPlayerId;
    iframe.style.visibility = "hidden";

    $(modalId + " .modal-body").height(height);

    var spinner = document.getElementById("MasterPopUpSpinner");
    spinner.style.display = "block";
    $('#MasterPopUpSpinner').css('margin-top', height / 2);

    var masterPopUp = document.getElementById("MasterPopUp");
    masterPopUp.style.display = "block";

    $(modalId).modal({ backdrop: 'static', keyboard: false });
}

function UnLoadUrl() {
    var iframe = document.getElementById('ctl00_MasterModal');
    if (iframe != null) {
        if (iframe.src.indexOf("mode=view") == -1) {
            parent.location.reload();
        }
        iframe.src = "about:blank";
    }
}

function launchHostDialog(id, url, headerName, PlayerId) {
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

            // call the popup inside the iframe
            document.getElementById('ifrmHostsDetails').src = "";
            document.getElementById('ifrmHostsDetails').src = url + '&PlayerId=' + PlayerId;
            document.getElementById("popupheader4").innerHTML = "<span id='hd'>" + headerName + "</span><a id='close' title='Close' tabindex='' class='close-link'>Close</a>";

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

        if (itr != 0 && !$("#ifrmHostsDetails").is(":visible")) {
            //e.preventDefault();
            $('#mask').hide();
            $('.windowHostDialog').hide();
        }

        $('.windowHostDialog #close').click(function () {
            $('#mask').hide();
            $('.windowHostDialog').hide();
            $('#ifrmHostsDetails').attr("src", '');
        });

        $('.windowHostDialog #button').click(function () {
            $('#mask').hide();
            $('.windowHostDialog').hide();
        });
    }
}

function LoadPopup_Url(url, headerName) {
    document.getElementById('ctl00_FramePopUp1').src = "";
    document.getElementById('ctl00_FramePopUp1').src = url;
    document.getElementById("popupheader").innerHTML = "<span id='hd'>" + headerName + "</span><a id='close' title='Close' tabindex='' class='close-link'>Close</a>";
}

function LoadDialog_Url(url, headerName) {
    document.getElementById('ctl00_dlgIFrame').src = "";
    document.getElementById('ctl00_dlgIFrame').src = url;
    document.getElementById("dialogHeader").innerHTML = "<span id='hd'>" + headerName + "</span><a id='close' title='Close' tabindex='' class='close-link'>Close</a>";
}

function PopUpCancel() {
    document.getElementById("mask").style.display = "none";
    document.getElementById("dialog2").style.display = "none";
}

function PopUpCancelManageList() {
    document.getElementById("mask").style.display = "none";
    document.getElementById("dialogManageList").style.display = "none";
}

//script for timer -logout user after inactivity or expiration,alert- confirmation from user enabled
var remainderTimer;
var expiretimer;
var resetTimer;

function clearSessionTimeoutTimers() {
    clearInterval(countInterval);
    clearTimeout(remainderTimer);
    clearTimeout(expiretimer);
    clearTimeout(resetTimer);
}

function writeWebAppLogoutTrace(stage, payload) {
    if (typeof appendWebAppLogoutTrace === 'function') {
        appendWebAppLogoutTrace(stage, payload);
        return;
    }

    try {
        console.log('[LogoutSync][WebApp][Browser][' + stage + ']', payload || {});
    } catch (e) {
    }
}

function getTimeoutModalElement() {
    return document.getElementById('Timermodaldialog');
}

function hideTimeoutModal() {
    var timeoutModal = getTimeoutModalElement();
    if (timeoutModal) {
        timeoutModal.style.display = 'none';
    }
}

function triggerTimeoutLogout(reason) {
    clearSessionTimeoutTimers();
    hideTimeoutModal();

    writeWebAppLogoutTrace('TriggerTimeoutLogout', {
        reason: reason || 'unspecified',
        logoutUrl: window.WebAppUnifiedLogoutUrl || 'SessionOut.aspx',
        href: window.location.href
    });

    // Passive timeout should not post back through the current WebForms page.
    // That path can initialize unrelated controls before logout and fail before
    // SessionOut.aspx is reached. Go straight to the unified logout endpoint.
    redirectToUnifiedLogout(reason || 'triggerTimeoutLogout-direct');
}

function ExtendTime(wer) {
    document.getElementById('ctl00_hdnReset').value = 3;
    hideTimeoutModal();
    var miliExpTime = wer * 60 * 1000;

    clearSessionTimeoutTimers();
    resetTimer = setTimeout(alertIdeal3, 1000);
    remainderTimer = setTimeout(alertIdeal, miliExpTime - 10000);
    expiretimer = setTimeout(alertIdeal2, miliExpTime);
}

function alertIdeal3() {
    //Reseting Timer
    document.getElementById('ctl00_hdnReset').value = 1;
}

function IdlePageExpire(Id) {
    var minExpTime = document.getElementById(Id).value;
    var miliExpTime = minExpTime * 60 * 1000;

    clearSessionTimeoutTimers();
    remainderTimer = setTimeout(alertIdeal, miliExpTime - 10000);
    expiretimer = setTimeout(alertIdeal2, miliExpTime);
}

function alertIdeal() {
    var timeoutModal = getTimeoutModalElement();

    if (document.getElementById('ctl00_hdnReset').value == "1") {
        document.getElementById('ctl00_hdnReset').value = 0;
        if (timeoutModal) {
            timeoutModal.style.display = 'block';
        }
    }
}

function alertIdeal2() {
    if (document.getElementById('ctl00_hdnReset').value == "0") {
        triggerTimeoutLogout('alertIdeal2');
    }
}

function redirectToUnifiedLogout(reason) {
    var logoutUrl = window.WebAppUnifiedLogoutUrl || 'SessionOut.aspx';

    clearSessionTimeoutTimers();
    hideTimeoutModal();

    writeWebAppLogoutTrace('RedirectToUnifiedLogout', {
        reason: reason || 'unspecified',
        logoutUrl: logoutUrl,
        href: window.location.href
    });

    window.location.href = logoutUrl;
}

function unloadPage() {
    triggerTimeoutLogout('unloadPage');
}

function doUnload() {
    if (window.screenTop < 0) {
        redirectToUnifiedLogout('doUnload-screenTop');
    }
    else if (window.event.clientX > 0 && window.event.clientY < 0) {
        redirectToUnifiedLogout('doUnload-windowClose');
    }
}

function Item_Click() {
    doTimer('ctl00_hidnTimeOutPeriod');
}

function doTimer(TimeOutVal, source) {
    clearSessionTimeoutTimers();

    if (document.getElementById("ctl00_hidAssignWaitPeriod").value != '') {
        document.getElementById("ctl00_hidnWaitPeriod").value = document.getElementById("ctl00_hidAssignWaitPeriod").value;
    }

    hideTimeoutModal();
    var minExpTime = document.getElementById(TimeOutVal).value;
    var miliExpTime = minExpTime * 60 * 1000;
    var waitPeriod = document.getElementById("ctl00_hidnWaitPeriod").value;
    var milliwaitPeriod = waitPeriod * 1000;

    remainderTimer = setTimeout(ShowRemider, miliExpTime - milliwaitPeriod);

    if (source) {
        writeWebAppLogoutTrace('TimerReset', {
            source: source,
            timeoutFieldId: TimeOutVal,
            timeoutMinutes: minExpTime,
            waitPeriodSeconds: waitPeriod,
            reminderDueInMs: miliExpTime - milliwaitPeriod
        });
    }

    $.ajax({
        type: "POST",
        url: "AjaxUtility.aspx/RestoreServerSession",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (source) {
                writeWebAppLogoutTrace('RestoreServerSession.Success', {
                    source: source,
                    response: msg && msg.d ? msg.d : msg
                });
            }
        },
        error: function (xhr, status, error) {
            if (source) {
                writeWebAppLogoutTrace('RestoreServerSession.Error', {
                    source: source,
                    status: status,
                    error: error,
                    httpStatus: xhr && xhr.status
                });
            }
        }
    });
}

(function () {
    var heartbeatMessageType = 'LOYALTY_UI_HEARTBEAT';
    var heartbeatAckMessageType = 'WEBAPP_HEARTBEAT_RECEIVED';
    var allowedLoyaltyUiOrigins = [];

    if (window.LoyaltyUiAllowedOrigin) {
        allowedLoyaltyUiOrigins.push(window.LoyaltyUiAllowedOrigin);
    }

    console.log('[HeartbeatSync][WebApp][Browser][Listener.Start]', {
        allowedLoyaltyUiOrigins: allowedLoyaltyUiOrigins
    });

    function isAllowedLoyaltyUiOrigin(origin) {
        return allowedLoyaltyUiOrigins.indexOf(origin) !== -1;
    }

    function acknowledgeLoyaltyUiHeartbeat(event, status) {
        try {
            if (event.source && event.source.postMessage) {
                event.source.postMessage({
                    type: heartbeatAckMessageType,
                    source: 'WebApp',
                    status: status,
                    timestampUtc: new Date().toISOString()
                }, event.origin);
            }
        } catch (e) {
            console.log('[HeartbeatSync][WebApp][Browser][Ack.Error]', e);
        }
    }

    function resetWebAppIdleTimerFromLoyaltyUiHeartbeat(event) {
        console.log('[HeartbeatSync][WebApp][Browser][HeartbeatReceived]', {
            origin: event.origin,
            data: event.data,
            timestampUtc: new Date().toISOString()
        });

        if (typeof doTimer === 'function') {
            // The heartbeat originates in cross-domain LoyaltyUI, but WebApp must
            // reset its own timer so same-origin RestoreServerSession keeps working.
            console.log('[HeartbeatSync][WebApp][Browser][TimerReset.Start]', {
                source: 'LoyaltyUIHeartbeat',
                timeoutFieldId: 'ctl00_hidnTimeOutPeriod',
                timestampUtc: new Date().toISOString()
            });
            doTimer('ctl00_hidnTimeOutPeriod', 'LoyaltyUIHeartbeat');
            console.log('[HeartbeatSync][WebApp][Browser][TimerReset.Invoked]', {
                source: 'LoyaltyUIHeartbeat',
                timestampUtc: new Date().toISOString()
            });
            acknowledgeLoyaltyUiHeartbeat(event, 'browser-timer-reset-started');
            return;
        }

        console.log('[HeartbeatSync][WebApp][Browser][TimerReset.SkippedNoDoTimer]');
        acknowledgeLoyaltyUiHeartbeat(event, 'browser-timer-reset-skipped-no-dotimer');
    }

    window.addEventListener('message', function (event) {
        if (!event.data || event.data.type !== heartbeatMessageType) {
            return;
        }

        console.log('[HeartbeatSync][WebApp][Browser][PostMessage.Received]', {
            origin: event.origin,
            data: event.data,
            timestampUtc: new Date().toISOString()
        });

        if (!isAllowedLoyaltyUiOrigin(event.origin)) {
            console.log('[HeartbeatSync][WebApp][Browser][PostMessage.RejectedOrigin]', {
                origin: event.origin,
                allowedLoyaltyUiOrigins: allowedLoyaltyUiOrigins
            });
            return;
        }

        console.log('[HeartbeatSync][WebApp][Browser][PostMessage.Accepted]', {
            origin: event.origin,
            timestampUtc: new Date().toISOString()
        });
        resetWebAppIdleTimerFromLoyaltyUiHeartbeat(event);
    });
})();

function CallTimerForMerge(TimeOutVal) {
    hideTimeoutModal();
    var minExpTime = TimeOutVal;
    var miliExpTime = minExpTime * 60 * 1000;
    var waitPeriod = document.getElementById("ctl00_hidnWaitPeriod").value;

    var milliwaitPeriod = waitPeriod * 1000;
    clearSessionTimeoutTimers();
    remainderTimer = setTimeout(ShowRemider, miliExpTime - milliwaitPeriod);
}

function ShowRemider() {
    var timeoutModal = getTimeoutModalElement();

    writeWebAppLogoutTrace('ShowReminder', {
        waitPeriodSeconds: document.getElementById("ctl00_hidnWaitPeriod").value,
        href: window.location.href
    });

    document.getElementById("ctl00_hidAssignWaitPeriod").value = document.getElementById("ctl00_hidnWaitPeriod").value;
    document.getElementById('messageareaTimeOut').innerHTML = '<br /> Your Session will expire in ' + document.getElementById("ctl00_hidnWaitPeriod").value + ' seconds! Do you wish to continue?'
    if (timeoutModal) {
        timeoutModal.style.display = 'block';
    }
    clearTimeout(remainderTimer);
    clearTimeout(expiretimer);
    countInterval = setInterval(downWaitPeriod, 1000);
    //var waitPeriod = document.getElementById("ctl00_hidnWaitPeriod").value;
    //var milliwaitPeriod = waitPeriod * 1000;
    //expiretimer = setTimeout("unloadPage()", milliwaitPeriod);
}

function downWaitPeriod() {
    var waitPeriod = document.getElementById("ctl00_hidnWaitPeriod").value;
    var milliwaitPeriod = waitPeriod * 1000 - 1000;
    var assignWaitPeriod = milliwaitPeriod / 1000;
    if (assignWaitPeriod < 10)
        assignWaitPeriod = assignWaitPeriod;
    document.getElementById("ctl00_hidnWaitPeriod").value = assignWaitPeriod;
    document.getElementById('messageareaTimeOut').innerHTML = '<br />Your Session will expire in ' + document.getElementById("ctl00_hidnWaitPeriod").value + ' seconds! Do you wish to </br> continue?'
    if (assignWaitPeriod == 0) {
        writeWebAppLogoutTrace('ReminderExpired', {
            originalWaitPeriodSeconds: document.getElementById("ctl00_hidAssignWaitPeriod").value,
            href: window.location.href
        });
        clearInterval(countInterval);
        document.getElementById("ctl00_hidnWaitPeriod").value = document.getElementById("ctl00_hidAssignWaitPeriod").value;
        triggerTimeoutLogout('downWaitPeriod-expired');
    }
}

$(document).ready(function () {
    if (document.getElementById("ctl00_hidnWaitPeriod") != null) {
        document.getElementById("ctl00_hidAssignWaitPeriod").value = document.getElementById("ctl00_hidnWaitPeriod").value;
    }
});

//If the user interacts with any menu item which would navigate the user away from the earning rules controls, 
//while any selections have been made for a rule in progress, display a popup saying, 
//"Navigating away from this panel will abandon all current rule selections. Proceed?"
function ERconfirmExit() {
    if (document.getElementById('ctl00_hdnEarningRuleProgress').value == "1") {
        var msg = "Navigating away from this panel will abandon all current rule selections. Proceed?";
        var title = "";
        PumaConfirmExit(msg, title);
    }
}

function ExitConfirmed() {
    document.getElementById('ctl00_hdnButton').click();
    document.getElementById('dvERAlert').style.display = 'none';
}

function ExitNotConfirmed() {
    document.getElementById('ctl00_hdnEarningRuleProgress').value = "2";
    document.getElementById('dvERAlert').style.display = 'none';
    location.href = 'EarningRulesBuckets.aspx';
}

function AskConfirmation1() {
    if (document.getElementById('ctl00_CalendarViewmaster').style.display == 'block') {
        document.getElementById('ctl00_CalendarViewmaster').style.display = 'none';
    }
    else {
        document.getElementById('ctl00_CalendarViewmaster').style.display = 'block';
    }
}

function set_str_date1(sender, args) {
    var vardate = new String(args.get_dates()[0]);
    var Dt = args.get_dates()[0];
    document.getElementById('ctl00_txtdob').focus();
    document.getElementById('ctl00_txtdob').value = Dt.format("MM/dd/yyyy");
    document.getElementById('ctl00_CalendarViewmaster').style.display = 'none';
}

function ExitERConfirmed() {
    document.getElementById('ctl00_ContentPlaceHolder1_webTabEarningRules_tmpl0_lnkDel').click();
    document.getElementById('dvERDelete').style.display = 'none';
}

function ExitERNotConfirmed() {
    document.getElementById('dvERDelete').style.display = 'none';
}






/*
*       Puma functions
*/

var itr1 = 0;
function PumaMessage(msg, title) {
    document.getElementById("ctl00_msg1").value = msg;
    document.getElementById("ctl00_title1").value = title;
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

        //Set the popup window to center
        $(id).css('top', winH / 2 - $(id).height());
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

function PumaMessage(msg, title, nheight, nwidth) {
    document.getElementById("ctl00_msg1").value = msg;
    document.getElementById("ctl00_title1").value = title;
    if (itr1 == 0) {

        var id = '#dialog2';
        //Get the screen height and width
        var maskHeight = $(document).height();
        var maskWidth = $(window).width();
        $(id).width(nwidth);
        $(id).height(nheight);

        //Set heigth and width to mask to fill up the whole screen
        $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

        //transition effect		
        $('#mask').fadeIn(500);
        $('#mask').fadeTo("slow", 0.5);

        //Get the window height and width
        var winH = $(window).height();
        var winW = $(window).width();

        //Set the popup window to center
        $(id).css('top', winH / 2 - $(id).height());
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

function PumaMessageForManageList(msg, title) {
    document.getElementById("ctl00_msg1").value = msg;
    document.getElementById("ctl00_title1").value = title;
    if (itr1 == 0) {

        var id = '#dialogManageList';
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

        //Set the popup window to center
        $(id).css('top', winH / 2 - $(id).height());
        $(id).css('left', winW / 2 - $(id).width() / 2);

        //transition effect
        $(id).fadeIn(2000);
        itr1 = 0;

        var dvtitle = document.getElementById("popupheaderManageList");
        var dvmsg = document.getElementById("dvpopupmsgManageList");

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

function PumaConfirmExit(msg, title) {
    var dvtitle = document.getElementById("dvERAlertHeader");
    var ele = document.getElementById("dvERAlert");
    var dvmsg = document.getElementById("dvERAlertMsg");
    ele.style.display = "block";
    dvmsg.innerHTML = msg;
    dvtitle.innerHTML = title;
}

function PumaERDelMessage(msg, title) {
    var dvtitle = document.getElementById("dvERDelHeader");
    var ele = document.getElementById("dvERDelete");
    var dvmsg = document.getElementById("dvERDeleteMsg");
    ele.style.display = "block";
    dvmsg.innerHTML = msg;
    dvtitle.innerHTML = title;
}

function EditEnrollPlayer() {
    if (typeof EditPlayer != 'undefined')
        EditPlayer();
}
function toDate(input, year, ID) {
    var str = input.value;
    if (str.length == 8) {
        var yy = str.substr(6, 2);
        var newdate = (yy < year) ? '20' + yy : '19' + yy;
        input.value = str.substr(0, 2) + '/' + str.substr(3, 2) + '/' + newdate; //1990-01-25
    }
    if (str.length != 0) {
        ValidateForm(input, ID);
    }
    else {
        $("#" + ID).text("");
    }
}

function AllowNumberOnly() {

    // number support.
    $('.numeric').keydown(function (event) {
        if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
            || event.keyCode == 27 || event.keyCode == 13
            || (event.keyCode == 65 && event.ctrlKey === true)
            || (event.keyCode >= 35 && event.keyCode <= 39)) {
            return;
        }
        else {
            // If it's not a number stop the keypress
            if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                event.preventDefault();
            }
        }
    });

    $('.manualdate').keydown(function (event) {
        if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
            || event.keyCode == 27 || event.keyCode == 13
            || (event.keyCode == 65 && event.ctrlKey === true)
            || (event.keyCode >= 35 && event.keyCode <= 39)
            || (event.keyCode == 191)) {
            return;
        }
        else {
            // If it's not a number stop the keypress
            if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                event.preventDefault();
            }
        }
    });


    $(".numeric").bind("paste", function (e) {
        return false;
    });
    $(".numeric").bind("drop", function (e) {
        return false;
    });
}

function pageLoad() {
    $(document).ready(function () {
        $('#ctl00_txtdob.ClientID').blur(function () { toDate(document.getElementById("ctl00_txtdob.ClientID"), 30, 'MessagetxtDateofBirth'); });
        AllowNumberOnly();
    });
}
//$(document).delegate('.dateFormatExt', 'blur', function (e) {
//    $('#ctl00_txtdob.ClientID').blur(function () { toDate(document.getElementById("ctl00_txtdob.ClientID"), 30); });
//});
$(document).delegate('.dateFormatExt', 'keydown', function (e) {
    // Allow: backspace, delete, tab, escape, enter and .
    if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110, 190]) !== -1 ||
        // Allow: Ctrl+A, Command+A
        (e.keyCode == 65 && (e.ctrlKey === true || e.metaKey === true)) ||
        // Allow: home, end, left, right, down, up
        (e.keyCode >= 35 && e.keyCode <= 40)) {
        // let it happen, don't do anything
        return;
    }
    // Ensure that it is a number and stop the keypress
    if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
        e.preventDefault();
    }
    if (e.keyCode === 47) {
        return false;
    }
});

$(document).delegate('.dateFormatExt', 'keyup', function (e) {
    if (e.which === 8 || e.which === 127) {
    } else if (this.value.length === 2 || this.value.length === 5) {
        this.value += "/";
    }
});

function toggleSearchPlayer() {
    if ($("#divPlayerSearch1")[0].style.display == 'none'
        && $("#divPlayerSearch1")[0].style.display == 'none') {
        $('#btnSearchIcon').removeClass('fa-chevron-circle-right');
        $('#btnSearchIcon').addClass('fa-chevron-circle-down');
    }
    else {
        $('#btnSearchIcon').removeClass('fa-chevron-circle-down');
        $('#btnSearchIcon').addClass('fa-chevron-circle-right');
    }
    $("#divPlayerSearch1").slideToggle();
}

function toggleFilter(controlId, btnIconControlId) {
    if ($("#" + controlId)[0].style.display == 'none') {
        $('#' + btnIconControlId).removeClass('fa-chevron-circle-right');
        $('#' + btnIconControlId).addClass('fa-chevron-circle-down');
    }
    else {
        $('#' + btnIconControlId).removeClass('fa-chevron-circle-down');
        $('#' + btnIconControlId).addClass('fa-chevron-circle-right');
    }
    $("#" + controlId).slideToggle();
}

function searchPlayer() {
    document.getElementById('ctl00_ImgSearch').click();
}

function LoadTabPage(TabIndex, tabId) {
    document.getElementById('ctl00_UcTopMenuHeader_hdnTabOrder').value = TabIndex;
    document.getElementById('ctl00_UcTopMenuHeader_hdnTabName').value = tabId;
    document.getElementById('ctl00_UcTopMenuHeader_lnkTabPage').click();
}

function openKioskManager(browser, kioskURL) {
    if (browser == "iexplore") {
        var win = window.open(kioskURL, '_blank');
        win.focus();
    }
    else {
        if (browser == "") {
            showModelPopup('Alert', '', 'warn', 'Access denied for logged in user');
        }
        else {
            try {
                var shell = new window.ActiveXObject("WScript.Shell");
                shell.run(browser + kioskURL);
            }
            catch (e) {
                if (e.name === "TypeError" || e.name === "Error") {
                    showModelPopup('Alert', '', 'warn', 'ActiveX control is disabled. Please contact your IT Administrator to add  OasisLoyalty Web App Website as a Trusted Site under Internet Options\\Security Settings.');
                }
            }
        }

    }
}

function refreshPopupIframe() {
    alert('reached');
    var iframe = document.getElementById("ctl00_ifModalContent");
    iframe.style.height = iframe.contentWindow.document.body.scrollHeight + 'px';
}

function hideModalPopup(controlId) {
    $('#' + controlId).modal('hide');
}
function changeModalTitle(controlId, title) {
    $('#' + controlId + ' h4').text(title);
}

function ValidateText(evt) {
    var e = event || evt;
    var charCode = e.which || e.keyCode;
    var dot;
    if (charCode == 13) {
        return false;
    }
    if (charCode == 45) {
        if ((evt.value) && evt.selectionStart > 0)
            return false;
        else
            return true;
    }
    if (charCode == 46) {

        // Allow only 1 decimal point ('.')...
        if ((evt.value) && (evt.value.indexOf('.') >= 0))
            return false;
        else
            return true;

    }
    else if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
}

function ValidateDecimal(evt) {
    var e = event || evt;
    var charCode = e.which || e.keyCode;
    var dot;
    if (charCode == 13) {
        return false;
    }
    if (charCode == 46) {
        // Allow only 1 decimal point ('.')...
        if ((evt.value) && (evt.value.indexOf('.') >= 0))
            return false;
        else
            return true;
    }
    else if (charCode > 31 && (charCode < 48 || charCode > 57)) {
        return false;
    }
}

function ValidateDeciamlScale(evt) {
    if (evt.value != null && evt.value.includes('.')) {
        const values = evt.value.split('.');
        if (values.length > 1) {
            var scalingLength = $("[id$='hdnScalingLength']").val();
            scalingLength = scalingLength == '' || scalingLength == undefined ? 4 : scalingLength;
            if (values[1].length == scalingLength) {
                return true;
            }
            else if (values[1].length > scalingLength) {
                values[1] = values[1].substring(0, scalingLength);
                $('#' + evt.id).val(values[0] + '.' + values[1]);
            }
        }
    }
}

// Getting called after page postback
Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
function EndRequestHandler(sender, args) {
    $('.searchable').select2({});
    $('.datePicker').datetimepicker({
        format: 'L',
        'autoclose': true,
        useCurrent: false
    });
}

$(document).ready(function () {
    $('.datePicker').datetimepicker({
        format: 'L',
        'autoclose': true,
        useCurrent: false
    });

    $(function () {
        $('.searchable').select2({});
    });

    if ($('#btnExpiredIDflag').is(':visible')) {
        showModelPopup('Alert', 'IdExpiredPopup.aspx?Playerid=1', '', '', '', '400px');
    }
    //PreventEnterActionForInputControl();
});

(function () {
    document.addEventListener('click', function (event) {
        var link = event.target.closest && event.target.closest('a.js-loyaltyui-launch');

        if (!link) {
            return;
        }

        var url = link.href;

        if (!url) {
            return;
        }

        console.log('[LoyaltyUILaunch][WebApp] Opening LoyaltyUI:', url);

        var loyaltyUiWindow = window.open(url, 'LoyaltyUIWindow');

        console.log('[LoyaltyUILaunch][WebApp] Window opened:', !!loyaltyUiWindow);

        if (loyaltyUiWindow) {
            event.preventDefault();
        }
    });
})();

//function PreventEnterActionForInputControl() {
//    $("input[id^=ctl00_ContentPlaceHolder1_]").keydown(function (event) {
//        if (event.keyCode == 13) {
//            event.preventDefault();
//            return false;
//        }
//    });
//}
