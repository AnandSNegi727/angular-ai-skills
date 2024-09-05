<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripCriteriaSetup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageTripCriteriaSetup" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("MANAGE_TRIP_DEFINITIONS")%></h3>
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
                                            <asp:ListItem Text="Active" Value="Active" Selected="true" ></asp:ListItem>
                                            <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchMechanism('TripDefinition')" onsearch="SearchMechanism('TripDefinition')" runat="server" placeholder="<%$Resources:SEARCH %>"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstTrips" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstTrips_SelectedIndexChanged"></asp:ListBox>
                                    </div>
                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <uc1:uc_managetriptabs runat="server" id="uc_ManageTripTabs" />
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlTripCriteria" runat="server">
                                                    <div class="row">
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripCriteriaTripName" runat="server" Text='<%$Resources:TRIP_NAME%>'></asp:Label>
                                                            <asp:TextBox ID="txtTripCriteriaTripName" Readonly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripCriteriaTripDescription" runat="server" Text='<%$Resources:TRIP_DESCRIPTION%>'></asp:Label>
                                                            <asp:TextBox ID="txtTripCriteriaTripDescription" Readonly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblTripCriteriaTripType" runat="server" Text='<%$Resources:TRIP_TYPE%>'></asp:Label>
                                                            <asp:TextBox ID="txtTripCriteriaTripType" Readonly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>  
                                                    
                                                    <asp:Panel ID="pnlCountry" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                          <asp:Label ID="countryLbl" runat="server" Text="<%$Resources:COUNTRY%>"></asp:Label>  
                                                           <asp:DropDownList ID="ddlcountry" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable m-2" OnSelectedIndexChanged="ddlcountry_SelectedIndexChanged">
                                                           </asp:DropDownList> 
                                                        </div>                                                        
                                                    </asp:Panel>

                                                    <div class="row pt-2" style="margin-top: 10px">
                                                        <div class="col-5 col-md-5 " >
                                                            <asp:Label ID="Label6" runat="server" Text="<%$Resources:STATE%>"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="pnlState" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">                                                            
                                                            <asp:TextBox ID="txtStateNotIncluded" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" onsearch="SearchMechanism('StateNotIncluded')" onkeyup="SearchMechanism('StateNotIncluded')" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstStateNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" OnSelectedIndexChanged="lstStateNotIncluded_SelectedIndexChanged" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneState" runat="server" CommandArgument="State" OnClick="btnAddOne_Click" ToolTip="<%$Resources:INCLUDE%>" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>                                                            
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneState" runat="server" CommandArgument="State" OnClick="btnRemoveOne_Click" ToolTip="<%$Resources:EXCLUDE%>" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">                                                            
                                                            <asp:TextBox ID="txtStateIncluded" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" onsearch="SearchMechanism('StateIncluded')" onkeyup="SearchMechanism('StateIncluded')" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstStateIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                   
                                                      <div class="row pt-2" style="margin-top: 10px">
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="Label1" runat="server" Text="<%$Resources:CITY%>"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <asp:Panel ID="pnlCity" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">                                                           
                                                            <asp:TextBox ID="txtCityNotIncluded" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" onsearch="SearchMechanism('CityNotIncluded')" onkeyup="SearchMechanism('CityNotIncluded')" runat="server" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstCityNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneCity" runat="server" CommandArgument="City" OnClick="btnAddOne_Click" ToolTip="<%$Resources:INCLUDE%>" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllCity" runat="server" CommandArgument="City" OnClick="btnAddAll_Click" ToolTip="<%$Resources:INCLUDE_ALL%>" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllCity" runat="server" CommandArgument="City" OnClick="btnRemoveAll_Click"   ToolTip="<%$Resources:EXCLUDE_ALL %>" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneCity" runat="server" CommandArgument="City" OnClick="btnRemoveOne_Click" ToolTip="<%$Resources:EXCLUDE %>" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">                                                           
                                                            <asp:TextBox ID="txtCityIncluded" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" onsearch="SearchMechanism('CityIncluded')" onkeyup="SearchMechanism('CityIncluded')" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstCityIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>                                                      

                                                    </asp:Panel>                                                   

                                                     <div class="row" >
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblTripCriteriaErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                            </div>
                                                        </div>

                                                </asp:Panel>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CANCEL%>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnSave" runat="server" Text="<%$Resources:SAVE%>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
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

<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript">

        function SearchMechanism(sender) {
            var selectionEl;
            var tb;
            if (sender == 'TripDefinition') {
                selectionEl = document.getElementById('<%= lstTrips.ClientID %>');
                tb = document.getElementById('<%= txtFilter.ClientID %>');
            }
            else if (sender == 'StateNotIncluded') {
                selectionEl = document.getElementById('<%= lstStateNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtStateNotIncluded.ClientID %>');
            }
            else if (sender == 'StateIncluded') {
                selectionEl = document.getElementById('<%= lstStateIncluded.ClientID %>');
                tb = document.getElementById('<%= txtStateIncluded.ClientID %>');
            }            
            else if (sender == 'CityNotIncluded') {
                selectionEl = document.getElementById('<%= lstCityNotIncluded.ClientID %>');
                tb = document.getElementById('<%= txtCityNotIncluded.ClientID %>');
            }
            else if (sender == 'CityIncluded') {
                selectionEl = document.getElementById('<%= lstCityIncluded.ClientID %>');
                tb = document.getElementById('<%= txtCityIncluded.ClientID %>');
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
                $(this).attr('title', text);
                text = text.toLowerCase();
                var matchedData = text.indexOf(str) >= 0 ? text : null;
                return matchedData;
            });
            $el.empty().append(newOptions);
        };

    </script> 
</asp:Content>
