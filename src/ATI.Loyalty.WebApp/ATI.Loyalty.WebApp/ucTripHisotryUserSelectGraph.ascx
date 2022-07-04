<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucTripHisotryUserSelectGraph.ascx.cs" Inherits="ATI.Loyalty.WebApp.ucTripHisotryUserSelectGraph" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.ListControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register TagPrefix="igE" Namespace="Infragistics.Web.UI.EditorControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<link href="/CSS/CustomGridView.css" rel="stylesheet" />
<style type="text/css">
    .multiselect-container {
        width: 404px !important;
    }

    .rating {
        padding: 0 !important;
        vertical-align: top !important;
        border-top: 0px !important;
    }

    .tblfooter {
    }
</style>

<script type="text/javascript">

    $(document).ready(function () {
        RenderMultiSelectDropDownRating();
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownRating();
        });

        $(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });

    });

    function RenderMultiSelectDropDownRating() {
        $('#<%=ddlTripRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            nonSelectedText: '----Select Rating Type----',
            nSelectedText: 'selected',
            allSelectedText: 'All Rating Types',
            selectAllText: 'Select all'
        });
    }

</script>
<asp:UpdatePanel ID="updTrips" runat="server">
    <ContentTemplate>
        <div class="row" id="divGraph2x" runat="server">
            <div class="col-12 col-sm-12">
                <div class="card card-widget mb-0">
                    <div class="card-body">
                        <div class="row displayNone">
                            <div id="dvProgressBar" class="col col-md text-center" style="visibility: hidden; margin-top: 18px;">
                                <span style="color: black;">Loading Grid, Please Wait...</span>
                            </div>
                        </div>

                        <div id="dbTripTabs" class="row form-group displayNone">
                            <div class="col-4 col-md-4">
                                <asp:Button ID="btnTripSave" runat="server" CssClass="btn btn-sm btn-info btn-block" OnClick="btnTripSave_click" Text="Save Search Settings" Visible="false" />
                            </div>
                            <div class="col-4 col-md-4">
                                <asp:Button ID="btnExport" runat="server" CssClass="btn btn-sm btn-info btn-block" OnClick="btnExport_Click" Text="Export" />
                            </div>
                        </div>

                        <div id="divdbTripDropDown" class="row mb-4">
                            <div class="col-2 col-md-2">
                                Date Range
                                <asp:DropDownList ID="ddldbTripsDateRange" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="DdldbTripsDateRange_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>

                            <div class="col-2 col-md-2 pt-3 mt-1" id="dvTripPeriod" style="display: none">
                                <asp:TextBox ID="txtTripPeriodValue" runat="server" CssClass="numeric form-control form-control-sm" MaxLength="3" AutoPostBack="true" />
                            </div>

                            <div class="col-3 col-md-3">
                                <asp:Label ID="lblRatingType" runat="server" Text="Rating Type"></asp:Label>
                                <asp:ListBox ID="ddlTripRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col-3 col-md-3">
                                <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>
                            <div class="col-1 col-md-1 pt-3 mt-1">
                                <asp:LinkButton runat="server" ID="btnTripData" Text="Search" Width="100px" CssClass="btn btn-sm btn-info" OnClick="btnTripData_Click"></asp:LinkButton>
                            </div>
                            <div class="col-2 col-md-2 p-3 displayNone">
                                <div class="btn-group btn-group-sm p-1">
                                    <button type="button" class="btn btn-secondary displayNone">
                                        <i id="btnSearchIcon" class="fa fa-chevron-circle-right"></i>
                                    </button>
                                </div>
                            </div>
                        </div>
                        <div id="divdbTripGraph">
                            <div style="overflow: hidden;" id="DivHeaderRow">
                            </div>

                            <div style="overflow: scroll;" id="tdTripsTheGraph">
                                <table class="table table-head-fixed text-nowrap" cellspacing="0" border="0" id="gvPlayerTripHistory" style="border-collapse: collapse;">
                                    <thead>
                                        <tr>
                                            <th scope="col">
                                                <div class="text-center">Trip Number</div>
                                            </th>

                                            <th scope="col">
                                                <div class="text-center">From</div>
                                            </th>

                                            <th scope="col">
                                                <div class="text-center">To</div>
                                            </th>

                                            <th scope="col">
                                                <div class="text-center">Property</div>
                                            </th>

                                            <% foreach (var item in _configuredDataPoints)
                                                {%>
                                            <th scope="col">
                                                <div class="text-center"><%: item.Value %></div>
                                            </th>
                                            <%} %>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <% if (IsDisplayPlayerTripHistory)
                                            {%>

                                        <%-- foreach start for rows --%>
                                        <% 
                                            if (_playerTripHistoryDetail != null && _playerTripHistoryDetail.Count() != 0)
                                            {
                                                foreach (var playerTrip in _playerTripHistoryDetail)
                                                {%>
                                        <tr onclick="togglePlayerRatings('<%: playerTrip.TripNumber %>')" class="pl-rating">
                                            <td scope="col">
                                                <div class="text-center">
                                                    <a id="lnkTripNumber_<%:playerTrip.TripNumber %>" href="#"><%: playerTrip.TripNumber %></a>
                                                </div>
                                            </td>
                                            <td scope="col">
                                                <div class="text-center">
                                                    <%: playerTrip.TripStartDTO %>
                                                </div>
                                            </td>
                                            <td scope="col">
                                                <div class="text-center">
                                                    <%: playerTrip.TripEndDTO %>
                                                </div>
                                            </td>
                                            <td scope="col">
                                                <div class="text-center" title="<%:playerTrip.PropertyName %>">
                                                    <%: playerTrip.PropertyCode %>
                                                </div>
                                            </td>

                                            <%foreach (var dataPoint in _configuredDataPoints)
                                                {%>
                                            <td scope="col">
                                                <%= HttpUtility.HtmlDecode(GenerateCol(dataPoint.Key, playerTrip)) %>
                                            </td>

                                            <%} %>
                                        </tr>

                                        <%-- checking for rating types  --%>
                                        <% if (playerTrip.PlayerTripRatings != null && playerTrip.PlayerTripRatings.Count() > 0)
                                            { %>
                                        <%-- rating types rows  --%>

                                        <% var PlayerTripRatings = playerTrip.PlayerTripRatings.OrderBy(rating => rating.RatingTypeName);
                                            foreach (var tripRating in PlayerTripRatings)
                                            {%>
                                        <tr id="tr_<%: playerTrip.TripNumber %>" class="font-italic font-weight-light displayNone plrating-<%:playerTrip.TripNumber %>">
                                            <td scope="col" colspan="3" class="rating">
                                                <div class="text-right">
                                                    <%: tripRating.RatingTypeName %>
                                                </div>
                                            </td>

                                            <td scope="col" class="rating">
                                                <div class="text-center">-</div>
                                            </td>
                                            <%-- generating rows and colums based on data points --%>
                                            <%foreach (var dataPoint in _configuredDataPoints)
                                                {%>
                                            <td scope='col' class="rating">
                                                <%= HttpUtility.HtmlDecode(GenerateCol(dataPoint.Key, tripRating, true)) %>
                                            </td>

                                            <%} %>
                                        </tr>
                                        <%} %>

                                        <%} %>

                                        <%-- foreach end --%>
                                        <%} %>
                                        <%} %>
                                        <tr class="tblfooter" style="color: White; background-color: #424342; font-weight: bold;">
                                            <td colspan="4" class="text-right">Total</td>
                                            <%= HttpUtility.HtmlDecode(GenerateGridFooter()) %>
                                        </tr>
                                        <%}
                                            else
                                            {  %>
                                        <tr>
                                            <td colspan=" 30">
                                                <span class="error">No Trip Data exist for the Player for the Selected Filters</span>
                                            </td>
                                        </tr>

                                        <%} %>
                                    </tbody>
                                </table>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
<script src="JS/jquery.limitkeypress.min.js" type="text/javascript"></script>
<script type="text/javascript">
    $(document).ready(function () {

        $('#ddldbTripsDateRange').on('change', function () {
            $('#txtTripPeriodValue').val('');
            var slectedText = $(this).find('option:selected').text();
            if (slectedText == 'Last Trip' || slectedText == 'Last Days' || slectedText == 'Last Month') {
                $('#dvTripPeriod').show();
            }
            else {
                $('#dvTripPeriod').hide();
            }
        });

        $('#dbTripSetGraph').click(function () {
            if ($('#divdbTripDropDown').is(":visible")) {
                expandChart(true);
            }
            else {
                expandChart(false);
            }
        });

        if ($('#gvPlayerTripHistory').is(':visible') || $('#gvPlayerTripHistory').length > 0) {
            expandChart(true);
        }
        else {
            expandChart(false);
        }

        var selectedText = $('#ddldbTripsDateRange option:selected').text();
        if (selectedText == 'Last Trip' || selectedText == 'Last Days' || selectedText == 'Last Month') {
            $('#dvTripPeriod').show();
        }
        else {
            $('#dvTripPeriod').hide();
        }

    });
    function expandChart(showChart) {

        if (showChart) {
            /* $('#divdbTripDropDown').slideUp();*/
            $('#divdbTripGraph').slideDown();
            $('#dbTripSetGraph').text('Expand Graph Setting');
        }
        else {
            /* $('#divdbTripDropDown').slideDown();*/
            $('#divdbTripGraph').slideUp();
            $('#dbTripSetGraph').text('Hide Graph Setting');

        }
    }
    function dbTripShowCal(cal) {
        $('.calendar').hide();
        $('#' + cal).show();
    }
    function set_txtdbTripsCustomFrom(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        $('#txtdbTripsCustomFrom').focus().val(Dt.format("MM/dd/yyyy"));
        $('.calendar').hide();
    }
    function set_txtdbTripsCustomTo(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        $('#txtdbTripsCustomTo').focus().val(Dt.format("MM/dd/yyyy"));
        $('.calendar').hide();
    }

    function RenderMultiSelectDropDownProperty() {

        $('#<%=ddlProperty.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            nonSelectedText: '----Select Property----',
            nSelectedText: 'selected',
            allSelectedText: 'All Properties',
            selectAllText: 'Select all'
        });
    }

    $(document).ready(function () {
        RenderMultiSelectDropDownProperty();
        $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownProperty();
        });
    });



    function MakeStaticHeader(gridId, height, width, headerHeight, isFooter) {
        //alert(headerHeight);
        headerHeight = $(".MyHeaderCSS").height();
        //alert(headerHeight);
        var tbl = document.getElementById(gridId);
        if (tbl) {
            var DivHR = document.getElementById('DivHeaderRow');
            var DivMC = document.getElementById('tdTripsTheGraph');
            var DivFR = document.getElementById('DivFooterRow');

            //*** Set divheaderRow Properties ****
            DivHR.style.height = headerHeight + 'px';
            //DivHR.style.width = (parseInt(width) - 16) + 'px';
            DivHR.style.position = 'relative';
            DivHR.style.top = '0px';
            DivHR.style.zIndex = '10';
            DivHR.style.verticalAlign = 'top';

            //*** Set divMainContent Properties ****
            //DivMC.style.width = width + 'px';
            //DivMC.style.height = height + 'px';
            DivMC.style.position = 'relative';
            DivMC.style.top = -headerHeight + 'px';
            DivMC.style.zIndex = '1';

            //*** Set divFooterRow Properties ****
            DivFR.style.width = (parseInt(width) - 16) + 'px';
            DivFR.style.position = 'relative';
            DivFR.style.top = -headerHeight + 'px';
            DivFR.style.verticalAlign = 'top';
            DivFR.style.paddingtop = '2px';

            if (!isFooter) {
                var tblfr = tbl.cloneNode(true);
                tblfr.removeChild(tblfr.getElementsByTagName('tbody')[0]);
                var tblBody = document.createElement('tbody');
                tblfr.style.width = '100%';
                tblfr.cellSpacing = "0";
                tblfr.border = "0px";
                tblfr.rules = "none";
                //*****In the case of Footer Row *******
                tblBody.appendChild(tbl.rows[tbl.rows.length - 1]);
                tblfr.appendChild(tblBody);
                DivFR.appendChild(tblfr);
            }
            //****Copy Header in divHeaderRow****
            DivHR.appendChild(tbl.cloneNode(true));

        }
    }

    function OnScrollDiv(Scrollablediv) {
        document.getElementById('DivHeaderRow').scrollLeft = Scrollablediv.scrollLeft;
        document.getElementById('DivFooterRow').scrollLeft = Scrollablediv.scrollLeft;
    }


    function ShowProgressBar() {
        document.getElementById('dvProgressBar').style.visibility = 'visible';
    }

    function ClearSearch() {
        $('#txtSearchBucket').val('');
        SearchBucket();
    }

    function HideProgressBar() {
        document.getElementById('dvProgressBar').style.visibility = "hidden";
    }

    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {

        $('#ddldbTripsDateRange').on('change', function () {
            if ($(this).val() == 10) {
                $('#divdbTripsCustomDate').show();
            }
            else {
                $('#divdbTripsCustomDate').hide();
            }

        });
        $('#dbTripSetGraph').click(function () {
            if ($('#divdbTripDropDown').is(":visible")) {
                expandChart(true);
            }
            else {
                expandChart(false);
            }
        });



        if ($('#ddldbTripsDateRange').val() == 'custom') {
            $('#divdbTripsCustomDate').show();
        }
        else {
            $('#divdbTripsCustomDate').hide();
        }
    }

    function togglePlayerRatings(tripNumber) {
        $('.plrating-' + tripNumber).toggle();

    }

</script>
