<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    CodeBehind="Default.aspx.cs" Inherits="DoormanTest._Default" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <script language="javascript" type="text/javascript">

        jQuery.fn.filterByText = function (textbox) {
            return this.each(function () {
                var select = this;
                var options = [];
                $(select).find('option').each(function () {
                    options.push({ value: $(this).val(), text: $(this).text() });
                });
                $(select).data('options', options);

                $(textbox).bind('change keyup', function () {
                    var options = $(select).empty().data('options');
                    var search = $.trim($(this).val());
                    var regex = new RegExp(search, "gi");

                    $.each(options, function (i) {
                        var option = options[i];
                        if (option.text.match(regex) !== null) {
                            $(select).append(
                            $('<option>').text(option.text).val(option.value));
                        }
                    });
                    $(select).focus();
                });
            });
        };
        jQuery(document).ready(function () {
            $('#<%= lstOverrideEvent.ClientID%>').filterByText($('#<%= txtFilter.ClientID%>'));
        });

        function AskConfirmation2() {
            if (document.getElementById('<%= frmCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtFrom.ClientID %>').focus();
            document.getElementById('<%=txtFrom.ClientID %>').value = Dt.format("MM/dd/yyyy hh:mm tt");
            document.getElementById('<%=frmCalendarView.ClientID%>').style.display = 'none';
        }

        function AskConfirmation1() {
            if (document.getElementById('<%= toCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtTo.ClientID %>').focus();
            document.getElementById('<%=txtTo.ClientID %>').value = Dt.format("MM/dd/yyyy hh:mm tt");
            document.getElementById('<%=toCalendarView.ClientID%>').style.display = 'none';
        }
    </script></asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <asp:HiddenField ID="hidCurrentMonth" runat="server" />
    <asp:HiddenField ID="hidDoormanScheduleID" runat="server" />
    <asp:HiddenField ID="hidDoormanOverrideScheduleID" runat="server" />
    <asp:HiddenField ID="hidDoormanID" runat="server" />

    <div style="width: 753px; height:500px;">
    <div style="height:6px;"></div>

     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnNormal" runat="server" onclick="btnNormal_Click" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" />
     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnOverride" runat="server" onclick="btnOverride_Click" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" />
     <asp:ImageButton style="float:left; padding-top:16px; padding-right:6px; " 
            ID="btnManageDoorman" runat="server" onclick="btnManageDoorman_Click" 
            ImageUrl="~/Images/buttonManageDoormanAccessCost.png" />

    <div class="NewLine" style="height:5px;"></div>
    <div class="btncolor" style=" height:25px;"><asp:Label ID="lblSubHeader" CssClass="SubHeader" runat="server" Text="Calendar Control - Override Cost"></asp:Label></div>
    <div style="background: lightgrey; width:753px; height:420px;">
    <asp:Panel ID="pnlManageCost" runat="server">
    <asp:Panel ID="pnlLeft" CssClass="panelLeft" runat="server">
        <asp:Label ID="lblLocation" Text="Select Location" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlLocation" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlLocation_SelectedIndexChanged"></asp:DropDownList>
        <div class="NewLine" style="height:10px;"></div>
        <asp:Label ID="Label2" Text="Select Doorman" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlDoorman" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlDoorman_SelectedIndexChanged"></asp:DropDownList>
        <asp:Panel ID="pnlNormal" CssClass="panelNormal NewLine" runat="server" Visible="false">
            <div style="float:left; width:180px; padding-top:20px;">
                <div style="height:40px;">
                <asp:Label ID="Label1" CssClass="FieldCostCaption NewLine" Text="Non-Peak Choice Credit Cost" runat="server"></asp:Label></div>
                <asp:TextBox ID="txtOffPeak" CssClass="FieldBigCost offpeak NewLine" runat="server"></asp:TextBox>
            </div>
            <div style="float:left; width:180px; padding-top:20px;">
                <div style="height:40px;">
                <asp:Label ID="Label3" CssClass="FieldCostCaption NewLine" Text="Peak Choice Credit Cost<br/>by Day of Week" runat="server"></asp:Label></div>
                <asp:TextBox ID="txtPeak" CssClass="FieldBigCost peak NewLine" runat="server"></asp:TextBox>
                <div style="clear:both;"></div>
                <div class="NewLine chkDayOfWeek">M</div>
                <div class="chkDayOfWeek">T</div>
                <div class="chkDayOfWeek">W</div>
                <div class="chkDayOfWeek">Th</div>
                <div class="chkDayOfWeek NewLine"><asp:CheckBox ID="chkDay1" runat="server" /></div>
                <div class="chkDayOfWeek"><asp:CheckBox ID="chkDay2" runat="server" /></div>
                <div class="chkDayOfWeek"><asp:CheckBox ID="chkDay3" runat="server" /></div>
                <div class="chkDayOfWeek"><asp:CheckBox ID="chkDay4" runat="server" /></div>
                <div class="chkDayOfWeek NewLine">F</div>
                <div class="chkDayOfWeek">Sa</div>
                <div class="chkDayOfWeek">Su</div>
                <div class="chkDayOfWeek NewLine"><asp:CheckBox ID="chkDay5" runat="server" /></div>
                <div class="chkDayOfWeek"><asp:CheckBox ID="chkDay6" runat="server" /></div>
                <div class="chkDayOfWeek"><asp:CheckBox ID="chkDay7" runat="server" /></div>
            </div>
        </asp:Panel>
        <asp:Panel ID="pnlOverride" CssClass="panelNormal NewLine" runat="server">
            <div style="float:left; width:180px; padding-top:20px;">
                <div class="btncolor" style="height:25px; vertical-align:bottom;"><span class="SubHeader">Override Event List</span></div>
                <asp:TextBox ID="txtFilter" runat="server" style="width:175px"></asp:TextBox>
                <asp:ListBox ID="lstOverrideEvent" runat="server" CssClass="lstOverride" 
                    AutoPostBack="True" 
                    onselectedindexchanged="lstOverrideEvent_SelectedIndexChanged"></asp:ListBox>
            </div>
             <div style="float:left; width:180px;  padding-top:20px;">
                
                <div class="btncolor" style="height:25px; vertical-align:bottom;">
                    <asp:ImageButton ID="btnAddEvent" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
                        onclick="btnAddEvent_Click" /><span class="SubHeader">Override Event</span></div>

                <div style="padding:10px; border:1px solid black; height:200px;">
                <div class="FieldCaption">Event Name</div>
                <asp:TextBox CssClass="FieldText" ID="txtEventName" runat="server"></asp:TextBox>
                <div class="FieldCaption">From</div>
                <asp:TextBox CssClass="FieldText" ID="txtFrom" runat="server"></asp:TextBox>
                <img id="img1" runat="server" onclick="javascript:AskConfirmation2();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:right; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="frmCalendarView" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date2" /></ig:WebMonthCalendar>

                <%--<igtxt:WebDateTimeEdit ID="WebDateTimeEdit1" runat="server" EditModeFormat="HH:mm"><SpinButtons Display="OnRight" /></igtxt:WebDateTimeEdit>--%>
                <div class="FieldCaption">To</div>
                <asp:TextBox CssClass="FieldText" ID="txtTo" runat="server"></asp:TextBox>
                <img id="img2" runat="server" onclick="javascript:AskConfirmation1();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="float:right; width: 20px;height: 20px; vertical-align:middle; " />
                                        <ig:WebMonthCalendar ID="toCalendarView" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default" Width = "130px">
                                        <clientevents selectionchanged="set_str_date1" /></ig:WebMonthCalendar>
                <div class="FieldCaption">Cost</div>
                <asp:TextBox CssClass="FieldText" ID="txtCost" runat="server"></asp:TextBox>
                <div class="NewLine"></div>
                <asp:ImageButton ID="btnDeleteEvent" runat="server" style="float:right;  padding-top:16px; padding-right:24px; "
                     ImageUrl="~/Images/DeleteEvent.png" onclick="btnDeleteEvent_Click" OnClientClick="return confirm('Are you sure you want to delete this override event?');"
                         />
                </div>
             </div>
       </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlRight" CssClass="panelRight" runat="server">
        <div style="height:5px;"></div>
        <asp:ImageButton ID="btnPrevious" runat="server" 
            ImageUrl="~/Images/PreviousMonth.png" onclick="btnPrevious_Click" />
        <asp:Label ID="lblMonth" runat="server" CssClass="MonthCaption" Text="Label"></asp:Label>
        <asp:ImageButton ID="btnNext" runat="server" ImageUrl="~/Images/NextMonth.png" 
            onclick="btnNext_Click" />
        <div>
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
        </div>
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
        <div class="NewLine" style="height:10px;"></div>
     <asp:ImageButton style="float:right; padding-top:16px; padding-right:6px; " 
            ID="btnCancel" runat="server" onclick="btnCancel_Click" 
            ImageUrl="~/Images/buttonCancel.png" />
     <asp:ImageButton style="float:right; padding-top:16px; padding-right:6px; " 
            ID="btnSave" runat="server" onclick="btnSave_Click" 
            ImageUrl="~/Images/buttonSave.png" />

    </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlManageDoorman" CssClass="panelManageDoorman" runat="server">
        <asp:Label ID="lblLocation2" Text="Select Location" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlLocation2" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlLocation2_SelectedIndexChanged"></asp:DropDownList>
            <div class="NewLine"></div>
            <div style="float:left; width:180px; padding-top:20px;">
                <div class="btncolor" style="height:25px; vertical-align:bottom;"><span class="SubHeader">Doorman List</span></div>
                <asp:TextBox ID="txtFilterDoorman" runat="server" style="width:175px"></asp:TextBox>
                <asp:ListBox ID="lstDoorman" runat="server" CssClass="lstOverride" style="height:260px;" 
                    AutoPostBack="True" 
                    onselectedindexchanged="lstDoorman_SelectedIndexChanged"></asp:ListBox>
            </div>
            <div style="float:left; width:480px;  padding-top:20px;">
                <div class="btncolor" style="height:25px; vertical-align:bottom;">
                    <asp:ImageButton ID="btnAddDoorman" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
                        onclick="btnAddDoorman_Click" /><span class="SubHeader">Doorman Detail</span></div>

                <div style="padding:10px; border:1px solid black; height:260px;">
                <div class="FieldCaption NewLine">Doorman Name</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText" ID="txtDoormanName" runat="server"></asp:TextBox></div>
                <div class="FieldCaption NewLine" style="width:160px;">Non Gaming Comp Price</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText" ID="txtNonGamingCompPrice" runat="server"></asp:TextBox></div>
                <div class="FieldCaption NewLine">Revenue Center</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText" ID="txtRevenueCenter" 
                        runat="server" MaxLength="3"></asp:TextBox></div>
                <div class="FieldCaption NewLine">Doorman Description</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText NewLine" ID="txtDoormanDescription" runat="server" TextMode="MultiLine" Rows="3" Width="360"></asp:TextBox></div>
                <div class="NewLine"></div>
                <asp:Label ID="lblMessage2" runat="server"></asp:Label>
                <div class="NewLine" style="height:10px;"></div>
                <asp:ImageButton style="float:right;  padding-top:16px; padding-right:24px; " ID="btnCancelDoorman" runat="server" onclick="btnCancelDoorman_Click" ImageUrl="~/Images/buttonCancel.png" />
                <asp:ImageButton style="float:right;  padding-top:16px; padding-right:24px; " ID="btnSaveDoorman" runat="server" onclick="btnSaveDoorman_Click" ImageUrl="~/Images/buttonSave.png" />
                <asp:ImageButton ID="btnDeleteDoorman" runat="server" style="float:right;  padding-top:16px; padding-right:24px; "
                     ImageUrl="~/Images/buttonDelete.png" onclick="btnDeleteDoorman_Click" OnClientClick="return confirm('Are you sure you want to delete this doorman?');"
                         />

                </div>
             </div>

    </asp:Panel>


    </div>
    </div>

</asp:Content>
