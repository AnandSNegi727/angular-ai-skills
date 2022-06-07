<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddEditOffer.aspx.cs" Inherits="ATI.Loyalty.WebApp.AddEditOffer" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div id="MainDiv" runat="server" style="width: 80%">
        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px;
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
        <div>
            <div style="margin-left: 5%">
                <span>Offer</span></div>
            <div style="margin-left: 7%">
                <table width="50%" cellpadding="3" cellspacing="3" style="margin: 9px;">
                    <tr>
                        <td style="width: 30%; vertical-align: top">
                            <asp:CheckBox ID="chkComp" Text="Comp" runat="server" />
                        </td>
                        <td style="width: 50%; vertical-align: top">
                            <asp:DropDownList ID="ddlComp" runat="server" Width="200">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 30%; vertical-align: top">
                            <asp:CheckBox ID="chkBucketAward" Text="Bucket Award" runat="server" />
                        </td>
                        <td style="width: 50%; vertical-align: top">
                            <asp:DropDownList ID="ddlBucketAward" runat="server" Width="200">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 30%; vertical-align: top">
                            <asp:CheckBox ID="chkOffer" Text="Offer" runat="server" />
                        </td>
                        <td style="width: 50%; vertical-align: top">
                            <asp:DropDownList ID="ddlOffer" runat="server" Width="200">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            &nbsp;
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="text-align: right;">
                            <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
                                <div style="padding-right: 22%">
                                    <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save" />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel" />
                                </div>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </div>
            <div style="clear: both">
                <br />
            </div>
        </div>
    </div>
    </form>
</body>
</html>
