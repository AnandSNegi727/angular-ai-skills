<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SearchMasterEvent.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.EventManagement.SearchMasterEvent" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Loyalty Web</title>
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <!--javascript-->
    <script src="../JS/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="../JS/jquery.maskedinput.js" type="text/javascript"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            document.getElementById('igStartDate').style.display = 'none';
            document.getElementById('igEndDate').style.display = 'none';
        });

        function setStartDate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtStartDate').focus();

            document.getElementById('txtStartDate').value = Dt.format("MM/dd/yyyy");
            document.getElementById('igStartDate').style.display = 'none';
        }

        function AskConfirmationStartDate() {
            if (document.getElementById('igStartDate').style.display == 'block') {
                document.getElementById('igStartDate').style.display = 'none';
            }
            else if (document.getElementById('igStartDate').style.display == 'none') {
                document.getElementById('igStartDate').style.display = 'block';
            }
        }

        function setEndDate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtEndDate').focus();

            document.getElementById('txtEndDate').value = Dt.format("MM/dd/yyyy");
            document.getElementById('igEndDate').style.display = 'none';
        }

        function AskConfirmationEndDate() {
            if (document.getElementById('igEndDate').style.display == 'block') {
                document.getElementById('igEndDate').style.display = 'none';
            }
            else if (document.getElementById('igEndDate').style.display == 'none') {
                document.getElementById('igEndDate').style.display = 'block';
            }
        }

        function Cancel() {
            parent.idHideDialogBox.click();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="dvProgress" style="position: absolute; padding-left: 1%; visibility: hidden">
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
        <div id="dvSearch" style="background-color: White; left: 5%; z-index: 99;">
            <asp:ScriptManager ID="smSearchEvent" runat="server">
            </asp:ScriptManager>
            <table>
                <tr>
                    <td>
                        <asp:Label ID="lblMasterEventName" Text="Master Event Name" runat="server"></asp:Label>
                    </td>
                
                    <td >
                        <asp:Label ID="lblMasterEventCode" Text="Master Event Code" runat="server"></asp:Label>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtMasterEventName" Style="width: 250px;" runat="server"></asp:TextBox>
                    </td>
                    <td>
                        <asp:TextBox ID="txtMasterEventCode" Style="width: 250px;" runat="server"></asp:TextBox>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblStatus" Text="Status" runat="server"></asp:Label>
                    </td>
                    <td>
                        <span>
                            <asp:Label ID="lblStartDate" Text="Start Date" runat="server"></asp:Label>
                        </span><span>
                            <asp:Label ID="lblEndDate" Text="End Date" Style="margin-left: 80px;" runat="server"></asp:Label>
                        </span>
                    </td>
                    <td>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:DropDownList ID="ddlStatus" Width="250px" runat="server">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <span>
                            <asp:TextBox ID="txtStartDate" Width="110px" runat="server" CssClass="inputDate" onkeypress="return false;"
                                onkeydown="return false;"></asp:TextBox>
                            <img id="imgStartDate" runat="server" onclick="javascript:AskConfirmationStartDate();"
                                src="../Images/calendar_icon.png" style="vertical-align: middle;" />
                            <ig:WebMonthCalendar ID="igStartDate" runat="server" ChangeMonthToDateClicked="true"
                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;">
                                <ClientEvents SelectionChanged="setStartDate" />
                            </ig:WebMonthCalendar>
                        </span><span>
                            <asp:TextBox ID="txtEndDate" runat="server" Width="110px" CssClass="inputDate" onkeypress="return false;"
                                onkeydown="return false;"></asp:TextBox>
                            <img id="imgEndDate" runat="server" onclick="javascript:AskConfirmationEndDate();"
                                src="../Images/calendar_icon.png" style="vertical-align: middle;" />
                            <ig:WebMonthCalendar ID="igEndDate" runat="server" ChangeMonthToDateClicked="true"
                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;">
                                <ClientEvents SelectionChanged="setEndDate" />
                            </ig:WebMonthCalendar>
                        </span>
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </div>
        <br />
        <div>
            <asp:Panel ID="pnlSearch" runat="server" CssClass="NewLine">
                <div class="GoRight">
                    <asp:Button ID="btnClear" runat="server" CssClass="btn small" Text="Clear" OnClick="btnClear_Click" />
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn small" Text="Search" OnClick="btnSearch_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>
    <div style="padding-left: 1%;">
        <ig:WebDataGrid ID="gridSearchMasterEvent" BorderStyle="Solid" runat="server" Width="100%"
            Height="340px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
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
        <br />
        <asp:Panel ID="Panel1" runat="server" CssClass="NewLine">
            <div class="GoRight">
                <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel" OnClientClick="Cancel();" />
                <asp:Button ID="btnView" runat="server" CssClass="btn small" Text="View" OnClick="btnView_Click" />
            </div>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
