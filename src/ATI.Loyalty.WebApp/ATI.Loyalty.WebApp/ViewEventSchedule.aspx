<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewEventSchedule.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewEventSchedule" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%--<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>--%>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
     <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
     <script src="JS/jquery.min.js" type="text/javascript"></script>
     <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
     <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
     <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
     <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
     <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
     <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
     <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
     <link href="CSS/app.css" rel="stylesheet" type="text/css" />
      <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
     <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <style type="text/css">
                                .SummaryCountTextBox
                                {
                                    width: 75%;
                                }
                            </style>
                            
                           
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlViewEvent" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
        <div style="width: 98%">
                        <table style="width: 100%;top:5px">
                            <tr>
                                <td style="text-align: right; width: 25%">
                                    Master Event Name:
                                </td>
                                <td style="text-align: right; width: 25%">
                                    <asp:TextBox ID="txtMasterEventName_ViewEvent" Style="width: 100%" runat="server"></asp:TextBox>
                                </td>
                                <td style="text-align: right; width: 25%">
                                    Master Event Code:
                                </td>
                                <td style="width: 25%">
                                    <asp:TextBox ID="txtMasterEventCode_ViewEvent" Style="width: 75%" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: right;">
                                    Event Name:
                                </td>
                                <td colspan="3">
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 80%">
                                                <asp:TextBox ID="txtEventName_ViewEvent" Width="90%" runat="server"></asp:TextBox>
                                            </td>
                                            <td style="width: 20%">
                                                <div style="float: left; vertical-align: top;">
                                                    <asp:CheckBox ID="chkActive_ViewEvent" runat="server" Text="Active" TextAlign="Right" />
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: right;">
                                    Event Type:
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlEventType_ViewEvent" Width="100%" runat="server">
                                    </asp:DropDownList>
                                </td>
                                <td style="text-align: right;">
                                    Host:
                                </td>
                                <td>
                                    <asp:TextBox ID="txtHost_ViewEvent" Style="width: 75%" runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: right;">
                                    Property:
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlProperty_VewEvent" Width="100%" runat="server">
                                    </asp:DropDownList>
                                </td>
                                <td style="text-align: right;">
                                    Offer:
                                </td>
                                <td>
                                    <table style="width: 100%">
                                        <tr>
                                            <td style="width: 60%">
                                                <table style="width: 70%">
                                                    <tr>
                                                        <td style="width: 60%">
                                                            <asp:TextBox ID="txtOffer_ViewEvent" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 40%">
                                                            <asp:Button ID="btnAddChange_ViewEvent" runat="server" Text="Add/Change" class="btn small" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: right;">
                                    Description
                                </td>
                                <td colspan="3">
                                    <asp:TextBox ID="txtDescription_ViewEvent" Width="90%" runat="server" TextMode="MultiLine"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td colspan="3">
                                    <table style="width: 80%">
                                        <tr>
                                            <td style="width: 12%">
                                                Start Date:
                                            </td>
                                            <td style="width: 18%">
                                                <table style="width: 100%">
                                                    <tr>
                                                        <td style="width: 80%">
                                                            <asp:TextBox ID="txtStartDate_ViewEvent" Width="90%" runat="server" onkeypress="return false;"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 20%">
                                                            <img id="img4" runat="server" onclick="javascript:ViewEventAskConfirmation1();" src="~/Images/calendar_icon.png"
                                                                style="width: 20px; height: 20px; vertical-align: top; margin-top: -25%;" />
                                                            <ig:WebMonthCalendar ID="CalStart_ViewEvent" runat="server" ChangeMonthToDateClicked="true"
                                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                                StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;
                                                                margin-left: -23%">
                                                                <ClientEvents SelectionChanged="ViewEvent_set_str_date1" />
                                                            </ig:WebMonthCalendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="width: 10%">
                                                End Date:
                                            </td>
                                            <td style="width: 20%">
                                                <table style="width: 100%">
                                                    <tr>
                                                        <td style="width: 80%">
                                                            <asp:TextBox ID="txtEndDate_ViewEvent" Width="90%" runat="server" onkeypress="return false;"></asp:TextBox>
                                                        </td>
                                                        <td style="width: 20%">
                                                            <img id="img5" runat="server" onclick="javascript:ViewEventAskConfirmation2();" src="~/Images/calendar_icon.png"
                                                                style="width: 20px; height: 20px; vertical-align: top; margin-top: -25%;" />
                                                            <ig:WebMonthCalendar ID="CalEnd_ViewEvent" runat="server" ChangeMonthToDateClicked="true"
                                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                                StyleSetName="Default" SWidth="100px" Style="z-index: 10000; position: absolute;
                                                                margin-left: -23%">
                                                                <ClientEvents SelectionChanged="ViewEvent_set_str_date2" />
                                                            </ig:WebMonthCalendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td colspan="3">
                                    <table>
                                        <tr>
                                            <td Width="70px">
                                                Start Time:
                                            </td>
                                            <td >
                                                <div class='input_groupaddone'>
                                            <asp:TextBox ID="txtStarttime_ViewEvent" CssClass="time start" runat="server" Width="90px" Height="24px" style="text-align:left"></asp:TextBox>
                                            <i class="fa fa-clock-o fa-2x"></i>
                                        </div>
                                            </td>
                                            <td Width="70px">
                                                End Time:
                                            </td>
                                            <td>
                                                <div class='input_groupaddone'>
                                            <asp:TextBox ID="txtEndTime_ViewEvent" CssClass="time end" runat="server" Width="90px" Height="24px" style="text-align:left" />
                                            <i class="fa fa-clock-o fa-2x"></i>
                                        </div>
                                            </td>
                                            <td Width="70px">
                                                # of Nights:
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNoOfNight_ViewEvent" Style="width: 80%" runat="server"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <table style="width: 100%">
                                        <tr>
                                            <td colspan="7">
                                                Summary Counts
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width:120px;">
                                                Total Block Count
                                                </td>
                                            <td> 
                                                Available
                                                </td>
                                            <td>
                                                RSVP
                                            </td>
                                            <td>
                                                Picked Up
                                            </td>
                                            <td>
                                                No Show
                                            </td>
                                            <td>
                                                Cancelled
                                            </td>
                                            <td >
                                                Wait Listed
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                               <asp:TextBox ID="txtTotalBlockCount_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtAvailable_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtRSVP_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtPickedUp_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtNoShow_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtCancelled_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                            <td>
                                               <asp:TextBox ID="txtWaitListed_ViewEvent" CssClass="SummaryCountTextBox" runat="server"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                        <div style="clear: both;">
                        </div>
                        <script src="JS/jquery.min.js" type="text/javascript"></script>
                        <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
                        <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
                        <script type="text/javascript" language="javascript">


                            $(document).ready(function () {
                                document.getElementById("<%=CalStart_ViewEvent.ClientID %>").style.display = 'none';
                                document.getElementById("<%=CalEnd_ViewEvent.ClientID %>").style.display = 'none';

                                $("#txtStarttime_ViewEvent").timepicker();
                                $("#txtEndTime_ViewEvent").timepicker();

                            });

                            function Cancel() {
                                parent.idHideDialogBox.click();
                            }


                            function ViewEvent_set_str_date1(sender, args) {

                                var vardate = new String(args.get_dates()[0]);
                                var Dt = args.get_dates()[0];
                                document.getElementById("<%=txtStartDate_ViewEvent.ClientID %>").focus();

                                document.getElementById("<%=txtStartDate_ViewEvent.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                document.getElementById("<%=CalStart_ViewEvent.ClientID %>").style.display = 'none';


                                ViewEventCheckDate();
                            }
                            function ViewEvent_set_str_date2(sender, args) {
                                var vardate = new String(args.get_dates()[0]);
                                var Dt = args.get_dates()[0];
                                document.getElementById("<%=txtEndDate_ViewEvent.ClientID %>").focus();

                                document.getElementById("<%=txtEndDate_ViewEvent.ClientID %>").value = Dt.format("MM/dd/yyyy");
                                document.getElementById("<%=CalEnd_ViewEvent.ClientID %>").style.display = 'none';

                                ViewEventCheckDate();
                            }


                            function ViewEventAskConfirmation1() {

                                if (document.getElementById("<%=CalStart_ViewEvent.ClientID %>").style.display == 'block') {
                                    document.getElementById("<%=CalStart_ViewEvent.ClientID %>").style.display = 'none';
                                }
                                else if (document.getElementById("<%=CalStart_ViewEvent.ClientID %>").style.display == 'none') {
                                    document.getElementById("<%=CalStart_ViewEvent.ClientID %>").style.display = 'block';
                                }

                            }

                            function ViewEventAskConfirmation2() {

                                if (document.getElementById("<%=CalEnd_ViewEvent.ClientID %>").style.display == 'block') {
                                    document.getElementById("<%=CalEnd_ViewEvent.ClientID %>").style.display = 'none';
                                }
                                else if (document.getElementById("<%=CalEnd_ViewEvent.ClientID %>").style.display == 'none') {
                                    document.getElementById("<%=CalEnd_ViewEvent.ClientID %>").style.display = 'block';
                                }
                            }


                            function ViewEventCheckDate() {

                                var objFromDate = document.getElementById("<%=txtStartDate_ViewEvent.ClientID %>").value;
                                var objToDate = document.getElementById("<%=txtEndDate_ViewEvent.ClientID %>").value;

                                if (objFromDate.trim() != "" && objToDate.trim() != "") {

                                    var date1 = new Date(objFromDate);
                                    var date2 = new Date(objToDate);


                                    if (date1 > date2) {
                                        alert("Start date should be less than End Date");
                                        document.getElementById("<%=txtEndDate_ViewEvent.ClientID%>").value = "";
                                        return false;
                                    }
                                }
                            }



                            //////////////

                        </script>
                    </div>
                    <div style="clear: both;">
                        <br />
                    </div>
                    </ContentTemplate>
                    </asp:UpdatePanel>

                    <div id="div2" runat="server" style="width: 100%">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <ig:WebHierarchicalDataGrid ID="whdgViewEventScheduleGrid" runat="server" Width="100%"
                                    InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    DataKeyFields="BlockID" Key="BlockID">
                                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                        SlideOpenDuration="300" />
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="BlockID" Hidden="true" Key="BlockID" Header-Text="Block ID"
                                            Width="15%">
                                            <Header Text="BlockID"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="BlockName" DataFieldName="BlockName" Header-Text="Block Name"
                                            Width="25%">
                                            <Header Text="Block Name"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="BlockCount" DataFieldName="BlockCount" Hidden="false">
                                            <Header Text="Block Count" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="Available" DataFieldName="Available" Hidden="false">
                                            <Header Text="Available" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="RSVP" DataFieldName="RSVP" Hidden="false">
                                            <Header Text="RSVP" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="PickedUp" DataFieldName="PickedUp" Hidden="false">
                                            <Header Text="Picked Up" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="NoShow" DataFieldName="NoShow" Hidden="false">
                                            <Header Text="No Show" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="Cancelled" DataFieldName="Cancelled" Hidden="false">
                                            <Header Text="Cancelled" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField Key="WaitList" DataFieldName="WaitList" Hidden="false">
                                            <Header Text="WaitList" />
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="EditChild" Width="20%">
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("BlockID") %>' />
                                                <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteChildRow(); return false;"
                                                    ImageUrl="~/Images/delete_icon.png" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:EditingCore Enabled="true" EnableInheritance="true" AutoCRUD="false">
                                            <Behaviors>
                                                <ig:RowDeleting EnableInheritance="true" />
                                                <ig:RowAdding EnableInheritance="true">
                                                </ig:RowAdding>
                                            </Behaviors>
                                        </ig:EditingCore>
                                        <ig:Selection RowSelectType="Single" CellClickAction="Row">
                                        </ig:Selection>
                                        <ig:Paging PageSize="20">
                                        </ig:Paging>
                                        <ig:Sorting>
                                        </ig:Sorting>
                                        <ig:Filtering>
                                            <ColumnFilters>
                                            </ColumnFilters>
                                        </ig:Filtering>
                                    </Behaviors>
                                </ig:WebHierarchicalDataGrid>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div>
                        <asp:Panel ID="Panel5" runat="server" CssClass="NewLine">
                            <div class="GoRight">
                                <asp:Button ID="btnSave_ViewEvent" runat="server" CssClass="btn small" Text="Save" />
                                <asp:Button ID="btnCancel_viewEvent" runat="server" CssClass="btn small" Text="Cancel" OnClick="btnCancelViewEvent_Click" />
                            </div>
                        </asp:Panel>
                    </div>
         
    </form>
</body>
</html>
