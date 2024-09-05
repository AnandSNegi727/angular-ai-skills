<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManagePOSTerminals.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManagePOSTerminals" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="updRevCenter" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("RevenureCenterHeader") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col col-md">
                                    <ul class="nav nav-pills pb-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTerminals" runat="server" CssClass="nav-link active" Text="<%$Resources:RevenueCenterButtonText %>" ToolTip="<%$Resources:RevenueCenterButtonText %>" OnClick="imgBtn_OnClick" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTerminalGroups" runat="server" CssClass="nav-link" Text="<%$Resources:RevenureCenterGroupButtonText %>" ToolTip="<%$Resources:RevenureCenterGroupButtonText %>" OnClick="imgBtn_OnClick" />
                                        </li>
                                    </ul>
                                </div>
                                <div class="col-1 col-md-1 mt-4 text-right">
                                    <asp:LinkButton ID="btnAddTerminal" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:AddButtonText %>" OnClientClick="ShowProgress();"  OnClick="btnAddTerminal_Click">
                                <i class="fa fa-plus"></i>     
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="row p-1 justify-content-center">
                                <div class="col-1 align-self-center">
                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner-terminal" role="status">
                                        <span class="sr-only"></span>
                                    </div>
                                </div>
                            </div>

                            <div class="row p-1 justify-content-center">
                                <div class="col-1 align-self-center">
                                </div>
                            </div>
                            <div id="divHiraricalGrid" runat="server" class="row form-group">
                                <div class="col col-md">
                                    <uc:uc_CustomGridview ID="revenueCenterGrid" runat="server"
                                        OnSelectedIndexChanged="revenueCenterGrid_SelectedIndexChanged"
                                        OnPageIndexChanged="revenueCenterGrid_PageIndexChanged"
                                        OnRowDataBound="revenueCenterGrid_RowDataBound"
                                        OnPositiveClicking="revenueCenterGrid_PositiveClicking"
                                        OnNegetiveClicking="revenueCenterGrid_NegativeClicking"
                                        ActionVisible="false" PositiveActionVisible="true" NegativeActionVisible="true"
                                        ActionPositiveText="Edit" ActionNegetiveText="Delete"
                                        ActionPositiveCss="btn btn-info" ActionCss="btn btn-danger" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-2 col-md-2">
                                    <asp:Button CssClass="btn btn-sm btn-block btn-outline-info" ID="btnActive" runat="server" Text="<%$Resources:ActiveButtonText %>" OnClick="btnManageTabs_Click" OnClientClick="ShowProgress();" />
                                </div>
                                <div class="col-2 col-md-2">
                                    <asp:Button CssClass="btn btn-sm btn-block btn-outline-info" ID="btnInactive" runat="server" Text="<%$Resources:InActiveButtonText %>"
                                        OnClick="btnManageTabs_Click" OnClientClick="ShowProgress();" />
                                </div>
                                <div class="col-2 col-md-2">
                                    <asp:Button CssClass="btn btn-sm btn-block btn-outline-info" ID="btnAll" runat="server" Text="<%$Resources:AllButtonText %>" OnClick="btnManageTabs_Click" OnClientClick="ShowProgress();" />
                                </div>
                            </div>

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
                    </div>
                </div>
            </div>
            <div id="hdnFields">
                <asp:HiddenField ID="hdnBtnStatus" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hdnTerminalId" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hdnRevenueCenterId" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hdnRevenueCenterName" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hdnPropertyId" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hdnActive" runat="server" ClientIDMode="Static" />
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div class="modal fade" id="dvAddEditRevenueCenter">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%= Localize("AddEditPopUp") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <asp:UpdatePanel runat="server" ID="upAddEdit" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row form-group">
                                <div class="col col-md">
                                    <asp:Label ID="lblLoyaltyID" Text="<%$Resources:RevenueCenterName %>" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtLoyaltyID" runat="server" CssClass="form-control form-control-sm" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col col-md">
                                    <asp:Label ID="lblPOSTerminalID" Text="<%$Resources:RevenueCenterNumber %>" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtPOSTerminalID" runat="server" MaxLength="100" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col col-md">
                                    <asp:Label ID="lblProperty" Text="<%$Resources:PropertyText %>" runat="server"></asp:Label>
                                    <asp:DropDownList runat="server" ID="ddlPropertyName" CssClass="form-control form-control-sm" AutoPostBack="False">
                                    </asp:DropDownList>
                                </div>
                                <div class="col col-md mt-3">
                                    <div class="form-check">
                                        <asp:CheckBox ID="chkIsActive" Checked="True" runat="server" Text="<%$Resources:ActiveText %>" />
                                    </div>
                                </div>
                            </div>

                            <div class="row pt-3 justify-content-center">
                                <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="subMessageSuccess">
                                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                    <asp:Label ID="lblSubMessageSuccess" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row pt-3 justify-content-center">
                                <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="subMessageError">
                                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                    <asp:Label ID="lblSubMessageError" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer text-right">
                            <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CancelText %>" CssClass="btn btn-sm btn-secondary" OnClientClick="HideAddEdit();" />
                            <button class="btn btn-info w-auto h-auto pull-right" id="authorizing-save" style="display: none" disabled>
                                <span class="spinner-border spinner-border-sm"></span>
                                <%= Localize("SaveText") %>
                            </button>
                            <asp:Button ID="btnSave" runat="server" Text="<%$Resources:SaveText %>" CssClass="btn btn-sm btn-info" ValidationGroup="btnSave" OnClientClick="ShowSaveLoadButton();" OnClick="btnSave_Click" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div class="modal fade" id="dvWarnModalPopup">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title" id="modelTitle"><%= Localize("DeletePopUpHeader") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upConfirmation" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <p>
                                <%= Localize("RevenueCenterDeleteMessage") %>
                            </p>
                        </div>
                        <div class="modal-footer text-right">
                            <button class="btn btn-sm btn-secondary" onclick="HideConfirmation();"><%= Localize("NoText") %></button>
                            <button class="btn btn-info w-auto h-auto pull-right" id="authorizing-confirmation" style="display: none" disabled>
                                <span class="spinner-border spinner-border-sm"></span>
                                <%= Localize("YesText") %>
                            </button>
                            <asp:Button runat="server" class="btn btn-sm btn-info" ID="btnYes" Text="<%$Resources:YesText %>" OnClientClick="ShowConfirmationLoadButton();" OnClick="btnYes_Click"></asp:Button>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function ShowProgress() {
            var spinner = document.getElementById("page-spinner-terminal");
            spinner.style.display = "block";
        }

        function ShowConfirmation() {
            $("#dvWarnModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideConfirmation() {
            $('#dvWarnModalPopup').modal('hide');
        }

        function ShowAddEdit() {
            $("#dvAddEditRevenueCenter").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAddEdit() {
            $('#dvAddEditRevenueCenter').modal('hide');
        }

        function ShowSaveLoadButton() {
            document.getElementById("authorizing-save").style.display = "block";
            document.getElementById("<%=btnSave.ClientID%>").style.display = "none";
        }

        function ShowConfirmationLoadButton() {
            document.getElementById("authorizing-confirmation").style.display = "block";
            document.getElementById("<%=btnYes.ClientID%>").style.display = "none";
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
