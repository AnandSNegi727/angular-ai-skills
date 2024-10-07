<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="AdministrationReportDynamic.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AdministrationReportDynamic" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .btn:disabled:hover {
            background-color: silver !important;
        }
    </style>


    <script type="text/javascript">

        function setPristine() {
            document.getElementById('<% =hidBucketPristine.ClientID %>').value = 'false';
        }

        function setTierPristine() {
            document.getElementById('<% =hidTierPristine.ClientID %>').value = 'false';
        }

        function setLimitsPristine() {
            document.getElementById('<% =hidLimitsPristine.ClientID %>').value = 'false';
        }

        function isNumberKey(evt, value) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            if (value.length >= 9) {
                return false;
            }
            return true;
        }

        function isValidNumber(event) {
            var clipboardData = event.clipboardData || window.clipboardData;
            var pastedData = clipboardData.getData('Text');
            if (pastedData.match(/^\d+$/)) {
                return true;
            }
            return false;
        }

        function isValidDecimal(event) {
            var pastedData = event.clipboardData.getData('text');
            if (pastedData.match(/^[1-9]\d*(\.\d+)?$/)) {
                return true;
            }
            return false;
        }

        function isDecimalKey(evt) {
            var e = event || evt;
            // Depends on browser supporte e.which or e.keyCode;
            var charCode = e.which || e.keyCode;
            // Allow negative sign at beginning
            if (charCode == 45) {
                if ((evt.value) && (evt.value.length >= 0))
                    return false;
                else
                    return true;
            }
            if (charCode == 46) {
                // Allow only 1 decimal point ('.')...
                if ((evt.value) && (evt.value.indexOf('.') >= 0))
                    return false;
                else
                    return true;

            }
            else if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function minmax(value, min, max) {
            if (parseInt(value) < min || isNaN(parseInt(value)))
                return "";
            else if (parseInt(value) > max)
                return max;
            else return value;
        }



        function SelectItemInTheList() {
            var l = document.getElementById('<%= lstReports.ClientID %>');
            var tb = document.getElementById('<%= txtReportName.ClientID %>');
            if (tb.value == "") {
                ClearSelection(l);
            }
            else {
                for (var i = 0; i < l.options.length; i++) {
                    if (l.options[i].text.toLowerCase().match(tb.value.toLowerCase())) {
                        l.options[i].selected = true;
                        return false;
                    }
                    else {
                        ClearSelection(l);
                    }
                }
            }
        }

        function ClearSelection(lb) {
            lb.selectedIndex = -1;
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstReports.ClientID %>');
            var tb = document.getElementById('<%= txtReportName.ClientID %>');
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

        var items = [];
        function validateControls() {
            items = JSON.parse($("#<%= hdnTransactionType.ClientID %>").val())
            var result = items.filter(function (item) { return item.Key == 'Error'; });
            if (result.length <= 0) {
                return true;
            }
            else {
                return false;
            }
        }
        function manageErrorByJSON(ParameterName, isValid) {
            if (isValid) {
                items = items.filter(function (item) { return item.type !== ParameterName; });
            }
            else {
                items.push({ Key: 'Error', value: true, type: ParameterName });
            }
            $("#<%= hdnTransactionType.ClientID %>").val(JSON.stringify(items));
        }
        function ValidateTime(time) {
            if ($(time).length < 1) {
                return (true)
            }
            var validTime = $(time).val().match(/^(0?[1-9]|1[012])(:[0-5]\d) [APap][mM]$/);
            if (validTime || $(time).val() == '') {
                return (true)
            }
            return (false)
        }

        function getHours(time) {
            var hrs = Number(time.match(/^(\d+)/)[1]);
            var format = time.match(/\s(.*)$/)[1];
            if (format == "PM" && hrs < 12) hrs = hrs + 12;
            if (format == "AM" && hrs == 12) hrs = hrs - 12;
            var hours = hrs.toString();
            if (hrs < 10) hours = "0" + hours;
            return hours;
        }

        function getMinutes(time) {
            var mnts = Number(time.match(/:(\d+)/)[1]);
            var minutes = mnts.toString();
            return mnts.toString();
        }

        function getDateWithTime(date, time) {
            var dtarray = date.split('/');
            var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
            var parsedDate = new Date(dt);
            if ($(time).length > 0)
                if (time.value != '') {
                    if (ValidateTime(time)) {
                        parsedDate.setHours(getHours(time.value));
                        parsedDate.setMinutes(getMinutes(time.value));
                    }
                }
            return parsedDate;
        }
        function handleChange(input) {
            if (input.value < 1) input.value = 10;
            if (input.value > 99) input.value = 99;
        }
        function onlyNumbers(event) {
            var charCode = (event.which) ? event.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }
        function allowOnlyAlphaNumeric(object, e) {
            var regex = new RegExp("^[a-zA-Z0-9,]*$");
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
        function allowOnlyNumeric(object, e) {
            var regex = new RegExp("^[0-9,]*$");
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
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row form-group">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlBucketList" runat="server">
                                <div class="card-header">
                                    <h3 class="card-title"><%=Localize("ReportType") %></h3>
                                </div>
                                <div>
                                    <asp:DropDownList ID="ddlReportType" runat="server" AutoPostBack="True" CssClass="form-control form-control-sm mb-1"
                                        OnSelectedIndexChanged="ddlReportType_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div>
                                    <div class="card-header">
                                        <h3 class="card-title"><%=Localize("Report") %></h3>
                                    </div>
                                    <asp:TextBox ID="txtReportName" CssClass="form-control form-control-sm" placeholder="<%$ Resources: Search %>" TextMode="Search" autocomplete="off" onkeyup="SearchList()" onsearch="SearchList()"
                                        runat="server"></asp:TextBox>
                                    <asp:ListBox ID="lstReports" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="lstReports_SelectedIndexChanged"
                                        Style="height: 425px; overflow-x: auto;"></asp:ListBox>
                            </asp:Panel>
                        </div>
                    </div>
                    <div class="col-9 col-md-9">
                        <div class="card">
                            <div class="card-header">
                                <h3 class="card-title" runat="server"><%=Localize("ReportCriteria") %></h3>
                                <div class="card-tools" style="margin-top: 0;">
                                </div>
                            </div>
                            <div class="card-body">                                
                                <asp:Panel ID="pnlDynamicFilters" runat="server" class="form-group row">
                                </asp:Panel>
                                 <span runat="server" id="ReportSelectError" style="padding-left: 1px; color: red;"><%=Localize("ReportError") %></span>
                                 <span runat="server" id="ReportDataNotAvailable" style="padding-left: 1px; color: red;"></span>
                                <div class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <asp:Label ID="lblrptDesc" Font-Bold="false" ForeColor="Red" runat="server"></asp:Label>
                                    </div>
                                    <div class="col-12 col-md-12 text-right">
                                        <asp:Button ID="BtnNext" Visible="false" runat="server" Text="<%$Resources:Launch %>" CssClass="btn btn-info btn-sm" Height="35px" abIndex="15" OnClientClick="return validateControls();" OnClick="BtnNext_Click" CausesValidation="false" />
                                        <asp:Button ID="btnCancel" Visible="false" runat="server" Text="<%$Resources:Cancel %>" CssClass="btn btn-sm btn-secondary" Height="35px" abIndex="14" OnClick="btnCancel_Click" />
                                    </div>
                                </div>
                               
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>    
    <asp:HiddenField ID="hdnPropStr" runat="server" />
    <asp:HiddenField ID="hdnSelectedProps" runat="server" />
    <asp:HiddenField ID="hdnTransactionType" runat="server" />
    <asp:HiddenField ID="hdnStatus" runat="server" />
    <asp:HiddenField ID="hdnBucketView" runat="server" />
    <asp:HiddenField ID="hidDateFormat" runat="server" />
    <asp:HiddenField ID="hdnCurrentDate" runat="server" Value="" />
    <asp:HiddenField ID="hdnPropertySelectedValues" runat="server" Value="" />
    <div class="clear">
    </div>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>
    <script type="text/javascript">     
        function GetDateFormat() {
            var date = new Date(2000, 10, 22);
            var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
            var format = date.toLocaleDateString(lang);
            format = format.replace('2000', 'yyyy').replace('11', 'mm').replace('22', 'dd');
            return format;
        }

        function Display() {
            var select = document.getElementById('<%=lstReports.ClientID %>');
            var len = select.options.length;
            for (var j = 0; j < len; j++) {
                if (document.getElementById('<%=lstReports.ClientID %>').options[j].selected) {
                    document.getElementById('<%=lblrptDesc.ClientID %>').innerHTML = select[j].innerText;
                    if (select[j].innerText == "Patron Balance Details") {
                        document.getElementById("tr3").style.display = "none";
                        document.getElementById("tr4").style.display = "none";
                        document.getElementById("tr5").style.display = "none";
                    }
                    else {
                        document.getElementById("tr3").style.display = "block";
                        document.getElementById("tr4").style.display = "block";
                        document.getElementById("tr5").style.display = "block";
                    }
                }
            }
        }
    </script>
    <script language="javascript" type="text/javascript">
        function selectitem() {
            // initialize input widgets first
            $('#basicScheduletime .date').datepicker({
                'format': GetDateFormat(),
                'autoclose': true
            });

            $('#basicScheduletime .time').timepicker({
                'showDuration': true,
                'timeFormat': 'g:ia'
            });

            var select = document.getElementById('<%=lstReports.ClientID %>');
            var len = select.options.length;
            for (var j = 0; j < len; j++) {
                if (document.getElementById('<%=lstReports.ClientID %>').options[j].selected) {
                    document.getElementById('<%=lblrptDesc.ClientID %>').innerHTML = select[j].innerText;
                    if (select[j].innerText == "Patron Balance Details") {
                        document.getElementById("tr4").classList.remove("PnlDisplay");
                        document.getElementById("tr1").style.display = "none";
                        document.getElementById("tr2").style.display = "none";
                        document.getElementById("tr3").style.display = "none";
                    }
                    else {
                        document.getElementById("tr4").classList.add("PnlDisplay");
                        document.getElementById("PatronHeight").classList.add("PatronHeight");
                        document.getElementById("tr1").style.display = "block";
                        document.getElementById("tr2").style.display = "block";
                        document.getElementById("tr3").style.display = "block";
                    }
                    break;
                }
            }
            ShowFromDate();
            ShowToDate();
        }

        //$(document).ready(function () {
        //    PreventTransactionTypeEventBubbling();
        //});

        //$(document).ready(function () {
        //    PreventBucketViewEventBubbling();
        //});

        function allowOnlyAlphaNumeric(object, e) {
            var regex = new RegExp("^[a-zA-Z0-9,]*$");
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
        function ShowHidePatronBalance() {
            var select = document.getElementById('<%=lstReports.ClientID %>');
            var len = select.options.length;
            for (var j = 0; j < len; j++) {
                if (document.getElementById('<%=lstReports.ClientID %>').options[j].selected) {
                    document.getElementById('<%=lblrptDesc.ClientID %>').innerHTML = select[j].innerText;
                    if (select[j].innerText == "Patron Balance Details") {
                        document.getElementById("tr4").style.display = "block";
                        document.getElementById("tr1").style.display = "none";
                        document.getElementById("tr2").style.display = "none";
                        document.getElementById("tr3").style.display = "none";
                    }
                    else {
                        document.getElementById("tr4").style.display = "none";
                        document.getElementById("tr1").style.display = "block";
                        document.getElementById("tr2").style.display = "block";
                        document.getElementById("tr3").style.display = "block";
                    }
                }
            }
        }
    </script>
    <asp:HiddenField ID="hidBucketID" runat="server" />
    <asp:HiddenField ID="hidBucketPristine" runat="server" Value="true" />
    <asp:HiddenField ID="hidTierPristine" runat="server" Value="true" />
    <asp:HiddenField ID="hidLimitsPristine" runat="server" Value="true" />
    <asp:HiddenField ID="HiddenField1" runat="server" Value="" />
    <asp:HiddenField ID="HiddenField2" runat="server" Value="en-US" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
