<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerAssignment.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerAssignment" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript">
        function CallPopUp(Title) {
            switch (Title) {
                case 'BROWSE':
                    //parent.idHideDialog1.click();
                    //parent.idBrowseFile.click();
                    parent.showModelPopup('Browse File', 'BrowseFile.aspx?Child=0&Parent=CorporateReward', '', '', '', '100px');
                    break;
                case 'ADD':
                    //parent.idHideDialogBox.click();
                    //parent.idAddFile.click();
                    parent.showModelPopup('Player Search', 'CorporateRewardPlayerSearch.aspx?Child=0', '', '', '', '500px');
                    break;
                case 'VIEWPLAYER':
                    //parent.idHideDialogBox.click();
                    //parent.idViewPlayer.click();
                    parent.showModelPopup('Player Assignment', 'PlayerAssignmentPopUp.aspx?Child=0', '', '', '', '400px');
                    break;
            }
        }

        function StopParent() {
            parent.idStopTimer.click();
        }

        function startProgressBar() {
            parent.idProgressShow.click();
        }

    </script>
    <style type="text/css">
        .cellClass {
            border: none !important;
        }

        .columnStyle {
            text-overflow: ellipsis;
            white-space: nowrap;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-header">
                    <ul class="card-title nav nav-pills">
                        <li class="nav-item">
                            <asp:LinkButton ID="btnUploadPlayerAssignment" runat="server" CssClass="btn btn-sm btn-success" OnClientClick="startProgressBar();" Text="Upload List" OnClick="btnUploadPlayerAssignmentList_Click" />
                        </li>
                    </ul>

                    <div class="card-tools">
                        <asp:LinkButton ID="btnAddPlayerAssignment" runat="server" CssClass="btn btn-tool bg-info mt-0" OnClientClick="startProgressBar();" ToolTip="Add Player Assignment" OnClick="btnAddPlayerAssignment_Click">
                                            <i class="fa fa-plus"></i>     
                        </asp:LinkButton>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <asp:UpdatePanel ID="pnlCorporateReward" runat="server" Width="99%" Height="480px">
                                <ContentTemplate>
                                    <ig:WebDataGrid ID="PlayerAssignmentGrid" runat="server" Width="99%" Height="480px"
                                        border="1" ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                        autogeneratebands="False" AutoGenerateColumns="False" EnableDataViewState="True" OnPageIndexChanged="PlayerAssignmentGrid_PageIndexChanged" OnDataFiltered="PlayerAssignmentGrid_DataFiltered">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="FIRSTNAME" Key="FIRSTNAME" Width="40%">
                                                <Header Text="Player Name"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="UniversalPlayerId" Key="UniversalPlayerId" Width="30%">
                                                <Header Text="Player ID"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="IsEarner" Key="IsEarner" Width="20%">
                                                <Header Text="Earner?"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="IsRedeemer" Key="IsRedeemer" Width="20%">
                                                <Header Text="Redeemer?"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="PropertyName" Hidden="true" Key="PropertyName" Width="45%">
                                                <Header Text="Redemption Location"></Header>
                                            </ig:BoundDataField>
                                            <ig:TemplateDataField Key="Edit" Width="6%">
                                                <ItemTemplate>
                                                    <asp:ImageButton ID="btnEditPlayerAssignment" runat="server" OnClientClick="startProgressBar();" ImageUrl="~/Images/buttonEdit.png"
                                                        OnClick="btnEditPlayerAssignment_Click" />
                                                </ItemTemplate>
                                                <Header></Header>
                                            </ig:TemplateDataField>
                                        </Columns>
                                        <Behaviors>
                                            <ig:Sorting>
                                            </ig:Sorting>
                                            <ig:Activation Enabled="true" />
                                            <ig:Filtering EnableInheritance="True">
                                            </ig:Filtering>
                                            <ig:Paging PageSize="10">
                                            </ig:Paging>
                                            <ig:Selection CellClickAction="Row" SelectedCellCssClass="cellClass" Enabled="True"
                                                RowSelectType="Single" CellSelectType="None">
                                            </ig:Selection>
                                            <ig:ColumnResizing Enabled="true">
                                            </ig:ColumnResizing>
                                        </Behaviors>
                                        <EmptyRowsTemplate>
                                            <span>No Assignments Found</span>
                                        </EmptyRowsTemplate>
                                    </ig:WebDataGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <asp:Panel runat="server" ID="pnlSelect">
                                <div class="col col-md text-left">
                                    <div class="btn-group btn-group-toggle" data-toggle="buttons">
                                        <label id="lblActve" runat="server" class="btn bg-olive active">
                                            <asp:LinkButton ID="lnkActive" OnClientClick="startProgressBar();" runat="server" OnClick="lnkActive_Click">Active</asp:LinkButton>
                                        </label>
                                        <label id="lblInactve" runat="server" class="btn bg-olive">
                                            <asp:LinkButton ID="lnkInactive" OnClientClick="startProgressBar();"  runat="server" OnClick="lnkInactive_Click">InActive</asp:LinkButton>
                                        </label>
                                        <label id="lblAll" runat="server" class="btn bg-olive">
                                            <asp:LinkButton ID="lnkAll" OnClientClick="startProgressBar();"  runat="server" OnClick="lnkAll_Click">All</asp:LinkButton>
                                        </label>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12 col-md-12 text-center">
                            <span runat="server" id="FailedPlayerIds" visible="true" style="color: Red">Player</span>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Label ID="lblError" ForeColor="Red" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
