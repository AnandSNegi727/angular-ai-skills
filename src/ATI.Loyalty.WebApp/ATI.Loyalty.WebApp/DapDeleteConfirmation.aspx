<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DapDeleteConfirmation.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DapDeleteConfirmation" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <!--stylesheets-->
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
    <%--    <link href="CSS/PUMAStyles.css" rel="stylesheet" type="text/css" />--%>
    <script type="text/javascript" src="js/utility.js"></script>
    <script src="JS/Ajax.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }

        function DisplayStatus() {
            document.getElementById('tbDapdeleteConfirm').style.display = "none";
            document.getElementById('tbstatus').style.display = "";
            parent.FramePopUp1.src = "about:blank";
        }

        function Redirect() {
            //document.getElementById('dvProgress').style.display = "none";
            parent.IdRedirect.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function doTimerDashTierPoint() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;

            clearTimeout(remainderTimer);
            //remainderTimer = setTimeout("TierAdjustClick()", 5000);
            TierAdjustClick();

        }
        function TierAdjustClick() {
            document.getElementById('<%=hdnLnkTier.ClientID %>').click();
            //Cancel();
        }
    </script>
    <style type="text/css">
        .style1
        {
            width: 145px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <table width="100%">
            <tr>
                <%-- <td width = "100px">
    
        
   </td>--%>
                <td>
                    <div id="dvProgress" style="position: absolute; top: 50%; left: 40%; width: 107px;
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
            </asp:UpdateProgress>  --%>
                    </div>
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
                                                <asp:Label ID="lblStatus" CssClass="TextBold" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2" align="center">
                                                <asp:ImageButton ID="btnStatusOk" runat="server" AlternateText="OK" ImageUrl="~/Images/ok-btn.png"
                                                    OnClick="btnStatusOk_Click" />
                                            </td>
                                        </tr>
                                    </table>
                    </center>
                </td>
            </tr>
        </table>
        <table width="100%" id="tbDapdeleteConfirm" style="display: block">
            <tr height="50px">
                <td class="style1">
                </td>
                <td align="left">
                </td>
            </tr>
            <tr height="30px">
                <td class="style1">
                </td>
                <td align="left">
                    <asp:Label ID="lblhead" CssClass="TextBold" runat="server">Are you sure you want to delete as a DAP account</asp:Label>
                </td>
            </tr>
            <tr height="30px">
                <td class="style1">
                </td>
                <td align="left">
                    <asp:Label ID="lblplayerName" Font-Bold="true" runat="server"></asp:Label>
                </td>
            </tr>
            <tr height="100px" valign="top">
                <td class="style1">
                </td>
                <td align="left">
                    <asp:Label ID="Label1" Font-Bold="true" runat="server">PlayerID:</asp:Label>
                    <asp:Label ID="lblUnivId" Font-Bold="true" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:ImageButton ID="btnOk" runat="server" AlternateText="Ok" ImageUrl="~/Images/ok-btn.png"
                        OnClick="btnOk_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:LinkButton ID="hdnLnkTier" runat="server" CssClass="displayNone" OnClick="hdnLnkTier_Click"></asp:LinkButton>
                    <asp:ImageButton ID="btnCancel" runat="server" AlternateText="Cancel" ImageUrl="~/Images/cancel-btn.png"
                        OnClientClick="Cancel();" />
                </td>
            </tr>
        </table>
        </td> </tr> </table>
    </div>
    </form>
</body>
</html>
