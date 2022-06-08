<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="TripViewsConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.TripViewsConfiguration" %>
<%@ Register Src="~/UserControls/uc_ComparisonPeriods.ascx" TagName="ucComparisonPeriods" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_TripDataPoints.ascx" TagName="ucTripDataPoints" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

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
                    <h3 class="card-title">Manage Trip Definition</h3>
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
                                                <div class="row form-group">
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
                                            </div>
                                            </asp:Panel>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click"/>
                                                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info"/>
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
            <div class="ig-dialog openpopup" id="PopUpSpyderDiv" runat="server" style="overflow: auto;">
                <ig:WebDialogWindow ID="wdwNotificationSpyder" runat="server" Modal="True" Width="600px" Moveable="false"
                    WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight" Style="position: fixed !important;">
                    <ContentPane>
                        <Template>
                            <asp:Panel ID="Panel3" runat="server">
                                <div class="clear" style="text-align: center; margin-top: 80px;">
                                    <asp:Label runat="server" ID="Label3" CssClass="clear" Width="450" ForeColor="Red" Style="font-family: Arial"></asp:Label>
                                </div>
                                <div style="height: 185px; padding-left: 78px; padding-top: 50px;">
                                    <div class="clear" style="height: 110px; width: 430px; border: 1px solid black; overflow: auto; background-color: #fff; text-align: justify">
                                        <asp:Label ID="lblSpyderMessage" runat="server" Style="padding: 10px; display: block; font-family: Arial;"></asp:Label>
                                    </div>
                                </div>
                                <asp:Button runat="server" ID="btnOKSypder" CssClass="GoRight btn large-btn" Style="margin-right: 10px;"
                                    Text="OK" OnClientClick="return HideDialogSpyder();" OnClick="btnOKSypder_Click"/>
                            </asp:Panel>
                        </Template>
                    </ContentPane>
                    <Header CaptionText="Notification">
                    </Header>
                    <AutoPostBackFlags WindowStateChange="On" />
                </ig:WebDialogWindow>
            </div>
        </div>
    </div>
    <script type="text/ecmascript">

        function HideDialogSpyder() {
            var dialogWindow = $find('<%=wdwNotificationSpyder.ClientID%>');
            dialogWindow.hide();
            return false;
        }

</script>
</asp:Content>