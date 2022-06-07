<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardTrips.aspx.cs" MasterPageFile="~/ATI.Loyalty.WebApp.Master" Inherits="ATI.Loyalty.WebApp.DashBoardTrips" %>

<%@ Import Namespace="ATI.Loyalty.WebApp.App_Constants" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Import Namespace="ATI.Loyalty.Common.Utility.Utilities" %>
<%@ Import Namespace="ATI.Loyalty.WebApp" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igch" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igE" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>

<%@ Register Src="~/ucTripHisotryUserSelectGraph.ascx" TagName="ucTripHisotryUserSelectGraph" TagPrefix="ucUserSeletedGraph" %>

<asp:Content ID="DashboardTrips" ContentPlaceHolderID="head" runat="server">

    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        .nv-link {
            color: black;
            font-weight: 600;
        }

        .trp-link {
            border: none;
            background-color: white;
            color: #007bff;
            cursor: pointer;
            text-decoration-line: underline;
        }

        .scroll-hght {
            height: 200px;
        }

        #tbl-buckets tbody {
            line-height: 0.5 !important;
        }


        #tbl-buckets tr:hover td {
            background-color: aliceblue
        }

        #grdVwRatingType tbody {
            line-height: 0.5 !important;
        }

        .multiselect-container {
            width: 404px !important;
        }

        .tripstabs {
            color: #007bff !important;
            border: 1px solid #d1d1d1;
            border-bottom: none;
            border-bottom-left-radius: 0 !important;
            border-bottom-right-radius: 0 !important;
            background-color: #fff !important;
        }

            .tripstabs:hover {
                color: #000 !important;
            }

        .nav-pills .nav-link.active, .nav-pills .show > .nav-link {
         color :#000 !important;
        }

    </style>

    <script type="text/javascript">
        function LaunchRatingListPopUp() {
            $("#divRatingPopup").modal({ backdrop: 'static', keyboard: false });
        }


    </script>

</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">



    <script type="text/javascript">      

        $(document).ready(function () {
            ltdExpandChart(true);
            ltdBucketExpandChart(true);

            $('#ddlLtdTripsDateRange').on('change', function () {
                if ($(this).val() == 10) {
                    $('#divLtdTripsCustomDate').show();
                }
                else {
                    $('#divLtdTripsCustomDate').hide();
                }
            });
            if ($('#ddlLtdTripsDateRange').val() == 10) {
                $('#divLtdTripsCustomDate').show();
            } else {
                $('#divLtdTripsCustomDate').hide();
            }

            $('#ltdTripSetGraph').click(function () {
                if ($('#divltdTripDropDown').is(":visible")) {
                    ltdExpandChart(true);
                }
                else {
                    ltdExpandChart(false);
                }
            });

            $('#ltdBucketSetGraph').click(function () {
                if ($('#dvBucktDrpDwn').is(":visible")) {
                    ltdBucketExpandChart(true);
                }
                else {
                    ltdBucketExpandChart(false);
                }
            });

            $('#btnExpandCollapse').click(function () {
                const height = document.querySelector('#pnlLife').offsetHeight;
                if (height == "315") {
                    GridExpandCompress(height);
                }
                else {
                    GridExpandCompress(height);
                }
            });
        });


        function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtfrom.ClientID%>').focus();
            document.getElementById('<%=txtfrom.ClientID%>').value = Dt.format("MM/dd/yyyy");
           <%-- //document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';--%>
            document.getElementById('<%=btnLineGraph.ClientID%>').style.display = 'block';
        }

        function set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtTo.ClientID%>').focus();
            document.getElementById('<%=txtTo.ClientID%>').value = Dt.format("MM/dd/yyyy");
          <%--  //document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display = 'none';--%>
            document.getElementById('<%=btnLineGraph.ClientID%>').style.display = 'block';
        }

        function DisplayRefresh() {
            document.getElementById('<%=btnLineGraph.ClientID%>').style.display = 'block';
        }
        function HideRefresh() {
            document.getElementById('<%=btnLineGraph.ClientID%>').style.display = 'none';
        }
       <%-- function AskConfirmation1() {
            document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display = 'none';
            if (document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display == 'block') {
                document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'block';
            }
        }--%>

       <%-- function AskConfirmation2() {
            document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';
            if (document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display == 'block') {
                document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display = 'block';
            }
        }--%>
        function ValidateInputs() {

            var txtto = document.getElementById('<%=txtTo.ClientID%>');
            var txtfrom = document.getElementById('<%=txtfrom.ClientID%>');

            var valuetxt = "";
            if (txtfrom.value != "  /  /    " && txtfrom.value != "") {
                if (!isDateWithValidYear(txtfrom.value)) {
                    alert("Invalid Date Format");
                    valuetxt = "";
                    txtfrom.value = "";
                    return false;
                }
                else {
                    valuetxt = txtfrom.value;
                    //return true;
                }
            }
            if (txtto.value != "  /  /    " && txtto.value != "") {
                if (!isDateWithValidYear(txtto.value)) {
                    alert("Invalid Date Format");
                    valuetxt = "";
                    txtto.value = "";
                    return false;
                }
                else {
                    valuetxt = txtto.value;
                    //return true;
                }
            }
            if (valuetxt != "")
                return true;
        }
        function isDateWithValidYear(dateStr) {
            var datePat = /^(\d{1,2})(\/|-)(\d{1,2})\2(\d{2}|\d{4})$/;

            // To require a 4 digit year entry, use this line instead:
            //var datePat = /^(\d{1,2})(\/|-)(\d{1,2})\2(\d{2})$/;

            var matchArray = dateStr.match(datePat); // is the format ok?
            if (matchArray == null) {
                //alert("Date is not in a valid format.")
                return false;
            }

            month = matchArray[1]; // parse date into variables
            day = matchArray[3];
            year = matchArray[4];


            if (month < 1 || month > 12) { // check month range
                //alert("Month must be between 1 and 12.");
                return false;
            }

            if (day < 1 || day > 31) {
                //alert("Day must be between 1 and 31.");
                return false;
            }

            if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
                //alert("Month "+month+" doesn't have 31 days!")
                return false
            }

            if (month == 2) {
                // check for february 29th
                var isleap = (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0));
                if (day > 29 || (day == 29 && !isleap)) {
                    //alert("February " + year + " doesn't have " + day + " days!");
                    return false;
                }
            }

            return true;  // date is valid
        }
        function ShowLineGraphMessage() {
            if (document.getElementById('dvMsg') != null) {
                document.getElementById('dvMsg').style.display = 'block';
            }
        }

        function ltdExpandChart(showChart) {
            if (showChart) {
                $('#divltdTripDropDown').css("visibility", "hidden");
                $('#divltdTripDropDown').slideUp();
                $('#divltdTripGraph').slideDown();
                $('#ltdTripSetGraph').text('Date Range Setting');
            }
            else {
                $('#divltdTripDropDown').css("visibility", "visible");
                $('#divltdTripDropDown').slideDown();
                $('#divltdTripGraph').slideUp();
                $('#ltdTripSetGraph').text('Hide Date Range Setting');
            }
        }

        function ltdBucketExpandChart(showChart) {
            if (showChart) {
                $('#dvBucktDrpDwn').css("visibility", "hidden");
                $('#dvBucktDrpDwn').slideUp();
                $('#divltdTripGraph').slideDown();
                $('#ltdBucketSetGraph').text('Bucket Filter');
            }
            else {
                $('#dvBucktDrpDwn').css("visibility", "visible");
                $('#dvBucktDrpDwn').slideDown();
                $('#divltdTripGraph').slideUp();
                $('#ltdBucketSetGraph').text('Hide Bucket Filter');
            }
        }

        function GridExpandCompress(height) {
            if (height == "315") {
                $('#icBtnExpandCollapse').removeClass('fa-expand');
                $('#icBtnExpandCollapse').addClass('fa-compress');
                document.getElementById('pnlLife').style.height = "640px";
                $('#dvTripGridDisplay').css("visibility", "hidden");
            }
            else {
                $('#icBtnExpandCollapse').removeClass('fa-compress');
                $('#icBtnExpandCollapse').addClass('fa-expand');
                document.getElementById('pnlLife').style.height = "315px";
                $('#dvTripGridDisplay').css("visibility", "visible");
            }
        }

        function ValidateDates() {
            var ddlValue = $('#ddlLtdTripsDateRange').val();
            if (ddlValue == 10) {
                var txtfrom = $('#txtStartDateFilter').val();
                var txtto = $('#txtEndDateFilter').val();
                if (txtto.length == 0 && !isDateWithValidYear(txtfrom)) {
                    $('#txtStartDateFilter').focus();
                    return false;
                }
                else if (txtfrom.length == 0 && !isDateWithValidYear(txtto)) {
                    $('#txtEndDateFilter').focus();
                    return false;
                }
            }
        }
        function SetTrip(sender, tripNumber, propertyNo) {
            $('#hdnTrip').val(tripNumber + "|" + propertyNo);
            $('#' + sender.id).siblings()[0].click();
        }

    </script>

    <div class="card">
        <div class="card-header">
            <ul class="card-title nav nav-pills ml-auto p-2">
                <li class="nav-item">
                    <asp:LinkButton ID="btnDateTripHistry" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="Life to Date Trip History" />
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="btnPlyrTrpHstry" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="Player Trip History" />
                </li>
            </ul>

            <%--<div class="card-tools">
                <button type="button" class="btn btn-tool mt-1" data-card-widget="maximize">
                    <i class="fas fa-expand"></i>
                </button>
            </div>--%>
        </div>

        <div id="lifeToTrpHstry" runat="server" class="card-body" style="min-height: 680px;">
            <asp:UpdatePanel runat="server" ID="UpdPnlLfeTrpHstry">
                <ContentTemplate>
                    <div class="row form-group">
                        <div class="col col-md">
                            <span>Date Range</span>
                            <asp:DropDownList ID="ddlLtdTripsDateRange" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlLtdTripsDateRange_SelectedIndexChanged"></asp:DropDownList>
                        </div>

                        <div id="dvCustomStrtDate" runat="server" visible="false" class="col col-md">
                            <span>Start Date</span>
                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div id="dvCustomEndDate" runat="server" visible="false" class="col col-md">
                            <span>End Date</span>
                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="col col-md mt-1 pt-3">
                            <asp:ListBox ID="ddlBuckets" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                        </div>

                        <div class="col-2 col-md-2 mt-3 text-muted text-sm">
                            <span style="color: cornflowerblue;">*Filter applicable only for buckets specific to a trip.</span>
                        </div>

                        <div class="col-2 col-md-2 mt-1 pt-3">
                            <asp:LinkButton runat="server" ID="lnkSearch" Text="Search" CssClass="btn btn-sm btn-info" OnClick="lnkSearch_Click"></asp:LinkButton>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-4 col-md-4">
                            <div class="card card-info">
                                <div class="card-header">
                                    <h3 class="card-title">Trip History Details</h3>
                                    <div class="card-tools">
                                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                            <i class="fas fa-expand"></i>
                                        </button>
                                    </div>
                                </div>

                                <div class="card-body bal-body scroll-y" style="height: 500px;">
                                    <div class="row">
                                        <div class="col col-md">
                                            <table class="table table-head-fixed text-nowrap" id="tbl-buckets">
                                                <tbody class="tr-height">
                                                    <% if (_totalTripDetails != null)
                                                        {%>
                                                    <tr>
                                                        <td class="nv-link">Total Trips</td>
                                                        <td><%: _totalTripDetails.TotalTrips %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">Total Properties</td>
                                                        <td><%: _totalTripDetails.TotalProperties %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">Start Date</td>
                                                        <td><%: _totalTripDetails.StartDate %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">End Date</td>
                                                        <td><%: _totalTripDetails.EndDate %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">Days Played</td>
                                                        <td><%: _totalTripDetails.DaysPlayed %></td>
                                                    </tr>
                                                    <% if (Regex.IsMatch(_totalTripDetails.TheoWin, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                        {%>
                                                    <tr>
                                                        <td class="nv-link">Theo Win</td>
                                                        <td style="color: red"><%: _totalTripDetails.TheoWin %></td>
                                                    </tr>
                                                    <% }
                                                        else
                                                        {%>
                                                    <tr>
                                                        <td class="nv-link">Theo Win</td>
                                                        <td style="color: black"><%: _totalTripDetails.TheoWin %></td>
                                                    </tr>
                                                    <%  }
                                                        if (Regex.IsMatch(_totalTripDetails.ActualWin, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                        {%>
                                                    <tr>
                                                        <td class="nv-link">Actual Win</td>
                                                        <td style="color: red"><%: _totalTripDetails.ActualWin %></td>
                                                    </tr>
                                                    <% }
                                                        else
                                                        {%>
                                                    <tr>
                                                        <td class="nv-link">Actual Win</td>
                                                        <td style="color: black"><%: _totalTripDetails.ActualWin %></td>
                                                    </tr>
                                                    <%} %>
                                                    <% foreach (var buckets in _totalTripDetails.TripBucketViewDetails)
                                                        {
                                                            //Ignore null category buckets
                                                            if (string.IsNullOrEmpty(buckets.BucketCategory))
                                                            {
                                                                continue;
                                                            }
                                                    %>

                                                    <%else if (buckets.BucketCategory.Equals("Comp", StringComparison.InvariantCultureIgnoreCase))
                                                        {
                                                            if (buckets.CompRedeemed != 0 || buckets.BucketAwardsRedeemed != 0 || buckets.PrizeRedeemed != 0)
                                                            {
                                                                if (buckets.CompRedeemed < 0)
                                                                {%>
                                                    <tr>
                                                        <td title="<%: buckets.BucketViewDisplayName + " Redeemed" %>" class="nv-link"><%: buckets.BucketViewDisplayName + " Redeemed" %></td>
                                                        <td style="color: red"><%: GetFormatedString(buckets.CurrencySymbol,buckets.CompRedeemed) %></td>
                                                    </tr>
                                                    <%}
                                                        else
                                                        {%>
                                                    <tr>
                                                        <td title="<%: buckets.BucketViewDisplayName + " Redeemed" %>" class="nv-link"><%: buckets.BucketViewDisplayName + " Redeemed" %></td>
                                                        <td><%: (buckets.CurrencySymbol + buckets.CompRedeemed).ToString() %></td>
                                                    </tr>
                                                    <%}
                                                    %>
                                                    <%}
                                                        } %>

                                                    <%else if (buckets.BucketCategory.Equals("Points", StringComparison.InvariantCultureIgnoreCase))
                                                        {%>
                                                    <%if (buckets.PointEarned < 0)
                                                        {%>
                                                    <tr>
                                                        <td title="<%: buckets.BucketViewDisplayName + " Earned" %>" class="nv-link"><%: buckets.BucketViewDisplayName + " Earned" %></td>
                                                        <td style="color: red"><%: GetFormatedString(buckets.CurrencySymbol, buckets.PointEarned) %></td>
                                                    </tr>
                                                    <%}
                                                        else
                                                        {   %>

                                                    <tr>
                                                        <td title="<%: buckets.BucketViewDisplayName + " Earned" %>" class="nv-link"><%: buckets.BucketViewDisplayName + " Earned" %></td>
                                                        <td><%: (buckets.CurrencySymbol + buckets.PointEarned).ToString() %></td>
                                                    </tr>
                                                    <%  }
                                                    %>
                                                    <% } %>
                                                       <% }
                                                    %>


                                                    <%-- Seeded Bucket Universal Promo --%>
                                                    <%if (Regex.IsMatch(_totalTripDetails.PromoAdjusted, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                        {%>

                                                    <tr>
                                                        <td title="<%: UniPromoBucketViewName + " Adjusted" %>" class="nv-link"><%: UniPromoBucketViewName + " Adjusted" %></td>
                                                        <td style="color: red;"><%: _totalTripDetails.PromoAdjusted %></td>
                                                    </tr>

                                                    <% }
                                                        else
                                                        { %>

                                                    <tr>
                                                        <td title="<%: UniPromoBucketViewName + " Adjusted" %>" class="nv-link"><%: UniPromoBucketViewName + " Adjusted" %></td>
                                                        <td><%: _totalTripDetails.PromoAdjusted %></td>
                                                    </tr>
                                                    <%}
                                                    %>

                                                    <% if (Regex.IsMatch(_totalTripDetails.PromoBalanceUsed, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                        { %>

                                                    <tr>
                                                        <td title="<%: UniPromoBucketViewName + " Used" %>" class="nv-link"><%: UniPromoBucketViewName + " Used"%></td>
                                                        <td style="color: red;"><%: _totalTripDetails.PromoBalanceUsed %></td>
                                                    </tr>

                                                    <%}
                                                        else
                                                        { %>

                                                    <tr>
                                                        <td title="<%: UniPromoBucketViewName + " Used" %>" class="nv-link"><%: UniPromoBucketViewName + " Used"%></td>
                                                        <td><%: _totalTripDetails.PromoBalanceUsed %></td>
                                                    </tr>

                                                    <% }%>

                                                   <%--Seeded Bucket Tier Point --%>
                                                    <% if (Regex.IsMatch(_totalTripDetails.TierPoints, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                        { %>

                                                    <tr>
                                                        <td title="<%: TierPointBucketViewName + " Earned" %>" class="nv-link"><%: TierPointBucketViewName + " Earned" %></td>
                                                        <td style="color: red;"><%: _totalTripDetails.TierPoints %></td>
                                                    </tr>
                                                    <%}
                                                        else
                                                        { %>

                                                    <tr>
                                                        <td title="<%: TierPointBucketViewName + " Earned" %>" class="nv-link"><%: TierPointBucketViewName + " Earned" %></td>
                                                        <td><%: _totalTripDetails.TierPoints %></td>
                                                    </tr>

                                                    <% }
                                                     %>


                                                    <%ATI.Loyalty.WebApp.Entity.GroupPermissionInfo objGroupPermission = (ATI.Loyalty.WebApp.Entity.GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                                                        bool isDap, isDeceased, isVictim, isTempPlayer, isArchieved;
                                                        bool isProfitabilityInfoHidden = !objGroupPermission.VIEWPROFITABILITYTAB
                                                            || (Session["DAP"] != null && bool.TryParse(Session["DAP"].ToString(), out isDap) && isDap)
                                                            || (Session["Deceased"] != null && bool.TryParse(Session["Deceased"].ToString(), out isDeceased) && isDeceased)
                                                            || (Session["IsMergeVictim"] != null && bool.TryParse(Session["IsMergeVictim"].ToString(), out isVictim) && isVictim)
                                                            || (Session["TempPlayer"] != null && bool.TryParse(Session["TempPlayer"].ToString(), out isTempPlayer) && isTempPlayer)
                                                            || (Session["Archived"] != null && bool.TryParse(Session["Archived"].ToString(), out isArchieved) && isArchieved);

                                                        if (!isProfitabilityInfoHidden)
                                                        {
                                                            if (Regex.IsMatch(_totalTripDetails.Profitability, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                            {%>

                                                    <tr>
                                                        <td class="nv-link">Profitability</td>
                                                        <td style="color: red"><%: _totalTripDetails.ProfitabilityToolTip%> </td>
                                                    </tr>
                                                    <% }
                                                        else
                                                        {
                                                    %>

                                                    <tr>
                                                        <td class="nv-link">Profitability</td>
                                                        <td style="color: black"><%: _totalTripDetails.ProfitabilityToolTip%> </td>
                                                    </tr>
                                                    <%}
                                                        }%>
                                                    <% }%>
                                                    <% else
                                                        { %>
                                                    <tr>
                                                        <td class="nv-link">No Data found.</td>
                                                    </tr>
                                                    <%}  %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-8 col-md-8">
                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <div class="card card-info">
                                        <div class="card-header">
                                            <h3 class="card-title">Trip History</h3>
                                            <div class="card-tools">
                                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                    <i class="fas fa-expand"></i>
                                                </button>
                                            </div>
                                        </div>
                                        <div class="card-body balinfo scroll-y" style="height: 500px;">
                                            <% if (_singleTripDetails != null)
                                                {%>
                                            <%  int count = 0;
                                                foreach (var item in _singleTripDetails)
                                                { %>
                                            <%  count++;
                                                if (count == 1)
                                                {%>
                                            <div class="row form-group">
                                                <%
                                                    }
                                                %>

                                                <div class="col-4 col-md-4">
                                                    <div class="card shadow-lg scroll-y" style="height: 400px;">
                                                        <div class="card-header">
                                                            <h3 class="card-title">
                                                                <asp:LinkButton ID="lnkTrpNmbr" ClientIDMode="Static" OnClick="lnkTrpNmbr_Click" runat="server"></asp:LinkButton>
                                                                <input type="button" class="trp-link" id="btntrp<%: item.TripNumber%>" onclick="SetTrip(this, '<%: item.TripNumber%>','<%: item.PropertyID%>')" value="Trip Number: <%: item.TripNumber %>" />
                                                            </h3>
                                                        </div>
                                                        <!-- /.card-header -->
                                                        <div class="card-body">
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Property</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.Property %></span>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Start Date</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.StartDate %></span>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">End Date</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.EndDate %></span>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Days Played</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.DaysPlayed %></span>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Trip Status</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.TripStatus %></span>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Trip Type</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.TripType %></span>
                                                                </div>
                                                            </div>
                                                            <% if (Regex.IsMatch(item.TheoWin, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                                {%>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Theo Win</span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red">
                                                                    <span><%: item.TheoWin %></span>
                                                                </div>
                                                            </div>
                                                            <%}
                                                                else
                                                                {%>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Theo Win</span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: black">
                                                                    <span><%: item.TheoWin %></span>
                                                                </div>
                                                            </div>
                                                            <% } %>

                                                            <% if (Regex.IsMatch(item.ActualWin, ATI.Loyalty.Common.Shared.GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                                                {%>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Actual Win</span>
                                                                </div>

                                                                <div class="col-6 col-md-6" style="color: red">
                                                                    <span><%: item.ActualWin %></span>
                                                                </div>
                                                            </div>
                                                            <%}
                                                                else
                                                                {%>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Actual Win</span>
                                                                </div>

                                                                <div class="col-6 col-md-6" style="color: black">
                                                                    <span><%: item.ActualWin %></span>
                                                                </div>
                                                            </div>

                                                            <% } %>

                                                            <%-- bucket loop starts here --%>

                                                            <% foreach (var buckets in _lifeToTripBucketsHistory.Where(x => x.TripNumber == item.TripNumber).ToList())
                                                                {
                                                                    //Ignore Null Category Buckets
                                                                    if (string.IsNullOrEmpty(buckets.BucketCategory))
                                                                    {
                                                                        continue;
                                                                    }

                                                                    else if (buckets.BucketCategory.Equals("Comp", StringComparison.InvariantCultureIgnoreCase))
                                                                    {
                                                                        if (buckets.CompRedeemed != 0 )
                                                                        {
                                                            %>

                                                            <% if (buckets.CompRedeemed < 0)
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " Redeemed" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " Redeemed" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: GetFormatedString(buckets.CurrencySymbol, buckets.CompRedeemed) %></span>
                                                                </div>
                                                            </div>

                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " Redeemed" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " Redeemed" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: (buckets.CurrencySymbol + buckets.CompRedeemed).ToString() %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>
                                                            <%}
                                                                }%>

                                                            <%else if (buckets.BucketCategory.Equals("Points", StringComparison.InvariantCultureIgnoreCase))
                                                                {%>

                                                            <% if (buckets.PointEarned < 0)
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " Earned" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " Earned" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: GetFormatedString(buckets.CurrencySymbol, buckets.PointEarned) %></span>
                                                                </div>
                                                            </div>

                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " Earned" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " Earned" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: (buckets.CurrencySymbol + buckets.PointEarned).ToString() %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>

                                                            <% }%>

                                                            <%
                                                                if (!buckets.BucketCategory.Equals("Tier") && !buckets.BucketCategory.Equals("Promo"))
                                                                {
                                                                    if (buckets.BucketAwardsRedeemed != 0)
                                                                    {%>

                                                            <% if (buckets.BucketAwardsRedeemed < 0)
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " AwardRedeemed" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " AwardRedeemed" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: GetFormatedString(buckets.CurrencySymbol,buckets.BucketAwardsRedeemed) %></span>
                                                                </div>
                                                            </div>

                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " AwardRedeemed" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " AwardRedeemed" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: (buckets.CurrencySymbol + buckets.BucketAwardsRedeemed).ToString() %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>
                                                            <% }
                                                                if (buckets.PrizeRedeemed != 0)
                                                                {%>

                                                            <% if (buckets.PromoBalanceUsed < 0)
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " PrizeRedeemed" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " PrizeRedeemed" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: GetFormatedString(buckets.CurrencySymbol, buckets.PrizeRedeemed) %></span>
                                                                </div>
                                                            </div>

                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: buckets.BucketViewDisplayName + " PrizeRedeemed" %>" class="text-bold"><%: buckets.BucketViewDisplayName + " PrizeRedeemed" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: (buckets.CurrencySymbol + buckets.PrizeRedeemed).ToString() %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>
                                                            <% }
                                                                }
                                                            %>

                                                            <%}%>

                                                            <%-- bucket loop over --%>

                                                            <% if (item.IsOfferRedmdNegtve)
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Offers Redeemed</span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: item.OffersRedeemed %></span>
                                                                </div>
                                                            </div>
                                                            <%}
                                                                else
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Offers Redeemed</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.OffersRedeemed %></span>
                                                                </div>
                                                            </div>
                                                            <% }%>

                                                            <% if (item.IsPromoAdjustedNegtve)
                                                                { %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: UniPromoBucketViewName + " Adjusted" %>" class="text-bold"><%: UniPromoBucketViewName + " Adjusted" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: item.PromoAdjusted %></span>
                                                                </div>
                                                            </div>

                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: UniPromoBucketViewName + " Adjusted" %>" class="text-bold"><%: UniPromoBucketViewName + " Adjusted" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%:  item.PromoAdjusted %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>

                                                            <% if (item.IsPromoBlncdUsdNegtve)
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: UniPromoBucketViewName + " Used" %>" class="text-bold"><%: UniPromoBucketViewName + " Used" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%:  item.PromoBalanceUsed%></span>
                                                                </div>
                                                            </div>
                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: UniPromoBucketViewName + " Used" %>" class="text-bold"><%: UniPromoBucketViewName + " Used" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%:  item.PromoBalanceUsed %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>

                                                            <% if (item.IsTierPntErnNegtve)
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: TierPointBucketViewName + " Earned" %>" class="text-bold"><%: TierPointBucketViewName + " Earned" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: item.TierPointEarn %></span>
                                                                </div>
                                                            </div>
                                                            <%}
                                                                else
                                                                { %>

                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span title="<%: TierPointBucketViewName + " Earned" %>" class="text-bold"><%: TierPointBucketViewName + " Earned" %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.TierPointEarn %></span>
                                                                </div>
                                                            </div>

                                                            <% }%>
                                                        </div>
                                                    </div>
                                                </div>

                                                <% if (count == 3) //3 trips in row
                                                    {
                                                        count = 0; %>
                                            </div>
                                            <% }%> <% }%>
                                            <%} %>
                                            <% else
                                                {%>
                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <span class="text-bold">No Data found.</span>
                                                </div>
                                            </div>
                                            <%} %>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <asp:UpdateProgress ID="updateProgress" runat="server">
                        <ProgressTemplate>
                            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                            </div>
                        </ProgressTemplate>
                    </asp:UpdateProgress>

                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>

    <div id="plyrTripHstry" class="card-body" runat="server" visible="false">
        <asp:Panel ID="pnlTripGridDisplay" runat="server">
            <div id="dvTripGridDisplay">
                <div class="dbTripsEntireBox" id="divGraph2" runat="server">
                    <ucUserSeletedGraph:ucTripHisotryUserSelectGraph ID="ucUserSeletedGraph" runat="server" />
                </div>
                <div id="divGraph1" runat="server" class="row">

                    <div class="col-12 col-sm-12">
                        <div class="card card-widget">
                            <div class="card-header">
                                <h3 class="card-title">PLAYER TRIP HISTORY - Lifetime Trips for Slot Ratings at &nbsp;<asp:Label ID="lblDefaultProperty" runat="server"></asp:Label></h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="card-body">
                               <div class="row" style="min-height: 327px;">

                                    <div class="col-3 col-md-3 border-right">
                                        <asp:UpdatePanel ID="updCharCriteria" runat="server">
                                            <ContentTemplate>
                                                <div class="form-group">
                                                    Choose a Pre-Set View
                                                <asp:DropDownList ID="ddlPreSetView" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable"
                                                    OnSelectedIndexChanged="ddlPreSetView_SelectedIndexChanged1">
                                                </asp:DropDownList>
                                                </div>
                                                <div class="form-group">
                                                    Buckets
                                              <asp:DropDownList ID="ddlChartBuckets" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlPreSetView_SelectedIndexChanged1">
                                              </asp:DropDownList>
                                                </div>
                                                <div class="form-group">
                                                    <%--<label style="font-weight: bold;">Create a custom View</label>--%>
                                                    <div class="row">
                                                        <div class="col col-md" id="dvCustomStrtDateChart" runat="server" visible="false">
                                                            From
                                                    <div class="input-group date datePicker" id="fromDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtfrom" placeholder="From" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#fromDate" onchange="DisplayRefresh"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#fromDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                        </div>
                                                        <div class="col col-md" id="dvCustomEndDateChart" runat="server" visible="false">
                                                            To      
                                                      <div class="input-group date datePicker" id="toDate" data-target-input="nearest">
                                                          <asp:TextBox ID="txtTo" placeholder="To" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#toDate" onchange="DisplayRefresh"></asp:TextBox>
                                                          <div class="input-group-append" data-target="#toDate" data-toggle="datetimepicker">
                                                              <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                          </div>
                                                      </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="form-group float-right">
                                                    <asp:Button CssClass="btn btn-sm btn-info" ID="btnLineGraph" runat="server" OnClientClick="return ValidateInputs();"
                                                        BorderStyle="None" OnClick="btnLineGraph_Click" Text="Refresh Chart" />
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>


                                    <div class="col-9 col-md-9 displayNone">
                                        <asp:UpdatePanel runat="server" ID="upd3">
                                            <ContentTemplate>

                                                <div id="dvMsg" style="position: absolute; width: 569px; height: 250px; background-color: white; display: none;">
                                                    <table>
                                                        <tr>
                                                            <td align="center" valign="middle" style="height: 250px; width: 570px;">
                                                                <h4>No Activity</h4>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>

                                                <div class="row" style="max-width:1100px; overflow:auto;height:325px">
                                                    <%--<div class="col-8 col-md-8">--%>
                                                        <igch:UltraChart ID="UltraChart1" runat="server" ChartType="LineChart" Version="10.3"
                                                            CandleChart-HighLowVisible="True" Height="300px" Width="806px">
                                                            <Legend Visible="True" BorderThickness="0">
                                                                <Margins Left="50" Bottom="0" Right="0" Top="0" />
                                                            </Legend>
                                                            <ColorModel AlphaLevel="150">
                                                            </ColorModel>
                                                            <LineChart StartStyle="Square">
                                                                <LineAppearances>
                                                                    <igchartprop:LineAppearance>
                                                                        <LineStyle MidPointAnchors="True" />
                                                                        <IconAppearance>
                                                                            <PE ElementType="None" />
                                                                        </IconAppearance>
                                                                    </igchartprop:LineAppearance>
                                                                </LineAppearances>
                                                            </LineChart>
                                                            <Axis>
                                                                <PE ElementType="None" Fill="Cornsilk" StrokeOpacity="225" />
                                                                <X LineThickness="1" TickmarkInterval="0" Visible="True" Extent="20">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels Font="Verdana, 7pt" HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;"
                                                                        Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels Font="Verdana, 7pt" HorizontalAlign="Center" Orientation="Horizontal"
                                                                            VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </X>
                                                                <Y Extent="10" LineThickness="1" TickmarkInterval="20" TickmarkStyle="Smart" Visible="True">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels Font="Verdana, 7pt" HorizontalAlign="Far" ItemFormatString="&lt;DATA_VALUE:00.##&gt;"
                                                                        Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Center" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Y>
                                                                <Y2 TickmarkInterval="0" Visible="False">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="&lt;DATA_VALUE:00.##&gt;" Orientation="Horizontal"
                                                                        VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Near" Orientation="VerticalLeftFacing" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Y2>
                                                                <X2 TickmarkInterval="0" Visible="False">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="&lt;ITEM_LABEL&gt;" Orientation="VerticalLeftFacing"
                                                                        VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Near" Orientation="Horizontal" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </X2>
                                                                <Z TickmarkInterval="0" Visible="True">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Z>
                                                                <Z2 TickmarkInterval="0" Visible="True">
                                                                    <MajorGridLines AlphaLevel="255" Color="Gainsboro" DrawStyle="Dot" Thickness="1"
                                                                        Visible="True" />
                                                                    <MinorGridLines AlphaLevel="255" Color="LightGray" DrawStyle="Dot" Thickness="1"
                                                                        Visible="False" />
                                                                    <Labels HorizontalAlign="Near" ItemFormatString="" Orientation="Horizontal" VerticalAlign="Center">
                                                                        <SeriesLabels HorizontalAlign="Center" Orientation="Horizontal" VerticalAlign="Center">
                                                                        </SeriesLabels>
                                                                    </Labels>
                                                                </Z2>
                                                            </Axis>
                                                            <TitleBottom ClipText="False" HorizontalAlign="Far" Location="Bottom">
                                                            </TitleBottom>
                                                            <Border Color="206, 207, 206" />
                                                            <Tooltips EnableFadingEffect="True" />
                                                        </igch:UltraChart>
                                                    <%--</div>--%>
                                                    <%--<div class="col col-md">--%>
                                                        <asp:CheckBoxList ID="chkBoxListParameters" runat="server" AutoPostBack="True" OnSelectedIndexChanged="chkBoxListParameters_SelectedIndexChanged"
                                                            RepeatColumns="1" RepeatDirection="Horizontal" CellPadding="1" CellSpacing="5" />
                                                    <%--</div>--%>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>


                                </div>
                            </div>

                        </div>
                    </div>

                </div>
            </div>
        </asp:Panel>
    </div>

    <%--Rating type Modal Pop up--%>

    <div id="divRatingPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Total no. of ratings :
                        <asp:Label ID="lblRatingsCnt" Style="font-weight: bolder;" runat="server">
                        </asp:Label>
                    </h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlRtngType" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body scroll-y" style="max-height: 500px;">
                            <div class="row">
                                <div class="col-12 col-md-12">
                                    <asp:GridView ID="grdVwRatingType" runat="server" AutoGenerateColumns="false" Width="100%" GridLines="None" CssClass="table text-nowrap">
                                        <Columns>
                                            <asp:BoundField ItemStyle-Width="50%" DataField="Name" HeaderText="Name" />
                                            <asp:BoundField ItemStyle-Width="50%" DataField="Value" HeaderText="Value" />
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="row form-group">
                                                <div class="col col-md text-bold text-center">
                                                    <span>No Rating found for player.</span>
                                                </div>
                                            </div>
                                        </EmptyDataTemplate>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnPrevious" runat="server" CssClass="btn btn-sm btn-primary" OnClick="btnPrevious_Click" Text="Previous Rating"></asp:Button>
                                    <asp:Button ID="btnNext" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnNext_Click" Text="Next Rating"></asp:Button>
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <uc1:ucMessage ID="ucAlert" runat="server" />

    <asp:HiddenField ID="hidTripNumber" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTrip" runat="server" />
    <asp:HiddenField ID="hidPropertyID" runat="server" Value="0" />
    <asp:HiddenField ID="hidRatingIndex" runat="server" />

    <script type="text/javascript">

        function RenderMultiSelectDropDown() {

            $('#<%=ddlBuckets.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
                nonSelectedText: '----Select Buckets----',
                nSelectedText: 'selected',
                allSelectedText: 'All selected',
                selectAllText: 'Select all'
            });
        }

        $(document).ready(function () {
            RenderMultiSelectDropDown();
            $("#<%=ddlBuckets.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDown();
            });
        });


    </script>

</asp:Content>
