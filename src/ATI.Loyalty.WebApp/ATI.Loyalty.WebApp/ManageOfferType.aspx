<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageOfferType.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageOfferType" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('.ig-dialog .ig_Header').addClass('bg-color');
            var msg = $('#ctl00_ContentPlaceHolder1_hdnMessage').val();
            if (msg != '') {
                parent.showModelPopup('Alert', '', 'warn', msg, '', '');
            }
        });
    </script>
</asp:Content>

<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hdnMessage" runat="server" />
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Offer Types</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlTypes" runat="server" DefaultButton="btnApplyFilter">

                                <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm" OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged">
                                    <asp:ListItem Text="All" Value="All" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>

                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm mt-1" placeholder="Search"></asp:TextBox>
                                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter" OnClick="btnApplyFilter_Click"
                                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px; display: none;" />

                                <asp:ListBox ID="lstType" runat="server" CssClass="form-control border-top-0" AutoPostBack="True" OnSelectedIndexChanged="lstType_SelectedIndexChanged" Style="height: 420px;"></asp:ListBox>

                                <div class="RevColor" style="padding: 5px; display: none;">
                                    <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;" OnClick="btnActive_Click">Active</asp:LinkButton>|
            <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
            <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnAll_Click">All</asp:LinkButton>
                                </div>
                                <asp:HiddenField ID="hidActiveFilter" runat="server" />
                                <asp:HiddenField ID="hdnOfferTypeId" runat="server" />
                            </asp:Panel>

                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Offer Type Detail</h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Offer Type" OnClick="btnAddType_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:Panel ID="pnlTypeDetail" runat="server" CssClass="card-body text-left">
                                    <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                                                <asp:TextBox ID="txtName" OnTextChanged="txtName_OnTextChanged" AutoPostBack="True" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="30"></asp:TextBox>
                                            </div>
                                            <div class="col-2 col-md-2">
                                                <asp:Label ID="lblCode" runat="server" Text="Code:"></asp:Label>
                                                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="2"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3 text-center">
                                                <div class="form-check mt-3">
                                                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" Enabled="false" />
                                                </div>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <div class="form-check mt-3">
                                                    <asp:CheckBox ID="chkWebAppRedemable" runat="server" Checked="true"
                                                        Text="Is Redeemable" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col col-md"></div>
                                            <div class="col col-md"></div>
                                        </div>

                                        <div id="subtypediv" class="row form-group" runat="server" visible="true">
                                            <div class="col col-md">
                                                <asp:Label ID="lblsubtype" runat="server" Text="Subtypes" Style="font-weight: bold"></asp:Label>
                                            </div>
                                            <div class="col col-md text-right">
                                                <asp:Button ID="btnAddSubtype" runat="server" Text="Add Subtype" OnClick="btnAddSubtype_Click"
                                                    CssClass="btn btn-sm btn-info" />
                                            </div>
                                        </div>

                                        <asp:Panel ID="grid" runat="server" CssClass="row form-group">
                                            <div class="col col-md">
                                                <ig:WebDataGrid ID="wdgOfferTypes" runat="server" Width="100%" Height="235px" InitialDataBindDepth="-1" EnableDataViewState="True"
                                                    AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0" DataKeyFields="OfferSubTypeId,OfferTypeId" key="OfferSubTypeId,OfferTypeId"
                                                    StyleSetName="Default" CssClass="GoRight" OnDataFiltered="OfferGrid_DataFiltered">
                                                    <Columns>
                                                        <ig:BoundDataField DataFieldName="OfferSubTypeId" Key="OfferSubTypeId" Hidden="true">
                                                            <Header Text=""></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="OfferSubTypeName" Key="OfferSubTypeName">
                                                            <Header Text="Subtype Name"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="OfferSubTypeCode" Key="OfferSubTypeCode">
                                                            <Header Text="Code"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:TemplateDataField Width="60" Key="OfferTypeId">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="btnDeleteSubType" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnDeleteSubType_OnClick" CssClass="hand" />
                                                            </ItemTemplate>
                                                        </ig:TemplateDataField>
                                                    </Columns>
                                                    <Behaviors>
                                                        <ig:Filtering EnableInheritance="True">
                                                            <ColumnFilters>
                                                            </ColumnFilters>
                                                        </ig:Filtering>
                                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                        </ig:Selection>
                                                        <ig:ColumnResizing Enabled="true">
                                                            <ColumnSettings>
                                                                <ig:ColumnResizeSetting EnableResize="true" />
                                                            </ColumnSettings>
                                                        </ig:ColumnResizing>
                                                    </Behaviors>
                                                </ig:WebDataGrid>
                                            </div>
                                        </asp:Panel>

                                        <div class="row">
                                            <div class="col col-md text-center">
                                                <asp:Label ID="lblErrorMsg" runat="server" CssClass="error"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </asp:Panel>

                                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
                                        CssClass="btn btn-sm btn-secondary " />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"
                                        CssClass=" btn btn-sm btn-info" />
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <ig:WebDialogWindow ID="wdwSubType" runat="server" Modal="True"
        Width="600px" WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight">
        <ContentPane>
            <Template>
            </Template>
        </ContentPane>
        <Header CaptionText="">
        </Header>

        <AutoPostBackFlags WindowStateChange="On" />
    </ig:WebDialogWindow>

    <div class="modal fade" id="subTypeModal">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title" id="modelTitle">ADD SUBTYPE</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <asp:Panel ID="pnlPopupAddSubtype" runat="server">
                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblSubtype1" runat="server" Text="Subtype:"></asp:Label>
                                <asp:TextBox ID="txtSubtype" runat="server" CssClass="form-control form-control-sm" MaxLength="50"></asp:TextBox>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblCodePopup" runat="server" Text="Code:"></asp:Label>
                                <asp:TextBox ID="txtCodePopup" runat="server" CssClass="form-control form-control-sm" MaxLength="1"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md text-center">
                                <asp:Label runat="server" ID="lblSubTypeErrorMsg" CssClass="error"></asp:Label>
                            </div>
                        </div>
                    </asp:Panel>
                </div>
                <div class="card-footer text-right">
                    <asp:Button ID="btnPopCancel" runat="server" Text="Cancel" OnClick="btnPopCancel_Click"
                        CssClass="btn btn-sm btn-secondary " />
                    <asp:Button ID="btnPopSave" runat="server" Text="Save" OnClick="btnPopSave_Click"
                        CssClass="btn btn-sm btn-info" />
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript">

        function showSubTypeModelPopup() {
            $("#subTypeModal").modal({ backdrop: 'static', keyboard: false });

        }

        function hideSubTypeModelPopup() {
            $("#subTypeModal").modal('hide');
        }

    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
