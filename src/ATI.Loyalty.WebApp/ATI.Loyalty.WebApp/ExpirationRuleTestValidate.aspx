<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExpirationRuleTestValidate.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ExpirationRuleTestValidate" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" href="CSS/reset.css" type="text/css">
    <link rel="stylesheet" href="CSS/layout.css" type="text/css">

    <script src="JS/jquery.min.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">

        function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabExpirationRules_tmpl3_lnkExpirationAssociate');
            btnCancel.click();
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

            parent.$('.window #close').click(function() {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

            parent.$('.window #button').click(function() {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });
           


        }
        function _onunload() {
            var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabExpirationRules_tmpl1_lnkTab2');
            nTab.click();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="tabs-content grid">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
            <div style = "overflow-y:scroll;height: 380px;">
                <table width="100%" cellspacing="0" cellpadding="0" border="0" style="background-color: #ffffff;
                    height: 380px;">
                    <tr>
                        <td valign="middle" class="alternate-row" colspan="2">
                            <strong>Expire Earnings Rule</strong>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%" valign="middle" align="center" rowspan="2">
                            <label>
                                OK<br />
                                <asp:CheckBox ID="chkOk1" runat="server" OnCheckedChanged="chkOk1_CheckedChanged"
                                    AutoPostBack="true" />
                            </label>
                        </td>
                        <td width="80%">
                            Expire <strong>
                                <asp:Literal runat="server" ID="ltrTierPointingErng"></asp:Literal></strong>
                            older than <strong>
                                <asp:Literal runat="server" ID="ltrRangeNum"></asp:Literal>&nbsp;
                                <asp:Literal runat="server" ID="ltrRangePeriod"></asp:Literal></strong>,
                            <br />
                            at the End<strong>
                                <asp:Literal runat="server" ID="ltrBME"></asp:Literal></strong> of every <strong>
                                    <asp:Literal runat="server" ID="ltrSchNum"></asp:Literal>&nbsp;<asp:Literal runat="server"
                                        ID="ltrSchPeriod"></asp:Literal></strong>,<br />
                            at <strong>
                                <asp:Literal runat="server" ID="ltrTime"></asp:Literal></strong>, server time,<br />
                            skipping<strong>
                                <asp:Literal runat="server" ID="ltrSkipMon"></asp:Literal><asp:Literal runat="server"
                                    ID="ltrSkipTue"></asp:Literal><asp:Literal runat="server" ID="ltrSkipWen"></asp:Literal><asp:Literal
                                        runat="server" ID="ltrSkipThur"></asp:Literal><asp:Literal runat="server" ID="ltrSkipFri"></asp:Literal><asp:Literal
                                            runat="server" ID="ltrSkipSat"></asp:Literal><asp:Literal runat="server" ID="ltrSkipSun"></asp:Literal></strong>.
                        </td>
                    </tr>
                    <tr>
                        <td>
                            The next expiration will occur on<br>
                            <strong>
                                <asp:Literal runat="server" ID="ltrExpDate"></asp:Literal></strong>, at <strong>
                                    <asp:Literal runat="server" ID="ltrExpTime"></asp:Literal></strong>.
                        </td>
                    </tr>
                    <tr>
                        <td valign="middle" class="alternate-row" colspan="2">
                            <strong>Associated Transactions Types</strong>
                        </td>
                    </tr>
                    <tr>
                        <td valign="middle" align="center">
                            <label>
                                OK<br />
                                <asp:CheckBox ID="chkOk2" runat="server" OnCheckedChanged="chkOk2_CheckedChanged"
                                    AutoPostBack="true" />
                            </label>
                        </td>
                        <td>
                            <asp:Literal runat="server" ID="ltrTranInfoItems"></asp:Literal>
                        </td>
                    </tr>
                </table>
                </div>
                <table width="100%" cellspacing="0" cellpadding="0" border="0" style="background-color: #ffffff;">
                    <tr>
                        <td style="padding-left: 20px">
                            <strong>Active</strong> :
                            <asp:CheckBox ID="chkActive" runat="server" />
                            Make this rule ACTIVE
                        </td>
                        <td style="text-align: right">
                            <asp:ImageButton ID="btnSave" runat="server" AlternateText="Save" ImageUrl="~/Images/save-btn.png"
                                Visible="false" OnClick="btnSave_Click" OnClientClick="_onunload();" />
                            <asp:ImageButton ID="btnCancel" runat="server" AlternateText="Save" ImageUrl="~/Images/cancel-btn.png"
                                OnClick="btnCancel_Click" OnClientClick="Cancel();" />
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>
