<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageSegmentPlayers.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageSegmentPlayers" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="ucm" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title" id="dvBCPlayers" runat="server"></h3>
                    <div class="card-tools">
                        <asp:LinkButton ID="lnkAddNewPlayers" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add New Player" OnClick="lnkAddNewPlayers_Click">
                           <i class="fa fa-plus"></i>     
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="linkbtnSearch">
                                <div class="card">
                                    <div class="card-body" style="height: 444px;">
                                        <div class="row form-group">
                                            <div class="col col-md">
                                                <asp:LinkButton ID="LinkbtnClearFilters" Text="Clear Filters" class="btn btn-sm btn-block btn-secondary" runat="server" OnClick="LinkbtnClearFilters_Click"></asp:LinkButton>
                                            </div>
                                            <div class="col col-md">
                                                <asp:Button ID="linkbtnSearch" runat="server" CssClass="btn btn-sm btn-block btn-info" Text="Search" OnClick="linkbtnSearch_Click" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col co-md">
                                                Player ID
                                            <asp:TextBox ID="txtPlayerIDFilter" class="form-control form-control-sm" runat="server" MaxLength="100"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col col-md">
                                                Status
                                            <ig:WebDropDown CssClass="form-control form-control-sm" ID="wddStatus" runat="server"
                                                EnablePaging="false" ValueField="ID" TextField="Name" class="form-control form-control-sm" DropDownContainerWidth="100%" DropDownContainerHeight="170px" EnableAutoCompleteFirstMatch="false" EnableClosingDropDownOnSelect="false"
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
                                    <h3 class="card-title">Players</h3>
                                </div>
                                <div class="card-body scroll-y" style="height:410px">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Select a Player ID
                                             <asp:RadioButtonList ID="rblistPlayerIDs" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblistPlayerIDs_SelectedIndexChanged">
                                             </asp:RadioButtonList>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                        <div class="col-6 col-md-6">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Player Detail</h3>
                                </div>

                                <div class="card-body">
                                    <div class="row">
                                        <div class="col col-md">
                                            <asp:Label ID="lblPlayerErrorMsg" runat="server" CssClass="error"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Player ID
                                            <asp:TextBox ID="txtPlayer" class="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col col-md mt-4">
                                            <asp:LinkButton ID="lnkPlayerSearch" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Search Player" OnClick="lnkPlayerSearch_Click" Enabled="false">
                                                <i class="fa fa-search"></i>     
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            First Name
                                            <asp:TextBox ID="txtFirstName" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                        <div class="col col-md">
                                            Last Name
                                            <asp:TextBox ID="txtLastName" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Associated Offers
                                            <asp:DropDownList ID="ddlAssociatedOffers" class="form-control form-control-sm disableTextBox searchable" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlAssociatedOffers_SelectedIndexChanged" Enabled="false">
                                            </asp:DropDownList>
                                        </div>

                                        <div class="col col-md">
                                            Offer Name
                                            <asp:TextBox ID="txtPlayerOfferName" Rows="1" class="form-control form-control-sm disableTextBox" runat="server" TextMode="MultiLine" Enabled="false" />
                                        </div>

                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Offer ID
                                            <asp:TextBox ID="txtPlayerID" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                        <div class="col col-md">
                                            Offer Status
                                            <asp:TextBox ID="txtStatus" class="form-control form-control-sm disableTextBox" runat="server" Enabled="false" />
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            Barcode
                                        <asp:TextBox ID="txtPlayerIDOfferBarCode" MaxLength="255" class="form-control form-control-sm disableTextBox" Enabled="false" runat="server" />
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" class="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancel_Click"></asp:Button>
                                    <asp:Button ID="btnSave" class="btn btn-sm btn-info" Text="Save" runat="server" OnClick="btnSave_Click"></asp:Button>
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

    <asp:HiddenField ID="hdnSegmentID" runat="server" />
    <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
    <asp:HiddenField ID="hidPlayerID" runat="server" />

    <ucm:ucMessage ID="ucMessage" runat="server" />


    <div class="MidContentSection">
        <div class="clearfix MidContentData">
            <div class="col-md-6 detailsecment equlaHeight" style="width: 30%;">
            </div>
        </div>
        
        <div id="mask">
        </div>
    </div>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
 
    <script type="text/javascript">        
        $(function () {
            $('.inner_content_divScroll').slimScroll({
                height: '508px'
            });
        });</script>
    <script type="text/javascript">
        //$('#FilterStartDate').timepicker();
        function SuccessMessage(type, msg, redirection) {
            ShowAlertModalPopup(type, 'Manage Segment Players', msg);
            AutoClose();
        }

        function Close() {
            //$("#dvDilog").addClass("displayNone");
            $('#dvSuccessCommonModalPopup').modal('hide');
        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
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
    </script>
    <script type="text/javascript">        
        var maxHeight = 0;

        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });

        $(".equlaHeight").height(600);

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
      <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
