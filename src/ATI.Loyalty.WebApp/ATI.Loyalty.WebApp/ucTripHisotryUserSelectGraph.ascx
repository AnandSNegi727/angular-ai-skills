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
</style>

<script type="text/javascript">

    $(document).ready(function () {
        RenderMultiSelectDropDownRating();
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownRating();
        });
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
                <div class="card card-widget">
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


                        <div id="divdbTripDropDown" class="row">
                            <div class="col-2 col-md-2">
                                Date Range
                                    <asp:DropDownList ID="ddldbTripsDateRange" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm">
                                    </asp:DropDownList>

                                <div id="divdbTripsCustomDate" style="display: none;">
                                    <div class="dbTripStatic50">
                                        <label class='dbTripsLabel'>From</label>
                                    </div>
                                    <asp:TextBox ID="txtdbTripsCustomFrom" runat="server" ClientIDMode="Static" CssClass="inputDate" Width="90"></asp:TextBox>
                                    <img id="imgdbTripsStart" runat="server" onclick="dbTripShowCal('dbTripCalendarStart');" src="~/Images/calendar_icon.png" style="width: 22px; height: 20px; vertical-align: middle;" alt="calendar" />
                                    <div style="z-index: 999; background-color: Aqua;">
                                        <igE:WebMonthCalendar ID="dbTripCalendarStart" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" Width="100px" ClientIDMode="Static">
                                            <ClientEvents SelectionChanged="set_txtdbTripsCustomFrom" />
                                        </igE:WebMonthCalendar>
                                    </div>
                                    <div class="dbTripStatic50">
                                        <label class='dbTripsLabel'>To</label>
                                    </div>
                                    <asp:TextBox ID="txtdbTripsCustomTo" runat="server" ClientIDMode="Static" CssClass="inputDate" Width="90"></asp:TextBox>
                                    <img id="imgdbTripsTo" runat="server" onclick="dbTripShowCal('dbTripCalendarTo');" src="~/Images/calendar_icon.png" style="width: 22px; height: 20px; vertical-align: middle;" alt="calendar" />
                                    <div style="z-index: 999; background-color: Aqua;">
                                        <igE:WebMonthCalendar ID="dbTripCalendarTo" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" Width="100px" ClientIDMode="Static">
                                            <ClientEvents SelectionChanged="set_txtdbTripsCustomTo" />
                                        </igE:WebMonthCalendar>
                                    </div>
                                </div>
                            </div>

                            <div class="col-3 col-md-3">
                                <asp:Label ID="lblRatingType" runat="server" Text="Rating Type"></asp:Label>
                                <asp:ListBox ID="ddlTripRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col-3 col-md-3">
                                <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col-2 col-md-2 p-3">
                                <div class="btn-group btn-group-sm p-1">
                                    <asp:LinkButton runat="server" ID="btnTripData" Text="Trip Data" Width="100px" CssClass="btn btn-info" OnClick="btnTripData_Click"></asp:LinkButton>
                                    <button type="button" class="btn btn-secondary">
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
                                        <%-- foreach start for rows --%>
                                        <% 
                                            foreach (var playerTrip in _playerTripHistoryDetail)
                                            {%>
                                        <tr onclick="togglePlayerRatings('<%: playerTrip.TripNumber %>')" class="pl-rating">
                                            <td scope="col">
                                                <div class="text-center">
                                                    <a id="lnkTripNumber_<%:playerTrip.TripNumber %>" href="#"><%: playerTrip.TripNumber %></a>
                                                </div>
                                            </td>
                                            <td scope="col">
                                                <div class="text-center" onclick="togglePlayerRatings('<%: playerTrip.TripNumber %>')">
                                                    <%: playerTrip.TripStartDTO %>
                                                </div>
                                            </td>
                                            <td scope="col">
                                                <div class="text-center">
                                                    <%: playerTrip.TripEndDTO %>
                                                </div>
                                            </td>
                                            <td scope="col">
                                                <div class="text-center">
                                                    <a id="lnkProp<%:playerTrip.TripNumber %>" href="#"><%: playerTrip.Property %></a>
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
                                        <tr id="tr_<%: playerTrip.TripNumber %>" class="font-italic font-weight-light displayNone">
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
                                                <%= HttpUtility.HtmlDecode(GenerateCol(dataPoint.Key, tripRating, "text-center",  true)) %>
                                            </td>

                                            <%} %>
                                        </tr>
                                        <%} %>

                                        <%} %>

                                        <%-- foreach end --%>
                                        <%} %>
                                    </tbody>
                                </table>


                                <asp:GridView runat="server" ID="gvTripList" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" Visible="false"
                                    DataKeyNames="TripNumber" Height="100%" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap"
                                    OnRowDataBound="GvTripList_RowDataBound">

                                    <Columns>
                                        <asp:TemplateField HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                            <HeaderTemplate>
                                                <div>Trip Number</div>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkTripNumber" runat="server" Text='<%# Eval("TripNumber")%>' CommandName="EditData" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <%# AddChildGridRow(Eval("TripNumber")) %>
                                                <asp:GridView runat="server" ID="gvTripRatings" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="true"
                                                    DataKeyNames="TripNumber" GridLines="None" CssClass="table table-head-fixed text-nowrap" ShowHeader="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="RatingTypeName" HeaderText=" Rating Type" />
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                                <asp:GridView ID="gvTripList2" runat="server" GridLines="None" AutoGenerateColumns="false" OnRowCommand="gvTripList_RowCommand" CssClass="table table-head-fixed text-nowrap" ShowFooter="true"
                                    OnRowDataBound="GvTripList_RowDataBound" DataKeyNames="TripNumber" Visible="false">
                                    <%--<AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>--%>
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <div class="text-center">Trip Number </div>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkTripNumber1" runat="server" Text='<%# Eval("TripNumber")%>' CommandName="EditData" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'></asp:LinkButton>
                                                <asp:Literal ID="ltrChildGrid" runat="server">
                                                </asp:Literal>
                                                <asp:PlaceHolder ID="PlaceHolder1" runat="server"></asp:PlaceHolder>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField>
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--     <asp:TemplateField>
                                            <ItemTemplate>
                                                <%# AddNewRow(Eval("TripNumber")) %>
                                                <asp:GridView ID="gvTripRatings" runat="server" Width="100%" GridLines="None" ShowHeader="false" AutoGenerateColumns="false" DataKeyNames="TripNumber" AllowPaging="false">
                                                    <Columns>
                                                        <asp:BoundField DataField="RatingTypeName" />
                                                    </Columns>
                                                </asp:GridView>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                    </Columns>
                                    <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <%--<HeaderStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyHeaderCSS"></HeaderStyle>--%>
                                    <FooterStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyFooterCSS" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                        NextPageText="Next" LastPageText="Last" />
                                    <EmptyDataTemplate>
                                        No Criteria Exist.
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

<script type="text/javascript">
    $(document).ready(function () {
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



        if ($('#<%=gvTripList.ClientID %>').is(':visible')) {
            expandChart(true);
        }
        else {
            expandChart(false);
        }
        if ($('#ddldbTripsDateRange').val() == 'custom') {
            $('#divdbTripsCustomDate').show();
        }
        else {
            $('#divdbTripsCustomDate').hide();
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
        var selectedRowId = 'tr_' + tripNumber;
        //$('#gvPlayerTripHistory > tbody  > tr').each(function (index, tr) {

        //    debugger;
        //    if (tr.id != '' && tr.id == selectedRowId) {
        //        $('#' + tr.id).show();
        //    }
        //    else if (tr.id != '') {
        //        $('#' + tr.id).hide();
        //    }
        //});


        // pl-rating

        $('.pl-rating').each(function (index) {

            debugger;


            //if (tr.id != '' && tr.id == selectedRowId) {
            //    $('#' + tr.id).show();
            //}
            //else if (tr.id != '') {
            //    $('#' + tr.id).hide();
            //}
        });




    }

</script>
