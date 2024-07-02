<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageOfferProperties.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageOfferProperties" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="col-12 col-md-12">
        <div class="card card-outline card-info">
            <div class="card-header">
                <h3 class="card-title">Property Groups </h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>
            <div class="card-body">
                <asp:Panel ID="pnlPropertyGroup" runat="server" CssClass="WFull WFull2">
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlPropertyGroupList" runat="server" DefaultButton="btnApplyFilter">

                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="All" Value="All" />
                                    <asp:ListItem Text="Active" Value="Active" />
                                    <asp:ListItem Text="Inactive" Value="Inactive" />
                                </asp:DropDownList>
                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm mt-1" placeholder="Search"></asp:TextBox>
                                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="display: none;"
                                    OnClick="btnApplyFilter_Click" />

                                <asp:ListBox ID="lstPropertyGroup" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True"
                                    Style="height: 334px;" OnSelectedIndexChanged="lstPropertyGroup_OnSelectedIndexChanged"></asp:ListBox>

                                <asp:HiddenField ID="hidActiveFilter" runat="server" />
                                <asp:HiddenField ID="hdnPropertyGroupID" runat="server" />
                            </asp:Panel>
                        </div>
                        <div class="col-9 col-md-9">
                            <asp:Panel ID="pnlPropertyGroupDetail" runat="server">
                                <div class="card">
                                    <div class="card-header">
                                        <h3 class="card-title">Property Group Details</h3>
                                        <div class="card-tools">
                                            <asp:LinkButton ID="btnAddRecord" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Property Group" OnClick="btnAddRecord_OnClick">
                                            <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>

                                            <asp:ImageButton ID="qwsw" runat="server" AlternateText="Add" CssClass="GoRight" Style="display: none;"
                                                ImageUrl="~/Images/AddEvent.png" ToolTip="Add Property Group" OnClick="btnAddRecord_OnClick" />
                                        </div>
                                    </div>
                                    <div class="card-body">
                                        <asp:Panel ID="pnlInnerProperty" runat="server">
                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    <asp:Label ID="lblPropertyGroupName" runat="server" Text="Name:"></asp:Label>
                                                    <asp:TextBox ID="txtPropertyGroupName" MaxLength="255" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>

                                                </div>
                                                <div class="col col-md">
                                                    <asp:Label ID="lblDisplayValue" runat="server" Text="Display Value:"></asp:Label>
                                                    <asp:TextBox ID="txtDisplayValue" MaxLength="255" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>

                                                </div>
                                                <div class="col col-md">
                                                    <asp:Label ID="lblPropertyCode" runat="server" Text="Property Code:"></asp:Label>
                                                    <asp:TextBox ID="txtPropertyCode" MaxLength="2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <div class="form-check mt-3">
                                                        <asp:CheckBox runat="server" ID="chkIsActive" Text="Active" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row form-group">

                                                <div class="col-4 col-md-4">
                                                    <asp:Panel ID="pnlExclude" runat="server" DefaultButton="btnFilter1">
                                                        <asp:Label ID="Label8" Text="Exclude" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtFilter1" runat="server" CssClass="form-control form-control-sm" placeholder="Search"></asp:TextBox>
                                                        <asp:ImageButton ID="btnFilter1" runat="server" ImageUrl="~/Images/buttonFilter.png"
                                                            CssClass="GoLeft" Style="margin-left: 0px; display: none;" OnClick="btnFilter1_Click" />

                                                        <asp:ListBox ID="lstProperty" runat="server" Visible="false" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" Style="height: 160px;"></asp:ListBox>
                                                        <asp:ListBox ID="lstProperty1" runat="server" CssClass="form-control form-control-sm border-top-0"
                                                            SelectionMode="Multiple" Style="height: 160px;"></asp:ListBox>

                                                    </asp:Panel>

                                                </div>

                                                <div class="col-1 col-md-1 text-center pt-3">
                                                    <asp:LinkButton runat="server" ID="btnAdd" class="btn h-auto w-auto" OnClick="BtnAdd_Click">
                                                    <i class="fas fa-2x fa-angle-right text-info"></i>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton runat="server" ID="btnAddAll" class="btn h-auto w-auto" OnClick="BtnAddall_Click">
                                                        <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton runat="server" ID="btnRemoveAll" class="btn h-auto w-auto" OnClick="BtnRemoveall_Click">
                                                    <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                    </asp:LinkButton>

                                                    <asp:LinkButton runat="server" ID="btnRemove" class="btn h-auto w-auto" OnClick="Btnremove_Click">
                                                    <i class="fas fa-2x fa-angle-left text-info"></i>
                                                    </asp:LinkButton>

                                                </div>

                                                <div class="col-4 col-md-4">
                                                    <asp:Panel ID="pnlInclude" runat="server" DefaultButton="btnFilter2">
                                                        <asp:Label ID="Label11" Text="Include" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtFilter2" runat="server" CssClass="form-control form-control-sm" placeholder="Search"></asp:TextBox>
                                                        <asp:ImageButton ID="btnFilter2" runat="server" CssClass="GoLeft" ImageUrl="~/Images/buttonFilter.png" Style="margin-left: 0px; display: none;" OnClick="btnFilter2_Click" />
                                                        <asp:ListBox ID="lstPropertyAssign" runat="server" Visible="false" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" Style="height: 160px;"></asp:ListBox>
                                                        <asp:ListBox ID="lstPropertyAssign1" runat="server" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" Style="height: 160px;"></asp:ListBox>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col col-md text-center">
                                                    <asp:Label ID="lblErrorMsg" runat="server" CssClass="error" Text="Error Message"></asp:Label>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>

                                    <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_OnClick" />
                                    </asp:Panel>
                                </div>

                            </asp:Panel>
                        </div>
                    </div>
                </asp:Panel>

            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
