<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="CompTerminalGroupMapping.aspx.cs" Inherits="ATI.Loyalty.WebApp.CompTerminalGroupMapping" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function ShowProgress() {
            var spinner = document.getElementById("page-spinner-revenuecenter");
            spinner.style.display = "block";            
        }

        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updRevCenter" runat="server">
        <ContentTemplate>
            <div runat="server" id="maincontent1">
                <div class="row">
                    <div class="col-12 col-md-12 col-sm-12">
                        <div class="card card-outline card-info">
                            <div class="card-header">
                                <h3 class="card-title"><%= Localize("HeaderText") %></h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>

                            <div class="card-body">
                                <div class="row">
                                    <div class="col-12 col-md-12">
                                        <div class="card">
                                            <div class="card-header">
                                                <ul class="card-title nav nav-pills ml-auto p-2">
                                                    <li class="nav-item">
                                                        <asp:LinkButton runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutletTypes %>" ID="btnOutletTypes" OnClientClick="ShowProgress();" OnClick="btnOutletTypes_Click" />
                                                    </li>
                                                    <li class="nav-item">
                                                        <asp:LinkButton runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutlet %>" ID="btnOutlets" OnClientClick="ShowProgress();" OnClick="btnOutlets_Click" />
                                                    </li>
                                                    <li class="nav-item">
                                                        <asp:LinkButton runat="server" CssClass="nav-link" Text="<%$Resources:Global, PaymentMapping %>" ID="btnPosMapping" OnClientClick="ShowProgress();" OnClick="btnPosMapping_Click" />
                                                    </li>
                                                    <li class="nav-item">
                                                        <asp:LinkButton runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageCompItems %>" ID="btnCompItems" OnClientClick="ShowProgress();" OnClick="btnCompItems_Click" />
                                                    </li>
                                                    <li class="nav-item">
                                                        <asp:LinkButton runat="server" CssClass="nav-link active" Text="<%$Resources:Global, RevenueCenterGroupMapping %>" ID="btnTerminalGroupMapping" OnClientClick="ShowProgress();" OnClick="btnTerminalGroupMapping_Click" />
                                                    </li>
                                                </ul>
                                            </div>

                                            <div class="card-body">
                                                <div class="row form-group">
                                                    <div class="col col-md pl-4">
                                                        <div class="form-check form-check-inline">
                                                            <asp:RadioButton ID="rblRevenueToComps" runat="server" Text="<%$Resources:RevenueCenterToComps %>" AutoPostBack="true" Checked="true" OnCheckedChanged="rblRevenueToComps_CheckedChanged" />
                                                        </div>
                                                        <div class="form-check form-check-inline">
                                                            <asp:RadioButton ID="rblCompsToRevenue" runat="server" Text="<%$Resources:CompToRevenueCenterGroup %>" AutoPostBack="true" OnCheckedChanged="rblCompsToRevenue_CheckedChanged" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row p-1 justify-content-center">
                                                    <div class="col-1 align-self-center">
                                                        <div class="spinner-border text-info" style="display: none;" id="page-spinner-revenuecenter" role="status">
                                                            <span class="sr-only"></span>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row p-1 justify-content-center">
                                                    <div class="col-1 align-self-center">
                                                    </div>
                                                </div>
                                                <asp:Panel ID="pnlRevenueToComps" runat="server">
                                                    <div class="row form-group">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblProp" runat="server" Text="<%$Resources:PropertyLabel %>"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlPropertyRevenue" runat="server" Enabled="True" CssClass="form-control form-control-sm searchable" AutoPostBack="True" OnSelectedIndexChanged="ddlPropertyRevenue_SelectedIndexChanged" onchange="ShowProgress();">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblRevenue" runat="server" Text="<%$Resources:RevenueCenterGroupLabel %>"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlRevenueCenterGroup" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="True" OnSelectedIndexChanged="ddlRevenueCenterGroup_SelectedIndexChanged" onchange="ShowProgress();">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <asp:Panel ID="pnlNew" runat="server" CssClass="row">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="Label1" Text="<%$Resources:CompLabel %>" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label6" Text="<%$Resources:IncludeLabel %>" runat="server"></asp:Label>
                                                            <asp:TextBox ID="txtIncludeCompSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search" AutoPostBack="true" OnTextChanged="TxtIncludeCompSearch_OnTextChanged"></asp:TextBox>

                                                            <asp:ListBox ID="lstCompInclude" runat="server" DataTextField="CompName" DataValueField="CompMasterId" SelectionMode="Multiple" CssClass="form-control form-control-sm border-top-0" Style="height: 140px;"></asp:ListBox>
                                                        </div>

                                                        <div class="col-1 col-md-1 text-center pt-3">
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="btnAddComp" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnAddCompOne_Click">
                                                                <i class="fas fa-2x fa-angle-right text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="btnAddAllComp" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnAddCompAll_Click">
                                                                <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="btnRemoveAllComp" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnRemoveCompAll_Click">
                                                                <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="btnRemoveComp" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnRemoveCompOne_Click">
                                                                <i class="fas fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label4" Text="<%$Resources:ExcludeLabel %>" runat="server"></asp:Label>
                                                            <asp:TextBox ID="txtExcludeCompSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search" AutoPostBack="true" OnTextChanged="TxtExcludeCompSearch_OnTextChanged"></asp:TextBox>

                                                            <asp:ImageButton ID="btnNotIncludedSearch" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludedSearch_Click" CssClass="form-control form-control-sm" Visible="false" />
                                                            <asp:ListBox ID="lstCompIDExclude" runat="server" DataTextField="CompName" DataValueField="CompMasterId" SelectionMode="Multiple" CssClass="form-control form-control-sm" Style="border-top: none; height: 140px;"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                </asp:Panel>

                                                <asp:Panel ID="pnlCompToRevenue" runat="server" Visible="false">
                                                    <div class="row form-group">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PropertyLabel %>"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlProperty" runat="server" Enabled="True" CssClass="form-control form-control-sm searchable" AutoPostBack="True" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" onchange="ShowProgress();">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblCompName" runat="server" Text="<%$Resources:CompLabel %>"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlCompName" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="True" OnSelectedIndexChanged="ddlCompName_SelectedIndexChanged" onchange="ShowProgress();">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <asp:Panel ID="Panel1" runat="server" CssClass="row">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="Label3" Text="<%$Resources:RevenueCenterGroupLabel %>" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label5" Text="<%$Resources:IncludeLabel %>" runat="server"></asp:Label>
                                                            <asp:TextBox ID="txtIncludeRevenueSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search" AutoPostBack="true" OnTextChanged="TxtIncludeRevenueSearch_OnTextChanged"></asp:TextBox>

                                                            <asp:ImageButton ID="btnIncludeRevenueSearch" Style="margin-left: 178px; margin-top: -30px; vertical-align: top; height: 21px;" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnIncludeRevenueSearch_Click" Visible="false" />

                                                            <asp:ListBox ID="lstLocation2" runat="server" Style="height: 140px; border-top: none;" DataTextField="GroupName" DataValueField="TerminalGroupID" SelectionMode="Multiple" CssClass="form-control form-control-sm"></asp:ListBox>
                                                        </div>

                                                        <div class="col-1 col-md-1 text-center pt-3">
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="LinkButton1" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnAddOne_Click">
                                                                        <i class="fas fa-2x fa-angle-right text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="LinkButton2" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnAddAll_Click">
                                                                        <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="LinkButton3" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnRemoveAll_Click">
                                                                        <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col">
                                                                    <asp:LinkButton runat="server" ID="LinkButton4" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnRemoveOne_Click">
                                                                        <i class="fas fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="Label2" Text="<%$Resources:ExcludeLabel %>" runat="server"></asp:Label>
                                                            <asp:TextBox ID="txtNotIncludeRevenueSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search" AutoPostBack="true" OnTextChanged="TxtNotIncludeRevenueSearch_OnTextChanged"></asp:TextBox>

                                                            <asp:ImageButton ID="btnNotIncludeRevenueSearch" Style="margin-left: 178px; margin-top: -30px; vertical-align: top; height: 21px;" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludeRevenueSearch_Click" Visible="false" />

                                                            <asp:ListBox ID="lstLocation1" runat="server" Style="height: 140px; border-top: none;" DataTextField="GroupName" DataValueField="TerminalGroupID" SelectionMode="Multiple" CssClass="form-control form-control-sm"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>

                                                </asp:Panel>

                                                <div class="row pt-3 justify-content-center">
                                                    <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="successmessage">
                                                        <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                        <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="row pt-3 justify-content-center">
                                                    <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                        <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull">
                                                    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CancelText %>" CssClass="btn btn-sm btn-secondary"
                                                        OnClientClick="ShowProgress();" OnClick="btnCancel_Click" />
                                                    <asp:Button ID="btnSave" runat="server" Text="<%$Resources:SaveText %>" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnSave_Click" />
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
                <asp:HiddenField ID="hidID" runat="server" />
                <asp:HiddenField ID="hidTabName" runat="server" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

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
                    <h4 class="modal-title">Revenue Center Group Mapping</h4>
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
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
