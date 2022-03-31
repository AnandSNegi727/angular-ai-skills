<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddTerminals_Popup.aspx.cs"
    Inherits="HA.HALo.WebApp.AddTerminals_Popup" %>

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

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <!--Model window script-->
    <script language="javascript" type="text/javascript">
        function CancelPopup() {
            parent.hideModalPopup('lgCommonModalPopup1');
            //parent.FramePopUp1.src = "about:blank";
            //parent.dialog1.style.display = 'None';
            //parent.mask.style.display = 'None';
            //var url = sessionStorage.getItem("CurrentUrl");

            //hideModalPopup('lgCommonModalPopup1');

            //if ((url !== "") && (url !== "undefined")) {
            //    url = '"' + url + '"';
            //    window.location = url;
            //    parent.Reset();
            //}
        }
        function CancelMessagePopup() {
            document.getElementById('messagepopup').style.display = 'None';
            CancelPopup();
        }
        function AutoClose() {
            setInterval(function () { CancelMessagePopup(); }, 5000);

        }
    </script>
    <style>
        .igdw_BodyEdgeRight {
            width: 0px;
            border-left: solid 1px #666666;
        }

        .igdw_BodyEdgeLeft {
            width: 0px;
            border-left: solid 1px #666666;
        }

        .igdw_BodyContent {
            height: 215px !important;
            border-bottom: solid 1px #666666;
        }

        .igdw_HeaderCornerLeft {
            width: 0px;
        }

        .igdw_HeaderCornerRight {
            width: 1px;
        }

        .popup-header .igdw_HeaderContent {
            background: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hdnHalo" runat="server" />
        <asp:HiddenField ID="hdnPOSTerminalId" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="modal-body">
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblHaloID" Text="Revenue Center Name" runat="server"></asp:Label>
                    <asp:TextBox ID="txtHaloID" runat="server" CssClass="form-control form-control-sm" MaxLength="50"></asp:TextBox>
                </div>
                <div class="col col-md">
                    <asp:Label ID="lblPOSTerminalID" Text="Revenue Center #" runat="server"></asp:Label>
                    <asp:TextBox ID="txtPOSTerminalID" runat="server" MaxLength="100" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Label ID="lblProperty" Text="Property" runat="server"></asp:Label>
                    <asp:DropDownList runat="server" ID="ddlPropertyName" CssClass="form-control form-control-sm" AutoPostBack="False">
                    </asp:DropDownList>
                </div>
                <div class="col col-md mt-3">
                    <div class="form-check">
                        <asp:CheckBox ID="chkIsActive" Checked="True" runat="server" Text="Active" />
                    </div>
                </div>
            </div>

            <div class="row form-group">
                <div class="col col-md text-center">
                    <asp:Label ID="lblStatus" ForeColor="Red" runat="server"></asp:Label>
                </div>
            </div>
            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtHaloID"
                        ValidationExpression="^[a-zA-Z0-9_\s]*$" ErrorMessage="*Alpha Numeric" ValidationGroup="btnSave"></asp:RegularExpressionValidator>--%>
        </div>
        <div class="modal-footer text-right">
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick='Javascript:CancelPopup();' />
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" ValidationGroup="btnSave" OnClick="btnSave_OnClick" />
        </div>
        <div id="messagepopup" style="height: 100px!important;">
            <ig:WebDialogWindow ID="wdwMessagePopUp" runat="server" Height="250px" InitialLocation="Centered"
                Modal="True" Moveable="False" Width="450px">
                <Header CaptionText="Revenue Centers" CssClass="popup-header bg-color popuphead">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <ContentPane>
                    <Template>
                        <div style="text-align: center;" align="left">
                            <table class="grid" style="width: 100%; height: 25px; margin-top: 25px;">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblMessage" runat="server" Style="text-align: center;" Font-Bold="True"
                                            Font-Size="Small"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <div align="center" style="margin-top: 90px;">
                                            <asp:Button runat="server" ID="btnOk" OnClientClick="CancelMessagePopup()" CssClass="btn small okbtn"
                                                Text="OK" OnClick="btnOk_OnClick" />
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
            </ig:WebDialogWindow>
        </div>
    </form>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
    <script type="text/javascript" src="Scripts/webapp-master.js"></script>

</body>
</html>
