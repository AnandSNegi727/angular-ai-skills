<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GroupTieAdjustReview.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.GroupTieAdjustReview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="">
    <meta name="description" content="">
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />

    <script src="JS/jquery.min.js" type="text/javascript"></script>

    <!--javascript-->
    <style type="text/css">
        .tdOne
        {
            font-weight: bold;
            text-align: right;
        }
        .inputBox
        {
            font: 12px arial, helvetica, sans-serif;
            color: #666;
            padding: 3px;
            border: 1px solid #d5d5d5;
            background: url(../images/input-bg.jpg) top left repeat-x #fafafa;
            width: 200px;
        }
        .ddlinputbox
        {
            width: 268px;
            height: 25px;
        }
    </style>

    <script language="javascript" type="text/javascript">
        function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabGroupTier_tmpl2_lnkTab3');
            btnCancel.click();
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
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div id="dvProgress" style="position: absolute; top: 35%; right: 5%; width: 127px;
        height: auto; z-index: 500; display: none;">
        <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <div class="tabs-content" style="background-color: White; height: 500px; width: 745px;">
        <br />
        <asp:UpdatePanel ID="UpdERTest" runat="server">
            <ContentTemplate>
                <table cellpadding="0" cellspacing="0" border="0" width="100%">
                    <tr>
                        <td valign="top">
                            <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                <tr style="height: 30px">
                                    <td align="right">
                                        Total Number of Records in Source File
                                    </td>
                                    <td style="width: 2px">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtTotalRecords" CssClass="inputBox" ReadOnly="true"></asp:TextBox>
                                        &nbsp;&nbsp;
                                        <asp:ImageButton runat="server" ID="imgTotalRecords" OnClick="imgTotalRecords_Click" />
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="right">
                                        Total Number of Valid Adjustments
                                    </td>
                                    <td style="width: 2px">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtValidAdjustments" CssClass="inputBox" ReadOnly="true"></asp:TextBox>
                                        &nbsp;&nbsp;
                                        <asp:ImageButton runat="server" ID="imgValid" OnClick="imgValid_Click" />
                                    </td>
                                </tr>
                                <tr style="height: 30px">
                                    <td align="right">
                                        Total Number of Invalid Adjustments
                                    </td>
                                    <td style="width: 2px">
                                        &nbsp;
                                    </td>
                                    <td>
                                        <asp:TextBox runat="server" ID="txtInvalidAdjustments" CssClass="inputBox" ReadOnly="true"></asp:TextBox>
                                        &nbsp;&nbsp;
                                        <%--<asp:ImageButton runat="server" ID="imgRed" ImageUrl="images/icon-eye-red.png" />--%>
                                        <asp:ImageButton runat="server" ID="imgBlack" OnClick="imgBlack_Click" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="width: 550px;">
                                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                            <tr>
                                                <td width="5%">
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <div class="small-text">
                                                        Click the 'View' icon to browse the records,<br />
                                                        Click 'Next' to begin adjusting the Tiers associated with the group of Valid Player
                                                        IDs, or<br />
                                                        Click 'Cancel' to exit the process.</div>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        &nbsp;
                                    </td>
                                    <td colspan="2" align="left">
                                        <asp:Button CssClass="btn small" Text="Stop" ID="imgStop" runat="server" OnClick="imgStop_Click"
                                            Visible="false" />
                                        <asp:Button ID="btnNext" runat="server" CssClass="btn small" Text="Next"
                                            OnClick="btnNext_Click" />
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel"
                                            OnClientClick="Cancel();" />&nbsp;&nbsp;&nbsp;
                                        <asp:LinkButton ID="hdnLnk" runat="server" CssClass="displayNone" OnClick="hdnLnk_Click"></asp:LinkButton>
                                        <asp:HiddenField runat="server" ID="hdnSave" Value="0" />
                                        <asp:HiddenField runat="server" ID="hdnIdentity" Value="0" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td style="width: 20%">
                            <div class="float-right">
                                <div style="width: 200px; height: 335px; overflow:auto;">
                                    <asp:ListBox runat="server" ID="lstReview" SelectionMode="Multiple" Style="width: 300px;
                                        height: 315px;" Visible="false"></asp:ListBox>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <div class="clear">
        &nbsp;</div>
    </form>
</body>
</html>
