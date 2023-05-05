<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerGroups_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerGroups_Popup" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript">

    function SetGroupMasterID(sender) {
        $('#<%=hdnGroupMasterID.ClientID%>').val(sender.innerText);
        }

      </script>
</head>
<body>
    <form id="PlayerGroups" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="divPlayerGroups" class="modal fade">
            <div class="modal-dialog" style="max-width:2000px">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Select Groups</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-12">
                                <asp:Repeater ID="repeaterPlayerGroups" runat="server" OnItemDataBound="repeaterPlayerGroups_ItemDataBound">
                                    <HeaderTemplate>
                                                    <table class="table table-head-fixed text-nowrap">
                                                        <tr>
                                                            <th><asp:Label runat="server" ID="lblHeaderGroupName" Visible="true"
                                                                Text="<%Resources:GroupName%>" /></th>
                                                            <th><asp:Label runat="server" ID="lblHeaderGroupTypeName" Visible="true"
                                                                Text="<%Resources:GroupTypeName%>" /></th>
                                                            <th><asp:Label runat="server" ID="lblHeaderGroupStartDate" Visible="true"
                                                                Text="<%Resources:GroupStartDate%>" /></th>
                                                            <th><asp:Label runat="server" ID="lblHeaderGroupEndDate" Visible="true"
                                                                Text="<%Resources:GroupEndDate%>" /></th>
                                                        </tr>
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="lblGroupMasterId" Visible="false"
                                                                Text='<%# Eval("GroupMasterID") %>' />
                                                            <asp:HyperLink runat="server" Enabled="true" ID="lnkGroupName" Text='<%# Eval("GroupName") %>'
                                                                Visible="true" OnClientClick="SetGroupMasterID(this);"/>
                                                        </td>
                                                            <td><asp:Label runat="server" ID="lblHeaderGroupTypeName" Visible="true"
                                                                Text='<%# Eval("GroupTypeName") %>' /></td>
                                                            <td><asp:Label runat="server" ID="lblHeaderGroupStartDate" Visible="true"
                                                                Text='<%# Eval("GroupStartDate") %>' /></td>
                                                            <td><asp:Label runat="server" ID="lblHeaderGroupEndDate" Visible="true"
                                                                Text='<%# Eval("GroupEndDate") %>' /></td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </table>
                                                </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 text-right">
                                <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:Cancel %>" ToolTip="<%$Resources:Cancel %>" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField ID="hdnGroupMasterID" runat="server" OnValueChanged="hdnGroupMasterID_ValueChanged" />
    </form>
</body>
</html>
