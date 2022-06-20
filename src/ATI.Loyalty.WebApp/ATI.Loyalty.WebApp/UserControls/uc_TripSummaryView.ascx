<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_TripSummaryView.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_TripSummaryView" %>

<%@ Register Src="~/UserControls/uc_ComparisonPeriods.ascx" TagName="ucComparisonPeriods" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_TripDataPoints.ascx" TagName="ucTripDataPoints" TagPrefix="uc1" %>

<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.UltraWebChart" TagPrefix="igch" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Resources.Appearance" TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.UltraChart.Data" TagPrefix="igchartdata" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igE" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2" Namespace="Infragistics.UltraChart.Resources.Appearance"
    TagPrefix="igchartprop" %>
<%@ Register Assembly="Infragistics35.WebUI.UltraWebChart.v11.2" Namespace="Infragistics.UltraChart.Data"
    TagPrefix="igchartdata" %>

<link href="CSS/webapp-playerDashboardDetails.css" rel="stylesheet" />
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
    </style>

<div class="row">
    <div class="col-12 col-md-12">
        <div class="card card-widget">
            <div class="card-header">
                <h3 class="card-title" style="font-size: small; font-weight: bold;"><%= Localize("PLAYER_TRIP_SUMMARY") %></h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>
            <asp:UpdatePanel ID="updPlayerTripSummary" runat="server">
                <ContentTemplate>
                    <div class="row form-group ml-2" style="font-size: small">
                        <div class="col-2 col-md-2">
                            <asp:Label ID="lblRatingType" runat="server" Text="<%$Resources:RATING_TYPE %>" />
                            <asp:ListBox ID="ddlRatingType" SelectionMode="Multiple" CssClass="form-control form-control-sm" runat="server"></asp:ListBox>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY %>" />
                            <asp:ListBox ID="ddlPropertyTrip" SelectionMode="Multiple" runat="server" CssClass="form-control form-control-sm"></asp:ListBox>
                        </div>
                        <div class="col-2 col-md-2 p-3">
                            <div class="btn-group btn-group-sm ml-5">
                                <asp:LinkButton runat="server" ID="btnTripData" Text="<%$Resources:TRIP_DATA %>" Width="100px" CssClass="btn btn-info" OnClick="btnTripData_Click"></asp:LinkButton>
                                <button type="button" class="btn btn-secondary">
                                    <i id="btnSearchIcon" class="fa fa-chevron-circle-right"></i>
                                </button>
                            </div>
                        </div>
                        <div class="col-2 col-md-2 p-3">
                            <div class="btn-group btn-group-sm">
                                <asp:LinkButton runat="server" ID="btnComparisionPeriod" Text="<%$Resources:COMPARISON_PERIOD %>" CssClass="btn btn-info" OnClick="btnComparisionPeriod_Click"></asp:LinkButton>
                                <button type="button" class="btn btn-secondary">
                                    <i id="btnSearchIcon1" class="fa fa-chevron-circle-right"></i>
                                </button>
                            </div>
                        </div>
                        <div class="col-2 col-md-2 ml-5">
                            <asp:Label ID="lblPredominantActivity" runat="server" Text="<%$Resources:PREDOMINANT_ACTIVITY %>"></asp:Label>
                            <asp:TextBox ID="txtPredominantActivity" runat="server" CssClass="form-control form-control-sm" Text="Table Games" Enabled="false" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 col-md-12">
                            <asp:GridView ID="gvTripList" runat="server" GridLines="None" OnRowDataBound="gvTripList_RowDataBound" AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap" ShowFooter="true">
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <FooterStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyFooterCSS" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                                <EmptyDataTemplate>
                                    No Criteria Exist.
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col-9 col-md-9">
                        </div>
                        <div class="col-2 col-md-2">
                            <div class="btn-group btn-group-sm ml-5">
                                <asp:LinkButton runat="server" ID="lnkSaveSearchSettings" Text="Save Search Settings" Width="150px" CssClass="btn btn-info"></asp:LinkButton>

                            </div>
                        </div>
                        <div class="col-1 col-md-1">
                            <div class="btn-group btn-group-sm">
                                <asp:LinkButton runat="server" ID="lnkExportData" Text="Export Data" CssClass="btn btn-info"></asp:LinkButton>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</div>

<asp:HiddenField ID="hdnTripPrdAttributeType" runat="server" />
<script type="text/javascript">
$(document).ready(function () {
        RenderMultiSelectDropDown();
        $("#<%=ddlPropertyTrip.ClientID%>").multiselect('updateButtonText');
        $("#<%=ddlRatingType.ClientID%>").multiselect('updateButtonText');
    });

    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        RenderMultiSelectDropDown();
    }

    function RenderMultiSelectDropDown() {

        $('#<%=ddlPropertyTrip.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            selectAllNumber: true,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            nonSelectedText: '----Select Property----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Properties',
            selectAllText: 'Select All'
        });

        $('#<%=ddlRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            selectAllNumber: true,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            nonSelectedText: '----Select Rating Type----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Rating Types',
            selectAllText: 'Select All'
        });
    }

    function minmax(value, min, max) {
        if (parseInt(value) < min || isNaN(parseInt(value)))
            return "";
        else if (parseInt(value) > max)
            return max;
        else return value;
    }
</script>
