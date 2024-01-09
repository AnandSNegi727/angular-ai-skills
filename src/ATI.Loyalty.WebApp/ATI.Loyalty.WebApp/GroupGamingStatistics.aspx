<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="GroupGamingStatistics.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupGamingStatistics" %>

<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <link href="CSS/manage-group.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row grp-ptrn">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("GROUP_GAMING_STATISTICS")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body" id="expandCard">
                    <div class="row">
                        <div class="col-12 col-md-12s">
                            <div class="card">
                                <div class="card-header" style="margin-top: 0">
                                    <div class="row">
                                        <div class="col-12 col-md-12">
                                            <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                        </div>
                                        <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                        </div>
                                    </div>
                                </div>

                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                            <asp:Label ID="lblGroupName" runat="server" Text='<%$Resources:RATING_TYPE %>'></asp:Label>
                                            <asp:ListBox ID="lstRatingType" SelectionMode="Multiple" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" runat="server"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2">
                                            <asp:Label ID="lblPlayerID" runat="server" Text="<%$Resources:Global, PlayerID %>"></asp:Label>
                                            <asp:TextBox ID="txtPlayerID" Text="" placeholder="<%$Resources:Global, PlayerID %>" CssClass="form-control form-control-sm" runat="server" />
                                        </div>

                                        <div class="col-2 col-md-2">
                                             <span>Start Date</span>
                                                                <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtGroupStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                                    <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><em class="fa fa-calendar"></em></div>
                                                                    </div>
                                                                </div>
                                        </div>
                                        <div class="col-base02 col-md-2">
                                             <span>End Date</span>
                                                                <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtGroupEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                                    <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><em class="fa fa-calendar"></em></div>
                                                                    </div>
                                                                </div>
                                        </div>
                                        <div class="col-2 col-md-2 mt-3 pt-1">
                                            <asp:Button ID="btnSearch" runat="server" Text="<%$Resources:Global, Search %>" CssClass="btn btn-sm btn-info" OnClick="btnSearch_Click" Width="100%" />
                                        </div>
                                        <div class="col-1 col-md-1 mt-3">
                                            <asp:LinkButton runat="server" ID="lbDownloadStatistics" class="btn h-auto w-auto pull-right pt-1" ToolTip='<%$Resources:DOWNLOAD_GROUP_GAMING_STATISTICS %>' OnClick="lbDownloadStatistics_Click">
                                                 <i class="fa fa-2x fa-download text-primary"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <asp:UpdatePanel ID="updGamingStatistics" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>

                                            <div class="row form-group">
                                                <div class=" col col-md">
                                                    <asp:GridView ID="grdGamingStatistics" runat="server" GridLines="None" OnRowDataBound="grdGamingStatistics_RowDataBound"
                                                        AutoGenerateColumns="true" CssClass="table table-head-fixed text-nowrap" ShowHeaderWhenEmpty="false" ShowHeader="false">
                                                        <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                        <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                                            NextPageText="Next" LastPageText="Last" />
                                                        <EmptyDataTemplate>
                                                            <div class="error" align="center"><%= Localize("NO_DATA_EXIST") %></div>
                                                        </EmptyDataTemplate>
                                                    </asp:GridView>

                                                </div>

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
    </div>




    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script type="text/javascript">

        var hideRatingDropdown = false;
        function SetMultiselectDropdown() {
            $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        function RenderMultiSelectDropDownRating() {

            $('#<%=lstRatingType.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left custom-select lstRatingType-class',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
                nonSelectedText: '<%= Localize("SELECT_RATING") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("ALL_RATING") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });

            $('.lstRatingType-class').unbind('click');
            $('.lstRatingType-class').click(function (e) {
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

        function ShowHideRatingDropdown(show) {
            hideRatingDropdown = show;
            if (show) {
                $('.lstRatingType-class').next('.dropdown-menu').show();
            }
            else {
                $('.lstRatingType-class').next('.dropdown-menu').hide();
            }
        }

        function ToggleGridView(sender) {
            $('.tr_' + sender).toggle();
            var element = $("." + sender)[0].children[0];
            if ($(element).hasClass('fa fa-chevron-circle-down text-info')) {
                $(element).removeClass("fa fa-chevron-circle-down text-info");
                $(element).addClass("fa fa-chevron-circle-right text-info");
            }
            else {
                $(element).removeClass("fa fa-chevron-circle-right text-info");
                $(element).addClass("fa fa-chevron-circle-down text-info");
            }
        }



        $(document).ready(function () {
            document.addEventListener('click', function (event) {
                ShowHideRatingDropdown(false);
            });


            RenderMultiSelectDropDownRating();
            SetMultiselectDropdown();

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownRating()
                SetMultiselectDropdown();
            });

        });

    </script>



</asp:Content>
