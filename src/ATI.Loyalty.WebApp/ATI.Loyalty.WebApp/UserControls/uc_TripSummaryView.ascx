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
    var hidePropertyDropdown = false, hideRatingDropdown = false;      

    function RenderMultiSelectDropDownOnUserControl() {

        $('#<%=lstPropertyTrip.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left lstPropertyTrip-class',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/            
            nonSelectedText: '<%= Localize("SEARCH_PROPERTY") %>', //'----Select Property----',
            nSelectedText: '<%= Localize("SELECTED") %>',
            allSelectedText: '<%= Localize("ALL_PROPERITES") %>',
            selectAllText: '<%= Localize("SELECT_ALL") %>'
        });

        $('#<%=lstRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left lstRatingType-class',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/            
            nonSelectedText: '<%= Localize("SELECT_RATING") %>',
            nSelectedText: '<%= Localize("SELECTED") %>',
            allSelectedText: '<%= Localize("ALL_RATING") %>',
            selectAllText: '<%= Localize("SELECT_ALL") %>'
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


    $(document).ready(function () {        

        document.addEventListener('click', function (event) {
            ShowHidePropertyDropdown(false);
            ShowHideRatingDropdown(false);
        });

        RenderMultiSelectDropDownOnUserControl();              
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {            
            RenderMultiSelectDropDownOnUserControl();
        })
    });    

    function ToggleGridView(sender) {
        var element = $(sender)[0].children[0];
        if ($(element).hasClass('fa fa-chevron-circle-down text-info')) {
            $(element).removeClass("fa fa-chevron-circle-down text-info");
            $(element).addClass("fa fa-chevron-circle-right text-info");
        }
        else {
            $(element).removeClass("fa fa-chevron-circle-right text-info");
            $(element).addClass("fa fa-chevron-circle-down text-info");
        }
        $('.tr_' + sender.id).toggle();
    }

    function ShowWaitAnimation() {
        document.getElementById("pageSpinner").style.display = "block";
    }    

    function ToggleCard(postback) {
            var className = $('#toggleButton')[0].children[0].className;
            if (postback == 'false') {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').removeAttr("style");
                }
                else {
                    //Add Style
                    $('#expandCard').attr('style', 'overflow-y:scroll;height:90vh;overflow-x:hidden');
                }
            }
            else {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').attr('style', 'overflow-y:scroll;height:90vh;overflow-x:hidden');
                }
                else {
                    //Add Style
                    $('#expandCard').removeAttr("style");
                }
            }
        }

</script>

<style type="text/css">
    .hiddencol {
        display: none;
    }

    .ratingrowalign {
        font-style: italic !important;
        border-width: 0px !important;
        border-style: none !important;
        padding-left: 40px !important;
    }    

    .firstcolwidth{        
        width: 4px !important;
    }

</style>

<asp:UpdatePanel ID="updPlayerTripSummary" UpdateMode="Conditional" runat="server">
    <ContentTemplate>
        <div class="row">
            <div class="col-12 col-md-12">
                <div class="card card-widget">

                    <div class="card-header">
                        <h3 class="card-title"><%= Localize("PLAYER_TRIP_SUMMARY") %></h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                                <i class="fas fa-expand"></i>
                            </button>
                        </div>
                    </div>

                    <div id="expandCard" class="card-body">

                        <div class="row mb-4 mt-2 ml-2" style="font-size: small">
                            <div id="dvRatingType" class="col-3 col-md-3">
                                <asp:Label ID="lblRatingType" runat="server" Text="<%$Resources:RATING_TYPE %>" />
                                <asp:ListBox ID="lstRatingType" SelectionMode="Multiple" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" runat="server"></asp:ListBox>
                            </div>
                            <div id="dvProperty" class="col-3 col-md-3">
                                <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY %>" />
                                <asp:ListBox ID="lstPropertyTrip" runat="server" SelectionMode="Multiple" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width"></asp:ListBox>
                            </div>

                            <div class="col-1 col-md-1 pt-3 mt-1">
                                <asp:LinkButton runat="server" ID="btnTripSummarySearch" Text="<%$Resources:SEARCH %>" Width="100px" OnClientClick="ShowWaitAnimation();" CssClass="btn btn-sm btn-info" OnClick="btnTripSummarySearch_Click"></asp:LinkButton>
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

                        <div id="dvMessage" runat="server">
                            <div class="col col-md text-center text-info" id="pageSpinner" style="display: none">
                                <span class="spinner-border spinner-border-sm" style="width: 2rem; height: 2rem;"></span>
                            </div>
                            <div class="col col-md text-center mb-3">
                                <asp:Label ID="lblMessage" CssClass="error" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12">
                                <asp:GridView ID="gvTripList" runat="server" GridLines="None" OnRowDataBound="gvTripList_RowDataBound"
                                    AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap" ShowHeaderWhenEmpty="true">
                                    <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                        NextPageText="Next" LastPageText="Last" />
                                    <EmptyDataTemplate>
                                        <div class="error" align="center"><%= Localize("NO_DATA_EXIST") %></div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>

                    </div>

                    <div class="card-footer">
                        <div class="row form-group">
                            <div class="col-9 col-md-9">
                            </div>
                            <div class="col-2 col-md-2" style="display: none;">
                                <div class="btn-group btn-group-sm ml-5">
                                    <asp:LinkButton runat="server" ID="lnkSaveSearchSettings" Text="<%$Resources:SAVE_SEARCH_SETTINGS %>" Width="150px" CssClass="btn btn-info"></asp:LinkButton>

                                </div>
                            </div>
                            <div class="col-1 col-md-1" style="display: none;">
                                <div class="btn-group btn-group-sm">
                                    <asp:LinkButton runat="server" ID="lnkExportData" Text="<%$Resources:EXPORT_DATA %>" CssClass="btn btn-info"></asp:LinkButton>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>
