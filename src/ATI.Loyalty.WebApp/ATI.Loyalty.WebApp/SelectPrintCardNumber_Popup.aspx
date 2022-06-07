<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SelectPrintCardNumber_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.SelectPrintCardNumber_Popup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <style type="text/css">
        .Visibility {
            display: none;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function Cancel() {
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "none";
            parent.hideModalPopup('lgCommonModalPopup1');
        }
        function DisplayStatus(TimeExpired) {
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "block";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }

        function DisplayNoOfCards() {
            document.getElementById('dvselectNumber').style.display = "block";
            document.getElementById('tbstatus').style.display = "none";
        }

        function DisplayAjax() {
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "none";
            document.getElementById('dvAjax').style.display = "block";
        }

        function PrintMessage() {
            document.getElementById('dvPrintMessage').style.display = "block";
            document.getElementById('dvselectNumber').style.display = "none";
            document.getElementById('tbstatus').style.display = "none";
            document.getElementById('dvAjax').style.display = "none";
        }

        function LogoutToMain() {
            Cancel();
            parent.RedirectToLogin();
        }
    </script>


</head>
<body>
    <form id="form1" runat="server">
        <table width="100%" id="tbstatus" style="display: none">
            <tr style="height: 125px;">

                <td align="left"></td>
            </tr>
            <tr height="100px" valign="top">
                <td align="center">
                    <asp:Label ID="lblStatus" Font-Bold="true" runat="server"></asp:Label>
                </td>
            </tr>
            <tr style="height: 125px">
                <td></td>
            </tr>
            <tr>
                <td colspan="2" align="center" style="width: 550px;">
                    <asp:Button ID="btnStatusOk" runat="server" Text="Ok" CssClass="btn small GoRight" OnClick="btnStatusOk_Click" />
                </td>
            </tr>
        </table>
        <div id="dvselectNumber" style="display: none">
            <div class="modal-body">
                <div class="row form-group m-1">
                    <div class="col col-md">
                        <asp:Image ID="imgTier" Height="159px" Width="234px" runat="server" AlternateText="Next" />
                    </div>
                    <div class="col col-md mt-4">
                        Select number of Cards to Print, or click cancel below
                    <div class="row ">
                        <div class="col col-md">
                            <asp:ImageButton ID="Btn1" runat="server" AlternateText="1" ImageUrl="~/Images/1-.png"
                                OnClick="BtnNoOfCard_Click" />&nbsp;&nbsp;
                                <asp:ImageButton ID="Btn2" runat="server" AlternateText="2" ImageUrl="~/Images/2.png"
                                    OnClick="BtnNoOfCard_Click" />&nbsp;&nbsp;
                                <asp:ImageButton ID="Btn3" runat="server" AlternateText="3" ImageUrl="~/Images/3.png"
                                    OnClick="BtnNoOfCard_Click" />&nbsp;&nbsp;
                                <asp:ImageButton ID="Btn4" runat="server" AlternateText="4" ImageUrl="~/Images/4.png"
                                    OnClick="BtnNoOfCard_Click" />&nbsp;
                        </div>
                    </div>

                    </div>
                </div>
                <div class="row form-group">
                    <div class="col col-md text-center">
                    </div>
                </div>
            </div>
            <div class="modal-footer text-right">
                <div id="btnPopUp" class="popup-button">
                    <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                        OnClientClick="Cancel();" /><asp:Literal ID="ltrPrinter" runat="server"></asp:Literal>
                </div>
            </div>
        </div>
        <%--  style="display:none;"--%>
        <div id="dvAjax" style="display: none;">
            <div class="modal-body">
                <div class="row form-group mt-4">
                    <div class="col col-md text-center">
                        Please wait while printing finishes.
                    </div>
                </div>
                <div class="row ">
                    <div class="col col-md text-center">
                        <asp:Button ID="ImageButton3" OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" />
                    </div>
                </div>
            </div>
            <%-- <div id="dvAjax" >--%>
        </div>

        <div id="dvPrintMessage" style="display: none;">
            <div class="modal-body">
                <div class="row form-group mt-4">
                    <div class="col col-md text-center">
                        <asp:Label Text="Insufficient patron data to successfully print a card." runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
                <div class="row form-group">
                    <div class="col col-md text-center">
                        <asp:Button ID="Button1" OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" />
                    </div>
                </div>
            </div>

        </div>
    </form>
</body>
</html>
