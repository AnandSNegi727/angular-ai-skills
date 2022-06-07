<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OfferSearch.aspx.cs" Inherits="ATI.Loyalty.WebApp.OfferSearch" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Offer Search</title>
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <!--javascript-->
    <script src="JS/jquery-1.8.3.min.js" type="text/javascript"></script>
    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>
    <link href="JS/jquery.timepicker.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script type="text/javascript">
         $(document).ready(function () {
             document.getElementById("CampaginCalendarViewmaster").style.display = 'none';
             document.getElementById("CampaginCalendarViewmaster1").style.display = 'none';

             document.getElementById("OfferCalendarViewmaster").style.display = 'none';
             document.getElementById("OfferCalendarViewmaster1").style.display = 'none';
         });

         function Cancel() {
             parent.idHideDialogBox.click();
         }

        
         function Campaign_set_str_date1(sender, args) {

             var vardate = new String(args.get_dates()[0]);
             var Dt = args.get_dates()[0];
             document.getElementById("txtCampaginStartDate").focus();

             document.getElementById("txtCampaginStartDate").value = Dt.format("MM/dd/yyyy");
             document.getElementById("CampaginCalendarViewmaster").style.display = 'none';
             CheckDateCampaign();
         }
         function Campaign_set_str_date2(sender, args) {
             var vardate = new String(args.get_dates()[0]);
             var Dt = args.get_dates()[0];
             document.getElementById("txtCampaginEndDate").focus();

             document.getElementById("txtCampaginEndDate").value = Dt.format("MM/dd/yyyy");
             document.getElementById("CampaginCalendarViewmaster1").style.display = 'none';

             CheckDateCampaign();
         }

         function Offer_set_str_date1(sender, args) {

             var vardate = new String(args.get_dates()[0]);
             var Dt = args.get_dates()[0];
             document.getElementById("txtOfferStartDate").focus();

             document.getElementById("txtOfferStartDate").value = Dt.format("MM/dd/yyyy");
             document.getElementById("OfferCalendarViewmaster").style.display = 'none';
             CheckDateOffer();
         }

         function Offer_set_str_date2(sender, args) {
             var vardate = new String(args.get_dates()[0]);
             var Dt = args.get_dates()[0];
             document.getElementById("txtOfferEndDate").focus();

             document.getElementById("txtOfferEndDate").value = Dt.format("MM/dd/yyyy");
             document.getElementById("OfferCalendarViewmaster1").style.display = 'none';
             CheckDateOffer();
         }


         function CampaginAskConfirmation1() {
             if (document.getElementById("CampaginCalendarViewmaster").style.display == 'block') {
                 document.getElementById("CampaginCalendarViewmaster").style.display = 'none';
             }
             else if (document.getElementById("CampaginCalendarViewmaster").style.display == 'none') {
                 document.getElementById("CampaginCalendarViewmaster").style.display = 'block';
             }

         }
         function CampaginAskConfirmation2() {
             if (document.getElementById("CampaginCalendarViewmaster1").style.display == 'block') {
                 document.getElementById("CampaginCalendarViewmaster1").style.display = 'none';
             }
             else if (document.getElementById("CampaginCalendarViewmaster1").style.display == 'none') {
                 document.getElementById("CampaginCalendarViewmaster1").style.display = 'block';
             }

         }

         function OfferAskConfirmation1() {

             if (document.getElementById("OfferCalendarViewmaster").style.display == 'block') {
                 document.getElementById("OfferCalendarViewmaster").style.display = 'none';
             }
             else if (document.getElementById("OfferCalendarViewmaster").style.display == 'none') {
             
                 document.getElementById("OfferCalendarViewmaster").style.display = 'block';
             }

         }
         function OfferAskConfirmation2() {
             if (document.getElementById("OfferCalendarViewmaster1").style.display == 'block') {
                 document.getElementById("OfferCalendarViewmaster1").style.display = 'none';
             }
             else if (document.getElementById("OfferCalendarViewmaster1").style.display == 'none') {
             
                 document.getElementById("OfferCalendarViewmaster1").style.display = 'block';
             }

         }

         function CheckDateOffer() {

             var objFromDate = document.getElementById("txtOfferStartDate").value;
             var objToDate = document.getElementById("txtOfferEndDate").value;

             if (objFromDate.trim() != "" && objToDate.trim() != "") {

                 var date1 = new Date(objFromDate);
                 var date2 = new Date(objToDate);


                 if (date1 > date2) {
                     alert("Start date should be less than End Date");
                     document.getElementById("txtOfferEndDate").value = "";
                     return false;
                 }
             }
         }
         function CheckDateCampaign() {

             var objFromDate = document.getElementById("txtCampaginStartDate").value;
             var objToDate = document.getElementById("txtCampaginEndDate").value;

             if (objFromDate.trim() != "" && objToDate.trim() != "") {

                 var date1 = new Date(objFromDate);
                 var date2 = new Date(objToDate);


                 if (date1 > date2) {
                     alert("Start date should be less than End Date");
                     document.getElementById("txtCampaginEndDate").value = "";
                     return false;
                 }
             }
         }
       
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="pnlCampaignClear" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div>
                    <table style="width: 100%">
                        <tr>
                            <td>
                                <asp:Label ID="lblCampaignName" runat="server" Text="Campaign Name" CssClass="GoLeft"
                                    Style="width: 85%;"></asp:Label>
                                <asp:TextBox ID="txtCampaignName" TextMode="SingleLine" runat="server" Style="width: 230px;"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCampaignId" runat="server" Text="Campaign ID" CssClass="GoLeft"
                                    Style="width: 85%;"></asp:Label>
                                <asp:TextBox ID="txtCampaignId" TextMode="SingleLine" runat="server" Style="width: 85%;"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCampaginStartDate" runat="server" Text="Start Date" CssClass="GoLeft"
                                    Style="width: 85%;"></asp:Label>
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtCampaginStartDate" TextMode="SingleLine" runat="server" Style="width: 95%;"></asp:TextBox>
                                        </td>
                                        <td>
                                            <img id="imgCampaginStartDate" runat="server" onclick="javascript:CampaginAskConfirmation1();"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                margin-top: -50%;" />
                                            <ig:WebMonthCalendar ID="CampaginCalendarViewmaster" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" swidth="100px" Style="z-index: 10000; position: absolute;
                                                margin-left: -27%">
                                                <ClientEvents SelectionChanged="Campaign_set_str_date1" />
                                            <ClientEvents SelectionChanged="Campaign_set_str_date1" /></ig:WebMonthCalendar>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td>
                                <asp:Label ID="lblCampaginEndDate" runat="server" Text="End Date" CssClass="GoLeft"
                                    Style="width: 100%;"></asp:Label>
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtCampaginEndDate" TextMode="SingleLine" runat="server" Style="width: 95%;"></asp:TextBox>
                                        </td>
                                        <td>
                                            <img id="imgCampaginEndDate" runat="server" onclick="javascript:CampaginAskConfirmation2();"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                margin-top: -50%;" />
                                            <ig:WebMonthCalendar ID="CampaginCalendarViewmaster1" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" swidth="100px" Style="z-index: 10000; position: absolute;
                                                margin-left: -28%">
                                                <ClientEvents SelectionChanged="Campaign_set_str_date2" />
                                            <ClientEvents SelectionChanged="Campaign_set_str_date2" /></ig:WebMonthCalendar>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOfferName" runat="server" Text="Offer Name" CssClass="GoLeft" Style="width: 85%;"></asp:Label>
                                <asp:TextBox ID="txtOfferName" TextMode="SingleLine" runat="server" Style="width: 230px;"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOfferId" runat="server" Text="Offer ID" CssClass="GoLeft" Style="width: 85%;"></asp:Label>
                                <asp:TextBox ID="txtOfferId" TextMode="SingleLine" runat="server" Style="width: 85%;"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblOfferStartDate" runat="server" Text="Start Date" CssClass="GoLeft"
                                    Style="width: 85%;"></asp:Label>
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtOfferStartDate" onkeypress="return false;" TextMode="SingleLine"
                                                runat="server" Style="width: 95%;"></asp:TextBox>
                                        </td>
                                        <td>
                                            <img id="imgOfferStartDate" runat="server" onclick="javascript:OfferAskConfirmation1();"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                margin-top: -50%;" />
                                            <ig:WebMonthCalendar ID="OfferCalendarViewmaster" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" swidth="100px" Style="z-index: 10000; position: absolute;
                                                margin-left: -27%">
                                                <ClientEvents SelectionChanged="Offer_set_str_date1" />
                                            <ClientEvents SelectionChanged="Offer_set_str_date1" /></ig:WebMonthCalendar>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="End Date" CssClass="GoLeft" Style="width: 100%;"></asp:Label>
                                <table style="width: 100%;">
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="txtOfferEndDate" onkeypress="return false;" TextMode="SingleLine"
                                                runat="server" Style="width: 95%;"></asp:TextBox>
                                        </td>
                                        <td>
                                            <img id="imgOfferEndDate" runat="server" onclick="javascript:OfferAskConfirmation2();"
                                                src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: top;
                                                margin-top: -50%;" />
                                            <ig:WebMonthCalendar ID="OfferCalendarViewmaster1" runat="server" ChangeMonthToDateClicked="true"
                                                CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                                StyleSetName="Default" swidth="100px" Style="z-index: 10000; position: absolute;
                                                margin-left: -28%">
                                                <ClientEvents SelectionChanged="Offer_set_str_date2" />
                                            <ClientEvents SelectionChanged="Offer_set_str_date2" /></ig:WebMonthCalendar>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <table style="width: 100%">
                                    <tr>
                                        <td style="width: 33%;">
                                            <asp:Label ID="lblOfferType" runat="server" Text="Offer Type" CssClass="GoLeft" Style="width: 85%;"></asp:Label>
                                            <asp:DropDownList ID="ddlOfferType" runat="server" Style="width: 98%;" AutoPostBack="True"
                                                OnSelectedIndexChanged="PopulateOfferSubType">
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 33%;">
                                            <asp:Label ID="lblOfferSubType" runat="server" Text="Offer Subtype" CssClass="GoLeft"
                                                Style="width: 85%;"></asp:Label>
                                            <asp:DropDownList ID="ddlOfferSubType" runat="server" Style="width: 98%;">
                                            </asp:DropDownList>
                                        </td>
                                        <td style="width: 33%;">
                                            <asp:Label ID="lblProperty" runat="server" Text="Property" CssClass="GoLeft" Style="width: 85%;"></asp:Label>
                                            <asp:DropDownList ID="ddlProperty" runat="server" Style="width: 98%;">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnClear" />
            </Triggers>
        </asp:UpdatePanel>
        <asp:Panel ID="Panel3" runat="server" CssClass="NewLine">
            <div class="GoRight mrgn-rght10px">
                <br />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn small " />
                <asp:Button ID="btnOfferSearch" runat="server" Visible="true" Text="Search" CssClass=" btn small"
                    OnClick="btnOfferSearch_Click" />
            </div>
        </asp:Panel>
        <div id="dvOfferGrid">
            <asp:UpdatePanel ID="uppnlCampgainGrid" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <ig:WebDataGrid ID="grdCampaign" runat="server" Width="99%" Height="300px" border="0"
                        ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                        autogeneratebands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                        <Columns>
                            <ig:BoundDataField DataFieldName="CampaignID" Key="CampaignID" Hidden="true">
                                <Header Text="ID"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="CampaignName" Key="CampaignName">
                                <Header Text="Campaign Name"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="OfferName" Key="OfferName">
                                <Header Text="Offer Name"></Header>
                            </ig:BoundDataField>
                             <ig:BoundDataField DataFieldName="OfferID" Key="OfferID">
                                <Header Text="Offer ID"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}">
                                <Header Text="Start Date"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy}">
                                <Header Text="End Date"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="propertyName" Key="propertyName">
                                <Header Text="Property"></Header>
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
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="btnClear" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
        <asp:Panel ID="pnlAddCancelOffer" runat="server" CssClass="NewLine">
            <div class="GoRight mrgn-rght10px">
                <br />
                <asp:Button ID="btnOfferCancel" runat="server" OnClick="btnOfferCancel_Click" Text="Cancel"
                    CssClass="btn small " />
                <asp:Button ID="btnOfferAdd" runat="server" Visible="true" Text="Add" CssClass=" btn small" OnClick="btnOfferAdd_Click" />
            </div>
        </asp:Panel>
    </div>
    </form>
</body>
</html>
