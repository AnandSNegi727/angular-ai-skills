<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="TripPropertyGroup.aspx.cs" Inherits="ATI.Loyalty.WebApp.TripPropertyGroup" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
     <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />
    <script  type="text/javascript">
        function SearchMechanism(sender) {
            var selectionEl;
            var tb;
            if (sender == 'PropertyGroupsIncluded') {
                selectionEl = document.getElementById('<%= lstPropertyGroupsInclude.ClientID %>');
                 tb = document.getElementById('<%= txtPropertyGroupsInclude.ClientID %>');
            }
            else if (sender == 'PropertyGroupsNotIncluded') {
                selectionEl = document.getElementById('<%= lstPropertyGroupsExclude.ClientID %>');
                 tb = document.getElementById('<%= txtPropertyGroupsExclude.ClientID %>');
            }
            else if (sender == 'PropertyGroupSearch') {
                selectionEl = document.getElementById('<%= lstPropertyGroupSearch.ClientID %>');
                tb = document.getElementById('<%= txtPropertyGroupSearch.ClientID %>');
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
        }
    </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("MANAGE_TRIP_DEFINITION") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updTrpPropertyGroup" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageTrip" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-3" runat="server" id="divPropertyGroupSearch">
                                        <asp:DropDownList ID="ddlPropertyGroupSearch" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                            <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtPropertyGroupSearch" onsearch="SearchMechanism('PropertyGroupSearch')" onkeyup="SearchMechanism('PropertyGroupSearch')" TextMode="Search" runat="server" placeholder="<%$Resources:SEARCH %>"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstPropertyGroupSearch" OnSelectedIndexChanged="lstPropertyGroupSearch_SelectedIndexChanged" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;"></asp:ListBox>
                                    </div>
                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-10 col-md-10">
                                                        <uc1:uc_ManageTripTabs runat="server" ID="uc_ManageTripTabs" />
                                                    </div>
                                                    <div class="col-2 col-md-2 txtAlignRT" style="margin-top: 10PX; position: relative">
                                                        <asp:LinkButton ID="btnAddTripDefinition" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add" OnClick="btnAddTripDefinition_Click">
                                                      <i class="fa fa-plus"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlTripPropertyGroup" runat="server">
                                                    <div class="row">
                                                        <div class="form-group col-3 col-md-3">
                                                            <asp:Label ID="lblPropertyGroupName" runat="server"> <%= Localize("GROUP_NAME")%> <span style="color: red;"> *</span></asp:Label>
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
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="lblPropertyGroupExclude" runat="server" Text="<%$Resources:EXCLUDE %>"></asp:Label>
                                                        </div>
                                                        <div class="col-2 col-md-2">
                                                        </div>
                                                        <div class="col-5 col-md-5">
                                                            <asp:Label ID="lblPropertyGroupInclude" runat="server"><%= Localize("INCLUDE")%><span style="color: red;"> *</span></asp:Label>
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
                                                            <asp:TextBox ID="txtPropertyGroupsInclude" onkeyup="SearchMechanism('PropertyGroupsIncluded')" onsearch="SearchMechanism('PropertyGroupsIncluded')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" placeholder="<%$Resources:SEARCH %>"></asp:TextBox>
                                                            <asp:ListBox ID="lstPropertyGroupsInclude" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblTripPropertyGroupErrorMessage" Visible="true" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info" />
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
