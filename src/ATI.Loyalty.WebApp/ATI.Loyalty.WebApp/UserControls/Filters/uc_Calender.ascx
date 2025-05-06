<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_Calender.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.Filters.uc_Calender" %>
<style type="text/css">
    .pnlEarningTimePeriod {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 25px 5px 5px 5px;
        position: relative;
    }

    .lblEarningTimePeriod {
        position: absolute;
        background: #ffff;
        margin-top: -28px;
        position: absolute;
        top: 15px;
        left: 5px;
        background: white;
    }

    .pnlRedemptionTimePeriod {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 25px 5px 5px 5px;
        position: relative;
    }

    .lblRedemptionTimePeriod {
        position: absolute;
        background: #ffff;
        margin-top: -28px;
        position: absolute;
        top: 15px;
        left: 5px;
        background: white;
    }

    .rbSpace {
        margin-left: 3px;
    }

    .rblNumeric {
        margin-right: 10px;
    }

    .txtAlignRT {
        text-align: right;
    }

    .fieldset {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 0px 5px 5px;
        position: relative;
    }

    .legend {
        font-size: 1rem;
        font-weight: 400;
        line-height: 1.5;
        position: absolute;
        top: 5px;
        left: 5px;
        margin-top: -20px;
    }

    .dvlegend {
        overflow: auto;
        height: 117px;
        margin-top: -7px;
    }

    .lblbktSetting {
        position: absolute;
        background: #ffff;
        margin-top: -4px;
        position: absolute;
        top: 5px;
        left: 4px;
        background: white;
    }

    .pnlUpdateLimits {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 5px 5px 5px;
        position: relative;
    }

    .pnlEUniversalLimits {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 5px 5px 5px;
        position: relative;
    }

    .pnlEPropertyLimits {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 5px 5px 5px;
        position: relative;
    }

    .lblPropertyLimits {
        font-size: 12Px;
        font-weight: bold;
    }

    .pnlEBucketTierDefinition1 {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 5px 5px 5px;
        position: relative;
    }

    .dvGrid {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 5px 5px 5px;
        position: relative;
    }

    .tempAlignMent {
        margin-top: 11Px;
    }

    .uLimits {
        padding: 15px 0px 5px 5px;
        position: relative;
    }

    .btnAddTierLimit {
        bottom: 5px;
        right: 0;
        position: absolute;
    }

    .pnlMiddle {
        margin-top: 22Px;
    }

    .rblEBucketType label {
        margin-right: 7Px;
    }

    input[type="radio"] {
        vertical-align: middle;
    }
</style>
<style type="text/css">
    .form-control-sm-width {
    }
</style>
<script language="javascript" type="text/javascript">
    $(document).ready(function () {
        $("#testdate").datepicker({
            autoclose: false,
        });

        var defaultFromDate = '<%=IsGamingDate? PropertyGamingDateTime:PropertyTransactionDateTime%>';
        $('#startDateCalender').datetimepicker({
            format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.Replace('d','D') %>',
            useCurrent: false,
            maxDate: new Date(defaultFromDate)
        });

        $('#startDateCalender2').datetimepicker({
            format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.Replace('d','D') %>',
             useCurrent: false,
             maxDate: new Date(defaultFromDate)
         });

        var defaultToDate = '<%=IsGamingDate? PropertyGamingDateTime:PropertyTransactionDateTime%>';
        $('#endDateCalender').datetimepicker({
            format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.Replace('d','D') %>',
            useCurrent: false,
            maxDate: new Date(defaultToDate)
        });

        $('#endDateCalender2').datetimepicker({
            format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.Replace('d','D') %>',
            useCurrent: false,
            maxDate: new Date(defaultToDate)
        });

    });
    $.datepicker.setDefaults({ showOn: 'both', buttonImageOnly: true, buttonImage: 'img/calendar-green.gif' });
    $('#startDate').datepicker();
    $('#endDate').datepicker();
</script>
<div class="col-12 col-md-12">
    <div class="form-group row">
        <div class="col-3 col-md-3">
            <asp:Label ID="lblfromdate" runat="server"></asp:Label>
            <div class="form-group" id="divStartDate" runat="server">
                <div class="input-group date datePicker" id="startDate<%=FilterInfo.ParameterName %>" data-target-input="nearest">
                    <asp:TextBox ID="txtStartDate" data-target="#startDateCalender<%=FilterInfo.ParameterName %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input form-control-sm-width" MaxLength="10" AutoPostBack="false" />
                    <div class="input-group-append" data-target="#startDate<%=FilterInfo.ParameterName %>" data-toggle="datetimepicker">
                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-3 col-md-3">
            <asp:Label ID="lblfromtime" runat="server"></asp:Label>
            <div class="form-group" id="divStartTime" runat="server">
                <div class="input-group date timePicker" id="startTime<%=FilterInfo.ParameterName %>" data-target-input="nearest">
                    <asp:TextBox ID="txtStartTime" CssClass="form-control form-control-sm datetimepicker-input form-control-sm-width" runat="server"></asp:TextBox>
                    <div class="input-group-append" data-target="#startTime<%=FilterInfo.ParameterName %>" data-toggle="datetimepicker">
                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-3 col-md-3">
            <asp:Label ID="lbltodate" runat="server"></asp:Label>
            <div class="form-group" id="divEndDate" runat="server">
                <div class="input-group date" id="endDate<%=FilterInfo.ParameterName %>" data-target-input="nearest">
                    <asp:TextBox ID="txtEndDate" data-target="#endDateCalender<%=FilterInfo.ParameterName %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input form-control-sm-width" MaxLength="10" AutoPostBack="false" />
                    <div class="input-group-append" data-target="#endDate<%=FilterInfo.ParameterName %>" data-toggle="datetimepicker">
                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-3 col-md-3">
            <asp:Label ID="lbltotime" runat="server"></asp:Label>
            <div class="form-group" id="divEndTime" runat="server">
                <div class="input-group date timePicker" id="endTime<%=FilterInfo.ParameterName %>" data-target-input="nearest">
                    <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker form-control-sm-width" runat="server"></asp:TextBox>
                    <div class="input-group-append" data-target="#endTime<%=FilterInfo.ParameterName %>" data-toggle="datetimepicker">
                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<div class="col-12 col-md-12" id="messageDiv" runat="server" style="display: none;">
    <div class="row form-group">
        <div class="col-12 col-md-12 text-center">
            <asp:Label ID="lblEBMessage" Display="Dynamic" runat="server" Text=""></asp:Label>
        </div>
    </div>
</div>
<asp:HiddenField ID="hidBucketID" runat="server" />
<asp:HiddenField ID="hidBucketPristine" runat="server" Value="true" />
<asp:HiddenField ID="hidTierPristine" runat="server" Value="true" />
<asp:HiddenField ID="hidLimitsPristine" runat="server" Value="true" />
<asp:HiddenField ID="hdnCurrentDate" runat="server" Value="" />
<asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
<script type="text/javascript">    
    $(document).ready(function () {

        function initializeValidate() {
            validateDateTime<%=FilterInfo.ParameterName %>();
            getControlValue<%=FilterInfo.ParameterName %>();
        }
        initializeValidate();

        $("#<%=txtStartDate.ClientID%>").change(function () {
            initializeValidate();
        });
        $("#<%=txtStartDate.ClientID%>").blur(function () {
            initializeValidate();
        });

        $("#<%=txtEndDate.ClientID%>").change(function () {
            initializeValidate();
        });
        $("#<%=txtEndDate.ClientID%>").blur(function () {
            initializeValidate();
        });

        $("#<%=txtStartTime.ClientID%>").change(function () {
            initializeValidate();
        });
        $("#<%=txtStartTime.ClientID%>").blur(function () {
            initializeValidate();
        });

        $("#<%=txtEndTime.ClientID%>").change(function () {
            initializeValidate();
        });
        $("#<%=txtEndTime.ClientID%>").blur(function () {
            initializeValidate();
        });

        function getControlValue<%=FilterInfo.ParameterName %>() {
            if ($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val() != "") {
                items = JSON.parse($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val());
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>'; });
            }
            var itemStartDate = {}; var itemStartTime = {}; var itemEndDate = {}; var itemEndTime = {};
            itemStartDate['Key'] = '#<%= FilterInfo.Attributes.ContainsKey(ATI.Loyalty.Common.Shared.ReportAttribute.TransactionFrom) == true ? FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.TransactionFrom] : FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.DateFrom] %>';
            itemStartDate['value'] = $('#<%= txtStartDate.ClientID %>').val();
            itemStartDate['type'] = '<%= FilterInfo.ParameterName %>';

            itemStartTime['Key'] = '#<%= FilterInfo.Attributes.ContainsKey(ATI.Loyalty.Common.Shared.ReportAttribute.TransactionFromTime) == true ? FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.TransactionFromTime] : FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.DateFromTime] %>';
            itemStartTime['value'] = $('#<%= txtStartTime.ClientID %>').val();
            itemStartTime['type'] = '<%= FilterInfo.ParameterName %>';

            itemEndDate['Key'] = '#<%= FilterInfo.Attributes.ContainsKey(ATI.Loyalty.Common.Shared.ReportAttribute.TransactionTo) == true ? FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.TransactionTo] : FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.DateTo] %>';
            itemEndDate['value'] = $('#<%= txtEndDate.ClientID %>').val();
            itemEndDate['type'] = '<%= FilterInfo.ParameterName %>';

            itemEndTime['Key'] = '#<%= FilterInfo.Attributes.ContainsKey(ATI.Loyalty.Common.Shared.ReportAttribute.TransactionToTime) == true ? FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.TransactionToTime] : FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.DateToTime] %>';
            itemEndTime['value'] = $('#<%= txtEndTime.ClientID %>').val();
            itemEndTime['type'] = '<%= FilterInfo.ParameterName %>';
            items = items.concat(itemStartDate);
            items = items.concat(itemStartTime);
            items = items.concat(itemEndDate);
            items = items.concat(itemEndTime);
            $("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val(JSON.stringify(items));
        }
    });

    function isValidDate(txtDate) {
        var currVal = txtDate;
        if (currVal == '')
            return false;

        var rxDatePattern = /^(\d{1,2})(\/|-)(\d{1,2})(\/|-)(\d{4})$/; //Declare Regex
        var dtArray = currVal.match(rxDatePattern); // is format OK?

        if (dtArray == null)
            return false;

        //Checks for mm/dd/yyyy format.
        dtMonth = dtArray[1];
        dtDay = dtArray[3];
        dtYear = dtArray[5];

        if (dtMonth < 1 || dtMonth > 12)
            return false;
        else if (dtDay < 1 || dtDay > 31)
            return false;
        else if ((dtMonth == 4 || dtMonth == 6 || dtMonth == 9 || dtMonth == 11) && dtDay == 31)
            return false;
        else if (dtMonth == 2) {
            var isleap = (dtYear % 4 == 0 && (dtYear % 100 != 0 || dtYear % 400 == 0));
            if (dtDay > 29 || (dtDay == 29 && !isleap))
                return false;
        }
        return true;
    }

    function validateDateTime<%=FilterInfo.ParameterName %>() {      
        var defaultToDate = '<%=IsGamingDate? PropertyGamingDateTime:PropertyTransactionDateTime%>';
        if ($("#<%=txtStartTime.ClientID%>").length > 0) {
            if (document.getElementById("<%=txtStartTime.ClientID%>").value == "") {
                document.getElementById("<%=txtStartTime.ClientID%>").value = '<%=displayStartTime%>';
            }
            if ($("#<%=txtEndTime.ClientID%>").length > 0) {
                if (document.getElementById("<%=txtEndTime.ClientID%>").value == "") {
                    document.getElementById("<%=txtEndTime.ClientID%>").value = '<%=displayEndTime%>';
                }
            }
        }

        var parsedStartDate = new Date(getDateWithTime(document.getElementById("<%=txtStartDate.ClientID%>").value, document.getElementById("<%=txtStartTime.ClientID%>")));
        var parsedEndDate = new Date(getDateWithTime(document.getElementById("<%=txtEndDate.ClientID%>").value, document.getElementById("<%=txtEndTime.ClientID%>")));
        if (parsedStartDate == "Invalid Date") {
            document.getElementById("<%=txtStartDate.ClientID%>").value = '<%=defaultFromDate%>';
        }
        if (parsedEndDate == "Invalid Date") {
            document.getElementById("<%=txtEndDate.ClientID%>").value = '<%=defaultToDate%>';
        }

        var startdate = document.getElementById("<%=txtStartDate.ClientID%>").value;
        var enddate = document.getElementById("<%=txtEndDate.ClientID%>").value;

        if (!isValidDate(startdate)) {
            var message = "<%=(string)GetLocalResourceObject("InvalidFromDateFormat")%>";
            $('#<%= lblEBMessage.ClientID %>').text(message);
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        if (!isValidDate(enddate)) {
            var message = "<%=(string)GetLocalResourceObject("InvalidToDateFormat")%>";
            $('#<%= lblEBMessage.ClientID %>').text(message);
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }

        if (parsedStartDate > parsedEndDate) {
            var message = "<%=(string)GetLocalResourceObject("ToDateCanNotBeLessThanFromDate")%>";
            $('#<%= lblEBMessage.ClientID %>').text(message);
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            if ($("<%=txtEndTime.ClientID%>").length > 0) {
                document.getElementById("<%=txtEndTime.ClientID%>").value = "";
            }

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        else if (parsedStartDate == "Invalid Date"
            && document.getElementById("<%=txtStartDate.ClientID%>").value.trim() != ""
            && document.getElementById("<%=txtStartDate.ClientID%>").value.trim() != "1/1/1900") {
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            $('#<%= lblEBMessage.ClientID %>').text("<%=(string)GetLocalResourceObject("EnterValidFromDate")%>");

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        else if (parsedEndDate == "Invalid Date" && document.getElementById("<%=txtEndDate.ClientID%>").value.trim() != "") {
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            $('#<%= lblEBMessage.ClientID %>').text("<%=(string)GetLocalResourceObject("EnterValidToDate")%>");

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        else if (!ValidateTime(document.getElementById("<%=txtStartTime.ClientID%>"))) {
            document.getElementById("<%=txtStartTime.ClientID%>").value = '<%=displayStartTime%>'
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            $('#<%= lblEBMessage.ClientID %>').text("<%=(string)GetLocalResourceObject("EnterValidFromTime")%>");

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        else if (!ValidateTime(document.getElementById("<%=txtEndTime.ClientID%>"))) {
            document.getElementById("<%=txtEndTime.ClientID%>").value = '<%=displayEndTime%>'
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            $('#<%= lblEBMessage.ClientID %>').text("<%=(string)GetLocalResourceObject("EnterValidToTime")%>");

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        else if (new Date(enddate) > new Date(defaultToDate))
        {
            var message = "<%=(string)GetLocalResourceObject("ToDateCanNotBeDisabledFutureDate")%>";
            $('#<%= lblEBMessage.ClientID %>').text(message);
            $('#<%= messageDiv.ClientID %>').css("display", "block");
            $('#<%= lblEBMessage.ClientID %>').css("color", "red");
            if ($("<%=txtEndTime.ClientID%>").length > 0) {
                document.getElementById("<%=txtEndTime.ClientID%>").value = "";
            }

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
            return false;
        }
        else {
            $('#<%= messageDiv.ClientID %>').css("display", "none");
            $('#<%= lblEBMessage.ClientID %>').text("");

            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', true);
            return true;
        }
    }
</script>
