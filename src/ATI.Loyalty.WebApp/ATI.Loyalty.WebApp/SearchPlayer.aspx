<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SearchPlayer.aspx.cs" Inherits="ATI.Loyalty.WebApp.SearchPlayer"
    EnableEventValidation="false" ValidateRequest="false" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" id="igClientScript">      

        function grdJobs_Selection_CellSelectionChanged(sender, eventArgs) {            
            var newSelectedCell = eventArgs.getSelectedCells().getItem(0);
            var row = newSelectedCell.get_row();

            var PlayerId = row.get_cell(0).get_value();
            var UPlayerId = row.get_cell(1).get_value();

            var regex = /(<([^>]+)>)/ig;
            UPlayerId = UPlayerId.replace(regex, "");

            RowClick();

            var url = 'PlayerDashBoard.aspx?UPlayerId=' + UPlayerId + '&PlayerId=' + PlayerId + '&Searched=true';

            document.getElementById('ctl00_ContentPlaceHolder1_hdnurl').value = url
            document.getElementById('ctl00_ContentPlaceHolder1_LinkButton1').click();
            //window.location = url;
        }
        function RowClick() {
            $('table tr').click(function () {     
                $(this).addClass("selected");                       
            }); 
                      
        }
    </script>
    <style type="text/css">
        .dapcolor {
            color: #BA0202;
        }

        .mergecolor {
            color: #4169E1;
        }

        .property86ecolor {
            color: orange;
        }

        .InHousecolor {
            color: green;
        }

        @keyframes blink {
            to {
                visibility: hidden;
            }
        }

        .txtblink {
            animation: blink 1s steps(2, start) infinite;
        }     

        .igg_HeaderCaption {
            background-color: white;
            background-image: none;
            color: black;
            text-align: left;
            font-weight: bold;
            width: 15px;
        }

        .igg_Pager {
            height: 10px;
            padding-top: 10px;
            padding-right: 10px;
            padding-bottom: 20px;
            border-bottom: none;
            background: none !important;
            font-size: 15px;
            text-align: left;
            font-weight: bold;
        }

        .selected {
            background-color: #17a2b8 !important;
        }

        tbody > tr > td {
            font-size: 13px;
        }

        tbody tr.selected {
        background-color: #17a2b8 !important;
    }

        tbody > tr.igg_Alt > td {
            background: none;
            padding: 5px 8px 5px 8px;
            text-align: left;
            vertical-align: middle;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:LinkButton ID="LinkButton1" runat="server" Width="0px" OnClick="LinkButton1_Click"></asp:LinkButton>

    <div class="tabs-content">

        <div class="row">
            <div class="col-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-header">
                        <h3 class="card-title">PLAYER SEARCH</h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                <i class="fas fa-expand"></i>
                            </button>
                        </div>
                    </div>

                    <div class="card-body">

                        <%--<asp:UpdatePanel ID="updDashComp" runat="server">
                                <ContentTemplate >--%>
                        <asp:HiddenField ID="hdnurl" runat="server" />
                        <ig:WebDataGrid ID="wdgPlayerDetails" BorderStyle="Solid" runat="server" Width="100%"
                            EnableAjax="false" OnCellSelectionChanged="wdgPlayerDetails_CellSelectionChanged"
                            Height="100%" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0" StyleSetName="Default" OnInitializeRow="wdgPlayerDetails_InitializeRow"> 
                            <Columns>
                                <ig:BoundDataField DataFieldName="PlayerId" Key="PlayerId" Hidden="true" HtmlEncode="false">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="PlayerIDString" Width="100px" Key="PlayerIDString" HtmlEncode="false">
                                    <Header Text="Player ID" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="Lastname" Key="Lastname" Width="10%" HtmlEncode="false">
                                    <Header Text="Last Name" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="FirstName" Key="FirstName" Width="10%" HtmlEncode="false">
                                    <Header Text="First Name" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="MiddleName" Width="100px" Key="MiddleName" HtmlEncode="false">
                                    <Header Text="Middle Initial" CssClass="grid-header"></Header>
                                </ig:BoundDataField>

                                <ig:BoundDataField DataFieldName="City" Width="50px" Key="City" HtmlEncode="false">
                                    <Header Text="City" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="StateCode" Width="40px" Key="StateCode" HtmlEncode="false">
                                    <Header Text="State" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="BirthdayString" Width="100px" Key="BirthdayString" HtmlEncode="false">
                                    <Header Text="Date of Birth" CssClass="grid-header"></Header>
                                </ig:BoundDataField>

                                <ig:BoundDataField DataFieldName="PropertyString" Width="100px" Key="PropertyString" HtmlEncode="false">
                                    <Header Text="Property" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="TierName" Width="60px" Key="TierName" HtmlEncode="false">
                                    <Header Text="Tier" CssClass="grid-header"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="HasDAPPlan" Key="HasDAPPlan" Hidden="true" HtmlEncode="false">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="IsPlayerMerged" Key="IsPlayerMerged" Hidden="true" HtmlEncode="false">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="IsPropertyDap" Key="IsPropertyDap" Hidden="true" HtmlEncode="false">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="IsInHousePlayer" Width="80px" Key="IsInHousePlayer" HtmlEncode="false">
                                    <Header Text="In-House" CssClass="grid-header"></Header>
                                </ig:BoundDataField>

                            </Columns>
                            <Behaviors>
                                <ig:Sorting>
                                </ig:Sorting>
                                <ig:Filtering>
                                    <ColumnFilters>
                                    </ColumnFilters>
                                </ig:Filtering>
                                <ig:Selection CellClickAction="Cell" RowSelectType="Single">
                                    <AutoPostBackFlags CellSelectionChanged="true" />
                                    <SelectionClientEvents CellSelectionChanged="grdJobs_Selection_CellSelectionChanged" />
                                </ig:Selection>
                                <ig:ColumnResizing Enabled="true">
                                    <ColumnSettings>
                                        <ig:ColumnResizeSetting EnableResize="true" />
                                    </ColumnSettings>
                                </ig:ColumnResizing>
                                <ig:Paging PageSize="20">
                                </ig:Paging>
                            </Behaviors>
                        </ig:WebDataGrid>
                        <%--</ContentTemplate>
                             </asp:UpdatePanel>--%>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
