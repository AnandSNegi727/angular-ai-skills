<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardUpdatePendingEarnings_pupup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardEditPendingEarnings_pupup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.6.2/jquery.min.js"></script>
    <title></title>
    <!--Model window script-->
    <script language="javascript" type="text/javascript">
        function doTimerDashTierPoint() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;
            clearTimeout(remainderTimer);
            remainderTimer = setTimeout("TierAdjustClick()", 1000);
        }
        function TierAdjustClick() {
            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('<%=hdnLnkPlayer.ClientID %>').click();
        }
        function DisplayStatus(TimeExpired) {
            document.getElementById('tbadjustplayer').style.display = "none";
            document.getElementById('tbstatus').style.display = "";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }
        function Success() {
            parent.IdPlayerDetails.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }
        function Cancel() {
            document.getElementById('tbstatus').style.display = "none";
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function LogoutToMain() {
            Cancel();
            parent.RedirectToLogin();
        }


    </script>
    <style type="text/css">
        .popuphead .igdw_HeaderContent, .popuphead .igdw_HeaderCornerLeft, .popuphead .igdw_HeaderCornerRight
        {
            background: #001F5F !important;
        }

        .igdw_HeaderContent
        {
            background-color: #001F5F;
        }

        .igdw_BodyEdgeRight
        {
            width: 0px;
            border-left: solid 1px #666666;
        }

        .igdw_BodyEdgeLeft
        {
            width: 0px;
            border-left: solid 1px #666666;
        }

        .igdw_BodyContent
        {
            height: 215px !important;
            border-bottom: solid 1px #666666;
        }

        .igdw_HeaderCornerLeft
        {
            width: 0px;
        }

        .igdw_HeaderCornerRight
        {
            width: 1px;
        }

        .auto-style1
        {
            width: 25%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    <div id="dvProgress" style="position: absolute; top: 55%; left: 35%; width: 127px;
        height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                    <td>
                    </td>
                    </tr>
                </table>
            </center>
        </div>
        <div>
            <asp:HiddenField ID="HiID" runat="server" Value="0" />
            <asp:HiddenField ID="HiBucketTypeID" runat="server" Value="0" />
            <asp:HiddenField ID="hdRatingTypeId" runat="server" Value="0" />
            <table width="100%" id="tbstatus" style="display: none">
                <tr>
                    <td>
                        <center>
                            <table style="border-collapse: separate; width: 250px;" cellpadding="5">
                                <tr height="100px">
                                <td align="left">
                                </td>
                                </tr>
                                <tr height="100px" valign="top">
                                    <td align="center">
                                        <asp:Label ID="lblStatusMessage" CssClass="TextBold" runat="server"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="center">
                                        <asp:Button ID="btnStatusOk" runat="server" Text="OK" CssClass="btn small" OnClick="btnStatusOk_Click" />
                                    </td>
                                </tr>
                            </table>
                        </center>
                    </td>
                </tr>
            </table>
            <table style="width: 100%; margin-top: 60px; margin-left: 40px;" id="tbadjustplayer">
                <tr>
                    <td style="vertical-align: top" class="auto-style1">
                        <strong>
                            <asp:Label ID="lblDateTime" Text="Date/Time" runat="server" CssClass="TextRight"
                                Style="margin-right: 7 20px;"></asp:Label></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtDateTime" runat="server" CssClass="" Style="width: 300px;" MaxLength="50"
                            Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top" class="auto-style1">
                        <strong>
                            <asp:Label ID="lblLocation" Text="Location" runat="server" CssClass="TextRight" Style="margin-right: 20px;"></asp:Label></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="" Style="width: 300px;" MaxLength="100"
                            Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top" class="auto-style1">
                        <strong>
                            <asp:Label ID="lblTransactionType" Text="Transaction Type" runat="server" CssClass=" TextRight"></asp:Label></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtTransactionType" runat="server" CssClass="" Style="width: 300px;"
                            MaxLength="100" Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top" class="auto-style1">
                        <strong>
                            <asp:Label ID="lblEarnedOn" Text="Earned On" runat="server" CssClass=" TextRight"></asp:Label></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEarnedOn" runat="server" CssClass="GoLeft" Style="width: 300px;"
                            MaxLength="100" Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top" class="auto-style1">
                        <strong>
                            <asp:Label ID="lblValue" Text="Value" runat="server" CssClass=" TextRight"></asp:Label></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtValue" runat="server" CssClass="GoLeft" Style="width: 300px;"
                            MaxLength="100" Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top" class="auto-style1">
                        <strong>
                            <asp:Label ID="lblStatus1" Text="Status" runat="server" CssClass=" TextRight"></asp:Label></strong>
                    </td>
                    <td>
                        <asp:DropDownList runat="server" ID="ddlStatus" Width="304px" Height="25px" AutoPostBack="False">
                            <asp:ListItem Value="O">Pending</asp:ListItem>
                            <asp:ListItem Value="P">Active</asp:ListItem>
                        <asp:ListItem Value="V">Inactive</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr style="height: 1em">
                <td class="auto-style1">
                </td>
                <td>
                </td>
                </tr>
                <tr style="height: 1em">
                    <td colspan="2">
                        <asp:Label ID="lblStatus" Font-Bold="true" ForeColor="Red" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr style="height: 1em">
                <td class="auto-style1">
                    &nbsp;
                    </td>
                <td>
                    &nbsp;
                    </td>
                </tr>
                <tr>
                <td class="auto-style1">
                </td>
                    <td style="padding-right: 5px">
                        <asp:Button Style="float: right; margin-right: 45px;"
                            ID="btnOk" runat="server" Text="OK" CssClass="btn small" OnClick="btnOk_Click" />
                        <asp:Button Style="float: right;" ID="btnCancel"
                            runat="server" Text="Cancel" CssClass="btn small" ValidationGroup="btnSave" OnClick="Cancel_Click" />
                         <asp:LinkButton ID="hdnLnkPlayer" runat="server" CssClass="displayNone" OnClick="hdnLnkPlayer_Click"></asp:LinkButton>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
