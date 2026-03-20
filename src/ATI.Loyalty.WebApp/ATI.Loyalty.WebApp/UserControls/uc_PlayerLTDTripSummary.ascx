<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_PlayerLTDTripSummary.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_PlayerLTDTripSummary" %>

<%@ Import Namespace="ATI.Loyalty.Common.Shared" %>
<%@ Import Namespace="ATI.Loyalty.WebApp.Entity" %>


<script type="text/javascript">

    $(document).ready(function () {
        RenderMultiSelectDropDownRating();
        RenderMultiSelectDropDownProperty();
        SetMultiselectDropdown();

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownRating();
            RenderMultiSelectDropDownProperty();
            DdldbTripsDateRange_OnChange();
            SetMultiselectDropdown();
        });

        $('#dvFromDate').show();
        $('#dvToDate').show();
        var selectedText = $("#ddldbTripsDateRange option:selected").text();
        if (selectedText != 'Custom') {
            $('#dvFromDate').hide();
            $('#dvToDate').hide();
        }
    });

    function RenderMultiSelectDropDownRating() {
        $('#<%=ddlTripRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            nonSelectedText: '<%=Localize("SELECT_RATING_TYPE")%>',
            nSelectedText: 'selected',
            allSelectedText: '<%=Localize("ALL_RATING_TYPES")%>',
            selectAllText: '<%=Localize("SELECT_ALL")%>'
        });
    }

    function RenderMultiSelectDropDownProperty() {
        $('#<%=ddlProperty.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            nonSelectedText: '<%=Localize("SELECT_PROPERTY")%>',
            nSelectedText: 'selected',
            allSelectedText: '<%=Localize("ALL_PROPERTIES")%>',
            selectAllText: '<%=Localize("SELECT_ALL")%>'
        });
    }

    function SetTrip(sender, tripNumber) {
        $('#hidTripNumber').val(tripNumber);
        $('#' + sender.id).siblings()[0].click();
    }

    function ShowWaitAnimation() {
        document.getElementById("pageSpinner").style.display = "block";

        var selectedText = $("#ddldbTripsDateRange option:selected").text();

        if (selectedText != 'Custom') {
            $('#dvFromDate').hide();
            $('#dvToDate').hide();
        }
    }

    function DdldbTripsDateRange_OnChange() {
        $('#dvTripPeriod').hide();
        $('#dvFromDate').hide();
        $('#dvToDate').hide();

        var selectedText = $("#ddldbTripsDateRange option:selected").text();

        if (selectedText != null || selectedText != '') {
            switch (selectedText) {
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

        $("#txtTripPeriodValue").attr("maxlength", "3");

        if (selectedText == "Last Days") {
            $("#txtTripPeriodValue").attr("maxlength", "4");
            $("#txtTripPeriodValue").attr("placeholder", "Range 1-2600");
        }
        else if (selectedText == "Last Month") {
            $("#txtTripPeriodValue").attr("maxlength", "2");
            $("#txtTripPeriodValue").attr("placeholder", "Range 1-84");
        }
        else if (selectedText == "Last Trip") {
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

<style type="text/css">
    .txtTripPeriodValue {
        padding: 0.25rem 0.25rem !important;
    }

    .table td, .table th {
        padding-left: 0.1rem !important;
        padding-right: 0.1rem !important;
    }

    .card-tools-color {
        color: #fff !important;
    }

    .card-header .card-tools {
        margin-top: 0.2rem !important;
    }
</style>

<asp:HiddenField ID="hidTripNumber" runat="server" Value="0" />

<asp:UpdatePanel ID="updTripSummary" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="row">
            <div class="col-12 col-sm-12">
                <div class="card card-widget mb-0" style="box-shadow: none !important;">
                    <div class="card-body">
                        <div class="row displayNone">
                            <div id="dvProgressBar" class="col col-md text-center" style="visibility: hidden; margin-top: 18px;">
                                <span style="color: black;"><%= Localize("MSG_LOADING") %></span>
                            </div>
                        </div>

                        <div id="divdbTripDropDown" class="row">
                            <div class="col-2 col-md-2">
                                <span><%=Localize("DATE_RANGE") %></span>
                                <asp:DropDownList ID="ddldbTripsDateRange" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm" onchange="DdldbTripsDateRange_OnChange()">
                                </asp:DropDownList>
                            </div>

                            <div class="col-1 col-md-1" id="dvTripPeriod" runat="server">
                                <span><%= Localize("VALUE") %> </span>
                                <asp:TextBox ID="txtTripPeriodValue" runat="server" CssClass="numeric form-control form-control-sm txtTripPeriodValue" MaxLength="4" />
                            </div>

                            <div class="col col-md" id="dvFromDate" runat="server">
                                <span><%= Localize("From_Date")%></span>
                                <div class="input-group date datePicker" id="FrmDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" onpaste="return false;" MaxLength="10" AutoPostBack="false" data-target="#FrmDate" />
                                    <div class="input-group-append" data-target="#FrmDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col col-md" id="dvToDate" runat="server">
                                <span><%= Localize("To_Date")%></span>
                                <div class="input-group date datePicker" id="ToDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" onpaste="return false;" MaxLength="10" AutoPostBack="false" data-target="#ToDate" />
                                    <div class="input-group-append" data-target="#ToDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>



                            <div class="col-2 col-md-2">
                                <span><%= Localize("RATING_TYPE") %></span>
                                <asp:ListBox ID="ddlTripRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col-2 col-md-2">
                                <span><%= Localize("PROPERTY") %></span>
                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col col-md col col-md mt-3 pt-1">
                                <asp:Button ID="btnTripHistorySearch" runat="server" Text="<%$Resources:SEARCH %>" CssClass="btn btn-sm btn-info" OnClick="BtnTripHistorySearch_Click" OnClientClick="ShowWaitAnimation();"></asp:Button>
                            </div>
                        </div>

                        <div id="dvMessage" runat="server">
                            <div class="col col-md text-center text-info mt-2" id="pageSpinner" style="display: none">
                                <span class="spinner-border spinner-border-sm" style="width: 2rem; height: 2rem;"></span>
                            </div>
                            <div class="col col-md text-center mb-3 mt-3">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-3 col-md-3">
                <div class="card card-info">
                    <div class="card-header">
                        <h3 class="card-title"><%= Localize("TRIP_HISTORY_DETAILS") %></h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool card-tools-color" data-card-widget="maximize">
                                <i class="fas fa-expand"></i>
                            </button>
                        </div>
                    </div>
                    <div class="card-body bal-body" style="height: 530px; overflow-y: scroll;">
                        <div class="row">
                            <div class="col col-md">
                                <% if (_totalTripDetails != null)
                                    { %>
                                <table class="table table-head-fixed text-nowrap" id="tbl-buckets">
                                    <tbody class="tr-height">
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
                                        <tr class="displayNone">
                                            <td class="nv-link">Days Played</td>
                                            <td><%: _totalTripDetails.DaysPlayed %></td>
                                        </tr>
                                        <% if (Regex.IsMatch(_totalTripDetails.TheoWin, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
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
                                            if (Regex.IsMatch(_totalTripDetails.ActualWin, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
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
                                                if (string.IsNullOrEmpty(buckets.BucketCategory)) { continue; }
                                        %>

                                        <%else if (buckets.BucketCategory.Equals("Comp", StringComparison.InvariantCultureIgnoreCase))
                                            {
                                                if (buckets.CompRedeemed != 0 || buckets.BucketAwardsRedeemed != 0 || buckets.PrizeRedeemed != 0)
                                                {
                                                    if (buckets.CompRedeemed < 0)
                                                    {%>
                                        <tr>
                                            <td title="<%: buckets.BucketViewDisplayName + " Redeemed" %>" class="nv-link"><%: GetBucketViewDisplayName(buckets.BucketViewDisplayName, "Redeemed")%> </td>
                                            <td style="color: red"><%: GetFormatedString(buckets.CurrencySymbol, buckets.CompRedeemed) %></td>
                                        </tr>
                                        <%}
                                            else
                                            {%>
                                        <tr>
                                            <td title="<%: buckets.BucketViewDisplayName + " Redeemed" %>" class="nv-link"><%: GetBucketViewDisplayName(buckets.BucketViewDisplayName, "Redeemed")%> </td>
                                            <td><%: (buckets.CurrencySymbol + buckets.CompRedeemed).ToString() %></td>
                                        </tr>
                                        <%}
                                        %>
                                        <%}
                                            } %>

                                        <%else if (buckets.BucketCategory.Equals("Points", StringComparison.InvariantCultureIgnoreCase))
                                            {%>
                                        <% if (buckets.PointEarned != 0)
                                            { %>

                                        <%if (buckets.PointEarned < 0)
                                            {%>
                                        <tr>
                                            <td title="<%: buckets.BucketViewDisplayName + " Earned" %>" class="nv-link"><%: GetBucketViewDisplayName(buckets.BucketViewDisplayName, "Earned")%> </td>
                                            <td style="color: red"><%: GetFormatedString(buckets.CurrencySymbol, buckets.PointEarned) %></td>
                                        </tr>
                                        <%}
                                            else
                                            {   %>
                                        <tr>
                                            <td title="<%: buckets.BucketViewDisplayName + " Earned" %>" class="nv-link"><%: GetBucketViewDisplayName(buckets.BucketViewDisplayName, "Earned")%></td>
                                            <td><%: (buckets.CurrencySymbol + buckets.PointEarned).ToString() %></td>
                                        </tr>
                                        <%  }
                                        %>
                                        <% } %>
                                        <%} %>

                                        <% }
                                        %>

                                        <%-- Seeded Bucket Universal Promo --%>
                                        <%if (Regex.IsMatch(_totalTripDetails.PromoAdjusted, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                            {%>

                                        <tr>
                                            <td title="<%: UniPromoBucketViewName + " Adjusted" %>" class="nv-link"><%: GetBucketViewDisplayName(UniPromoBucketViewName, "Adjusted")%> </td>
                                            <td style="color: red;"><%: _totalTripDetails.PromoAdjusted %></td>
                                        </tr>

                                        <% }
                                            else
                                            { %>

                                        <tr>
                                            <td title="<%: UniPromoBucketViewName + " Adjusted" %>" class="nv-link"><%: GetBucketViewDisplayName(UniPromoBucketViewName, "Adjusted")%></td>
                                            <td><%: _totalTripDetails.PromoAdjusted %></td>
                                        </tr>
                                        <%}
                                        %>

                                        <% if (Regex.IsMatch(_totalTripDetails.PromoBalanceUsed, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                            { %>

                                        <tr>
                                            <td title="<%: UniPromoBucketViewName + " Used" %>" class="nv-link"><%: GetBucketViewDisplayName(UniPromoBucketViewName, "Used")%></td>
                                            <td style="color: red;"><%: _totalTripDetails.PromoBalanceUsed %></td>
                                        </tr>

                                        <%}
                                            else
                                            { %>

                                        <tr>
                                            <td title="<%: UniPromoBucketViewName + " Used" %>" class="nv-link"><%: GetBucketViewDisplayName(UniPromoBucketViewName, "Used")%> </td>
                                            <td><%: _totalTripDetails.PromoBalanceUsed %></td>
                                        </tr>

                                        <% }%>

                                        <%--Seeded Bucket Tier Point --%>
                                        <% if (Regex.IsMatch(_totalTripDetails.TierPoints, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
                                            { %>

                                        <tr>
                                            <td title="<%: TierPointBucketViewName + " Earned" %>" class="nv-link"><%: GetBucketViewDisplayName(TierPointBucketViewName, "Earned")%></td>
                                            <td style="color: red;"><%: _totalTripDetails.TierPoints %></td>
                                        </tr>
                                        <%}
                                            else
                                            { %>

                                        <tr>
                                            <td title="<%: TierPointBucketViewName + " Earned" %>" class="nv-link"><%: GetBucketViewDisplayName(TierPointBucketViewName, "Earned")%></td>
                                            <td><%: _totalTripDetails.TierPoints %></td>
                                        </tr>

                                        <% }
                                        %>

                                        <%GroupPermissionInfo objGroupPermission = (GroupPermissionInfo)Session["GROUPPERMISSIONS"];
                                            bool isDap, isDeceased, isVictim, isTempPlayer, isArchieved;
                                            bool isProfitabilityInfoHidden = !objGroupPermission.VIEWPROFITABILITYTAB
                                                || (Session["DAP"] != null && bool.TryParse(Session["DAP"].ToString(), out isDap) && isDap)
                                                || (Session["Deceased"] != null && bool.TryParse(Session["Deceased"].ToString(), out isDeceased) && isDeceased)
                                                || (Session["IsMergeVictim"] != null && bool.TryParse(Session["IsMergeVictim"].ToString(), out isVictim) && isVictim)
                                                || (Session["TempPlayer"] != null && bool.TryParse(Session["TempPlayer"].ToString(), out isTempPlayer) && isTempPlayer)
                                                || (Session["Archived"] != null && bool.TryParse(Session["Archived"].ToString(), out isArchieved) && isArchieved);

                                            if (!isProfitabilityInfoHidden)
                                            {
                                                if (Regex.IsMatch(_totalTripDetails.Profitability, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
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
                                    </tbody>
                                </table>
                                <%}
                                    else
                                    {  %>
                                <div id="divNoTripDataHistory" runat="server" visible="true" class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <span class="error"><%= Localize("NO_TRIP_DATA") %></span>
                                    </div>
                                </div>
                                <%} %>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-9 col-md-9">
                <div class="row">
                    <div class="col-12 col-md-12">
                        <div class="card card-info">
                            <div class="card-header">
                                <h3 class="card-title"><%= Localize("TRIP_HISTORY") %> </h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool card-tools-color" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="card-body balinfo" style="min-height: 530px;">
                                <% if (_filteredTripHistory != null)
                                    {%>
                                <%  int count = 0;
                                    foreach (var item in _filteredTripHistory)
                                    { %>
                                <%  count++;
                                    if (count == 1)
                                    {%>
                                <div class="row">
                                    <%
                                        }
                                    %>

                                    <div class="col-3 col-md-3">
                                        <div class="card shadow-lg scroll-y" style="height: 500px;">
                                            <div class="card-header">
                                                <h3 class="card-title">
                                                    <asp:LinkButton ID="lnkTrpNmbr" ClientIDMode="Static" OnClick="LnkTrpNmbr_Click" runat="server"></asp:LinkButton>
                                                    <input type="button" class="trp-link" id="btntrp<%: item.TripNumber%>" onclick="SetTrip(this, '<%: item.TripNumber%>')" value="Trip Number: <%: item.TripNumber %>" />
                                                </h3>
                                            </div>
                                            <!-- /.card-header -->
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="col-6 col-md-6">
                                                        <span class="text-bold">Property</span>
                                                    </div>
                                                    <div class="col-6 col-md-6" title="<%: item.Property %>">
                                                        <span><%: item.PropertyCode %></span>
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

                                                <div class="row displayNone">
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
                                                <% if (Regex.IsMatch(item.TheoWin, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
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

                                                <% if (Regex.IsMatch(item.ActualWin, GlobalConstants.INSIDE_PARENTHESIS_REGEX))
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

                                                <%
                                                    if (_lifeToTripBucketsHistory != null && _lifeToTripBucketsHistory.Count > 0)
                                                    {
                                                        foreach (var buckets in _lifeToTripBucketsHistory.Where(x => x.TripNumber == item.TripNumber).ToList())
                                                        {
                                                            //Ignore Null Category Buckets
                                                            if (string.IsNullOrEmpty(buckets.BucketCategory))
                                                            {
                                                                continue;
                                                            }

                                                            else if (buckets.BucketCategory.Equals("Comp", StringComparison.InvariantCultureIgnoreCase))
                                                            {
                                                                if (buckets.CompRedeemed != 0)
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

                                                <% if (buckets.PointEarned != 0)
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

                                                <%} %>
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
                                                        <span><%: GetFormatedString(buckets.CurrencySymbol, buckets.BucketAwardsRedeemed) %></span>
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

                                                <%}

                                                    }%>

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

                                    <% if (count == 4)
                                        {
                                            count = 0;
                                            break;
                                    %>
                                </div>
                                <% }%> <% }%>
                                <%} %>
                                <% else
                                    {%>
                                <div id="divNoTripData" runat="server" visible="true" class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <span class="error"><%= Localize("NO_TRIP_DATA") %></span>
                                    </div>
                                </div>
                                <%} %>
                            </div>
                            <div class="card-footer text-right" id="dvPaging" runat="server" visible="true">
                                <div class="btn-group btn-group-toggle" data-toggle="buttons">
                                    <label id="lblFrstTrp" runat="server" class="btn paging-active paging-btn">
                                        <asp:LinkButton ID="btnFirstTrp" runat="server" AutoPostBack="true" OnClick="btnFirstTrp_Click" Text="<%$Resources:FIRST %>"></asp:LinkButton>
                                    </label>
                                    <label id="lblNxtTrp" runat="server" class="btn paging-bg">
                                        <asp:DropDownList runat="server" ID="ddlPaging" Style="width: 120px!important" OnSelectedIndexChanged="ddlPaging_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>
                                    </label>
                                    <label id="lblLstTrp" runat="server" class="btn paging-bg paging-btn">
                                        <asp:LinkButton ID="btnLstTrp" runat="server" AutoPostBack="true" OnClick="btnLstTrp_Click" Text="<%$Resources:LAST %>"></asp:LinkButton>
                                    </label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </ContentTemplate>
</asp:UpdatePanel>
