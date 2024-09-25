<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="TripViewsConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.TripViewsConfiguration" %>

<%@ Register Src="~/UserControls/uc_ComparisonPeriods.ascx" TagName="ucComparisonPeriods" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_TripDataPoints.ascx" TagName="ucTripDataPoints" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="ManageTripViewsConfiguration" ContentPlaceHolderID="head" runat="server">
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />


    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("MANAGETRIPDEFINITIONS")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updTripViews" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlTripViewsMain" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <uc1:uc_ManageTripTabs runat="server" ID="uc_ManageTripTabs" />
                                                </div>
                                            </div>
                                            <asp:Panel runat="server" ID="pnlTripSummaryConfiguration" CssClass="clear">
                                                <div class="card-body">
                                                    <div class="row form-group">
                                                        <div class="col-12 col-md-12">
                                                            <div id="divPeriods" runat="server">
                                                                <uc1:ucComparisonPeriods ID="ucComparisonPeriods" TripPrdAttributeType="S" runat="server" />
                                                            </div>
                                                        </div>
                                                        <div class="col-12 col-md-12">
                                                            <div id="divDataPoints" runat="server">
                                                                <uc1:ucTripDataPoints ID="ucTripDataPoints" TripDataPointType="S" runat="server" />
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row form-group" id="divMessage" runat="server">
                                                        <div class="col col-md text-center">
                                                            <asp:Label runat="server" ID="lblMessage"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global,CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClientClick="window.location.reload(true)"/>
                                                <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global,SAVE %>" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info" />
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
