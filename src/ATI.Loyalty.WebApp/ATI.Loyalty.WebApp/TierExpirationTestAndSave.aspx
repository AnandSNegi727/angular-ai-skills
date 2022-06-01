<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TierExpirationTestAndSave.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.TierExpirationTestAndSave" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />

    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

        function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabTierExpirationRules_tmpl1_lnkTierExpiration');
            btnCancel.click();
        }

        function _onunload() {
            var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabEarningRules_tmpl1_lnkTab2');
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

            parent.$('.window #close').click(function() {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

            parent.$('.window #button').click(function() {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

        }
        function doTimer() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;

            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("SaveClick()", 5000);

        }
        function SaveClick() {
            document.getElementById('dvProgress').style.display = "none";
            document.getElementById("hdnLnk").click();
        }

        function DisableTimer() {
            document.getElementById('dvProgress').style.display = "none";
        }
    </script>

</head>
<body style="background-color:#ffffff">
    <form id="form1" runat="server" >
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
     <div class="main-content" style="background-color: White; height: 500px;width:100%">
        <div id="dvProgress" style="position: absolute; top: 18%; left: 1%; width: 127px;
            height: auto; z-index: 500; display: none;">
            <%-- <asp:UpdateProgress ID="updProgress" runat="server">                                           
                <ProgressTemplate>--%>
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                    </tr>
                </table>
            </center>
            <%--     
                </ProgressTemplate>
            </asp:UpdateProgress>--%>
        </div>
<div class="content grid">
    <asp:UpdatePanel ID="updTierExpiration" runat="server">
        <ContentTemplate>
            
                <table width="100%" border="0" border = "non" cellspacing="0" cellpadding="0" >
                    <tr>
                        <td colspan="2" valign="top" class="alternate-row">
                            <strong><%=ATI.Loyalty.WebApp.Global.TierDisplayName %> Expiration Rule</strong>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%" rowspan="3" align="center" valign="middle" style="border-right: 1px solid #878787"
                            id="tdDisplay" runat="server">
                            <label runat="server" id="lblchkOk">
                                OK<br />
                                <asp:CheckBox runat="server" ID="chkOk" OnCheckedChanged="chkOk_CheckedChanged" AutoPostBack="true" />
                            </label>
                            <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
                        </td>
                        <td width="80%">
                            Expire <%=ATI.Loyalty.WebApp.Global.TierDisplayName %><br />
                            at the<strong>
                                <%--<asp:Literal ID="ltrBME" runat="server"></asp:Literal>--%>end
                            </strong>of every <strong>
                                <asp:Literal ID="ltrScheduleValue" runat="server"></asp:Literal>&nbsp;<asp:Literal
                                    ID="ltrSchedule" runat="server"></asp:Literal></strong>,
                            <br />
                            at <strong>
                                <asp:Literal runat="server" ID="ltrScheduleTime"></asp:Literal></strong>, server
                            time,<br />
                            skipping<strong>
                                <asp:Literal runat="server" ID="ltrSkipMon"></asp:Literal><asp:Literal runat="server"
                                    ID="ltrSkipTue"></asp:Literal><asp:Literal runat="server" ID="ltrSkipWen"></asp:Literal><asp:Literal
                                        runat="server" ID="ltrSkipThur"></asp:Literal><asp:Literal runat="server" ID="ltrSkipFri"></asp:Literal><asp:Literal
                                            runat="server" ID="ltrSkipSat"></asp:Literal><asp:Literal runat="server" ID="ltrSkipSun"></asp:Literal></strong>.
                        </td>
                    </tr>
                    <tr>
                        <td>
                            The next expiration will occur on<br />
                            <strong>
                                <asp:Literal runat="server" ID="ltrExpDate"></asp:Literal></strong>, at <strong>
                                    <asp:Literal runat="server" ID="ltrExpTime"></asp:Literal></strong>.
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <label>
                                <asp:CheckBox ID="chkActive" runat="server" />
                                Make this rule ACTIVE</label>
                        </td>
                    </tr>
                </table>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td style="text-align: right">
                            <asp:Button ID="imgbtnSave" runat="server" Text="Save" CssClass="btn small"
                                OnClick="imgbtnSave_Click" Visible="false" />
                            <asp:Button ID="imgbtnStop" runat="server" Text="Stop" CssClass="btn small"
                                Visible="false" OnClick="imgbtnStop_Click" />
                            <asp:Button ID="imgbtnRetry" runat="server" Text="Retry" CssClass="btn small"
                                Visible="false" OnClick="imgbtnRetry_Click" />
                    
                            <asp:Button ID="imgbtnCancel" runat="server" Text="Cancel" CssClass="btn small" OnClientClick="Cancel();"/>
                            <asp:HiddenField runat="server" ID="hdnSave" Value="0" />
                            <asp:LinkButton ID="hdnLnk" runat="server" CssClass="displayNone" OnClick="hdnLnk_Click"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
           
        </ContentTemplate>
    </asp:UpdatePanel>
     </div>
    </div>
    </form>
</body>
</html>
