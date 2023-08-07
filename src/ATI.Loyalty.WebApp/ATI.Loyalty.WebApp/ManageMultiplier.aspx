<%@ Page Title="Multiplier" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageMultiplier.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageMultiplier" MaintainScrollPositionOnPostback="true" %>

<%@ Register Src="~/UserControls/uc_CustomDataList.ascx" TagPrefix="uc_CDL" TagName="uc_CustomDataList" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc1" %>
<asp:Content ID="ManageMultiplier" ContentPlaceHolderID="head" runat="server">

    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">

        function ShowWarningModal() {
            $("#ViewWarningModal .modal-title").html("Multiplier");
            $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false });
        }
        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }
        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstMultipliers.ClientID %>');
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

        function allowOnlyNumber(object, e) {
            var regex = new RegExp("^[0-9]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            if (object.text == "") {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function allowOnlyAlphaNumeric(object, e) {
            var regex = new RegExp("^[a-zA-Z0-9_,]*$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            if (object.text == "") {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function SetReadOnlyDays() {
            // initialize input widgets first
            $('#basicScheduletime .time').timepicker({
                'showDuration': true,
                'timeFormat': 'g:ia'
            });

            $('#basicScheduletime .date').datepicker({
                'format': GetDateFormat(),
                'autoclose': true
            });

            // initialize datepair
            var basicExampleEl = document.getElementById('basicScheduletime');
            var datepair = new Datepair(basicExampleEl);


            if (document.getElementById("<%= pnlScheduleTab.ClientID %>") != null) {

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
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="upManageMultiplier" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title">Manage Multiplier</h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-3">
                                    <asp:DropDownList ID="ddlExtStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlExtStatus_SelectedIndexChanged" AutoPostBack="true" onchange="ShowProgress();">
                                        <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                        <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                        CssClass="form-control form-control-sm" Style="border-top: none;"></asp:TextBox>
                                    <asp:ListBox ID="lstMultipliers" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" onchange="ShowProgress();"
                                        Style="height: 570px; border-top: none;" OnSelectedIndexChanged="lstMultipliers_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills ml-auto p-2">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnPeriodicAward" runat="server" CssClass="nav-link" Text="Periodic Award Details" OnClick="btnPeriodicAward_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnMultiplier" runat="server" CssClass="nav-link active" Text="Multiplier" OnClick="btnMultiplier_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnReprocessMultiplier" runat="server" CssClass="nav-link" Text="Reprocess Multiplier" OnClick="btnReprocessMultiplier_Click" />
                                                </li>
                                            </ul>

									<div class="card-tools" style="margin: 28px;">
                                                <asp:LinkButton ID="btnAddMultiplier" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Multiplier" OnClick="btnAddMultiplier_Click" OnClientClick="ShowProgress();">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <div class="row p-1 justify-content-center">
                                            <div class="col-1 align-self-center">
                                                <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                    <span class="sr-only"></span>
                                                </div>
                                            </div>
                                        </div>
                                        <asp:Panel ID="pnlMultiplierTab" runat="server">
                                            <div class="row">
                                                <div class="col-12 col-md-12 col-sm-12">
                                                    <div class="card-body" style="min-height: 525px;">
                                                        <div class="row">
                                                            <div class="form-group col-4 col-md-4">
                                                                <span id="lblName">Name<span style="color: red;">*</span></span>
                                                                <asp:TextBox ID="txtName" CssClass="form-control form-control-sm" runat="server" MaxLength="100"></asp:TextBox>
                                                            </div>

                                                            <div class="form-group col-4 col-md-4">
                                                                <span id="lblMaxEarning">Max Base Earning<span style="color: red;">*</span></span>
                                                                <asp:TextBox ID="txtMaxEarning" MaxLength="9" CssClass="form-control form-control-sm" runat="server" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-4 col-md-4">
                                                                <span id="lblMultiplier">Multiplier<span style="color: red;">*</span></span>
                                                                <asp:TextBox ID="txtMultiplier" MaxLength="9" CssClass="form-control form-control-sm" runat="server" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <span id="lblMultiplierStatus">Status<span style="color: red;">*</span></span>
                                                                <asp:DropDownList ID="ddlMultiplierStatus" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <span id="Label1">Earning Timeframe<span style="color: red;">*</span></span>
                                                                <asp:DropDownList ID="ddlEarningTimeframe" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <span id="lblBaseBucket">Base Bucket<span style="color: red;">*</span></span>
                                                                <asp:DropDownList ID="ddlBaseBucket" CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlBaseBucket_SelectedIndexChanged" onchange="javascript:ShowProgress();"></asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblTargetBucket" runat="server" Text="Target Bucket"></asp:Label>
                                                                <span style="color: red;">*</span>
                                                                <asp:DropDownList ID="ddlTargetBucket" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3 text-bold">
                                                                <span>Filters:</span>
                                                            </div>
                                                        </div>

                                                        <div class="row" style="height: 30px;">
                                                            <div class="form-group col-1 col-md-1">
                                                                <asp:CheckBox ID="chkByTier" OnCheckedChanged="chkByTier_OnCheckedChanged" Text="By Tier" AutoPostBack="true" runat="server" onchange="ShowProgress();" />
                                                            </div>
                                                            <div class="form-group col-2 col-md-2">
                                                                <asp:Label ID="Tier" Font-Underline="true" runat="server" Text="Tier"></asp:Label>
                                                            </div>
                                                            <div class="form-group col-2 col-md-2">
                                                                <asp:Label ID="lblUnits" Font-Underline="true" runat="server" Text="Max Earning"></asp:Label>
                                                            </div>
                                                            <div class="form-group col-0 col-md-0">
                                                            </div>
                                                            <div class="form-group col-7 col-md-7">
                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:CheckBox ID="chkByAssetGroup" OnCheckedChanged="chkByAssetGroup_OnCheckedChanged" Text="By Asset Group" AutoPostBack="true" runat="server" onchange="ShowProgress();" />
                                                                    </div>
                                                                    <div class="form-group col-5 col-md-5">
                                                                        <asp:DropDownList ID="ddlByAssetGroup" CssClass="form-control form-control-sm searchable" runat="server"></asp:DropDownList>

                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:LinkButton ID="lnkManageAssets" OnClick="lnkManageAssets_Click" runat="server"><%=Localize("ManageAssets") %></asp:LinkButton>
                                                                    </div>
                                                                    <div class="form-group col-0 col-md-0" style="margin-left: 41%">
                                                                        <asp:RadioButtonList ID="rblAssetInclude" runat="server" RepeatDirection="Horizontal">
                                                                            <asp:ListItem Selected="True" Text="<%$ Resources: RbAssetValue1 %>" Value="true"></asp:ListItem>
                                                                            <asp:ListItem Text="<%$ Resources: RbAssetValue2 %>" Value="false"></asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="form-group col-5 col-md-5 scroll-y">
                                                                <asp:Repeater ID="rptTiers" ViewStateMode="Enabled" runat="server">
                                                                    <ItemTemplate>
                                                                        <div class="row">
                                                                            <div class="form-group col-2 col-md-2">
                                                                                <asp:Label ID="lblTierID" Font-Underline="true" runat="server" Text='<%#Eval("TierID") %>' Visible="false"></asp:Label>
                                                                            </div>
                                                                            <div class="form-group col-4 col-md-4">
                                                                                <asp:CheckBox ID="chkTierEnabled" runat="server" Checked='<%#Eval("Active") %>' />
                                                                                <asp:Label ID="lblTierName" runat="server" Text='<%#Eval("TierName") %>'></asp:Label>
                                                                            </div>
                                                                            <div class="form-group col-4 col-md-4">
                                                                                <asp:TextBox ID="txtTierEarnLimit" MaxLength="9" CssClass="form-control form-control-sm" runat="server" Text='<%#Eval("MaxTierEarning") %>' onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:Repeater>
                                                            </div>

                                                            <div class="form-group col-7 col-md-7" style="margin-top: 60px;">
                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:CheckBox ID="chkByGame" runat="server" AutoPostBack="true" Text="<%$ Resources: lblByGame %>" OnCheckedChanged="chkByGame_CheckedChanged" onchange="ShowProgress();" />
                                                                    </div>

                                                                    <div class="form-group col-6 col-md-6">
                                                                        <asp:TextBox ID="txtByGame" runat="server" CssClass="form-control form-control-sm" onpaste="return allowOnlyAlphaNumeric(this,event);" onkeypress="return allowOnlyAlphaNumeric(this,event);"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:CheckBox ID="chkByUserGroup" runat="server" Text="<%$ Resources: lblByUserGroup %>" AutoPostBack="true" OnCheckedChanged="chkByUserGroup_CheckedChanged" onchange="ShowProgress();" />
                                                                    </div>

                                                                    <div class="form-group col-6 col-md-6">
                                                                        <uc_CDL:uc_CustomDataList runat="server" ID="ddlGroups" DeleteVisible="true" RepeatColumns="3" ControlHeight="100px" OnDeleting="ddlGroups_Deleting" Visible="false"/>
                                                                        <asp:DropDownList ID="ddlUserGroup" CssClass="form-control form-control-sm searchable" runat="server" multiple="multiple" onchange="UserGroupUpdated(this);"></asp:DropDownList>

                                                                    </div>

                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:Button ID="btnAddRemoveGroup" runat="server" style="white-space: pre-line;" CssClass="btn btn-sm bg-info" Text="Add/Remove Group" OnClick="btnAddRemoveGroup_Click" Visible="false"></asp:Button>
                                                                        <asp:LinkButton ID="lnkManageGroup" OnClick="lnkManageGroup_Click" runat="server">Manage Groups</asp:LinkButton>
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:CheckBox ID="chkGender" OnCheckedChanged="chkGender_OnCheckedChanged" Text="<%$ Resources: lblGender %>" AutoPostBack="true" runat="server" onchange="javascript:ShowProgress();" />
                                                                    </div>

                                                                    <div class="form-group col-6 col-md-6">
                                                                        <asp:DropDownList ID="ddlGender" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:CheckBox ID="chkAge" OnCheckedChanged="chkAge_OnCheckedChanged" Text="By Age" AutoPostBack="true" runat="server" onchange="javascript:ShowProgress();" />
                                                                    </div>
                                                                    <div class="form-group col-9 col-md-9">
                                                                        <div class="row form-group">
                                                                            <div class="col-3">
                                                                                <asp:RadioButton ID="rbFromAndToAge" runat="server" GroupName="ageRange" Text="From" Checked="true" OnCheckedChanged="rbFromAndToAge_OnCheckedChanged" AutoPostBack="true" />
                                                                            </div>
                                                                            <div class="col-3">
                                                                                <asp:TextBox ID="txtFromAge" runat="server" CssClass="form-control form-control-sm" MaxLength="3" onpaste="return allowOnlyNumber(this,event);"
                                                                                    onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                                            </div>
                                                                            <div class="col-2">
                                                                                <asp:Label ID="lblText" runat="server" Text="To"></asp:Label>

                                                                            </div>
                                                                            <div class="col-3">
                                                                                <asp:TextBox ID="txtToAge" runat="server" CssClass="form-control form-control-sm" MaxLength="3" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>

                                                                            </div>
                                                                        </div>
                                                                        <div class="row form-group">
                                                                            <div class="col-3">
                                                                                <asp:RadioButton ID="rbAgeDropDown" runat="server" GroupName="ageRange" Text="Age" Checked="false" OnCheckedChanged="rbAgeDropDown_OnCheckedChanged" AutoPostBack="true" />

                                                                            </div>
                                                                            <div class="col-5">
                                                                                <asp:DropDownList ID="ddlAgeFilter" CssClass="form-control form-control-sm searchable" runat="server"></asp:DropDownList>

                                                                            </div>
                                                                            <div class="col-4">
                                                                                <asp:TextBox ID="txtAgeFilter" runat="server" CssClass="form-control form-control-sm" MaxLength="3" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblMultiplierErrorMsg" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="card-footer text-right">
                                                        <asp:Button ID="btnSave" runat="server" Text="<%$ Resources: btnSave %>" CssClass="btn btn-sm btn-success" OnClick="btnSave_Click" OnClientClick="ShowProgress();" />
                                                        <asp:Button ID="btnCancel" runat="server" Text="<%$ Resources: btnCancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" OnClientClick="ShowProgress();" />
                                                        <asp:Button ID="btnCopy" runat="server" Text="<%$ Resources: btnCopy %>" CssClass="btn btn-sm btn-warning" OnClick="btnCopy_Click" OnClientClick="ShowProgress();" />
                                                        <asp:Button ID="btnSchedule" runat="server" Text="<%$ Resources: btnSchedule %>" CssClass="btn btn-sm btn-info" OnClick="btnSchedule_Click" OnClientClick="ShowProgress();" />
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>

                                        <asp:Panel ID="pnlScheduleTab" Visible="false" runat="server">

                                            <div class="row">
                                                <div class="col-12 col-md-12 col-sm-12">
                                                    <div class="card-body" style="height: 525px;">
                                                        <div class="row form-group">
                                                            <div class="col-3 col-md-3">
                                                                <span>Start Date</span>
                                                                <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                                    <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="col-3 col-md-3">
                                                                <span>Start Time</span>
                                                                <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                                    <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="col-3 col-md-3">
                                                                <span>End Date</span>
                                                                <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                                    <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="col-3 col-md-3">
                                                                <span>End Time</span>
                                                                <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                                    <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div class="row form-group">
                                                            <div class="col-12 col-md-12">
                                                                <asp:CheckBox ID="ChkRepeating" onclick="javascript:CheckRepeating(this);" TabIndex="23" runat="server" Text="Schedule By Day" />
                                                            </div>
                                                        </div>

                                                        <asp:Panel ID="pnlSchedule" runat="server">
                                                            <div class="row form-group ">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <label><%=Localize("StartTimeLabel") %></label>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <label><%=Localize("EndTimeLabel") %></label>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <label><%=Localize("AllDayLabel") %></label>
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk1" runat="server" onclick="return dayCheckedChange1();" /><span><%=Localize("MondayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime0" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime1" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime0"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime0" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime1" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime1" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime1"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime1" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkMondayAllDay" onclick="return CheckedChange1();" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk2" runat="server" onclick="return dayCheckedChange2();" /><span><%=Localize("TuesdayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime2" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime2" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime2"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime2" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="endTime2" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime2" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime2"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#endTime2" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkTuesdayAllDay" onclick="return CheckedChange2();" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk3" runat="server" onclick="return dayCheckedChange3();" /><span><%=Localize("WednesdayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime3" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime3" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime3"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime3" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="endTime3" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime3" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime3"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#endTime3" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkWednesdayAllDay" onclick="return CheckedChange3();" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk4" runat="server" onclick="return dayCheckedChange4();" /><span><%=Localize("ThursdayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime4" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime4" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime4"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime4" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="endTime4" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime4" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime4"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#endTime4" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkThursdayAllDay" onclick="return CheckedChange4();" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk5" runat="server" onclick="return dayCheckedChange5();" /><span><%=Localize("FridayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime5" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime5" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime5"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime5" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="endTime5" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime5" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime5"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#endTime5" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkFridayAllDay" onclick="return CheckedChange5();" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk6" runat="server" onclick="return dayCheckedChange6();" /><span><%=Localize("SaturdayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime6" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime6" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime6"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime6" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="endTime6" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime6" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime6"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#endTime6" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkSaturdayAllDay" onclick="return CheckedChange6();" runat="server" />
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3 ml-3 form-check">
                                                                    <asp:CheckBox ID="chk7" runat="server" onclick="return dayCheckedChange7();" /><span><%=Localize("SundayLabel") %></span>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="startTime7" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStartTime7" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime7"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#startTime7" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-3 col-md-3">
                                                                    <div class="input-group date timePicker" id="endTime7" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime7" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime7"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#endTime7" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-2 col-md-2">
                                                                    <asp:CheckBox ID="chkSundayAllDay" onclick="return CheckedChange7();" runat="server" />
                                                                </div>
                                                            </div>
                                                        </asp:Panel>

                                                        <div class="row">
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblScheduleErrorMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="card-footer text-right">
                                                        <asp:Button ID="btnSaveSchedule" runat="server" Text="<%$ Resources: btnSave %>" CssClass="btn btn-sm btn-info" OnClick="btnSaveSchedule_Click" OnClientClick="ShowProgress();" />
                                                        <asp:Button ID="btnCancelSchedule" runat="server" Text="<%$ Resources: btnCancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancelSchedule_Click" OnClientClick="ShowProgress();" />
                                                        <asp:Button ID="btnBack" runat="server" Text="<%$ Resources: btnBack %>" CssClass="btn btn-sm btn-success" OnClick="btnSchedule_Click" OnClientClick="ShowProgress();" />
                                                    </div>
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

            <div id="ViewWarningModal" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title">MULTIPLIER</h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("ContinueText") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn small btn-secondary" OnClick="btnDialogCancel_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="btn small btn-primary" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
            <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 1000000; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        <%--</td>--%>
                    </tr>
                </table>
            </center>
        </div>

     <div id="divGroupSearchPopup" class="modal fade">
                <div class="modal-dialog" style="max-width: 1000px">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title">Select Groups</h4>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-12">
                                    <uc1:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" CheckBoxVisible="true" PageSize="5" DisableStartDate="true" DisableEndDate="true"
                                        PositiveActionVisible="false" StatusVisible="true" StatusEnabled="false" StatusDataColumnVisible="false" DownloadVisible="false" />
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-12 text-right">
                                    <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:TxtCancel %>" ToolTip="<%$Resources:TxtCancel %>" />
                                    <asp:Button ID="btnSelect" Class="btn btn-secondary" OnClick="btnSelect_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:TxtSelect %>" ToolTip="<%$Resources:TxtSelect %>" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    <asp:HiddenField ID="hidDateFormat" runat="server" />
    <asp:HiddenField ID="hdnSelectedGroups" runat="server" />

    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>

    <script type="text/javascript">
        function UserGroupUpdated(userGroup) {
            $('#ctl00_ContentPlaceHolder1_hdnSelectedGroups').val($(userGroup).val())
        }

        function UpdateGroups(selectedGroup) {
            if (selectedGroup != '') {
                var selectedUserGroups = selectedGroup.split(',');
                if (selectedUserGroups != '') {
                    $("#ctl00_ContentPlaceHolder1_ddlUserGroup").val(selectedUserGroups).trigger('change');
                }
            }
            else {
                $("#ctl00_ContentPlaceHolder1_ddlUserGroup").val('').trigger('change');
            }
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

    </script>

    <script type="text/javascript">

        function CheckRepeating(chkbox) {
            if (chkbox.id == 'ctl00_ContentPlaceHolder1_ChkRepeating') {

                if ($("#ctl00_ContentPlaceHolder1_ChkRepeating").prop('checked')) {

                    $("input[name='ctl00$ContentPlaceHolder1$chkMondayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkTuesdayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkWednesdayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkThursdayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkFridayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkSaturdayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkSundayAllDay']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkMondayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkTuesdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkWednesdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkThursdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkFridayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkSaturdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkSundayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk1']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk1']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk2']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk2']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk3']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk3']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk4']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk4']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk5']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk5']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk7']").parent("span").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk1']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk2']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk3']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk4']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk5']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").removeAttr("disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk7']").removeAttr("disabled");
                }
                else {
                    $("input[name='ctl00$ContentPlaceHolder1$chk1']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk2']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk3']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk4']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk5']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chk7']").prop('checked', false);
                    $("input.isactive").each(function () { $(this).val(""); $(this).prop("disabled", true) });
                    $("input[name='ctl00$ContentPlaceHolder1$chkMondayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkTuesdayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkWednesdayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkThursdayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkFridayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkSaturdayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkSundayAllDay']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk1']").parent("span").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk2']").parent("span").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk3']").parent("span").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk4']").parent("span").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk5']").parent("span").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").parent("span").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk7']").parent("span").attr("disabled", "disabled");

                    $("input[name='ctl00$ContentPlaceHolder1$chk1']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk2']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk3']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk4']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk5']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk6']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chk7']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$chkMondayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkTuesdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkWednesdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkThursdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkFridayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkSaturdayAllDay']").prop('checked', false);
                    $("input[name='ctl00$ContentPlaceHolder1$chkSundayAllDay']").prop('checked', false);

                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime1']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime2']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime3']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime4']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime5']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime6']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtStartTime7']").attr("disabled", "disabled");

                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime1']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime2']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime3']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime4']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime5']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime6']").attr("disabled", "disabled");
                    $("input[name='ctl00$ContentPlaceHolder1$txtEndTime7']").attr("disabled", "disabled");

                    document.getElementById("<%=txtStartTime1.ClientID%>").value = "";
                    document.getElementById("<%=txtStartTime2.ClientID%>").value = "";
                    document.getElementById("<%=txtStartTime3.ClientID%>").value = "";
                    document.getElementById("<%=txtStartTime4.ClientID%>").value = "";
                    document.getElementById("<%=txtStartTime5.ClientID%>").value = "";
                    document.getElementById("<%=txtStartTime6.ClientID%>").value = "";
                    document.getElementById("<%=txtStartTime7.ClientID%>").value = "";

                    document.getElementById("<%=txtEndTime1.ClientID%>").value = "";
                    document.getElementById("<%=txtEndTime2.ClientID%>").value = "";
                    document.getElementById("<%=txtEndTime3.ClientID%>").value = "";
                    document.getElementById("<%=txtEndTime4.ClientID%>").value = "";
                    document.getElementById("<%=txtEndTime5.ClientID%>").value = "";
                    document.getElementById("<%=txtEndTime6.ClientID%>").value = "";
                    document.getElementById("<%=txtEndTime7.ClientID%>").value = "";

                }

            }

        }
    </script>

    <script type="text/javascript">

        $(document).ready(function () {
            $('#startDate').datepicker();
            $('#endDate').datepicker();
            $('#startTime').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime1').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime1').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime2').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime2').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime3').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime3').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime4').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime4').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime5').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime5').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime6').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime6').timepicker({ 'timeFormat': 'g:ia' });
            $('#startTime7').timepicker({ 'timeFormat': 'g:ia' });
            $('#endTime7').timepicker({ 'timeFormat': 'g:ia' });

            //CheckRepeating('ctl00_ContentPlaceHolder1_ChkRepeating');
        });

        $(document).on('click', '#startDate', function () {
            $(this).datepicker().on('changeDate', startDateChanged);
        })

        $(document).on('click', '#endDate', function () {
            $(this).datepicker().on('changeDate', endDateChanged);
        })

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
                var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                var localDate = new Date(year, month - 1, day);
                document.getElementById("<%=txtStartDate.ClientID%>").value = localDate.toLocaleDateString(lang);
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
                var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                var localDate = new Date(year, month - 1, day);
                document.getElementById("<%=txtEndDate.ClientID%>").value = localDate.toLocaleDateString(lang);
            }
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
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("disabled");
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
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("disabled");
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
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("disabled");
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
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("disabled");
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
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("disabled");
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
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("disabled");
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
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("disabled");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("disabled");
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

        function GetDateFormat() {
            var date = new Date(2000, 10, 22);
            var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
            var format = date.toLocaleDateString(lang);
            format = format.replace('2000', 'yyyy').replace('11', 'mm').replace('22', 'dd');
            return format;
        }

        // initialize input widgets first
        $('#basicScheduletime .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#basicScheduletime .date').datepicker({
            'format': GetDateFormat(),
            'autoclose': true
        });

        // initialize datepair
        var basicExampleEl = document.getElementById('basicScheduletime');
        var datepair = new Datepair(basicExampleEl);

        $(document).on('click', '#startTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged);

        })

        $(document).on('click', '#endTime', function () {
            $(this).timepicker().on('changeTime', endTimeChanged);

        })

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

        $(document).on('click', '#startTime1', function () {
            $(this).timepicker().on('changeTime', startTimeChanged1);
        })

        $(document).on('click', '#endTime1', function () {
            $(this).timepicker().on('changeTime', endTimeChanged1);
        })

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

        $(document).on('click', '#startTime2', function () {
            $(this).timepicker().on('changeTime', startTimeChanged2);
        })

        $(document).on('click', '#endTime2', function () {
            $(this).timepicker().on('changeTime', endTimeChanged2);
        })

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
        function LaunchGroupSearchPopup(title) {

            $("#divGroupSearchPopup .modal-title").html(title);
            $("#divGroupSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }
    </script>

</asp:Content>
