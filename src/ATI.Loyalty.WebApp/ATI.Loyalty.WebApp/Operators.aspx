<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Operators.aspx.cs" Inherits="ATI.Loyalty.WebApp.Operators" EnableEventValidation="false" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">   
     <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <title></title>
    <style type="text/css">
        .igg_Pager
        {
            padding-top:0px!important;
            height:20px!important;
        }
    </style>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        function CallPopUp(Title, OperatorId) {
            switch (Title) {
                case 'ADDOPERATOR':                    
                    parent.showModelPopup('Add Operator', 'AddOperator.aspx?Child=0', '', '', '', '450px');                    
                    break;
                case 'VIEWOPERATOR':
                    parent.showModelPopup('View Operator', 'AddOperator.aspx?Child=0', '', '', '', '450px');                    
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
                            <div class="col-12 col-md-12">
                                <ig:WebDataGrid ID="operatorGrid" BorderStyle="Solid" runat="server" Width="100%"
                                    Height="400" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    Border="0" CellPadding="0" StyleSetName="Default"
                                    EnableDataViewState="true"
                                    OnPageIndexChanged="operatorGrid_PageIndexChanged" OnColumnSorted="operatorGrid_ColumnSorted"
                                    OnDataFiltered="operatorGrid_DataFiltered">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="ID" Hidden="true" Key="ID" HtmlEncode="false">
                                            <Header Text="OperatorID" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Property" Key="Property" HtmlEncode="false">
                                            <Header Text="Property" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Name" Key="Name" HtmlEncode="false">
                                            <Header Text="Name" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="VendorNumber" Key="VendorNumber" HtmlEncode="false">
                                            <Header Text="Vendor #" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="FullName" Key="FullName" HtmlEncode="false">
                                            <Header Text="Contact Name" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="PrimaryPhone" Key="PrimaryPhone" HtmlEncode="false">
                                            <Header Text="Contact #" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="City" Key="City" HtmlEncode="false">
                                            <Header Text="City" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Sorting>
                                        </ig:Sorting>
                                        <ig:Filtering EnableInheritance="True">
                                        </ig:Filtering>
                                        <ig:Paging PageSize="10">
                                        </ig:Paging>
                                        <ig:VirtualScrolling Enabled="true" ScrollingMode="Virtual"></ig:VirtualScrolling>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                        </ig:Selection>
                                        <ig:ColumnResizing Enabled="true">
                                            <ColumnSettings>
                                                <ig:ColumnResizeSetting EnableResize="true" />
                                            </ColumnSettings>
                                        </ig:ColumnResizing>
                                    </Behaviors>
                                    <EmptyRowsTemplate>
                                        <span>No Data Found</span>
                                    </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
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
                            <asp:Button ID="btnAddOperator" runat="server" CssClass="btn btn-sm btn-secondary" Text="Add Operator" OnClick="btnAddOperator_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
