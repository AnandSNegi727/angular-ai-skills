<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Carriers.aspx.cs" Inherits="ATI.Loyalty.WebApp.Carriers"
    EnableEventValidation="false" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <style type="text/css">
        .igg_Pager
        {
            padding-top:0px!important;
            height:20px!important;
        }
    .clsRed {
     color: red;
    }
    </style>
    <title>Untitled Page</title>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        function CallPopUp(Title) {
            switch (Title) {
                case 'ADDCARRIER':
                    parent.showModelPopup('Add Carrier', 'AddCarrier.aspx?Child=0', '', '', '', '550px');
                    break;
                case 'VIEWCARRIER':
                    parent.showModelPopup('View Carrier', 'AddCarrier.aspx?Child=0', '', '', '', '550px');
                    break;
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-body">
                        <div class="row form-group">
                            <ig:WebDataGrid ID="carrierGrid" BorderStyle="Solid" runat="server" Width="99%" ShowHeader="true"
                                Height="350px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                Border="0" CellPadding="0" StyleSetName="Default" OnInitializeRow="carrierGrid_InitializeRow"
                                EnableDataViewState="true"
                                OnPageIndexChanged="carrierGrid_PageIndexChanged" OnColumnSorted="carrierGrid_ColumnSorted"
                                OnDataFiltered="carrierGrid_DataFiltered">
                                <Columns>
                                    <ig:BoundDataField DataFieldName="ID" Key="ID" Hidden="true" HtmlEncode="false">
                                        <Header Text="CarrierID" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Property" Key="Property" HtmlEncode="false">
                                        <Header Text="Property" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Name" Key="Name" HtmlEncode="false">
                                        <Header Text="Name" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="FullName" Key="FullName" HtmlEncode="false">
                                        <Header Text="Contact Name" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="ContactNumber" Key="ContactNumber" HtmlEncode="false">
                                        <Header Text="Contact #" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="City" Key="City" HtmlEncode="false">
                                        <Header Text="City" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="InsuranceNumber" Key="InsuranceNumber" HtmlEncode="false">
                                        <Header Text="Insurance #" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="LicenseNumber" Key="LicenseNumber" HtmlEncode="false">
                                        <Header Text="License No" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="InsuranceExpiration" Key="InsuranceExpiration"
                                        HtmlEncode="false">
                                        <Header Text="Insurance Expiration" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                </Columns>
                                <Behaviors>
                                    <ig:Sorting>
                                    </ig:Sorting>
                                    <ig:Filtering>
                                        <ColumnFilters>
                                        </ColumnFilters>
                                    </ig:Filtering>
                                    <ig:Paging PageSize="10">
                                    </ig:Paging>
                                    <ig:ColumnResizing Enabled="true">
                                    </ig:ColumnResizing>
                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                    </ig:Selection>
                                </Behaviors>
                                <EmptyRowsTemplate>
                                    <span>No Data Found</span>
                                </EmptyRowsTemplate>
                            </ig:WebDataGrid>
                        </div>
                    </div>

                    <div class="card-footer">
                        <div class="row">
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

                            <div class="col col-md text-right">
                                <asp:Button ID="btnView" runat="server" CssClass="btn btn-info btn-sm" Text="View" OnClick="btnView_Click" />
                                <asp:Button ID="btnAddCarrier" runat="server" CssClass="btn btn-sm btn-secondary" Text="Add Carrier" OnClick="btnAddCarrier_Click" />
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </div>
            <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

    </form>
</body>
</html>
