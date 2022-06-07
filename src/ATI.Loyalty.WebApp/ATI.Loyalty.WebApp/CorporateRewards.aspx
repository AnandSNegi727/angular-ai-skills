<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="CorporateRewards.aspx.cs" Inherits="ATI.Loyalty.WebApp.CorporateRewards" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">
        //Add Operator Pop Up Opens
        function AddCorporateReward() {
            parent.showModelPopup('Corporate Rewards - Add New', 'AddCorporateRewards.aspx?Child=0', '', '', '', '600px');
        }
        function EditCorporateReward() {
            launchDialogBox('#dialogBox', 'EditCorporateReward_Popup.aspx?Child=0', 'Corporate Rewards - Edit', 1);
        }

        function CallPopUp(Title) {
            switch (Title) {
                case 'ADDREWARD':
                    parent.showModelPopup('Corporate Rewards - Add New', 'AddCorporateRewards.aspx?Child=0', '', '', '', '600px');
                    break;
                case 'EDITREWARD':
                    idEditRewards.click();
                    break;
            }
        }

        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function StopParent() {
            idStopTimer.click();
        }

        function refreshCorporateRewards() {
            document.location.reload(true);
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div id="dvProgress" style="position: absolute; top: 50%; left: 50%; width: 127px; height: auto; z-index: 500; display: none;">
        <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </center>
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Corporate Rewards</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-2">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                            <ContentTemplate>
                                                <asp:LinkButton ID="btnAddCorporporateReward" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Corporate Reward" OnClick="btnAddCorporporateReward_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <asp:UpdatePanel ID="pnlCorporateReward" runat="server">
                                                <ContentTemplate>
                                                    <ig:WebDataGrid ID="corporateRewardGrid" runat="server" Width="100%" Height="350px"
                                                        border="1" ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                                        DataKeyFields="CorporateRewardID" key="CorporateRewardID" autogeneratebands="False"
                                                        AutoGenerateColumns="False" EnableDataViewState="True" OnPageIndexChanged="corporateRewardGrid_PageIndexChanged"
                                                        OnColumnSorted="corporateRewardGrid_ColumnSorted" OnDataFiltered="corporateRewardGrid_DataFiltered">
                                                        <Columns>
                                                            <ig:BoundDataField DataFieldName="CorporateRewardID" Key="CorporateRewardID" Hidden="true">
                                                                <Header Text="ID"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="Name" Key="Name">
                                                                <Header Text="Corporate Rewards Name"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="CompanyName" Key="CompanyName">
                                                                <Header Text="Company Name"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="CompanyCode" Key="CompanyCode">
                                                                <Header Text="Company Code"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:TemplateDataField Key="Edit" Width="5%">
                                                                <ItemTemplate>
                                                                    <asp:ImageButton ID="btnEditCorporateReward" runat="server" OnClientClick="doTimerSync();" ImageUrl="~/Images/buttonEdit.png"
                                                                        OnClick="btnEditCorporateReward_Click" />
                                                                </ItemTemplate>
                                                                <Header Text=""></Header>
                                                            </ig:TemplateDataField>
                                                        </Columns>
                                                        <Behaviors>
                                                            <ig:Sorting>
                                                            </ig:Sorting>
                                                            <ig:Activation Enabled="true" />
                                                            <ig:Filtering EnableInheritance="True">
                                                            </ig:Filtering>
                                                            <ig:Paging PageSize="7">
                                                            </ig:Paging>
                                                            <ig:Selection CellClickAction="Row" SelectedCellCssClass="cellClass" Enabled="True"
                                                                RowSelectType="Single" CellSelectType="None">
                                                            </ig:Selection>
                                                            <ig:ColumnResizing Enabled="true">
                                                            </ig:ColumnResizing>
                                                        </Behaviors>
                                                        <EmptyRowsTemplate>
                                                            <span>No Corporate Rewards Found</span>
                                                        </EmptyRowsTemplate>
                                                    </ig:WebDataGrid>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>

                                <div runat="server" id="pnlSelect" class="card-footer">
                                    <div class="col col-md text-left">
                                        <div class="btn-group btn-group-toggle" data-toggle="buttons">
                                            <label id="lblActve" runat="server" class="btn bg-olive active">
                                                <asp:LinkButton ID="lnkActive" runat="server" OnClick="lnkActive_Click">Active</asp:LinkButton>
                                            </label>
                                            <label id="lblInactve" runat="server" class="btn bg-olive">
                                                <asp:LinkButton ID="lnkInactive" runat="server" OnClick="lnkInactive_Click">InActive</asp:LinkButton>
                                            </label>
                                            <label id="lblAll" runat="server" class="btn bg-olive">
                                                <asp:LinkButton ID="lnkAll" runat="server" OnClick="lnkAll_Click">All</asp:LinkButton>
                                            </label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <a id="idAddRewards" class="displayNone" onclick="AddCorporateReward();"></a>
    <a id="idRefreshCorporateRewards" class="displayNone" onclick="refreshCorporateRewards();"></a>
    <a id="idEditRewards" class="displayNone" href='EditCorporateReward_Popup.aspx?Child=0'></a>
    <a id="idProgressShow" style="display: none;" onclick="doTimerSync();"></a>
    <a id="idStopTimer" style="display: none;" onclick="dvProgressHide();"></a>

</asp:Content>
