<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Schedules.aspx.cs" Inherits="ATI.Loyalty.WebApp.Schedules" EnableEventValidation="false" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   
   <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <title>Untitled Page</title>

    <style type="text/css">
        .modal-dialog {
            max-width: 800px !important;
        }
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

        function showProgressBar() {
            parent.idProgressShow.click()
        }

        function hideProgressBar() {
            parent.idStopTimer.click()
        }

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

     function CallPopUp(Title) {
            switch (Title) {
                case 'TOURSEARCH':
                    parent.showModelPopupWithSize('Search Schedule', 'TourSearch.aspx?Child=0', '', '520px', '900px');
                    break;
                case 'VIEWTOURDETAILS':
                    parent.showModelPopupWithSize('View Tour', 'ViewTourDetails.aspx?Child=0', '', '550px', '900px');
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
                <div class="card card-info">
                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <ig:WebDataGrid ID="scheduleGrid" runat="server" Width="99%" Height="350px" border="0"
                                    ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                    DataKeyFields="ID" key="ID" autogeneratebands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True" OnPageIndexChanged="scheduleGrid_PageIndexChanged" OnColumnSorted="scheduleGrid_ColumnSorted"
                                    OnDataFiltered="scheduleGrid_DataFiltered">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="ID" Key="ID" Hidden="true">
                                            <Header Text="ID"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}">
                                            <Header Text="Start Date"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="ArrivalTime" Key="ArrivalTime" DataFormatString="{0:h:mm tt}">
                                            <Header Text="Arrival Time"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy}">
                                            <Header Text="End Date"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="DepartTime" Key="DepartTime" DataFormatString="{0:h:mm tt}">
                                            <Header Text="Depart Time"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Confirm" Key="Confirm">
                                            <Header Text="Confirm #"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Carrier" Key="Carrier">
                                            <Header Text="Carrier"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Manifest" Key="Manifest">
                                            <Header Text="Manifest"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Offer" Key="Offer">
                                            <Header Text="Benefits"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Status" Key="Status">
                                            <Header Text="Status"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Sorting>
                                        </ig:Sorting>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True">
                                        </ig:Filtering>
                                        <ig:Paging PageSize="10">
                                        </ig:Paging>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                        </ig:Selection>
                                        <ig:ColumnResizing Enabled="true">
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
                                <asp:UpdatePanel runat="server" ID="pnlPlayerGrid" UpdateMode="Always" EnableViewState="true">
                                    <ContentTemplate>
                                        <asp:Button ID="btnSearchSchedule" runat="server" CssClass="btn btn-sm btn-info text-right" Text="Search" OnClick="btnSearchSchedule_Click" />
                                        <asp:Button ID="btnView" runat="server" CssClass="btn btn-sm btn-primary text-right" Text="View" OnClick="btnView_Click" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>

