<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripDetailedView.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageTripDetailedView" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript">
        function SearchMechanism(sender) {
            var selectionEl;
            var tb;
            if (sender == 'NotIncludedBuckets') {
                selectionEl = document.getElementById('<%= lstDtaPntNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtDtaPntNotIncluded.ClientID %>');
            }
            else if (sender == 'IncludedBuckets') {
                selectionEl = document.getElementById('<%= lstDtPntIncluded.ClientID %>');
                tb = document.getElementById('<%= txtDtaPntIncluded.ClientID %>');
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
                    <h3 class="card-title">Manage Trip Definition</h3>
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
                                                <div class="row form-group">
                                                    <uc1:uc_ManageTripTabs runat="server" ID="uc_ManageTripTabs" />
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlTripStart" runat="server">
                                                    <div class="row form-group">
                                                        <div class="col-1 col-md-1">
                                                            <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlPropertyGroup" CssClass="form-control form-control-sm searchable" runat="server">
                                                                 <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-1 col-md-1">
                                                            <asp:Label ID="lblRatingType" runat="server" Text="Rating Type"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlRatingType" CssClass="form-control form-control-sm searchable" runat="server">
                                                                 <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-1 col-md-1">
                                                            <asp:Label ID="lblDateRange" runat="server" Text="Date Range"></asp:Label>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:DropDownList ID="ddlDateRange" CssClass="form-control form-control-sm searchable" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtDateRangeInput" Visible="false" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                     <div class="row">
                                                        <div class="col-5 col-md-5 text-bold">
                                                            <asp:Label ID="Label1" runat="server" Text="Trip Data Points"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label2" runat="server" Text="Not-Included"></asp:Label>
                                                        </div>
                                                        <div class="col-2 col-md-2">
                                                        </div>
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label3" runat="server" Text="Included"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <asp:Panel ID="pnlTrpDtaPnt" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtDtaPntNotIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('NotIncludedTrips')" onsearch="SearchMechanism('NotIncludedTrips')"
                                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstDtaPntNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtDtaPntIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('IncludedTrips')" onsearch="SearchMechanism('IncludedTrips')" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstDtPntIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                </asp:Panel>
                                                <div class="row form-group">
                                                    <div class="col-col-12 col-md-12 text-center">
                                                        <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info" />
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
</asp:Content>


