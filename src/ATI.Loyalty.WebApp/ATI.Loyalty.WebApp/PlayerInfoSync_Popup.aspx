<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerInfoSync_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PlayerInfoSync_Popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>HALo Web</title>
    <!--stylesheets-->
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <script src="JS/jquery.min.js" type="text/javascript"></script>

    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;

            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("SyncClick()", 5000);

        }
        function SyncClick() {
            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('<%=hdnLnkSync.ClientID %>').click();
        }

        function DisplayStatus() {
            document.getElementById('syncTable').style.display = "none";
            document.getElementById('tbstatus').style.display = "";
            parent.FramePopUp1.src = "about:blank";
        }


        $(document).ready(function () {

            //Put in the DIV id you want to display
            //		launchWindow('#dialog1');

            //if Close button is clicked
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            //if mask is clicked
            //		$('#mask').click(function () {
            //			$(this).hide();
            //			$('.window').hide();
            //		});
        });
    </script>
    <style type="text/css">
        .alternate-row {
            background: #e6e6e6 !important;
            height: 31px;
            padding-left: 20px;
        }
    </style>
    <!--Model window script-->
</head>
<body>
    <form id="frmLogin" runat="server">
        <div style="vertical-align: top;" align="center" class="popup-content">
            <div id="dvProgress" style="position: absolute; top: 50%; left: 40%; width: 127px; height: auto; z-index: 1000; display: none;">
                <%-- <asp:UpdateProgress ID="updProgress" runat="server">                                           
                <ProgressTemplate>--%>
                <center>
                    <table style="height: 53px; width: 36px;">
                        <tr>
                            <td>
                                <img src="Images/ajax-loader-black.gif" alt="" />
                            </td>
                        </tr>
                    </table>
                </center>
                <%--     
                </ProgressTemplate>
            </asp:UpdateProgress>--%>
            </div>

            <div id="tbstatus" style="display: none">
                <div class="row form-group mt-4">
                    <div class="col col-md text-center">
                        <asp:Label ID="lblStatus" CssClass="TextBold" runat="server"></asp:Label>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md text-center">
                        <asp:Button ID="btnStatusOk" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnStatusOk_Click" />
                    </div>
                </div>
            </div>

            <div id="syncTable">
                <div class="modal-body">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" style="border-collapse: separate; height: 150px;">
                        <tr>
                            <td colspan="3" valign="top" align="left">
                                <strong>Sync Player Information to Selected Properties:</strong>
                            </td>
                        </tr>
                        <tr>
                            <td width="45%" valign="top">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row rounded" align="left">
                                            <strong>Properties Played</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:ListBox ID="ListPropertyPlayed" runat="server" CssClass="form-control form-control-sm pisp-height" SelectionMode="Multiple"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td width="10%" align="center">
                                <div class="form-group">
                                    <asp:LinkButton ID="BtnAdd" runat="server" CssClass="btn btn-sm" OnClick="BtnAdd_Click">
                                                            <i class="fas fa-2x fa-angle-right text-info"></i> 
                                    </asp:LinkButton>
                                </div>

                                <div class="form-group">
                                    <asp:LinkButton ID="Btnremove" runat="server" CssClass="btn btn-sm" OnClick="Btnremove_Click">
                                                            <i class="fas fa-2x fa-angle-left text-info"></i> 
                                    </asp:LinkButton>
                                </div>
                            </td>
                            <td width="45%" valign="top" align="right">
                                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                    <tr>
                                        <td class="alternate-row rounded" align="left">
                                            <strong>Selected Properties</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <%--<select name="select3"  size="4" multiple="multiple" style="width:100%">
																	<option value="Rule 1">None</option>
																</select>--%>
                                            <asp:ListBox ID="ListSelectedProperty" runat="server" CssClass="form-control form-control-sm pisp-height" SelectionMode="Multiple"></asp:ListBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>

                    </table>
                </div>
                <div class="modal-footer text-right">
                    <asp:LinkButton ID="hdnLnkSync" runat="server" CssClass="displayNone" OnClick="hdnLnkSync_Click"></asp:LinkButton>
                    <asp:Button ID="BtnSync" runat="server" Text="Next" CssClass="btn btn-sm btn-info" OnClick="BtnSync_Click" />
                    <asp:Button ID="imgStopSync" Text="Stop" CssClass="btn btn-sm btn-secondary" runat="server" OnClick="imgStopSync_Click" />
                    <asp:HiddenField runat="server" ID="hdnSync" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
