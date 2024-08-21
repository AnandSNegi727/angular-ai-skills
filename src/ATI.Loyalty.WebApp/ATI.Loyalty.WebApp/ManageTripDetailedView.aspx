<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripDetailedView.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageTripDetailedView" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>

    <style type="text/css">
        .multiselect-container {
            width: 404px !important;
        }

        .pnlExtSelectBuckt {
            border-color: #e6e6e6;
            border-width: 1px;
            border-style: Solid;
            border-radius: 5px;
            padding: 15px 5px 5px 5px;
            position: relative;
        }

            .pnlExtSelectBuckt span {
                position: absolute;
                top: -14px;
                left: 7px;
                background: #ffff;
            }
    </style>

    <script type="text/javascript">

        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });
        });

        $(document).ready(function () {
            RenderMultiSelectDropDownProperty();
            SetMultiselectDropdown();
            $("#<%=ddlPropertyGroup.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownProperty();
                SetMultiselectDropdown();
            });

            RenderMultiSelectDropDownRating();
            SetMultiselectDropdown();
            $("#<%=ddlRatingType.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                SetMultiselectDropdown();
                RenderMultiSelectDropDownRating();
            });

        });

        function SetMultiselectDropdown() {
            $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        function RenderMultiSelectDropDownProperty() {

            $('#<%=ddlPropertyGroup.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
                filterPlaceholder:'<%=Localize("FILTERPLACEHOLDER")%>',
                nonSelectedText: '<%=Localize("SELECT_PROPERTY")%>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%=Localize("ALL_PROPERTIES")%>',
                selectAllText: '<%= Globalize("SelectAll") %>'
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
                filterPlaceholder:'<%=Localize("FILTERPLACEHOLDER")%>',
                nonSelectedText: '<%=Localize("SELECT_RATING_TYPE")%>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%=Localize("AllRatingTypes")%>',
                selectAllText: '<%= Globalize("Selectall") %>'
            });
        }

        function SearchMechanism(sender) {
            var selectionEl;
            var tb;

            if (sender == 'IncludedDataPoints') {
                selectionEl = document.getElementById('<%= lstDtPntIncluded.ClientID %>');
                tb = document.getElementById('<%= txtDtaPntIncluded.ClientID %>');
            }
            else if (sender == 'NotIncludedDataPoints') {
                selectionEl = document.getElementById('<%= lstDtaPntNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtDtaPntNotIncluded.ClientID %>');
            }

            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                var matchedData = text.indexOf(str) >= 0 ? text : null;
                return matchedData;
            });
            $el.empty().append(newOptions);
        };

        function ToggleCard(postback) {
            var className = $('#toggleButton')[0].children[0].className;
            if (postback == 'false') {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').removeAttr("style");
                }
                else {
                    //Add Style
                    $('#expandCard').attr('style', 'overflow-y:auto;height:90vh;overflow-x:hidden');
                }
            }
            else {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').attr('style', 'overflow-y:auto;height:90vh;overflow-x:hidden');
                }
                else {
                    //Add Style
                    $('#expandCard').removeAttr("style");
                }
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("ManageTripDefinition")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updTrpDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageTrip" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <uc1:uc_ManageTripTabs runat="server" ID="uc_ManageTripTabs" />
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <div class="row form-group">
                                                    <div class="col-4 col-md-4">
                                                        <asp:Label ID="lblProperty" runat="server" Text='<%$Resources:Property%>'></asp:Label>
                                                        <asp:ListBox ID="ddlPropertyGroup" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <asp:Label ID="lblRatingType" runat="server" Text='<%$Resources:RatingType%>'></asp:Label>
                                                        <asp:ListBox ID="ddlRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col-4 col-md-4">
                                                        <asp:Label ID="lblDateRange" runat="server" Text='<%$Resources:DateRange%>'></asp:Label>
                                                        <asp:DropDownList ID="ddlDateRange" OnSelectedIndexChanged="ddlDateRange_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                    </div>
                                                    <div id="dvDteRnge" runat="server" visible="false" class="col-4 col-md-4">
                                                        <asp:Label ID="lblDateRangeInpt" runat="server" Text='<%$Resources:DateRangeInput%>'></asp:Label>
                                                        <asp:TextBox ID="txtDateRngInput" MaxLength="3" CssClass="numeric form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-12 col-md-12 col-sm-12">
                                                        <div class="row pt-2">
                                                            <div class="col0 col-md0 ml-2">
                                                                <asp:Label ID="lblTripData" runat="server" Text='<%$Resources:TripData%>' Font-Bold="true"></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col-4 col-md-4">
                                                                <asp:Label ID="lblDoNotDisplay" runat="server" Text='<%$Resources:DoNotDisplay%>'>></asp:Label>
                                                            </div>
                                                            <div class="col-1 col-md-1">
                                                            </div>
                                                            <div class="col-5 col-md-5">
                                                                <asp:Label ID="lblDisplay" runat="server" Text='<%$Resources:Display%>'></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col-4 col-md-4">
                                                                <asp:TextBox ID="txtDtaPntNotIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('NotIncludedDataPoints')" onsearch="SearchMechanism('NotIncludedDataPoints')"
                                                                    MaxLength="80" runat="server" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                                <asp:ListBox ID="lstDtaPntNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>
                                                            <div class="col-1 col-md-1 pt-4">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddOne_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOne_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="col-4 col-md-4">
                                                                <asp:TextBox ID="txtDtaPntIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('IncludedDataPoints')" onsearch="SearchMechanism('IncludedDataPoints')" MaxLength="80"
                                                                    runat="server" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                                <asp:ListBox ID="lstDtPntIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                            </div>
                                                            <div class="col-2 col-md-2">
                                                                <div class="row text-center">
                                                                    <asp:LinkButton runat="server" ID="btnUp" CssClass="btn btn-sm" OnClick="btnUp_Click">
                                                                        <i class="fa fa-2x fa-chevron-circle-up text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="row text-center">
                                                                    <asp:LinkButton runat="server" ID="btnDown" CssClass="btn btn-sm" OnClick="btnDown_Click">
                                                                        <i class="fa fa-che fa-2x fa-chevron-circle-down text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col-col-10 col-md-10 text-center">
                                                        <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text='<%$Resources:Cancel%>' CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnSave" runat="server" Text='<%$Resources:Save%>' ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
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
    </div>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>


