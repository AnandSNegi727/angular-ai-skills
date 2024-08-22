<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageSegment.aspx.cs"
    MasterPageFile="~/ATI.Loyalty.WebApp.Master" Inherits="ATI.Loyalty.WebApp.ManageSegment" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title" id="dvBCSegment" runat="server">Campaign Management </h3>
                    <div class="card-tools">
                        <asp:LinkButton ID="lnkAddNewSegment" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Segment" OnClick="lnkAddNewSegment_Click">
                           <i class="fa fa-plus"></i>     
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="linkbtnSearch">
                                <div class="card">
                                    <div class="card-body" style="height: 340px;">
                                        <div class="row form-group">
                                            <div class="col col-md">
                                                <asp:LinkButton ID="LinkbtnClearFilters" Text="Clear Filters" class="btn btn-sm btn-block btn-secondary"
                                                    runat="server" OnClick="LinkbtnClearFilters_Click"></asp:LinkButton>
                                            </div>
                                            <div class="col col-md">
                                                <asp:Button ID="linkbtnSearch" runat="server" CssClass="btn btn-sm btn-block btn-info" Text="Search" OnClick="linkbtnSearch_Click" />
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col col-md">
                                                Segment Name
                                            <asp:TextBox ID="txtSegmentNameFilter" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col col-md">
                                                Status
                                            <ig:WebDropDown CssClass="form-control form-control-sm" ID="wddStatus" runat="server"
                                                EnablePaging="false" ValueField="ID" TextField="Name" class="form-control" DropDownContainerWidth="100%"
                                                DropDownContainerHeight="90px" EnableAutoCompleteFirstMatch="false" EnableClosingDropDownOnSelect="false"
                                                AutoPostBack="false" EnableMultipleSelection="true" EnableViewState="true" EnableDropDownAsChild="false"
                                                EnableAjaxViewState="true">
                                                <ClientEvents SelectionChanged="WebDropDown1_SelectionChanged" />
                                            </ig:WebDropDown>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-3 col-md-3">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Segments </h3>
                                </div>
                                <div class="card-body scroll-y" style="height: 306px">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Select a Segment
                                        <asp:RadioButtonList ID="rblistSegment" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblistSegment_SelectedIndexChanged">
                                        </asp:RadioButtonList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="col-6 col-md-6">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Segment Detail</h3>
                                </div>
                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Segment Name
                                    <asp:TextBox ID="txtSegmentName" MaxLength="500" class="form-control form-control-sm" runat="server" />
                                        </div>
                                        <div class="col col-md">
                                            Segment UID
                                    <asp:TextBox ID="txtSegmentUID" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Status
                                    <asp:DropDownList ID="ddlStatus" runat="server" onchange="return GetSelectedTextValue(this)"
                                        class="form-control form-control-sm">
                                        <asp:ListItem Value="1">Active</asp:ListItem>
                                        <asp:ListItem Value="0">Inactive</asp:ListItem>
                                    </asp:DropDownList>
                                        </div>
                                        <div class="col col-md">
                                            # of Offers
                                    <asp:TextBox ID="txtOffers" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            # of Players
                                    <asp:TextBox ID="txtPlayers" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                        <div class="col col-md">
                                                # of Redemptions
                                            <asp:TextBox ID="txtRedemptions" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                            (Redeemed / Total)
                                        </div>
                                    </div>
                                </div>
                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" class="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancel_Click"></asp:Button>
                                    <asp:Button ID="btnClearSegment" class="btn btn-sm btn-danger" OnClientClick="return confirm('Are you sure, you want to clear players?');" Text="Clear Players" runat="server" OnClick="btnClearSegment_Click"></asp:Button>
                                    <asp:Button ID="btnViewPlayers" class="btn btn-sm btn-info" Text="View Players" runat="server"
                                        OnClick="btnViewPlayers_Click"></asp:Button>
                                    <asp:Button ID="btnViewOffers" class="btn btn-sm btn-primary" Text="View Offers" runat="server"
                                        OnClick="btnViewOffers_Click"></asp:Button>
                                    <asp:Button ID="btnSave" class="btn btn-sm btn-info" Style="width: 50px" Text="Save" runat="server"
                                        OnClick="btnSave_Click"></asp:Button>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col col-md text-center">
                            <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnCampaignID" runat="server" />
    <asp:HiddenField ID="hdnSegmentID" runat="server" />
    <asp:HiddenField ID="hdnsegmentName" runat="server" />
    <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <%--<script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepair.js" type="text/javascript"></script>--%>
    <script type="text/javascript">
        // $('#FilterStartDate').timepicker();
        function SuccessMessage(msg) {
            parent.ShowAlertModalPopup('', 'Manage Segment', msg);
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
        }
        function GetSelectedTextValue(ddl) {
            var selectedText = ddl.options[ddl.selectedIndex].innerHTML;
            var selectedValue = ddl.value;
            if (selectedValue == 0) {
                confirm("Are you sure you want to inactivate the segment? It will inactivate all associated offers.");
            }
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

        function ShowAlertModalPopup(type, title, msg) {
            $('#dvCommonModalPopupHeader').removeClass('bg-warning');
            if (type == 'warn') {
                $('#dvCommonModalPopupHeader').addClass('bg-warning');
                $('#dvCommonModalPopupHeader').removeClass('bg-info');
            }

            $("#dvSuccessCommonModalPopup .modal-title").html(title);
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

    </script>
    <script type="text/javascript">      
        var maxHeight = 0;
        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });
        $(".equlaHeight").height(maxHeight);</script>
     <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
