<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ConfigEBucketViewException.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigEBucketViewException" Async="true" %>

<asp:Content ID="BucketViewException" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">

        function UnSelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstUnselected.ClientID %>');
              var tb = document.getElementById('<%= txtUnSelectedFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstSelected.ClientID %>');
              var tb = document.getElementById('<%= txtSelectedFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function RtTypeUnSelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstRtTypeUnselected.ClientID %>');
             var tb = document.getElementById('<%= txtRtTypeUnSelectedFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function RtTypeSelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstRtTypeSelected.ClientID %>');
            var tb = document.getElementById('<%= txtRtTypeSelectedFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function setTooltip(ev) {
            if (document.getElementById("<%=txtExceptionName.ClientID%>") != null)
            document.getElementById("<%=txtExceptionName.ClientID%>").title = document.getElementById("<%=txtExceptionName.ClientID%>").value;
        }

        function checkTextAreaMaxLength(textBox, e, length) {
            if (textBox != null) {
                var mLen = textBox["MaxLength"];
                if (null == mLen)
                    mLen = length;
                var maxLength = parseInt(mLen);
                if (textBox.value.length > maxLength - 1) {
                    if (window.event)//IE
                        e.preventDefault();
                }
            }
        }

        function allowOnlyNumber(object, e) {
            var regex = new RegExp("^[0-9]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            if (object.text == "") {
                object.text = "0";
                return true;
            }
            e.preventDefault();
            return false;
        }

        function DefaultValue(object, e) {
            if (object.value == "" || object.value < 1) {
                object.value = "0";
                return true;
            }
        }

        function DefaultValueMultiplier(object, e) {
            if (object.value == "" || object.value == "." || object.value <= 0) {
                object.value = "1.0";
                return true;
            }
            if (object.value > 999.99) {
                object.value = "999.99";
                return true;
            }
            if (object.value.match(/\./g).length > 1) {
                object.value = "1.0";
                return true;
            }
            object.value = parseFloat(object.value).toFixed(2);
        }

        function allowOnlyDecimal(object, e) {
            var regex = new RegExp("^[0-9\.]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstBucketViewException.ClientID %>');
        var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchOutlet2List() {

            var selectionEl = document.getElementById('<%= lstOutletAppliedFiltered.ClientID %>');
        var selectionEl2 = document.getElementById('<%= lstOutletApplied.ClientID %>');
        var $el2 = $(selectionEl2);
        if (!$el2.data("options")) {
            // cache all the options inside the <select> element for easy recover
            $el2.data("options", $el2.find("option").clone());
        }
        var tb = document.getElementById('<%= txtFilter2_Outlet.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el2.empty().append(newOptions);
        };

        function SearchOutlet1List() {

            var selectionEl = document.getElementById('<%= lstOutletNotAppliedFiltered.ClientID %>');
        var selectionEl2 = document.getElementById('<%= lstOutletNotApplied.ClientID %>');
        var $el2 = $(selectionEl2);
        if (!$el2.data("options")) {
            // cache all the options inside the <select> element for easy recover
            $el2.data("options", $el2.find("option").clone());
        }
        var tb = document.getElementById('<%= txtFilter1_Outlet.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el2.empty().append(newOptions);
        };

        function SearchProp2List() {

            var selectionEl = document.getElementById('<%= lstPropertyApplied.ClientID %>');
        var tb = document.getElementById('<%= txtFilter2_Prop.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchProp1List() {
            var selectionEl = document.getElementById('<%= lstPropertyNotApplied.ClientID %>');
        var tb = document.getElementById('<%= txtFilter1_Prop.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SetNotAppliedOutletFilter() {

            var selectionEl = document.getElementById('<%= lstOutletNotApplied.ClientID %>');
        var $el1 = $(selectionEl);
        if (!$el1.data("options")) {
            // cache all the options inside the <select> element for easy recover
            $el1.data("options", $el1.find("option").clone());
        }
        var selectionEl2 = document.getElementById('<%= lstOutletNotAppliedFiltered.ClientID %>');
            var $el2 = $(selectionEl2);
            if (!$el2.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el2.data("options", $el2.find("option").clone());
            }
            var newOptions = $el2.data("options");
            $el1.empty().append(newOptions);
        }

        function SetAppliedOutletFilter() {

            var selectionEl = document.getElementById('<%= lstOutletApplied.ClientID %>');
        var $el1 = $(selectionEl);
        if (!$el1.data("options")) {
            // cache all the options inside the <select> element for easy recover
            $el1.data("options", $el1.find("option").clone());
        }
        var selectionEl2 = document.getElementById('<%= lstOutletAppliedFiltered.ClientID %>');
            var $el2 = $(selectionEl2);
            if (!$el2.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el2.data("options", $el2.find("option").clone());
            }
            var newOptions = $el2.data("options");
            $el1.empty().append(newOptions);
        }

        function SetReadOnlyDays() {
            // initialize input widgets first
            $('#basicScheduletime .time').timepicker({
                'showDuration': true,
                'timeFormat': 'g:ia'
            });

            $('#basicScheduletime .date').datepicker({
                'format': 'm/d/yyyy',
                'autoclose': true
            });

            // initialize datepair
            var basicExampleEl = document.getElementById('basicScheduletime');
            var datepair = new Datepair(basicExampleEl);

            if (document.getElementById("<%= pnlDays.ClientID %>") != null) {

            if (!document.getElementById("<%= chk1.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);
            }
            if (!document.getElementById("<%= chk2.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);
            }
            if (!document.getElementById("<%= chk3.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);
            }
            if (!document.getElementById("<%= chk4.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);
            }
            if (!document.getElementById("<%= chk5.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);
            }
            if (!document.getElementById("<%= chk6.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);
            }
            if (!document.getElementById("<%= chk7.ClientID %>").checked) {
                document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);
                }
            }
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ClientIDMode="Static">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("ManageExceptionTitle") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <asp:UpdatePanel ID="fullyUpdte" runat="server">
                    <ContentTemplate>
                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-3">
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="<%$ Resources: AllOption %>" Value="All" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="<%$ Resources: ActiveOption %>" Value="Active"></asp:ListItem>
                                        <asp:ListItem Text="<%$ Resources: InactiveOption %>" Value="Inactive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                        CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                    <asp:ListBox ID="lstBucketViewException" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstBucketViewException_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">

                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills ml-auto p-2">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnException" runat="server" CssClass="nav-link active" Text="<%$ Resources: ManageExceptionButton %>" OnClick="btnException_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnSchedule" runat="server" CssClass="nav-link" Text="<%$ Resources: ManageScheduleButton %>" OnClick="btnSchedule_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnProperty" runat="server" CssClass="nav-link" Text="<%$ Resources: ManagePropertyButton %>" OnClick="btnProperty_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnOutlet" runat="server" CssClass="nav-link" Text="<%$ Resources: ManageOutletButton %>" OnClick="btnOutlet_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnRedemption" runat="server" CssClass="nav-link" Text="<%$ Resources: ManageRedemptionBtn %>" OnClick="btnRedemption_Click" />
                                                </li>
                                            </ul>

                                            <div class="card-tools">
                                                <asp:LinkButton ID="btnAddException" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$ Resources: AddExceptionTooltip %>" OnClick="btnAddException_Click">
                                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="card-body" style="min-height: 525px;">

                                            <asp:Panel ID="pnlManageExceptionTab" runat="server">
                                                <asp:UpdatePanel ID="pnlException" runat="server">
                                                    <ContentTemplate>
                                                        <div class="row">
                                                            <div class="form-group col-4 col-md-4">
                                                                <span id="lblExceptionName"><%=Localize("ExceptionNameLabel") %></span><span style="color: red;"> *</span>
                                                                <asp:TextBox ID="txtExceptionName" CssClass="form-control form-control-sm" runat="server" onkeyup="return setTooltip(event)" MaxLength="60"></asp:TextBox>
                                                            </div>

                                                            <div class="form-group col-4 col-md-4">
                                                                <span id="lblExceptionDesc"><%=Localize("ExceptionDescriptionLabel") %></span>
                                                                <asp:TextBox ID="txtExceptionDesc" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine" Rows="1" MaxLength="1024" onkeypress="checkTextAreaMaxLength(this,event,'1024');" Style="resize: none;"></asp:TextBox>
                                                            </div>

                                                            <div class="form-group col-4 col-md-4 mt-3 form-check">
                                                                <asp:CheckBox ID="chkException" Checked="true" runat="server" /><span><%=Localize("ActiveCheckbox") %></span>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <asp:CheckBox ID="chkEarningSource" runat="server" Checked="false" OnCheckedChanged="chkEarningSource_CheckedChanged" AutoPostBack="true" Text="Configure by Rating Type" />
                                                            </div>
                                                        </div>

                                                        <asp:Panel runat="server" ID="pnlRatingTypeSource" Visible="true">
                                                            <asp:Panel ID="pnlRatingType" runat="server" CssClass="row">
                                                                <div class="col-5 col-md-5">
                                                                    <asp:TextBox ID="txtRtTypeUnSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="RtTypeUnSelectedSearchList()" onsearch="RtTypeUnSelectedSearchList()"
                                                                        MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                    <asp:ListBox ID="lstRtTypeUnselected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                                </div>

                                                                <div class="col-2 col-md-2 pt-3">
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnRtTypeSelect" runat="server" CssClass="btn btn-sm" OnClick="btnRtTypeSelect_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnRtTypeSelectAll" runat="server" CssClass="btn btn-sm" OnClick="btnRtTypeSelectAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnRtTypeDeselectAll" runat="server" CssClass="btn btn-sm" OnClick="btnRtTypeDeselectAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnRtTypeDeselect" runat="server" CssClass="btn btn-sm" OnClick="btnRtTypeDeselect_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                </div>

                                                                <div class="col-5 col-md-5">
                                                                    <asp:TextBox ID="txtRtTypeSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="RtTypeSelectedSearchList()" onsearch="RtTypeSelectedSearchList()" MaxLength="80"
                                                                        runat="server" placeholder="Search"></asp:TextBox>
                                                                    <asp:ListBox ID="lstRtTypeSelected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                                </div>
                                                            </asp:Panel>
                                                        </asp:Panel>

                                                        <div class="row">
                                                            <div class="col-12 col-md-12 mt-2">
                                                                <asp:CheckBox ID="chkTierLimit" runat="server" Checked="false" AutoPostBack="true" Text="Configure by Tier Limit" />
                                                            </div>
                                                        </div>

                                                        <asp:Panel ID="pnlTierLimit" runat="server" Visible="true">
                                                            <div class="row">
                                                                <asp:ListView ID="lvTierLimit" runat="server">
                                                                    <EmptyDataTemplate>
                                                                        <div class="col col-md text-center" style="color:red;">
                                                                            No data returned for Tier Limit.
                                                                        </div>
                                                                    </EmptyDataTemplate>
                                                                    <LayoutTemplate>
                                                                        <table class="table table-head-fixed">
                                                                            <tr>
                                                                                <th class="displayNone">ID</th>
                                                                                <th>Tier</th>
                                                                                <th>View Value Multiplier</th>
                                                                                <th>Minimum Redemption Transaction Value</th>
                                                                                <th>Maximum Redemption Transaction Value</th>
                                                                                <th>Maximum Daily Redemption Value</th>
                                                                            </tr>
                                                                            <div id="itemPlaceholder" runat="server"></div>
                                                                        </table>
                                                                    </LayoutTemplate>
                                                                    <ItemTemplate>
                                                                        <tr>
                                                                            <td class="displayNone">
                                                                                <asp:Label ID="lblTierID" runat="server" Text='<%# Eval("TierID") %>' />
                                                                            </td>
                                                                            <td>
                                                                                <asp:Label ID="lblTierName" Style="font-weight: bold;" runat="server" Text='<%# EvalTierName(Eval("TierID")) %>' ToolTip='<%# EvalTierName(Eval("TierID")) %>' />
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtMultiplier" CssClass="form-control form-control-sm" MaxLength="6" onfocusout="return DefaultValueMultiplier(this,event);" onpaste="return allowOnlyDecimal(this,event);" onkeypress="return allowOnlyDecimal(this,event);" runat="server" Text='<%# Eval("Multiplier") %>' />
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtMinRedemptionTransValue" MaxLength="9" runat="server" CssClass="form-control form-control-sm" onfocusout="return DefaultValue(this,event);" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);" Text='<%# Eval("MinRedemptionTransactionLimit") %>' />
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtMaxRedemptionTransValue" CssClass="form-control form-control-sm" MaxLength="9" runat="server" onfocusout="return DefaultValue(this,event);" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);" Text='<%# Eval("MaxRedemptionTransactionLimit") %>' />
                                                                            </td>
                                                                            <td>
                                                                                <asp:TextBox ID="txtMaxDailyRedemptionValue" CssClass="form-control form-control-sm" MaxLength="9" runat="server" onfocusout="return DefaultValue(this,event);" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);" Text='<%# Eval("MaxDailyRedemptionLimit") %>' />
                                                                            </td>
                                                                        </tr>

                                                                    </ItemTemplate>
                                                                </asp:ListView>
                                                            </div>
                                                        </asp:Panel>

                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlManageScheduleTab" runat="server" Visible="false">
                                                <asp:Panel ID="pnlSheduleDetails" runat="server">
                                                    <asp:UpdatePanel ID="pnlShedule" runat="server">
                                                        <ContentTemplate>
                                                            <div class="row">
                                                                <div class="form-group col-3 col-md-3 mt-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chkScheduleBased" runat="server" /><span><%=Localize("ScheduleBasedCheckBox") %></span>
                                                                </div>

                                                                <div class="form-group col-5 col-md-5">
                                                                    <span>Schedule Type</span>
                                                                    <asp:DropDownList ID="ddlScheduleType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlScheduleType_SelectedIndexChanged">
                                                                        <asp:ListItem Text="<%$ Resources: FixedOption %>" Value="1" Selected="true"></asp:ListItem>
                                                                        <asp:ListItem Text="<%$ Resources: RepeatingOption %>" Value="2"></asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </div>

                                                                <div class="form-group col-4 col-md-4">
                                                                </div>
                                                            </div>
                                                            <asp:Panel ID="pnlDays" runat="server" Visible="false">
                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <label><%=Localize("StartTimeLabel") %></label>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <label><%=Localize("EndTimeLabel") %></label>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <label><%=Localize("AllDayLabel") %></label>
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk1" runat="server" onclick="return dayCheckedChange1();" /><span><%=Localize("MondayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime0" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime1" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime0"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime0" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime1" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime1" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime1"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime1" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkMondayAllDay" onclick="return CheckedChange1();" runat="server" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk2" runat="server" onclick="return dayCheckedChange2();" /><span><%=Localize("TuesdayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime2" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime2" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime2"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime2" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="endTime2" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime2" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime2"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime2" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkTuesdayAllDay" onclick="return CheckedChange2();" runat="server" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk3" runat="server" onclick="return dayCheckedChange3();" /><span><%=Localize("WednesdayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime3" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime3" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime3"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime3" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="endTime3" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime3" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime3"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime3" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkWednesdayAllDay" onclick="return CheckedChange3();" runat="server" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk4" runat="server" onclick="return dayCheckedChange4();" /><span><%=Localize("ThursdayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime4" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime4" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime4"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime4" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="endTime4" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime4" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime4"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime4" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkThursdayAllDay" onclick="return CheckedChange4();" runat="server" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk5" runat="server" onclick="return dayCheckedChange5();" /><span><%=Localize("FridayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime5" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime5" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime5"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime5" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="endTime5" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime5" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime5"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime5" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkFridayAllDay" onclick="return CheckedChange5();" runat="server" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk6" runat="server" onclick="return dayCheckedChange6();" /><span><%=Localize("SaturdayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime6" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime6" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime6"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime6" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="endTime6" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime6" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime6"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime6" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkSaturdayAllDay" onclick="return CheckedChange6();" runat="server" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3 ml-3 form-check">
                                                                        <asp:CheckBox ID="chk7" runat="server" onclick="return dayCheckedChange7();" /><span><%=Localize("SundayLabel") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="startTime7" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime7" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime7"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime7" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <div class="input-group date timePicker" id="endTime7" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime7" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime7"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime7" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <asp:CheckBox ID="chkSundayAllDay" onclick="return CheckedChange7();" runat="server" />
                                                                    </div>
                                                                </div>
                                                            </asp:Panel>
                                                            <asp:Panel ID="pnlDateTime" runat="server">
                                                                <div class="row">
                                                                    <div class="form-group col-4 col-md-4">
                                                                        <span>Start Date</span>
                                                                        <div class="input-group date datePicker" id="fixedStartDate" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#fixedStartDate" />
                                                                            <div class="input-group-append" data-target="#fixedStartDate" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>

                                                                    <div class="form-group col-4 col-md-4">
                                                                        <span>Start Time</span>
                                                                        <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-4 col-md-4">
                                                                        <span>End Date</span>
                                                                        <div class="input-group date datePicker" id="fixedEndDate" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#fixedEndDate" onblur="javascript:SetEndTime(this.value)" />
                                                                            <div class="input-group-append" data-target="#fixedEndDate" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>

                                                                    <div class="form-group col-4 col-md-4">
                                                                        <span>End Time</span>
                                                                        <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                                                            <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime"></asp:TextBox>
                                                                            <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="ddlScheduleType" />
                                                            <asp:AsyncPostBackTrigger ControlID="txtStartDate" />
                                                            <asp:AsyncPostBackTrigger ControlID="txtEndDate" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <asp:Panel runat="server" ID="pnlManagePropertyTab" Visible="false">
                                                <asp:UpdatePanel ID="pnlProperty" runat="server">
                                                    <ContentTemplate>
                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <asp:CheckBox ID="chkPropertyBased" runat="server" Checked="false" OnCheckedChanged="chkPropertyBased_CheckedChanged" AutoPostBack="true" Text="<%$ Resources: PropertyBasedCheckbox %>" />
                                                            </div>
                                                        </div>

                                                        <asp:Panel ID="pnlPropertyDetails" runat="server" CssClass="row">
                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtFilter1_Prop" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchProp1List()" onsearch="SearchProp1List()"
                                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstPropertyNotApplied" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>

                                                            <div class="col-2 col-md-2 pt-3">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddOneProp" runat="server" CssClass="btn btn-sm" OnClick="btnAddOneProp_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddAllProp" runat="server" CssClass="btn btn-sm" OnClick="btnAddAllProp_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveAllProp" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAllProp_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveOneProp" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOneProp_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>

                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtFilter2_Prop" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchProp2List()" onsearch="SearchProp2List()" MaxLength="80"
                                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstPropertyApplied" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                            </div>
                                                        </asp:Panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </asp:Panel>

                                            <asp:Panel runat="server" ID="pnlManageOutletTab" Visible="false">
                                                <asp:Panel ID="pnlOutletDetails" runat="server">
                                                    <asp:UpdatePanel ID="pnlOutlet" runat="server">
                                                        <ContentTemplate>
                                                            <div class="row">
                                                                <div class="form-group col-12 col-md-12">
                                                                    <asp:CheckBox ID="chkOutletBased" runat="server" Checked="false" OnCheckedChanged="chkRedemptionSource_CheckedChanged" AutoPostBack="true" Text="Outlet Based Exception" />
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="form-group col-5 col-md-5">
                                                                    <span><%=Localize("FilterByPropertyLabel") %></span>
                                                                    <asp:DropDownList ID="ddlFilterByProp" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterByProp_SelectedIndexChanged"></asp:DropDownList>
                                                                </div>
                                                                <div class="form-group col-2 col-md-2">
                                                                </div>
                                                                <div class="form-group col-5 col-md-5">
                                                                    <span><%=Localize("FilterByPropertyLabel") %></span>
                                                                    <asp:DropDownList ID="ddlFilterByProp2" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterByProp2_SelectedIndexChanged"></asp:DropDownList>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="form-group col-5 col-md-5">
                                                                    <asp:TextBox ID="txtFilter1_Outlet" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchOutlet1List()" onsearch="SearchOutlet1List()"
                                                                        MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                    <asp:ListBox ID="lstOutletNotApplied" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                                    <asp:ListBox ID="lstOutletNotAppliedFiltered" runat="server" Style="width: 0px; height: 0px; opacity: 0; padding: 0px; overflow: hidden;"
                                                                        DataTextField="Name" DataValueField="ID" SelectionMode="Multiple"></asp:ListBox>
                                                                </div>

                                                                <div class="form-group col-2 col-md-2 pt-4">
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnAddOneOutlet" runat="server" CssClass="btn btn-sm" OnClick="btnAddOneOutlet_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnAddAllOutlet" runat="server" CssClass="btn btn-sm" OnClick="btnAddAllOutlet_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnRemoveAllOutlet" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAllOutlet_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group text-center">
                                                                        <asp:LinkButton ID="btnRemoveOneOutlet" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOneOutlet_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                        </asp:LinkButton>
                                                                    </div>
                                                                </div>

                                                                <div class="form-group col-5 col-md-5">
                                                                    <asp:TextBox ID="txtFilter2_Outlet" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchOutlet2List()" onsearch="SearchOutlet2List()" MaxLength="80"
                                                                        runat="server" placeholder="Search"></asp:TextBox>
                                                                    <asp:ListBox ID="lstOutletApplied" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                                    <asp:ListBox ID="lstOutletAppliedFiltered" runat="server" Style="width: 0px; height: 0px; opacity: 0; padding: 0px; overflow: hidden;"
                                                                        DataTextField="Name" DataValueField="ID" SelectionMode="Multiple"></asp:ListBox>
                                                                </div>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <asp:Panel runat="server" ID="pnlManageRedemption" Visible="false">
                                                <asp:UpdatePanel ID="updPnlRdmption" runat="server">
                                                    <ContentTemplate>
                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <asp:CheckBox ID="chkRedemptionSource" runat="server" Checked="false" OnCheckedChanged="chkRedemptionSource_CheckedChanged" AutoPostBack="true" Text="Configure By Redemption Source" />
                                                            </div>
                                                        </div>

                                                        <asp:Panel ID="pnlRdmption" runat="server" CssClass="row">
                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtUnSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnSelectedSearchList()" onsearch="UnSelectedSearchList()"
                                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstUnselected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>

                                                            <div class="col-2 col-md-2 pt-3">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnSelect" runat="server" CssClass="btn btn-sm" OnClick="btnSelect_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnSelectAll" runat="server" CssClass="btn btn-sm" OnClick="btnSelectAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnDeselectAll" runat="server" CssClass="btn btn-sm" OnClick="btnDeselectAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnDeselect" runat="server" CssClass="btn btn-sm" OnClick="btnDeselect_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>

                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedSearchList()" onsearch="SelectedSearchList()" MaxLength="80"
                                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstSelected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                            </div>
                                                        </asp:Panel>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </asp:Panel>

                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-center">
                                                <asp:Label ID="lblExceptionMsg" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Panel ID="pnlExceptionCmd" runat="server">
                                                <asp:Button ID="btnExeptionCancel" runat="server" Text="<%$ Resources: CancelButton %>" CssClass="btn btn-sm btn-secondary" OnClick="btnExeptionCancel_Click" />
                                                <asp:Button ID="btnReturnToBucketView" runat="server" Text="<%$ Resources: ReturnToBucketViewButton %>" CssClass="btn btn-sm btn-success" OnClick="btnReturnToBucketView_Click" />
                                                <asp:Button ID="btnExeptionSave" runat="server" Text="<%$ Resources: SaveButton %>" CssClass="btn btn-sm btn-info" OnClick="btnExeptionSave_Click" />
                                            </asp:Panel>

                                            <asp:Panel ID="pnlManageScheduleCommand" runat="server" Visible="false">
                                                <div>
                                                    <asp:Button ID="btnScheduleCancel" runat="server" Text="<%$ Resources: CancelButton %>" CssClass="btn btn-sm btn-secondary" OnClick="btnScheduleCancel_Click" />
                                                    <asp:Button ID="btnReturnToBucketView2" runat="server" Text="<%$ Resources: ReturnToBucketViewButton %>" CssClass="btn btn-sm btn-success" OnClick="btnReturnToBucketView_Click" />
                                                    <asp:Button ID="btnScheduleSave" runat="server" Text="<%$ Resources: SaveButton %>" CssClass="btn btn-sm btn-info" OnClick="btnScheduleSave_Click" />
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlManageOutletCommand" runat="server" Visible="false">
                                                <div>
                                                    <asp:Button ID="btnOutletCancel" runat="server" Text="<%$ Resources: CancelButton %>" CssClass="btn btn-sm btn-secondary" OnClick="btnOutletCancel_Click" />
                                                    <asp:Button ID="btnReturnToBucketView4" runat="server" Text="<%$ Resources: ReturnToBucketViewButton %>" CssClass="btn btn-sm btn-success" OnClick="btnReturnToBucketView_Click" />
                                                    <asp:Button ID="btnOutletSave" runat="server" Text="<%$ Resources: SaveButton %>" CssClass="btn btn-sm btn-info" OnClick="btnOutletSave_Click" />
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlManagePropertyCommand" runat="server" Visible="false">
                                                <asp:Button ID="btnPropCancel" runat="server" Text="<%$ Resources: CancelButton %>" CssClass="btn btn-sm btn-secondary" OnClick="btnPropCancel_Click" />
                                                <asp:Button ID="btnReturnToBucketView3" runat="server" Text="<%$ Resources: ReturnToBucketViewButton %>" CssClass="btn btn-sm btn-success" OnClick="btnReturnToBucketView_Click" />
                                                <asp:Button ID="btnPropSave" runat="server" Text="<%$ Resources: SaveButton %>" CssClass="btn btn-sm btn-info" OnClick="btnPropSave_Click" />
                                            </asp:Panel>

                                            <asp:Panel ID="pnlRdmpCmd" runat="server" Visible="false">
                                                <asp:Button ID="btnRdmpCancel" runat="server" Text="<%$ Resources: CancelButton %>" CssClass="btn btn-sm btn-secondary" OnClick="btnRdmpCancel_Click" />
                                                <asp:Button ID="btnRdmpReturnBV" runat="server" Text="<%$ Resources: ReturnToBucketViewButton %>" CssClass="btn btn-sm btn-success" OnClick="btnReturnToBucketView_Click" />
                                                <asp:Button ID="btnRdmpSave" runat="server" Text="<%$ Resources: SaveButton %>" CssClass="btn btn-sm btn-info" OnClick="btnRdmpSave_Click" />
                                            </asp:Panel>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidBucketViewID" runat="server" />
    <asp:HiddenField ID="hidMenuID" runat="server" />
    <asp:HiddenField ID="hdnRatingTypeId" runat="server" />

    <script type="text/javascript">

        function SetStartTime(date) {
            if (date != undefined) {
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var todayDate = new Date();
                todayDate.setHours(0, 0, 0, 0);
                var inputDate = new Date(year, month - 1, day);
                if (todayDate.toString() == inputDate.toString()) {
                    var d = new Date();
                    var hours = d.getHours();
                    var minutes = d.getMinutes();
                    var ampm = hours >= 12 ? 'PM' : 'AM';
                    hours = hours % 12;
                    hours = hours ? hours : 12; // the hour '0' should be '12'
                    var currentTime = hours + ':' + minutes + ' ' + ampm;
                    document.getElementById("<%=txtStartTime.ClientID%>").defaultValue = currentTime;
                }
                else {
                    document.getElementById("<%=txtStartTime.ClientID%>").defaultValue = "12:00 AM";
                }
            }
        }

        function SetEndTime(date) {
            if (date != undefined) {
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                document.getElementById("<%=txtEndTime.ClientID%>").defaultValue = "11:59 PM";
            }
        }

        $(document).on('click', '#startDate', function () {
            $(this).datepicker().on('changeDate', startDateChanged);
        })

        $(document).on('click', '#endDate', function () {
            $(this).datepicker().on('changeDate', endDateChanged);
        })

        function startDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtStartDate.ClientID%>").value = output;
                CompareDatesStartNew();
            }
        }

        function endDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined && !document.getElementById("<%=txtEndDate.ClientID%>").disabled) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtEndDate.ClientID%>").value = output;
                CompareDatesEnd();
            }
        }

        function CompareDatesEnd() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                SuccessMessage('End date cannot be less than Start Date');
                document.getElementById("<%=txtEndDate.ClientID%>").value = "";
            }
            else {
                SetEndTime(endDate);
            }
        }

        function CompareDatesStartNew() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtEndDate.ClientID%>").value = dateStart;
            }
            SetStartTime(dateStart);
        }

        function dayCheckedChange1() {
            var val = document.getElementById("<%= chk1.ClientID %>").checked;
            var st1 = document.getElementById("<%= txtStartTime1.ClientID %>");
            var et1 = document.getElementById("<%= txtEndTime1.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkMondayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("readonly");
            }
        }

        function dayCheckedChange2() {
            var val = document.getElementById("<%= chk2.ClientID %>").checked;
            var st2 = document.getElementById("<%= txtStartTime2.ClientID %>");
            var et2 = document.getElementById("<%= txtEndTime2.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("readonly");
            }
        }

        function dayCheckedChange3() {
            var val = document.getElementById("<%= chk3.ClientID %>").checked;
            var st3 = document.getElementById("<%= txtStartTime3.ClientID %>");
            var et3 = document.getElementById("<%= txtEndTime3.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("readonly");
            }
        }

        function dayCheckedChange4() {
            var val = document.getElementById("<%= chk4.ClientID %>").checked;
            var st4 = document.getElementById("<%= txtStartTime4.ClientID %>");
            var et4 = document.getElementById("<%= txtEndTime4.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("readonly");
            }
        }

        function dayCheckedChange5() {
            var val = document.getElementById("<%= chk5.ClientID %>").checked;
            var st5 = document.getElementById("<%= txtStartTime5.ClientID %>");
            var et5 = document.getElementById("<%= txtEndTime5.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkFridayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("readonly");
            }
        }

        function dayCheckedChange6() {
            var val = document.getElementById("<%= chk6.ClientID %>").checked;
            var st6 = document.getElementById("<%= txtStartTime6.ClientID %>");
            var et6 = document.getElementById("<%= txtEndTime6.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("readonly");
            }
        }

        function dayCheckedChange7() {
            var val = document.getElementById("<%= chk7.ClientID %>").checked;
            var st7 = document.getElementById("<%= txtStartTime7.ClientID %>");
            var et7 = document.getElementById("<%= txtEndTime7.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkSundayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("readonly");
            }
        }

        function CheckedChange1() {
            var val = document.getElementById("<%= chkMondayAllDay.ClientID %>").checked;
            var et1 = document.getElementById("<%= txtEndTime1.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk1.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);
            }
            else {
                document.getElementById("<%= chk1.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "";
            }
        }

        function CheckedChange2() {
            var val = document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked;
            var et2 = document.getElementById("<%= txtEndTime2.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk2.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk2.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "";
            }
        }

        function CheckedChange3() {
            var val = document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked;
            var et3 = document.getElementById("<%= txtEndTime3.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk3.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk3.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "";
            }
        }

        function CheckedChange4() {
            var val = document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked;
            var et4 = document.getElementById("<%= txtEndTime4.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk4.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk4.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "";
            }
        }

        function CheckedChange5() {
            var val = document.getElementById("<%= chkFridayAllDay.ClientID %>").checked;
            var et5 = document.getElementById("<%= txtEndTime5.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk5.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk5.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "";
            }
        }

        function CheckedChange6() {
            var val = document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked;
            var et6 = document.getElementById("<%= txtEndTime6.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk6.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk6.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "";
            }
        }

        function CheckedChange7() {
            var val = document.getElementById("<%= chkSundayAllDay.ClientID %>").checked;
            var et7 = document.getElementById("<%= txtEndTime7.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk7.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "11:59 PM";
                document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk7.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "";
            }
        }
    </script>

    <script type="text/javascript">
        

        function endTimeChanged(ev) {
            if (ev != undefined) {
                var output = $('#endTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime.ClientID%>").value = output;
            }
        }

        function startTimeChanged(ev) {
            if (ev != undefined) {
                var output = $('#startTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime.ClientID%>").value = output;
            }
        }

      

        function endTimeChanged1(ev) {
            var val = document.getElementById("<%= chk1.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime1').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime1.ClientID%>").value = output;
            }
        }

        function startTimeChanged1(ev) {
            var val = document.getElementById("<%= chk1.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime1').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime1.ClientID%>").value = output;
            }
        }

  

        function endTimeChanged2(ev) {
            var val = document.getElementById("<%= chk2.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime2').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime2.ClientID%>").value = output;
            }
        }

        function startTimeChanged2(ev) {
            var val = document.getElementById("<%= chk2.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime2').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime2.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#startTime3', function () {
            $(this).timepicker().on('changeTime', startTimeChanged3);
        })

        $(document).on('click', '#endTime3', function () {
            $(this).timepicker().on('changeTime', endTimeChanged3);
        })

        function endTimeChanged3(ev) {
            var val = document.getElementById("<%= chk3.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime3').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime3.ClientID%>").value = output;
            }
        }

        function startTimeChanged3(ev) {
            var val = document.getElementById("<%= chk3.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime3').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime3.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#startTime4', function () {
            $(this).timepicker().on('changeTime', startTimeChanged4);
        })

        $(document).on('click', '#endTime4', function () {
            $(this).timepicker().on('changeTime', endTimeChanged4);
        })

        function endTimeChanged4(ev) {
            var val = document.getElementById("<%= chk4.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime4').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime4.ClientID%>").value = output;
            }
        }

        function startTimeChanged4(ev) {
            var val = document.getElementById("<%= chk4.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime4').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime4.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#startTime5', function () {
            $(this).timepicker().on('changeTime', startTimeChanged5);
        })

        $(document).on('click', '#endTime5', function () {
            $(this).timepicker().on('changeTime', endTimeChanged5);
        })

        function endTimeChanged5(ev) {
            var val = document.getElementById("<%= chk5.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime5').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime5.ClientID%>").value = output;
            }
        }

        function startTimeChanged5(ev) {
            var val = document.getElementById("<%= chk5.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime5').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime5.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#startTime6', function () {
            $(this).timepicker().on('changeTime', startTimeChanged6);
        })

        $(document).on('click', '#endTime6', function () {
            $(this).timepicker().on('changeTime', endTimeChanged6);
        })

        function endTimeChanged6(ev) {
            var val = document.getElementById("<%= chk6.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime6').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime6.ClientID%>").value = output;
            }
        }

        function startTimeChanged6(ev) {
            var val = document.getElementById("<%= chk6.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime6').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime6.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#startTime7', function () {
            $(this).timepicker().on('changeTime', startTimeChanged7);
        })

        $(document).on('click', '#endTime7', function () {
            $(this).timepicker().on('changeTime', endTimeChanged7);
        })

        function endTimeChanged7(ev) {
            var val = document.getElementById("<%= chk7.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#endTime7').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime7.ClientID%>").value = output;
            }
        }

        function startTimeChanged7(ev) {
            var val = document.getElementById("<%= chk7.ClientID %>").checked;
            if (ev != undefined && val) {
                var output = $('#startTime7').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime7.ClientID%>").value = output;
            }
        }

    </script>

</asp:Content>
