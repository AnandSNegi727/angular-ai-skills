<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageExternalCampaigns.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageExternalCampaigns" %>

<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        #mecPopUp {
            margin-left: auto;
            margin-right: auto;
            width: 600px;
            height: 400px;
            display: none;
            position: fixed;
            top: 100px;
            z-index: 10;
        }

        .fillPageBlack {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, .5);
        }

        #killMecPopUp {
            font-weight: bold;
            color: White;
            cursor: pointer;
            margin: 5px;
            float: right;
            vertical-align: middle;
        }

        .halfPage {
            width: 260px;
            display: inline-block;
        }

        .halfPageLabel {
            width: 120px;
            display: inline-block;
            margin-top: 10px;
            font-weight: bold;
        }

        .mecBody {
            background: #fff;
            border: thin solid #000;
            padding: 30px;
        }

        .modal {
            position: fixed;
            top: 0;
            left: 0;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
        }

        .loading {
            width: 100px;
            height: 100px;
            display: none;
            position: fixed;
            z-index: 999;
        }

        .overlay {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            z-index: 10;
            background-color: rgba(0,0,0,0.5); /*dim the background*/
        }

        .igg_FilterRowTop .ChangeStatueColorRed {
            color: black;
        }

        .ChangeStatueColorRed {
            color: red;
        }

        .ChangeStatueColorBlack {
            color: black;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">External Campaign Management</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <asp:UpdatePanel ID="updPnlCampaign" runat="server" UpdateMode="Always">
                        <ContentTemplate>
                            <div class="row form-group">
                                <div class="col-2 col-md-2">
                                    <asp:Button ID="btnImport" Text="Import" CssClass="btn btn-sm btn-block btn-info" runat="server" OnClick="btnImport_Click" />
                                </div>
                                <div class="col-2 col-md-2">
                                    <asp:Button ID="btnHistory" Text="History" CssClass="btn btn-sm btn-block btn-outline-info" runat="server" OnClick="btnHistory_Click" />
                                </div>
                            </div>

                            <div id="divImport" runat="server">
                                <div class="row form-group col col-md">
                                    <ig:WebDataGrid ID="wgeImport" runat="server" Height="500px" AutoGenerateBands="False"
                                        AutoGenerateColumns="false" DataKeyFields="Code,Status" EnableDataViewState="True"
                                        EnableAjax="False" OnDataFiltering="wgeImport_DataFiltering" ShowHeader="true" OnPageIndexChanged="wgeImport_PageIndexChanged">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="campaignName" Key="campaignName" Header-Text="Campaign Name">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Code" Key="Code" Header-Text="Code">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="property" Key="property" Header-Text="Property">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" Header-Text="Start Date"
                                                DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" Header-Text="End Date" DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="PullType" Key="PullType" Header-Text="Pull Type" Width="50">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="LastUpdate" Key="LastUpdate" Header-Text="Last Update"
                                                DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Status" Key="Status" Hidden="true">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="FriendlyStatus" Key="FriendlyStatus" Header-Text="Status">
                                            </ig:BoundDataField>
                                            <ig:TemplateDataField Key="RowNumber" Width="80" Header-Text="Action">
                                                <ItemTemplate>
                                                    <asp:Button ID="btnImportOne" runat="server" CssClass="btn small" Text="Import"
                                                        OnClick="btnImportOne_Click" />
                                                </ItemTemplate>
                                            </ig:TemplateDataField>
                                        </Columns>
                                        <EmptyRowsTemplate>
                                            <span>No Data Found</span>
                                        </EmptyRowsTemplate>
                                        <Behaviors>
                                            <ig:Filtering Alignment="Top" Enabled="true">
                                            </ig:Filtering>
                                            <ig:Selection RowSelectType="Single" Enabled="true" CellClickAction="Row">
                                            </ig:Selection>
                                            <ig:Paging PageSize="10" QuickPages="2" Enabled="True">
                                            </ig:Paging>
                                        </Behaviors>
                                    </ig:WebDataGrid>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md text-center">
                                        <asp:Label ID="lblNoUpdates" runat="server" CssClass="error"></asp:Label>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md text-right">
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                        <asp:Button ID="btnCheckForUpdates" runat="server" CssClass="btn btn-sm btn-primary" Text="Check For Updates"
                                            OnClick="btnCheckForUpdates_Click" />
                                        <asp:Button ID="btnImportAll" runat="server" CssClass="btn btn-sm btn-info" Text="Import All"
                                            OnClick="btnImportAll_Click" />
                                    </div>
                                </div>
                            </div>
                            <div id="divHistory" runat="server">
                                <div class="row form-group col col-md">
                                    <ig:WebDataGrid ID="wgeHistory" runat="server" Width="100%" Height="500px" AutoGenerateBands="False"
                                        AutoGenerateColumns="false" DataKeyFields="campaignID" EnableDataViewState="True"
                                        EnableAjax="False" OnDataFiltering="wgeHistory_DataFiltering" OnRowSelectionChanged="wgeHistory_Click" OnInitializeRow="wgeHistory_InitializeRow" OnPageIndexChanged="wgeHistory_PageIndexChanged">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="importDate" Key="importDate" Header-Text="Import Date"
                                                DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="campaignName" Key="campaignName" Header-Text="Campaign Name">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="code" Key="code" Header-Text="Code">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="property" Key="property" Header-Text="Property">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="startDate" Key="startDate" Header-Text="Start Date"
                                                DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="endDate" Key="endDate" Header-Text="End Date" DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="pullType" Key="pullType" Header-Text="Pull Type">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="lastUpdate" Key="lastUpdate" Header-Text="Last Update"
                                                DataFormatString="{0: yyyy-MM-dd HH:mm:ss tt}">
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="status" Key="status" Header-Text="Status">
                                            </ig:BoundDataField>
                                        </Columns>
                                        <EmptyRowsTemplate>
                                            <span>No Data Found</span>
                                        </EmptyRowsTemplate>
                                        <Behaviors>
                                            <ig:Filtering Alignment="Top" Visibility="Visible" Enabled="true" AnimationEnabled="true" />
                                            <ig:Selection RowSelectType="Single" Enabled="true" CellClickAction="Row">
                                                <%--<AutoPostBackFlags RowSelectionChanged="true" />--%>
                                                <SelectionClientEvents RowSelectionChanged="wgeHistory_Click" />
                                            </ig:Selection>
                                            <ig:Paging PageSize="10" QuickPages="2" Enabled="True">
                                            </ig:Paging>
                                        </Behaviors>
                                    </ig:WebDataGrid>
                                </div>

                                <div id='mecPopUp'>
                                    <div class="header bg-color">
                                        <div id="killMecPopUp">
                                            CLOSE
                            <img src="/images/imgWhiteX.png" alt="X" style="margin-top: 5px;" />
                                        </div>
                                    </div>
                                    <div class='mecBody'>
                                        <div class='halfPage'>
                                            <div class='halfPageLabel'>
                                                Campaign Name:
                                            </div>
                                            <asp:Label ID="lblcampaignName" runat="server"></asp:Label><br />
                                            <div class='halfPageLabel'>
                                                Campaign Code:
                                            </div>
                                            <asp:Label ID="lblCampaignCode" runat="server"></asp:Label><br />
                                            <div class='halfPageLabel'>
                                                Property:
                                            </div>
                                            <asp:Label ID="lblProperty" runat="server"></asp:Label><br />
                                            <div class='halfPageLabel'>
                                                Pull Type:
                                            </div>
                                            <asp:Label ID="lblPullType" runat="server"></asp:Label><br />
                                        </div>
                                        <div class='halfPage'>
                                            <div class='halfPageLabel'>
                                                Start Date:
                                            </div>
                                            <asp:Label ID="lblStartDate" runat="server"></asp:Label><br />
                                            <div class='halfPageLabel'>
                                                End Date:
                                            </div>
                                            <asp:Label ID="lblEndDate" runat="server"></asp:Label><br />
                                            <div class='halfPageLabel'>
                                                Last Updated:
                                            </div>
                                            <asp:Label ID="lblLastUpdate" runat="server"></asp:Label><br />
                                            <div class='halfPageLabel'>
                                                Status:
                                            </div>
                                            <asp:Label ID="lblStatus" runat="server"></asp:Label><br />
                                        </div>
                                        <br />
                                        <br />
                                        <asp:Label ID="lblText" runat="server" ForeColor="Red" Text="The Following required fields were not included in the campagin export:"></asp:Label><br />
                                        <br />
                                        <div id="divRequiedFields" runat="server">
                                            <asp:DataList runat="server" RepeatColumns="3" RepeatLayout="Table" ID="dlMessingField">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblMissingField" CssClass="clear" Width="150" ForeColor="Red"
                                                        Text='<%# string.Format("-{0}", Container.DataItem.ToString()) %>' Style="margin-top: 5px;"></asp:Label>
                                                </ItemTemplate>
                                            </asp:DataList>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>


    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="updPnlCampaign"
        DynamicLayout="True">
        <ProgressTemplate>
            <div id="spinner">
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
    <script type="text/javascript">
        $(document).ready(function () {
            /* Updates Status Column for wgeHistory Status column to Red if incomplete or blocked*/
            pageLoad();
        });

        function pageLoad() {
            $('.css_status').each(function (i, v) {
                if ($(this).text().toUpperCase() == "BLOCKED" || $(this).text().toUpperCase() == "INCOMPLETE")
                    $(this).html("<span style='color:red'>" + $(this).text() + "</span>");
            });
            $('#killMecPopUp').click(function () {
                $('#mecPopUp').hide();
                $('.fillPageBlack').remove();
            });
        }
        /*Displays the incomplete pop up, called from back end*/
        function mecShowPopUp() {
            $('#mecPopUp').show();
            $('body').append('<div class="fillPageBlack"></div>');
        }
        /*hides the incomplete pop up when the "Close X" is clicked*/

        // End Progress.
        function wgeHistory_Click(webDataGrid, evntArgs) {
            __doPostBack('<%= updPnlCampaign.ClientID %>', '');
        }
    </script>
</asp:Content>
