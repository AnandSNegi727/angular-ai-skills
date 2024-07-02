<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManagePeriodicAwards.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManagePeriodicAwards" MaintainScrollPositionOnPostback="true" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        function PeriodicTypeIndexChanged() {

            var e = document.getElementById('<%=ddlPeriodicType.ClientID%>');
            var periodicType = e.options[e.selectedIndex].value;
            var periodicTypeText = e.options[e.selectedIndex].text;
            if (periodicTypeText == "Multiplier" || periodicType == "-1") {
                document.getElementById("<%=txtMaxCount.ClientID %>").disabled = true;
                document.getElementById("<%=txtMaxCountPerPromotion.ClientID %>").disabled = true;
                $("#<%=txtMaxCount.ClientID %>").val('');
                $("#<%=txtMaxCountPerPromotion.ClientID %>").val('');
            }
            else {
                document.getElementById("<%=txtMaxCount.ClientID %>").disabled = false;
                document.getElementById("<%=txtMaxCountPerPromotion.ClientID %>").disabled = false;
            }
        }

    </script>

    <script type="text/javascript">
        function ShowWarningModal() {
            $("#ViewWarningModal .modal-title").html("Periodic Awards");
            $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstPeriodicAwards.ClientID %>');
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

        function InitializeDatePair() {
            if (document.getElementById('<%= pnlPeriodicAwardDetail.ClientID %>') != null) {
                // initialize input widgets first
                $('#periodicDate .date').datepicker({
                    'format': GetDateFormat(),
                    'autoclose': true
                });

                // initialize datepair
                var periodicDateEl = document.getElementById('periodicDate');
                var periodicDatepair = new Datepair(periodicDateEl);
            }
            if (document.getElementById('<%= pnlBlackout.ClientID %>') != null) {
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

                // initialize input widgets first
                $('#dateSection .time').timepicker({
                    'showDuration': true,
                    'timeFormat': 'g:ia'
                });

                $('#dateSection .date').datepicker({
                    'format': GetDateFormat(),
                    'autoclose': true
                });

                // initialize datepair
                var basicExampleEl2 = document.getElementById('dateSection');
                var datepair2 = new Datepair(basicExampleEl2);
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlPeriodicAwardDetail" runat="server" CssClass="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-header">
                        <h3 class="card-title">Periodic Awards</h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                <i class="fas fa-expand"></i>
                            </button>
                        </div>
                    </div>

                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-3">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="<%$Resources:AllOption %>" Value="All"></asp:ListItem>
                                    <asp:ListItem Text="<%$Resources:ActiveOption %>" Value="Active" Selected="true"></asp:ListItem>
                                    <asp:ListItem Text="<%$Resources:InactiveOption %>" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                    CssClass="form-control form-control-sm" Style="border-top: none;"></asp:TextBox>
                                <asp:ListBox ID="lstPeriodicAwards" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                    Style="height: 545px; border-top: none;" OnSelectedIndexChanged="lstPeriodicAwards_SelectedIndexChanged"></asp:ListBox>
                            </div>

                            <div class="col-9">
                                <div class="card">
                                    <div class="card-header">
                                        <ul class="card-title nav nav-pills ml-auto p-2">
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnPeriodicAward" runat="server" CssClass="nav-link active" Text="<%$Resources:PeriodicAwardDetailsTitle %>" OnClick="btnPeriodicAward_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnMultiplier" runat="server" CssClass="nav-link" Text="<%$Resources:MultiplierTitle %>" OnClick="btnMultiplier_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnReprocessMultiplier" runat="server" CssClass="nav-link" Text="<%$Resources:ReprocessMultiplierTitle %>" OnClick="btnReprocessMultiplier_Click" />
                                            </li>
                                        </ul>

                                        <div class="card-tools" style="margin: 28px;">
                                            <asp:LinkButton ID="btnAddAwards" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add" OnClick="btnAddAwards_Click">
                                            <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>
                                        </div>
                                    </div>

                                    <div class="card-body" style="min-height: 475px;">
                                        <asp:UpdatePanel ID="upnlPeriodicAward" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <span id="lblName"><%=Localize("NameLabel") %></span><span style="color: red;">*</span>
                                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("DescriptionLabel") %></span><span style="color: red;">*</span>
                                                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Style="resize: none;" Rows="1" MaxLength="1024" onkeypress="checkTextAreaMaxLength(this,event,'1024');"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("BucketLabel") %></span><span style="color: red;">*</span>
                                                        <asp:DropDownList ID="ddlBucket" CssClass="form-control form-control-sm searchable" runat="server"></asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <div class="row">
                                                            <div class="orm-group col-6 col-md-6">
                                                                <span><%=Localize("AmountLabel") %></span><span style="color: red;">*</span>
                                                                <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control form-control-sm" MaxLength="9" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                            </div>
                                                            <div class="orm-group col-6 col-md-6 mt-4">
                                                                <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="<%$Resources:ActiveLabel %>" />
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("PropertyLabel") %></span><span style="color: red;">*</span>
                                                        <asp:DropDownList ID="ddlProperty" multiple="multiple" CssClass="form-control form-control-sm searchable" runat="server"></asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("TypeLabel") %></span><span style="color: red;">*</span>
                                                        <asp:DropDownList ID="ddlPeriodicType" CssClass="form-control form-control-sm searchable" runat="server" onchange="PeriodicTypeIndexChanged()"></asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("TimeframeLabel") %></span><span style="color: red;">*</span>
                                                        <asp:DropDownList ID="ddlPeriodicTimeFrame" CssClass="form-control form-control-sm searchable" runat="server"></asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("ThresholdLabel") %></span><span style="color: red;">*</span>
                                                        <asp:TextBox ID="txtThreshold" runat="server" CssClass="form-control form-control-sm" MaxLength="9" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("StartDateLabel") %></span><span style="color: red;">*</span>
                                                        <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                            <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("EndDateLabel") %></span><span style="color: red;">*</span>
                                                        <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                            <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("MaxCountPerPromotionLabel") %></span>
                                                        <asp:TextBox ID="txtMaxCountPerPromotion" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="6" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span><%=Localize("MaxCountPerPeriodLabel") %></span>
                                                        <asp:TextBox ID="txtMaxCount" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="6" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-12 col-md-12 text-center">
                                                        <asp:Label ID="lblAwardErrorMsg" runat="server" ForeColor="Red"></asp:Label>
                                                    </div>
                                                </div>


                                                <asp:HiddenField ID="hdnPeriodicAwardID" runat="server" />
                                                <asp:HiddenField ID="hdnPeriodicAwardBlackOutID" runat="server" Value="0" />
                                                <asp:HiddenField ID="hidTabName" runat="server" />
                                                <asp:HiddenField ID="hidID" runat="server" />
                                                <asp:HiddenField ID="hdnSelectedProps" runat="server" />
                                                <asp:HiddenField ID="hidDateFormat" runat="server" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="btnSave" />
                                                <asp:PostBackTrigger ControlID="btnCancel" />
                                                <asp:PostBackTrigger ControlID="btnBlackout" />
                                                <asp:PostBackTrigger ControlID="btnBlackoutSave" />
                                                <asp:PostBackTrigger ControlID="btnBlackoutCancel" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </div>

                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CancelButton %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                        <asp:Button ID="btnBlackout" runat="server" Text="<%$Resources:BlackoutButton %>" CssClass="btn btn-sm btn-danger" OnClick="btnBlackout_Click" />
                                        <asp:Button ID="btnSave" runat="server" Text="<%$Resources:SaveButton %>" CssClass="btn btn-sm btn-success" OnClick="btnSave_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
    </asp:Panel>

    <asp:Panel ID="pnlBlackout" runat="server" CssClass="row" Visible="false">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Excluded Time Period</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-2">
                                        <asp:LinkButton ID="lnkAddNewBlackout" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Excluded Time Period" OnClick="lnkAddNewBlackout_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-3">
                                            <div class="card" style="min-height: 450px;">
                                                <div class="row form-group ml-1 pt-1">
                                                    <div class="col-11">
                                                        <div class="input-group input-group-sm mt-1">
                                                            <asp:TextBox ID="txtBlackoutfilter" TextMode="Search" runat="server" placeholder="Search" CssClass="form-control"></asp:TextBox>
                                                            <span class="input-group-append">
                                                                <asp:LinkButton runat="server" ID="linkbtnSearch" CssClass="btn btn-info btn-flat" OnClick="linkbtnSearch_Click">
				                                            <i class="fa fa-search mt-1" title="Search"></i>
                                                                </asp:LinkButton>
                                                            </span>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row form-group ml-1">
                                                    <div class="col-11">
                                                        <span>Exists within Start Date</span>
                                                        <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                            <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row form-group ml-1">
                                                    <div class="col-11">
                                                        <span>Exists within End Date</span>
                                                        <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                            <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row form-group ml-1">
                                                    <div class="col-11">
                                                        <span>Filter Status</span>
                                                        <div class="row form-group">
                                                            <div class="col-5">
                                                                <asp:CheckBox ID="chkBlackoutStatusActive" runat="server"></asp:CheckBox><label>Active</label>
                                                            </div>
                                                            <div class="col-5">
                                                                <asp:CheckBox ID="chkBlackoutStatusInactive" runat="server" /><label>Inactive</label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-3">
                                            <div class="card" style="min-height: 450px;">
                                                <div class="row form-group ml-1 pt-1">
                                                    <div class="col-10">
                                                        <span><%=Localize("BlackoutSelectLabel") %></span>
                                                    </div>
                                                </div>
                                                <div class="row ml-1">
                                                    <div class="col-11 scroll-y" style="max-height: 200px;">
                                                        <asp:RadioButtonList ID="rblistBlackouts" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblistBlackouts_SelectedIndexChanged">
                                                        </asp:RadioButtonList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="col-6">
                                            <div class="card" style="min-height: 450px;">
                                                <asp:Panel ID="pnlPeriodicBlackout" runat="server">
                                                    <div class="row form-group ml-1 mt-1">
                                                        <div class="col-5 col-md-5">
                                                            <span>Excluded Time Period Name</span>
                                                            <asp:TextBox ID="txtBlackOutName" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <span>Excluded Time Period Type</span>
                                                            <asp:DropDownList ID="ddlScheduleType" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlScheduleType_SelectedIndexChanged">
                                                                <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="Fixed" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Repeating" Value="2"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>

                                                        <div class="col-2 col-md-2 mt-4">
                                                            <asp:CheckBox ID="chkBlackoutActive" runat="server" Text="Active" Checked="true" />
                                                        </div>
                                                    </div>

                                                    <div class="row form-group ml-3">
                                                        <asp:Panel ID="pnlDateTime" runat="server">
                                                            <div class="row form-group">
                                                                <div class="col-md-12">
                                                                    <label><%=Localize("DateRangeLabel") %></label>
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-6 col-md-6">
                                                                    <span>Start Date</span>
                                                                    <div class="input-group date datePicker" id="eventBlackOutStartDate" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtBlackoutStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventBlackOutStartDate" />
                                                                        <div class="input-group-append" data-target="#eventBlackOutStartDate" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span>Start Time</span>
                                                                    <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-6 col-md-6">
                                                                    <span>End Date</span>
                                                                    <div class="input-group date datePicker" id="eventBlackOutEndDate" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtBlackoutEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventBlackOutEndDate" />
                                                                        <div class="input-group-append" data-target="#eventBlackOutEndDate" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <span>End Time</span>
                                                                    <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                                        <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                                        <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>
                                                    </div>

                                                    <div class="row form-group ml-1">
                                                        <asp:Panel ID="pnlDays" runat="server">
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
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblBlackoutErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>

                                </div>

                                <div id="pnlPeriodicBlackoutBtn" runat="server" class="card-footer text-right">
                                    <asp:Button ID="btnBlackoutSave" CssClass="btn btn-sm btn-info" Text="<%$Resources:SaveButton %>" runat="server" OnClick="btnBlackoutSave_Click"></asp:Button>
                                    <asp:Button ID="btnBlackoutCancel" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CancelButton %>" runat="server" OnClick="btnBlackoutCancel_Click"></asp:Button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="bootstrap-iso">
        <div id="ViewWarningModal" class="modal fade border-success modal-lg:modal-dialog-centered">
            <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                <div class="modal-content" style="width: 400px; height: 200px;">
                    <div class="modal-header alert-warning" style="font-size: small">
                        <h6 class="modal-title font-weight-bold text-dark"></h6>
                        <button type="button" class="close">&times;</button>
                    </div>
                    <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div style="width: 98%; margin-top: 5px;">
                                    <div style="height: 65px;">
                                        <span>Do you want to continue without saving your changes?</span>
                                    </div>
                                    <div style="margin: 10px;">
                                        <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="GoRight btn small btn-secondary" Style="font: -webkit-control; height: 30px;" OnClick="btnDialogCancel_Click" />
                                        <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="GoRight btn small btn-primary" Style="font: -webkit-control; height: 30px;" OnClick="btnDialogOK_Click" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hdTargetBuckets" runat="server" />
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>
    <asp:HiddenField ID="hdnSelectedProperty" runat="server" Value="" />

    <script type="text/javascript">
        $(document).ready(function () {
            $(".time.start").each(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

            $(".time.start").change(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

            $(".time.end").each(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

            $(".time.end").change(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

        });




    </script>

    <script type="text/javascript">        

        $(function () {
            $('.inner_content_divScroll').slimScroll({
                height: '600px'
            });
        });

    </script>

    <script type="text/javascript">

        $(function () {
            $("#ctl00_ContentPlaceHolder1_ddlProperty").change(function () {
                $('#ctl00_ContentPlaceHolder1_hdnSelectedProperty').val($(this).val())
            });
        });


        $(document).ready(function () {
            if ($('#ctl00_ContentPlaceHolder1_hdnSelectedProperty').val() != '') {
                var selectedBuckets = $('#ctl00_ContentPlaceHolder1_hdnSelectedProperty').val().split(',');
                if (selectedBuckets != '') {
                    $("#ctl00_ContentPlaceHolder1_ddlProperty").val(selectedBuckets).trigger('change');
                }
            }
            else {
                $("#ctl00_ContentPlaceHolder1_ddlProperty").val('').trigger('change');
            }
        });

        function disableTexboxes() {

            if (document.getElementById("<%= chkMondayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkMondayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);
                }
            }
            if (document.getElementById("<%= chkTuesdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkWednesdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkThursdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkFridayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkFridayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkSaturdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkSundayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkSundayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);

                }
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
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("readonly");
                $(st1).parent('div').removeClass("darkbg");
                $(et1).parent('div').removeClass("darkbg");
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
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("readonly");
                $(st2).parent('div').removeClass("darkbg");
                $(et2).parent('div').removeClass("darkbg");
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
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("readonly");
                $(st3).parent('div').removeClass("darkbg");
                $(et3).parent('div').removeClass("darkbg");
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
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("readonly");
                $(st4).parent('div').removeClass("darkbg");
                $(et4).parent('div').removeClass("darkbg");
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
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("readonly");
                $(st5).parent('div').removeClass("darkbg");
                $(et5).parent('div').removeClass("darkbg");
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
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("readonly");
                $(st6).parent('div').removeClass("darkbg");
                $(et6).parent('div').removeClass("darkbg");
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
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("readonly");
                $(st7).parent('div').removeClass("darkbg");
                $(et7).parent('div').removeClass("darkbg");
            }
        }

        function CheckedChange1() {
            var val = document.getElementById("<%= chkMondayAllDay.ClientID %>").checked;
            var et1 = document.getElementById("<%= txtEndTime1.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk1.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "11:59 PM";
                $(et1).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);


            }
            else {
                document.getElementById("<%= chk1.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("readonly");
                $(et1).parent('div').removeClass("darkbg");
            }
        }

        function CheckedChange2() {
            var val = document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked;
            var et2 = document.getElementById("<%= txtEndTime2.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk2.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "11:59 PM";
                $(et2).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk2.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("readonly");
                $(et2).parent('div').removeClass("darkbg");
            }
        }

        function CheckedChange3() {
            var val = document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked;
            var et3 = document.getElementById("<%= txtEndTime3.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk3.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "11:59 PM";
                $(et3).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk3.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("readonly");
                $(et3).parent('div').removeClass("darkbg");
            }
        }
        function CheckedChange4() {
            var val = document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked;
            var et4 = document.getElementById("<%= txtEndTime4.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk4.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "11:59 PM";
                $(et4).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk4.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("readonly");
                $(et4).parent('div').removeClass("darkbg");
            }
        }
        function CheckedChange5() {
            var val = document.getElementById("<%= chkFridayAllDay.ClientID %>").checked;

            var et5 = document.getElementById("<%= txtEndTime5.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk5.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "11:59 PM";
                $(et5).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk5.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("readonly");
                $(et5).parent('div').removeClass("darkbg");

            }
        }
        function CheckedChange6() {
            var val = document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked;
            var et6 = document.getElementById("<%= txtEndTime6.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk6.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "11:59 PM";
                $(et6).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk6.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("readonly");
                $(et6).parent('div').removeClass("darkbg");
            }
        }
        function CheckedChange7() {
            var val = document.getElementById("<%= chkSundayAllDay.ClientID %>").checked;
            var et7 = document.getElementById("<%= txtEndTime7.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk7.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "11:59 PM";
                $(et7).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk7.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("readonly");
                $(et7).parent('div').removeClass("darkbg");
            }
        }

        $(document).on('click', '#startDateBlackout', function () {
            $(this).datepicker().on('changeDate', dateChangedStartDate);
        })

        $(document).on('click', '#endDateBlackout', function () {
            $(this).datepicker().on('changeDate', dateChangedendDate);
        })

        //$(document).on('click', '#startDate', function () {
        //    $(this).datepicker().on('changeDate', dateChangedStartDate1);
        //})

        //$(document).on('click', '#endDate', function () {
        //    $(this).datepicker().on('changeDate', dateChangedendDate1);
        //})

        function dateChangedStartDate(ev) {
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
                document.getElementById("<%=txtBlackoutStartDate.ClientID%>").value = localDate.toLocaleDateString(lang);
            }
        }

        function dateChangedendDate(ev) {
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
                document.getElementById("<%=txtBlackoutEndDate.ClientID%>").value = localDate.toLocaleDateString(lang);
            }
        }

        function dateChangedStartDate1(ev) {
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

        function dateChangedendDate1(ev) {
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

        $(document).on('click', '#existStartDate', function () {
            $(this).datepicker().on('changeDate', dateChangedStart);
        })

        $(document).on('click', '#existEndDate', function () {
            $(this).datepicker().on('changeDate', dateChangedend);
        })

        function dateChangedStart(ev) {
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
                document.getElementById("<%=txtStartDateFilter.ClientID%>").value = localDate.toLocaleDateString(lang);
            }
        }

        function dateChangedend(ev) {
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
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = localDate.toLocaleDateString(lang);
            }
        }

        $(document).ready(function () {
            $('#startDateBlackout').datepicker();
            $('#endDateBlackout').datepicker();
            $('#existStartDate').datepicker();
            $('#existEndDate').datepicker();
            //$('#startDate').datepicker();
            //$('#endDate').datepicker();
        });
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
        $('#periodicDate .date').datepicker({
            'format': GetDateFormat(),
            'autoclose': true
        });

        // initialize datepair
        var periodicDateEl = document.getElementById('periodicDate');
        var periodicDatepair = new Datepair(periodicDateEl);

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
    </script>

    <script type="text/javascript">
        // initialize input widgets first
        $('#dateSection .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#dateSection .date').datepicker({
            'format': GetDateFormat(),
            'autoclose': true
        });

        // initialize datepair
        var basicExampleEl = document.getElementById('dateSection');
        var datepair = new Datepair(basicExampleEl);
    </script>

    <script type="text/javascript">
        function eqHeight() {
            var maxHeight = 0;
            $(".equlaHeight").each(function (index, value) {
                if ($(value).height() > maxHeight) { maxHeight = $(value).height(); }
            });
            $(".equlaHeight").height(maxHeight);
        }
        eqHeight();

    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
