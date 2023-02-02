<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExpirationRulesRule.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ExpirationRulesRule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->

    <script type="text/javascript" src="js/utility.js"></script>

    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />

    <script src="JS/jquery.min.js" type="text/javascript"></script>

    <script language="javascript">
        function ValidateRules() {
            var Msg = '';
            var atLeast = 7
            var txtRange = document.getElementById("txtRange");
            var txtFrequency = document.getElementById("txtFrequency");
            var txtSchedule = document.getElementById("txtSchedule");
            var txtScheduleStartTime = document.getElementById("txtScheduleStartTime");
            var txtInactivityPeriodValue = document.getElementById("txtInactivityPeriodValue");
            var chkInact = document.getElementById("chkInactivity");
            var CHK = document.getElementById("<%=ChkSkiplst.ClientID%>");
            var checkbox = CHK.getElementsByTagName("input");
            var counter = 0;
            for (var i = 0; i < checkbox.length; i++) {
                if (checkbox[i].checked) {
                    counter++;
                }
            }
            //     if (atLeast == counter) {
            //         alert("Please select atleast " + atLeast + " item(s)");
            //         return false;
            //     }



            //     var listItemArray = document.getElementsByName("rdoschedule");
            //     var isItemChecked = false;

            //     for (var i = 0; i < listItemArray.length; i++) {
            //         var listItem = listItemArray[i];

            //         if (listItem.checked) {
            //             //alert(listItem.value);
            //             isItemChecked = true;
            //         }
            //     }
            //alert(listItemArray.length);
            //     if (isItemChecked == false) {
            //         alert('Please select a project!');

            //         return false;
            //     }



            if (txtRange.value == '')
                Msg = "Range Value not found";

            if (txtFrequency.value == '') {
                if (Msg != '')
                    Msg = Msg + "<br/>" + "Frequency Value not found";
                else
                    Msg = "Frequency Value not found";
            }

            //         if (isItemChecked == false) {
            //             if (Msg != '')
            //                 Msg = Msg + "<br/>" + "Please select a Schedule";
            //             else
            //                 Msg = "Please select a Schedule";
            //         }
            if (txtSchedule.value == '') {
                if (Msg != '')
                    Msg = Msg + "<br/>" + "Schedule Value not found";
                else
                    Msg = "Schedule Value not found";
            }
            if (txtScheduleStartTime.value == "__:__ _M") {
                if (Msg != '')
                    Msg = Msg + "<br/>" + "Schedule Start time not found";
                else
                    Msg = "Schedule Start time not found";
            }

            if (txtScheduleStartTime.value == '') {
                if (Msg != '')
                    Msg = Msg + "<br/>" + "Schedule Start time not found";
                else
                    Msg = "Schedule Start time not found";
            }

            if (atLeast == counter) {
                if (Msg != '')
                    Msg = Msg + "<br/>" + "Skiping should not be exceed six days";
                else
                    Msg = "Skiping should not be exceed six days";
            }

            if (chkInact.checked) {
                if (txtInactivityPeriodValue.value == '') {
                    if (Msg != '')
                        Msg = Msg + "<br/>" + "Inactivity period value not found";
                    else
                        Msg = "Inactivity period value not found";
                }
            }

            if (Msg != '') {
                PumaMessage(Msg, "Define Rule");
                return false;
            }
            else {

                var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabExpirationRules_tmpl1_lnkTab2');
                nTab.click();
                return true;
            }
        }

        function Cancel() {
            var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabExpirationRules_tmpl1_lnkcancelTabt');
            nTab.click();
            return true;

        }
        function ValidateTime() {
            var txtTime = document.getElementById("txtScheduleStartTime");
            var vrhh = txtTime.value.substr(0, 2)
            var vrmm = txtTime.value.substr(3, 2)
            var vrmode = txtTime.value.substr(6, 1)
            if (parseInt(vrhh) > 12 || parseInt(vrmm) > 60) {
                txtTime.value = "";
                PumaMessage("Please enter a valid time", "Define Rule");
            }
            if (vrmode.toUpperCase() != "A") {
                if (vrmode.toUpperCase() != 'P') {
                    txtTime.value = "";
                    PumaMessage("Please enter a valid time", "Define Rule");
                }
            }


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

            // call the popup inside the iframe

            //$('#FramePopUp1').Src=url;
            // $('FramePopUp1').attr("src",); 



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

            parent.$('.window #close').click(function() {
            parent.$('#mask').hide();
            parent.$('.window').hide();
            });

            parent.$('.window #button').click(function() {
            parent.$('#mask').hide();
            parent.$('.window').hide();
            });
            //if mask is clicked
            //            $('#mask').click(function() {
            //                $(this).hide();
            //                $('.window').hide();
            //            });


        }

        function EnableInactivity() {
            var chkInact = document.getElementById("chkInactivity");
            var txtInactivityPeriodValue = document.getElementById("txtInactivityPeriodValue");
            var ddlinactivity = document.getElementById("ddlinactivity");
            if (chkInact.checked) {
                txtInactivityPeriodValue.disabled = false;
                ddlinactivity.disabled = false;
            }
            else {
                txtInactivityPeriodValue.disabled = true;
                ddlinactivity.disabled = true;
            }


        }



    </script>

</head>
<body style="background-color: #ffffff;">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="tabs-content">
        <table width="98%" border="0" cellspacing="0" cellpadding="0" style="border: 0px;
            border-collapse: inherit;" style="font: 12px Arial, Helvetica, sans-serif;">
            <tr>
                <td style="height: 10px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td style="height: 10px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td width="20%" align="right" style="padding-right: 15px;">
                    Range:
                </td>
                <td align="left" colspan="2">
                    Expiration Older than
                    <asp:TextBox ID="txtRange" onkeypress="fncInputNumericValuesOnly('txtRange')" CssClass="inputDate"
                        runat="server" Width="50px"></asp:TextBox>
                    <asp:DropDownList ID="ddlRangeTime" Style="width: 65px; height: 25px;" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="height: 10px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 15px;">
                    Frequency:
                </td>
                <td align="left" colspan="2">
                    Expire every
                    <asp:TextBox ID="txtFrequency" onkeypress="fncInputNumericValuesOnly('txtFrequency')"
                        CssClass="inputDate" runat="server" Width="50px"></asp:TextBox>
                    <asp:DropDownList ID="ddlFrequencyTime" Style="width: 65px; height: 25px;" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="height: 10px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 15px;">
                    Schedule:
                </td>
                <td align="left" colspan="2">
                    Expire every &nbsp;&nbsp;<asp:TextBox ID="txtSchedule" CssClass="inputDate" onkeypress="fncInputNumericValuesOnly('txtSchedule')"
                        runat="server" Width="50px"></asp:TextBox>
                    <asp:DropDownList ID="ddlSchedule" Style="width: 65px; height: 25px;" runat="server">
                    </asp:DropDownList>
                    &nbsp; at&nbsp;
                    <ig:WebMaskEditor ID="txtScheduleStartTime" runat="server" InputMask="00:00 AM" CssClass="inputDate"
                        NullText="" onblur="ValidateTime();" Width="100px">
                    </ig:WebMaskEditor>
                    <%--<asp:TextBox ID = "txtScheduleStartTime"  CssClass="input1"  runat = "server" Width = "100px"></asp:TextBox>--%>
                </td>
            </tr>
            <tr>
                <td style="height: 10px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td align="right">
                </td>
                <td align="left" width="6%">
                    skipping
                </td>
                <td align="left">
                    <asp:CheckBoxList ID="ChkSkiplst" runat="server" RepeatColumns="4" RepeatDirection="Horizontal">
                        <asp:ListItem Text="Monday" Value="Monday"></asp:ListItem>
                        <asp:ListItem Text="Tuesday" Value="Tuesday"></asp:ListItem>
                        <asp:ListItem Text="Wednesday" Value="Wednesday"></asp:ListItem>
                        <asp:ListItem Text="Thursday" Value="Thursday"></asp:ListItem>
                        <asp:ListItem Text="Friday" Value="Friday"></asp:ListItem>
                        <asp:ListItem Text="Saturday" Value="Saturday"></asp:ListItem>
                        <asp:ListItem Text="Sunday" Value="Sunday"></asp:ListItem>
                    </asp:CheckBoxList>
                </td>
            </tr>
            <tr>
                <td style="height: 10px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td align="right" style="padding-right: 15px;">
                    Inactivity:
                </td>
                <td align="left" colspan="2">
                    <asp:CheckBox ID="chkInactivity" onClick="EnableInactivity();" Text="Execute rule only if the bucket has been inactive for"
                        runat="server" />
                    <asp:TextBox ID="txtInactivityPeriodValue" Enabled="false" CssClass="inputDate" onkeypress="fncInputNumericValuesOnly('txtInactivityPeriodValue')"
                        runat="server" Width="50px"></asp:TextBox>
                    <asp:DropDownList ID="ddlinactivity" Enabled="false" Style="width: 65px; height: 25px;"
                        runat="server">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="height: 20px;">
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td align="right" colspan="2">
                    <asp:Button ID="BtnNext" runat="server" Text="Next" CssClass="btn small"
                        OnClick="BtnNext_Click" />
                    &nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn small"
                        OnClientClick="return Cancel();" />
                </td>
            </tr>
        </table>
        <div class="clear">
        </div>
    </div>
    </form>
</body>
</html>
