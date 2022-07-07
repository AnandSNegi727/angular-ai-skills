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

        $(document).ready(function () {
            RenderMultiSelectDropDownProperty();
            $("#<%=ddlPropertyGroup.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownProperty();
            });

            RenderMultiSelectDropDownRating();
            $("#<%=ddlPropertyGroup.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownRating();
            });

        });

        function RenderMultiSelectDropDownProperty() {

            $('#<%=ddlPropertyGroup.ClientID%>').multiselect({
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

        function RenderMultiSelectDropDownRating() {

            $('#<%=ddlRatingType.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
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
        <div class="card-header">
            <ul class="card-title nav nav-pills ml-auto p-2">
                <li class="nav-item">
                    <asp:LinkButton ID="btnPlyrTrpHstry" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs active" Text="Player Trip History" />
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="btnPlayerRatings" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="Player Ratings" />
                </li>
                <li class="nav-item">
                    <asp:LinkButton ID="btnActivityCharts" runat="server" OnClick="tripHistryTab_Click" CssClass="nav-link tripstabs" Text="Activity Charts" />
                </li>
            </ul>
        </div>

        <div id="dvTripPlayerRatings" runat="server" class="card-body" style="min-height: 680px;">
            <asp:UpdatePanel runat="server" ID="UpdPnlTripPlayerRatings">
                <ContentTemplate>
                    <div class="row form-group mt-3">
                        <div class="col col-md">
                            <span>Trip Number</span>
                            <asp:TextBox ID="txtTripNumber" runat="server" MaxLength="3" CssClass="numeric form-control form-control-sm"></asp:TextBox>
                        </div>

                        <div class="col col-md">
                            <span>Rating ID</span>
                            <asp:TextBox ID="txtRatingId" runat="server" MaxLength="3" CssClass="numeric form-control form-control-sm"></asp:TextBox>
                        </div>

                        <div class="col col-md">
                            <span>Gaming Date</span>
                            <div class="input-group date datePicker" id="gameDate" data-target-input="nearest">
                                <asp:TextBox ID="txtGamingDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#gameDate" />
                                <div class="input-group-append" data-target="#gameDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="col col-md">
                            <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                            <asp:ListBox ID="ddlPropertyGroup" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                        </div>

                        <div class="col col-md">
                            <asp:Label ID="lblRatingType" runat="server" Text="Rating Type"></asp:Label>
                            <asp:ListBox ID="ddlRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                        </div>

                        <div class="col-1 col-md-1 mt-3 pt-1">
                            <asp:LinkButton runat="server" ID="lnkSearch" Text="Search" CssClass="btn btn-sm btn-info" OnClick="lnkSearch_Click"></asp:LinkButton>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-3 col-md-3">
                            <div class="card card-info">
                                <div class="card-header">
                                    <h3 class="card-title">Trip Details</h3>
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
                                                    <% if (_tripCardDetails != null)
                                                        {%>
                                                    <tr>
                                                        <td class="nv-link">Trip Number</td>
                                                        <td><%: _tripCardDetails.TripCardData.FirstOrDefault().TripNumber %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">Trip Type</td>
                                                        <td><%: _tripCardDetails.TripCardData.FirstOrDefault().TripStatus %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">Trip Status</td>
                                                        <td><%: _tripCardDetails.TripCardData.FirstOrDefault().TripStatus %></td>
                                                    </tr>
                                                    <tr>
                                                        <td class="nv-link">Properties</td>
                                                        <td>
                                                            <table class="table table-head-fixed text-nowrap">
                                                                <tbody class="tr-height">
                                                                    <%  foreach (var property in _tripCardDetails.TripCardData)
                                                                        { %>
                                                                    <tr>
                                                                        <td><%: property.PropertyName %></td>
                                                                    </tr>
                                                                    <%  } %>
                                                                </tbody>
                                                            </table>
                                                        </td>
                                                    </tr>

                                                    <%  foreach (var dataPoints in _tripCardDetails.TripRatingPoint)
                                                        { %>
                                                    <tr>
                                                        <td class="nv-link"><%: dataPoints.Name %></td>
                                                        <td><%: dataPoints.Value %></td>
                                                    </tr>
                                                    <%  } %>

                                                    <%}
                                                        else
                                                        { %>
                                                    <tr>
                                                        <td class="nv-link">No Data found.</td>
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
                                            <h3 class="card-title"><%: _singleTripDetails.Count %> Trip Ratings</h3>
                                            <div class="card-tools">
                                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                                    <i class="fas fa-expand"></i>
                                                </button>
                                            </div>
                                        </div>
                                        <div class="card-body balinfo">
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

                                                <div class="col-3 col-md-3">
                                                    <div class="card shadow-lg scroll-y" style="height: 450px;">
                                                        <div class="card-header">
                                                            <div class="row">
                                                                <div class="col-12 col-md-12">
                                                                    <span class="text-bold">Rating ID</span>  <span><%: item.TripNumber %></span>
                                                                </div>
                                                            </div>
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
                                                           
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Theo Win</span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red">
                                                                    <span><%: item.TheoWin %></span>
                                                                </div>
                                                            </div>
                                                          
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Theo Win</span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: black">
                                                                    <span><%: item.TheoWin %></span>
                                                                </div>
                                                            </div>
                                                           
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Actual Win</span>
                                                                </div>

                                                                <div class="col-6 col-md-6" style="color: red">
                                                                    <span><%: item.ActualWin %></span>
                                                                </div>
                                                            </div>
                                                           
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Actual Win</span>
                                                                </div>

                                                                <div class="col-6 col-md-6" style="color: black">
                                                                    <span><%: item.ActualWin %></span>
                                                                </div>
                                                            </div>
                                                          
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Offers Redeemed</span>
                                                                </div>
                                                                <div class="col-6 col-md-6" style="color: red;">
                                                                    <span><%: item.OffersRedeemed %></span>
                                                                </div>
                                                            </div>
                                                           
                                                            <div class="row">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="text-bold">Offers Redeemed</span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span><%: item.OffersRedeemed %></span>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <% if (count == 4) //4 trips in row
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

                    <div class="row">
                        <div class="col-3 col-md-3"></div>
                        <div class="col-9 col-md-9">
                             <div class="btn-group btn-group-toggle" data-toggle="buttons">
                                <label id="lblFrstTrp" runat="server" class="btn bg-olive active">
                                    <asp:LinkButton ID="btnFirstTrp" runat="server" OnClick="btnFirstTrp_Click">First</asp:LinkButton>
                                </label>
                                <label id="lblPrvsTrp" runat="server" class="btn bg-olive">
                                    <asp:LinkButton ID="btnPreviousTrp" runat="server" OnClick="btnPreviousTrp_Click">Previous</asp:LinkButton>
                                </label>
                                <label id="lblNxtTrp" runat="server" class="btn bg-olive">
                                    <asp:LinkButton ID="btnNxtTrp" runat="server" OnClick="btnNxtTrp_Click">Next</asp:LinkButton>
                                </label>
                                <label id="lblLstTrp" runat="server" class="btn bg-olive">
                                   <asp:LinkButton ID="btnLstTrp" runat="server" OnClick="btnLstTrp_Click">Last</asp:LinkButton>
                                </label>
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
            </div>
        </asp:Panel>
    </div>

    <%--Rating type Modal Pop up--%>

    <uc1:ucMessage ID="ucAlert" runat="server" />

    <asp:HiddenField ID="hidTripNumber" runat="server" Value="0" />
    <asp:HiddenField ID="hdnTrip" runat="server" />
    <asp:HiddenField ID="hidPropertyID" runat="server" Value="0" />
    <asp:HiddenField ID="hidRatingIndex" runat="server" />

</asp:Content>
