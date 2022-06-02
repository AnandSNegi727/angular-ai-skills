<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    CodeBehind="EVTManageEventsSearch.aspx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTManageEventsSearch" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>

<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
                function SetMasterEventStartDate(sender, args) {

                    var vardate = new String(args.get_dates()[0]);
                    var Dt = args.get_dates()[0];
                    document.getElementById("<%= txtStartDate.ClientID %>").focus();

                    document.getElementById("<%=txtStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

                    CheckDate();
                }

                function SetMasterEventEndDate(sender, args) {
                    var vardate = new String(args.get_dates()[0]);
                    var Dt = args.get_dates()[0];
                    document.getElementById("<%=txtEndDate.ClientID %>").focus();

                    document.getElementById("<%=txtEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

                    CheckDate();
                }

                function CheckDate() {

                    var objFromDate = document.getElementById("<%=txtStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById("<%=txtEndDate.ClientID%>").value = "";
                    return false;
                }
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Event Search</h3>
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
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row">
                                        <div class="form-group col-4 col-md-4">
                                            <asp:Label ID="lblMasterEventName" Text="Master Event Name" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtMasterEventName" CssClass="form-control form-control-sm"  MaxLength="100" runat="server"></asp:TextBox>

                                        </div>
                                        <div class="form-group col-4 col-md-4">
                                            <asp:Label ID="lblMasterEventCode" Text="Master Event Code" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtMasterEventCode" CssClass="form-control form-control-sm"  MaxLength="20" runat="server"></asp:TextBox>

                                        </div>
                                        <div class="form-group col-4 col-md-4">
                                            <asp:Label ID="lblStatus" Text="Status" runat="server"></asp:Label>
                                            <asp:DropDownList ID="ddlStatus" CssClass="form-control form-control-sm searchable"  runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-4 col-md-4">
                                            <asp:Label ID="lblStartDate" Text="Start Date" runat="server"></asp:Label>
                                            <span>Start Date</span>
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="form-group col-4 col-md-4">
                                            <asp:Label ID="lblEndDate" Text="End Date" runat="server"></asp:Label>
                                            <span>End Date</span><span style="color: red;">*</span>
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" onblur="javascript:SetEndTime(this.value)" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="form-group col0 col-md0 mt-3 pt-1">
                                            <asp:Button ID="btnClear" runat="server" CssClass="btn btn-sm btn-secondary " Text="Clear" OnClick="btnClear_Click" />
                                        </div>
                                         <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-sm btn-success" Text="Search" OnClick="btnSearch_Click" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12">
                                            <ig:WebDataGrid ID="gridSearchMasterEvent" BorderStyle="Solid" runat="server" Width="100%"
                                                Height="385px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                                Border="0" CellPadding="0" StyleSetName="Default" EnableDataViewState="true"
                                                OnPageIndexChanged="gridSearchMasterEvent_PageIndexChanged">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="EventMasterID" Key="EventMasterID" Hidden="true" HtmlEncode="false">
                                                        <Header Text="MasterEventID" CssClass="grid-header"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MasterEventName" Key="MasterEventName" HtmlEncode="false">
                                                        <Header Text="Name" CssClass="grid-header"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MasterEventCode" Key="MasterEventCode" HtmlEncode="false">
                                                        <Header Text="Code" CssClass="grid-header"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" HtmlEncode="false">
                                                        <Header Text="Start Date" CssClass="grid-header"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" HtmlEncode="false">
                                                        <Header Text="End Date" CssClass="grid-header"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EventStatusVal" Key="EventStatusVal" HtmlEncode="false">
                                                        <Header Text="Status" CssClass="grid-header"></Header>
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
                                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                    </ig:Selection>
                                                </Behaviors>
                                                <EmptyRowsTemplate>
                                                    <span>No Data Found</span>
                                                </EmptyRowsTemplate>
                                            </ig:WebDataGrid>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_OnClick" />
                                    <asp:Button ID="btnView" runat="server" CssClass="btn btn-sm btn-info" Text="View" OnClick="btnView_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
