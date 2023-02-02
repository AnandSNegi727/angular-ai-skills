<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EarningRuleTestAndValidate.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.EarningRuleTestAndValidate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="">
    <meta name="description" content="">
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />

    <script src="JS/jquery.min.js" type="text/javascript"></script>

    <!--[if IE 7]>

<![endif]-->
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
            width: 130px;
        }
        .ddlinputbox
        {
            width: 268px;
            height: 25px;
        }
    </style>
    <!--javascript-->

    <script language="javascript" type="text/javascript">

        function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabEarningRules_tmpl3_lnkEarningCancel');
            btnCancel.click();
        }

        function ShowValidationSummary(message) {
            alert('Mandatory Fields are : ' + message);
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
    </script>

    <!--Model window script-->
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="main-content" style="background-color: White; height: 500px;">
        <div id="dvProgress" style="position: absolute; top: 50%; left: 30%; width: 127px;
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
        <div class="tabs-content grid" style="width: 500px; height: 380px;">
            <asp:UpdatePanel ID="UpdERTest" runat="server">
                <ContentTemplate>
                    <table border="0" cellspacing="0" cellpadding="0" style="border: 0px; border-collapse: inherit;">
                        <tr>
                            <td align="left">
                                <asp:DropDownList runat="server" ID="ddlProperty" Width="160px" Height="25px">
                                </asp:DropDownList>
                            </td>
                            <td align="left">
                                <asp:DropDownList runat="server" ID="ddlRatingType" Width="120px" Height="25px">
                                </asp:DropDownList>
                            </td>
                            <td align="left">
                                <asp:DropDownList runat="server" ID="ddlGameType" Width="120px" Height="25px">
                                </asp:DropDownList>
                            </td>
                            <td align="left">
                                <asp:TextBox runat="server" ID="txtRatingValue" CssClass="inputBox"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">
                                <strong>Earning:</strong>&nbsp;
                                <asp:TextBox runat="server" ID="txtErnRule" CssClass="inputBox" Width="360px"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="imgCalculate" Text="Calculate Earnings" CssClass="btn small" runat="server"
                                    OnClick="imgCalculate_Click" Width="120px" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" valign="top">
                                <br />
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td colspan="4">
                                            <strong>
                                                <asp:Literal ID="ltrEarningRuleName" runat="server"></asp:Literal></strong>
                                            Rule earns <strong>
                                                <asp:Literal ID="ltrTierPoint" runat="server"></asp:Literal></strong> <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %>
                                            for every <strong>
                                                <asp:Literal ID="ltrBasisValue" runat="server"></asp:Literal>&nbsp;<asp:Literal ID="ltrBasis"
                                                    runat="server"></asp:Literal></strong><br />
                                            From <strong>
                                                <asp:Literal ID="ltrFromDate" runat="server"></asp:Literal></strong> at <strong>
                                                    <asp:Literal ID="ltrFromTime" runat="server"></asp:Literal></strong> to
                                            <strong>
                                                <asp:Literal ID="ltrToDate" runat="server"></asp:Literal></strong> at <strong>
                                                    <asp:Literal ID="ltrToTime" runat="server"></asp:Literal></strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td rowspan="2" align="center" valign="middle" width="10%" style="border-right: 1px solid #878787;
                                            height: auto;">
                                            <label>
                                                OK<br />
                                                <asp:CheckBox runat="server" ID="chkOK" AutoPostBack="true" OnCheckedChanged="chkOK_CheckedChanged" />
                                            </label>
                                            &nbsp;
                                        </td>
                                        <td align="center" width="20%" class="alternate-row">
                                            <strong>Properties</strong>
                                        </td>
                                        <td align="center" width="20%" class="alternate-row">
                                            <strong>Rating Types</strong>
                                        </td>
                                        <td align="center" width="20%" class="alternate-row">
                                            <strong>Game Types</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:ListBox Rows="15" runat="server" ID="lstProperties" Width="100%" Height="140px"
                                                SelectionMode="Multiple"></asp:ListBox>
                                        </td>
                                        <td>
                                            <asp:ListBox Rows="15" runat="server" ID="lstRatingTypes" Width="100%" Height="140px"
                                                SelectionMode="Multiple"></asp:ListBox>
                                        </td>
                                        <td>
                                            <asp:ListBox Rows="15" runat="server" ID="lstGameTypes" Width="100%" Height="140px"
                                                SelectionMode="Multiple"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" class="txt-rght">
                                 <asp:LinkButton ID="hdnLnk" runat="server" CssClass="displayNone" OnClick="hdnLnk_Click"></asp:LinkButton>
                                <asp:Button Text="Save" CssClass="btn small" ID="imgSave" runat="server" OnClick="imgSave_Click" />
                                <asp:Button Text="Cancel" CssClass="btn small" ID="imgCancel" OnClientClick="Cancel();"
                                    runat="server" />
                                <asp:Button Text="Stop" CssClass="btn small" ID="imgStop" OnClick="imgStop_Click"
                                    runat="server" />
                                <asp:HiddenField runat="server" ID="hdnSave" Value="0" />
                            </td>
                          
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
            <div class="clear">
            </div>
        </div>
    </div>
    </form>
</body>
</html>
