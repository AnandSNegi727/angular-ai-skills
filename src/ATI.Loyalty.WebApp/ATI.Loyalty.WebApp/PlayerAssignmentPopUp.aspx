<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerAssignmentPopUp.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerAssignmentPopUp" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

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

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>


    <script type="text/javascript">
        function closePopUp() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }
    </script>
    
</head>
<body>
    <form id="form1" runat="server">
        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body" style="height: 300px;">

                    <div class="row form-group">
                        <div class="col-6 col-md-6">
                            <asp:Label ID="lblPlayerID" Text="Player ID" runat="server"></asp:Label>
                            <asp:TextBox ID="txtPlayerID" ReadOnly="true" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-6 col-md-6">
                            <asp:Label ID="lblPlayerName" Text="Player Name" runat="server"></asp:Label>
                            <asp:TextBox ID="txtPlayerName" ReadOnly="true" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-2 col-md-2 mt-3">
                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                        </div>
                        <div class="col-2 col-md-2 form-check mt-3">
                            <asp:CheckBox ID="chkEarner" runat="server" Text="Earner" />
                        </div>
                        <div class="col-2 col-md-2 form-check mt-3">
                            <asp:CheckBox ID="chkRedeemer" Text="Redeemer" AutoPostBack="true" runat="server" />
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Label ID="lblError" runat="server"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="card-footer text-right">
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" ValidationGroup="Save" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
