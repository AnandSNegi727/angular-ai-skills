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

<script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
<script type="text/javascript">
    function RenderMultiSelectDropDownOnUserControl() {

        $('#<%=lstPropertyTrip.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            selectAllNumber: false,
            nonSelectedText: '----Select Property----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Properties',
            selectAllText: 'Select All'
        });

        $('#<%=lstRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            selectAllNumber: false,
            nonSelectedText: '----Select Rating----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Rating',
            selectAllText: 'Select All'
        });

    }

    function SetMultiselectDropdownOnUserControl() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }    

    $(document).ready(function () {
        RenderMultiSelectDropDownOnUserControl();
        SetMultiselectDropdownOnUserControl();
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownOnUserControl();
            SetMultiselectDropdownOnUserControl();
        })
    });

    function minmax(value, min, max) {
        if (parseInt(value) < min || isNaN(parseInt(value)))
            return "";
        else if (parseInt(value) > max)
            return max;
        else return value;
    }

    function ToggleGridView(sender, rowCount) {
        if ($('#' + sender.id).hasClass("fa-caret-down")) {            
            var prevTr = $('#' + sender.id).closest('tr').next(),
                nextTr = prevTr.next();

            var index = 0;
            while ((index < rowCount)) {
                prevTr.hide();

                prevTr = nextTr;
                nextTr = nextTr.closest('tr').next();
                index++;
            }
            $('#' + sender.id).attr("class", "fa fa-caret-right");
        }
        else {            
            var prevTr = $('#' + sender.id).closest('tr').next(),
                nextTr = prevTr.next();

            var index = 0;
            while ((index < rowCount)) {
                prevTr.show();

                prevTr = nextTr;
                nextTr = nextTr.closest('tr').next();
                index++;
            }

            $('#' + sender.id).attr("class", "fa fa-caret-down");
        }
    }

</script>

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
                            <asp:ListBox ID="lstRatingType" SelectionMode="Multiple" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" runat="server"></asp:ListBox>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY %>" />
                            <asp:ListBox ID="lstPropertyTrip" runat="server" SelectionMode="Multiple" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width"></asp:ListBox>
                        </div>
                        <div class="col-2 col-md-2 p-3" style="display: none;">
                            <div class="btn-group btn-group-sm ml-5">
                                <asp:LinkButton runat="server" ID="btnTripData" Text="<%$Resources:TRIP_DATA %>" Width="100px" CssClass="btn btn-info" OnClick="btnTripData_Click"></asp:LinkButton>
                                <button type="button" class="btn btn-secondary">
                                    <i id="btnSearchIcon" class="fa fa-chevron-circle-right"></i>
                                </button>
                            </div>
                        </div>
                        <div class="col-2 col-md-2 p-3" style="display: none;">
                            <div class="btn-group btn-group-sm">
                                <asp:LinkButton runat="server" ID="btnComparisionPeriod" Text="<%$Resources:COMPARISON_PERIOD %>" CssClass="btn btn-info" OnClick="btnComparisionPeriod_Click"></asp:LinkButton>
                                <button type="button" class="btn btn-secondary">
                                    <i id="btnSearchIcon1" class="fa fa-chevron-circle-right"></i>
                                </button>
                            </div>
                        </div>
                        <div class="col-2 col-md-2 ml-5" style="display: none;">
                            <asp:Label ID="lblPredominantActivity" runat="server" Text="<%$Resources:PREDOMINANT_ACTIVITY %>"></asp:Label>
                            <asp:TextBox ID="txtPredominantActivity" runat="server" CssClass="form-control form-control-sm" Text="Table Games" Enabled="false" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-12 col-md-12">
                            <asp:GridView ID="gvTripList" runat="server" GridLines="None" OnRowDataBound="gvTripList_RowDataBound"
                                AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap" ShowFooter="true" ShowHeaderWhenEmpty="true" >
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <FooterStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyFooterCSS" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                                <EmptyDataTemplate>
                                    <div class="error" align="center"><%= Localize("NO_DATA_EXIST") %></div>                                    
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col-9 col-md-9">
                        </div>
                        <div class="col-2 col-md-2" style="display: none;">
                            <div class="btn-group btn-group-sm ml-5">
                                <asp:LinkButton runat="server" ID="lnkSaveSearchSettings" Text="Save Search Settings" Width="150px" CssClass="btn btn-info"></asp:LinkButton>

                            </div>
                        </div>
                        <div class="col-1 col-md-1" style="display: none;">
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