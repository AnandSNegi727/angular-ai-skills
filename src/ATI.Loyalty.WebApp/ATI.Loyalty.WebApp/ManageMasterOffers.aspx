<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageMasterOffers.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageMasterOffers" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title" id="dvBCOffer" runat="server"></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="linkbtnSearch">
                                <div class="border rounded p-1">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:LinkButton ID="linkButtonFilters" Text="Clear Filters" runat="server" CssClass="btn btn-block btn-secondary" OnClick="linkButtonFilters_Click"></asp:LinkButton>
                                        </div>
                                        <div class="col col-md">
                                            <asp:LinkButton ID="linkButton1" Text="Search" runat="server" CssClass="btn btn-block btn-info" OnClick="linkbtnSearch_OnClick"></asp:LinkButton>

                                            <asp:ImageButton Visible="true" runat="server" CssClass="search-link-button displayNone" ID="linkbtnSearch" ImageUrl="Images/btnSearchNew.PNG" OnClick="linkbtnSearch_OnClick" />

                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Type
                                        <asp:DropDownList ID="ddlOfferType" class="form-control form-control-sm searchable" runat="server">
                                        </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Description
                                        <asp:TextBox ID="txtDescriptionFilter" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Alternate Description
                                        <asp:TextBox ID="txtAlternateDescriptionFilter" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Status
                                        <ig:WebDropDown CssClass="form-control form-control-sm" ID="wddStatus" runat="server"
                                            EnablePaging="false" ValueField="ID" TextField="Name" class="form-control" DropDownContainerWidth="132px"
                                            DropDownContainerHeight="90px" EnableAutoCompleteFirstMatch="false" EnableClosingDropDownOnSelect="false"
                                            AutoPostBack="false" EnableMultipleSelection="true" EnableViewState="true" EnableDropDownAsChild="false"
                                            EnableAjaxViewState="true">
                                            <ClientEvents SelectionChanged="WebDropDown1_SelectionChanged" Initialize="initDropDown" />
                                        </ig:WebDropDown>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Master Offers</h3>
                                    <div class="card-tools m-0">
                                        <asp:LinkButton ID="lnkAdd" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Offer" OnClick="lnkAdd_OnClick">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                        <asp:LinkButton ID="lnkRefresh" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Refresh" OnClick="lnkRefresh_Click">
                                            <i class="fas fa-sync-alt"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <ig:WebDataGrid ID="wdgMasterOfrList" runat="server" Width="100%" Height="400px" CssClass="wordbreak"
                                                Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="OfferID" OnDataFiltering="wdgMasterOfrList_OnDataFiltering"
                                                key="OfferID" EnableAjax="false" AutoGenerateBands="False" AutoGenerateColumns="False" OnPageIndexChanged="wdgMasterOfrList_PageIndexChanged"
                                                EnableDataViewState="True">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="OfferName" Key="OfferName" Width="14%">
                                                        <Header Text="Name"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="OfferCode" Key="OfferCode" Width="13%">
                                                        <Header Text="Offer Code"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="OfferType" Key="OfferType" Width="13%">
                                                        <Header Text="Offer type"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="OfferSubType" Key="OfferSubType" Width="18%">
                                                        <Header Text="Offer Subtype"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="Property" Key="Property" Width="12%">
                                                        <Header Text="Property"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" Width="15%">
                                                        <Header Text="Valid From"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" Width="15%">
                                                        <Header Text="Valid To"></Header>
                                                    </ig:BoundDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Activation Enabled="true" />
                                                    <ig:Filtering EnableInheritance="True">
                                                    </ig:Filtering>
                                                    <ig:ColumnResizing Enabled="true">
                                                    </ig:ColumnResizing>
                                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                    </ig:Selection>
                                                    <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="15"
                                                        FirstPageText="First" LastPageText="Last">
                                                    </ig:Paging>
                                                </Behaviors>
                                                <EmptyRowsTemplate>
                                                    <span>No Data Found</span>
                                                </EmptyRowsTemplate>
                                            </ig:WebDataGrid>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card-footer text-right">
                    <asp:Button ID="btnCopy" runat="server" Text="Copy" OnClick="btnCopy_OnClick" CssClass="btn btn-sm btn-primary" />
                    <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_OnClick" CssClass="btn btn-sm btn-info" />
                    <asp:Button ID="btnViewOfferblackout" runat="server" Text="View Offer Excluded Time Period" OnClick="btnViewOfferblackout_OnClick" CssClass="btn btn-sm btn-dark" />
                </div>
            </div>
        </div>
    </div>





    <div class="MidContentSection">
        <div class="clearfix MidContentData">
            <div class="clearfix">
            </div>
            <div class="ig-dialog displayNone ig_dialog2" style="height: 200px!important; background: #fff" id="dvDilog">
                <div id="dvHeader">
                    MANAGE CAMPAIGNS
                </div>
                <div style="text-align: center;" align="left">
                    <div class="grid" style="width: 100%; margin-top: 50px;">
                        <asp:Label ID="lblSucessNotification" runat="server" Style="text-align: center;"
                            Font-Bold="True" Font-Size="Small" ClientIDMode="Static"></asp:Label>
                        <div align="center" style="margin-top: 20px;">
                            <asp:Button runat="server" ID="btnClose" CssClass="btn small okbtn" Text="OK" OnClientClick="return Close();" />
                        </div>
                    </div>
                </div>
            </div>
            <asp:HiddenField ID="hdnOfferMasterID" runat="server" />
            <asp:HiddenField ID="hdnCampaignID" runat="server" />
            <asp:HiddenField ID="hdnSegmentID" runat="server" />
            <asp:HiddenField ID="hidOfferCode" runat="server" />
            <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
        </div>
    </div>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>
    <script type="text/javascript">        $(function () {
            $('.inner_content_divScroll').slimScroll({
                height: '150px'
            });
        });</script>
    <script type="text/javascript">
        $('#FilterStartDate').timepicker();
        function SuccessMessage(msg) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").text(msg);
            AutoClose();
            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }

        function GetSelectedTextValue(ddl) {
            var selectedText = ddl.options[ddl.selectedIndex].innerHTML;
            var selectedValue = ddl.value;
            if (selectedValue == 0) {
                confirm("Are you sure, You want to Inactive the Offer? It will dissociate players.");
            }
        }
        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function WebDropDown1_SelectionChanged(sender, eventArgs) {
            clearSelection();
            var selectedStatus = "";
            var items1 = eventArgs.getNewSelection();
            var count = items1.length;
            var items2 = $find("<%= wddStatus.ClientID %>").get_items();
            for (var i = 0; i < count; i++) {
                var value = eventArgs.getNewSelection()[i].get_value();
                selectedStatus = value + ',' + selectedStatus;
            }
            $('#hdnStatus').val(selectedStatus);

        }
        function clearSelection() {

            var MyDropdown = $find("<%=wddStatus.ClientID%>");
            var item = MyDropdown.get_selectedItem();
            if (item != null) {
                item.unselect();
                item.inactivate();
            }
        }



        $(document).ready(function () {
            //isNumber();
            $('#hdnStatus').val();
            function WebDropDown1_SelectionChanged(sender, eventArgs) {
                clearSelection();
                var selectedStatus = "";
                var items1 = eventArgs.getNewSelection();
                var count = items1.length;
                var items2 = $find("<%= wddStatus.ClientID %>").get_items();
            for (var i = 0; i < count; i++) {
                items2._control.selectItemByIndex(items1[i].get_index(), false, true);
            }
        }
    });
    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
