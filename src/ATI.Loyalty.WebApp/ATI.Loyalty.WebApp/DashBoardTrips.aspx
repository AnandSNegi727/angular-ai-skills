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
<%@ Register Src="~/UserControls/uc_PlayerChart.ascx" TagName="ucPlayerChart" TagPrefix="ucPlayerChart" %>
<%@ Register Src="~/UserControls/uc_PlayerLTDTripSummary.ascx" TagName="ucPlayerLTDTripSummary" TagPrefix="ucPlayerLTDTripSummary" %>

<asp:Content ID="DashboardTrips" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/dashboard-trips.css" rel="stylesheet" />
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        .multiselect-container {
            width: 100% !important;
        }
    </style>


</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">

    <script type="text/javascript">    

        function SetMultiselectDropdown() {
            $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        $(document).ready(function () {

            RenderMultiSelectDropDownProperty();
            $("#<%=ddlPropertyGroup.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownProperty();
                SetMultiselectDropdown();
            });

            RenderMultiSelectDropDownRating();
            $("#<%=ddlPropertyGroup.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownRating();
                SetMultiselectDropdown();
            });
            SetMultiselectDropdown();
        });

        function RenderMultiSelectDropDownProperty() {

            $('#<%=ddlPropertyGroup.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left custom-select',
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

        function RenderMultiSelectDropDownRating() {

            $('#<%=ddlRatingType.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left custom-select',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
                nonSelectedText: '----Select RatingType----',
                nSelectedText: 'selected',
                allSelectedText: 'All Rating Types',
                selectAllText: 'Select all'
            });
        }

    </script>

    <div class="card">
       <div class="card-header" style="padding: 0!important;">
            <ul class="card-title nav nav-pills ml-auto p-2" style="padding-bottom: 0px !important;">
                <li class="nav-item">
                    <asp:LinkButton ID="btnPlyrTrpHstry" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs active" Text="<%$Resources:LINK_PLAYER_TRIP_HISTORY %>" />
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="btnPlayerRatings" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="<%$Resources:LINK_PLAYER_RATING %>" />
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="btnTripSummary" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="<%$Resources:LINK_PLAYER_TRIP_SUMMARY %>" />
                </li>
                  <li class="nav-item">
                    <asp:LinkButton ID="btnActivityCharts" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="<%$Resources:LINK_ACTIVITY_CHART %>" />
                </li>
            </ul>
        </div>

        <div id="dvTripPlayerRatings" runat="server" class="card-body" style="min-height: 680px;">
            <asp:UpdatePanel runat="server" ID="UpdPnlTripPlayerRatings">
                <ContentTemplate>
                    <div class="row form-group mt-3">
                        <div class="col col-md">
                            <span><%= Localize("LBL_TRIP_NUMBER")%> </span>
                            <asp:TextBox ID="txtTripNumber" runat="server" MaxLength="5" CssClass="numeric form-control form-control-sm"></asp:TextBox>
                        </div>

                        <div class="col col-md">
                           <span><%= Localize("LBL_RATING_ID")%></span>
                           <asp:TextBox ID="txtRatingId" runat="server" MaxLength="15" AutoPostBack="true" OnTextChanged="txtRatingId_TextChanged" CssClass="numeric form-control form-control-sm"></asp:TextBox>
                        </div>

                        <div class="col col-md">
                            <span><%= Localize("FromDate")%></span>
                            <div class="input-group date datePicker" id="FrmDate" data-target-input="nearest">
                                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" onpaste="return false;" MaxLength="10" AutoPostBack="false" data-target="#FrmDate" />
                                <div class="input-group-append" data-target="#FrmDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>
                        <div class="col col-md">
                            <span><%= Localize("Todate")%></span>
                            <div class="input-group date datePicker" id="ToDate" data-target-input="nearest">
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" onpaste="return false;" MaxLength="10" AutoPostBack="false" data-target="#ToDate" />
                                <div class="input-group-append" data-target="#ToDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="col col-md">
                            <asp:Label ID="lblProperty" runat="server" Text='<%$Resources:Property%>'></asp:Label>
                            <asp:ListBox ID="ddlPropertyGroup" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle  custom-select form-control-sm-width" Width="0%" />
                        </div>

                        <div class="col col-md">
                            <asp:Label ID="lblRatingType" runat="server" Text='<%$Resources:RATING_TYPE%>'></asp:Label>
                            <asp:ListBox ID="ddlRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                        </div>

                        <div class="col-1 col-md-1 mt-3 pt-1">
                            <asp:LinkButton runat="server" ID="lnkSearch" Text='<%$Resources:Search%>' CssClass="btn btn-sm btn-info" OnClick="lnkSearch_Click"></asp:LinkButton>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-3 col-md-3">
                            <div class="card card-info">
                                <div class="card-header">
                                    <h3 class="card-title"><%= Localize("TripDetails")%></h3>
                                    <div class="card-tools displayNone">
                                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                            <i class="fas fa-expand"></i>
                                        </button>
                                    </div>
                                </div>

                                <div class="card-body bal-body scroll-y" style="height: 556px; overflow-x: hidden;">
                                    <div class="row">
                                        <div class="col col-md">
                                            <table class="table table-head-fixed text-nowrap" id="tbl-buckets">
                                                <tbody class="tr-height">
                                                    <% if (_tripCardDetails != null)
                                                        {%>
                                                      <tr>
                                                        <td class="nv-link"><%= Localize("TotalTrips")%></td>
                                                        <td><%: _tripCardDetails.FirstOrDefault().TotalNoOfTrips %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link"><%= Localize("TotalProperties")%></td>
                                                        <td><%: _tripCardDetails.FirstOrDefault().TotalNoOfProperties %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link"><%= Localize("StartDate")%></td>
                                                        <td><%: _tripCardDetails.FirstOrDefault().TripStartDate.ToShortDateString() %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link"><%= Localize("EndDate")%></td>
                                                        <td><%: _tripCardDetails.FirstOrDefault().TripEndDate.ToShortDateString() %></td>
                                                    </tr>
                                                    <%  foreach (var dataPoints in _tripCardDetails)
                                                        { %>
                                                    <tr>
                                                        <td class="nv-link"><%: dataPoints.Name %></td>
                                                        <%
                                                            if (dataPoints.Value.StartsWith("(") && dataPoints.Value.EndsWith(")"))
                                                            { %>
                                                        <td style="color: red;"><%: dataPoints.Value %></td>
                                                        <% }
                                                            else
                                                            { %>
                                                        <td><%: dataPoints.Value %></td>
                                                        <% }%>
                                                    </tr>
                                                    <%  } %>
                                                    <%}
                                                        else
                                                        { %>
                                                    <tr>
                                                        <td style="color: red;"><%= Localize("ErrorMsg")%></td>
                                                    </tr>
                                                    <%}   %>
                                                </tbody>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <div class="col-9 col-md-9">
                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <div class="card card-info">
                                        <div class="card-header">
                                            <h3 class="card-title"><%: _allRatingData!=null? _allRatingData.Count : 0 %> Trip Ratings</h3>
                                            <div class="card-tools displayNone">
                                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                    <i class="fas fa-expand"></i>
                                                </button>
                                            </div>
                                        </div>
                                        <div class="card-body balinfo">
                                            <% if (_filterRatingData != null)
                                                {%>
                                            <%  int count = 0;
                                                foreach (var ratingList in _filterRatingData)
                                                { %>
                                            <%  count++;
                                                if (count == 1)
                                                {%>
                                            <div class="row">
                                                <%}%>
                                                <div class="col-3 col-md-3">
                                                    <div class="card shadow-lg scroll-y" style="height: 450px; overflow-x: hidden;">
                                                        <!-- /.card-header -->
                                                        <div class="card-body">
                                                            <%
                                                                foreach (var ratingItems in ratingList.Value)
                                                                {
                                                            %>
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold"><%: ratingItems.Key %></span>
                                                                </div>
                                                                <% 
                                                                    string _checkVal = ratingItems.Value;
                                                                    if (_checkVal.StartsWith("(") && _checkVal.EndsWith(")"))
                                                                    {%>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: ratingItems.Value %></span>
                                                                </div>

                                                                <% }
                                                                    else
                                                                    { %>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: ratingItems.Value %></span>
                                                                </div>
                                                                <% } %>
                                                            </div>
                                                            <% }
                                                            %>
                                                        </div>
                                                    </div>
                                                </div>

                                                <% if (count == 4) //4 trips in row
                                                    {
                                                        count = 0;
                                                        break;%>
                                            </div>
                                            <% }%> <% }%>
                                            <%} %>
                                            <% else
                                                {%>
                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <span style="color: red;"><%= Localize("ErrMsg")%></span>
                                                </div>
                                            </div>
                                            <%} %>
                                        </div>
                                        <div class="card-footer text-right">
                                            <div id="dvPaging" runat="server" visible="false" class="btn-group btn-group-toggle" data-toggle="buttons">
                                                <label id="lblFrstTrp" runat="server" class="btn paging-active paging-btn">
                                                    <asp:LinkButton ID="btnFirstTrp" runat="server" AutoPostBack="true" OnClick="btnFirstTrp_Click">First</asp:LinkButton>
                                                </label>
                                                <label id="lblNxtTrp" runat="server" class="btn paging-bg">
                                                    <asp:DropDownList runat="server" ID="ddlPaging" Style="width: 120px!important" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlPaging_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </label>
                                                <label id="lblLstTrp" runat="server" class="btn paging-bg paging-btn">
                                                    <asp:LinkButton ID="btnLstTrp" runat="server" AutoPostBack="true" OnClick="btnLstTrp_Click">Last</asp:LinkButton>
                                                </label>
                                            </div>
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

        <div id="plyrTripHstry" class="card-body" runat="server" visible="false">
            <asp:Panel ID="pnlTripGridDisplay" runat="server">
                <div id="dvTripGridDisplay">
                    <div class="dbTripsEntireBox" id="divGraph2" runat="server">
                        <ucUserSeletedGraph:ucTripHisotryUserSelectGraph ID="ucUserSeletedGraph" runat="server" />
                    </div>
                </div>
            </asp:Panel>
        </div>
        <div id="divPlayerChart" class="card-body" runat="server" visible="false">
            <ucPlayerChart:ucPlayerChart ID="ucPlayerChart" runat="server" />
        </div>

        <div id="divTripSummary" class="card-body" runat="server" visible="false">
            <ucPlayerLTDTripSummary:ucPlayerLTDTripSummary ID="ucPlayerLTDTripSummary" runat="Server" />
        </div>

    </div>
    <%--Rating type Modal Pop up--%>

    <uc1:ucMessage ID="ucAlert" runat="server" />

    <asp:HiddenField ID="hidTripNumber" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTrip" runat="server" />
    <asp:HiddenField ID="hidPropertyID" runat="server" Value="0" />
    <asp:HiddenField ID="hidRatingIndex" runat="server" />

</asp:Content>
