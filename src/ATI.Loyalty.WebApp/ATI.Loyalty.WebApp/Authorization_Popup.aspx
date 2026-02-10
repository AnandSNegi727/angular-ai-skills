<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Authorization_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.Authorization_Popup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="hdnOverrideTypeID" Value="0" runat="server" />
        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <div class="modal-body" style="height: 350px">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <div class="row form-group">
                        <div class="col col-md" id="dvLoginName" runat="server">
                            <asp:Label ID="lblUserId" Text="UserID:" runat="server"></asp:Label>
                            <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:Label ID="reqUsername" Text="Required" runat="server" CssClass="error"></asp:Label>
                        </div>
                        <div class="col col-md" id="dvPass" runat="server">
                            <asp:Label ID="Label1" Text="Password:" runat="server"></asp:Label>
                            <asp:TextBox ID="TxtAuthorisationPwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:Label ID="reqPass" Text="Required" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md" id="dvReason" runat="server">
                            <asp:Label ID="Label2" Text="Reason:" runat="server"></asp:Label>
                            <asp:DropDownList ID="ddlLinkReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlUnLinkReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlTierReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlAdjustChoiceCredit" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlAdjustGift" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlAdjustBalance" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlAdjustEntriesReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlPendingEarningReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlDeleteDAPReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlPropertyDAPReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlDeleteProperty86" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlEditDapAccount" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlExclusionReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlDeleteExclusionReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlIssueComp" runat="server" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlBucketReason" runat="server" CssClass="form-control form-control-sm" />
                            <asp:Label ID="reqReason" Text="Required" runat="server" CssClass="error"></asp:Label>
                        </div>

                        <div class="col col-md" id="dvComment" runat="server">
                            <asp:Label ID="Label4" Text="Comment:" runat="server"></asp:Label>
                            <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:Label ID="reqComment" Text="Required" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>

                    <div class="row ">
                        <div class="col text-center">
                            <asp:Label ID="lblError" runat="server" CssClass="error" />
                        </div>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
        <div class="modal-footer">
            <asp:Button ID="btnpopupCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="Cancel();" OnClick="btnPopupCancel_Click" />
            <asp:Button ID="btnPopupSubmit" OnClientClick="startProgressBar();" Text="Submit" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnPopupSubmit_Click" />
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

    <script type="text/javascript">
        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});
        }

        function startProgressBar() {

        }

        function StopProgressBar() {

        }

        function Cancel() {
            parent.hideAuthorizationPopup();
        }

        $(document).ready(function () {
            $('.searchable').select2({});
        });
    </script>
</body>
</html>
