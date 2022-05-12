<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripDefinition.aspx.cs" Inherits="HA.HALo.WebApp.ManageTripDefinition" %>

<asp:Content ID="ManageTripDefinition" ContentPlaceHolderID="head" runat="server">
    <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />
    <script type="text/javascript">

        function isNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function ShowPopUp() {
            $("#ViewReinstatingModal .modal-title").html("ERROR!");
            $("#ViewReinstatingModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HidePopUp() {
            $('#ViewReinstatingModal').modal('hide');
        }

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function HideProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "none";
        }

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
            else if (sender == 'TripDefinition') {
                selectionEl = document.getElementById('<%= lstTrips.ClientID %>');
                tb = document.getElementById('<%= txtFilter.ClientID %>');
            }
            else if (sender == 'TripTypeSearch') {
                selectionEl = document.getElementById('<%= lstTripTypeSearch.ClientID %>');
                tb = document.getElementById('<%= txtTripTypeSearch.ClientID %>');
            }
            else if (sender == 'PropertyGroupSearch') {
                selectionEl = document.getElementById('<%= lstPropertyGroupSearch.ClientID %>');
                tb = document.getElementById('<%= txtPropertyGroupSearch.ClientID %>');
            }
            else if (sender == 'IncludedTripProperties') {
                selectionEl = document.getElementById('<%= lstTripPropertiesIncluded.ClientID %>');
                tb = document.getElementById('<%= txtIncludedTripProperties.ClientID %>');
            }
            else if (sender == 'NotIncludedTripProperties') {
                selectionEl = document.getElementById('<%= lstTripPropertiesNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtNotIncludedTripProperties.ClientID %>');
            }
            else if (sender == 'PropertyGroupsIncluded') {
                selectionEl = document.getElementById('<%= lstPropertyGroupsInclude.ClientID %>');
                tb = document.getElementById('<%= txtPropertyGroupsInclude.ClientID %>');
            }
            else if (sender == 'PropertyGroupsNotIncluded') {
                selectionEl = document.getElementById('<%= lstPropertyGroupsExclude.ClientID %>');
                tb = document.getElementById('<%= txtPropertyGroupsExclude.ClientID %>');
            }
            else if (sender == 'CountryNotIncluded') {
                selectionEl = document.getElementById('<%= lstCountryNotIncuded.ClientID %>');
                tb = document.getElementById('<%= txtCountryNotIncluded.ClientID %>');
            }
            else if (sender == 'CountryIncluded') {
                selectionEl = document.getElementById('<%= lstCountryIncluded.ClientID %>');
                tb = document.getElementById('<%= txtCountryIncluded.ClientID %>');
            }
            else if (sender == 'StateNotIncluded') {
                selectionEl = document.getElementById('<%= lstStateNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtStateNotIncluded.ClientID %>');
            }
            else if (sender == 'StateIncluded') {
                selectionEl = document.getElementById('<%= lstStateIncluded.ClientID %>');
                tb = document.getElementById('<%= txtStateIncluded.ClientID %>');
            }
            else if (sender == 'CountyNotIncluded') {
                selectionEl = document.getElementById('<%= lstCountyNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtCountyNotIncluded.ClientID %>');
            }
            else if (sender == 'CountyIncluded') {
                selectionEl = document.getElementById('<%= lstCountyIncluded.ClientID %>');
                tb = document.getElementById('<%= txtCountyIncluded.ClientID %>');
            }
            else if (sender == 'ZipCodeNotIncluded') {
                selectionEl = document.getElementById('<%= lstZipCodeNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtZipCodeNotIncluded.ClientID %>');
            }
            else if (sender == 'ZipCodeIncluded') {
                selectionEl = document.getElementById('<%= lstZipCodeIncluded.ClientID %>');
                tb = document.getElementById('<%= txtZipCodeIncluded.ClientID %>');
            }
            else if (sender == 'TripViewsIncluded') {
                selectionEl = document.getElementById('<%= lstDisplay.ClientID %>');
                tb = document.getElementById('<%= txtDisplay.ClientID %>');
            }
            else if (sender == 'TripViewsNotIncluded') {
                selectionEl = document.getElementById('<%= lstDoNotDisplay.ClientID %>');
                tb = document.getElementById('<%= txtDoNotDisplay.ClientID %>');
            }
            else if (sender == 'DetailsViewNotIncluded') {
                selectionEl = document.getElementById('<%= lstTripsDetailsViewExclude.ClientID %>');
                tb = document.getElementById('<%= txtTripsDetailsViewExclude.ClientID %>');
            }
            else if (sender == 'DetailsViewIncluded') {
                selectionEl = document.getElementById('<%= lstTripsDetailsViewInclude.ClientID %>');
                tb = document.getElementById('<%= txtTripsDetailsViewInclude.ClientID %>');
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

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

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
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                            <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchMechanism('TripDefinition')" onsearch="SearchMechanism('TripDefinition')" runat="server" placeholder="Search"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstTrips" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstTrips_SelectedIndexChanged"></asp:ListBox>
                                    </div>
                                    <div class="col-3" runat="server" visible="false" id="divTripTypeSearch">
                                        <asp:TextBox ID="txtTripTypeSearch" onkeyup="SearchMechanism('TripTypeSearch')" onsearch="SearchMechanism('TripTypeSearch')" TextMode="Search" runat="server" placeholder="Search"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstTripTypeSearch" OnSelectedIndexChanged="lstTripTypeSearch_SelectedIndexChanged" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;"></asp:ListBox>
                                    </div>
                                    <div class="col-3" runat="server" visible="false" id="divPropertyGroupSearch">
                                        <asp:DropDownList ID="ddlPropertyGroupSearch" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Text="<%$Resources:ALL %>" Value="All"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:ACTIVE %>" Value="Active" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:INACTIVE %>" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtPropertyGroupSearch" onsearch="SearchMechanism('PropertyGroupSearch')" onkeyup="SearchMechanism('PropertyGroupSearch')" TextMode="Search" runat="server" placeholder="<%$Resources:SEARCH %>"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstPropertyGroupSearch" OnSelectedIndexChanged="lstPropertyGroupSearch_SelectedIndexChanged" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;"></asp:ListBox>
                                    </div>

                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row form-group">
                                                    <div class="col-10 col-md-10">
                                                        <ul class="nav nav-pills p-2">
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnTrip" runat="server" OnClick="btnTrip_Click" CssClass="nav-link active" Text="Trip" ToolTip="Trip" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnTripType" runat="server" OnClick="btnTrip_Click" CssClass="nav-link" Text="Trip Type" ToolTip="Trip Type" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnTripCriteria" runat="server" OnClick="btnTrip_Click" CssClass="nav-link" Text="Trip Criteria" ToolTip="Trip Criteria" />

                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnTripStart" runat="server" OnClick="btnTrip_Click" CssClass="nav-link" Text="Trip Start" ToolTip="Trip Start" />

                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnTripPropertyGroup" runat="server" OnClick="btnTrip_Click" CssClass="nav-link" Text="<%$Resources:PROPERTY_GROUPS %>" ToolTip="<%$Resources:PROPERTY_GROUPS %>" />

                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnTripViews" runat="server" OnClick="btnTrip_Click" CssClass="nav-link" Text="Trip Views" ToolTip="Trip Summary Views" />

                                                            </li>
                                                            <li class="nav-item">
                                                                     <asp:LinkButton ID="btnTripsDetailView" runat="server" OnClick="btnTrip_Click" CssClass="nav-link" Text="Trip Details Views" ToolTip="Trip Views" />
                                                            </li>
                                                        </ul>
                                                    </div>
                                                    <div class="col-2 col-md-2 txtAlignRT" style="margin-top: 10PX; position: relative">
                                                        <asp:LinkButton ID="btnAddTripDefinition" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add" OnClick="btnAddTripDefinition_Click">
                                            <i class="fa fa-plus"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlTrip" runat="server">
                                                    <div class="card-body" style="min-height: 500px;">
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblTripName" runat="server" Text='<%$Resources:TRIP_NAME%>'></asp:Label>
                                                                <asp:RequiredFieldValidator ValidationGroup="Save" ID="TrinNameError" ErrorMessage="*"
                                                                    ControlToValidate="txtTripName" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                                <asp:TextBox ID="txtTripName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblTripDescription" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>
                                                                <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="TripDescriptionError"
                                                                    ControlToValidate="txtTripDescription" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                                <asp:TextBox ID="txtTripDescription" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblTripType" runat="server" Text='<%$Resources:TRIP_TYPE %>'></asp:Label>
                                                                <asp:RequiredFieldValidator ValidationGroup="Save" ID="RequiredFieldValidator2" ErrorMessage="*"
                                                                    ControlToValidate="ddlTripType" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                                <asp:DropDownList ID="ddlTripType" CssClass="form-control form-control-sm" runat="server" AutoPostBack="true" ></asp:DropDownList>
                                                            </div>
                                                            <div class="col-3 col-md-3">
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblMaxDays" runat="server" Text='<%$Resources:MAX_DAYS %>'></asp:Label>
                                                                <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="MaxDaysError"
                                                                    ControlToValidate="txtMaxDays" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                                <asp:TextBox ID="txtMaxDays" CssClass="form-control form-control-sm" ClientIDMode="Static" TextMode="SingleLine" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblInactivity" runat="server" Text='<%$Resources:INACTIVITY_DAYS%>'></asp:Label>
                                                                <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="InactivityError"
                                                                    ControlToValidate="txtInactivity" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                                <asp:TextBox ID="txtInactivity" CssClass="form-control form-control-sm" ClientIDMode="Static" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-2 col-md-2">
                                                                <asp:Label ID="lblSortOrder" runat="server" Text='<%$Resources:SORT_ORDER %>'></asp:Label>
                                                                <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="SortError"
                                                                    ControlToValidate="txtSortOrder" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                                <asp:TextBox ID="txtSortOrder" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-4 col-md-4 mt-3">
                                                                <div class="row">
                                                                    <div class="col-4 col-md-4">
                                                                        <div class="form-check">
                                                                            <asp:CheckBox ID="chkActive" runat="server" Text='<%$Resources:ACTIVE %>'></asp:CheckBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col col-md">
                                                                        <div class="form-check">
                                                                            <asp:CheckBox ID="chkCloseTrip" Text='<%$Resources:CLOSE_TRIP%>' runat="server" />
                                                                    </div>
                                                                 </div>
                                                                   
                                                                </div>

                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkGamingDate" runat="server" Text='<%$Resources:USE_GAMING_DATE %>'></asp:CheckBox>
                                                                </div>

                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-12 col-md-12">
                                                                <asp:Label ID="lblProperty" runat="server" Text='<%$Resources:PROPERTY%>'></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row m-n3">

                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtNotIncludedTripProperties" onsearch="SearchMechanism('IncludedTripProperties')" onkeyup="SearchMechanism('IncludedTripProperties')" TextMode="Search" CssClass="form-control form-control-sm"
                                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstTripPropertiesNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>
                                                            <div class="col-2 col-md-2 pt-4">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddOneProperty" CommandArgument="TripProperty" OnCommand="imgAddOne_Command" runat="server" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddAllProperty" runat="server" CommandArgument="TripProperty" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveAllProperty" runat="server" CommandArgument="TripProperty" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveOneProperty" runat="server" CommandArgument="TripProperty" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtIncludedTripProperties" onsearch="SearchMechanism('NotIncludedTripProperties')" onkeyup="SearchMechanism('NotIncludedTripProperties')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstTripPropertiesIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblMessageGroup" ForeColor="Red" runat="server"></asp:Label>
                                                            </div>
                                                        </div>

                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlTripType" runat="server" Visible="false">
                                                    <div class="row">
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripTypeMain" runat="server" CssClass="GoLeft" > <%= Localize("TRIP_TYPE") %> <span style="color: red;"> *</span></asp:Label>                                                              
                                                            <asp:TextBox ID="txtTripTypeMain" CssClass="form-control form-control-sm" AutoPostBack="true" runat="server" OnTextChanged="txtTripTypeMain_TextChanged"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripTypeDescriptionMain" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>                                                            
                                                            <asp:TextBox ID="txtTripTypeDescriptionMain" CssClass="form-control form-control-sm" AutoPostBack="true" runat="server" OnTextChanged="txtTripTypeDescriptionMain_TextChanged" ></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblTripTypeErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlTripCriteria" runat="server" Visible="false">
                                                    <div class="row">
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripCriteriaTripName" runat="server" Text='<%$Resources:TRIP_NAME%>'></asp:Label>
                                                            <asp:TextBox ID="txtTripCriteriaTripName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripCriteriaTripDescription" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>
                                                            <asp:TextBox ID="txtTripCriteriaTripDescription" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripCriteriaTripType" runat="server" Text='<%$Resources:TRIP_TYPE %>'></asp:Label>
                                                            <asp:TextBox ID="txtTripCriteriaTripType" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label5" runat="server" Text="Country"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="pnlCountry" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtCountryNotIncluded" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" onsearch="SearchMechanism('CountryNotIncluded')" onkeyup="SearchMechanism('CountryNotIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstCountryNotIncuded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneCountry" runat="server" CommandArgument="Country" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllCountry" runat="server" CommandArgument="Country" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllCountry" runat="server" CommandArgument="Country" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneCountry" runat="server" CommandArgument="Country" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtCountryIncluded" onkeyup="SearchMechanism('CountryIncluded')" onsearch="SearchMechanism('CountryIncluded')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstCountryIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label6" runat="server" Text="State/Province"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="pnlState" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtStateNotIncluded" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" onsearch="SearchMechanism('StateNotIncluded')" onkeyup="SearchMechanism('StateNotIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstStateNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneState" runat="server" CommandArgument="State" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllState" runat="server" CommandArgument="State" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllState" runat="server" CommandArgument="State" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneState" runat="server" CommandArgument="State" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtStateIncluded" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" onsearch="SearchMechanism('StateIncluded')" onkeyup="SearchMechanism('StateIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstStateIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label7" runat="server" Text="County"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="pnlCounty" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtCountyNotIncluded" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" onsearch="SearchMechanism('CountyNotIncluded')" onkeyup="SearchMechanism('CountyNotIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstCountyNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneCounty" runat="server" CommandArgument="County" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllCounty" runat="server" CommandArgument="County" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllCounty" runat="server" CommandArgument="County" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneCounty" runat="server" CommandArgument="County" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtCountyIncluded" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" onsearch="SearchMechanism('CountyIncluded')" onkeyup="SearchMechanism('CountyIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstCountyIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label8" runat="server" Text="Zip/Postal Code"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="pnlZipCode" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtZipCodeNotIncluded" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" onsearch="SearchMechanism('ZipCodeNotIncluded')" onkeyup="SearchMechanism('ZipCodeNotIncluded')" runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstZipCodeNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneZipCode" runat="server" CommandArgument="ZipCode" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllZipCode" runat="server" CommandArgument="ZipCode" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllZipCode" runat="server" CommandArgument="ZipCode" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneZipCode" runat="server" CommandArgument="ZipCode" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtZipCodeIncluded" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" onsearch="SearchMechanism('ZipCodeIncluded')" onkeyup="SearchMechanism('ZipCodeIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstZipCodeIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlTripStart" runat="server" Visible="false">
                                                    <div class="row">
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripStartTripName" runat="server" Text='<%$Resources:TRIP_NAME%>'></asp:Label>
                                                            <asp:TextBox ID="txtTripStartTripName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripStartTripDescription" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>
                                                            <asp:TextBox ID="txtTripStartTripDescription" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripStartTripType" runat="server" Text='<%$Resources:TRIP_TYPE %>'></asp:Label>
                                                            <asp:TextBox ID="txtTripStartTripType" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label2" runat="server" Text="Does not start a Trip"></asp:Label>
                                                        </div>
                                                        <div class="form-group col-2 col-md-2">
                                                        </div>
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label3" runat="server" Text="Starts a Trip"></asp:Label>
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
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label1" runat="server" Text="Not included adjustment Buckets"></asp:Label>
                                                        </div>
                                                        <div class="form-group col-2 col-md-2">
                                                        </div>
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="Label4" runat="server" Text="Included adjustment Buckets"></asp:Label>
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
                                                <asp:Panel ID="pnlTripPropertyGroup" runat="server" Visible="false">
                                                    <div class="row">
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblPropertyGroupName" runat="server"> <%= Localize("GROUP_NAME") %> <span style="color: red;"> *</span></asp:Label>
                                                            <asp:TextBox ID="txtPropertyGroupName" MaxLength="50" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblPropertyGroupDescription" runat="server" Text="<%$Resources:DESCRIPTION %>"></asp:Label>
                                                            <asp:TextBox ID="txtPropertyGroupDescription" MaxLength="50" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3 p-4">
                                                            <asp:Label ID="lblDummyLabel" runat="server"></asp:Label>
                                                            <asp:CheckBox ID="chkPropertyGroupActive" runat="server" Text="<%$Resources:ACTIVE %>"></asp:CheckBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="lblPropertyGroupExclude" runat="server" Text="<%$Resources:EXCLUDE %>"></asp:Label>
                                                        </div>
                                                        <div class="form-group col-2 col-md-2">
                                                        </div>
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="lblPropertyGroupInclude" runat="server" ><%= Localize("INCLUDE") %> <span style="color: red;"> *</span></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtPropertyGroupsExclude" TextMode="Search" onsearch="SearchMechanism('PropertyGroupsNotIncluded')" onkeyup="SearchMechanism('PropertyGroupsNotIncluded')" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstPropertyGroupsExclude" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOnePropertyGroup" CommandArgument="PropertyGroups" OnCommand="imgAddOne_Command" runat="server" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllPropertyGroup" runat="server" CommandArgument="PropertyGroups" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllPropertyGroup" runat="server" CommandArgument="PropertyGroups" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOnePropertyGroup" runat="server" CommandArgument="PropertyGroups" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtPropertyGroupsInclude" onkeyup="SearchMechanism('PropertyGroupsIncluded')" onsearch="SearchMechanism('PropertyGroupsIncluded')" TextMode="<%$Resources:SEARCH %>" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstPropertyGroupsInclude" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblTripPropertyGroupErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlTripViews" runat="server" Visible="false">
                                                    <div class="row">
                                                        <div class="col-12 col-md-12">
                                                            <asp:Label ID="lblComparisionPeriods" Font-Bold="true" runat="server" Text="<%$Resources:COMPARISON_PERIODS %>"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblTripViewsProperty" runat="server" Text="Property"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                                        </div>

                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblTripViewsRatingType" runat="server" Text="Rating Type"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                                 <asp:ListBox ID="ddlRatingType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                                       
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod1" runat="server" Text="<%$Resources:PERIOD_1 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod1" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                         <div class="col-3 col-md-3" id="divPeriod1" runat="server">
                                                            <asp:TextBox ID="txtPeriod1" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod11" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="startDate1" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate1" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate1" />
                                                                    <div class="input-group-append" data-target="#startDate1" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod12" runat="server">
                                                            <div >
                                                                <div class="input-group date datePicker" id="endDate1" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate1" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate1" />
                                                                    <div class="input-group-append" data-target="#endDate1" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                       
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod2" runat="server" Text="<%$Resources:PERIOD_2 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod2" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod2" runat="server">
                                                            <asp:TextBox ID="txtPeriod2" onkeypress="return isNumberKey(event)" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod21" runat="server">
                                                            <div >
                                                                <div class="input-group date datePicker" id="startDate2" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate2" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate2" />
                                                                    <div class="input-group-append" data-target="#startDate2" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod22" runat="server">
                                                            <div >
                                                                <div class="input-group date datePicker" id="endDate2" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate2" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate2" />
                                                                    <div class="input-group-append" data-target="#endDate2" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod3" runat="server" Text="<%$Resources:PERIOD_3 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod3" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod3"  runat="server">
                                                            <asp:TextBox ID="txtPeriod3" onkeypress="return isNumberKey(event)" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod31" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="startDate3" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate3" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate3" />
                                                                    <div class="input-group-append" data-target="#startDate3" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod32" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="endDate3" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate3" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate3" />
                                                                    <div class="input-group-append" data-target="#endDate3" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod4" runat="server" Text="<%$Resources:PERIOD_4 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod4" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod4" runat="server">
                                                            <asp:TextBox ID="txtPeriod4" onkeypress="return isNumberKey(event)" CssClass="form-control form-control-sm" runat="server" ></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod41" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="startDate4" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate4" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate4" />
                                                                    <div class="input-group-append" data-target="#startDate4" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod42" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="endDate4" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate4" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate4" />
                                                                    <div class="input-group-append" data-target="#endDate4" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod5" runat="server" Text="<%$Resources:PERIOD_5 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod5" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod5" runat="server">
                                                            <asp:TextBox ID="txtPeriod5" onkeypress="return isNumberKey(event)" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod51" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="startDate5" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate5" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate5" />
                                                                    <div class="input-group-append" data-target="#startDate5" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                       </div>
                                                        <div class="col-2 col-md-2" id="divPeriod52" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="endDate5" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate5" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate5" />
                                                                    <div class="input-group-append" data-target="#endDate5" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod6" runat="server" Text="<%$Resources:PERIOD_6 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod6" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                         <div class="col-3 col-md-3" id="divPeriod6" runat="server">
                                                            <asp:TextBox ID="txtPeriod6" onkeypress="return isNumberKey(event)" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod61" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="startDate6" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate6" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate6" />
                                                                    <div class="input-group-append" data-target="#startDate6" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod62" runat="server">
                                                            <div>
                                                                <div class="input-group date datePicker" id="endDate6" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate6" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate6" />
                                                                    <div class="input-group-append" data-target="#endDate6" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-12 col-md-12">
                                                            <asp:Label ID="lblTripData" runat="server" Text="<%$Resources:TRIP_DATA %>" Font-Bold="true"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="lblDoNotDisplay" runat="server" Text="<%$Resources:DO_NOT_DISPLAY %>"></asp:Label>
                                                        </div>
                                                        <div class="form-group col-2 col-md-2">
                                                        </div>
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="lblDisplay" runat="server" Text="<%$Resources:DISPLAY %>"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtDoNotDisplay" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" onsearch="SearchMechanism('TripViewsNotIncluded')" onkeyup="SearchMechanism('TripViewsNotIncluded')" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstDoNotDisplay" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>
                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtDisplay" onsearch="SearchMechanism('TripViewsIncluded')" onkeyup="SearchMechanism('TripViewsIncluded')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstDisplay" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                        <div class="col-2 col-md-2">
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="lnkMoveTripsSummaryUp" CssClass="btn btn-sm" OnClick="btnExtUp_Click">
                                                        <i class="fa fa-2x fa-chevron-circle-up text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="lnkMoveTripsSummaryDown" CssClass="btn btn-sm" OnClick="btnExtDown_Click">
                                                            <i class="fa fa-che fa-2x fa-chevron-circle-down text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                         <div class="row form-group ml-4">
                                                        <div class="col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblTripViewsError" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlTripDetailsView" runat="server" Visible="false">
                                                      <div class="row">
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="lblTripsDetailsViewExclude" runat="server" Text="Do Not Display"></asp:Label>
                                                        </div>
                                                        <div class="form-group col-2 col-md-2">
                                                        </div>
                                                        <div class="form-group col-5 col-md-5">
                                                            <asp:Label ID="lblTripsDetailsViewInclude" runat="server" Text="Display"></asp:Label>
                                                        </div>
                                                    </div>
                                                      <div class="row">
                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtTripsDetailsViewExclude" TextMode="Search" onsearch="SearchMechanism('DetailsViewNotIncluded')" onkeyup="SearchMechanism('DetailsViewNotIncluded')" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstTripsDetailsViewExclude" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="lnkTripsDetailsViewAddOne" CommandArgument="DetailsView" OnCommand="imgAddOne_Command" runat="server" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="lnkTripsDetailsViewAddAll" runat="server" CommandArgument="DetailsView" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="lnkTripsDetailsViewRemoveAll" runat="server" CommandArgument="DetailsView" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="lnkTripsDetailsViewRemoveOne" runat="server" CommandArgument="DetailsView" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtTripsDetailsViewInclude" onkeyup="SearchMechanism('DetailsViewIncluded')" onsearch="SearchMechanism('DetailsViewIncluded')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstTripsDetailsViewInclude" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                         <div class="col-2 col-md-2">
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="lnkMoveTripDetailsUp"  CssClass="btn btn-sm" OnClick="btnExtUp_Click">
                                                        <i class="fa fa-2x fa-chevron-circle-up text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="lnkMoveTripDetailsDown"  CssClass="btn btn-sm" OnClick="btnExtDown_Click">
                                                            <i class="fa fa-che fa-2x fa-chevron-circle-down text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblTripDetailsViewError" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>


                        <asp:HiddenField ID="hidID" runat="server" />
                        <asp:HiddenField ID="hidActiveFilter" runat="server" />
                        <asp:HiddenField ID="hidGroupName" runat="server" />
                        <asp:HiddenField ID="hidbtnAdd" runat="server" />
                        <asp:HiddenField ID="hdnSelectedBucket" runat="server" Value="" />

                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>      

                    </ContentTemplate>

                    <%--<Triggers> 
    <asp:PostBackTrigger ControlID="btnTripCriteria" />
    <asp:PostBackTrigger ControlID="btnTripType" />
    <asp:PostBackTrigger ControlID="btnTripStart" />
    <asp:PostBackTrigger ControlID="btnTripPropertyGroup"/>
     <asp:PostBackTrigger ControlID="btnTrip" />
    <asp:PostBackTrigger ControlID="btnTripViews" />

</Triggers>--%>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%= Localize("MANAGE_TRIP_DEFINITIONS") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span> <%=Localize("CONTINUE_TEXT") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn small btn-secondary" OnClick="btnDialogCancel_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="btn small btn-primary" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%--Modal for Reinstating--%>
    <div class="bootstrap-iso">
        <div id="ViewReinstatingModal" class="modal fade border-success modal-lg" role="dialog" style="margin-left: 650px; margin-top: 100px;">
            <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                <div class="modal-content" style="width: 400px; height: 220px;">
                    <div class="modal-header alert-danger" style="font-size: small">
                        <h6 class="modal-title font-weight-bold text-dark"></h6>
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                    <div class="modal-body">
                        <div>
                            <div class="row">
                                <div class="col">
                                    <asp:Label ID="lblMessage" Font-Size="Small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row pt-6">
                                <div class="col" style="margin-top: 40px; margin-left: 130px;">
                                    <asp:Button ID="btnCancelMessage" Font-Size="Small" Width="100px" Height="40px" CssClass="btn btn-danger" runat="server" Text='<%$Resources:OK %>' OnClick="btnCancelMessage_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divAlertPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title">Warning</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="form-group col-12 col-md-12 text-center">
                            <asp:Label ID="MessageLabel" runat="server" ForeColor="Red" Text="Inactivity Days value should not be greater than Max # of days in a Trip."></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <button id="btnClose" value="OK" class="btn btn-sm btn-info" data-dismiss="modal">OK</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">

        function RenderMultiSelectDropDown() {

            $('#<%=ddlProperty.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
                nonSelectedText: '----Select Property----',
                nSelectedText: 'selected',
                allSelectedText: 'All Properties',
                selectAllText: 'Select all'
            });

            $('#<%=ddlRatingType.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown rating*/
                nonSelectedText: '----Select Rating----',
                nSelectedText: 'selected',
                allSelectedText: 'All Rating Types',
                selectAllText: 'Select all'
            });
        }

        $(document).ready(function () {
           RenderMultiSelectDropDown();
            $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');
            $("#<%=ddlRatingType.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDown();
                ToggleCard('true');
            });
        });


        $(document).ready(function () {
            Sys.Application.add_load(function () {
                // keep ur code here 
                $("#txtInactivity").change(function () {
                    var InactivityDays = $("#txtInactivity").val();

                    var maxDays = $("#txtMaxDays").val();

                    if (parseInt(InactivityDays) > parseInt(maxDays)) {
                        $("#txtInactivity").val("");
                        LaunchAlertPopUp();
                    }
                });
            });
        });

        function LaunchAlertPopUp() {
            $("#divAlertPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        };

    </script>
</asp:Content>
