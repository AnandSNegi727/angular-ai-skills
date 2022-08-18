<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_PlayerLTDTripSummary.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_PlayerLTDTripSummary" %>


<script type="text/javascript">

    $(document).ready(function () {
        RenderMultiSelectDropDownRating();
        RenderMultiSelectDropDownProperty();
        SetMultiselectDropdown();

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDownRating();
            RenderMultiSelectDropDownProperty();

            SetMultiselectDropdown();
        });

        ///$(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });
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

</script>

<style type="text/css">
    .txtTripPeriodValue {
        padding: 0.25rem 0.25rem !important;
    }
</style>


<asp:UpdatePanel ID="updTripSummary" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
        <div class="row">
            <div class="col-12 col-sm-12">
                <div class="card card-widget mb-0" style="box-shadow: none !important;">
                    <div class="card-body">
                        <div class="row displayNone">
                            <div id="dvProgressBar" class="col col-md text-center" style="visibility: hidden; margin-top: 18px;">
                                <span style="color: black;">Loading Grid, Please Wait...</span>
                            </div>
                        </div>

                        <div id="divdbTripDropDown" class="row">
                            <div class="col-2 col-md-2">
                                <span>Date Range</span>
                                <asp:DropDownList ID="ddldbTripsDateRange" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm" OnSelectedIndexChanged="DdldbTripsDateRange_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>

                            <div class="col-1 col-md-1" id="dvTripPeriod" runat="server">
                                <span>Value</span>
                                <asp:TextBox ID="txtTripPeriodValue" runat="server" CssClass="numeric form-control form-control-sm txtTripPeriodValue" MaxLength="3" />
                            </div>

                            <div class="col-3 col-md-3">
                                <span>Rating Type</span>
                                <asp:ListBox ID="ddlTripRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col-3 col-md-3">
                                <span>Property</span>
                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                            <div class="col col-md col col-md mt-3 pt-1">
                                <asp:Button ID="btnTripHistorySearch" runat="server" Text="Search" CssClass="btn btn-sm btn-info" OnClick="BtnTripHistorySearch_Click"></asp:Button>
                            </div>
                        </div>

                        <div id="dvMessage" runat="server" class="row">
                            <div class="col col-md text-center mb-3">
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
                        <h3 class="card-title">Trip Details</h3>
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
                                <h3 class="card-title"> Trip Ratings</h3>
                                <div class="card-tools displayNone">
                                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                        <i class="fas fa-expand"></i>
                                    </button>
                                </div>
                            </div>
                            <div class="card-body balinfo">
                             
                            </div>
                            <div class="card-footer text-right">
                                <div id="dvPaging" runat="server" visible="false" class="btn-group btn-group-toggle" data-toggle="buttons">
                                    <label id="lblFrstTrp" runat="server" class="btn paging-active paging-btn">
                                        <%--<asp:LinkButton ID="btnFirstTrp" runat="server" AutoPostBack="true" OnClick="btnFirstTrp_Click">First</asp:LinkButton>--%>
                                    </label>
                                    <label id="lblNxtTrp" runat="server" class="btn paging-bg">
                                       <%-- <asp:DropDownList runat="server" ID="ddlPaging" Style="width: 120px!important" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlPaging_SelectedIndexChanged">
                                        </asp:DropDownList>--%>
                                    </label>
                                    <label id="lblLstTrp" runat="server" class="btn paging-bg paging-btn">
                                        <%--<asp:LinkButton ID="btnLstTrp" runat="server" AutoPostBack="true" OnClick="btnLstTrp_Click">Last</asp:LinkButton>--%>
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
