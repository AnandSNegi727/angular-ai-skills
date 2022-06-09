<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripStartSetup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageTripStartSetup" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript">
        function SearchMechanism(sender) {
            var selectionEl;
            var tb;
            if (sender == 'NotIncludedTrips') {
                selectionEl = document.getElementById('<%= lstEventsNotIncluded.ClientID %>');
               tb = document.getElementById('<%=txtEventNotIncluded.ClientID %>');
           }
           else if (sender == 'IncludedTrips') {
               selectionEl = document.getElementById('<%= lstEventsIncluded.ClientID %>');
               tb = document.getElementById('<%= txtEventIncluded.ClientID %>');
            }
           else if (sender == 'NotIncludedBuckets') {
                selectionEl = document.getElementById('<%= lstBucketsNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtNotIncludedBuckets.ClientID %>');
            }
            else if (sender == 'IncludedBuckets') {
                selectionEl = document.getElementById('<%= lstBucketsIncluded.ClientID %>');
                tb = document.getElementById('<%= txtIncludedBuckets.ClientID %>');
            }
            else if (sender == 'TripStart') {
                selectionEl = document.getElementById('<%= lstTrips.ClientID %>');
                tb = document.getElementById('<%= txtFilter.ClientID %>');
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
                                    <div class="col-3" id="divTripsSearch" runat="server">
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                            <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                            <asp:ListItem Text="Active" Value="Active" Selected="true" ></asp:ListItem>
                                            <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchMechanism('TripStart')" onsearch="SearchMechanism('TripStart')" runat="server" placeholder="Search"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstTrips" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="lstTrips_SelectedIndexChanged"
                                            Style="height: 92%; border-top: none;"></asp:ListBox>
                                    </div>
                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row form-group">
                                                    <uc1:uc_ManageTripTabs runat="server" ID="uc_ManageTripTabs" />
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlTripStart" runat="server">
                                                    <div class="row form-group">
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblTripStartTripName" runat="server" Text='<%$Resources:TRIP_NAME%>'>></asp:Label>
                                                            <asp:TextBox ID="txtTripStartTripName" MaxLength="50" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblTripStartTripDescription" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>
                                                            <asp:TextBox ID="txtTripStartTripDescription" MaxLength="50" CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:Label ID="lblTripStartTripType" runat="server" Text='<%$Resources:TRIP_TYPE %>'></asp:Label>
                                                            <asp:TextBox ID="txtTripStartTripType" MaxLength="50"  CssClass="form-control form-control-sm" Enabled="false" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <div class="form-check pt-3">
                                                                <asp:CheckBox ID="chkCloseTrip" runat="server" Text="Close Trip at Checkout" Visible="false"/>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label2" runat="server" Text='<%$Resources:EVENT_NOTINCLUDED_TEXT %>'></asp:Label>
                                                        </div>
                                                        <div class="col-2 col-md-2">
                                                        </div>
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label3" runat="server" Text='<%$Resources:EVENT_INCLUDED_TEXT %>'></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="Panel2" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtEventNotIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('NotIncludedTrips')" onsearch="SearchMechanism('NotIncludedTrips')"
                                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstEventsNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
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

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtEventIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('IncludedTrips')" onsearch="SearchMechanism('IncludedTrips')" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstEventsIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                    <div class="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label1" runat="server" Text='<%$Resources:BUCKET_NOTINCLUDED_TEXT %>'></asp:Label>
                                                        </div>
                                                        <div class="col-2 col-md-2">
                                                        </div>
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label4" runat="server" Text='<%$Resources:BUCKET_INCLUDED_TEXT %>'></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel runat="server" ID="pnlBuckets">
                                                        <asp:Panel ID="pnlFltrBuckts" runat="server" CssClass="row">
                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtNotIncludedBuckets" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('NotIncludedBuckets')" onsearch="SearchMechanism('NotIncludedBuckets')"
                                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstBucketsNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>

                                                             <div class="col-2 col-md-2 pt-4">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="imgAddOne" runat="server" CssClass="btn btn-sm" OnClick="imgAddOne_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="imgAddAll" runat="server" CssClass="btn btn-sm" OnClick="imgAddAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="imgRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="imgRemoveAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="imgRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="imgRemoveOne_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>

                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtIncludedBuckets" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchMechanism('IncludedBuckets')" onsearch="SearchMechanism('IncludedBuckets')" MaxLength="80"
                                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstBucketsIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                            </div>
                                                        </asp:Panel>
                                                    </asp:Panel>
                                                </asp:Panel>
                                                <div class="row form-group">
                                                    <div class="col-col-12 col-md-12 text-center">
                                                        <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text='<%$Resources:CANCEL %>' CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click"/>
                                                <asp:Button ID="btnSave" runat="server" Text='<%$Resources:SAVE %>' ValidationGroup="Save" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info"/>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:HiddenField ID="hdnSelectedTripId" Value="" runat="server" ClientIDMode="Static" />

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


