<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="HotelReservationHistory.aspx.cs" Inherits="ATI.Loyalty.WebApp.HotelReservationHistory" %>

<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        @media print {
            .slimScrollDiv, #DivScroll {
                overflow: visible !important;
            }

            .pgbreak {
                page-break-after: always;
            }
        }
    </style>
    <script type="text/javascript">
        $(function () {
            $('#DivScroll').slimScroll({
                alwaysVisible: true,
                height: '250px',
            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Hotel Reservation</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlLocationFilter" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Text="All" Value="-1" Selected="true"></asp:ListItem>
                            </asp:DropDownList>

                            <div class="input-group input-group-sm mt-1">
                                <asp:TextBox ID="txtFilter" TextMode="Search" runat="server" placeholder="Search"
                                    CssClass="form-control"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnApplyFilter" CssClass="btn btn-info btn-flat" OnClick="btnApplyFilter_Click">
				                                 <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                </span>
                            </div>

                            <div id="HostDiv" style="background-color: #ffffff; height: 250px; overflow-y:auto;">
                                <asp:GridView runat="server" ID="grdHotelReservation" AllowPaging="False"
                                    AutoGenerateColumns="False" DataKeyNames="Id,ReservationId"
                                    ShowHeader="False" ShowFooter="false" GridLines="None" Width="100%"
                                    OnRowDataBound="grdHotelReservation_RowDataBound"
                                    OnSelectedIndexChanging="grdHotelReservation_SelectedIndexChanging">
                                    <Columns>
                                        <asp:TemplateField>
                                            <HeaderTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 25%;">Res#
                                                        </td>
                                                        <td style="width: 75%;">(Check In - Check Out)
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <table width="100%">
                                                    <tr>
                                                        <td style="width: 25%;">
                                                            <%#Eval("ReservationId")%>
                                                        </td>
                                                        <%--<td style="width: 75%; text-align: right;">
                                            <%#Eval("CheckInCheckOutDate")%>
                                        </td>--%>
                                                    </tr>
                                                </table>
                                                <asp:HiddenField runat="server" Value='<%#Eval("ReservationId")%>' ID="hdnReservationId" />
                                                <asp:HiddenField runat="server" Value='<%#Eval("Id")%>' ID="hdnHotelStatusId" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                    <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                    <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                        NextPageText="Next" LastPageText="Last" />
                                </asp:GridView>
                            </div>

                            <div class="col col-md text-left">
                                <div class="btn-group btn-group-toggle" data-toggle="buttons">
                                    <label id="lblActve" runat="server" class="btn bg-olive active">
                                        <asp:LinkButton ID="btnCurrentReservation" CommandArgument="Current" runat="server" OnClick="btnGridFilter_OnClick">Current</asp:LinkButton>
                                    </label>
                                    <label id="lblInactve" runat="server" class="btn bg-olive">
                                        <asp:LinkButton ID="btnPastReservation" CommandArgument="Past" runat="server" OnClick="btnGridFilter_OnClick">Past</asp:LinkButton>
                                    </label>
                                    <label id="lblAll" runat="server" class="btn bg-olive">
                                        <asp:LinkButton ID="btnAllReservation" CommandArgument="All" runat="server" OnClick="btnGridFilter_OnClick">All</asp:LinkButton>
                                    </label>
                                </div>
                            </div>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Change History for Reservation Number</h3>
                                </div>

                                <div class="card-body" style="min-height: 350px;">
                                    <asp:Panel runat="server" ID="pnlHotelReservationHistory">
                                        <div class="row form-group">
                                            <div class="col-12 col-md-12">
                                                <h2>
                                                    <asp:Label runat="server" ID="lblReservationNo"></asp:Label></h2>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-12 col-md-12">
                                                <div id="DivScroll" style="height: 200px;">
                                                    <asp:UpdatePanel ID="UpdSoftMsg" runat="server">
                                                        <ContentTemplate>
                                                            <ig:WebDataGrid ID="wgrdChangeHistory" runat="server" Width="100%" Height="100%"
                                                                InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                                                Border="0" CellPadding="0">
                                                                <Columns>
                                                                    <ig:BoundDataField DataFieldName="LastName" Key="LastName">
                                                                        <Header Text="LastName" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="FMNAME" Key="FMNAME">
                                                                        <Header Text="First/Middle" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="CheckIn" Key="CheckIn">
                                                                        <Header Text="Status" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="CheckInCheckOutTime" Key="CheckInCheckOutTime"
                                                                        Width="175px">
                                                                        <Header Text="Updated Date/Time" CssClass="grid-header"></Header>
                                                                    </ig:BoundDataField>
                                                                </Columns>
                                                            </ig:WebDataGrid>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-12 col-md-12 text-center">
                                                <h4>Change History Detail for Reservation Number
                                                <asp:Label runat="server" ID="lblHistoryUpdateDate" Text="11950 Updated 9/4/2014 12:00 AM"></asp:Label>
                                                </h4>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                                                <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblGroup" runat="server" Text="Group"></asp:Label>
                                                <asp:TextBox ID="txtGroup" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="LblPropertyName" runat="server" Text="Property Name"></asp:Label>
                                                <asp:TextBox ID="txtPropertyName" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblRoomType" runat="server" Text="Room Type"></asp:Label>
                                                <asp:TextBox ID="txtRoomType" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblRoomNumber" runat="server" Text="Room"></asp:Label>
                                                <asp:TextBox ID="txtRoomNumber" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblRateCode" runat="server" Text="Rate Code"></asp:Label>
                                                <asp:TextBox ID="txtRateCode" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                             <div class="col-4 col-md-4">
                                                <asp:Label ID="lblRate" runat="server" Text="Rate"></asp:Label>
                                                <asp:TextBox ID="txtRate" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblArrival" runat="server" Text="Arrival"></asp:Label>
                                                <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtArrival" runat="server" Enabled="False" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                    <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblDeparture" runat="server" Text="Departure"></asp:Label>
                                                <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtDeparture" runat="server" Enabled="False" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                    <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                           
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblADLT" runat="server" Text="ADLT"></asp:Label>
                                                <asp:TextBox ID="txtADL" runat="server" Enabled="False" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblCHLD" runat="server" Text="CHLD"></asp:Label>
                                                <asp:TextBox ID="txtCHLD" runat="server" Enabled="False" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblRMS" runat="server" Text="RMS"></asp:Label>
                                                <asp:TextBox ID="txtRMS" runat="server" Enabled="False" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblNTS" runat="server" Text="NTS"></asp:Label>
                                                <asp:TextBox ID="txtNTS" runat="server" Enabled="False" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-md-12 text-center">
                                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                                <h2>Folio Charges</h2>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblWindow" runat="server" Text="Window"></asp:Label>
                                                <asp:DropDownList ID="ddlWindow" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlWindow_OnSelectedIndexChanged" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblWindowDescription" runat="server" Text="Window Description"></asp:Label>
                                                <asp:TextBox ID="txtWindowDescription" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblTotalAmountforWindow" runat="server" Text="Total Amount for Window"></asp:Label>
                                                <asp:TextBox ID="txtTotalAmountforWindow" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-12 col-md-12">
                                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                    <ContentTemplate>
                                                        <ig:WebDataGrid ID="wgrdFolioCharges" runat="server" Width="100%" Height="100%"
                                                            InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                                            OnPageIndexChanged="wgrdFolioCharges_OnPageIndexChanged" Border="0" CellPadding="0">
                                                            <Columns>
                                                                <ig:BoundDataField DataFieldName="ChargeDate" Key="ChargeDate">
                                                                    <Header Text="Date" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="Code" Key="Code">
                                                                    <Header Text="Code" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="Description" Key="Description">
                                                                    <Header Text="Description" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="Amount" Key="Amount" DataFormatString="{0:C}">
                                                                    <Header Text="Amount" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="Status" Key="Status">
                                                                    <Header Text="Status" CssClass="grid-header"></Header>
                                                                </ig:BoundDataField>
                                                            </Columns>
                                                            <Behaviors>
                                                                <ig:Paging PageSize="5" QuickPages="2" Enabled="True">
                                                                </ig:Paging>
                                                            </Behaviors>
                                                        </ig:WebDataGrid>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
</asp:Content>
