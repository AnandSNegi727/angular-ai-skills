<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="PromotionEventAnalysis.aspx.cs" Inherits="ATI.Loyalty.WebApp.PromotionEventAnalysis" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/lounge.css" rel="stylesheet" type="text/css" />
    <style type="text/css">

        .mt10 {
            margin-top: 10px;
        }

        .btn.large {
            margin-right: 5px;
        }

            .btn.large.mr0 {
                margin-right: 0;
            }

        body select {
            margin-bottom: 0px !important;
            background: #fff;
        }

        .right-content1 {
            height: calc(100% - 1px) !important;
        }

        .blackborder {
            border: 1px solid #333;
        }

        body .W500 {
            width: 554px;
        }

        .pd15 {
            padding: 15px;
        }

        .SubHeader span {
            padding-top: 0;
        }
    </style>
    <script type="text/javascript">
        $(function () {
            $('#ctl00_ContentPlaceHolder1_txtEarningPeriodFromTime').timepicker();
            $('#ctl00_ContentPlaceHolder1_txtEarningPeriodToTime').timepicker();
            $('#ctl00_ContentPlaceHolder1_txtRedemptionPeriodFromTime').timepicker();
            $('#ctl00_ContentPlaceHolder1_txtRedemptionPeriodToTime').timepicker();
        });

        function PopDateCalendar(forWhich, forPeriod) {
            if (forWhich == 'EARNING') {
                if (forPeriod == 'FROM') {
                    if (document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodFromDate').style.display == 'block') {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodFromDate').style.display = 'none';
                    } else {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodFromDate').style.display = 'block';
                    }
                } else {
                    if (document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodToDate').style.display == 'block') {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodToDate').style.display = 'none';
                    } else {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodToDate').style.display = 'block';
                    }
                }
            } else {
                if (forPeriod == 'FROM') {
                    if (document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodFromDate').style.display == 'block') {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodFromDate').style.display = 'none';
                    }
                    else {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodFromDate').style.display = 'block';
                    }
                } else {
                    if (document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodToDate').style.display == 'block') {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodToDate').style.display = 'none';
                    }
                    else {
                        document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodToDate').style.display = 'block';
                    }
                }
            }
        }

        function SetDate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            if (sender._id == 'ctl00_ContentPlaceHolder1_CalendarEarningPeriodFromDate') {
                document.getElementById('ctl00_ContentPlaceHolder1_txtFromDate').focus();
                document.getElementById('ctl00_ContentPlaceHolder1_txtFromDate').value = Dt.format("MM/dd/yyyy");
                document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodFromDate').style.display = 'none';
            }
            if (sender._id == 'ctl00_ContentPlaceHolder1_CalendarEarningPeriodToDate') {
                document.getElementById('ctl00_ContentPlaceHolder1_txtToDate').focus();
                document.getElementById('ctl00_ContentPlaceHolder1_txtToDate').value = Dt.format("MM/dd/yyyy");
                document.getElementById('ctl00_ContentPlaceHolder1_CalendarEarningPeriodToDate').style.display = 'none';
            }
            if (sender._id == 'ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodFromDate') {
                document.getElementById('ctl00_ContentPlaceHolder1_txtFromDate').focus();
                document.getElementById('ctl00_ContentPlaceHolder1_txtFromDate').value = Dt.format("MM/dd/yyyy");
                document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodFromDate').style.display = 'none';
            }
            if (sender._id == 'ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodToDate') {
                document.getElementById('ctl00_ContentPlaceHolder1_txtToDate').focus();
                document.getElementById('ctl00_ContentPlaceHolder1_txtToDate').value = Dt.format("MM/dd/yyyy");
                document.getElementById('ctl00_ContentPlaceHolder1_CalendarRedemptionPeriodToDate').style.display = 'none';
            }
        }

        function DayOrNight(ctrlName) {
            var timeT = ctrlName.value;
            if (timeT.indexOf("AM") >= 0) {
                ctrlName.className = '';
                ctrlName.className = 'GoLeft W80 H22 FlatBorder day';
            } else if (timeT.indexOf("PM") >= 0) {
                ctrlName.className = '';
                ctrlName.className = 'GoLeft W80 H22 FlatBorder night';
            }
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <ig:WebExcelExporter runat="server" ID="WebExcelExporter" ExportMode="Download" DownloadName="ExportedData" />

    <asp:Panel ID="pnlPromotionAnalysis" runat="server" CssClass="WFull">
        <div class="SubHeader RevColor pd15">
            <span class="GoLeft">Promotion Analysis</span>
            <div class="NewLine"></div>
        </div>
        <div style="width: auto; overflow: hidden; padding-top: 10px; padding-bottom: 1px;">
            <asp:Button Text="Event Analysis" ID="btnEventAnalysis" CssClass="btn large" Width="144px" runat="server" OnClick="btnEventAnalysis_Click" />
            <asp:Button Text="Player Stats" ID="btnPlayerStats" CssClass="btn large" Width="144px" runat="server" OnClick="btnPlayerStats_Click" />
        </div>
        <asp:Panel ID="pnlPromotionList" runat="server" CssClass="GoLeft W200">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">Promotions</span>
            </div>
            <div class="RevColor" style="padding: 18px 5px 10px;">
                <asp:TextBox ID="txtFilter" runat="server" CssClass="W200" Style="width: 160px;" TabIndex="10"></asp:TextBox>
                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                    ToolTip="Apply Filter" OnClick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png"
                    Style="margin-left: 5px;" />
            </div>
            <asp:ListBox ID="lstPromotion" runat="server" CssClass="W200" AutoPostBack="True" Style="height: 402px; border: 1px solid #333;" OnSelectedIndexChanged="lstPromotion_SelectedIndexChanged"></asp:ListBox>

            <div class="RevColor" style="padding: 5px;">
                <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;"
                    OnClick="btnActive_Click">Active</asp:LinkButton>
                <asp:LinkButton ID="btnInActive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                    OnClick="btnInactive_Click">In Active</asp:LinkButton>
                <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                    OnClick="btnAll_Click">All</asp:LinkButton>
            </div>
        </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlEventAnalysisDetail" runat="server" CssClass="GoLeft W500 blackborder">
        <div class="SubHeader RevColor H26">
            <span class="GoLeft">Event Analytics Detail</span> <span class="GoRight"></span>
        </div>

        <div class="NewLine" style="margin: 5px; padding: 5px; width: 500px; height: 463px;">
            <asp:Panel ID="pnlEventAnalysis" runat="server" CssClass="P4">

                <asp:Label ID="lblTotalEntries" runat="server" Text="Total Entries" CssClass="GoLeft" Style="width: 230px;"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtTotalEntries" runat="server" CssClass="GoLeft" Style="width: 290px; height: 20px; margin-right: 10px;" TabIndex="20" ReadOnly="true"></asp:TextBox>


                <asp:Label ID="lblActivatEntries" runat="server" Text="Activated Entries" CssClass="GoLeft" Style="width: 230px;"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtActivatEntries" runat="server" CssClass="GoLeft" Style="width: 290px;  height: 20px; margin-right: 10px;" TabIndex="20" ReadOnly="true"></asp:TextBox>

                <asp:Label ID="lblAvailableEntries" runat="server" Text="Available Entries" CssClass="GoLeft" Style="width: 230px;"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtAvailableEntries" runat="server" CssClass="GoLeft" Style="width: 290px;  height: 20px; margin-right: 10px;" TabIndex="20" ReadOnly="true"></asp:TextBox>

                <div class="NewLine"></div>
                <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" Style="margin-left: 220px; margin-top: 10px; color: Red;"
                    Text="" Width="429px"></asp:Label>
            </asp:Panel>
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlPlayerStats" runat="server" CssClass="GoLeft W500 blackborder">
        <%--<ig:WebExcelExporter runat="server" ID="WebExcelExporter" ExportMode="Download" DownloadName="ExportedData" />--%>
        <div class="SubHeader RevColor H26">
            <span class="GoLeft">Event Analytics Detail</span> <span class="GoRight"></span>
        </div>

        <div class="NewLine" style="margin: 5px; padding: 5px; width: 541px; height: 463px;">
            <asp:Panel ID="Panel2" runat="server" CssClass="P4">

                <div class="GoLeft mrgn-rght10px">
                    <asp:Label ID="lblFormDate" runat="server" Text="From" CssClass="GoLeft" Style="width: 100%;"></asp:Label>
                    <asp:TextBox runat="server" ID="txtFromDate" CssClass="GoLeft" Width="100" />&nbsp;
                                <asp:Image ID="Image1" runat="server" onclick="javascript:PopDateCalendar('EARNING','FROM');"
                                    ImageUrl="~/Images/calendar_icon.png" Style="width: 20px; height: 20px; vertical-align: middle;" />
                    <ig:WebMonthCalendar ID="CalendarEarningPeriodFromDate" runat="server" ChangeMonthToDateClicked="true"
                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                        StyleSetName="Default" Width="100px" Style="z-index: 10000;">
                        <ClientEvents SelectionChanged="SetDate" />
                    </ig:WebMonthCalendar>
                </div>
                <div class="GoLeft mrgn-rght10px" style="margin-left:12px;">
                    <asp:Label ID="Label1" runat="server" Text="To" CssClass="GoLeft" Style="width: 100%;"></asp:Label>
                    <asp:TextBox runat="server" ID="txtToDate" CssClass="GoLeft" Width="100" />&nbsp;
                                <asp:Image ID="img1" runat="server" onclick="javascript:PopDateCalendar('EARNING','To');"
                                    ImageUrl="~/Images/calendar_icon.png" Style="width: 20px; height: 20px; vertical-align: middle;" />
                    <ig:WebMonthCalendar ID="CalendarEarningPeriodToDate" runat="server" ChangeMonthToDateClicked="true"
                        CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                        StyleSetName="Default" Width="100px" Style="z-index: 10000;">
                        <ClientEvents SelectionChanged="SetDate" />
                    </ig:WebMonthCalendar>
                </div>

                <div class="NewLine"></div>
                <div class="GoLeft W150 mrgn-rght10px">
                    <asp:Label ID="lblUID" runat="server" Text="UID" CssClass="GoLeft" Style="width: 100%;"></asp:Label>
                    <asp:TextBox ID="txtUserId" runat="server" CssClass="GoLeft form-input" Text="" Style="width: 126px;" />
                </div>
                <div class="GoLeft W150 mrgn-rght10px">
                    <asp:Label ID="lblType" runat="server" Text="Type" CssClass="GoLeft" Style="width: 100%;"></asp:Label>
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="GoLeft H22 W150">
                        <asp:ListItem Selected="True" Text="All" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Entries Earned" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Awarded Entries by Kiosk" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Awarded Entries by EGM" Value="3"></asp:ListItem>
                        <asp:ListItem Text="Uploaded Bonus Entries" Value="4"></asp:ListItem>
                        <asp:ListItem Text="Manually Adjusted Entries" Value="5"></asp:ListItem>
                        <asp:ListItem Text="Free Entries" Value="6"></asp:ListItem>
                        <asp:ListItem Text="Gifted Entries" Value="7"></asp:ListItem>
                        <asp:ListItem Text="Carry Over Entries" Value="8"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div>
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn small btnTM" Text="Search" Style="margin: 10px"
                        OnClick="btnSearch_Click" />
                </div>

                <asp:Panel ID="pnlPlayerStatsList" runat="server" CssClass="WFull100" Visible="true">
                    <ig:WebDataGrid ID="wdgPlayerStats" runat="server" Width="100%" Height="300px" BorderStyle="Solid"
                        Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="UniversalID,TotalEntries"
                        key="UniversalID" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                        <Columns>
                            <ig:BoundDataField DataFieldName="EntryDate" Key="EntryDate" Width="20%">
                                <Header Text="Date"></Header>
                            </ig:BoundDataField>

                            <ig:BoundDataField DataFieldName="EntryType" Key="EntryType" Width="23%">
                                <Header Text="Type"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="FirstName" Key="FirstName"
                                Width="20%">
                                <Header Text="First Name"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="LastName" Key="LastName"
                                Width="20%">
                                <Header Text="Last Name"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="UniversalID" Key="UniversalID" Width="23%">
                                <Header Text="UID"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="TotalEntries" Key="TotalEntries"
                                Width="20%">
                                <Header Text="Total Entries"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="TotalActivatedEntries" Key="TotalActivatedEntries"
                                Width="20%">
                                <Header Text="Ttl Activated Entries"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="TotalAvailableEntries" Key="TotalAvailableEntries"
                                Width="20%">
                                <Header Text="Ttl Available Entries"></Header>
                            </ig:BoundDataField>
                        </Columns>
                        <Behaviors>
                            <ig:Activation Enabled="true" />
                            <ig:Filtering EnableInheritance="True">
                            </ig:Filtering>
                            <ig:Selection CellClickAction="Row" RowSelectType="Single">
                            </ig:Selection>
                        </Behaviors>
                    </ig:WebDataGrid>
                    <div style="background: #eee;">
                        <asp:Button ID="btnExportPlayerStats" OnClick="btnPlayerStatsExportExcel_Click" runat="server"
                            CssClass="btn small btnsm btnTM mt5 alignright" Text="Export" />
                    </div>
                </asp:Panel>
            </asp:Panel>
        </div>
    </asp:Panel>
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hdnPromotionId" runat="server" />

</asp:Content>
