<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CampaignManagement.aspx.cs"
    MasterPageFile="~/ATI.Loyalty.WebApp.Master" Inherits="ATI.Loyalty.WebApp.CampaignManagement" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="igEdit" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="HomeContent" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .WrapTextClass
        {
            word-break: break-all;
        }
    </style>
    <script language="javascript">
        //                $(document).ready(function () {
        //                    $("div").each(function () {
        //                        if ($(this).css('width') == '48%') {
        //                            $(this).css('float', 'left');
        //                        }
        //                        if ($(this).css('width') == '49%') {
        //                            $(this).css('float', 'right');
        //                        }
        //                    });
        //                });
        function LaunchRedemptionsPopup() {
            sessionStorage.setItem("CurrentUrl", window.location.href);
            launchWindow('#dialog1', 'Redemptions_Popup.aspx?Child=0', 'Redemptions', 1);
            return false;
        }
        function AskConfirmationtxtStartDate() {
            if (document.getElementById('<%=CalendarViewmasterStartDate.ClientID %>').style.display == 'block') {
                document.getElementById('<%=CalendarViewmasterStartDate.ClientID %>').style.display = 'none';
            }
            else {
                document.getElementById('<%=CalendarViewmasterStartDate.ClientID %>').style.display = 'block';
            }
        }

        function set_str_StartDate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%= txtStartDate.ClientID %>').focus();
            document.getElementById('<%= txtStartDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=CalendarViewmasterStartDate.ClientID %>').style.display = 'none';
        }


        function AskConfirmationEndDate() {
            if (document.getElementById('<%=CalendarViewmasterEndDate.ClientID %>').style.display == 'block') {
                document.getElementById('<%=CalendarViewmasterEndDate.ClientID %>').style.display = 'none';
            }
            else {
                document.getElementById('<%=CalendarViewmasterEndDate.ClientID %>').style.display = 'block';
            }
        }

        function set_str_EndDatedate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%= txtEndDate.ClientID %>').focus();
            document.getElementById('<%= txtEndDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=CalendarViewmasterEndDate.ClientID %>').style.display = 'none';
        }

        function ValidateSearch() {
            var txtStartDate = document.getElementById("ctl00_ContentPlaceHolder1_txtStartDate");
            var txtEndDate = document.getElementById("ctl00_ContentPlaceHolder1_txtEndDate");

            if (txtStartDate.value != "  /  /    " && txtStartDate.value != "") {
                if (!isDateWithValidYear(txtStartDate.value)) {
                    txtStartDate.value = "";
                    PumaMessage("Start date should be correct!", "Error");
                    return false;
                }
            }

            if (txtEndDate.value != "  /  /    " && txtEndDate.value != "") {
                if (!isDateWithValidYear(txtEndDate.value)) {
                    txtEndDate.value = "";
                    PumaMessage("End date should be correct!", "Error");
                    return false;
                }
            }
        }


        function isDateWithValidYear(dateStr) {
            var datePat = /^(\d{1,2})(\/|-)(\d{1,2})\2(\d{2}|\d{4})$/;

            var matchArray = dateStr.match(datePat); // is the format ok?
            if (matchArray == null) {
                //alert("Date is not in a valid format.")
                return false;
            }

            month = matchArray[1]; // parse date into variables
            day = matchArray[3];
            year = matchArray[4];


            if (month < 1 || month > 12) { // check month range
                //alert("Month must be between 1 and 12.");
                return false;
            }

            if (day < 1 || day > 31) {
                //alert("Day must be between 1 and 31.");
                return false;
            }

            if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
                //alert("Month "+month+" doesn't have 31 days!")
                return false
            }

            if (month == 2) {
                // check for february 29th
                var isleap = (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0));
                if (day > 29 || (day == 29 && !isleap)) {
                    //alert("February " + year + " doesn't have " + day + " days!");
                    return false;
                }
            }

            return true;  // date is valid
        }
        function PumaMessage(msg, title) {
            if (itr1 == 0) {

                var id = '#dialog2';
                //Get the screen height and width
                var maskHeight = $(document).height();
                var maskWidth = $(window).width();

                //Set heigth and width to mask to fill up the whole screen
                $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

                //transition effect		
                $('#mask').fadeIn(500);
                $('#mask').fadeTo("slow", 0.5);

                //Get the window height and width
                var winH = $(window).height();
                var winW = $(window).width();

                //Set the popup window to center
                $(id).css('top', winH / 2 - $(id).height());
                $(id).css('left', winW / 2 - $(id).width() / 2);

                //transition effect
                $(id).fadeIn(2000);
                itr1 = 0;
                var dvtitle = document.getElementById("popupheader2");

                var dvmsg = document.getElementById("dvpopupmsg1");

                dvmsg.innerHTML = msg;
                dvtitle.innerHTML = title;

                $('.window #close').click(function () {
                    $('#mask').hide();
                    $('.window').hide();

                });

                $('.window #button').click(function () {
                    $('#mask').hide();
                    $('.window').hide();
                });

            }
        }
        function ClearSegement(obj) {
            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();
            var _defSet = 0;
            $('.ig-dialog-confirmation').css('display', 'block');
            document.getElementById('divConfirmation').innerHTML = '<div class="popup-header bg-color">Confirmation</div><div class="popup-content-page"><div class="TextCenter"><br />Are you sure you want to clear the Segment ?<br /><br /><button class="btn small" onclick="return ConfirmYes();">Yes</button> <button class="btn small" onclick="return ConfirmNo(e)">No</button></div></div>';
            //Set the popup window to center
            $('#divConfirmation').css('top', (winH + _defSet) / 2 - $('#divConfirmation').height());
            $('#divConfirmation').css('left', winW / 2 - $('#divConfirmation').width() / 2);

        }
        function ConfirmYes() {
            alert('ConfirmYes');
            $('#hdnBtnStatus').val("True");
            $('.ig-dialog-confirmation').css('display', 'none');
            return true;
        }

        function ConfirmNo(e) {
            alert('ConfirmNo');
            $('#hdnBtnStatus').val("False");
            $('.ig-dialog-confirmation').css('display', 'none');
            e.preventDefault();
            return false;
        }

    </script>
    <style type="text/css">
        #ctl00_ContentPlaceHolder1_pnlCampaign2 input:checked + label
        {
            background: #9E9595;
        }
        #ctl00_ContentPlaceHolder1_pnlSegment input:checked + label
        {
            background: #9E9595;
        }
        #ctl00_ContentPlaceHolder1_pnlMasterOffer input:checked + label
        {
            background: #9E9595;
        }
        .TextCenter
        {
            text-align: center;
            display: block;
            vertical-align: middle;
            padding-left: 4px;
            padding-top: 2px;
        }
        .ig-dialog-confirmation
        {
            display: none;
            border: solid 1px #666666;
        }
        
        .ig-dialog-confirmation .dialog_header
        {
            padding: 8px;
            font-weight: bold;
        }
        .ig-dialog-confirmation .dialog_content
        {
            margin: 20px 0;
            padding: 10px;
            text-align: center;
        }
        .ig-dialog-confirmation .dialog_footer
        {
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <div class="SubHeader RevColor H26">
        <span class="GoLeft">Campaign Management</span> <span style="margin-left: 500px;">Search</span></div>
    <asp:Panel ID="pnlCampaign" runat="server">
        <div style="width: 100%; padding-bottom: 6px; padding-top: 6px;">
            <table style="width: 100%">
                <tr>
                    <td style="width: 10%">
                        Campaign Code
                    </td>
                    <td style="width: 10%">
                        Campaign Name
                    </td>
                    <td style="width: 10%">
                        Start Date
                    </td>
                    <td style="width: 10%">
                        End Date
                    </td>
                    <td style="width: 35%">
                        Property
                    </td>
                </tr>
                <tr>
                    <td style="width: 10%; margin-top: 0px;">
                        <asp:TextBox ID="txtCampaignCode" runat="server" Width="100px"></asp:TextBox>
                    </td>
                    <td style="width: 10%; margin-top: 0px;">
                        <asp:TextBox ID="txtCampaignName" runat="server" Width="100px"></asp:TextBox>
                    </td>
                    <td style="width: 20%;">
                        <asp:TextBox ID="txtStartDate" runat="server" Width="100" CssClass="inputDate"></asp:TextBox>
                        <img id="imgStartDate" runat="server" onclick="javascript:AskConfirmationtxtStartDate();"
                            src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                        <ig:WebMonthCalendar ID="CalendarViewmasterStartDate" runat="server" ChangeMonthToDateClicked="true"
                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                            StyleSetName="Default" Width="100px" Style="z-index: 10000;">
                            <ClientEvents SelectionChanged="set_str_StartDate" />
                        </ig:WebMonthCalendar>
                    </td>
                    <td style="width: 20%;">
                        <asp:TextBox ID="txtEndDate" runat="server" Width="100" CssClass="inputDate"></asp:TextBox>
                        <img id="ImgEndDate" runat="server" onclick="javascript:AskConfirmationEndDate();"
                            src="~/Images/calendar_icon.png" style="width: 20px; height: 20px; vertical-align: middle;" />
                        <ig:WebMonthCalendar ID="CalendarViewmasterEndDate" runat="server" ChangeMonthToDateClicked="true"
                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                            StyleSetName="Default" Width="100px" Style="z-index: 10000;">
                            <ClientEvents SelectionChanged="set_str_EndDatedate" />
                        </ig:WebMonthCalendar>
                    </td>
                    <td style="width: 40%; top: 15px; position: relative">
                        <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Width="99%"
                            Height="51px"></asp:ListBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="5" align="right" style="width: 100%; top: 12px; position: relative">
                        <asp:Button ID="btnRetrieve" runat="server" Text="Retrieve Records" CssClass="btn small"
                            OnClientClick="return ValidateSearch();" OnClick="btnRetrieve_Click" Width="172px" />
                    </td>
                </tr>
            </table>
        </div>
    </asp:Panel>
    <table width="100%" style="border: 1px solid black; vertical-align: top">
        <tr style="background-color: ThreeDDarkShadow; color: White">
            <td style="border: 1px solid black">
                Campaign Code
            </td>
            <td style="border: 1px solid black">
                Segment Name
            </td>
            <td style="border: 1px solid black">
                Master Offer Name
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top">
                <asp:Panel ID="pnlCampaign2" runat="server" Style="height: 150px; overflow: auto">
                    <asp:CheckBoxList ID="chkCampaign" runat="server" AutoPostBack="true" OnSelectedIndexChanged="chkCampaign_SelectedIndexChanged">
                    </asp:CheckBoxList>
                </asp:Panel>
            </td>
            <td style="border: 2 solid black; vertical-align: top">
                <asp:Panel ID="pnlSegment" runat="server" Style="height: 150px; overflow: auto">
                    <asp:CheckBoxList ID="chkSegment" runat="server" AutoPostBack="true" OnSelectedIndexChanged="chkSegment_SelectedIndexChanged">
                    </asp:CheckBoxList>
                </asp:Panel>
            </td>
            <td style="vertical-align: top">
                <asp:Panel ID="pnlMasterOffer" runat="server" Style="height: 150px; overflow: auto">
                    <asp:CheckBoxList ID="chkMasterOffer" runat="server">
                    </asp:CheckBoxList>
                </asp:Panel>
            </td>
        </tr>
    </table>
    <table width="100%">
        <tr>
            <td colspan="3" align="right" style="width: 100%; top: 12px; position: relative">
                <asp:Button ID="btnSearchCampaign" runat="server" Text="Search" CssClass="btn small"
                    OnClick="btnSearchCampaign_Click" Width="172px" />
            </td>
        </tr>
    </table>
    <asp:ObjectDataSource runat="server" ID="StatusDataSource" SelectMethod="GetStatus"
        TypeName="ATI.Loyalty.WebApp.CampaignManagement"></asp:ObjectDataSource>
    <div id="DataGridWrapper">
        <div id="topContentContainer" style="margin-top: 25px; margin-bottom: 20px; width: 100%">
            <asp:Panel ID="pnlDefault" runat="server" DefaultButton="btnDefault">
                <asp:Button ID="btnDefault" CssClass="displayNone" runat="server" UseSubmitBehavior="false" />
                <ig:WebHierarchicalDataGrid ID="whgCampaign" runat="server" Max-Height="490px" Width="100%"
                    AutoCRUD="true" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                    StyleSetName="Default" DataKeyFields="CampaignID" Key="CampaignID" OnRowUpdating="whgCampaign_RowUpdating"
                    OnRowAdding="whgCampaign_RowAdding" EnableAjax="false" EnableDataViewState="true"
                    EnableViewState="false">
                    <EditorProviders>
                        <ig:DateTimeEditorProvider ID="DateInputProvider">
                            <EditorControl DisplayModeFormat="MM/dd/yyyy hh:mm tt" EditModeFormat="MM/dd/yyyy hh:mm tt">
                            </EditorControl>
                        </ig:DateTimeEditorProvider>
                        <ig:NumericEditorProvider ID="NumericInputProvider" />
                        <ig:DropDownProvider ID="DDLProvider">
                            <EditorControl ID="ddlStatus" runat="server" DisplayMode="DropDownList" DataSourceID="StatusDataSource"
                                TextField="Status" ValueField="Status">
                            </EditorControl>
                        </ig:DropDownProvider>
                    </EditorProviders>
                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                        SlideOpenDuration="300" />
                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                        SlideOpenDuration="300" />
                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                        SlideOpenDuration="300" />
                    <Columns>
                        <ig:BoundDataField DataFieldName="CampaignID" Key="CampaignID" Header-Text="ID">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CampaignCode" Key="CampaignCode" Header-Text="Campaign Code"
                            CssClass="WrapTextClass">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CampaignName" Key="CampaignName" Header-Text="Campaign Name">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CampaignStartDate" Key="CampaignStartDate" Header-Text="Start Date/Time"
                            DataType="System.DateTime" DataFormatString="{0: MM/dd/yyyy hh:mm tt}">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CampaignEndDate" Key="CampaignEndDate" Header-Text="End Date/Time"
                            DataType="System.DateTime" DataFormatString="{0: MM/dd/yyyy hh:mm tt}">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="VisibleAfterDate" Key="VisibleAfterDate" DataType="System.DateTime"
                            Header-Text="Visible After Date/Time" DataFormatString="{0: MM/dd/yyyy hh:mm tt}">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="SegmentCount" Key="SegmentCount" Header-Text="# of Segments">
                        </ig:BoundDataField>
                        <ig:TemplateDataField Key="CampaignRedemptions" Width="72px" Header-Text="# of Redemptions">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnlinkRedemptionsCampaign" Text='<%#Eval("CampaignRedemptions")%>'
                                    Enabled='<%# Eval("CampaignRedemptions").ToString() == "0/0" ? false : true %>'
                                    Visible="true" CommandArgument='<%#Eval("CampaignID")%>' OnClick="btnlinkRedemptionsCampaign_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </ig:TemplateDataField>
                        <ig:TemplateDataField Key="DeleteCampagin" Header-Text="">
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="btnDeleteCampagin" Text="Delete" Visible="true"
                                    CommandArgument='<%#Eval("CampaignID")%>' OnClick="btnDeleteCampagin_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </ig:TemplateDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation />
                        <ig:Selection RowSelectType="Single" CellClickAction="Row" />
                        <ig:EditingCore AutoCRUD="false">
                            <Behaviors>
                                <ig:RowAdding Alignment="Top" EditModeActions-EnableOnActive="true" EditModeActions-MouseClick="Double"
                                    Enabled="true">
                                    <ColumnSettings>
                                        <ig:RowAddingColumnSetting ColumnKey="CampaignID" ReadOnly="true" DefaultValueAsString="0" />
                                        <ig:RowAddingColumnSetting ColumnKey="CampaignStartDate" ReadOnly="true" DefaultValueAsString="1/1/1900" />
                                        <ig:RowAddingColumnSetting ColumnKey="CampaignEndDate" ReadOnly="true" DefaultValueAsString="1/1/1900" />
                                        <ig:RowAddingColumnSetting ColumnKey="VisibleAfterDate" EditorID="DateInputProvider" />
                                        <ig:RowAddingColumnSetting ColumnKey="SegmentCount" ReadOnly="true" DefaultValueAsString="0" />
                                        <ig:RowAddingColumnSetting ColumnKey="CampaignRedemptions" ReadOnly="true" />
                                    </ColumnSettings>
                                </ig:RowAdding>
                                <ig:CellEditing Enabled="true">
                                    <EditModeActions EnableF2="true" EnableOnActive="true" MouseClick="Double" />
                                    <ColumnSettings>
                                        <ig:EditingColumnSetting ColumnKey="CampaignID" ReadOnly="true" />
                                        <ig:EditingColumnSetting ColumnKey="CampaignStartDate" ReadOnly="true" />
                                        <ig:EditingColumnSetting ColumnKey="CampaignEndDate" ReadOnly="true" />
                                        <ig:EditingColumnSetting ColumnKey="VisibleAfterDate" EditorID="DateInputProvider" />
                                        <ig:EditingColumnSetting ColumnKey="SegmentCount" ReadOnly="true" />
                                        <ig:EditingColumnSetting ColumnKey="CampaignRedemptions" ReadOnly="true" />
                                    </ColumnSettings>
                                </ig:CellEditing>
                            </Behaviors>
                        </ig:EditingCore>
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Paging EnableInheritance="True" PageSize="5">
                        </ig:Paging>
                    </Behaviors>
                    <Bands>
                        <ig:Band Key="SegmentID" DataMember="Table1" AutoGenerateColumns="false" OnRowUpdating="Segment_RowUpdating"
                            OnRowAdding="Segment_RowAdding">
                            <Columns>
                                <ig:BoundDataField DataFieldName="CampaignID" Key="CampaignID" Hidden="true">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="SegmentID" Key="SegmentID" Header-Text="ID">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="SegmentName" Key="SegmentName" Header-Text="SegmentName">
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="OfferCount" Key="OfferCount" Header-Text="# of Offers">
                                </ig:BoundDataField>
                                <ig:TemplateDataField Key="PlayerCount" Header-Text="# of Player">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="linkPlayerCount" Text='<%#Eval("PlayerCount")%>'
                                            Enabled='<%# Eval("PlayerCount").ToString() == "0" ? false : true %>' Visible="true"
                                            CommandArgument='<%#Eval("SegmentID")%>' OnClick="linkPlayerCount_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:BoundDataField DataFieldName="SegmentStatus" Key="SegmentStatus" Header-Text="Status">
                                </ig:BoundDataField>
                                <ig:TemplateDataField Key="SegmentRedemptions" Header-Text="# of Redemptions">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnlinkRedemptionsSegment" Text='<%#Eval("SegmentRedemptions")%>'
                                            Enabled='<%# Eval("SegmentRedemptions").ToString() == "0/0" ? false : true %>'
                                            Visible="true" CommandArgument='<%#Eval("SegmentID")%>' OnClick="btnlinkRedemptionsSegment_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:TemplateDataField Key="DeleteSegment" Width="50px" Header-Text="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnDeleteSegment" Text="Delete" Visible="true"
                                            CommandArgument='<%#Eval("SegmentID")%>' OnClick="btnDeleteSegment_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                                <ig:TemplateDataField Key="ClearSegment" Width="50px" Header-Text="">
                                    <ItemTemplate>
                                        <asp:LinkButton runat="server" ID="btnClearSegment" Text="Clear" Visible="true" CommandArgument='<%#Eval("SegmentID")%>'
                                            OnClick="btnClearSegment_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                </ig:TemplateDataField>
                            </Columns>
                            <Behaviors>
                                <ig:EditingCore AutoCRUD="false">
                                    <Behaviors>
                                        <ig:RowAdding Alignment="Top" EditModeActions-EnableOnActive="true" EditModeActions-MouseClick="Double"
                                            Enabled="true">
                                            <ColumnSettings>
                                                <ig:RowAddingColumnSetting ColumnKey="CampaignID" ReadOnly="true" DefaultValueAsString="0" />
                                                <ig:RowAddingColumnSetting ColumnKey="SegmentID" ReadOnly="true" DefaultValueAsString="0" />
                                                <ig:RowAddingColumnSetting ColumnKey="OfferCount" ReadOnly="true" DefaultValueAsString="0" />
                                                <ig:RowAddingColumnSetting ColumnKey="PlayerCount" ReadOnly="true" DefaultValueAsString="0" />
                                                <ig:RowAddingColumnSetting ColumnKey="SegmentRedemptions" ReadOnly="true" />
                                                <ig:RowAddingColumnSetting ColumnKey="SegmentStatus" ReadOnly="true" DefaultValueAsString="true" />
                                            </ColumnSettings>
                                        </ig:RowAdding>
                                        <ig:CellEditing Enabled="true">
                                            <EditModeActions EnableF2="true" EnableOnActive="true" MouseClick="Double" />
                                            <ColumnSettings>
                                                <ig:EditingColumnSetting ColumnKey="SegmentID" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="OfferCount" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="PlayerCount" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="SegmentRedemptions" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="SegmentStatus" ReadOnly="true" />
                                            </ColumnSettings>
                                        </ig:CellEditing>
                                    </Behaviors>
                                </ig:EditingCore>
                            </Behaviors>
                            <Bands>
                                <ig:Band Key="OfferID" DataMember="Table2" AutoGenerateColumns="false" OnRowAdding="OfferMaster_RowAdding"
                                    OnRowUpdating="OfferMaster_RowUpdating">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="OfferID" Key="OfferID" Header-Text="ID">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferCode" Key="OfferCode" Header-Text="Offer Code">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferType" Key="OfferType" Header-Text="Offer Type">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferName" Key="OfferName" Header-Text="Offer Name">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Description" Key="Description" Header-Text="Description">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferMasterStartDate" Key="OfferMasterStartDate"
                                            DataFormatString="{0: MM/dd/yyyy hh:mm tt}" DataType="System.DateTime" Header-Text="Start Date/Time">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferMasterEndDate" Key="OfferMasterEndDate" Header-Text="End Date/Time"
                                            DataType="System.DateTime" DataFormatString="{0: MM/dd/yyyy hh:mm tt}">
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="OfferMasterRedemptions" Header-Text="# of Redemptions">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="btnlinkRedemptionsOffers" Text='<%#Eval("OfferMasterRedemptions")%>'
                                                    Enabled='<%# Eval("OfferMasterRedemptions").ToString() == "0/0" ? false : true %>'
                                                    Visible="true" CommandArgument='<%#Eval("OfferID")%>' OnClick="btnlinkRedemptionsOffers_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:BoundDataField DataFieldName="Amount" Key="Amount" DataFormatString="{0:c}" Header-Text="Amount">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Printable" Key="Printable" Header-Text="Printable">
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferMasterStatus" Key="OfferMasterStatus" Header-Text="Status">
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="DeleteMasterOffer" Header-Text="">
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="btnDeleteMasterOffer" Text="Delete" Visible="true"
                                                    CommandArgument='<%#Eval("OfferID")%>' OnClick="btnDeleteMasterOffer_Click"></asp:LinkButton>
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:EditingCore AutoCRUD="false">
                                            <Behaviors>
                                                <ig:RowAdding Alignment="Top" EditModeActions-EnableOnActive="true" EditModeActions-MouseClick="Double"
                                                    Enabled="true">
                                                    <ColumnSettings>
                                                        <ig:RowAddingColumnSetting ColumnKey="OfferMasterStatus" ReadOnly="true" DefaultValueAsString="true" />
                                                        <ig:RowAddingColumnSetting ColumnKey="Printable" EditorID="DDLProvider" DefaultValueAsString="true" />
                                                        <ig:RowAddingColumnSetting ColumnKey="OfferMasterStartDate" EditorID="DateInputProvider" />
                                                        <ig:RowAddingColumnSetting ColumnKey="OfferMasterEndDate" EditorID="DateInputProvider" />
                                                        <ig:RowAddingColumnSetting ColumnKey="Amount" EditorID="NumericInputProvider" />
                                                        <ig:RowAddingColumnSetting ColumnKey="OfferMasterRedemptions" ReadOnly="true" />
                                                        <ig:RowAddingColumnSetting ColumnKey="OfferID" ReadOnly="true" DefaultValueAsString="0" />
                                                    </ColumnSettings>
                                                </ig:RowAdding>
                                                <ig:CellEditing Enabled="true">
                                                    <EditModeActions EnableF2="true" EnableOnActive="true" MouseClick="Double" />
                                                    <ColumnSettings>
                                                        <ig:EditingColumnSetting ColumnKey="OfferMasterStatus" EditorID="DDLProvider" />
                                                        <ig:EditingColumnSetting ColumnKey="Printable" EditorID="DDLProvider" />
                                                        <ig:EditingColumnSetting ColumnKey="OfferMasterStartDate" EditorID="DateInputProvider" />
                                                        <ig:EditingColumnSetting ColumnKey="OfferMasterEndDate" EditorID="DateInputProvider" />
                                                        <ig:EditingColumnSetting ColumnKey="Amount" EditorID="NumericInputProvider" />
                                                        <ig:EditingColumnSetting ColumnKey="OfferMasterRedemptions" ReadOnly="true" />
                                                        <ig:EditingColumnSetting ColumnKey="OfferID" ReadOnly="true" />
                                                    </ColumnSettings>
                                                </ig:CellEditing>
                                            </Behaviors>
                                        </ig:EditingCore>
                                    </Behaviors>
                                    <Bands>
                                        <ig:Band Key="BlackoutDateId" DataMember="Table3" Width="48%" AutoGenerateColumns="false"
                                            OnRowAdding="Blackout_RowAdding" OnRowUpdating="Blackout_RowUpdating">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="BlackoutDateId" Key="BlackoutDateId" Hidden="true">
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataType="System.DateTime"
                                                    Header-Text="Blackout Start Date" DataFormatString="{0:MM/dd/yyyy hh:mm tt}">
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataType="System.DateTime"
                                                    Header-Text="Blackout End Date" DataFormatString="{0:MM/dd/yyyy hh:mm tt}">
                                                </ig:BoundDataField>
                                            </Columns>
                                            <Behaviors>
                                                <ig:EditingCore AutoCRUD="false">
                                                    <Behaviors>
                                                        <ig:RowAdding Alignment="Top" EditModeActions-EnableOnActive="true" EditModeActions-MouseClick="Double"
                                                            Enabled="true">
                                                            <ColumnSettings>
                                                                <ig:RowAddingColumnSetting ColumnKey="BlackoutDateId" DefaultValueAsString="0" />
                                                                <ig:RowAddingColumnSetting ColumnKey="StartDate" EditorID="DateInputProvider" />
                                                                <ig:RowAddingColumnSetting ColumnKey="EndDate" EditorID="DateInputProvider" />
                                                            </ColumnSettings>
                                                        </ig:RowAdding>
                                                        <ig:CellEditing Enabled="true">
                                                            <EditModeActions EnableF2="true" EnableOnActive="true" MouseClick="Double" />
                                                            <ColumnSettings>
                                                                <ig:EditingColumnSetting ColumnKey="StartDate" EditorID="DateInputProvider" />
                                                                <ig:EditingColumnSetting ColumnKey="EndDate" EditorID="DateInputProvider" />
                                                            </ColumnSettings>
                                                        </ig:CellEditing>
                                                    </Behaviors>
                                                </ig:EditingCore>
                                            </Behaviors>
                                        </ig:Band>
                                        <ig:Band Key="OfferMasterPropertyID" Width="49%" DataMember="Table4" AutoGenerateColumns="false"
                                            OnRowUpdating="OfferMasterProperty_RowUpdating">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="OfferMasterID" Key="OfferMasterID" Hidden="true">
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="PropertyID" Key="PropertyID" Hidden="true">
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="Status" Key="Status" Header-Text="Status">
                                                </ig:BoundDataField>
                                            </Columns>
                                            <Behaviors>
                                                <ig:EditingCore AutoCRUD="false">
                                                    <Behaviors>
                                                        <ig:CellEditing Enabled="true">
                                                            <EditModeActions EnableF2="true" EnableOnActive="true" MouseClick="Double" />
                                                            <ColumnSettings>
                                                                <ig:EditingColumnSetting ColumnKey="Status" EditorID="DDLProvider" />
                                                                <ig:EditingColumnSetting ColumnKey="PropertyName" ReadOnly="true" />
                                                            </ColumnSettings>
                                                        </ig:CellEditing>
                                                    </Behaviors>
                                                </ig:EditingCore>
                                            </Behaviors>
                                        </ig:Band>
                                    </Bands>
                                </ig:Band>
                            </Bands>
                        </ig:Band>
                    </Bands>
                </ig:WebHierarchicalDataGrid>
            </asp:Panel>
        </div>
    </div>
    <ig:WebDialogWindow ID="wdwOfferPlayerPopup" runat="server" Height="500px" InitialLocation="Centered"
        Modal="True" Moveable="False" Width="600px" Visible="false">
        <ContentPane>
            <Template>
                <div style="height: 10px">
                    <table width="100%" style="height: 15px">
                        <tr>
                            <td align="right">
                                <asp:Button ID="btnSaveCSV" runat="server" Text="Save as CSV" CssClass="btn small"
                                    OnClick="btnSaveCSV_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
                <div style="margin-top: 30px; overflow: auto" align="center">
                    <ig:WebDataGrid ID="gridPlyaerByOffer" runat="server" Width="99.8%" InitialDataBindDepth="-1"
                        AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0"
                        StyleSetName="Default">
                        <Columns>
                            <ig:BoundDataField DataFieldName="PlayerID" Key="PlayerID" Header-Text="Player ID">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="FirstName" Key="FirstName" Header-Text="FirstName ID">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="LastName" Key="LastName" Header-Text="LastName">
                            </ig:BoundDataField>
                        </Columns>
                        <Behaviors>
                            <ig:Filtering EnableInheritance="True">
                            </ig:Filtering>
                        </Behaviors>
                    </ig:WebDataGrid>
                </div>
            </Template>
        </ContentPane>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwRedemptionsPopup" runat="server" Height="550px" InitialLocation="Centered"
        Modal="True" Moveable="False" Width="980px">
        <ContentPane>
            <Template>
                <div style="margin-top: 0px;" align="center">
                    <ig:WebDataGrid ID="wdgRedemptions" runat="server" Width="99.8%" InitialDataBindDepth="-1"
                        AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0"
                        DataKeyFields="UniversalPlayerID" key="UniversalPlayerID" StyleSetName="Default">
                        <Columns>
                            <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID" Header-Text="Player ID">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Barcode" Key="Barcode" Header-Text="Player Offer Barcode Value">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="OfferCode" Key="OfferCode" Header-Text="Offer Code">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="OfferType" Key="OfferType" Header-Text="Offer Type">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Description" Key="Description" Header-Text="Offer Description">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="AlternateDesciption" Key="AlternateDesciption"
                                Header-Text="Bonus Rewards">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" Header-Text="Start Date/Time">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" Header-Text="End Date/Time">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="StartDate" Key="VisibleStartDate" Header-Text="Externally Viewable StartDate/Time">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="EndDate" Key="VisibleEndDate" Header-Text="Externally Viewable EndDate/Time">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Amount" Key="Amount" DataFormatString="{0:c}" Header-Text="Amount">
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Status" Key="Status" Header-Text="Status">
                            </ig:BoundDataField>
                        </Columns>
                        <Behaviors>
                            <ig:Filtering EnableInheritance="True">
                            </ig:Filtering>
                            <ig:Paging EnableInheritance="True" PageSize="5">
                            </ig:Paging>
                        </Behaviors>
                    </ig:WebDataGrid>
                </div>
            </Template>
        </ContentPane>
    </ig:WebDialogWindow>
    <div id="dialog2" class="window1" style="width: 300px; height: 220px; border: 1px solid black">
        <div id="popupheader2" class="popup-header bg-color">
        </div>
        <div class="popup-content">
            <div class="popup-img">
                <img src="images/icon_exclamation.png" />
            </div>
            <div class="popup-text" id="dvpopupmsg1">
            </div>
            <div class="clear">
            </div>
            <div class="popup-button" style="margin-top: 60px; margin-right: 100px;">
                <input type="button" style="width: 80px;" value="OK" onclick="PopUpCancel();" />
            </div>
        </div>
    </div>
    <div id="divConfirmation" class="window ig-dialog-confirmation" style="width: 350px;
        height: 120px;">
    </div>
    <asp:HiddenField ID="hdnBtnStatus" Value="False" runat="server" ClientIDMode="Static" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
