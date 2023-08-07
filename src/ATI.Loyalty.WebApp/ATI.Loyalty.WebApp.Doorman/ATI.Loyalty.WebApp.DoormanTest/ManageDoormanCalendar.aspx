<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ManageDoormanCalendar.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageDoormanCalendar" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.LayoutControls" tagprefix="ig" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.DisplayControls" tagprefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                    //$(select).focus();
                });
            });
        };

        // Filter a list box, term:search term, id:visible, id1:hidden copy of all list
        function filterListbox(term, _id, _id1) {
            window.status = "ok";
            var suche = term.value.toLowerCase();
            var select = document.getElementById(_id);
            var select1 = document.getElementById(_id1);
            for (var r = 0; 0 < select.length; r++) select.removeChild(select.firstChild);
            var ele;
            for (var r = 0; r < select1.length; r++) {
                ele = select1.options[r];
                if (ele.text.toLowerCase().indexOf(suche) >= 0) {
                    var option = document.createElement("option");
                    option.text = ele.text;
                    option.value = ele.value;
                    select.options.add(option);
                    //select.appendChild(option);
                    //select.options[r].style.visibility = '';
                    //select.options[r].style.display = '';
                }
                else {
                    //select.options[r].style.display = 'none';
                    //select.options[r].style.visibility = 'hidden';
                }
            }
        }

        function filterOverride(term) {
            filterListbox(term, '<%=lstOverrideEvent.ClientID %>', '<%=lstOverrideEvent1.ClientID %>');
        }
        function filterDoorman(term) {
            filterListbox(term, '<%=lstDoorman.ClientID %>', '<%=lstDoorman1.ClientID %>');
        }
        function filterDoormanList(term) {
            filterListbox(term, '<%=lstDoormanList.ClientID %>', '<%=lstDoormanList1.ClientID %>');
        }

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

        function AskConfirmation3() {
            if (document.getElementById('<%= toCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date3(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%=txtTo.ClientID %>').focus();
            document.getElementById('<%=txtTo.ClientID %>').value = Dt.format("MM/dd/yyyy hh:mm tt");
            document.getElementById('<%=toCalendarView.ClientID%>').style.display = 'none';
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hidCurrentMonth" runat="server" />
    <asp:HiddenField ID="hidDoormanScheduleID" runat="server" />
    <asp:HiddenField ID="hidDoormanOverrideScheduleID" runat="server" />
    <asp:HiddenField ID="hidDoormanTierRuleID" runat="server" />
    <asp:HiddenField ID="hidDoormanOverrideTierRuleID" runat="server" />
    <asp:HiddenField ID="hidDoormanID" runat="server" />
    <asp:HiddenField ID="hidAccessType" runat="server" />
    <asp:HiddenField ID="hidActiveTab" runat="server" />
    <asp:HiddenField ID="hidOverrideTab" runat="server" />

    <div style="width: 753px; display: inline-block;">

     <asp:Button style="float:left; margin-top:10px; margin-right:10px; " 
            ID="btnNormal" runat="server" onclick="btnNormal_Click" 
             CssClass="btn large" Text="Manage Doorman Access Cost" />
     <asp:Button style="float:left; margin-top:10px; margin-right:10px; " 
            ID="btnOverride" runat="server" onclick="btnOverride_Click" 
             CssClass="btn large" Text="Manage Override Cost" />
     <asp:Button style="float:left; margin-top:10px; margin-right:10px; " 
            ID="btnManageDoorman" runat="server" onclick="btnManageDoorman_Click" 
             CssClass="btn large" Text="Manage Doormans" />
     <asp:Button style="float:left; margin-top:10px; margin-right:10px; " 
            ID="btnManageDoormanTier" runat="server"
             CssClass="btn large" Text="Manage Tiers" 
            onclick="btnManageDoormanTier_Click" />
     <asp:Button style="float:left; margin-top:10px; margin-right:10px; " 
            ID="btnManageDoormanList" runat="server"
             CssClass="btn large" Text="Manage Doorman List" onclick="btnManageDoormanList_Click" 
             />
    <div class="NewLine" style="height:10px;"></div>
    <div class="SubHeader RevColor H26"><asp:Label ID="lblSubHeader" CssClass="GoLeft" runat="server" Text="Calendar Control - Override Cost"></asp:Label></div>
    <div style="background: lightgrey; width:753px; display: inline-block; padding-bottom: 10px;">
    <asp:Panel ID="pnlManageCost" runat="server">
    <asp:Panel ID="pnlLeft" CssClass="panelLeft" runat="server">
        <asp:Label ID="lblLocation" Text="Select Location" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlLocation" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlLocation_SelectedIndexChanged"></asp:DropDownList>
        <div class="NewLine" style="height:10px;"></div>
        <asp:Label ID="Label2" Text="Select Doorman" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlDoorman" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlDoorman_SelectedIndexChanged"></asp:DropDownList>
        <div class="NewLine" style="height:10px;"></div>
        <asp:Panel ID="pnlBasic" runat="server">
            <asp:Label ID="Label1" Text="Access Logic" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
            <asp:RadioButtonList ID="rblAccessType" runat="server" AutoPostBack="True" 
                RepeatDirection="Horizontal" 
                onselectedindexchanged="rblAccessType_SelectedIndexChanged">
                <asp:ListItem Selected="True" Value="C">Choice Credit</asp:ListItem>
                <asp:ListItem Value="R">Rules</asp:ListItem>
            </asp:RadioButtonList>
            <asp:Panel ID="pnlNormal" CssClass="panelNormal NewLine" runat="server" Visible="true">
               <div style="float:left; width:180px; padding-top:5px;">
                <div style="height:40px;">
                <asp:Label ID="lblOffPeak" CssClass="FieldCostCaption NewLine" Text="<%$ DisplayName:Non-Peak [ChoiceCreditName] Cost%>" runat="server"></asp:Label></div>
                <asp:TextBox ID="txtOffPeak" CssClass="FieldBigCost offpeak NewLine" runat="server"></asp:TextBox>
            </div>
               <div style="float:left; width:180px; padding-top:5px;">
                <div style="height:40px;">
                <asp:Label ID="lblPeak" CssClass="FieldCostCaption NewLine" Text="<%$ DisplayName:Peak [ChoiceCreditName] Cost<br/>by Day of Week%>" runat="server"></asp:Label></div>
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
            <asp:Panel ID="pnlRule" CssClass="panelNormal NewLine" runat="server" Visible="true">
                <table>
                    <tr>
                        <td align="right" width="100" class="tierrulecaption">FOR TIER</td>
                        <td colspan=2><asp:DropDownList ID="ddlRuleTier" CssClass="FieldDDL" style="height:26px;" runat="server" 
                                AutoPostBack="True" 
                                onselectedindexchanged="ddlRuleTier_SelectedIndexChanged"></asp:DropDownList>  
                        </td>
                    </tr>
                    <tr>
                        <td align="right" rowspan=2 class="tierrulecaption">EARN</td>
                        <td><asp:TextBox ID="txtEarnedPoints" runat="server" Columns="8" Width="50"></asp:TextBox></td>
                        <td class="tierrule">Tier Points in the last</td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtEarnedTripsCount" runat="server" Columns="8" Width="50"></asp:TextBox></td>
                        <td class="tierrule">Over the last N Trips</td>
                    </tr>
                    <tr>
                        <td align="right" rowspan=2 class="tierrulecaption">OR</td>
                        <td><asp:TextBox ID="txtLostAmount" runat="server" Columns="8" Width="50"></asp:TextBox></td>
                        <td class="tierrule">Lose N Dollars</td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtLostInDays" runat="server" Columns="8" Width="50"></asp:TextBox></td>
                        <td class="tierrule">In a Single Trip, in the last N Days</td>
                    </tr>
                    <tr>
                        <td></td>
                        <td><asp:TextBox ID="txtDisplayPointsForTrips" runat="server" Columns="8" Width="50"></asp:TextBox></td>
                        <td class="tierrule">Display Points Earned in the last N Trips</td>
                    </tr>
                </table>

            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlOverride" CssClass="panelNormal NewLine" runat="server">
            <div style="float:left; width:180px; padding-top:5px;">
                <div class="SubHeader RevColor H26"><span class="GoLeft">Override Event List</span></div>
                <asp:TextBox ID="txtFilter" runat="server" style="width:175px; margin-bottom: 0px;" onkeyup="filterOverride(this)"></asp:TextBox>
                <asp:ListBox ID="lstOverrideEvent" runat="server" CssClass="lstOverride" 
                    AutoPostBack="True" onselectedindexchanged="lstOverrideEvent_SelectedIndexChanged"></asp:ListBox>
                <asp:ListBox ID="lstOverrideEvent1" runat="server" CssClass="HideButton"></asp:ListBox>
            </div>
             <div style="float:left; width:180px;  padding-top:5px;">
                
                <div class="SubHeader RevColor H26">
                    <asp:ImageButton ID="btnAddEvent" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
                        onclick="btnAddEvent_Click" /><span class="GoLeft">Override Event</span></div>

                <asp:Button style="float:left; margin-top:0px; margin-right:0px; height:26px; width:90px;" 
                     ID="btnOverrideSchedule" runat="server" CssClass="btn" Text="Schedule" 
                     onclick="btnOverrideSchedule_Click" />
                <asp:Button style="float:left; margin-top:0px; margin-right:0px; height:26px; width:90px;" 
                     ID="btnOverrideDetail" runat="server" CssClass="btn" Text="Cost" 
                     onclick="btnOverrideDetail_Click" />

                <div style="padding:2px; border:1px solid black; height:220px; width:176px;">

                <asp:Panel ID="pnlOverSchedule" runat="server">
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
                    <img id="img2" runat="server" onclick="javascript:AskConfirmation3();" 
                                            src="~/Images/calendar_icon.png" 
                                            style="float:right; width: 20px;height: 20px; vertical-align:middle; " />
                                            <ig:WebMonthCalendar ID="toCalendarView" runat="server" 
                                            ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                            EnableWeekNumbers="true" EnableYearDropDown="True" 
                                            StyleSetName="Default" Width = "130px">
                                            <clientevents selectionchanged="set_str_date3" /></ig:WebMonthCalendar>
                    <div class="NewLine H5"></div>
                <asp:Button ID="btnDeleteEvent" runat="server" CssClass="btn small" Text="Delete" style="float:right; "
                     onclick="btnDeleteEvent_Click" OnClientClick="return confirm('Are you sure you want to delete this override event?');"
                         />
                </asp:Panel>
                <asp:Panel ID="pnlOverrideCost" runat="server">
                    <div class="FieldCaption">Cost</div>
                    <asp:TextBox CssClass="FieldText" ID="txtCost" runat="server"></asp:TextBox>
                </asp:Panel>
                <asp:Panel ID="pnlOverrideRule" runat="server">
                <table cellspacing="1" cellpadding="1" style="width:168px; height:180px; float:left">
                    <tr>
                        <td colspan=2><asp:DropDownList ID="ddlRuleTierO" CssClass="FieldDDL" style="height:26px; width:164px;" runat="server" />  
                        </td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtEarnedPointsO" runat="server" Columns="8" Width="40"></asp:TextBox></td>
                        <td class="overriderule">Tier Points in the last</td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtEarnedTripsCountO" runat="server" Columns="8" Width="40"></asp:TextBox></td>
                        <td class="overriderule">Over the last N Trips</td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtLostAmountO" runat="server" Columns="8" Width="40"></asp:TextBox></td>
                        <td class="overriderule">Lose N Dollars</td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtLostInDaysO" runat="server" Columns="8" Width="40"></asp:TextBox></td>
                        <td class="overriderule">In a Single Trip, in the last N Days</td>
                    </tr>
                    <tr>
                        <td><asp:TextBox ID="txtDisplayPointsForTripsO" runat="server" Columns="8" Width="40"></asp:TextBox></td>
                        <td class="overriderule">Display Points Earned in the last N Trips</td>
                    </tr>
                </table>
                </asp:Panel>
                </div>
             </div>
       </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlRight" CssClass="panelRight" runat="server">
        <div style="height:5px;"></div>
        <asp:Button ID="btnPrevious" runat="server" CssClass="btn" Text="&lt;" Width="25" onclick="btnPrevious_Click" style="border: none;" />
        <asp:Label ID="lblMonth" runat="server" CssClass="MonthCaption" Text="Label" Width="265"></asp:Label>
        <asp:Button ID="btnNext" runat="server" CssClass="btn" Text="&gt;" Width="25" onclick="btnNext_Click" style="border: none;" />
        <div>
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
        </div>
        <asp:Label ID="lblMessage" runat="server"></asp:Label>
        <div class="NewLine" style="height:10px;"></div>
     <asp:Button style="float:right; margin-top:16px; margin-right:0px; " 
            ID="btnCancel" runat="server" onclick="btnCancel_Click" 
             CssClass="btn small" Text="Cancel" />
     <asp:Button style="float:right; margin-top:16px; margin-right:6px; " 
            ID="btnSave" runat="server" onclick="btnSave_Click" 
             CssClass="btn small" Text="Save" />
    </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlManageDoorman" CssClass="panelManageDoorman" runat="server">
        <asp:Label ID="lblLocation2" Text="Select Location" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlLocation2" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlLocation2_SelectedIndexChanged"></asp:DropDownList>
            <div class="NewLine"></div>
            <div style="float:left; width:180px; padding-top:5px;">
                <div class="SubHeader RevColor H26"><span class="GoLeft">Doorman List</span></div>
                <asp:TextBox ID="txtFilterDoorman" runat="server" style="width:175px" onkeyup="filterDoorman(this)"></asp:TextBox>
                <asp:ListBox ID="lstDoorman" runat="server" CssClass="lstOverride" style="height:260px;" 
                    AutoPostBack="True" 
                    onselectedindexchanged="lstDoorman_SelectedIndexChanged"></asp:ListBox>
                <asp:ListBox ID="lstDoorman1" runat="server" CssClass="HideButton"></asp:ListBox>
            </div>
            <div style="float:left; width:480px;  padding-top:5px;">
                <div class="SubHeader RevColor H26">
                    <asp:ImageButton ID="btnAddDoorman" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
                        onclick="btnAddDoorman_Click" /><span class="GoLeft">Doorman Detail</span></div>

                <div style="padding:10px; border:1px solid #999; height:269px;">
                <div style="float:left;">
                <div class="FieldCaption NewLine">Doorman Name</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText" ID="txtDoormanName" runat="server"></asp:TextBox></div>
                </div>
                <div style="float:left;margin-left:20px;">
                <div class="FieldCaption NewLine">Outlet</div>
                <div class="NewLine"><asp:DropDownList runat="server" ID="ddlOutletList" Width="130px"></asp:DropDownList></div>
                </div>
                <div style="clear:both;"></div>
                <div class="FieldCaption NewLine" style="width:160px;">Non Gaming Comp Price</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText" ID="txtNonGamingCompPrice" runat="server"></asp:TextBox></div>
                <div class="FieldCaption NewLine">Revenue Center</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText" ID="txtRevenueCenter" 
                        runat="server" MaxLength="3"></asp:TextBox></div>
                <div class="FieldCaption NewLine" style="width:160px;">Doorman Description</div>
                <div class="NewLine"><asp:TextBox CssClass="FieldText NewLine" ID="txtDoormanDescription" runat="server" TextMode="MultiLine" Rows="3" Width="360"></asp:TextBox></div>
                <div class="NewLine"></div>
                <asp:Label ID="lblMessage2" runat="server"></asp:Label>
                <div class="NewLine" style="height:10px;"></div>
               

                </div>
                 <asp:Button style="float:right;  margin-top:10px; margin-right:0; " ID="btnCancelDoorman" runat="server" onclick="btnCancelDoorman_Click" CssClass="btn small" Text="Cancel" />
                <asp:Button style="float:right;  margin-top:10px; " ID="btnSaveDoorman" runat="server" onclick="btnSaveDoorman_Click" CssClass="btn small" Text="Save" />
                <asp:Button ID="btnDeleteDoorman" runat="server" style="float:right;  margin-top:10px; margin-right:0px; "
                      CssClass="btn small" Text="Delete" onclick="btnDeleteDoorman_Click" OnClientClick="return confirm('Are you sure you want to delete this doorman?');"
                         />
             </div>

    </asp:Panel>
    <asp:Panel ID="pnlManageTier" CssClass="panelManageDoorman NewLine" runat="server">
            <div style="float:left; width:180px; padding-top:20px;">
                <div class="SubHeader RevColor H26"><span class="GoLeft">Tier</span></div>
                <asp:ListBox ID="lstTier" runat="server" CssClass="lstOverride" style="height:260px;" 
                    AutoPostBack="True" 
                    onselectedindexchanged="lstTier_SelectedIndexChanged"></asp:ListBox>
            </div>
            <div style="float:left; width:480px;  padding-top:20px;">
            <div class="SubHeader RevColor H26">
    			<span class="GoLeft">Tier Detail</span>
            </div>
            <asp:Panel ID="pnlTierDetail" runat="server" style="padding:10px; border:1px solid black; height:238px;" >
                <asp:CheckBox ID="chkFreeEntry" runat="server" Text="Allow Tier Free Doorman Entry" CssClass="FieldCaption W250" />
                <div class="NewLine H10"></div>
                <div class="FieldCaption NewLine">Guests per Visit</div>
                <div class="FieldCaption" style="width:200px; margin-left:100px;">Companion Guests per Visit</div>
                <div class="NewLine">
                    <asp:TextBox CssClass="FieldText" ID="txtEntriesPerDay" runat="server"></asp:TextBox>
                    <asp:TextBox CssClass="FieldText" ID="txtCompanionsPerDay" runat="server" style="margin-left:70px"></asp:TextBox>
                </div>
                <div class="NewLine H100">
                    <asp:Label ID="lblMessageTier" runat="server"></asp:Label>
                </div>
                
                <div class="NewLine" style="height:10px;"></div>
                    <asp:Button style="float:right;  margin-top:16px; margin-right:0px;" ID="btnCancelTier" runat="server" onclick="btnCancelTier_Click" CssClass="btn small" Text="Cancel" />
                    <asp:Button style="float:right;  margin-top:16px;  " ID="btnSaveTier" runat="server" onclick="btnSaveTier_Click" CssClass="btn small" Text="Save" />
            </asp:Panel>
            </div>
    </asp:Panel>
    <asp:Panel ID="pnlManageList" CssClass="panelManageDoorman" runat="server">
        <asp:Label ID="lblLocationList" Text="Select Location" CssClass="FieldCaption NewLine" runat="server"></asp:Label>
        <asp:DropDownList ID="ddlLocationList" CssClass="FieldDDL" style="height:26px;" runat="server" 
            AutoPostBack="True" onselectedindexchanged="ddlLocationList_SelectedIndexChanged"></asp:DropDownList>
            <div class="NewLine"></div>
            <div style="float:left; width:180px; padding-top:20px;">
                <div class="SubHeader RevColor H26"><span class="GoLeft">Doorman List</span></div>
                <asp:TextBox ID="txtFilterDoormanList" runat="server" style="width:175px" onkeyup="filterDoormanList(this)"></asp:TextBox>
                <asp:ListBox ID="lstDoormanList" runat="server" CssClass="lstOverride" style="height:260px;" 
                    AutoPostBack="True" 
                    onselectedindexchanged="lstDoormanList_SelectedIndexChanged"></asp:ListBox>
                <asp:ListBox ID="lstDoormanList1" runat="server" CssClass="HideButton"></asp:ListBox>
            </div>
            <div style="float:left; width:480px;  padding-top:20px;">
                <div class="SubHeader RevColor H26"><span class="GoLeft">Doorman Access</span></div>
                <div style="padding:10px;">
                <asp:CheckBox ID="chkListBasedAccess" runat="server" 
                        Text="Restrict Access Based on List Membership" Font-Bold="true" 
                        AutoPostBack="True" oncheckedchanged="chkListBasedAccess_CheckedChanged" />
                </div>
                <asp:Panel ID="pnlWhiteList" runat="server" style=" width:280px; height:140px; float:left; padding:10px;">
                    <asp:Label ID="Label4" runat="server" Text="White List" style="padding-left:120px; float:left" ></asp:Label>
                    <asp:Label ID="Label5" runat="server" Text="Black List" style="padding-left:30px; float:left" ></asp:Label>
                    <div class="NewLine"></div>
                    <asp:Label ID="Label6" runat="server" Text="Browse:" CssClass="GoLeft TextRight W100" style="padding-top:4px;"></asp:Label>
                    <asp:Button ID="btnWhiteListCount" runat="server" CssClass="GoLeft W50" 
                        style="width:84px; height:26px; margin-left:2px; margin-right:2px; border-style:none;" onclick="btnWhiteListCount_Click" />
                    <asp:Button ID="btnBlackListCount" runat="server" CssClass="GoLeft btn small" 
                        style="width:84px; height:26px; margin-left:2px; margin-right:2px; border-style:none;" onclick="btnBlackListCount_Click" />
                    <div class="NewLine H10"></div>
                    <asp:Label ID="Label7" runat="server" Text="Manage List:" CssClass="GoLeft TextRight W100" style="padding-top:4px;"></asp:Label>
                         <asp:Button style="float:left; padding-top:0px; padding-right:2px; margin-left:5px; " 
                            ID="btnAddList" runat="server" 
                             CssClass="btn small" Text="Add List" 
                        onclick="btnAddList_Click" />
                     <asp:Button style="float:left; padding-top:0px; padding-right:2px; margin-left:5px; " 
                            ID="btnClearList" runat="server" 
                             CssClass="btn small" Text="Clear List" 
                        onclick="btnClearList_Click" />
                    <div class="NewLine H10"></div>
                    <asp:Label ID="Label8" runat="server" Text="Manage Players:" CssClass="GoLeft TextRight W100" style="padding-top:4px;"></asp:Label>
                         <asp:Button style="float:left; padding-top:0px; padding-right:2px;  margin-left:5px; " 
                            ID="btnAddPlayer" runat="server" 
                             CssClass="btn small" Text="Add Player" 
                        onclick="btnAddPlayer_Click" />
                     <asp:Button style="float:left; padding-top:0px; padding-right:2px;  margin-left:5px; " 
                            ID="btnFindPlayer" runat="server" 
                             CssClass="btn small" Text="Find Player" 
                        onclick="btnFindPlayer_Click" />
                </asp:Panel>        
                <asp:Panel ID="pnlListOrTier" runat="server" style=" width:160px; height:140px; float:left; padding:10px;">
                    <strong>If Player is on List:</strong>
                    <asp:RadioButtonList ID="rblFreeEntryWithListAccess" runat="server">
                        <asp:ListItem Value="1">Do not charge if on List, regardless of Tier</asp:ListItem>
                        <asp:ListItem Value="0">Charge normally based on Tier</asp:ListItem>
                    </asp:RadioButtonList>
                </asp:Panel>        
                <div class="NewLine"></div>
                <asp:Label ID="lblMessageList" runat="server" style="padding-left:270px;"></asp:Label>
                <div class="NewLine" style="height:10px;"></div>
                <asp:Button style="float:right;  margin-top:16px; margin-right:5px; " ID="btnCancelList" runat="server" onclick="btnCancelList_Click" CssClass="btn small" Text="Cancel" />
                <asp:Button style="float:right;  margin-top:16px;  " ID="btnSaveList" runat="server" onclick="btnSaveList_Click" CssClass="btn small" Text="Save" />
            </div>
        </asp:Panel>

    </div>


    <ig:WebDialogWindow ID="wdwUpload" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
            <div style="padding-left:80px; padding-top:40px; padding-bottom:30px;">
                <asp:FileUpload ID="FileUpload1" runat="server" />
                <asp:RadioButtonList ID="rbWhitelist" runat="server" 
                    RepeatDirection="Horizontal">
                    <asp:ListItem Value="0" Selected="True">Add as Whitelist</asp:ListItem>
                    <asp:ListItem Value="1">Add as Blacklist</asp:ListItem>
                </asp:RadioButtonList>
                    <div class="NewLine H26" style="height:80px;">
                            <div id="dvProgress" style="z-index: 500; display: none; padding-left:100px; padding-top:20px;">
                                <img src="Images/ajax-loader-black.gif" />
                            </div>
                    </div>
                <asp:Button ID="btnUploadAdd" runat="server" OnClientClick="return showProgress();" CssClass="btn small" Text="Save"
                    onclick="btnUploadAdd_Click" />
                <asp:Button ID="btnUploadCancel" runat="server"  CssClass="btn small" Text="Cancel"
                    onclick="btnUploadCancel_Click" />
            </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Add Access List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwAddPlayer" runat="server" Height="300px"
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <div style="padding-left:80px; padding-top:40px; padding-bottom:30px; ">
                        <asp:Label ID="Label25" runat="server" CssClass="WEXFieldLeft" Text="Player ID"></asp:Label>
                        <asp:TextBox ID="txtAddPlayerPlayerID" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>
                        <asp:CheckBox ID="chkAddPlayerBlacklist" runat="server" Text="Blacklist" />
                        <div class="NewLine"></div>
                        <asp:Label ID="lblAddPlayerMessage" runat="server"></asp:Label>
                        <div class="NewLine"></div>
                        <asp:Image ID="imgAddPlayer" runat="server" />
                        <asp:Button ID="btnAddPlayerSave" runat="server" CssClass="btn small" Text="Add"
                            onclick="btnAddPlayerSave_Click"  />
                        <asp:Button ID="btnAddPlayerCancel" runat="server" CssClass="btn small" Text="Cancel"
                            onclick="btnAddPlayerCancel_Click"   />
                    </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Add Players to Invitation List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwFindPlayer" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <div style="padding-left:80px; padding-top:40px; padding-bottom:30px; ">
                        <asp:Label ID="Label27" runat="server" CssClass="WEXFieldLeft" Text="Player ID"></asp:Label>
                        <asp:TextBox ID="txtFindPlayerPlayerID" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>
                        <div class="NewLine H26" style="height:100px;"></div>
                        <asp:Label ID="lblFindPlayerMessage" runat="server"></asp:Label>
                        <asp:Button ID="btnFindPlayerSave" runat="server" CssClass="btn small" Text="Find"
                            onclick="btnFindPlayerSave_Click"  />
                        <asp:Button ID="btnFindPlayerCancel" runat="server" CssClass="btn small" Text="Cancel"
                            onclick="btnFindPlayerCancel_Click"   />
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Find Players in Invitation List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwFindPlayerList" runat="server" Height="500px" 
        InitialLocation="Centered" Modal="True" Width="800px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <asp:Label ID="Label35" runat="server" CssClass="WEXFieldLeft GoRight" Text="Blacklist" style="width:100px"></asp:Label>
                <asp:Label ID="Label36" runat="server" CssClass="WEXFieldLeft GoRight" Text="Whitelist" style="width:100px"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtFindPlayerBlacklist" runat="server" CssClass="WEXFieldMiddle H20 GoRight RevColor" style="width:100px" Enabled="False"></asp:TextBox>
                <asp:TextBox ID="txtFindPlayerWhitelist" runat="server" CssClass="WEXFieldMiddle H20 GoRight" style="width:100px" Enabled="False"></asp:TextBox>
                <div class="NewLine"></div>

                <ig:WebDataGrid ID="wdgList" runat="server" Height="400px" Width="99%" 
                    AutoGenerateColumns="False">
                    <Columns>
                        <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                            <Header Text="Player ID" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="RunID" Key="RunID">
                            <Header Text="Run ID" />
                        </ig:BoundDataField>                
                        <ig:BoundDataField DataFieldName="BlackListed" Key="BlackListed">
                            <Header Text="BlackList" />
                        </ig:BoundDataField>            
                    </Columns>
                    <Behaviors>
                        <ig:Filtering>
                        </ig:Filtering>
                    </Behaviors>
                </ig:WebDataGrid>

            </Template>
        </ContentPane>
        <Header CaptionText="Browser List">
            <CloseBox Visible="True">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwBrowserList" runat="server" Height="500px" 
        InitialLocation="Centered" Modal="True" Width="800px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <asp:Label ID="Label34" runat="server" CssClass="WEXFieldLeft GoRight" Text="Blacklist" style="width:100px"></asp:Label>
                <asp:Label ID="Label33" runat="server" CssClass="WEXFieldLeft GoRight" Text="Whitelist" style="width:100px"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtBrowserBlacklist" runat="server" CssClass="WEXFieldMiddle H20 GoRight RevColor" style="width:100px" Enabled="False"></asp:TextBox>
                <asp:TextBox ID="txtBrowserWhitelist" runat="server" CssClass="WEXFieldMiddle H20 GoRight" style="width:100px" Enabled="False"></asp:TextBox>
                <div class="NewLine"></div>
                <ig:WebDataGrid ID="wdgBrowserList" runat="server" Height="400px" Width="99%" 
                    AutoGenerateColumns="False" DataSourceID="odsList">
                    <Columns>
                        <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                            <Header Text="Player ID" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="RunID" Key="RunID" Width="50">
                            <Header Text="Run ID" />
                        </ig:BoundDataField>                
                        <ig:BoundDataField DataFieldName="BlackListed" Key="BlackListed" Width="50">
                            <Header Text="BlackList" />
                        </ig:BoundDataField>            
                    </Columns>
                    <Behaviors>
                        <ig:Filtering>
                        </ig:Filtering>
                        <ig:Paging PageSize="20" QuickPages="5">
                        </ig:Paging>
                    </Behaviors>
                </ig:WebDataGrid>

            </Template>
        </ContentPane>
        <Header CaptionText="Browser List">
            <CloseBox Visible="True">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <asp:ObjectDataSource ID="odsList" runat="server" 
        SelectMethod="GetInvitedPlayers" TypeName="ATI.Loyalty.Doorman.DAL.DoormanListDAL" 
        EnablePaging="True" MaximumRowsParameterName="maxRows" 
        SelectCountMethod="GetInvitedPlayersCount" 
        StartRowIndexParameterName="startRows">
        <SelectParameters>
            <asp:SessionParameter DefaultValue="0" Name="doormanID" SessionField="DoormanID" 
                Type="Int64" />
            <asp:SessionParameter DefaultValue="false" Name="blacklist" 
                SessionField="BlackList" Type="Boolean" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <ig:WebDialogWindow ID="wdwClear" runat="server" Height="300px"  
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
            <div style="padding-left:80px; padding-top:40px; padding-bottom:30px; ">
                <asp:Label ID="Label9" runat="server" Text="Are you sure you want to clear the invitation list?"></asp:Label>
                <div class="NewLine H26" style="height:100px;"></div>
                <asp:Button ID="btnClearYes" runat="server" CssClass="btn small" Text="Yes" style="margin-left:20px;"
                    onclick="btnClearYes_Click"  />
                <asp:Button ID="btnClearCancel" runat="server" CssClass="btn small" Text="No" style="margin-left:10px;"
                    onclick="btnClearCancel_Click"  />
            </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Clear Invitation List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    </div>
</asp:Content>
