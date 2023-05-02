<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageDoormanCalendar.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageDoormanCalendar" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.DisplayControls" TagPrefix="ig" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_CustomDataList.ascx" TagPrefix="uc_CDL" TagName="uc_CustomDataList" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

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
            <%--if (document.getElementById('<%= frmCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'block';
            }--%>

        }
        function set_str_date2(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
           <%-- document.getElementById('<%=txtFrom.ClientID %>').focus();
            document.getElementById('<%=txtFrom.ClientID %>').value = Dt.format("MM/dd/yyyy hh:mm tt");
            document.getElementById('<%=frmCalendarView.ClientID%>').style.display = 'none';--%>
        }

        function AskConfirmation3() {
           <%-- if (document.getElementById('<%= toCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= toCalendarView.ClientID%>').style.display = 'block';
            }--%>

        }
        function set_str_date3(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            <%--document.getElementById('<%=txtTo.ClientID %>').focus();
            document.getElementById('<%=txtTo.ClientID %>').value = Dt.format("MM/dd/yyyy hh:mm tt");
            document.getElementById('<%=toCalendarView.ClientID%>').style.display = 'none';--%>
        }
        function allowOnlyNumber(evt) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            <%--charCode 48 = 0 && charCode 57 = 9--%>
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

    </script>
    <style type="text/css">
    .chkDaysOfWeek {
        width: 30px;
        float: left;
        text-align: center;
    }

    .chkDaysOfWeek1 {
        width: 26px;
        float: left;
        text-align: center;
    }

    .btnOverRideEvent {
        height: 25Px;
        margin-top: 1Px;
    }

    .pnlOverride {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        position: relative;
    }

    .pnlTierDetail {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 5px 5px 5px 5px;
        position: relative;
    }

    .pnlWhiteList {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        position: relative;
        padding: 25px 5px 5px 5px;
    }

    .btnWidth {
        width: 100Px;
    }

    .lblTextAlign {
        width: 100Px;
        display: table-cell;
        text-align: center;
    }

    .rbl td {
        height: 50px;
        vertical-align: bottom;
        text-align: left;
        width: 200Px;
    }

    .rbCompdollar {
        margin-right: 10Px;
    }

    .rbWhiteList {
        margin-right: 10Px;
    }

    .whiteList {
        margin-left: 10Px;       
    }

    .headerBold {
        font-weight: bold;
    }

    .padding {
        padding: 0Px;
    }

    .pnlManageDoorman {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        position: relative;
        padding: 25px 5px 5px 5px;
        margin-top: -50Px;
    }

    .pnlManageTier {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        position: relative;
        padding: 25px 5px 5px 5px;
        margin-top: -50Px;
    }

    .pnlManageList {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        position: relative;
        padding: 25px 5px 5px 5px;
        margin-top: -50Px;
    }

    .HideButton {
        Display: none !important
    }

    .calheader {
        font-weight: bold;
        text-align: left;
        width: 50px;
        height: 20px;
        border: none;
        color: Black;
    }

    .peak {
        background: #E6E6E6;
        width: 50px;
        height: 50px;
    }

    .offpeak {
        background: #FFFFFF;
    }

    .calday {
        border: 1px solid black;
        width: 45px;
        height: 40px;
    }

    .day {
        text-align: left;
        color: Black;
        font-weight: bold
    }

    .MonthCaption {
        width: 260px;
        text-align: center;
        display: inline-block;
        font-size: 12px;
        font-weight: bold;
        vertical-align: top;
        margin-top: 3px;
    }

    .override {
        background: #A22331;
        width: 50px;
        height: 50px;
    }

    .calendar {
        display: none;
        position: absolute;
    }

    .calday {
        border: 1px solid black;
        width: 45px;
        height: 40px;
    }

    .content {
        text-align: center;
    }

    .calheader {
        font-weight: bold;
        text-align: left;
        width: 50px;
        height: 20px;
        border: none;
        color: Black;
    }
    .replaceable{}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("Heading") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-header">
                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <ul class="nav nav-pills p-2">
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnNormal" runat="server" OnClick="btnNormal_Click" CssClass="nav-link active" Text="Manage Doorman Access Cost" ToolTip="Manage Doorman Access Cost" />
                                </li>
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnOverride" runat="server" OnClick="btnOverride_Click" CssClass="nav-link" Text="Manage Override Cost" ToolTip="Manage Override Cost" />
                                </li>
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnManageDoorman" runat="server" OnClick="btnManageDoorman_Click" CssClass="nav-link" Text="Manage Doorman" ToolTip="Manage Doorman" />
                                </li>
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnManageDoormanTier" runat="server" OnClick="btnManageDoormanTier_Click" CssClass="nav-link" Text="Manage Tiers" ToolTip="Manage Tiers" />
                                </li>
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnManageDoormanList" runat="server" OnClick="btnManageDoormanList_Click" CssClass="nav-link" Text="Manage Doorman List" ToolTip="Manage Doorman List" />
                                </li>
                            </ul>
                        </div>
                    </div>
                </div>
                <div class="card-body">

                    <div style="color: White;">
                        <asp:Label ID="lblSubHeader" runat="server" Text="<%$ Resources: lblSubHeader %>"></asp:Label>
                    </div>

                    <asp:Panel ID="pnlManageCost" runat="server">
                        <div class="row">
                            <div class="col-7 col-md-7">
                                <asp:Panel ID="pnlLeft" runat="server">
                                        <div class="row form-group">
                                            <div class="col-3 col-md-3 text-left">
                                                <asp:Label ID="lblLocation" Text="<%$ Resources: LblLocationTxt %>" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:DropDownList ID="ddlLocation" CssClass="form-control form-control-sm searchable" runat="server"
                                                        AutoPostBack="True" OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col-3 col-md-3 text-left">
                                                <asp:Label ID="lblSelectDoorman" Text="<%$ Resources: LblSelectDoormanTxt %>" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:DropDownList ID="ddlDoorman" CssClass="form-control form-control-sm searchable" runat="server"
                                                        AutoPostBack="True" OnSelectedIndexChanged="ddlDoorman_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                    <asp:Panel ID="pnlBasic" runat="server">
                                        <div class="row form-group">
                                            <div class="col-3 col-md-3 text-left">
                                                <asp:Label ID="Label1" Text="<%$ Resources: Label1Txt %>" runat="server"></asp:Label>
                                            </div>
                                            <div class="col col-md">
                                                <asp:RadioButtonList ID="rblAccessType" runat="server" AutoPostBack="True"
                                                    RepeatDirection="Horizontal" CssClass=" form-check"
                                                    OnSelectedIndexChanged="rblAccessType_SelectedIndexChanged">
                                                    <asp:ListItem Selected="True" style="padding-right: 27Px;" Value="C" Text="<%$ DisplayName: [ChoiceCreditName] %>" runat="server"></asp:ListItem>
                                                    <asp:ListItem Value="R">Rules</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                        <div id="dvuckets" class="row form-group" runat="server">
                                            <div class="col-3  col-md-3 form-group text-left">
                                                <asp:Label ID="lblBuckets" Text="<%$ Resources: LblBucketsTxt %>" runat="server"></asp:Label>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:DropDownList ID="ddlBuckets" CssClass="form-control form-control-sm searchable" runat="server"
                                                    AutoPostBack="False">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlNormal" runat="server" Visible="true">
                                            <div class="row">
                                                <div class="col-5 col-md-5 text-left">
                                                    <asp:Label ID="lblOffPeak" Style="font-weight: bold;" Text="<%$ DisplayName:Non-Peak [ChoiceCreditName]<br/> Cost%>" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-5 col-md-5 text-left">
                                                    <asp:Label ID="lblPeak" Style="font-weight: bold;" Text="<%$ DisplayName:Peak [ChoiceCreditName] Cost by Day of Week%>" runat="server"></asp:Label>
                                                </div>

                                            </div>
                                            <div class="row">
                                                <div class="col-5 col-md-5 text-left">
                                                    <asp:TextBox ID="txtOffPeak" Style="font-weight: bold; text-align: center;"
                                                        onkeypress="return allowOnlyNumber(event)" runat="server"></asp:TextBox>
                                                </div>

                                                <div class="col-5 col-md-5 text-left">
                                                    <asp:TextBox ID="txtPeak" Style="font-weight: bold; text-align: center;"
                                                        runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-5 col-md-5"></div>
                                                <div class="col-6 col-md-6">
                                                    <div class="row">
                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("M") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay1" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("T") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay2" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("W") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay3" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("Th") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay4" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("F") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay5" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("Sa") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay6" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col col-md">
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek1"><%=Localize("Su") %></div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="chkDaysOfWeek">
                                                                    <asp:CheckBox ID="chkDay7" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlRule" runat="server" Visible="true">
                                            <div class="row">
                                                <div class="col col-md">
                                                    <div class="row form-group">
                                                        <div class="tierrulecaption col-3 col-md-3 text-right"><%=Localize("ForTierTxt") %></div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlRuleTier" CssClass="form-control form-control-sm searchable" runat="server"
                                                                AutoPostBack="True"
                                                                OnSelectedIndexChanged="ddlRuleTier_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="tierrule"></div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="tierrulecaption col-3 col-md-3"></div>
                                                        <div class="col-2 col-md-2 text-left">
                                                            <asp:TextBox ID="txtEarnedPoints" CssClass="form-control form-control-sm" runat="server" Columns="8" Width="50"></asp:TextBox>
                                                        </div>
                                                        <div class="tierrule text-left"><%=Localize("TierruleTxt") %></div>
                                                    </div>
                                                    <div class="row" style="height: 5Px;">
                                                        <div class="col-3 col-md-3 text-right" style="margin-top: -10Px;"><%=Localize("EarnTxt") %></div>
                                                        <div></div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="tierrulecaption col-3 col-md-3"></div>
                                                        <div class="col-2 col-md-2 text-left">
                                                            <asp:TextBox ID="txtEarnedTripsCount" CssClass="form-control form-control-sm" runat="server" Columns="8" Width="50"></asp:TextBox>
                                                        </div>
                                                        <div class="tierrule text-left"><%=Localize("OverLastTripsTxt") %></div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="tierrulecaption col-3 col-md-3"></div>
                                                        <div class="col-2 col-md-2 text-left">
                                                            <asp:TextBox ID="txtLostAmount" CssClass="form-control form-control-sm" runat="server" Columns="8" Width="50"></asp:TextBox>
                                                        </div>
                                                        <div class="tierrule  text-left"><%=Localize("LoseDollarsTxt") %></div>
                                                    </div>
                                                    <div class="row" style="height: 5Px;">
                                                        <div class="col-3 col-md-3 text-right" style="margin-top: -10Px;"><%=Localize("OrTxt")%></div>
                                                        <div></div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="tierrulecaption col-3 col-md-3"></div>
                                                        <div class="col-2 col-md-2 text-left">
                                                            <asp:TextBox ID="txtLostInDays" CssClass="form-control form-control-sm" runat="server" Columns="8" Width="50"></asp:TextBox>
                                                        </div>
                                                        <div class="tierrule text-left"><%=Localize("InSingleTripTxt")%></div>

                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="tierrulecaption col-3 col-md-3"></div>
                                                        <div class="col-2 col-md-2 text-left">
                                                            <asp:TextBox ID="txtDisplayPointsForTrips" CssClass="form-control form-control-sm" runat="server" Columns="8" Width="50"></asp:TextBox>
                                                        </div>
                                                        <div class="tierrule  text-left"><%=Localize("TierPointsEarnedTxt")%></div>
                                                    </div>
                                                </div>
                                            </div>

                                        </asp:Panel>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlOverride" runat="server">
                                        <div class="row form-group pnlOverride card-body">
                                            <div class="col-4 col-md-4">
                                                <div class="row headerBold"><%=Localize("PnlOverrideHeader")%></div>
                                                <div class="row">
                                                    <asp:TextBox ID="txtFilter" CssClass="form-control form-control-sm" runat="server" onkeyup="filterOverride(this)"></asp:TextBox>
                                                </div>
                                                <div class="row">
                                                    <asp:ListBox ID="lstOverrideEvent" runat="server" CssClass="form-control form-control-sm" Style="height: 200Px;"
                                                        AutoPostBack="True" OnSelectedIndexChanged="lstOverrideEvent_SelectedIndexChanged"></asp:ListBox>
                                                    <asp:ListBox ID="lstOverrideEvent1" runat="server" CssClass="HideButton form-control form-control-sm" Style="height: 200Px;"></asp:ListBox>
                                                </div>

                                            </div>
                                            <div class="col col-md">
                                                <div class="row">
                                                    <div class="col-4 col-md-4"></div>
                                                    <div class="col col-md headerBold text-center"><%=Localize("OverrideEventTxt")%></div>
                                                    <div class="col col-md text-right">
                                                        <asp:LinkButton ID="btnAddEvent" OnClick="btnAddEvent_Click" runat="server" CssClass="btn btn-tool bg-info btnOverRideEvent" ToolTip="Override Event">
                                                           <i class="fa fa-plus"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="row form-group"></div>
                                                <div class="row">
                                                    <div class="col-1 col-md-1"></div>
                                                    <div class="col-3 col-md-3 text-left form-group">
                                                        <asp:Button
                                                            ID="btnOverrideSchedule" runat="server" CssClass="btn btn-info btn-sm" Text="Schedule" OnClick="btnOverrideSchedule_Click" />
                                                    </div>
                                                    <div class="col-5 col-md-5 text-right padding">
                                                        <asp:Button ID="btnOverrideDetail" runat="server" CssClass="btn btn-info btn-sm" Text="Cost" OnClick="btnOverrideDetail_Click" />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col col-md">
                                                        <asp:Panel ID="pnlOverSchedule" runat="server">
                                                            <div class="row form-group">
                                                                <div class="col-1 col-md-1"></div>
                                                                <div class="col col-md">
                                                                    <div class="row form-group">
                                                                        <div class="col-3 col-md-3 text-left">
                                                                            <div><%=Localize("EventNameTxt")%></div>
                                                                        </div>
                                                                        <div class="col-6 col-md-6">
                                                                            <asp:TextBox ID="txtEventName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row form-group">
                                                                        <div class="col-3 col-md-3 text-left">
                                                                            <div><%=Localize("From")%></div>
                                                                        </div>
                                                                        <div class="col-6 col-md-6">
                                                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                                                <asp:TextBox ID="txtFrom" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row form-group">
                                                                        <div class="col-3 col-md-3 text-left">
                                                                            <div><%=Localize("To")%></div>
                                                                        </div>
                                                                        <div class="col-6 col-md-6">
                                                                            <div class="input-group date datePicker" id="endtDate" data-target-input="nearest">
                                                                                <asp:TextBox ID="txtTo" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endtDate" />
                                                                                <div class="input-group-append" data-target="#endtDate" data-toggle="datetimepicker">
                                                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row text-right form-group">
                                                                        <div class="col">
                                                                            <asp:Button ID="btnDeleteEvent" runat="server" CssClass="btn btn-info btn-sm" Text="Delete"
                                                                                OnClick="btnDeleteEvent_Click" OnClientClick="return confirm('Are you sure you want to delete this override event?');" />
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                        <asp:Panel ID="pnlOverrideCost" runat="server">
                                                            <div class="row ">
                                                                <div class="col-1 col-md-1"></div>
                                                                <div class="col-3 col-md-3 text-left">
                                                                    <div><%=Localize("Cost")%></div>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <asp:TextBox CssClass="form-control form-control-sm" ID="txtCost"  runat="server"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                    </div>
                                                    <asp:Panel ID="pnlOverrideRule" runat="server">
                                                        <div class="card-body">
                                                            <div class="row form-group">
                                                                <div class="col col-md ">
                                                                    <asp:DropDownList ID="ddlRuleTierO" CssClass="form-control form-control-sm searchable" runat="server" />
                                                                </div>
                                                                <div class="col-2 col-md-2"></div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3">
                                                                    <asp:TextBox ID="txtEarnedPointsO" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="col col-md text-left"><%=Localize("TierruleTxt") %></div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3">
                                                                    <asp:TextBox ID="txtEarnedTripsCountO" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="col col-md text-left"><%=Localize("OverLastTripsTxt") %></div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3">
                                                                    <asp:TextBox ID="txtLostAmountO" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="col col-md text-left"><%=Localize("LoseDollarsTxt") %></div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3">
                                                                    <asp:TextBox ID="txtLostInDaysO" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="col col-md text-left"><%=Localize("InSingleTripTxt") %></div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3">
                                                                    <asp:TextBox ID="txtDisplayPointsForTripsO" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="col col-md text-left"><%=Localize("TierPointsEarnedTxt") %></div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3">
                                                                    <asp:TextBox ID="txtCompanionsPerDayO" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="col col-md text-left"><%=Localize("GuestPerVisitErrMsg") %></div>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                </div>

                                            </div>
                                        </div>
                                    </asp:Panel>

                                </asp:Panel>
                            </div>
                            <div class="col-5 col-md-5">
                                <asp:Panel ID="pnlRight" runat="server">
                                    <div class="row" style="margin-top: -8Px;">
                                        <div class="col-1 col-md-1" style="margin-left: -15Px;">
                                            <asp:LinkButton runat="server" ID="btnPrevious" class="btn h-auto w-auto" OnClick="btnPrevious_Click">
                                                    <i class="fas fa-2x fa-angle-left text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="col-6 col-md-6" style="margin-top: 12Px;">
                                            <asp:Label ID="lblMonth" runat="server" CssClass="MonthCaption" Text="Label"></asp:Label>
                                        </div>
                                        <div class="col-1 col-md-1">
                                            <asp:LinkButton runat="server" ID="btnNext" class="btn h-auto" OnClick="btnNext_Click">
                                                    <i class="fas fa-2x fa-angle-right text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md ">
                                            <asp:Literal ID="Literal1" runat="server"></asp:Literal>
                                        </div>
                                    </div>

                                </asp:Panel>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-3 col-md-3"></div>
                        </div>
                        <div class="row form-group">
                            <div class="col-3 col-md-3"></div>
                            <div class="col-5 col-md-5 form-group">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>

                        </div>
                        <asp:Panel ID="pnlButtons" runat="server">
                            <div class="row">
                                <div class="col col-md form-group text-right">
                                    <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnCancel" runat="server" OnClick="btnCancel_Click" Text="<%$Resources:CancelTxt %>" />
                                    <asp:Button CssClass="btn btn-info btn-sm" ID="btnSave" runat="server" OnClick="btnSave_Click" Text="<%$Resources:SaveTxt %>" />
                                </div>
                            </div>
                        </asp:Panel>
                    </asp:Panel>

                    <asp:Panel ID="pnlManageDoorman" CssClass="pnlManageDoorman" runat="server">
                        <div class="row card-body form-group" style="margin-top: -20Px;">
                            <div class="col-3 col-md-3">
                                <div class="row">
                                    <div><span class="headerBold"><%=Localize("PnlManageDoormanHeading") %></span></div>
                                </div>
                                <div class="row">
                                    <asp:TextBox ID="txtFilterDoorman" CssClass="form-control form-control-sm" runat="server" onkeyup="filterDoorman(this)"></asp:TextBox>
                                </div>
                                <div class="row">
                                    <asp:ListBox ID="lstDoorman" runat="server" Style="height: 278Px;"
                                        AutoPostBack="True" CssClass="form-control form-control-sm"
                                        OnSelectedIndexChanged="lstDoorman_SelectedIndexChanged"></asp:ListBox>
                                    <asp:ListBox ID="lstDoorman1" runat="server" CssClass="HideButton" Style="height: 278Px;"></asp:ListBox>
                                </div>
                            </div>
                            <div class="col-1 md-1"></div>
                            <div class="col-6 col-md-6">
                                <div class="row">
                                    <div class="col-1 col-md-1"></div>
                                    <div class="col col-md"><span class="headerBold"><%=Localize("DoormanDetail") %></span></div>
                                    <div class="col col-md text-right" style="margin-top: 14Px;">
                                        <asp:LinkButton ID="btnAddDoorman" OnClick="btnAddDoorman_Click" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Doorman">
                                                           <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="row form-group " style="height: 10Px;">
                                </div>
                                <div class="row form-group">
                                    <div class="col-5 col-md-5 text-left">
                                        <div><%=Localize("DoormanNameTxt") %></div>
                                    </div>
                                    <div class="col col-md">
                                        <asp:TextBox CssClass="form-control form-control-sm" ID="txtDoormanName" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-5 col-md-5 text-left">
                                        <div><%=Localize("OutletTxt") %></div>
                                    </div>
                                    <div class="col col-md">
                                        <asp:DropDownList CssClass="form-control form-control-sm" runat="server" ID="ddlOutletList"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-5 col-md-5 text-left">
                                        <div><%=Localize("NonGamingCompPriceTxt") %></div>
                                    </div>
                                    <div class="col col-md">
                                        <asp:TextBox CssClass="form-control form-control-sm" ID="txtNonGamingCompPrice" runat="server" onkeypress="return allowOnlyNumber(event)"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-5 col-md-5 text-left">
                                        <div><%=Localize("RevenueCenterTxt") %></div>
                                    </div>
                                    <div class="col col-md">
                                        <asp:TextBox CssClass="form-control form-control-sm" ID="txtRevenueCenter"
                                            runat="server" MaxLength="3"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-5 col-md-5 text-left">
                                        <div><%=Localize("DoormanDesc") %></div>
                                    </div>
                                    <div class="col col-md">
                                        <asp:TextBox CssClass="form-control form-control-sm" ID="txtDoormanDescription" runat="server" TextMode="MultiLine" Rows="4"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-3 col-md-3"></div>
                            <div class="col-5 col-md-5">
                                <asp:Label ID="lblMessage2" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row form-group text-right">
                            <div class="col col-md">
                                <asp:Button ID="btnDeleteDoorman" runat="server"
                                    CssClass="btn btn-sm btn-secondary" Text="Delete" OnClick="btnDeleteDoorman_Click"
                                    OnClientClick="return confirm('Are you sure you want to delete this doorman?');" />
                                <asp:Button ID="btnCancelDoorman" runat="server" OnClick="btnCancelDoorman_Click" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CancelTxt %>" />
                                <asp:Button ID="btnSaveDoorman" runat="server" OnClick="btnSaveDoorman_Click" CssClass="btn btn-info btn-sm" Text="<%$Resources:SaveTxt %>" Visible="true" />
                            </div>
                        </div>


                    </asp:Panel>
                    <asp:Panel ID="pnlManageTier" runat="server" CssClass="pnlManageTier">
                        <div class="row card-body" style="margin-top: -20Px;">
                            <div class="col-3 col-md-3">

                                <div class="row"><span class="headerBold"><%=Localize("Tier") %></span></div>
                                <div class="row">
                                    <asp:ListBox ID="lstTier" runat="server" CssClass="form-control form-control-sm" Style="height: 260px;"
                                        AutoPostBack="True" OnSelectedIndexChanged="lstTier_SelectedIndexChanged"></asp:ListBox>
                                </div>
                            </div>

                            <div class="col-1 col-md-1"></div>

                            <div class="col col-md">
                                <div class="row text-left"><span class="headerBold"><%=Localize("TierDetail") %></span></div>
                                <div class="row">
                                    <asp:Panel ID="pnlTierDetail" runat="server" Style="height: 260px;">
                                        <div class="row form-group"></div>
                                        <div class="row form-group text-left">
                                            <div class="col-8 col-md-8">
                                                <asp:CheckBox ID="chkFreeEntry" runat="server" Text="<%$Resources:chkFreeEntryTxt %>" />
                                            </div>
                                        </div>
                                        <div class="row form-group text-left">
                                            <div class="col com-md">
                                                <div><%=Localize("GuestsperVisitTxt") %></div>
                                            </div>
                                            <div class="col com-md">
                                                <asp:TextBox CssClass="form-control form-control-sm" ID="txtEntriesPerDay" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group text-left">
                                            <div class="col com-md">
                                                <div><%=Localize("CompanionGuestsperVisitTxt") %></div>
                                            </div>
                                            <div class="col com-md">
                                                <asp:TextBox CssClass="form-control form-control-sm" ID="txtCompanionsPerDay" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-1 col-md-1"></div>
                            <div class="col col-md">
                                <asp:Label ID="lblMessageTier" runat="server"></asp:Label>
                            </div>
                            <div class="col-2 col-md-2 form-group text-right">
                                <asp:Button ID="btnCancelTier" runat="server" OnClick="btnCancelTier_Click" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CancelTxt %>" />
                                <asp:Button ID="btnSaveTier" runat="server" OnClick="btnSaveTier_Click" CssClass="btn btn-info btn-sm" Text="<%$Resources:SaveTxt %>" Enabled="false" />

                            </div>
                        </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlManageList" runat="server" CssClass="pnlManageList">
                        <div class="row card-body form-group">
                            <div class="col-3 col-md-3">
                                <div class="row">
                                    <div><span class="headerBold"><%=Localize("DoormanListTxt") %></span></div>
                                </div>
                                <div class="row">
                                    <asp:TextBox ID="txtFilterDoormanList" CssClass="form-control form-control-sm" runat="server" onkeyup="filterDoormanList(this)"></asp:TextBox>
                                </div>
                                <div class="row">
                                    <asp:ListBox ID="lstDoormanList" runat="server" CssClass="form-control form-control-sm" Style="height: 260px;"
                                        AutoPostBack="True" OnSelectedIndexChanged="lstDoormanList_SelectedIndexChanged"></asp:ListBox>
                                    <asp:ListBox ID="lstDoormanList1" CssClass="HideButton form-control form-control-sm" runat="server"></asp:ListBox>
                                </div>
                            </div>
                            <div class="col-1 col-md-1 "></div>
                            <div class="col-8 col-md-8 ">
                                <div class="row">
                                    <div class="col-2 col-md-2"></div>
                                    <div class="col-5 col-md-5"><span class="headerBold"><%=Localize("DoormanAccessTxt") %></span></div>

                                </div>
                                <div class="row form-group"></div>
                                <div class="row card-body">
                                    <div class="col-7 col-md-7">
                                        
                                        <asp:Panel ID="pnlChkListBasedAccess" runat="server">
                                            <div class="row form-group col-8" style="font-weight: bold;">
                                                <asp:CheckBox ID="chkListBasedAccess" runat="server" Text="<%$Resources:chkListBasedAccessTxt %>" Font-Bold="true" AutoPostBack="True" OnCheckedChanged="chkListBasedAccess_CheckedChanged" />
                                            </div>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlWhiteList" runat="server">
                                            <%--<div class="row form-group col-8" style="font-weight: bold;">
                                                <asp:CheckBox ID="chkListBasedAccess" runat="server" Text="<%$Resources:chkListBasedAccessTxt %>" Font-Bold="true" AutoPostBack="True" OnCheckedChanged="chkListBasedAccess_CheckedChanged" />
                                            </div>--%>
                                            <div class="table-responsive-lg">
                                                <table class="table table-striped table-bordered table-hover">
                                                    <thead>
                                                        <tr>
                                                            <th scope="col"></th>
                                                            <th scope="col"><%=Localize("WhiteListTxt") %></th>
                                                            <th scope="col"><%=Localize("BlackListTxt") %></th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        <tr>
                                                            <th scope="row"> <asp:Label ID="Label2" runat="server" Text="<%$Resources:Label6Txt %>"></asp:Label></th>
                                                            <td><asp:Button ID="btnWhiteListCount" runat="server" CssClass="btn btn-sm btn-secondary btnWidth" OnClick="btnWhiteListCount_Click" /></td>
                                                            <td><asp:Button ID="btnBlackListCount" runat="server" CssClass="btn btn-sm btn-secondary btnWidth" OnClick="btnBlackListCount_Click" /></td>                                                           
                                                        </tr>
                                                         <tr>
                                                            <th scope="row"><asp:Label ID="Label7" runat="server" Text="<%$Resources:Label7Txt %>"></asp:Label></th>
                                                            <td> <asp:Button ID="btnAddList" runat="server" CssClass="btn btn-sm btn-secondary btnWidth" Text="<%$Resources:btnAddList %>" OnClick="btnAddList_Click" /></td>
                                                            <td> <asp:Button ID="btnClearList" runat="server" CssClass="btn btn-sm btn-secondary btnWidth" Text="<%$Resources:btnClearList %>" OnClick="btnClearList_Click" /></td>                                                           
                                                        </tr>
                                                         <tr>
                                                            <th scope="row"> <asp:Label ID="Label8" runat="server" Text="Manage Players:"></asp:Label></th>
                                                            <td><asp:Button ID="btnAddPlayer" runat="server" CssClass="btn btn-sm btn-secondary btnWidth" Text="<%$Resources:btnAddPlayer %>" OnClick="btnAddPlayer_Click" /></td>
                                                            <td> <asp:Button ID="btnFindPlayer" runat="server" CssClass="btn btn-sm btn-secondary btnWidth" Text="<%$Resources:btnFindPlayer %>" OnClick="btnFindPlayer_Click" /></td>                                                           
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-8">
                                                    <uc_CDL:uc_CustomDataList runat="server" id="ddlGroups" DeleteVisible="true" RepeatColumns="3" ControlHeight="100px" OnDeleting="uc_CustomDataList_Deleting"/>
                                                </div>
                                                <div class="col-3">
                                                    <asp:Button ID="btnAddGroup" runat="server" CssClass="btn btn-sm btn-secondary" style="width: 140px;" Text="<%$Resources:btnAddGroup %>" OnClick="btnAddGroup_Click" />
                                                </div>
                                            </div>

                                        </asp:Panel>
                                    </div>
                                    <div class="col-5 col-md-5" style="padding-left:25px">
                                        <asp:Panel ID="pnlListOrTier" runat="server">
                                             <div class="table-responsive-lg" style="max-width:260px">
                                                <table>
                                                    <thead>
                                                        <tr>
                                                            <th scope="col"><strong>If Player is on List:</strong></th>
                                                        </tr>
                                                    </thead>
                                                    <tbody style="border:none">
                                                        <tr>
                                                            <td style="padding-top:20px">
                                                                <asp:RadioButtonList ID="rblFreeEntryWithListAccess" runat="server" CssClass=" form-check rbl" RepeatDirection="Vertical">
                                                                    <asp:ListItem Value="1">Do not charge if on list, regardless of Tier</asp:ListItem>
                                                                    <asp:ListItem Value="0">Charge normally based on Tier</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-1 col-md-1"></div>
                            <div class="col col-md">
                                <asp:Label ID="lblMessageList" runat="server" ForeColor="Red"></asp:Label>
                            </div>
                            <div class="col-2 col-md-2 form-group text-right">
                                <asp:Button ID="btnCancelList" runat="server" OnClick="btnCancelList_Click" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CancelTxt %>" />
                                <asp:Button ID="btnSaveList" runat="server" OnClick="btnSaveList_Click" CssClass="btn btn-info btn-sm" Text="<%$Resources:SaveTxt %>" />
                            </div>
                        </div>

                    </asp:Panel>
                    
                    <asp:HiddenField ID="hidCurrentMonth" runat="server" />
                    <asp:HiddenField ID="hidDoormanScheduleID" runat="server" />
                    <asp:HiddenField ID="hidDoormanOverrideScheduleID" runat="server" />
                    <asp:HiddenField ID="hidDoormanTierRuleID" runat="server" />
                    <asp:HiddenField ID="hidDoormanOverrideTierRuleID" runat="server" />
                    <asp:HiddenField ID="hidDoormanID" runat="server" />
                    <asp:HiddenField ID="hidAccessType" runat="server" />
                    <asp:HiddenField ID="hidActiveTab" runat="server" />
                    <asp:HiddenField ID="hidOverrideTab" runat="server" />
                </div>
            </div>
        </div>
        <div id="wdwUpload" class="modal fade">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header alert-info">
                        <h4 class="modal-title"><%=Localize("wdwUploadHeading") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="upnlwdwUpload" UpdateMode="Conditional" ChildrenAsTriggers="True">
                        <ContentTemplate>
                            <div class="row form-group">
                                <div class="modal-body">
                                    <div class="row form-group">
                                        <div class="col-3 col-md-3"></div>
                                        <div class="col-3 col-md-3 text-left">
                                            <asp:FileUpload ID="FileUpload1" runat="server" />
                                        </div>

                                    </div>
                                    <div class="row form-group">
                                        <div class="col-3 col-md-3"></div>
                                        <asp:RadioButtonList ID="rbWhitelist" runat="server"
                                            RepeatDirection="Horizontal" CssClass=" form-check">
                                            <asp:ListItem Value="0" Selected="True" style="padding-right: 27Px;">Add as Included List</asp:ListItem>
                                            <asp:ListItem Value="1">Add as Excluded List</asp:ListItem>
                                        </asp:RadioButtonList>

                                    </div>
                                    <div id="dvProgress" style="z-index: 500; display: none;"
                                        class="row form-group">
                                        <div class="col-3 col-md-3"></div>
                                        <div class="col-3 col-md-3 text-left"></div>
                                        <img src="Images/ajax-loader-black.gif" />
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md text-right">
                                            <asp:Button ID="btnUploadAdd" runat="server" OnClientClick="return showProgress();" CssClass="btn btn-info btn-sm" Text="<%$Resources:SaveTxt %>"
                                                OnClick="btnUploadAdd_Click" />
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal"><%=Localize("Close") %></button>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnUploadAdd" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
        <div id="wdwAddPlayer" class="modal fade">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header alert-info">
                        <h4 class="modal-title"><%=Localize("wdwAddPlayerHeading") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="pnlwdwAddPlayer" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="row form-group">
                                <div class="modal-body">
                                    <div class="row form-group">
                                        <div class="col-2 col-md-2 text-left">
                                            <asp:Label ID="Label25" runat="server" Text="<%$Resources:Label25Txt %>"></asp:Label>
                                        </div>
                                        <div class="col col-md text-left">
                                            <asp:TextBox ID="txtAddPlayerPlayerID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col col-md text-left" style="margin-top: 5Px;">
                                            <asp:CheckBox ID="chkAddPlayerBlacklist" runat="server" CssClass=" form-check" Text="<%$Resources:chkAddPlayerBlacklistTxt %>" />
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-3 col-md-3"></div>
                                        <div class="col-5 col-md-5">
                                            <asp:Image ID="imgAddPlayer" Visible="true" runat="server" Height="16px" />
                                            <asp:Label ID="lblAddPlayerMessage" runat="server"></asp:Label>
                                        </div>
                                        <div class="col col-md text-right">
                                            <asp:Button ID="btnAddPlayerSave" runat="server" CssClass="btn btn-info btn-sm" Text="<%$Resources:Add %>"
                                                OnClick="btnAddPlayerSave_Click" />
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal"><%=Localize("Close") %></button>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="wdwFindPlayer" class="modal fade">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header alert-info">
                        <h4 class="modal-title"><%=Localize("wdwFindPlayerHeading") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="pnlwdwFindPlayer" UpdateMode="Conditional" ChildrenAsTriggers="true">
                        <ContentTemplate>
                            <div class="row form-group">
                                <div class="modal-body">
                                    <div class="row form-group">
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-2 col-md-2"></div>
                                        <div class="col-2 col-md-2 text-left">
                                            <asp:Label ID="Label27" runat="server" Text="<%$Resources:Label27Txt %>"></asp:Label>
                                        </div>
                                        <div class="col-5 col-md-5 text-left">
                                            <asp:TextBox ID="txtFindPlayerPlayerID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-3 col-md-3"></div>
                                        <div class="col-5 col-md-5">
                                            <asp:Image ID="Image1" Visible="true" runat="server" Height="16px" />
                                            <asp:Label ID="lblFindPlayerMessage" runat="server"></asp:Label>
                                        </div>
                                        <div class="col col-md text-right">
                                            <asp:Button ID="btnFindPlayerSave" runat="server" CssClass="btn btn-info btn-sm" Text="<%$Resources:Find %>"
                                                OnClick="btnFindPlayerSave_Click" />
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal"><%=Localize("Close") %></button>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnFindPlayerSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="wdwFindPlayerList" class="modal fade">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header alert-info">
                        <h4 class="modal-title"><%=Localize("wdwFindPlayerListHeading") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="UpwdwFindPlayerList" UpdateMode="Conditional" ChildrenAsTriggers="true">
                        <ContentTemplate>
                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-8 col-md-8"></div>
                                    <div class="col-2 col-md-2">
                                        <asp:Label ID="Label36" runat="server" Text="<%$Resources:Label36Txt %>"></asp:Label>
                                    </div>
                                    <div class="col-2 col-md-2">
                                        <asp:Label ID="Label35" runat="server" Text="<%$Resources:Label35 %>"></asp:Label>
                                    </div>

                                </div>
                                <div class="row form-group">
                                    <div class="col-8 col-md-8"></div>
                                    <div class="col-2 col-md-2">
                                        <asp:TextBox ID="txtFindPlayerWhitelist" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                    </div>
                                    <div class="col-2 col-md-2">
                                        <asp:TextBox ID="txtFindPlayerBlacklist" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group text-center">
                                    <div class="col col-md">
                                        <ig:WebDataGrid ID="wdgList" runat="server" AutoGenerateColumns="False" Height="400px" Width="100%">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="<%$Resources:UniversalPlayerIDTxt %>" Key="UniversalPlayerID">
                                                    <Header Text="<%$Resources:wdgListHead1 %>" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="<%$Resources:RunIDTxt %>" Key="RunID">
                                                    <Header Text="<%$Resources:wdgListHead2 %>" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="<%$Resources:BlackListedTxt %>" Key="BlackListed">
                                                    <Header Text="<%$Resources:wdgListHead3 %>" />
                                                </ig:BoundDataField>
                                            </Columns>
                                            <Behaviors>
                                                <ig:Filtering>
                                                </ig:Filtering>
                                            </Behaviors>
                                        </ig:WebDataGrid>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnFindPlayerSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="wdwBrowserList" class="modal fade">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header alert-info">
                        <h4 class="modal-title"><%=Localize("wdwBrowserListHeading") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="UpdwdwBrowserList" UpdateMode="Conditional" ChildrenAsTriggers="true">
                        <ContentTemplate>
                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-8 col-md-8"></div>
                                    <div class="col-2 col-md-2">
                                        <asp:Label ID="Label33" runat="server" Text="<%$Resources:Label33Txt %>"></asp:Label>
                                    </div>
                                    <div class="col-2 col-md-2">
                                        <asp:Label ID="Label34" runat="server" Text="<%$Resources:Label34Txt %>"></asp:Label>
                                    </div>

                                </div>
                                <div class="row form-group">
                                    <div class="col-8 col-md-8"></div>
                                    <div class="col-2 col-md-2">
                                        <asp:TextBox ID="txtBrowserWhitelist" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                    </div>
                                    <div class="col-2 col-md-2">
                                        <asp:TextBox ID="txtBrowserBlacklist" runat="server" CssClass="form-control form-control-sm" Enabled="False"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group text-center">
                                    <div class="col col-md">
                                        <ig:WebDataGrid ID="wdgBrowserList" runat="server" Height="400px" Width="100%"
                                            AutoGenerateColumns="False" DataSourceID="odsList">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="<%$Resources:UniversalPlayerIDTxt %>" Key="UniversalPlayerID">
                                                    <Header Text="<%$Resources:wdgListHead1 %>" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="<%$Resources:RunIDTxt %>" Key="RunID" Width="100">
                                                    <Header Text="<%$Resources:wdgListHead2 %>" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="<%$Resources:BlacklistedCellTxt %>" Key="BlackListed" Width="88">
                                                    <Header Text="<%$Resources:wdgListHead3 %>" />
                                                </ig:BoundDataField>
                                            </Columns>
                                            <Behaviors>
                                                <ig:Filtering>
                                                </ig:Filtering>
                                                <ig:Paging PageSize="20" QuickPages="5">
                                                </ig:Paging>
                                            </Behaviors>
                                        </ig:WebDataGrid>

                                    </div>
                                </div>

                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnFindPlayerSave" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
 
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

        <div id="wdwClear" class="modal fade">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header alert-info">
                        <h4 class="modal-title"><%=Localize("wdwClearHeading") %></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="UpwdwClear" UpdateMode="Conditional" ChildrenAsTriggers="true">
                        <ContentTemplate>
                            <div class="row form-group">
                                <div class="modal-body">
                                    <div class="row form-group">
                                    </div>
                                    <div class="row form-group">
                                        <div class="col-3 col-md-3"></div>
                                        <div class="col col-md text-left">
                                            <asp:Label ID="Label9" runat="server" Text="<%$Resources:Label9Txt %>"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md text-right">
                                            <asp:Button ID="btnClearYes" runat="server" CssClass="btn btn-info btn-sm" Text="<%$Resources:Yes %>"
                                                OnClick="btnClearYes_Click" />
                                            <button type="button" class="btn btn-secondary" data-dismiss="modal"><%=Localize("No") %></button>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnClearYes" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
        
        <div id="divGroupSearchPopup" class="modal fade">
            <div class="modal-dialog" style="max-width:1100px">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"><%=Localize("SelectGroupsTxt") %></h4>
                                </div>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-12">
                                            <uc1:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" CheckBoxVisible="true" PageSize="5" DisableStartDate="false" DisableEndDate="false" 
                                                PositiveActionVisible="false" StatusVisible="true" StatusEnabled ="false" StatusDataColumnVisible="false" DownloadVisible="false"/>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-12 text-right">
                                            <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:CancelTxt %>" ToolTip="<%$Resources:CancelTxt %>" />
                                            <asp:Button ID="btnSelect" Class="btn btn-secondary" OnClick="btnSelect_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:SelectTxt %>" ToolTip="<%$Resources:SelectTxt %>" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
    </div>
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript">
        function ShowAddPlayer() {
            $("#wdwAddPlayer").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowFindPlayer() {
            $("#wdwFindPlayer").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowAddList() {
            $("#wdwUpload").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowClearList() {
            $("#wdwClear").modal({ backdrop: 'static', keyboard: false });
        }
        function ShowFindPlayerList() {
            $("#wdwFindPlayerList").modal({ backdrop: 'static', keyboard: false });
        }
        function ShowFindBrowseList() {
            $("#wdwBrowserList").modal({ backdrop: 'static', keyboard: false });
        }
        function LaunchGroupSearchPopup(title) {
            $("#divGroupSearchPopup .modal-title").html(title);
            $("#divGroupSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }


    </script>


</asp:Content>
