<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripCriteriaSetup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageTripCreteriaSetup" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true">
                                            <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                            <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchMechanism('TripDefinition')" onsearch="SearchMechanism('TripDefinition')" runat="server" placeholder="Search"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstTrips" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;"></asp:ListBox>
                                    </div>
                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row form-group">
                                                    <uc1:uc_managetriptabs runat="server" id="uc_ManageTripTabs" />
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                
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
<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">
</asp:Content>
