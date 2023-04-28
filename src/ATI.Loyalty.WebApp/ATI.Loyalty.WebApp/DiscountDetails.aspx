<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DiscountDetails.aspx.cs" Inherits="ATI.Loyalty.WebApp.DiscountDetails" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="UCConfig/AuthorizeExt.ascx" TagName="AuthorizeExt" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.DisplayControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    
    <style type="text/css">
        .select2-container {
            width: 100% !important;
        }
        .header {
            padding: 10px 16px !important;
            background: #555;
            color: #f1f1f1;
        }

        .sticky {
            position: fixed !important;
            top: 0;
            width: 100%;
        }

            .sticky + .contentBody {
                padding-top: 102px;
            }

        .multiselect-container {
            width: 100% !important;
        }

        textarea {
            resize: none !important;
        }

        .day {
            background-image: none !important;
        }

        .dateStyle {
            margin-left: -1% !important;
        }

        .bootstrap-iso .text-left {
            text-align: left !important;
        }

        .multiselect-selected-text {
            font-size: .875rem !important;
        }

        .cal {
            background-color: #e9ecef;
            border: 1px solid #ced4da;
            border-radius: .25rem;
            margin-left: -28px !important;
            z-index: 100;
        }

        .text-left {
            text-align: left !important;
        }
    </style>
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    
    <script type="text/javascript">
        function StopParent() {

        }

        function Refresh() {
            parent.idDiscount.click();
        }

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function toggle() {
            var ele = document.getElementById("pnlSearchDis");
            var ico = document.getElementById("tDiscount");
            var tico = document.getElementById("toggle-icon");
            var tico1 = document.getElementById("toggle-iconNew");
            var ele1 = document.getElementById("Panel1");
            var ico1 = document.getElementById("tDiscountCriteria");

            if (ele.style.display == "block") {
                ele.style.display = "none";
                ico.style.background = 'url(images/icon-expand.png) no-repeat';
                tico.style.padding = "20px 0px 0px 0px";
            }
            else {
                ele.style.display = "block";
                ico.style.background = 'url(images/icon-collapse.png) no-repeat';
                tico.style.padding = "0px 5px 0px 5px";

                var objDiv = $('#parentDiv');
                if (objDiv.length > 0) {
                    objDiv[0].scrollTop = objDiv[0].scrollHeight;
                }
            }

        }

        function toggle1() {
            var tico1 = document.getElementById("toggle-iconNew");
            var ele1 = document.getElementById("Panel1");
            var ico1 = document.getElementById("tDiscountCriteria");
            if (ele1.style.display == "block") {

                ele1.style.display = "none";
                ico1.style.background = 'url(images/icon-expand.png) no-repeat';
                tico1.style.padding = "20px 0px 0px 0px";
            }
            else {
                ele1.style.display = "block";
                ico1.style.background = 'url(images/icon-collapse.png) no-repeat';
                tico1.style.padding = "30px 0px 0px 0px";

                var objDiv = $('#parentDiv');
                if (objDiv.length > 0) {
                    objDiv[0].scrollTop = objDiv[0].scrollHeight;
                }
            }

        }

        function isDecimalKey(evt) {

            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode == 46 && evt.srcElement.value.split('.').length > 1) {
                return false;
            }
            if (evt.srcElement.value.split('.').length > 1 && evt.srcElement.value.split('.')[1].length > 1) {
                return false;
            }
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function isNumberKey(evt) {

            var regex = new RegExp("^[0-9-]+$");
            var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
            if (!regex.test(str)) {
                return false;
            }
        }

        $(document).ready(function () {

            /*var ele = document.getElementById("pnlSearchDis");
            var ico = document.getElementById("tDiscount");
            var tico = document.getElementById("toggle-icon");

            ele.style.display = "block";
            ico.style.background = 'url(images/icon-collapse.png) no-repeat';
            tico.style.padding = "30px 0px 0px 0px";*/
        });

        function disableRevenueCenter() {
            $("#RevenuCenters").find("*").prop("disabled", true);
        }

        function checkRevenueCentreGroupMapping() {

            if ($("#chkRevenueCentreGroupMapping").is(':checked')) {
                $("#RevenuCenters").find("*").prop("disabled", false);
            }
            else {
                $("#RevenuCenters").find("*").prop("disabled", true);
            }
        }

        function CheckNumberofUses() {
            if ($("#chkNumberofUses").is(':checked')) {
                $('#txtNumberofUses').attr('readonly', false);
                $('#txtNumberofUses').attr("disabled", false);

                $('#ddlUsage').attr('readonly', false);
                $('#ddlUsage').attr("disabled", false);

            }
            else {
                $('#txtNumberofUses').val("");
                $('#txtNumberofUses').attr('readonly', true);
                $('#txtNumberofUses').attr("disabled", true);

                $('#ddlUsage').attr('readonly', true);
                $('#ddlUsage').attr("disabled", true);
            }
        }

        function CheckDailyMaximumAmount() {
            if ($("#chkDailyMaximumAmount").is(':checked')) {
                $('#txtDailyMaximumAmount').attr('readonly', false);
                $('#txtDailyMaximumAmount').attr("disabled", false);
            }
            else {
                $('#txtDailyMaximumAmount').val("");
                $('#txtDailyMaximumAmount').attr('readonly', true);
                $('#txtDailyMaximumAmount').attr("disabled", true);
            }
        }
        function CheckDaysOfWeek() {

            if ($("#ckhDaysOfWeek").is(':checked')) {
                //$('#chkMon').attr('checked', false);
                //$('#chkTue').attr('checked', false);
                //$('#chkWed').attr('checked', false);
                //$('#chkThu').attr('checked', false);
                //$('#chkFri').attr('checked', false);
                //$('#chkSat').attr('checked', false);
                //$('#chkSun').attr('checked', false);

                SetReadOnly(false);
            } else {
                $('#chkMon').attr('checked', true);
                $('#chkTue').attr('checked', true);
                $('#chkWed').attr('checked', true);
                $('#chkThu').attr('checked', true);
                $('#chkFri').attr('checked', true);
                $('#chkSat').attr('checked', true);
                $('#chkSun').attr('checked', true);
                SetReadOnly(true);
            }
        }

        function SetReadOnly(val) {
            $('#chkMon').attr('readonly', val);
            $('#chkMon').attr("disabled", val);
            $('#chkTue').attr('readonly', val);
            $('#chkTue').attr("disabled", val);
            $('#chkWed').attr('readonly', val);
            $('#chkWed').attr("disabled", val);
            $('#chkThu').attr('readonly', val);
            $('#chkThu').attr("disabled", val);
            $('#chkFri').attr('readonly', val);
            $('#chkFri').attr("disabled", val);
            $('#chkSat').attr('readonly', val);
            $('#chkSat').attr("disabled", val);
            $('#chkSun').attr('readonly', val);
            $('#chkSun').attr("disabled", val);
        };


        $(document).ready(function () {
            //    $("#RevenuCenters").find("*").prop("disabled", true);

            $("#chkRevenueCentreGroupMapping").change(function () {
                if ($("#chkRevenueCentreGroupMapping").is(':checked')) {
                    $("#RevenuCenters").find("*").prop("disabled", false);
                }
                else {
                    $("#RevenuCenters").find("*").prop("disabled", true);
                }
            });

            $("#chkNumberofUses").change(function () {
                if ($("#chkNumberofUses").is(':checked')) {
                    $('#txtNumberofUses').attr('readonly', false);
                    $('#txtNumberofUses').attr("disabled", false);

                    $('#ddlUsage').attr('readonly', false);
                    $('#ddlUsage').attr("disabled", false);

                }
                else {
                    $('#txtNumberofUses').val("");
                    $('#txtNumberofUses').attr('readonly', true);
                    $('#txtNumberofUses').attr("disabled", true);

                    $('#ddlUsage').attr('readonly', true);
                    $('#ddlUsage').attr("disabled", true);
                }
            });
            if ($("#chkNumberofUses").is(':checked')) {
                $('#txtNumberofUses').attr('readonly', false);
                $('#txtNumberofUses').attr("disabled", false);

                $('#ddlUsage').attr('readonly', false);
                $('#ddlUsage').attr("disabled", false);

            }
            else {
                $('#txtNumberofUses').val("");
                $('#txtNumberofUses').attr('readonly', true);
                $('#txtNumberofUses').attr("disabled", true);

                $('#ddlUsage').attr('readonly', true);
                $('#ddlUsage').attr("disabled", true);
            }
        });

        $(document).ready(function () {

            $("#chkDailyMaximumAmount").change(function () {
                if ($("#chkDailyMaximumAmount").is(':checked')) {
                    $('#txtDailyMaximumAmount').attr('readonly', false);
                    $('#txtDailyMaximumAmount').attr("disabled", false);
                }
                else {
                    $('#txtDailyMaximumAmount').val("");
                    $('#txtDailyMaximumAmount').attr('readonly', true);
                    $('#txtDailyMaximumAmount').attr("disabled", true);
                }
            });
            if ($("#chkDailyMaximumAmount").is(':checked')) {
                $('#txtDailyMaximumAmount').attr('readonly', false);
                $('#txtDailyMaximumAmount').attr("disabled", false);
            }
            else {
                $('#txtDailyMaximumAmount').val("");
                $('#txtDailyMaximumAmount').attr('readonly', true);
                $('#txtDailyMaximumAmount').attr("disabled", true);
            }
        });


        $(document).ready(function () {
            //  SetReadOnly(true);

            $("#ckhDaysOfWeek").change(function () {
                if ($("#ckhDaysOfWeek").is(':checked')) {
                    SetReadOnly(false);
                } else {
                    $('#chkMon').attr('checked', true);
                    $('#chkTue').attr('checked', true);
                    $('#chkWed').attr('checked', true);
                    $('#chkThu').attr('checked', true);
                    $('#chkFri').attr('checked', true);
                    $('#chkSat').attr('checked', true);
                    $('#chkSun').attr('checked', true);
                    SetReadOnly(true);

                }
            });
        });

        function LaunchDiscountCriteriaPopUp(title) {
            $("#divDiscountCriteriaPopup .modal-title").html(title);
            $("#divDiscountCriteriaPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function LaunchGroupSearchPopup(title) {
            $("#divGroupSearchPopup .modal-title").html(title);
            $("#divGroupSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }


        function SearchList() {

            var selectionEl = document.getElementById('<%= lstDiscounts.ClientID %>');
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

        function IncludedFilterSearchList() {

            var selectionEl = document.getElementById('<%= lstDiscountIncluded.ClientID %>');
            var tb = document.getElementById('<%= txtIncludedFilter.ClientID %>');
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

        function ExcludedFilterSearchList() {

            var selectionEl = document.getElementById('<%= lstDiscountExcluded.ClientID %>');
            var tb = document.getElementById('<%= txtExcludedFilter.ClientID %>');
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

        function IncludedRevenueCenterearchList() {

            var selectionEl = document.getElementById('<%= lstIncludeRevenueCenter.ClientID %>');
            var tb = document.getElementById('<%= txtIncludedRevenueCenter.ClientID %>');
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

        function ExcludedTerminalSearchList() {

            var selectionEl = document.getElementById('<%= lstExcludeRevenueCenter.ClientID %>');
            var tb = document.getElementById('<%= txtExcludedTerminal.ClientID %>');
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

    </script>

</head>
<body>
    <form id="DiscountDetails" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <span>Property</span>
                            <asp:DropDownList ID="ddlPropertyList" CssClass="form-control form-control-sm mb-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                            </asp:DropDownList>
                            <span>Status</span>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstDiscounts" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstDiscounts_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAdddiscountDefinition" runat="server" CssClass="btn btn-sm bg-info" OnClick="btnAdddiscountDefinition_Click" ToolTip="Add Discount Defintion">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body scroll-y" style="height: 580px;">

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblDiscountName" Text="Discount Name" CssClass="required" runat="server"></asp:Label>
                                            <asp:TextBox CssClass="form-control form-control-sm" ID="txtDiscountName" runat="server" MaxLength="80"></asp:TextBox>

                                        </div>
                                        <div class="col-7 col-md-7">
                                            <asp:Label ID="lblDescription" Text="Description" runat="server"></asp:Label>
                                            <asp:TextBox CssClass="form-control form-control-sm" TextMode="multiline" Columns="50" Rows="2" Style="resize: none;" ID="txtDiscountDiscription"
                                                runat="server" MaxLength="500"></asp:TextBox>
                                        </div>
                                        <div class="col-1 col-md-1 form-check mt-3">
                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" Font-Bold="false" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-3 col-md-3">
                                            <span class="required">Start Date</span>
                                            <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span class="required">Start Time</span>
                                            <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span class="required">End Date</span>
                                            <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span class="required">End Time</span>
                                            <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col col">
                                            <span class="text-bold">Discount Type</span>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblFlatAmount" Text="Flat Amount" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtFlatAmount" CssClass="form-control form-control-sm" runat="server" onkeypress="return isDecimalKey(event)" MaxLength="8"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblAndOR" Text="AND/OR/%" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtPercentage" CssClass="form-control form-control-sm" runat="server" MaxLength="9" onkeypress="return isDecimalKey(event)"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblDiscountRanking" Text="Discount Ranking" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtDiscountRanking" CssClass="form-control form-control-sm" runat="server" MaxLength="4" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col col">
                                            <span class="text-bold">Property/Property Groups</span>
                                        </div>
                                    </div>

                                    <asp:Panel ID="pnlProprtyGrp" runat="server" CssClass="row">
                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Include</span>
                                            <asp:TextBox ID="txtIncludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="IncludedFilterSearchList()" onsearch="IncludedFilterSearchList()"
                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstDiscountIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2 pt-3">
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddOne_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddAll_Click" OnClientClick="doTimerSync();">
		                                                             <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAll_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOne_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Exclude</span>
                                            <asp:TextBox ID="txtExcludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="ExcludedFilterSearchList()" onsearch="ExcludedFilterSearchList()" MaxLength="80"
                                                runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstDiscountExcluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                        </div>
                                    </asp:Panel>

                                    <div class="row">
                                        <div class="col col">
                                            <span class="text-bold">Limitations</span>
                                        </div>
                                    </div>

                                    <asp:UpdatePanel ID="UpdatePanel_chkNumberofUses" runat="server">
                                        <ContentTemplate>
                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <asp:CheckBox ID="chkNumberofUses" runat="server" Text="Number of Uses" AutoPostBack="true" OnCheckedChanged="chkNumberofUses_CheckedChanged" />
                                                </div>
                                                <div class="col-2 col-md-2">
                                                    <asp:TextBox ID="txtNumberofUses" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="8"></asp:TextBox>
                                                </div>
                                                <div class="col0 col-md0">
                                                    <asp:Label ID="lblper" Text="per" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-2 col-md-2">
                                                    <asp:DropDownList ID="ddlUsage" runat="server" CssClass="form-control form-control-sm">
                                                    </asp:DropDownList>
                                                </div>

                                                <div class="col-3 col-md-3">
                                                    <asp:CheckBox ID="chkDailyMaximumAmount" Text="Daily Maximum Amount" AutoPostBack="true" runat="server" OnCheckedChanged="chkDailyMaximumAmount_CheckedChanged" />
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <asp:TextBox ID="txtDailyMaximumAmount" CssClass="form-control form-control-sm" MaxLength="8" runat="server" onkeypress="return isDecimalKey(event)"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <asp:CheckBox ID="ckhDaysOfWeek" runat="server" Text="Day(s) of Week" AutoPostBack="true" OnCheckedChanged="ckhDaysOfWeek_CheckedChanged" />
                                                </div>

                                                <div class="col-1 col-md-1">
                                                    <asp:CheckBox class="ckhBox" ID="chkSun" Text="Sun" runat="server" />
                                                </div>

                                                <div class="col0 col-md0">
                                                    <asp:CheckBox class="ckhBox" ID="chkMon" Text="Mon" runat="server" />
                                                </div>
                                                <div class="col-1 col-md-1">
                                                    <asp:CheckBox class="ckhBox" ID="chkTue" Text="Tue" runat="server" />
                                                </div>
                                                <div class="col0 col-md0">
                                                    <asp:CheckBox class="ckhBox" ID="chkWed" Text="Wed" runat="server" />
                                                </div>
                                                <div class="col-1 col-md-1">
                                                    <asp:CheckBox class="ckhBox" ID="chkThu" Text="Thu" runat="server" />
                                                </div>
                                                <div class="col0 col-md0">
                                                    <asp:CheckBox class="ckhBox" ID="chkFri" Text="Fri" runat="server" />
                                                </div>
                                                <div class="col-1 col-md-1">
                                                    <asp:CheckBox class="ckhBox" ID="chkSat" Text="Sat" runat="server" />
                                                </div>


                                            </div>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <asp:CheckBox ID="chkRevenueCentreGroupMapping" AutoPostBack="true" runat="server" Text="Revenue Center Group Mapping" OnCheckedChanged="chkRevenueCentreGroupMapping_CheckedChanged" />
                                                </div>
                                            </div>

                                            <asp:Panel ID="updRevenue" runat="server" CssClass="row">
                                                <div class="col-5 col-md-5">
                                                    <span class="text-bold">Include</span>
                                                    <asp:TextBox ID="txtIncludedRevenueCenter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="IncludedRevenueCenterearchList()" onsearch="IncludedRevenueCenterearchList()"
                                                        MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                    <asp:ListBox ID="lstIncludeRevenueCenter" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                </div>

                                                <div class="col-2 col-md-2 pt-3">
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="imgAddOneRevenue" runat="server" CssClass="btn btn-sm" OnClick="btnAddOneRevenue_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="imgAddAllRevenue" runat="server" CssClass="btn btn-sm" OnClick="btnAddAllRevenue_Click" OnClientClick="doTimerSync();">
		                                                             <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="imgRemoveAllRevenue" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAllRevenue_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="imgRemoveOneRevenue" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOneRevenue_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-left text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>

                                                <div class="col-5 col-md-5">
                                                    <span class="text-bold">Exclude</span>
                                                    <asp:TextBox ID="txtExcludedTerminal" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="ExcludedTerminalSearchList()" onsearch="ExcludedTerminalSearchList()" MaxLength="80"
                                                        runat="server" placeholder="Search"></asp:TextBox>
                                                    <asp:ListBox ID="lstExcludeRevenueCenter" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                </div>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                    <div class="row form-group">
                                        <div class="col-9 col-md-9 text-center mt-3">
                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                        <div class="col-3 col-md-3 text-right mt-3">
                                            <asp:Button ID="btnAddDiscountCriteria" runat="server" CssClass="btn btn-sm btn-info" Text="Add Discount Criteria" ToolTip="Add Discount Criteria" OnClick="btnAddDiscountCriteria_Click" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="Repeater1_ItemDataBound" OnItemCommand="Repeater1_ItemCommand">
                                                <HeaderTemplate>
                                                    <table class="table table-head-fixed text-nowrap">
                                                        <tr>
                                                            <th style="width: 50%;">Criteria Type</th>
                                                            <th style="width: 50%;">Criteria Value</th>
                                                        </tr>
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="CriteriaID" Visible="false" Width="0px"
                                                                Text='<%# Eval("CriteriaID") %>' />

                                                            <asp:Label runat="server" ID="Label2"
                                                                Text='<%# Eval("CriteriaType") %>' />
                                                        </td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="CriteriaValue" CssClass="form-control form-control-sm"
                                                                Text='<%# Eval("CriteriaValue") %>' onkeypress="return isNumberKey(event)" />
                                                            <asp:DropDownList runat="server" CssClass="form-control form-control-sm searchable" ID="cboCriteria"
                                                                DataSource='<%# GetOptions( Eval("CriteriaID")) %>' DataTextField="CriteriaValue" DataValueField="CriteriaID">
                                                            </asp:DropDownList>
                                                            <asp:TextBox runat="server" ID="txtGroups" CssClass="form-control form-control-sm" Text='<%# Eval("CriteriaValue") %>' ReadOnly="true" Enabled="false" />
                                                            <asp:Label runat="server" ID="CriteriaType" Visible="false" Width="0px" Text='<%# Eval("CriteriaType") %>' />
                                                            <asp:Label runat="server" ID="GroupMasterIDs" Visible="false" Width="0px" Text='<%# Eval("GroupMasterIDs") %>' />

                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="ImageButton2" runat="server" CssClass="btn btn-tool bg-danger" CommandName="Delete" CommandArgument='<%#Eval("CriteriaID") %>' ToolTip="Delete">
                                                                        <i class="fa fa-trash"></i>     
                                                            </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>

                                                <%--<AlternatingItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:Label runat="server" ID="CriteriaID" Visible="false" Width="0px"
                                                                Text='<%# Eval("CriteriaID") %>' />

                                                            <asp:Label runat="server" ID="Label4"
                                                                Text='<%# Eval("CriteriaType") %>' />
                                                        </td>
                                                        <td>
                                                            <asp:TextBox runat="server" ID="CriteriaValue" CssClass="form-control form-control-sm"
                                                                Text='<%# Eval("CriteriaValue") %>' />
                                                            <asp:DropDownList runat="server" CssClass="form-control form-control-sm searchable" ID="cboCriteria"
                                                                DataSource='<%# GetOptions( Eval("CriteriaID")) %>' DataTextField="CriteriaValue" DataValueField="CriteriaID">
                                                            </asp:DropDownList>
                                                            <asp:TextBox runat="server" ID="txtGroups" CssClass="form-control form-control-sm" Text='<%# Eval("CriteriaValue") %>' ToolTip='<%# Eval("CriteriaValue") %>' ReadOnly="true" />
                                                            <asp:Label runat="server" ID="CriteriaType" Visible="false" Width="0px" Text='<%# Eval("CriteriaType") %>' />
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="ImageButton2" runat="server" CssClass="btn btn-tool bg-danger" CommandName="Delete" CommandArgument='<%#Eval("CriteriaID") %>' ToolTip="Delete">
                                                                        <i class="fa fa-trash"></i>     
                                                            </asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </AlternatingItemTemplate>--%>
                                                <FooterTemplate>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClientClick="doTimerSync();" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="divDiscountCriteriaPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Add Criteria</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <span class="text-bold">Select a Criteria Type to add to the Discount</span>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <asp:ListBox ID="lstCriteriaType" Width="300px" Height="150px" runat="server"></asp:ListBox>
                            </div>
                        </div>
                    </div>

                    <div class="modal-footer">
                        <div class="row pt-2">
                            <div class="col-12">
                                <asp:Button ID="btnDiscountCriteriaCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" OnClick="btnDiscountCriteriaCancel_Click" />
                                <asp:Button ID="btnDiscountCriteriaSelect" CssClass="btn btn-sm btn-info" runat="server" Text="Select" OnClick="btnDiscountCriteriaSelect_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div id="divGroupSearchPopup" class="modal fade">
           <div class="modal-dialog" style="max-width:2000px">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Select Groups</h4>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-12">
                                <uc1:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" CheckBoxVisible="true" PageSize="5" DisableStartDate="true" DisableEndDate="true" 
                                    PositiveActionVisible="false" StatusVisible="true" StatusEnabled ="false" StatusDataColumnVisible="false" DownloadVisible="false"/>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 text-right">
                                <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:Cancel %>" ToolTip="<%$Resources:Cancel %>" />
                                <asp:Button ID="btnSelect" Class="btn btn-secondary" OnClick="btnSelect_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:Select %>" ToolTip="<%$Resources:Select %>" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField runat="server" ID="hdnDiscountTypeID" />
    </form>
</body>

<script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
<script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
<script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
<script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
<script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
<script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
<script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
<script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
<script type="text/javascript" src="Scripts/webapp-master.js"></script>
<script type="text/javascript">

    function Cancel() {
        parent.hideModalPopup('lgCommonModalPopup1');
    }

    $('.datePicker').datetimepicker({
        format: 'MM/DD/yyyy',
        //format: getLocaleDateString($('#ctl00_hdnDateFormat').val()),  //'MM/DD/yyyy',
        useCurrent: false
    });

    $('.timePicker').datetimepicker({
        format: 'LT',
        useCurrent: false
    });


    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        $('.searchable').select2({});

        $('.datePicker').datetimepicker({
            format: 'MM/DD/yyyy',
            useCurrent: false
        });

        $('.timePicker').datetimepicker({
            format: 'LT',
            useCurrent: false
        });

    }

</script>
</html>
