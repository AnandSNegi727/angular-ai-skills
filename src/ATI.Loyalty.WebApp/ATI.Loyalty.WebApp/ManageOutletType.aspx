<%@ Page Title="Outlet Type Types" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageOutletType.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageOutletType" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="ManageOutlet" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Outlet Types</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlExtStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlExtStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="OutletTypeSearchList()" onsearch="OutletTypeSearchList()" runat="server" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:ListBox ID="lstMain" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height:352px; border-top: none;" OnSelectedIndexChanged="lstMain_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOutletTypes" runat="server" CssClass="nav-link active" Text="<%$Resources:Global, ManageOutletTypes %>" OnClick="btnOutletTypes_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOutlets" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutlet %>" OnClick="btnOutlets_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnPosMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, PaymentMapping %>" OnClick="btnPosMapping_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCompItems" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageCompItems %>" OnClick="btnCompItems_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTerminalGroupMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, RevenueCenterGroupMapping %>" OnClick="btnTerminalGroupMapping_Click" />
                                        </li>
                                    </ul>

                                    <div class="card-tools" style="margin: 28px;">
                                        <asp:LinkButton ID="btnAddOutletType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Outlet Type" OnClick="btnAddOutletType_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height:200px;">
                                    <div class="row">
                                        <div class="col-6 col-md-6">
                                            <div class="form-group">
                                                <asp:Label ID="lblOutletType" runat="server" Text="Outlet Type"></asp:Label>
                                                <asp:TextBox ID="txtName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="form-group">
                                                <asp:Label ID="lblDesc" runat="server" Text="Outlet Type Description"></asp:Label>
                                                <asp:TextBox ID="txtDesc" CssClass="form-control form-control-sm" TabIndex="30" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-6 col-md-6">
                                            <div class="form-group m-4">
                                                <div>
                                                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                </div>
                                                <div>
                                                    <asp:CheckBox ID="chkExternal" runat="server" Text="External" />
                                                </div>
                                                <div>
                                                    <asp:CheckBox ID="chkFreePlay" runat="server" Text="Freeplay" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:UpdateProgress ID="updateProgress" runat="server">
        <ProgressTemplate>
            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
     <div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Manage Outlet Types</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("ContinueText") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn small btn-secondary" OnClick="btnDialogCancel_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="btn small btn-primary" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidOutletTypeID" runat="server" />
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hidSelectedOutletType" runat="server" />
    <script type="text/javascript">
        function OutletTypeSearchList() {

            var selectionEl = document.getElementById('<%= lstMain.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);                     
        };

        function HideWarningModal() {            
            $('#ViewWarningModal').modal('hide');
        };
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
