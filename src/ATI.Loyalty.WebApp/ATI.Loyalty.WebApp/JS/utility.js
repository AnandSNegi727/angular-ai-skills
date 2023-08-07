function onOutFocusSearchControl(Ctrl, defaultText) {
    //alert(document.getElementById(Ctrl).value);
    if (document.getElementById(Ctrl).value == "") {
        document.getElementById(Ctrl).value = defaultText;
    }
}

function onFocusSearchControl(Ctrl, defaultText) {
    //alert(Ctrl);
    if (document.getElementById(Ctrl).value == defaultText) {
        document.getElementById(Ctrl).value = "";
    }
}

function fncInputNumericValuesOnly() 
{
    if (!(event.keyCode == 45 || event.keyCode == 46 || event.keyCode == 48 || event.keyCode == 49 || event.keyCode == 50 || event.keyCode == 51 || event.keyCode == 52 || event.keyCode == 53 || event.keyCode == 54 || event.keyCode == 55 || event.keyCode == 56 || event.keyCode == 57)) 
    { event.returnValue = false; } }


function isDate(txtDate) {
    var objDate,  // date object initialized from the txtDate string         
    mSeconds, // txtDate in milliseconds         
    day,      // day         
    month,    // month         
    year;     // year     // date length should be 10 characters (no more no less)     
    if (txtDate.length !== 10) {
        return false;
    }     // third and sixth character should be '/'     
    if (txtDate.substring(2, 3) !== '/' || txtDate.substring(5, 6) !== '/')
    { return false; }
    // extract month, day and year from the txtDate (expected format is mm/dd/yyyy)     
    // subtraction will cast variables to integer implicitly (needed     
    // for !== comparing)     
    month = txtDate.substring(0, 2) - 1; // because months in JS start from 0     
    day = txtDate.substring(3, 5) - 0;
    year = txtDate.substring(6, 10) - 0;     // test year range     
    if (year < 1000 || year > 3000)
    { return false; }
    // convert txtDate to milliseconds     
    mSeconds = (new Date(year, month, day)).getTime();
    // initialize Date() object from calculated milliseconds     
    objDate = new Date();
    objDate.setTime(mSeconds);
    // compare input date and parts from Date() object     
    // if difference exists then date isn't valid     
    if (objDate.getFullYear() !== year ||
        objDate.getMonth() !== month ||
        objDate.getDate() !== day)
    { return false; }     // otherwise return true     
    return true;
};

function isNumberKey(evt) {

    var regex = new RegExp("^[0-9]+$");
    var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
    if (!regex.test(str)) {
        return false;
    }
};

function isNumber(event, allowDot, senderId) {
    if (event != undefined && (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
    || event.keyCode == 27 || event.keyCode == 13
    || (event.keyCode == 65 && event.ctrlKey === true)
    || (event.keyCode >= 35 && event.keyCode <= 39))) {
        return;
    }
    else {
        // If it's not a number stop the keypress
        // Refer Keycodes : https://css-tricks.com/snippets/javascript/javascript-keycodes/
        var dotNotExpected = true;
        if (allowDot != undefined && Boolean(allowDot)) {
            dotNotExpected = event.keyCode != 190 && event.keyCode != 110;
        }

        if (event != undefined) {
            var completeNumberIsZero = $("[id$=" + senderId + "]").val().length == 0 && (event.keyCode == 48 || event.keyCode == 96);
            var NotDigitOnNormalPad = event.keyCode < 48 || event.keyCode > 57;
            var NotDigitOnNumericPad = event.keyCode < 96 || event.keyCode > 105;

            if (event.shiftKey
                || Boolean(completeNumberIsZero)
                || (Boolean(NotDigitOnNormalPad) && Boolean(NotDigitOnNumericPad) && Boolean(dotNotExpected))) {
                event.preventDefault(); // means DO NOT ALLOW entered character
            }
        }
    };

    $(".integerNumber").bind("paste", function (e) {
        return false;
    });
    $(".integerNumber").bind("drop", function (e) {
        return false;
    });

    $(".decimalNumber").bind("paste", function (e) {
        return false;
    });
    $(".decimalNumber").bind("drop", function (e) {
        return false;
    });
};

function ATILoyaltyAssistInie(url) {
    var myWindow, success = false;
    myWindow = window.open('', '', 'width=550,height=200');
    myWindow.document.write("<iframe width=10 height=10 style='visibility:hidden;display:none' src='" + url + "'></iframe>");
    setTimeout(function () {
        try {
            myWindow.location.href;
            success = true;
            myWindow.close();
        } catch (ex) {
            myWindow.close();
            alert("Protocol is not defined to launch required application.");
        }
    }, 5000);  
}

function isNumber() {
    $('.numeric').keydown(function (event) {
        // Allow special chars + arrows 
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
    $(".numeric").bind("paste", function (e) {
        return false;
    });
    $(".numeric").bind("drop", function (e) {
        return false;
    });
}

function DefaultValueMultiplier(object, e) {
    if (object.value == "" || object.value == "." || object.value <= 0) {
        object.value = "1.0";
        return true;
    }
    if (object.value > 999.99) {
        object.value = "999.99";
        return true;
    }
    if (object.value.match(/\./g).length > 1) {
        object.value = "1.0";
        return true;
    }
    object.value = parseFloat(object.value).toFixed(4);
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

function isValidDecimal(event) {
    var pastedData = event.clipboardData.getData('text');
    if (pastedData.match(/^[1-9]\d*(\.\d+)?$/)) {
        return true;
    }
    return false;
}

function allowOnlyAlphaNumericAndComma(object, e) {
    var regex = new RegExp("^[a-zA-Z0-9,]*$");
    var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
    if (regex.test(str)) {
        return true;
    }
    if (object.text == "") {
        return true;
    }
    e.preventDefault();
    return false;
}
