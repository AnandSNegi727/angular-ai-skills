<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageFlexRule.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageFlexRule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">
       
        function set_str_date_value(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtValue.ClientID %>').focus();
            document.getElementById('<%=txtValue.ClientID %>').value = Dt.format("yyyyMMdd");
        }

    </script>

    <script type="text/javascript">
        function chkWeek(one, two) {
            if (jQuery("#" + two + ":checked").val() !== undefined) {
                jQuery("#Button" + one).css('background', 'red');
            }
            else {
                jQuery("#Button" + one).css('background', 'rgb(239, 239, 239)');
            }
            return true;
        }

        function showWeek(one) {
            jQuery("#week1").hide();
            jQuery("#week2").hide();
            jQuery("#week3").hide();
            jQuery("#week4").hide();
            jQuery("#week5").hide();
            jQuery("#week6").hide();
            jQuery("#week7").hide();
            jQuery("#week" + one).show();
        }

        //jQuery(document).ready(function () {jQuery("#Button2").css('background','red') });
        jQuery(document).ready(function () { showWeek(1); });

        var opened = false, vkb = null, text = null, insertionS = 0, insertionE = 0;

        var userstr = navigator.userAgent.toLowerCase();
        var isgecko = (userstr.indexOf('gecko') != -1) && (userstr.indexOf('applewebkit') == -1);

        function appendText(txt) {
            //var wText = txt.value;
            var wText = txt;
            var t = document.getElementById('<%=txtRule.ClientID %>');
            if (!t.disabled) {
                switch (wText) {
                    case 'BS':
                        document.getElementById("hdnBtnDelBS").value = "BS";
                        deleteAtCaret(t, getCaret(t));
                        break;
                    case 'DEL':
                        document.getElementById("hdnBtnDelBS").value = "DEL";
                        deleteAtCaret(t, getCaret(t) + 1);
                        break;
                    case 'UP': //UP

                        var insertionS = getCaret(t);

                        var insertionE = insertionS;
                        var val = t.value;
                        var prev = val.lastIndexOf("\n", insertionS) + 1;
                        var pprev = val.lastIndexOf("\n", prev - 2);
                        var next = val.indexOf("\n", insertionS);

                        if (next == -1) next = val.length;
                        var nnext = next - insertionS;

                        if (prev > next) {
                            prev = val.lastIndexOf("\n", insertionS - 1) + 1;
                            pprev = val.lastIndexOf("\n", prev - 2);
                        }

                        // number of chars in current line to the left of the caret:
                        var left = insertionS - prev;

                        // length of the prev. line:
                        var plen = prev - pprev - 1;

                        // number of chars in the prev. line to the right of the caret:
                        var right = (plen <= left) ? 1 : (plen - left);

                        var change = left + right - 1;

                        setRange(t, insertionS - change, insertionE - change);
                        t.focus();
                        break;
                    case "DOWN": //Down
                        var insertionS = getCaret(t)
                        var insertionE = insertionS;
                        val = t.value;
                        var prev = val.lastIndexOf("\n", insertionS) + 1;
                        var next = val.indexOf("\n", insertionS);
                        var pnext = val.indexOf("\n", next + 1);

                        if (next == -1) next = val.length;
                        if (pnext == -1) pnext = val.length;

                        if (pnext < next) pnext = next;

                        if (prev > next)
                            prev = val.lastIndexOf("\n", insertionS - 1) + 1;

                        // number of chars in current line to the left of the caret:
                        var left = insertionS - prev;

                        // length of the next line:
                        var nlen = pnext - next;

                        // number of chars in the next line to the left of the caret:
                        var right = (nlen <= left) ? 0 : (nlen - left - 1);

                        var change = (next - insertionS) + nlen - right;

                        setRange(t, insertionS + change - 1, insertionE + change - 1);
                        t.focus();
                        break;
                    default:
                        insertAtCaret(t, (wText == "CR" ? (window.opera ? '\r\n' : '\n') : ' ' + wText));

                        break;
                }
            }
        }
        function deleteAtCaret(ctrl, index) {

            ctrl.focus();
            if (index > 0) {
                var btnFlag = document.getElementById("hdnBtnDelBS").value;
                var tmp = (document.selection && !window.opera) ? ctrl.value.replace(/\r/g, "") : ctrl.value;
                var selectedText = GetSelectedCharLength(ctrl);
                if (ctrl.value.length == selectedText.length) {
                    ctrl.value = '';
                }
                else if (selectedText.length >= 1) {
                    if (btnFlag == "DEL") {
                        ctrl.value = ctrl.value.replace(ctrl.value.substring(index - 1, index + selectedText.length - 1), "");
                    }
                    else {
                        ctrl.value = ctrl.value.replace(ctrl.value.substring(index, index + selectedText.length), "");
                    }
                }
                else {
                    ctrl.value = tmp.substring(0, index - 1) + tmp.substring(index, tmp.length);
                }
                if (btnFlag == "BS") {
                    setRange(ctrl, index, index);
                }
                else {
                    setRange(ctrl, index - 1, index - 1);
                }
            }

        }

        function GetSelectedCharLength(ctrl) {
            var textComponent = ctrl;
            var selectedText;

            if (textComponent.selectionStart != undefined) {
                var startPos = textComponent.selectionStart;
                var endPos = textComponent.selectionEnd;
                selectedText = textComponent.value.substring(startPos, endPos)
            }
            return selectedText;
        }

        function setRange(ctrl, start, end) {
            if (ctrl.setSelectionRange) // Standard way (Mozilla, Opera, ...)
            {
                ctrl.setSelectionRange(start, end);
            }
            else // MS IE
            {
                var range;

                try {
                    range = ctrl.createTextRange();
                }
                catch (e) {
                    try {
                        range = document.body.createTextRange();
                        range.moveToElementText(ctrl);
                    }
                    catch (e) {
                        range = null;
                    }
                }

                if (!range) return;

                range.collapse(true);
                range.moveStart("character", start);
                range.moveEnd("character", end - start);
                range.select();
            }


        }
        function moveToEnd() {
            var t = document.getElementById('<%=txtRule.ClientID %>');
            if (!t.disabled) {
                setRange(t, t.value.length, t.value.length)
            }
        }
        function insertAtCaret(which, myValue) {
            myField = which
            // IE support
            if (document.selection) {
                myField.focus();

                sel = document.selection.createRange();

                sel.text = myValue;
                myField.focus();
            }
            // FF support
            else if (myField.selectionStart || myField.selectionStart == '0') {
                var startPos = myField.selectionStart;
                var endPos = myField.selectionEnd;
                var scrollTop = myField.scrollTop;
                myField.value = myField.value.substring(0, startPos) + myValue + myField.value.substring(endPos, myField.value.length);
                myField.focus();
                myField.selectionStart = startPos + myValue.length;
                myField.selectionEnd = startPos + myValue.length;
                myField.scrollTop = scrollTop;
            } else {
                myField.value += myValue;
                myField.focus();
            }
        }



        function getCaret(el) {
            if (el.selectionStart) {

                return el.selectionStart;
            } else if (document.selection) {
                if (!el.disabled) {
                    el.focus();
                }

                var r = document.selection.createRange();
                if (r == null) {
                    return 0;
                }

                var re = el.createTextRange(),
                    rc = re.duplicate();
                re.moveToBookmark(r.getBookmark());
                rc.setEndPoint('EndToStart', re);

                return rc.text.length - lineBreakCount(rc.text);
            }
            return 0;
        }
        ////
        function AddTask() {
            var task = document.getElementById('<%=GetControlId("cboTask")%>');
            if (task.value == '') {
                return;
            }
            moveToEnd();
            appendText('CR');
            appendText('Execute "' + task.value + '"');

        }
        function lineBreakCount(str) {
            /* counts \n */
            try {
                return ((str.match(/[^\n]*\n[^\n]*/gi).length));
            } catch (e) {
                return 0;
            }

        }

        function AddDaysValues() {

            var addOr = false;
            var dayExp = '';
            if (document.getElementById("chkMon").checked) {
                dayExp += getDayExp(addOr, 'M', document.getElementById("txtMonStart").value, document.getElementById("txtMonEnd").value);
                addOr = true;

            }
            if (document.getElementById("chkTue").checked) {
                dayExp += getDayExp(addOr, 'T', document.getElementById("txtTueStart").value, document.getElementById("txtTueEnd").value);
                addOr = true;
            }
            if (document.getElementById("chkWed").checked) {
                dayExp += getDayExp(addOr, 'W', document.getElementById("txtWedStart").value, document.getElementById("txtWedEnd").value);
                addOr = true;
            }
            if (document.getElementById("chkThu").checked) {
                dayExp += getDayExp(addOr, 'R', document.getElementById("txtThuStart").value, document.getElementById("txtThuEnd").value);
                addOr = true;
            }
            if (document.getElementById("chkFri").checked) {
                dayExp += getDayExp(addOr, 'F', document.getElementById("txtFriStart").value, document.getElementById("txtFriEnd").value);
                addOr = true;
            }
            if (document.getElementById("chkSat").checked) {
                dayExp += getDayExp(addOr, 'S', document.getElementById("txtSatStart").value, document.getElementById("txtSatEnd").value);
                addOr = true;
            }
            if (document.getElementById("chkSun").checked) {
                dayExp += getDayExp(addOr, 'U', document.getElementById("txtSunStart").value, document.getElementById("txtSunEnd").value);
                addOr = true;
            }
            if (dayExp != '') {
                if (dayExp.indexOf(' OR ') > 0) {
                    appendText('(' + dayExp + ')');
                } else {
                    appendText(dayExp);
                }
            }
        }

        function getDayExp(vOr, vDay, vStart, vEnd) {
            var rv = '';
            if (vOr)
                rv += ' OR ';
            rv += '(@PlayStartDay="' + vDay + '"';
            if (vStart != '')
                rv += ' AND @PlayStartTime>=' + vStart.replace(':', '');
            if (vEnd != '')
                rv += ' AND @PlayStartTime<=' + vEnd.replace(':', '');
            rv += ')';
            //rv += '(@PlayStartDay="' + vDay + '" AND @PlayStartTime>=' + vStart.replace(':', '') + ' AND @PlayStartTime<=' + vEnd.replace(':', '') + ')';

            return rv;
        }
    </script>

    <script type="text/javascript">
        function myA(a, b) {
            alert(b);
        }

        function my(ctrlType, dataType, length, isFunction) {

            alert(ctrlType);
            alert(dataType);
            alert(length);
            alert(isFunction);
        }

        function AddVariable(ctrlType, dataType, length, isFunction, prepend) {

            //            alert(ctrlType);
            //            alert(dataType);
            //            alert(length);
            //            alert(isFunction);

            var variable = document.getElementById('<%=hidVariable.ClientID%>');

            if (variable.value == '') {
                return;
            }

            var vValue = '';
            switch (ctrlType) {
                case 'C':
                    vValue = document.getElementById('<%=ddlValue.ClientID%>').value;
                    break;
                case 'T':
                    var varvalue = document.getElementById('<%=txtValue.ClientID%>');
                    vValue = varvalue.value;
                    break;
                case 'U':
                    vValue = '(' + document.getElementById('<%=ddlValue.ClientID%>').value + ') = ' + document.getElementById('<%=ddlValue2.ClientID%>').value + document.getElementById('<%=txtValue.ClientID%>').value;
                    var x = variable.value + vValue;
                    appendText(x);
                    return;
                    break;
            }

            if (getCaret(document.getElementById('<%=txtRule.ClientID%>')) == 0) {
                moveToEnd();
            }
            //if (dataType == 'S' || dataType == 'T') {
            if (dataType == "V") {
                var v = ''
                v = v + ' ' + prepend + variable.value;
                appendText(v);
            } else if (dataType == 'S') {
                var x = '';
                x = x + ' ' + prepend + variable.value;
                if (isFunction) {
                    if (vValue == '') {
                        x = x + '()';
                    } else { x = x + '(' + vValue + ')'; }
                }
                else {
                    if (vValue != '') {
                        x = x + '="' + vValue + '"';
                    }
                }
                appendText(x);
            }
            else {
                var v = ''
                v = v + ' ' + prepend + variable.value;
                if (isFunction) {
                    v = v + '(' + vValue + ')';
                }
                else {
                    if (vValue != '') {
                        v = v + '=' + vValue;
                    }
                }
                appendText(v);
            }
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstLevel1.ClientID %>');
             var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchList1() {

            var selectionEl = document.getElementById('<%= lstLevel2.ClientID %>');
             var tb = document.getElementById('<%= txtFilter1.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchList2() {

            var selectionEl = document.getElementById('<%= lstLevel3.ClientID %>');
             var tb = document.getElementById('<%= txtFilter2.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchList3() {

            var selectionEl = document.getElementById('<%= lstLevel4.ClientID %>');
             var tb = document.getElementById('<%= txtFilter3.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        

        function LaunchRewardRulePopUp(title) {
            $("#divRewardRulePopup .modal-title").html(title);
            $("#divRewardRulePopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }
    </script>

    <style type="text/css">
       
        #dvFromBucktVw select {
            width: 210px !important;
        }

    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField runat="server" ID="hdnBtnDelBS" ClientIDMode="Static" Value="" />

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Add/Edit Reward Rule</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header" style="margin-top: 0">
                                    <div class="row">
                                        <div class="col-9 text-center">
                                            <asp:Label ID="lblMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                        <div class="col-3 text-right">
                                            <asp:Button ID="btnValidate" runat="server" Text="Validate" CssClass="btn btn-sm btn-primary" OnClick="btnValidate_Click" />
                                            <asp:Button ID="btnSave" runat="server" Text="Insert" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                            <asp:ImageButton ID="btnFlexRuleCopy" runat="server" Style="margin-bottom: -10px;" ImageUrl="~/Images/icon-copy.png" OnClick="btnFlexRuleCopy_Click" ToolTip="Copy" />
                                        </div>
                                    </div>
                                </div>

                                <div class="card-body">
                                    <div class="row form-group">

                                        <div class="col-3 col-md-3">
                                            <asp:Label ID="lblRuleName" Text="Name" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtRuleName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <asp:Label ID="lblRuleDescription" Text="Description" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtRuleDescription" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col-2 col-md-2">
                                            <asp:Label ID="Label23" Text="Status" runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>

                                        </div>
                                        <div class="col mt-3">
                                            <input id="Button1" type="button" value="M" onclick="showWeek(1)" class="btnWeek" />
                                            <input id="Button2" type="button" value="T" onclick="showWeek(2)" class="btnWeek" />
                                            <input id="Button3" type="button" value="W" onclick="showWeek(3)" class="btnWeek" />
                                            <input id="Button4" type="button" value="Th" onclick="showWeek(4)" class="btnWeek" />
                                            <input id="Button5" type="button" value="F" onclick="showWeek(5)" class="btnWeek" />
                                            <input id="Button6" type="button" value="Sa" onclick="showWeek(6)" class="btnWeek" />
                                            <input id="Button7" type="button" value="Su" onclick="showWeek(7)" class="btnWeek" />
                                            <input type="button" id="btnAddDays" value="+" tabindex="24" onclick="AddDaysValues();" class="btnWeek" />
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-3 col-md-3">
                                            <span>From</span>
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtRuleFrom" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span>To</span>
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtRuleTo" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-2 pt-2">
                                            <div class="row">
                                                <div class="col">
                                                    <asp:CheckBox ID="chkCombinable" runat="server" Text="Combinable" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col">
                                                    <asp:CheckBox ID="chkBaseRule" runat="server" Text="Base Rule" />
                                                </div>
                                            </div>
                                        </div>


                                        <div class="col col-md">
                                            <asp:Panel ID="pnlWeek" runat="server">
                                                <div>
                                                    <div id="week1" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkMon" onclick="chkWeek(1, 'chkMon')" />
                                                            <asp:Label ID="Label1" Text="Mon" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label2" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtMonStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label3" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtMonEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div id="week2" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkTue" onclick="chkWeek(2, 'chkTue')" />
                                                            <asp:Label ID="Label4" Text="Tue" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label5" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtTueStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label6" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtTueEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div id="week3" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkWed" onclick="chkWeek(3, 'chkWed')" />
                                                            <asp:Label ID="Label7" Text="Wed" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label8" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtWedStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label9" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtWedEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div id="week4" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkThu" onclick="chkWeek(4, 'chkThu')" />
                                                            <asp:Label ID="Label10" Text="Thu" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label11" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtThuStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label12" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtThuEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div id="week5" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkFri" onclick="chkWeek(5, 'chkFri')" />
                                                            <asp:Label ID="Label13" Text="Fri" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label14" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtFriStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label15" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtFriEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div id="week6" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkSat" onclick="chkWeek(6, 'chkSat')" />
                                                            <asp:Label ID="Label16" Text="Sat" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label17" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtSatStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label18" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtSatEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div id="week7" class="row">
                                                        <div class="col-3 col-md-3 pt-4">
                                                            <input type="checkbox" id="chkSun" onclick="chkWeek(7, 'chkSun')" />
                                                            <asp:Label ID="Label19" Text="Sun" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label20" Text="From" runat="server"></asp:Label>
                                                            <input type="text" id="txtSunStart" class="form-control form-control-sm" />
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label21" Text="To" runat="server"></asp:Label>
                                                            <input type="text" id="txtSunEnd" class="form-control form-control-sm" />
                                                        </div>
                                                    </div>
                                                    <div>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Rule Criteria</h3>
                                    <div class="card-tools">
                                        <ul class="nav nav-pills">
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnPre" runat="server" CssClass="nav-link" Text="Pre-Action" OnClick="btnPre_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnRule" runat="server" CssClass="nav-link" Text="Rule" OnClick="btnRule_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnPost" runat="server" CssClass="nav-link" Text="Post-Action" OnClick="btnPost_Click" />
                                            </li>
                                        </ul>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 250px;">
                                    <div class="row form-group">
                                        <div class="col">
                                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                            <asp:ListBox ID="lstLevel1" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                                Style="height: 230px; border-top: none;" OnSelectedIndexChanged="lstLevel1_SelectedIndexChanged">
                                                <asp:ListItem>Property</asp:ListItem>
                                                <asp:ListItem>Player</asp:ListItem>
                                                <asp:ListItem>Gaming</asp:ListItem>
                                            </asp:ListBox>
                                        </div>

                                        <div class="col">
                                            <asp:TextBox ID="txtFilter1" TextMode="Search" onkeyup="SearchList1()" onsearch="SearchList1()" runat="server" placeholder="Search"
                                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                            <asp:ListBox ID="lstLevel2" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                                Style="height: 230px; border-top: none;" OnSelectedIndexChanged="lstLevel2_SelectedIndexChanged"></asp:ListBox>
                                        </div>

                                        <div class="col">
                                            <asp:TextBox ID="txtFilter2" TextMode="Search" onkeyup="SearchList2()" onsearch="SearchList2()" runat="server" placeholder="Search"
                                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                            <asp:ListBox ID="lstLevel3" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                                Style="height: 230px; border-top: none;" OnSelectedIndexChanged="lstLevel3_SelectedIndexChanged"></asp:ListBox>
                                        </div>

                                        <div class="col">
                                            <asp:TextBox ID="txtFilter3" TextMode="Search" onkeyup="SearchList3()" onsearch="SearchList3()" runat="server" placeholder="Search"
                                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                            <asp:ListBox ID="lstLevel4" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                                Style="height: 230px; border-top: none;" OnSelectedIndexChanged="lstLevel4_SelectedIndexChanged"></asp:ListBox>
                                        </div>

                                        <div class="col">
                                            <asp:TextBox ID="txtRule" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Columns="10" Rows="12" TabIndex="27">
                                            </asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Parameters</h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddCtrlValue" runat="server" CssClass="btn btn-tool bg-info" ToolTip="ADD" OnClientClick="return false;" Visible="false" EnableViewState="false">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <asp:Panel ID="pnlCtrl" runat="server" EnableViewState="false" CssClass="row">
                                                <div class="col-5 col-md-5">
                                                    <asp:Label ID="lblVariable" runat="server"></asp:Label>
                                                    <div id="dvFromBucktVw">
                                                        <asp:UpdatePanel ID="updBuckt" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="ddlValue" CssClass="form-control form-control-sm searchable" Visible="false" runat="server"></asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                    <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtValue" runat="server" CssClass="form-control form-control-sm datetimepicker-input" Visible="false"></asp:TextBox>
                                                        <div id="imgValue" runat="server" visible="false" class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <asp:Panel ID="pnlValue2" CssClass="col col-md" runat="server" Visible="false">
                                                    <asp:Label ID="Label22" runat="server" Text="Adjustment Type"></asp:Label>
                                                    <asp:DropDownList ID="ddlValue2" runat="server" CssClass="form-comtrol form-control-sm">
                                                        <asp:ListItem Text="Credit" Value=""></asp:ListItem>
                                                        <asp:ListItem Text="Debit" Value="-"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </asp:Panel>

                                                <asp:HiddenField ID="hidVariable" runat="server" />
                                            </asp:Panel>
                                        </div>
                                        <div class="col-3 col-md-3">
                                        </div>

                                        <div class="col-3 col-md-3">
                                            <asp:Panel ID="pnlOperator" runat="server">
                                                <input type="image" src="Images/Flex/buttonFlexGT.png" onclick="appendText('>'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexGE.png" onclick="appendText('>='); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexLT.png" onclick="appendText('<'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexLE.png" onclick="appendText('<='); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlex=.png" onclick="appendText('='); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlex(.png" onclick="appendText('('); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlex).png" onclick="appendText(')'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexAnd.png" onclick="appendText('AND'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexOr.png" onclick="appendText('OR'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexNot.png" onclick="appendText('NOT'); return false;" class="GoLeft" />
                                                <asp:ImageButton ID="btnRefresh" runat='server'
                                                    ImageUrl="~/Images/Flex/buttonFlexRefresh.png" AlternateText="Refresh" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexPlus.png" onclick="appendText('+'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexMinus.png" onclick="appendText('-'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlex_divide.png" onclick="appendText('/'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlex_aster.png" onclick="appendText('*'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexUp.png" onclick="appendText('UP'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexDown.png" onclick="appendText('DOWN'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexReturn.png" onclick="appendText('CR'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexLeft.png" width="41" onclick="appendText('BS'); return false;" class="GoLeft" />
                                                <input type="image" src="Images/Flex/buttonFlexDelete.png" onclick="appendText('DEL'); return false;" class="GoLeft" />
                                            </asp:Panel>
                                        </div>
                                    </div>

                                </div>


                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="WFull HFull">


        <div class="SubHeader RevColor H26">
            <%-- <span class="GoLeft">Add/Edit Reward Rule</span> --%>
            <span class="GoRight CopyButtonBackGround" id ="spanFlexRuleCopy" runat="server">
              <%-- <asp:ImageButton ID="btnFlexRuleCopy" runat="server" ImageUrl="~/Images/icon-copy.png" OnClick="btnFlexRuleCopy_Click" ToolTip = "Copy"/> --%>
            </span>
        </div>

        <%-- <asp:Panel ID="pnlFlexMain" runat="server" CssClass="GoLeft" style="width:460px; height:90px; padding:5px;"> --%>
        <%--     <asp:Label ID="lblRuleName" Text="Name" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label> --%>
        <%--     <asp:TextBox ID="txtRuleName" runat="server" CssClass="GoLeft" style="width:300px;"></asp:TextBox> --%>
        <%-- --%>
        <%--     <div class="NewLine H5"></div> --%>
        <%--     <asp:Label ID="lblRuleDescription" Text="Description" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label> --%>
        <%--     <asp:TextBox ID="txtRuleDescription" runat="server" CssClass="GoLeft" style="width:300px;"></asp:TextBox> --%>
        <%--     <div class="NewLine H5"></div> --%>
        <%--     <asp:Label ID="lblRuleFrom" Text="From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label> --%>
        <%--     <asp:TextBox ID="txtRuleFrom" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox> --%>
        <%--         <img id="img1" runat="server" onclick="javascript:ShowCalendar(1);" alt="" --%>
        <%--                                         src="~/Images/calendar_icon.png"  --%>
        <%--                                         style="float:left; width: 20px;height: 20px; vertical-align:middle; " /> --%>
        <%--                                         <ig:WebMonthCalendar ID="calFrom" runat="server"  --%>
        <%--                                         ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True"  --%>
        <%--                                         EnableWeekNumbers="true" EnableYearDropDown="True"  --%>
        <%--                                         StyleSetName="Default" Width = "130px"> --%>
        <%--                                         <clientevents selectionchanged="set_str_date_from" /></ig:WebMonthCalendar> --%>
        <%--     <asp:Label ID="lblRuleTo" Text="To" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label> --%>
        <%--     <asp:TextBox ID="txtRuleTo" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox> --%>
        <%--         <img id="img2" runat="server" onclick="javascript:ShowCalendar(2);"  --%>
        <%--                                         src="~/Images/calendar_icon.png" alt="" --%>
        <%--                                         style="float:left; width: 20px;height: 20px; vertical-align:middle; " /> --%>
        <%--                                         <ig:WebMonthCalendar ID="calTo" runat="server"  --%>
        <%--                                         ChangeMonthToDateClicked="true" CssClass="calendar GoLeftCalender" EnableMonthDropDown="True"  --%>
        <%--                                         EnableWeekNumbers="true" EnableYearDropDown="True"  --%>
        <%--                                         StyleSetName="Default" Width = "130px"> --%>
        <%--                                         <clientevents selectionchanged="set_str_date_to" /></ig:WebMonthCalendar> --%>
        <%--     <asp:CheckBox ID="chkCombinable" runat="server" Text="Combinable" /> --%>
        <%-- </asp:Panel> --%>

        <%-- <asp:Panel ID="pnlWeek" runat="server" CssClass="GoLeft" style="width:240px;height:55px; border:0px solid #333333; margin-top:5px;"> --%>
        <%--     <input id="Button1" type="button" value="M" onclick="showWeek(1)" class="btnWeek" /> --%>
        <%--     <input id="Button2" type="button" value="T" onclick="showWeek(2)" class="btnWeek"  /> --%>
        <%--     <input id="Button3" type="button" value="W" onclick="showWeek(3)" class="btnWeek"  /> --%>
        <%--     <input id="Button4" type="button" value="Th" onclick="showWeek(4)" class="btnWeek"  /> --%>
        <%--     <input id="Button5" type="button" value="F" onclick="showWeek(5)" class="btnWeek"  /> --%>
        <%--     <input id="Button6" type="button" value="Sa" onclick="showWeek(6)" class="btnWeek"  /> --%>
        <%--     <input id="Button7" type="button" value="Su" onclick="showWeek(7)" class="btnWeek"  /> --%>
        <%--     <input type="button" id="btnAddDays" value="+" tabindex="24" onclick="AddDaysValues();"  class="btnWeek" /> --%>
        <%--     <div class="P4"> --%>
        <%--         <div id="week1"> --%>
        <%--             <asp:Label ID="Label1" CssClass="GoLeft TextRight W20" Text="Mon" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkMon"  class="GoLeft" onclick="chkWeek(1, 'chkMon')" /> --%>
        <%--             <asp:Label ID="Label2" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtMonStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label3" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtMonEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div id="week2"> --%>
        <%--             <asp:Label ID="Label4" CssClass="GoLeft TextRight W20" Text="Tue" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkTue"  class="GoLeft" onclick="chkWeek(2, 'chkTue')" /> --%>
        <%--             <asp:Label ID="Label5" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtTueStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label6" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtTueEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div id="week3"> --%>
        <%--             <asp:Label ID="Label7" CssClass="GoLeft TextRight W20" Text="Wed" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkWed"  class="GoLeft" onclick="chkWeek(3, 'chkWed')" /> --%>
        <%--             <asp:Label ID="Label8" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtWedStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label9" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtWedEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div id="week4"> --%>
        <%--             <asp:Label ID="Label10" CssClass="GoLeft TextRight W20" Text="Thu" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkThu"  class="GoLeft" onclick="chkWeek(4, 'chkThu')" /> --%>
        <%--             <asp:Label ID="Label11" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtThuStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label12" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtThuEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div id="week5"> --%>
        <%--             <asp:Label ID="Label13" CssClass="GoLeft TextRight W20" Text="Fri" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkFri"  class="GoLeft" onclick="chkWeek(5, 'chkFri')" /> --%>
        <%--             <asp:Label ID="Label14" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtFriStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label15" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtFriEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div id="week6"> --%>
        <%--             <asp:Label ID="Label16" CssClass="GoLeft TextRight W20" Text="Sat" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkSat"  class="GoLeft" onclick="chkWeek(6, 'chkSat')" /> --%>
        <%--             <asp:Label ID="Label17" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtSatStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label18" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtSatEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div id="week7"> --%>
        <%--             <asp:Label ID="Label19" CssClass="GoLeft TextRight W20" Text="Sun" runat="server"></asp:Label> --%>
        <%--             <input type="checkbox" id="chkSun"  class="GoLeft" onclick="chkWeek(7, 'chkSun')" /> --%>
        <%--             <asp:Label ID="Label20" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtSunStart" class="GoLeft W50" />&nbsp; --%>
        <%--             <asp:Label ID="Label21" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label> --%>
        <%--             <input type="text" id="txtSunEnd" class="GoLeft W50" /> --%>
        <%--         </div> --%>
        <%--         <div> --%>
        <%--             <asp:Label ID="Label23" Text="Status" runat="server" CssClass="GoLeft TextLeft" style="width:40px;padding-top:5px !important"></asp:Label> --%>
        <%--             <asp:DropDownList ID="ddlStatus" runat="server" CssClass="GoLeft H22" style="width:150px;"></asp:DropDownList> --%>
        <%--             <asp:CheckBox ID="chkBaseRule" class="GoLeft" runat="server" Text="Base Rule" /> --%>
        <%--         </div> --%>
        <%--      </div> --%>
        <%-- </asp:Panel> --%>

        <div class="NewLine"></div>

        <%-- <div class="SubHeader RevColor H26 mrgn-top10px" style="height:31px";> --%>
        <%--     <div class="GoLeft" style="width:380px; padding-top:2px;"> --%>
        <%--     <span class="TextLeft W350 GoLeft">Rule Criteria</span> --%>
        <%--     </div> --%>
        <%--      <asp:Button style="float:left; padding-top:0px; padding-right:0px; " ID="btnPre" runat="server" Text="Pre-Action" CssClass="btn small" onclick="btnPre_Click" /> --%>
        <%--      <asp:Button style="float:left; padding-top:0px; padding-right:0px; "  ID="btnRule" runat="server"  Text="Rule" CssClass="btn small" onclick="btnRule_Click" /> --%>
        <%--      <asp:Button style="float:left; padding-top:0px; padding-right:0px; "  ID="btnPost" runat="server"  Text="Post-Action" CssClass="btn small" onclick="btnPost_Click" /> --%>
        <%-- </div> --%>
        <%-- --%>
        <%-- <asp:ListBox ID="lstLevel1" runat="server" CssClass="GoLeft WRuleLst HRuleLst" Width="100px" --%>
        <%--         AutoPostBack="True" onselectedindexchanged="lstLevel1_SelectedIndexChanged"> --%>
        <%--     <asp:ListItem>Property</asp:ListItem> --%>
        <%--     <asp:ListItem>Player</asp:ListItem> --%>
        <%--     <asp:ListItem>Gaming</asp:ListItem> --%>
        <%-- </asp:ListBox> --%>
        <%-- --%>
        <%-- <asp:ListBox ID="lstLevel2" runat="server" Width="170px" CssClass="GoLeft WRuleLst HRuleLst" --%>
        <%--         AutoPostBack="True" onselectedindexchanged="lstLevel2_SelectedIndexChanged"> --%>
        <%-- </asp:ListBox> --%>
        <%-- --%>
        <%-- <asp:ListBox ID="lstLevel3" runat="server" CssClass="GoLeft WRuleLst HRuleLst" Width="130px" --%>
        <%--         AutoPostBack="True" onselectedindexchanged="lstLevel3_SelectedIndexChanged"> --%>
        <%-- </asp:ListBox> --%>
        <%-- --%>
        <%-- <asp:ListBox ID="lstLevel4" runat="server" CssClass="GoLeft WRuleLst HRuleLst"  --%>
        <%--         AutoPostBack="True" onselectedindexchanged="lstLevel4_SelectedIndexChanged"> --%>
        <%-- </asp:ListBox> --%>
        <%-- <asp:TextBox ID="txtRule" runat="server" CssClass="GoLeft HRuleLst BorderNone" Width="228" Height="151" TextMode="MultiLine" Columns="28" Rows="8" TabIndex="27"> --%>
        <%-- </asp:TextBox> --%>
        <%-- --%>
        <%-- --%>
        <%-- <div class=" NewLine SubHeader RevColor H26"> --%>
        <%--     <div class="GoLeft" style="width:300px;"> --%>
        <%--     <span class="GoLeft">Parameters</span> --%>
        <%--         <asp:ImageButton ID="btnAddCtrlValue" style="float:right;" --%>
        <%--              ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px"  --%>
        <%--              runat="server" Text="ADD" OnClientClick="return false;" Visible="false" EnableViewState="false" /> --%>
        <%--     </div> --%>
        <%-- </div> --%>
        <%-- --%>
        <%-- <asp:Panel ID="pnlCtrl" runat="server" EnableViewState="false" CssClass="GoLeft W350 HRuleCommand"> --%>
        <%--     <asp:HiddenField ID="hidVariable" runat="server" /> --%>
        <%--     <div><asp:Label ID="lblVariable" runat="server" CssClass="W200"></asp:Label></div> --%>
        <%--     <div> --%>
        <%--          <div id="dvFromBucktVw"> --%>
        <%--             <asp:UpdatePanel ID="updBuckt" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false"> --%>
        <%--                 <ContentTemplate> --%>
        <%--                      <asp:DropDownList ID="ddlValue" CssClass="setDropDownHeight" Visible="false" Style="background: white;" runat="server"></asp:DropDownList> --%>
        <%--                 </ContentTemplate> --%>
        <%--             </asp:UpdatePanel> --%>
        <%--         </div> --%>
        <%--         <asp:TextBox ID="txtValue" runat="server" CssClass="W100" Visible="false"></asp:TextBox> --%>
        <%--         <img id="imgValue" runat="server" visible="false" onclick="javascript:ShowCalendar(3);"  --%>
        <%--                                         src="~/Images/calendar_icon.png" alt="" --%>
        <%--                                         style="width: 20px;height: 20px; vertical-align:middle; " /> --%>
        <%--                                         <ig:WebMonthCalendar ID="calValue" runat="server"  --%>
        <%--                                         ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True"  --%>
        <%--                                         EnableWeekNumbers="true" EnableYearDropDown="True"  --%>
        <%--                                         StyleSetName="Default" Width = "130px"> --%>
        <%--                                         <clientevents selectionchanged="set_str_date_value" /></ig:WebMonthCalendar> --%>
        <%-- --%>
        <%--         <asp:Panel ID="pnlValue2" runat="server" Visible="false"> --%>
        <%--             <div><asp:Label ID="Label22" runat="server" CssClass="W200" Text="Adjustment Type"></asp:Label></div> --%>
        <%--             <asp:DropDownList ID="ddlValue2" runat="server" CssClass="W200 H22"> --%>
        <%--                 <asp:ListItem Text="Credit" Value=""></asp:ListItem> --%>
        <%--                 <asp:ListItem Text="Debit" Value="-"></asp:ListItem> --%>
        <%--             </asp:DropDownList> --%>
        <%--         </asp:Panel> --%>
        <%--     </div> --%>
        <%--         <asp:Label ID="lblMessage" runat="server" ></asp:Label> --%>
        <%-- </asp:Panel> --%>
        <%-- --%>
        <%-- <asp:Panel ID="pnlCommand" runat="server" CssClass=" GoRight mrgn-btm10px" style="width:112px;"> --%>
        <%--      <asp:ImageButton style=" float:left"  --%>
        <%--             ID="btnSave" runat="server"  --%>
        <%--             ImageUrl="~/Images/Flex/buttonFlexInsert.png" onclick="btnSave_Click" /> --%>
        <%--      <asp:ImageButton style=" float:left"  --%>
        <%--             ID="btnValidate" runat="server"  --%>
        <%--             ImageUrl="~/Images/Flex/buttonFlexValidate.png"  --%>
        <%--             onclick="btnValidate_Click" /> --%>
        <%--      <asp:ImageButton style=" float:left"  --%>
        <%--             ID="btnCancel" runat="server"  --%>
        <%--             ImageUrl="~/Images/Flex/buttonFlexCancel.png" onclick="btnCancel_Click"  /> --%>
        <%-- --%>
        <%-- </asp:Panel> --%>
        <%-- --%>
        <%-- <asp:Panel ID="pnlOperator" runat="server" CssClass="GoRight HRuleCommand" style="width:205px;"> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexGT.png" onclick="appendText('>'); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexGE.png" onclick="appendText('>='); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexLT.png" onclick="appendText('<'); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexLE.png" onclick="appendText('<='); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlex=.png" onclick="appendText('='); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlex(.png" onclick="appendText('('); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlex).png" onclick="appendText(')'); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexAnd.png" onclick="appendText('AND'); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexOr.png" onclick="appendText('OR'); return false;" class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexNot.png" onclick="appendText('NOT'); return false;" class="GoLeft" /> --%>
        <%--     <asp:ImageButton ID="btnRefresh" runat='server'  --%>
        <%--         ImageUrl="~/Images/Flex/buttonFlexRefresh.png" AlternateText="Refresh"  class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexPlus.png" onclick="appendText('+'); return false;"  class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexMinus.png" onclick="appendText('-'); return false;"  class="GoLeft" /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlex_divide.png" onclick="appendText('/'); return false;" class="GoLeft"  /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlex_aster.png" onclick="appendText('*'); return false;" class="GoLeft"  /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexUp.png" onclick="appendText('UP'); return false;" class="GoLeft"  /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexDown.png" onclick="appendText('DOWN'); return false;" class="GoLeft"  /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexReturn.png" onclick="appendText('CR'); return false;" class="GoLeft"  /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexLeft.png" width="41" onclick="appendText('BS'); return false;" class="GoLeft"  /> --%>
        <%--     <input type="image" src="Images/Flex/buttonFlexDelete.png" onclick="appendText('DEL'); return false;" class="GoLeft"  /> --%>
        <%-- </asp:Panel> --%>
        <div class="NewLine"></div>
        <asp:HiddenField ID="hidRuleID" runat="server" />
        <asp:HiddenField ID="hidRuleName" runat="server" />
        <asp:HiddenField ID="hidPre" runat="server" />
        <asp:HiddenField ID="hidRule" runat="server" />
        <asp:HiddenField ID="hidPost" runat="server" />
        <asp:HiddenField ID="hidCurrent" runat="server" />
        <asp:HiddenField ID="hidParentRuleID" runat="server" />
    </div>

    <div id="divRewardRulePopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Manage Rewards Rules</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                    </div>

                    <div class="row">
                        <div class="form-group col-12 col-md-12 text-bold">
                            <asp:Label ID="lblConfirmText" runat="server"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnNo" Text="No" runat="server" OnClick="btnNo_OnClick" />
                            <asp:Button CssClass="btn btn-sm btn-info" ID="btnConfirm" Text="Yes" runat="server" OnClick="btnYes_OnClick" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
