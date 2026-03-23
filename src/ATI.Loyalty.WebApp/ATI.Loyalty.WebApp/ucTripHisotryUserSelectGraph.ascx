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
        color: #000;
        background-color: #ede9e9;
        font-weight: bold;
    }

    .pl-rating {
        cursor: pointer;
    }

    .pr5 {
        padding-right: 5px;
    }

    .txtTripPeriodValue {
        padding: 0.25rem 0.25rem !important;
    }
</style>

<script type="text/javascript">
    var hidePropertyDropdown = false, hideRatingDropdown = false;
    $(document).ready(function () {

        document.addEventListener('click', function (event) {
            ShowHidePropertyDropdown(false);
            ShowHideRatingDropdown(false);
        });
        RenderMultiSelectDropDownRating();
        RenderMultiSelectDropDownProperty();

        SetMultiselectDropdown();

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownRating();
            RenderMultiSelectDropDownProperty();
            SetMultiselectDropdown();
            DdldbTripsDateRange_OnChange();
        });
        $('#dvFromDate').show();
        $('#dvToDate').show();
        var selectedText = $("#ddldbTripsDateRange option:selected").text();
        if (selectedText != 'Custom') {
            $('#dvFromDate').hide();
            $('#dvToDate').hide();
        }

        $(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });

    });

    function RenderMultiSelectDropDownRating() {
        $('#<%=ddlTripRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left lstRatingType-class',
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

        $('.lstRatingType-class').unbind('click');
        $('.lstRatingType-class').click(function (e) {
            ShowHidePropertyDropdown(false);
            if (hideRatingDropdown == false) {
                ShowHideRatingDropdown(true);
                e.stopPropagation();
            }
            else {
                ShowHideRatingDropdown(false);
                e.stopPropagation();
            }
        })
    }

    function RenderMultiSelectDropDownProperty() {
        $('#<%=ddlProperty.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left lstPropertyTrip-class',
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

        $('.lstPropertyTrip-class').unbind('click');
        $('.lstPropertyTrip-class').click(function (e) {
            ShowHideRatingDropdown(false);
            if (hidePropertyDropdown == false) {
                ShowHidePropertyDropdown(true);
                e.stopPropagation();
            }
            else {
                ShowHidePropertyDropdown(false);
                e.stopPropagation();
            }
        })
    }

    function ShowHidePropertyDropdown(show) {
        hidePropertyDropdown = show;
        if (show) {
            $('.lstPropertyTrip-class').next('.dropdown-menu').show();
        }
        else {
            $('.lstPropertyTrip-class').next('.dropdown-menu').hide();
        }
    }

    function ShowHideRatingDropdown(show) {
        hideRatingDropdown = show;
        if (show) {
            $('.lstRatingType-class').next('.dropdown-menu').show();
        }
        else {
            $('.lstRatingType-class').next('.dropdown-menu').hide();
        }
    }

    function ShowWaitAnimation() {
        $('#pageSpinner').show();
        $('#divdbTripGraph').hide();  // hide previous content while loading
    }

    function HideWaitAnimation() {
        $('#pageSpinner').hide();
        $('#divdbTripGraph').show();  // show content after load
    }

    function DdldbTripsDateRange_OnChange() {
        $('#dvTripPeriod').hide();
        $('#dvFromDate').hide();
        $('#dvToDate').hide();
     
        var selectedText = $("#ddldbTripsDateRange option:selected").text();

        if (selectedText != null && selectedText != '')
        {   
            switch (selectedText)
            {
                case 'Last Days':
                case 'Last Month':
                case 'Last Trip':
                    $('#dvTripPeriod').show();    
                    break;
                case 'Custom':
                    $('#dvFromDate').show();
                    $('#dvToDate').show();
                    break;
                default:
                    break;
            }
        }
        $("#txtTripPeriodValue").attr("maxlength", "4");

        if (selectedText == "Last Days")
        {
            $("#txtTripPeriodValue").attr("maxlength", "4");
            $("#txtTripPeriodValue").attr("placeholder", "Range 1-2600");
        }
        else if (selectedText == "Last Month")
        {
            $("#txtTripPeriodValue").attr("maxlength", "2");
            $("#txtTripPeriodValue").attr("placeholder", "Range 1-84");
        }
        else if (selectedText == "Last Trip")
        {
            $("#txtTripPeriodValue").attr("maxlength", "3");
            $("#txtTripPeriodValue").attr("placeholder", "Range 1-999");
        }
    }

    $(document).on('change', '#ddldbTripsDateRange', function () {
        DdldbTripsDateRange_OnChange();
        ResetTripPeriodValue();
    });

    function ResetTripPeriodValue() {
        $('#txtTripPeriodValue').val('');
        $('#lblMessage').val('');
        document.getElementById("lblMessage").innerHTML = '';
    }

</script>
<asp:UpdatePanel ID="updTrips" runat="server">
    <ContentTemplate>
        <div class="row" id="divGraph2x" runat="server">
            <div class="col-12 col-sm-12">
                <div class="card card-widget mb-0" style="box-shadow: none !important;">
                    <div class="card-body">
                        <div class="row displayNone">
                            <div id="dvProgressBar" class="col col-md text-center" style="visibility: hidden; margin-top: 18px;">
                                <span style="color: black;">Loading Grid, Please Wait...</span>
                            </div>
                        </div>

                        <div id="divdbTripDropDown" class="row mb-4 mt-2">
                            <div class="col-2 col-md-2">
                                <%= Localize("DATE_RANGE") %>
                                <asp:DropDownList ID="ddldbTripsDateRange" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm" onchange="DdldbTripsDateRange_OnChange();">
                                </asp:DropDownList>
                            </div>
                            <div class="col-2 col-md-2" id="dvFromDate" runat="server">
                                <span><%= Localize("From_Date")%></span>
                                <div class="input-group date datePicker" id="FrmDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" onpaste="return false;" MaxLength="10" AutoPostBack="false" data-target="#FrmDate" />
                                    <div class="input-group-append" data-target="#FrmDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-2 col-md-2" id="dvToDate" runat="server">
                                <span><%= Localize("To_Date")%></span>
                                <div class="input-group date datePicker" id="ToDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" onpaste="return false;" MaxLength="10" AutoPostBack="false" data-target="#ToDate" />
                                    <div class="input-group-append" data-target="#ToDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>


                            <div class="col-2 col-md-2" id="dvTripPeriod" style="display: none" runat="server">
                                <%= Localize("VALUE") %>
                                <asp:TextBox ID="txtTripPeriodValue" runat="server" CssClass="numeric form-control form-control-sm txtTripPeriodValue" MaxLength="4" />
                            </div>

                            <div class="col-2 col-md-2">
                                <asp:Label ID="lblRatingType" runat="server" Text="<%$Resources:RATING_TYPE%>"></asp:Label>
                                <asp:ListBox ID="ddlTripRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col-2 col-md-2">
                                <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY%>"></asp:Label>
                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col col-md col col-md mt-3 pt-1">
                                <asp:Button ID="btnTripHistorySearch" runat="server" Text="<%$Resources:SEARCH%>" CssClass="btn btn-sm btn-info mb-1" OnClick="BtnTripHistorySearch_Click" OnClientClick="ShowWaitAnimation();"></asp:Button>
                                <asp:Button ID="BtnTripData" runat="server" CssClass="btn btn-sm btn-info mb-1" Text="Trip Data" OnClick="BtnTripData_Click" />
                               <asp:Button ID="btnTripSave" runat="server" CssClass="btn btn-sm btn-info mb-1" OnClick="BtnTripSave_click" Text="<%$Resources:TRIP_SAVE_SETTING%>" ToolTip="This will save the settings selected and display the trip information in this format every time a player's trip is accessed." />
                            </div>
                        </div>

                        <div id="dvMessage" runat="server" class="mt-2">
                            <div class="col col-md text-center text-info" id="pageSpinner" style="display: none">
                                <span class="spinner-border spinner-border-sm" style="width: 2rem; height: 2rem;"></span>
                            </div>
                            <div class="col col-md text-center mb-3">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div id="divdbTripGraph" style="display:none;">
                            <div style="overflow: auto; max-height: 510px;" id="tdTripsTheGraph">
                                <table class="table table-head-fixed text-nowrap" cellspacing="0" border="0" id="gvPlayerTripHistory" style="border-collapse: collapse;">
                                    <thead>
                                        <tr>
                                            <th scope="col" class="tblheader">
                                                <div class="text-center"><%= Localize("TRIP_NUMBER") %></div>
                                            </th>

                                            <th scope="col" class="tblheader">
                                                <div class="text-center"><%= Localize("FROM") %></div>
                                            </th>

                                            <th scope="col" class="tblheader">
                                                <div class="text-center"><%= Localize("TO") %></div>
                                            </th>

                                            <th scope="col" class="tblheader">
                                                <div class="text-center"><%= Localize("TRIP_PROPERTY") %></div>
                                            </th>

                                            <% if (_configuredDataPoints != null
                                                      && _configuredDataPoints.Count != 0)
                                                {
                                                    foreach (var item in _configuredDataPoints)
                                                    {%>
                                            <th scope="col">
                                                <div class="text-center"><%: item.Value %></div>
                                            </th>
                                            <%}
                                                }%>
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
                                        <tr class="pl-rating">
                                            <td scope="col" class="tblheader">
                                                <div class="text-center">
                                                    <% if (CheckBreakDownDataPointEnabled())
                                                        {%>
                                                    <span class="pr5" onclick="togglePlayerRatings(this, '<%: playerTrip.TripNumber %>')">
                                                        <i id="iPrimaryPoint" class="fa fa-chevron-circle-right text-info"></i>
                                                    </span>
                                                    <%} %>
                                                    <a id="lnkTripNumber_<%:playerTrip.TripNumber %>" href="javascript:void(0)" onclick="goToTripRating('<%:playerTrip.TripNumber %>')"><%: playerTrip.TripNumber %></a>
                                                </div>
                                            </td>
                                            <td scope="col" class="tblheader" onclick="togglePlayerRatings(this, '<%: playerTrip.TripNumber %>')">
                                                <div class="text-center">
                                                    <%: playerTrip.TripStartDTO %>
                                                </div>
                                            </td>
                                            <td scope="col" class="tblheader" onclick="togglePlayerRatings(this, '<%: playerTrip.TripNumber %>')">
                                                <div class="text-center">
                                                    <%: playerTrip.TripEndDTO %>
                                                </div>
                                            </td>
                                            <td scope="col" class="tblheader" onclick="togglePlayerRatings(this, '<%: playerTrip.TripNumber %>')">
                                                <div class="text-center" title="<%:playerTrip.PropertyName %>">
                                                    <%: playerTrip.PropertyCode %>
                                                </div>
                                            </td>

                                            <%
                                                if (_configuredDataPoints != null
                                                    && _configuredDataPoints.Count > 0)
                                                {
                                                    foreach (var dataPoint in _configuredDataPoints)
                                                    {%>
                                            <td scope="col" onclick="togglePlayerRatings(this, '<%: playerTrip.TripNumber %>')">
                                                <%= HttpUtility.HtmlDecode(GenerateCol(dataPoint.Key, playerTrip)) %>
                                            </td>

                                            <%}
                                                }%>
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

                                            <%
                                                if (_configuredDataPoints != null
                                                    && _configuredDataPoints.Count > 0)
                                                {%>

                                            <%foreach (var dataPoint in _configuredDataPoints)
                                                    {%>
                                            <td scope='col' class="rating">
                                                <%= HttpUtility.HtmlDecode(GenerateCol(dataPoint.Key, tripRating, true)) %>
                                            </td>

                                            <%} }%>
                                        </tr>
                                        <%} %>

                                        <%} %>

                                        <%-- foreach end --%>
                                        <%} %>
                                        <%} %>
                                        <tr class="tblfooter">
                                            <td colspan="4" class="text-right">Total</td>
                                            <%= HttpUtility.HtmlDecode(GenerateGridFooter()) %>
                                        </tr>
                                        <%}
                                            else
                                            {  %>
                                        <tr>
                                            <td colspan="30" class="text-center pt-4">
                                                <span class="error"><%= Localize("NO_TRIP_DATA") %></span>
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
        <asp:HiddenField ID="hdnSelectedTripNumber" ClientIDMode="Static" runat="server" />
        <asp:HiddenField ID="hdnIsBreakDownEnabled" ClientIDMode="Static" runat="server" />
        <asp:LinkButton ID="lnkBtnTripNumber" ClientIDMode="Static" runat="server" OnClick="NavigateToTripRating" CssClass="displayNone"></asp:LinkButton>
    </ContentTemplate>
</asp:UpdatePanel>
<script src="JS/jquery.limitkeypress.min.js" type="text/javascript"></script>
<script type="text/javascript">

    function SetMultiselectDropdown() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }

    $(document).ready(function () {
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_beginRequest(function () {
            // optional: only for this panel, but OK to run always
            ShowWaitAnimation();
        });
        prm.add_endRequest(function () {
            HideWaitAnimation();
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

    function togglePlayerRatings(sender, tripNumber) {
        var isBreakDownEnabled = $('#hdnIsBreakDownEnabled').val() == 'True' ? true : false;
        if (isBreakDownEnabled) {
            var element = $(sender).parent().find('i')[0];
            if ($(element).hasClass('fa fa-chevron-circle-down text-info')) {
                $(element).removeClass("fa fa-chevron-circle-down text-info");
                $(element).addClass("fa fa-chevron-circle-right text-info");
            }
            else {
                $(element).removeClass("fa fa-chevron-circle-right text-info");
                $(element).addClass("fa fa-chevron-circle-down text-info");
            }
            $('.plrating-' + tripNumber).toggle();
        }
    }

    function goToTripRating(tripNumber) {
        $('#hdnSelectedTripNumber').val(tripNumber);
        $('#lnkBtnTripNumber')[0].click();
    }


    function btnTripHistorySearch() {

        $('#btnTripHistorySearch')[0].click();
    }
</script>
