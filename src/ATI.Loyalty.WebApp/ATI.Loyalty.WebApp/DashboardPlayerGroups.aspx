<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="DashboardPlayerGroups.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashboardPlayerGroups" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="ucGSV" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="JS/jquery.min.js" type="text/javascript"> </script>
     <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />



<link href="Themes\plugins\bootstrap-switch\css\bootstrap2\bootstrap-switch.css" rel="stylesheet" />
<link href="Themes\plugins\bootstrap-switch\css\bootstrap3\bootstrap-switch.css" rel="stylesheet" />
<link href="Themes\dist\css\alt\adminlte.plugins.css" rel="stylesheet" />

</asp:Content>
<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
    <asp:UpdatePanel runat="server" ID="upDashboardGroup" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("PLAYER_GROUPS") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <div class="card-body">

                            <asp:Panel ID="pnlPlayerGroup" Width="100%" runat="server" Visible="false">
                                 <div class="row align-items-center p-1">
                                     <div class="col-1"></div>
                                     <div class="col-2 text-left">
                                         <div class="bootstrap-switch-on bootstrap-switch bootstrap-switch-wrapper bootstrap-switch-animate" style="width: 86px;">
                                             <div class="bootstrap-switch-container" style="width: 126px; margin-left: 0px;">
                                                 <span class="bootstrap-switch-handle-on bootstrap-switch-primary">ON</span>
                                                 <span class="bootstrap-switch-label">&nbsp;</span>
                                                 <span class="bootstrap-switch-handle-off bootstrap-switch-default">OFF</span>
                                                 <input type="checkbox" name="my-checkbox" checked="">
                                             </div>
                                         </div>
                                      </div>
                                     <div class="col-1 col-md-1 col-sm-1 text-left">
                                        <asp:Button ID="btnSearchAssignedOffer" Text="<%$Resources:SEARCH %>" runat="server" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnSearchAssignedOffer_Click" />
                                    </div>
                                    <div class="col text-right">
                                        <asp:Button ID="btnAddActiveGroup" runat="server" OnClientClick="ShowProgress();" Text="<%$Resources:ADD_ACTIVE_GROUP %>" CssClass="btn btn-sm btn-info" OnClick="btnAddActiveGroup_Click" />
                                    </div>
                                </div>

                                <div class="row p-1">
                                    <div id="dvPlayerGroups" class="table-responsive p-0 gridview">
                                        
                                    </div>
                                </div>
                                 <div class="row justify-content-center">
                                    <div class="col-12 align-self-center">
                                       <asp:Label ID="lblRemoveErrorMessage" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row pt-2 text-right">
                                    <div class="col-12">
                                        <asp:Button ID="btnRemovePlayerGroup" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-danger" runat="server" OnClick="btnRemovePlayerGroup_Click"
                                            Text="<%$Resources:DELETE_GROUP %>" Width="140px" Font-Size="Small" />
                                    </div>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="pnlGroups" runat="server">
                                <ucGSV:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" 
                                                        CheckBoxVisible="false" PageSize="10"
                                                        PositiveActionVisible="false" StatusVisible="true" StatusEnabled="false" StatusDataColumnVisible="true" 
                                                        DownloadVisible="false"  IsLandingPage="true" IncludeExpiredGroups="false" ActionHeaderVisible="false" 
                                                        OnSelectedIndexChanged="grid_GroupList_SelectedIndexChanged"/>
                                <div class="row">
                                    <div class="col-7 align-self-center text-right">
                                       <asp:Label ID="lblAddErrorMessage" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-5 text-right">
                                        <asp:Button ID="btnAddToGroup" CssClass="btn btn-sm btn-info" runat="server" Font-Size="Small"
                                            OnClick="btnAddToGroup_Click" OnClientClick="DisableAddButton();ShowProgress();" Text="<%$Resources:ASSIGN_PLAYER_GROUP %>" />
                                        <asp:Button ID="btnCancel" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-secondary" runat="server"
                                            OnClick="btnCancel_Click" Text="<%$Resources:RETURN_PLAYER_GROUP %>" Font-Size="Small" />
                                    </div>
                                </div>                                
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>

            <asp:HiddenField runat="server" ID="hdnSelectedGroupId" Value="0" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">
</asp:Content>
