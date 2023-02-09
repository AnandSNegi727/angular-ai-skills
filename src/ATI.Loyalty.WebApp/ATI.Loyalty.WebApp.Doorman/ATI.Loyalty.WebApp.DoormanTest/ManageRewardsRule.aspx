<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageRewardsRule.aspx.cs" Inherits="DoormanTest.ManageRewardsRule" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function ShowCalendar(x) {
            var cal;
            switch (x) {
                case 1:
                    cal=document.getElementById('<%= calFrom.ClientID%>');
                    break;
                case 2:
                    cal = document.getElementById('<%= calTo.ClientID%>');
                    break;
            }
            if (cal.style.display == 'block') {
               cal.style.display = 'none';
            }
            else {
                cal.style.display = 'block';
            }
        }

        function set_str_date_from(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtRuleFrom.ClientID %>').focus();
            document.getElementById('<%=txtRuleFrom.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=calFrom.ClientID%>').style.display = 'none';
        }
        function set_str_date_to(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtRuleTo.ClientID %>').focus();
            document.getElementById('<%=txtRuleTo.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=calTo.ClientID%>').style.display = 'none';
        }    </script>

    <script type="text/javascript">
        function chkWeek(one, two) {
            if (jQuery("#" + two + ":checked").val() !== undefined) {
                jQuery("#Button" + one).css('background', 'red');
            }
            else {
                jQuery("#Button" + one).css('background', '#333333');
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
            jQuery("#week"+one).show(); 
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
                        deleteAtCaret(t, getCaret(t));
                        break;
                    case 'DEL':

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
                var tmp = (document.selection && !window.opera) ? ctrl.value.replace(/\r/g, "") : ctrl.value;

                ctrl.value = tmp.substring(0, index - 1) + tmp.substring(index, tmp.length);

                setRange(ctrl, index - 1, index - 1);
            }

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
            rv += '(PlayStartDay="' + vDay + '"';
            if (vStart != '')
                rv += ' AND PlayStartTime>=' + vStart.replace(':', '');
            if (vEnd != '')
                rv += ' AND PlayStartTime<=' + vEnd.replace(':', '');
            rv += ')';
            //rv += '(@PlayStartDay="' + vDay + '" AND @PlayStartTime>=' + vStart.replace(':', '') + ' AND @PlayStartTime<=' + vEnd.replace(':', '') + ')';

            return rv;
        }
    </script>
    <script type="text/javascript">
        function myA(a,b) {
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
            if (dataType == 'S') {
                var x = '';
                x = x + ' ' + prepend + variable.value;
                if (isFunction) {
                    if (vValue == '') {
                        x = x + '()';
                    } else
                    { x = x + '(' + vValue + ')'; }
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
    
        </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
<div class="WFull HFull" >


<div class="SubHeader RevColor H26">
    <span>Add/Edit Rewards Rule</span>
</div>
<asp:Panel ID="pnlRewardsMain" runat="server" CssClass="GoLeft" style="width:460px; height:90px; padding:5px;">
    <asp:Label ID="lblRuleName" Text="Name" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRuleName" runat="server" CssClass="GoLeft" style="width:300px;"></asp:TextBox>
    
    <div class="NewLine H5"></div>
    <asp:Label ID="lblRuleDescription" Text="Description" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRuleDescription" runat="server" CssClass="GoLeft" style="width:300px;"></asp:TextBox>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblRuleFrom" Text="From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtRuleFrom" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
        <img id="img1" runat="server" onclick="javascript:ShowCalendar(1);" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:left; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="calFrom" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date_from" /></ig:WebMonthCalendar>
    <asp:Label ID="lblRuleTo" Text="To" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtRuleTo" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
        <img id="img2" runat="server" onclick="javascript:ShowCalendar(2);" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:left; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="calTo" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date_to" /></ig:WebMonthCalendar>
    <asp:CheckBox ID="chkCombinable" runat="server" Text="Combinable" />
</asp:Panel>

<asp:Panel ID="pnlWeek" runat="server" CssClass="GoLeft" style="width:240px;height:55px; border:0px solid #333333; margin-top:5px;">
    <input id="Button1" type="button" value="M" onclick="showWeek(1)" class="btnWeek" />
    <input id="Button2" type="button" value="T" onclick="showWeek(2)" class="btnWeek"  />
    <input id="Button3" type="button" value="W" onclick="showWeek(3)" class="btnWeek"  />
    <input id="Button4" type="button" value="Th" onclick="showWeek(4)" class="btnWeek"  />
    <input id="Button5" type="button" value="F" onclick="showWeek(5)" class="btnWeek"  />
    <input id="Button6" type="button" value="Sa" onclick="showWeek(6)" class="btnWeek"  />
    <input id="Button7" type="button" value="Su" onclick="showWeek(7)" class="btnWeek"  />
    <input type="button" id="btnAddDays" value="+" tabindex="24" onclick="AddDaysValues();"  class="btnWeek" />
    <div class="P4">
        <div id="week1">
            <asp:Label ID="Label1" CssClass="GoLeft TextRight W20" Text="Mon" runat="server"></asp:Label>
            <input type="checkbox" id="chkMon"  class="GoLeft" onclick="chkWeek(1,'chkMon')" />
            <asp:Label ID="Label2" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtMonStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label3" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtMonEnd" class="GoLeft W50" />
        </div>
        <div id="week2">
            <asp:Label ID="Label4" CssClass="GoLeft TextRight W20" Text="Tue" runat="server"></asp:Label>
            <input type="checkbox" id="chkTue"  class="GoLeft" onclick="chkWeek(2,'chkTue')" />
            <asp:Label ID="Label5" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtTueStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label6" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtTueEnd" class="GoLeft W50" />
        </div>
        <div id="week3">
            <asp:Label ID="Label7" CssClass="GoLeft TextRight W20" Text="Wed" runat="server"></asp:Label>
            <input type="checkbox" id="chkWed"  class="GoLeft" onclick="chkWeek(3,'chkWed')" />
            <asp:Label ID="Label8" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtWedStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label9" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtWedEnd" class="GoLeft W50" />
        </div>
        <div id="week4">
            <asp:Label ID="Label10" CssClass="GoLeft TextRight W20" Text="Thu" runat="server"></asp:Label>
            <input type="checkbox" id="chkThu"  class="GoLeft" onclick="chkWeek(4,'chkThu')" />
            <asp:Label ID="Label11" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtThuStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label12" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtThuEnd" class="GoLeft W50" />
        </div>
        <div id="week5">
            <asp:Label ID="Label13" CssClass="GoLeft TextRight W20" Text="Fri" runat="server"></asp:Label>
            <input type="checkbox" id="chkFri"  class="GoLeft" onclick="chkWeek(5,'chkFri')" />
            <asp:Label ID="Label14" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtFriStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label15" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtFriEnd" class="GoLeft W50" />
        </div>
        <div id="week6">
            <asp:Label ID="Label16" CssClass="GoLeft TextRight W20" Text="Sat" runat="server"></asp:Label>
            <input type="checkbox" id="chkSat"  class="GoLeft" onclick="chkWeek(6,'chkSat')" />
            <asp:Label ID="Label17" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtSatStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label18" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtSatEnd" class="GoLeft W50" />
        </div>
        <div id="week7">
            <asp:Label ID="Label19" CssClass="GoLeft TextRight W20" Text="Sun" runat="server"></asp:Label>
            <input type="checkbox" id="chkSun"  class="GoLeft" onclick="chkWeek(7,'chkSun')" />
            <asp:Label ID="Label20" CssClass="GoLeft TextRight W40" Text="From" runat="server"></asp:Label>
            <input type="text" id="txtSunStart" class="GoLeft W50" />&nbsp;
            <asp:Label ID="Label21" CssClass="GoLeft TextRight W20" Text="To" runat="server"></asp:Label>
            <input type="text" id="txtSunEnd" class="GoLeft W50" />
        </div>
        <div>
            <asp:Label ID="Label23" Text="Status" runat="server" CssClass="GoLeft TextLeft" style="width:40px;"></asp:Label>
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="GoLeft H22" style="width:150px;"></asp:DropDownList>
            <asp:CheckBox ID="chkBaseRule" class="GoLeft" runat="server" Text="Base Rule" />
        </div>
     </div>
</asp:Panel>

<div class="NewLine"></div>

<div class="SubHeader RevColor H26" style="height:31px";>
    <div class="GoLeft" style="width:380px; padding-top:0px;">
    <span class="TextLeft W350">Rule Criteria</span>
    </div>
        <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
            ID="btnPre" runat="server" 
            ImageUrl="~/Images/Rewards/buttonRewardsPreAction.png" 
        onclick="btnPre_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
            ID="btnRule" runat="server" 
            ImageUrl="~/Images/Rewards/ButtonRewardsRule.png" onclick="btnRule_Click" />
     <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
            ID="btnPost" runat="server" 
            ImageUrl="~/Images/Rewards/ButtonRewardsPostAction.png" 
        onclick="btnPost_Click" />
</div>


<asp:ListBox ID="lstLevel1" runat="server" CssClass="GoLeft WRuleLst HRuleLst" 
        AutoPostBack="True" onselectedindexchanged="lstLevel1_SelectedIndexChanged">
    <asp:ListItem>Property</asp:ListItem>
    <asp:ListItem>Player</asp:ListItem>
    <asp:ListItem>Gaming</asp:ListItem>
</asp:ListBox>
<asp:ListBox ID="lstLevel2" runat="server" CssClass="GoLeft WRuleLst HRuleLst" 
        AutoPostBack="True" onselectedindexchanged="lstLevel2_SelectedIndexChanged">
</asp:ListBox>
<asp:ListBox ID="lstLevel3" runat="server" CssClass="GoLeft WRuleLst HRuleLst" 
        AutoPostBack="True" onselectedindexchanged="lstLevel3_SelectedIndexChanged">
</asp:ListBox>
<asp:ListBox ID="lstLevel4" runat="server" CssClass="GoLeft WRuleLst HRuleLst" 
        AutoPostBack="True" onselectedindexchanged="lstLevel4_SelectedIndexChanged">
</asp:ListBox>
<asp:TextBox ID="txtRule" runat="server" CssClass="GoLeft HRuleLst" Width="232" TextMode="MultiLine" Columns="28" Rows="8" TabIndex="27">
</asp:TextBox>


<div class=" NewLine SubHeader RevColor H26">
    <div class="GoLeft" style="width:300px;">
    <span>Parameters</span>
        <asp:ImageButton ID="btnAddCtrlValue" style="float:right;"
             ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
             runat="server" Text="ADD" OnClientClick="return false;" Visible="false" EnableViewState="false" />
    </div>
</div>

<asp:Panel ID="pnlCtrl" runat="server" EnableViewState="false" CssClass="GoLeft W350 HRuleCommand">
    <asp:HiddenField ID="hidVariable" runat="server" />
    <div><asp:Label ID="lblVariable" runat="server" CssClass="W200"></asp:Label></div>
    <div>
        <asp:DropDownList ID="ddlValue" runat="server" CssClass="W200 H22" Visible=false></asp:DropDownList>
        <asp:TextBox ID="txtValue" runat="server" CssClass="W100" Visible=false></asp:TextBox>
        <asp:Panel ID="pnlValue2" runat="server" Visible="false">
            <div><asp:Label ID="Label22" runat="server" CssClass="W200" Text="Adjustment Type"></asp:Label></div>
            <asp:DropDownList ID="ddlValue2" runat="server" CssClass="W200 H22">
                <asp:ListItem Text="Credit" Value=""></asp:ListItem>
                <asp:ListItem Text="Debit" Value="-"></asp:ListItem>
            </asp:DropDownList>
        </asp:Panel>
    </div>
        <asp:Label ID="lblMessage" runat="server" ></asp:Label>
</asp:Panel>

<asp:Panel ID="pnlCommand" runat="server" CssClass=" GoRight HRuleCommand" style="width:120px;">
     <asp:ImageButton style=" float:left" 
            ID="btnSave" runat="server" 
            ImageUrl="~/Images/Rewards/buttonRewardsInsert.png" onclick="btnSave_Click" />
     <asp:ImageButton style=" float:left" 
            ID="btnValidate" runat="server" 
            ImageUrl="~/Images/Rewards/buttonRewardsValidate.png" 
            onclick="btnValidate_Click" />
     <asp:ImageButton style=" float:left" 
            ID="btnCancel" runat="server" 
            ImageUrl="~/Images/Rewards/buttonRewardsCancel.png" onclick="btnCancel_Click"  />

</asp:Panel>

<asp:Panel ID="pnlOperator" runat="server" CssClass="GoRight HRuleCommand" style="width:205px;">
    <input type="image" src="Images/Rewards/buttonRewardsGT.png" onclick="appendText('>'); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsGE.png" onclick="appendText('>='); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsLT.png" onclick="appendText('<'); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsLE.png" onclick="appendText('<='); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewards=.png" onclick="appendText('='); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewards(.png" onclick="appendText('('); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewards).png" onclick="appendText(')'); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsAnd.png" onclick="appendText('AND'); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsOr.png" onclick="appendText('OR'); return false;" class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsOr.png" onclick="appendText('NOT'); return false;" class="GoLeft" />
    <asp:ImageButton ID="btnRefresh" runat='server' 
        ImageUrl="~/Images/Rewards/buttonRewardsRefresh.png" AlternateText="Refresh"  class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsPlus.png" onclick="appendText('+'); return false;"  class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewardsMinus.png" onclick="appendText('-'); return false;"  class="GoLeft" />
    <input type="image" src="Images/Rewards/buttonRewards_divide.png" onclick="appendText('/'); return false;" class="GoLeft"  />
    <input type="image" src="Images/Rewards/buttonRewards_aster.png" onclick="appendText('*'); return false;" class="GoLeft"  />
    <input type="image" src="Images/Rewards/buttonRewardsUp.png" onclick="appendText('UP'); return false;" class="GoLeft"  />
    <input type="image" src="Images/Rewards/buttonRewardsDown.png" onclick="appendText('DOWN'); return false;" class="GoLeft"  />
    <input type="image" src="Images/Rewards/buttonRewardsReturn.png" onclick="appendText('CR'); return false;" class="GoLeft"  />
    <input type="image" src="Images/Rewards/buttonRewardsLeft.png" width="41" onclick="appendText('BS'); return false;" class="GoLeft"  />
    <input type="image" src="Images/Rewards/buttonRewardsDelete.png" onclick="appendText('DEL'); return false;" class="GoLeft"  />
</asp:Panel>
<div class="NewLine"></div>
<asp:HiddenField ID="hidRuleID" runat="server" />
<asp:HiddenField ID="hidPre" runat="server" />
<asp:HiddenField ID="hidRule" runat="server" />
<asp:HiddenField ID="hidPost" runat="server" />
<asp:HiddenField ID="hidCurrent" runat="server" />
</div>
</asp:Content>
