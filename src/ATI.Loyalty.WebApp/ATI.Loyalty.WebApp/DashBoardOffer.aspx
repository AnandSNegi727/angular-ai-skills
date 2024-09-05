<%@ Page Language="C#" EnableEventValidation="false" AutoEventWireup="true" CodeBehind="DashBoardOffer.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardOffer" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="DashBoardOffer" runat="server" ContentPlaceHolderID="head">
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />

    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <%--Style sheets--%>
    <style type="text/css">
        .header {
            padding: 10px 16px !important;
            background: #555;
            color: #f1f1f1;
        }

        .sticky {
            position: fixed !important;
            top: 0;
            width: 100%;
        }

            .sticky + .contentBody {
                padding-top: 102px;
            }
        .multiselect-container {
            width: 100% !important;
        }
        textarea {
            resize: none !important;
        }

        .day {
            background-image: none !important;
        }

        .dateStyle {
            margin-left: -1% !important;
        }

        .bootstrap-iso .text-left {
            text-align: left !important;
        }

        .multiselect-selected-text {
            font-size: .875rem !important;
        }
        .cal {
            background-color: #e9ecef;
            border: 1px solid #ced4da;
            border-radius: .25rem;
            margin-left : -28px !important;
            z-index : 100;
        }
        .text-left {
            text-align: left !important;
        }
    </style>
    <!-- jQuery -->
	<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
	<!-- jQuery UI 1.11.4 -->
	<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            RenderMultiSelectDropDown();
            $("#<%=lstProperty.ClientID%>").multiselect('selectAll', false);
            $("#<%=lstProperty.ClientID%>").multiselect('updateButtonText');
            $("#<%=lstPropertySearch.ClientID%>").multiselect('selectAll', false);
            $("#<%=lstPropertySearch.ClientID%>").multiselect('updateButtonText');
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDown();
            });
            RenderDatePicker();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                RenderDatePicker();
            }
        });


        function RenderDatePicker() {
            $("#startDate").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                endDate: "dateToday",
                todayHighlight: false,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyStartDate', 'clear');
                $('#endDate').datepicker('setStartDate', null);
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyStartDate', e.date);
                }
                else {
                    $(this).data('stickyStartDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyStartDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyStartDate', null);
                }
            });

            $("#endDate").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                startDate: new Date(Date.now() + 86400000),
                todayHighlight: false,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyEndDate', 'clear');
                $('#startDate').datepicker('setEndDate', null);
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyEndDate', e.date);
                }
                else {
                    $(this).data('stickyEndDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyEndDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyEndDate', null);
                }
            });
            $("#validFrom").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                endDate: "dateToday",
                todayHighlight: false,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyStartDate', 'clear');
                $('#validTo').datepicker('setStartDate', null);
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyStartDate', e.date);
                }
                else {
                    $(this).data('stickyStartDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyStartDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyStartDate', null);
                }
            });

            $("#validTo").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                startDate: new Date(Date.now() + 86400000),
                todayHighlight: false,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyEndDate', 'clear');
                $('#validFrom').datepicker('setEndDate', null);
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyEndDate', e.date);
                }
                else {
                    $(this).data('stickyEndDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyEndDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyEndDate', null);
                }
            });

        }


        function RenderMultiSelectDropDown() {
            $('#<%=lstProperty.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedProperty") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllPropertySelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            }),
                $('#<%=lstPropertySearch.ClientID%>').multiselect({
                    buttonClass: 'form-control form-control-sm text-left',
                    buttonWidth: '100%',
                    maxHeight: 300,
                    numberDisplayed: 1,
                    includeSelectAllOption: true,
                    selectAllNumber: false,
                    nonSelectedText: '<%=Localize("NoneSelectedProperty") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllPropertySelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });
        }
        function StopParent() {
        }

        //Show Offer Modal 1
        function ShowOfferDetailsModal1(title) {
            $("#ViewOfferDetail1 .modal-title").html(title);
            $("#ViewOfferDetail1").modal({ backdrop: 'static', keyboard: false });
        }
        //Hide Offer Modal 1
        function HideOfferDetail2() {
            $('#ViewOfferDetail1').modal('hide');
        }
        //Show Offer Modal 2
        function ShowOfferDetailsModal2(title) {
            $("#dvOfferDetail2 .modal-title").html(title);
            $("#dvOfferDetail2").modal({ backdrop: 'static', keyboard: false });
        }
        //Hide Offer Modal 2
        function HideOfferDetail2() {
            $('#dvOfferDetail2').modal('hide');
        }
        // Show Scan barcode modal popup
        function ShowScanBarcode(title) {
            $("#dvScanBarCode .modal-title").html(title);
            $("#dvScanBarCode").modal({ backdrop: 'static', keyboard: false });
        }
        // Hide Scan barcode modal popup
        function HideScanBarcode() {
            $('#dvScanBarCode').modal('hide');
        }
        // Show Offer Restricted Modal
        function ShowOfferRestrition(title) {
            $("#dvOfferRestrition .modal-title").html(title);
            $("#dvOfferRestrition").modal({ backdrop: 'static', keyboard: false });
        }
        // Hide Offer Restricted Modal
        function HideOfferRestrition() {
            $('#dvOfferRestrition').modal('hide');
        }

        function ShowOfferAction(title) {
            $("#dvOfferAction .modal-title").html(title);
            $("#dvOfferAction").modal({ backdrop: 'static', keyboard: false });
        }

        function HideOfferAction() {
            $('#dvOfferAction').modal('hide');
            $('.modal-backdrop').remove();
        }
        function ShowProgress() {
            var spinneroffer = document.getElementById("spinner-offer");
            if (spinneroffer != null) {
                spinneroffer.style.display = "block";
            }

            var spinner = document.getElementById("spinner-unassignedoffer");
            if (spinner != null) {
                spinner.style.display = "block";
            }
        }
    </script>
    <script type="text/javascript">
        function popMessage(msg, title) {
            parent.PumaMessage(msg, title);
        }

        function CallPopUp() {
            parent.IdRedeemOfferPopup.click();
        }

        function DisableOKButton() {
            document.getElementById('<%= btnPopupOK.ClientID%>').style.display = 'none';
        }

        function DisableAddButton() {
            document.getElementById('<%= btnAddToOffer.ClientID %>').style.display = 'none';
        }

        function ToggleGridPanel(id, IsCollapse) {
            if (IsCollapse == "true") {
                $("#iExpndCllpse" + id).closest('div').find('input[type=hidden]').val("1")
            }
            else if (IsCollapse == "false") {
                $("#iExpndCllpse" + id).closest('div').find('input[type=hidden]').val("0")
            }

            var hdnFields = $("#dvPlayerOffers").find("input[id*='hdnExpandCollapse']");
            $.each(hdnFields, function (i, val) {
                if ($(this).attr("type") == "hidden") {
                    if ($(this).val() == "1") {
                        var expandCollapse = $(this).closest('div').find("i[id *= 'iExpndCllpse']");
                        if (expandCollapse.length > 0) {
                            var divId = expandCollapse[0].id.replace('iExpndCllpse', '');
                            $("#iExpndCllpse" + divId).removeClass('fa fa-caret-right');
                            $("#iExpndCllpse" + divId).addClass('fa fa-caret-down');
                            var div = $("#tr" + divId);
                            div.show();
                        }
                    }
                    else {
                        var expandCollapse = $(this).closest('div').find("i[id *= 'iExpndCllpse']");
                        if (expandCollapse.length > 0) {
                            var divId = expandCollapse[0].id.replace('iExpndCllpse', '');
                            $("#iExpndCllpse" + divId).removeClass('fa fa-caret-down');
                            $("#iExpndCllpse" + divId).addClass('fa fa-caret-right');
                            var div = $("#tr" + divId);
                            div.hide();
                        }
                    }
                }
            });
            return false;
        }
    </script>
</asp:Content>
<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <asp:UpdatePanel runat="server" ID="upDashboardOffer" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("PlayerOffer") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="panel panel-default">
                                <div class="panel-body">
                                    <asp:Label ID="lblPlayerName" runat="server" Visible="false"></asp:Label>
                                    <asp:Label ID="lblUniversalPlayerID" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>

                            <asp:Panel ID="pnlPlayerOffer" Width="100%" runat="server">
                                <div class="row align-items-center p-1">
                                    <div class="col-1">
                                        <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="<%$Resources:ACTIVE %>" AutoPostBack="true"
                                            OnCheckedChanged="chkStatusChanged" />
                                    </div>
                                    <div class="col-1">
                                        <asp:CheckBox ID="chkRedeemed" Checked="false" runat="server" Text="<%$Resources:REDEEMED %>" AutoPostBack="true"
                                            OnCheckedChanged="chkStatusChanged" />
                                    </div>
                                    <div class="col-1">
                                        <asp:CheckBox ID="chkVoided" Checked="false" runat="server" Text="<%$Resources:VOIDED %>" AutoPostBack="true"
                                            OnCheckedChanged="chkStatusChanged" />
                                    </div>
                                    <div class="col-1">
                                        <asp:CheckBox ID="chkExpired" Checked="false" runat="server" Text="<%$Resources:EXPIRED %>" AutoPostBack="true"
                                            OnCheckedChanged="chkStatusChanged" />
                                    </div>
                                    <div class="col-1">
                                        <asp:CheckBox ID="chkReserved" Checked="false" runat="server" Text="<%$Resources:RESERVED %>" AutoPostBack="true"
                                            OnCheckedChanged="chkStatusChanged" />
                                    </div>
                                    <div class="col-1 align-self-center">
                                        <div class="spinner-border text-info" style="display: none;" id="spinner-offer" role="status">
                                            <span class="sr-only">Loading...</span>
                                        </div>
                                    </div> 
                                    <div class="col text-right">
                                        <asp:Button ID="btnAddActiveOffer" runat="server" OnClientClick="ShowProgress();" Text="<%$Resources:ADD_ACTIVE_OFFER %>" CssClass="btn btn-sm btn-info" OnClick="btnAdd_Click" />
                                    </div>
                                </div>

                                <div class="row align-items-center p-1">
                                    <div class="col-2">
                                        <asp:TextBox ID="txtOfferNameSearch" runat="server" CssClass="form-control form-control-sm" placeholder="<%$Resources:OFFERNAME %>" TextMode="Search"  autocomplete="off"></asp:TextBox>          

                                    </div>
                                    <div class="col-2 col-md-2 col-sm-2 text-left">
                                            <asp:Label runat="server" Text="<%$Resources:PROPERTY %>" Visible="false" />  
                                            <asp:ListBox ID="lstPropertySearch" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />

                                    </div>
                                    <div class="col-2">
                                        <div class="input-group date datepicker" id="startDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" AutoPostBack="true" placeholder="<%$Resources:VALIDFROM %>" OnTextChanged="txtStartDate_OnTextChanged"></asp:TextBox>
                                                        <span class="input-group-addon cal" >
                                                            <em class="fa fa-calendar p-2"></em>
                                                        </span>
                                                    </div>
                                    </div>
                                    <div class="col-2">
                                        <div class="input-group date datepicker" id="endDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtEndDate" AutoPostBack="false" placeholder="<%$Resources:VALIDTO %>" ></asp:TextBox>
                                                        <span class="input-group-addon cal">
                                                            <em class="fa fa-calendar p-2"></em>
                                                        </span>
                                                    </div>
                                    </div>
                                    <div class="col-2">
                                        <asp:Button ID="btnSearchResult" Text="<%$Resources:SEARCH %>" runat="server" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnSearchResult_Click" />
                                    </div>
                                </div>

                                 <div class="row justify-content-center">
                                    <div class="col-3 align-self-center">
                                       <asp:Label ID="lblErrorMessage" CssClass="error" runat="server"></asp:Label>
                                    </div>
                                </div>

                                <div class="row p-1">
                                    <div id="dvPlayerOffers" class="table-responsive p-0 gridview">
                                        <asp:GridView runat="server" ID="grdPlayerOffers" AllowSorting="true" ShowHeaderWhenEmpty="true"
                                            AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                            Height="100%" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys"
                                            OnSelectedIndexChanged="grdPlayerOffers_SelectedIndexChanged" OnPageIndexChanged="grdPlayerOffers_PageIndexChanged"
                                            OnPageIndexChanging="grdPlayerOffers_PageIndexChanging" OnRowDataBound="grdPlayerOffers_RowDataBound"
                                            OnRowCommand="grdPlayerOffers_RowCommand">
                                            <EmptyDataTemplate>
                                                <div class="row">
                                                    <div class="col text-center">
                                                        <label class="text-danger font-weight-bold"><%= Localize("NO_OFFER_EXISTS") %></label>
                                                    </div>
                                                </div>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <div runat="server">
                                                            <asp:LinkButton ID="lnkExpandCllpse" runat="server" OnClick="lnkExpandCllpse_Click" CommandArgument='<%# Eval("playerofferid").ToString() %>' OnClientClick="ShowProgress();">
                                                             <i id='iExpndCllpse<%# Eval("playerofferid").ToString() %>' class="fa fa-caret-right" style="margin-bottom: 6px;"></i>
                                                            </asp:LinkButton>
                                                            <asp:HiddenField runat="server" Value="0" ID="hdnExpandCollapse" />
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOfferName" Font-Size="Small" runat="server"
                                                            ToolTip='<%# Eval("OfferName")%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "OfferName").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER_CODE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOfferCode" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "OfferCode").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "OfferCode").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER_TYPE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                        <asp:Label ID="lblOfferTypeName" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "OfferTypeName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "OfferTypeName").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("REDEEM_PARTIAL") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAllowPartialRedemption" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "AllowPartialRedemption").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "AllowPartialRedemption").ToString()%>
                                                        </asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER_STATUS") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "OfferStatus").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "Status").ToString()%>
                                                        </asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("FROM") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAvailableStartDate" runat="server" Font-Size="Small"
                                                            Text='<%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableStartDate")) %>'>
                                    '<%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableStartDate")) %>'
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("TO") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                        <asp:Label ID="lblAvailableEndDate" runat="server" Font-Size="Small"
                                                            Text='<%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableEndDate")) %>'> 
                                    <%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableEndDate")) %>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("AMOUNT") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAmount" runat="server" Font-Size="Small"
                                                            Text='<%#  Eval("AmountStr") %>'>
                                    '<%#  Eval("AmountStr") %></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("PROPERTY") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPropertyName" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("KIOSK") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                       <asp:Label ID="lblIsKiosk" runat="server" Font-Size="Small"
                                                            Text='<%# Eval("IsKiosk").ToString() == "0"? "N" : "Y"%>'>
                                    <%# Eval("IsKiosk").ToString() == "0"? "N" : "Y"%>
                                                        </asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("IS_PRIVATE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>                                                       
                                                       <asp:Label ID="lblPrivate" runat="server" Font-Size="Small"
                                                             ToolTip='<%# Eval("IsPrivate").ToString() == "True" ? Localize("Y") : Localize("N") %>'>
                                    <%# Eval("IsPrivate").ToString()  == "True" ? Localize("Y") : Localize("N")%>                                                            
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("RESTRICTED") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnR" runat="server" ImageUrl="~/Images/R.gif" CommandName="RCommand" OnClientClick="ShowProgress();"
                                                            ToolTip="<%$Resources:OFFER_RESTRICTED_ALERT %>" CommandArgument='<%# DataBinder.Eval(Container, "DataItem.OfferMasterId") %>'
                                                            Visible='<%# (int)DataBinder.Eval(Container, "DataItem.BlackOut")==1 %>' />
                                                        <asp:HiddenField ID="hdnIsBlackOut" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.BlackOut") %>' />
                                                        <asp:HiddenField ID="hdnIsPrivate" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.IsPrivate") %>' />
                                                        <asp:ImageButton ID="btnNotBR" runat="server" ImageUrl="~/Images/NBR.png" CommandName="RCommand" OnClientClick="ShowProgress();"
                                                            ToolTip="<%$Resources:OFFER_RESTRICTED_ALERT %>" CommandArgument='<%# DataBinder.Eval(Container, "DataItem.OfferMasterId") %>'
                                                            Visible='<%# (int)DataBinder.Eval(Container, "DataItem.Blackout")==2 %>' />
                                                        <asp:HiddenField ID="hdnOfferMasterId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.OfferMasterId") %>' />
                                                        <asp:HiddenField ID="hdnPlayerOfferId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.PlayerOfferId") %>' />
                                                        <asp:HiddenField ID="hdnWebAppRedeemable" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.WebAppRedeemable") %>' />
                                                        <asp:HiddenField ID="hdnIsReservable" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.IsReservable") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPlayerOfferId" Font-Size="Small" runat="server"
                                                            ToolTip='<%# Eval("PlayerOfferID")%>'>
                                                            <%# AddChildGridRow(Eval("PlayerOfferID")) %>
                                                            <asp:GridView ID="grdOfferTransactions" runat="server" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys" OnRowDataBound="grdOfferTransactions_RowDataBound">
                                                                <EmptyDataTemplate>
                                                                    <div class="text-center">
                                                                        <label class="text-danger font-weight-bold"><%= Localize("NO_RECORD_EXISTS") %></label>
                                                                    </div>
                                                                </EmptyDataTemplate>
                                                                <Columns>
                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div class="row">
                                                                                <div class="col text-center">
                                                                                    <%= Localize("REDEEMED_DATE") %>
                                                                                </div>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRedemptionDateTime" runat="server" ToolTip='<%# Eval("RedemptionDateTime") %>'>
                                                                        <%# Eval("RedemptionDateTime") %>
                                                                            </asp:Label>                                                                            
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div class="row">
                                                                                <div class="col text-center">
                                                                                    <%= Localize("REDEEMED_AMOUNT") %>
                                                                                </div>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblRedemptionAmount" runat="server" ToolTip=' <%# GetFormatedBalance(((Label)((Control)((IDataItemContainer)Container)).DataItemContainer.FindControl("lblOfferTypeName")).Text, Convert.ToDecimal(Eval("RedemptionAmount"))) %>'>
                                                                           <%# GetFormatedBalance(((Label)((Control)((IDataItemContainer)Container)).DataItemContainer.FindControl("lblOfferTypeName")).Text, Convert.ToDecimal(Eval("RedemptionAmount"))) %>
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div class="row">
                                                                                <div class="col text-center">
                                                                                    <%= Localize("REDEEMED_PROPERTY") %>
                                                                                </div>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblPropertyName" runat="server" Text='<%# Eval("PropertyName").ToString()%>'>
                                                                        <%# Eval("PropertyName").ToString()%>
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div class="row">
                                                                                <div class="col text-center" title="<%= Globalize("AssetNumberMessage") %>">
                                                                                    <%= Localize("REDEEMED_OUTLET") %>
                                                                                </div>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblOutletName"  runat="server" Text='<%# Eval("OutletName").ToString()%>'>
                                                                        <%# Eval("OutletName").ToString()%>
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField>
                                                                        <HeaderTemplate>
                                                                            <div class="row">
                                                                                <div class="col text-center">
                                                                                    <%= Localize("VOID") %>
                                                                                </div>
                                                                            </div>
                                                                        </HeaderTemplate>
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblVoided" runat="server" Text='<%# Eval("IsVoided").ToString() == ""? "" : (Eval("IsVoided").ToString() == "1"? "Y" : "N")%>'>
                                                                        <%# Eval("IsVoided").ToString() == ""? "" : (Eval("IsVoided").ToString() == "1"? "Y" : "N")%> 
                                                                            </asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                            </asp:GridView>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>

                                <div class="row pt-2 text-right">
                                    <div class="col-12">
                                        <asp:Button ID="btnViewPlayerOffer" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnViewPlayerOffer_Click"
                                            Text="<%$Resources:VIEW_DETAILS %>" Width="140px" Font-Size="Small" />

                                        <asp:Button ID="btnReserveOffer" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnReserveOffer_Click"
                                            Text="<%$Resources:RESERVE_OFFER %>" Width="140px" Font-Size="Small" />

                                        <asp:Button ID="btnRedeemOffer" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnRedeemOffer_Click"
                                            Text="<%$Resources:REDEEM_OFFER %>" Width="140px" Font-Size="Small" />

                                        <asp:Button ID="btnScanBarcode" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnScanBarcode_OnClick"
                                            Text="<%$Resources:SCAN_BARCODE %>" Width="140px" Font-Size="Small" />

                                        <asp:Button ID="btnRemovePlayerOffer" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-danger" runat="server" OnClick="btnRemovePlayerOffer_Click"
                                            Text="<%$Resources:DELETE_OFFER %>" Width="140px" Font-Size="Small" />

                                    </div>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlOffer" runat="server">
                                <div class="row justify-content-center">
                                    <div class="col-1 align-self-center">
                                        <div class="spinner-border text-info" style="display: none;" id="spinner-unassignedoffer" role="status">
                                            <span class="sr-only">Loading...</span>
                                        </div>
                                    </div>
                                </div>                                
                                <div class="row align-items-center p-1">
                                    <div class="col-2">
                                        <asp:TextBox ID="txtOfferName" CssClass="form-control form-control-sm" MaxLength="60" placeholder="<%$Resources:OFFERNAME %>" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-2">
                                        <asp:ListBox ID="lstProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                    </div>
                                   <div class="col-2">
                                        <%--<div class="input-group date datePicker" id="validFrom" data-target-input="nearest">
                                                <asp:TextBox ID="validFromDate" placeholder="<%$Resources:VALIDFROM %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#validFrom" />
                                                <div class="input-group-append" data-target="#validFrom" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>--%>
                                       <div class="input-group date datepicker" id="validFrom">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="validFromDate" AutoPostBack="true" placeholder="<%$Resources:VALIDFROM %>" OnTextChanged="txtStartDate_OnTextChanged"></asp:TextBox>
                                                        <span class="input-group-addon cal" >
                                                            <em class="fa fa-calendar p-2"></em>
                                                        </span>
                                                    </div>
                                    </div>
                                    <div class="col-2">
                                        <%--<div class="input-group date datePicker" id="validTo" data-target-input="nearest">
                                                <asp:TextBox ID="validToDate" placeholder="<%$Resources:VALIDTO %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#validTo" />
                                                <div class="input-group-append" data-target="#validTo" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>--%>
                                        
                                        <div class="input-group date datepicker" id="validTo">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="validToDate" AutoPostBack="false" placeholder="<%$Resources:VALIDTO %>" ></asp:TextBox>
                                                        <span class="input-group-addon cal">
                                                            <em class="fa fa-calendar p-2"></em>
                                                        </span>
                                                    </div>
                                    </div>
                                      <div class="col-1 text-right" runat="server" id="dvFilterLabel">
                                          <asp:Label ID="lblPrivate" runat="server" Font-Bold="true"><%= Localize("IS_PRIVATE") %></asp:Label>                                                                                   
                                      </div>
                                    <div class="col-2" runat="server" id="dvPrivateFilter" visible="false">                                        
                                            <asp:DropDownList ID="ddlIsPrivate" runat="server" CssClass="form-control form-control-sm">
                                            <asp:ListItem Value="-1" Text="<%$Resources:All %>"></asp:ListItem>
                                             <asp:ListItem Value="1" Text="<%$Resources:Yes %>"></asp:ListItem>
                                             <asp:ListItem Value="0" Text="<%$Resources:No %>"></asp:ListItem>
                                        </asp:DropDownList>                                          
                                        </div>
                                    
                                    <div class="col-1">
                                       <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnSearch_Click" Text="<%$Resources:SEARCH %>"></asp:Button>
                                    </div>
                                </div>
                                <div class="row justify-content-center">
                                    <div class="col-3 align-self-center">
                                       <asp:Label ID="lblErrorString" CssClass="error" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row p-1">
                                    <div id="dvUnassignedOffer" class="table-responsive p-0 gridview">
                                        <asp:GridView runat="server" ID="grdNewOffers" AllowSorting="true" ShowHeaderWhenEmpty="true"
                                            AutoGenerateColumns="False" PageSize="10" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                            Height="100%" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys"
                                            OnSelectedIndexChanged="grdNewOffers_SelectedIndexChanged"
                                            RowStyle-CssClass="ellipsis" OnPageIndexChanged="grdNewOffers_PageIndexChanged" OnPageIndexChanging="grdNewOffers_PageIndexChanging" AllowPaging="True"
                                            OnRowDataBound="grdNewOffers_RowDataBound" OnRowCommand="grdNewOffers_RowCommand">
                                            <EmptyDataTemplate>
                                                <div class="row">
                                                    <div class="col text-center">
                                                        <label class="text-danger font-weight-bold"><%= Localize("NO_OFFER_EXISTS") %></label>
                                                    </div>
                                                </div>
                                            </EmptyDataTemplate>
                                            <Columns>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOfferName" Font-Size="Small" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, "OfferName").ToString()%>'
                                                            ToolTip='<%# Eval("OfferName")%>'>                                    
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER_CODE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOfferCode" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "OfferCode").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "OfferCode").ToString()%>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("OFFER_TYPE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                        <asp:Label ID="lblOfferTypeName" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "OfferTypeName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "OfferTypeName").ToString()%>
                                                        </asp:Label>


                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("FROM") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAvailableStartDate" runat="server" Font-Size="Small"
                                                            Text='<%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableStartDate")) %>'>
                                   <%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableStartDate")) %>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("TO") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                        <asp:Label ID="lblAvailableEndDate" runat="server" Font-Size="Small"
                                                            Text='<%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableEndDate")) %>'>
                                    <%# string.Format("{0:MM/dd/yyyy}", Eval("AvailableEndDate")) %>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("AMOUNT") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblAmount" runat="server" Font-Size="Small"
                                                            Text='<%#  Eval("AmountStr") %>'>
                                   '<%#  Eval("AmountStr") %>'>
                                                        </asp:Label>
                                                        <asp:HiddenField runat="server" ID="hdnAmountVal" Value='<%# string.Format("{0:C}", Eval("Amount")) %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("PROPERTY") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblPropertyName" runat="server" Font-Size="Small"
                                                            Text='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>
                                                        </asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("IS_PRIVATE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                         <asp:Label ID="lblPrivate" runat="server" Font-Size="Small"
                                                             ToolTip='<%# Eval("IsPrivate").ToString() == "True" ? Localize("Y") : Localize("N") %>'>
                                    <%# Eval("IsPrivate").ToString()  == "True" ? Localize("Y") : Localize("N")%>                                                            
                                                        </asp:Label>

                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("RESTRICTED") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>

                                                        <asp:ImageButton ID="btnR" runat="server" ImageUrl="~/Images/R.gif" CommandName="RCommand" OnClientClick="ShowProgress();"
                                                            CommandArgument='<%# DataBinder.Eval(Container, "DataItem.OfferMasterId") %>'
                                                            Visible='<%# (int)DataBinder.Eval(Container, "DataItem.BlackOut")==1 %>' />
                                                        <asp:ImageButton ID="btnNotBR" runat="server" ImageUrl="~/Images/NBR.png" CommandName="RCommand" OnClientClick="ShowProgress();"
                                                            ToolTip="This offer is restricted." CommandArgument='<%# DataBinder.Eval(Container, "DataItem.OfferMasterId") %>'
                                                            Visible='<%# (int)DataBinder.Eval(Container, "DataItem.Blackout")==2 %>' />
                                                        <asp:HiddenField ID="hdnIsPrivate" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.IsPrivate") %>'/>
                                                        <asp:HiddenField ID="hdnOfferMasterId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.OfferMasterId") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                                <div class="row p-1 text-right">
                                    <div class="col-12">
                                        <asp:Button ID="btnViewOfferDetail" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" runat="server" Font-Size="Small"
                                            OnClick="btnViewOfferDetail_Click" Text="<%$Resources:VIEW_DETAILS %>" />
                                        <asp:Button ID="btnAddToOffer" CssClass="btn btn-sm btn-info" runat="server" Font-Size="Small"
                                            OnClick="btnAddToOffer_Click" OnClientClick="DisableAddButton();ShowProgress();" Text="<%$Resources:ASSIGN_PLAYER_OFFER %>" />
                                        <asp:Button ID="btnCancel" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-secondary" runat="server"
                                            OnClick="btnCancel_Click" Text="<%$Resources:RETURN_PLAYER_OFFER %>" Font-Size="Small" />
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>

            <%--Model for offer Details -1  --%>
            <div id="ViewOfferDetail1" class="modal fade" role="dialog">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upOfferDetail1" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body p-2" style="overflow-y:scroll;max-height: 80vh;">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblCampaignName" Text="<%$Resources:CAMPAIGN_NAME %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtCampaignName" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="lblSegmentName" Text="<%$Resources:SEGMENT_NAME %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtSegmentName" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label2" Text="Offer Name" runat="server"></asp:Label>
                                            <input type="text" value="<% =drPlayerOffer[0] %>" class="form-control form-control-sm" readonly="readonly" />
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label3" Text="<%$Resources:STATUS %>" runat="server"></asp:Label>
                                            <input type="text" value="<% =drPlayerOffer[9] %>" class="form-control form-control-sm" readonly="readonly" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label4" Text="<%$Resources:OFFER_START_DATE %>" runat="server"></asp:Label>
                                            <input type="text" value="<% =drPlayerOffer[3] %>" class="form-control form-control-sm" readonly="readonly" />
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label5" Text="<%$Resources:EXPIRATION %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtExpirationDate" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label6" Text="<%$Resources:ISSUED_AMOUNT %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtIssuedAmout" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label7" Text="<%$Resources:USER_ID %>" runat="server"></asp:Label>
                                            <input type="text" value="<% =drPlayerOffer[10] %>" class="form-control form-control-sm" readonly="readonly" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label10" Text=" <%$Resources:REDEEMED_AMOUNT %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtRedeemedAmout" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label9" Text="<%$Resources:REDEEMED_DATE %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtRedeemedDate" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label15" Text="<%$Resources:REDEEMED_PROPERTY %>" runat="server"></asp:Label>
                                            <input type="text" value="<% =drPlayerOffer[23] %>" class="form-control form-control-sm" readonly="readonly" />
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label16" Text="<%$Resources:REDEEMED_LOCATION %>" runat="server"></asp:Label>
                                            <input type="text" value="<% =drPlayerOffer[22] %>" class="form-control form-control-sm" readonly="readonly" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label12" Text="<%$Resources:AVAILABLE_AMOUNT %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtAvailableAmount" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label11" Text="<%$Resources:VOIDED_DATE %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtVoidedDate" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <asp:Label ID="lblPlayerPrivateOffer" Text="<%$Resources:IS_PRIVATE %>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtPlayerPrivateOffer" ReadOnly="true" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>                                        
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblIssuedProperty" Text="<%$Resources:PROPERTY %>" runat="server"></asp:Label></td>
                                            <textarea cols="51" rows="2" readonly="readonly" class="form-control form-control-sm"><% =drPlayerOffer[18] %></textarea>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label8" Text="<%$Resources:DESCLAIMER %>" runat="server"></asp:Label></td>
                                            <textarea cols="51" title="<% =drPlayerOffer[21] %>" rows="2" class="form-control form-control-sm" readonly="readonly"><% =drPlayerOffer[21] %></textarea>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label13" Text="<%$Resources:MEMO %>" runat="server"></asp:Label></td>
                                            <textarea cols="51" rows="2" class="form-control form-control-sm" readonly="readonly"><% =drPlayerOffer[13] %></textarea></td>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <%--Model for Offer Details - 2--%>
            <div id="dvOfferDetail2" class="modal fade" role="dialog">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upOfferDetail2" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body p-2">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblOfferName" Text="Offer Name" runat="server"></asp:Label>
                                            <input type="text" class="form-control form-control-sm" value="<% =drMasterOffer[0] %>" readonly="readonly" />
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label14" Text="<%$Resources:STATUS%>" runat="server"></asp:Label>
                                            <input type="text" class="form-control form-control-sm" value="<% =drMasterOffer[9] %>" readonly="readonly" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblstartDate" Text="<%$Resources:OFFER_START_DATE%>" runat="server"></asp:Label>
                                            <input type="text" class="form-control form-control-sm" value="<% =drMasterOffer[3] %>" readonly="readonly" />
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="lblExpiration" Text="<%$Resources:EXPIRATION%>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtExpiration" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblissueamount" Text="<%$Resources:ISSUED_AMOUNT%>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtIssuedAmoutnew" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="lblUserID" Text="<%$Resources:USER_ID%>" runat="server"></asp:Label>
                                            <input type="text" class="form-control form-control-sm" value="<% =drMasterOffer[10] %>" readonly="readonly" />
                                        </div>
                                    </div>

                                    <div class="row form-group">                                        
                                        <div class="col-6 col-md-6">
                                            <asp:Label ID="lblIsPrivate" Text="<%$Resources:IS_PRIVATE%>" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtIsPrivateOffer" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="Label17" Text="<%$Resources:PROPERTY%>" runat="server"></asp:Label>
                                            <textarea cols="51" rows="4" class="form-control form-control-sm" readonly="readonly"><% =drMasterOffer[18] %></textarea>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblMemo" Text="<%$Resources:MEMO%>" runat="server"></asp:Label>
                                            <textarea cols="51" rows="4" class="form-control form-control-sm" readonly="readonly"><% =drMasterOffer[13] %></textarea>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <%-- Modal Details for Scan barcode--%>
            <div id="dvScanBarCode" class="modal fade" role="dialog">
                <div class="modal-dialog modal-dialog-centered modal-lg">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upScanBarCode" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Panel ID="ScanBarcodeForPlayer" DefaultButton="btnBarcodeOk" runat="server">
                                    <div class="modal-body">
                                        <div class="row align-items-center justify-content-center p-1">
                                            <div class="col-3">
                                                <asp:Label ID="lblBarcode" Text="Enter Barcode" Font-Bold="True" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-3">
                                                <asp:TextBox ID="txtBarcode" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row justify-content-center p-1">
                                            <div class="col-6 text-center">
                                                <asp:Button ID="btnBarcodeOk" CssClass="btn btn-info" runat="server" OnClick="btnBarcodeOk_OnClick"
                                                    Text="Manually Scan Barcode" />
                                            </div>
                                        </div>
                                        <div class="row justify-content-center">
                                            <div class="col text-center">
                                                <strong>
                                                    <asp:Label ID="lblBarcodeMessage" ForeColor="Red" runat="server"></asp:Label>
                                                </strong>
                                            </div>
                                        </div>
                                        <div class="row justify-content-center">
                                            <div class="col text-center">
                                                <strong>
                                                    <asp:Label ID="lblmsg" ForeColor="Red" runat="server"></asp:Label>
                                                </strong>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <%--Model for Offer Restriction--%>
            <div id="dvOfferRestrition" class="modal fade" role="dialog">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upOfferRestrition" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col">
                                            <strong><%= Localize("RESTRICTION") %></strong>
                                        </div>
                                        <div class="col">
                                            <strong><%= Localize("DESCRIPTION") %></strong>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col">
                                            <asp:Label ID="lblDetail" runat="server"></asp:Label>
                                        </div>
                                        <div class="col">
                                            <asp:Label ID="lblDescription" runat="server" Text="My Description"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <%--Model for user authentication--%>
            <div id="dvOfferAction" class="modal fade" role="dialog">
                <div class="modal-dialog modal-dialog-centered modal-lg">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideOfferAction();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upOfferAction" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <asp:Panel ID="pnlPopupValidation" Width="100%" runat="server">
                                            <asp:Panel runat="server" ID="ValidatePasswordPanel">
                                                <div class="row">
                                                    <div class="col-3">
                                                        <span><%= Localize("PASSWORD_COLON") %> </span>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red"><%= Localize("AST_REQUIRED") %></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" CssClass="form-control form-control-sm" TextMode="Password"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel runat="server" ID="ValidateReasonPanel">
                                                <div class="row">
                                                    <div class="col-3">
                                                        <span><%= Localize("REASON_COLON") %></span>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red"><%= Localize("AST_REQUIRED") %> </asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:DropDownList ID="ddlReason" CssClass="form-control form-control-sm mb-1" runat="server" DataTextField="Reason" DataValueField="ID">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel runat="server" ID="ValidateCommentPanel">
                                                <div class="row">
                                                    <div class="col-3">
                                                        <span><%= Localize("COMMENT_COLON") %> </span>
                                                    </div>
                                                    <div class="col-3">
                                                        <asp:Label ID="CommentRequired" runat="server" ForeColor="Red"><%= Localize("AST_REQUIRED") %></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:TextBox ID="TxtAuthComment" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"
                                                            Height="100px"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <div class="row form-group text-center">
                                                <div class="col-12">
                                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnPopupOK" CssClass="btn btn-info" runat="server"
                                                    OnClick="btnPopupOK_Click" OnClientClick="DisableOKButton();" Text="<%$Resources:SUBMIT%>" />
                                                <asp:Button ID="btnPopupCancel" CssClass="btn btn-secondary" runat="server" OnClick="btnPopupCancel_Click" data-dismiss="modal"
                                                    Text="<%$Resources:CANCEL%>" />
                                            </div>
                                        </asp:Panel>

                                        <asp:Panel ID="pnlPopupMessage" runat="server" CssClass="grid" Width="100%">
                                            <div class="row form-group text-center">
                                                <div class="col">
                                                    <asp:Label ID="lblPopupMessage" runat="server" ForeColor="Black" Font-Bold="true"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="text-right">
                                                <div class="col" style="text-align: center">
                                                    <asp:Button ID="btnPopupClose" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnPopupCancel_Click" Text="OK" />
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
            <asp:HiddenField runat="server" ID="hdnAction" Value="0" />

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


