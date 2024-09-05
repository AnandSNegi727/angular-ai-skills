<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageOfferDisclaimers.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageOfferDisclaimers" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Offer Disclaimers</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlManageOfferDisclamerList" runat="server" DefaultButton="btnApplyFilter">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged">
                                    <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                    <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>

                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm mt-1" placeholder="Search"></asp:TextBox>
                                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px; display: none;" OnClick="btnApplyFilter_Click" />
                                <asp:ListBox ID="lstManageOfferDisclamer" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True" DataValueField="OfferDisclaimerId" DataTextField="OfferDisclaimerName" Height="428px" OnSelectedIndexChanged="lstManageOfferDisclamer_SelectedIndexChanged"></asp:ListBox>
                                <asp:HiddenField ID="hidActiveFilter" runat="server" />
                                <asp:HiddenField ID="hdnManageOfferDisclamerID" runat="server" />
                            </asp:Panel>

                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Offer Disclaimers Details</h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddManageOfferDisclamer" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Offer Disclaimers" OnClick="btnAddManageOfferDisclamer_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:Panel ID="pnlManageOfferDisclamerDetail" runat="server" CssClass="card-body">
                                    <asp:Panel ID="pnlInnerProperty" runat="server">

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblManageOfferName" runat="server" Text="Name:"></asp:Label>
                                                <asp:TextBox ID="txtManageOffer" MaxLength="25" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3 mt-3">
                                                <div class="form-check">
                                                    <asp:CheckBox ID="chkManageOfferDisclamer" runat="server" Text=" Active" Checked="true" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblManageOffer" runat="server" Text="Offer Type:"></asp:Label>
                                                <asp:DropDownList ID="ddlManageOfferType" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlManageOfferType_SelectedIndexChanged" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblManageSubtype" runat="server" Text="Offer SubType:"></asp:Label>
                                                <ig:WebDropDown CssClass="form-control form-control-sm" ID="ddlManageOfferSubType" runat="server" EnablePaging="false" ValueField="AddressTypeMasterID" TextField="AddressTypeMaster" class="form-control" EnableCustomValues="false" DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false" EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true" EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true">
                                                    <ClientEvents Initialize="initDropDown" />
                                                </ig:WebDropDown>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblManageProperty" runat="server" Text="Property / Property Group:"></asp:Label>
                                                <ig:WebDropDown CssClass="form-control form-control-sm" ID="ddlManageOfferProperty" runat="server"
                                                    Style="vertical-align: middle; display: inline-block;" EnablePaging="false" EnableCustomValues="false"
                                                    ValueField="AddressTypeMasterID" TextField="AddressTypeMaster" class="form-control"
                                                    DropDownContainerWidth="200px" DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false"
                                                    EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                                    EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true">
                                                    <ClientEvents Initialize="initDropDown" />
                                                </ig:WebDropDown>
                                            </div>

                                        </div>

                                        <div class="row form-group">
                                            <div class="col col-md">
                                                <asp:Label ID="lblManageDisclaimer" runat="server" Text="Disclaimer Text"></asp:Label>
                                                <asp:TextBox ID="txtManagerDisclaimer" Height="150px" runat="server" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblDisclaimers" runat="server" Text="Disclaimer"></asp:Label>
                                                <asp:DropDownList ID="ddlDisclaimer" runat="server" CssClass="form-control form-control-sm">
                                                </asp:DropDownList>

                                            </div>
                                            <div class="col-1 col-md-1 mt-3 pt-1">
                                                <asp:Button ID="btnAdd" runat="server" Text="+" Width="30px" Height="30px" CssClass=" btn btn-sm btn-info" OnClick="btnAdd_Click" />
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblErrorMsg" runat="server" CssClass="error"></asp:Label>
                                        </div>
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Visible="true" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </asp:Panel>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <script type="text/javascript">
        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        // For Closing DropDown-------------------------
        var onSubTypeDropDownClick = false;
        var onPropertyDropDownClick = false;
        $(document).click(function (e) {

            if (!onSubTypeDropDownClick) {
                ig_controls.<%=ddlManageOfferSubType.ClientID%>.closeDropDown();
            }
            if (!onPropertyDropDownClick) {
                ig_controls.<%=ddlManageOfferProperty.ClientID%>.closeDropDown();
            }
            onSubTypeDropDownClick = false;
            onPropertyDropDownClick = false;
        });
        $('.igdd_DropDownListContainer').click(function (e) {
            onSubTypeDropDownClick = true;
            onPropertyDropDownClick = true;
        });
        $('#<%=ddlManageOfferSubType.ClientID%>').click(function (e) {
            onSubTypeDropDownClick = true;
        });
        $('#<%=ddlManageOfferProperty.ClientID%>').click(function (e) {
            onPropertyDropDownClick = true;
        });
        ///------------------------------------------------------

    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
