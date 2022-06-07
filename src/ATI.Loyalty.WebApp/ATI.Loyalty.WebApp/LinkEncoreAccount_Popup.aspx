<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LinkEncoreAccount_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.LinkEncoreAccount_Popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>


<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Untitled Page</title>
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight, .igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }

        .igdw_ModalBackground {
            background-color: transparent !important;
        }
        #wdwConfirmation_tmpl_txtDisplayEncoreId{
            background-color: #fff;
        }
        #wdwConfirmation_tmpl_txtDisplayEncoreId[disabled='disabled'] {
            background-color: #ccc;
        }

    </style>
    <script src="JS/jquery.min.js"></script>
    <script type="text/javascript">

        function window_onload() {
            document.getElementById('<%=txtPlayerEncoreId.ClientID %>').focus();
        }
        window.onload = window_onload;

        function Success() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            parent.IdPlayerDetails.click();
        }

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            parent.IdPlayerDetails.click();
        }

        function BlurFunc() {
            document.getElementById('<%=txtPlayerEncoreId.ClientID %>').focus();
        }

        $(document).ready(function () {
            //$(".numeric").limitkeypress();


            $('.numeric').keydown(function (event) {
                // Allow special chars + arrows 

                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                || event.keyCode == 27 || event.keyCode == 13
                || (event.keyCode == 65 && event.ctrlKey === true)
                || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }

                }
            });
            $(".numeric").bind("paste", function (e) {
                return false;
            });
            $(".numeric").bind("drop", function (e) {
                return false;
            });
        });
        
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" EnablePartialRendering="true" runat="server"
            EnablePageMethods="True" AsyncPostBackTimeout="99999">
            <Scripts>
                <%-- <asp:ScriptReference Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
                Name="Infragistics.Web.UI.SharedScripts.igDragDrop.js" />--%>
            </Scripts>
        </asp:ScriptManager>
        <div style="padding-top: 40px">
            <table>
                <tr>
                    <td colspan="2" style="padding-left: 190px; font-size: 20px;">
                        <b>Swipe Encore Card</b>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblErrorMessage" CssClass="NewLine GoLeft" Style="margin-left: 85px; margin-top: 16px; color: red; font-size: 12px;" runat="server" Visible="false"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="padding-left: 190px; padding-top: 24px;">
                        <asp:TextBox runat="server" CssClass="cssTextBox" ID="txtPlayerEncoreId" BackColor="#f4f4f4" ForeColor="#f4f4f4" BorderStyle="None" Width="0px" onblur="BlurFunc();"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="100" style="padding-left: 180px; padding-top: -84px;">
                        <asp:Image ID="imgSearchPlayerEncoreId" ImageUrl="~/Images/DefaultTier.png" runat="server" Style="width: 170px; height: 220px; padding-left: 15px;" />
                        <asp:Button ID="btnSearchPlayerEncoreId" runat="server" BackColor="#f4f4f4" Style="cursor: default; width: 0px; height: 0px;" OnClick="btnSearchPlayerEncoreId_Click" BorderStyle="None" UseSubmitBehavior="true" />
                    </td>
                </tr>
                <tr>
                    <td width="40%" style="padding-top: 28px; padding-left: 231px;">
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn small" OnClientClick="Cancel();" Style="padding-left: 9px;" />
                </tr>
            </table>
        </div>
        <div class="ig-dialog">
            <ig:WebDialogWindow ID="wdwConfirmation" runat="server" Height="380px" Modal="True"
                Width="600px" WindowState="Hidden" InitialLocation="Centered">
                <ContentPane>
                    <Template>
                        <asp:Label ID="lblConfirmError" CssClass="NewLine GoLeft" Style="margin-left: 85px; margin-top: 16px; color: red; font-size: 12px;" runat="server" Visible="false"></asp:Label>
                        <div class="alert-box" style="text-align: center; padding: 80px;">
                            <div class="text-box" style="text-align: left; display: inline-block; width: 220px;">
                                <label style="font-weight: 400;font-size:14px;">Encore ID</label>
                                <asp:TextBox ID="txtDisplayEncoreId" CssClass="numeric" Enabled="false" runat="server" Style=" height: 22px; width: 100%; border: 1px solid; box-shadow: none; margin: 10px 0 25px;"></asp:TextBox>
                            </div>
                            <div>
                                <label style="font-weight: 400">Click on Override button to edit encorelD.</label>
                            </div>
                            <div style="margin-top: 20px;">
                                <asp:Button ID="btnPopupOverride" Height="30px" Width="110px" CssClass="btn small" runat="server" OnClick="btnPopupOverride_Click" Text="Override" />
                                <asp:Button ID="btnPopupConfirm" Height="30px" Width="110px" CssClass="btn small" runat="server" OnClick="btnPopupConfirm_Click" Text="Confirm" />
                            </div>
                            <div style="margin-top: 30px;">
                                <label id="lblError" runat="server" style="color: red; font-size: 12px;"  Visible="false"></label>
                            </div>
                        </div>

                    </Template>
                </ContentPane>
                <AutoPostBackFlags WindowStateChange="On" />
            </ig:WebDialogWindow>
        </div>
    </form>
</body>
</html>
