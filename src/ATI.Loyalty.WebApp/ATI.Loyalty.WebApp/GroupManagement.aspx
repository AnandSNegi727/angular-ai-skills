<%@ Page Language="C#" Title="Group Management" Async="true" UICulture="auto" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" Culture="auto" CodeBehind="GroupManagement.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupManagement" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igE" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="igL" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="igLs" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="igG" %>

<asp:Content ID="GroupManagementHeader" runat="server" ContentPlaceHolderID="head">
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <%--Style sheets--%>
    <style type="text/css">
        .header {
            padding: 10px 16px !important;
            background: #555;
            color: #f1f1f1;
        }

        .sticky {
            position: fixed !important;
            top: 0;
            width: 100%;
        }

            .sticky + .contentBody {
                padding-top: 102px;
            }

        .multiselect-container {
            width: 100% !important;
        }

        textarea {
            resize: none !important;
        }

        .day {
            background-image: none !important;
        }

        .dateStyle {
            margin-left: -1% !important;
        }

        .bootstrap-iso .text-left {
            text-align: left !important;
        }

        .multiselect-selected-text {
            font-size: .875rem !important;
        }

        .cal {
            background-color: #e9ecef;
            border: 1px solid #ced4da;
            border-radius: .25rem;
            margin-left: -28px !important;
            z-index: 100;
        }

        .text-left {
            text-align: left !important;
        }
    </style>
    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
        });
    </script>
    <script type="text/javascript">        
        <%--function DisableCopyButton() {
            document.getElementById('<%= btnCopy.ClientID%>').style.display = 'none';
        }--%>       

    </script>
</asp:Content>

<asp:Content ID="GroupManagementBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("GROUP_MANAGEMENT_TITLE") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="pnlUpdteGroupMgmtLst" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlGroupMgmt" runat="server" Width="100%">
                            <div class="card">
                                <div class="card-header" style="margin-top: 0">
                                    <div class="row form-group">
                                        <div class="col-10 col-md-10">
                                            <ul class="nav nav-pills ml-auto p-2">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnGroups" runat="server" OnClick="groupsTab_OnClick" CssClass="nav-link active" Text="<%# Localize("Groups") %>" ToolTip="<%# Localize("Groups") %>" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnMasterOptions" runat="server" OnClick="masterOptionTab_OnClick" CssClass="nav-link" Text="<%# Localize("MasterOptions") %>" ToolTip="<%# Localize("MasterOptions") %>" />
                                                </li>
                                            </ul>
                                        </div>
                                        <div class="col-1 col-md-1 offset-md-1" style="margin-top: 10PX; position: relative; text-align: right;">
                                            <asp:LinkButton ID="btnAddGroup" OnClick="btnAddGroup_Click" runat="server" Enabled="false" CssClass="btn btn-tool bg-info" ToolTip="<%# Localize("AddGroup") %>">
                                                        <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="card-body">
                                            <asp:Panel ID="pnlGroupSearch" Width="100%" runat="server">
                                                <uc1:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" />
                                                <div class="col-1 col-md-1 offset-md-1" style="margin-top: 10PX; position: relative; text-align: right;">
                                                    <asp:LinkButton ID="btnCopyGroups" Enabled="false" OnClick="btnCopyGroups_Click" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%# Localize("CopyGroups") %>"/>
                                                    <asp:LinkButton ID="btnViewGroups" Enabled="false" OnClick="btnViewGroups_Click" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%# Localize("ViewGroups") %>"/>                                                    
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <uc:Message runat="server" ID="CommonPopup" OnCancel="CancelGroupManagement" Visible="false" />
                        <%--<asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>--%>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</asp:Content>
