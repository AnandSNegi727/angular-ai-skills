<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="LimitCompsByTierOutlet.aspx.cs" Inherits="ATI.Loyalty.WebApp.LimitCompsByTierOutlet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <link href="CSS/SquaredCheckbox.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <style>
        .UnclockedSelect
        {
            background-image: none !important;
            background-color: white;
        }
        .not-active
        {
            pointer-events: none;
            cursor: default;
        }
        
        #dvHeader
        {
            padding: 10px;
            color: #fff;
            font-weight: bold;
        }
        
        .ig_dialog2
        {
            width: 500px;
            position: absolute;
            left: 50%;
            top: 50%;
            margin-left: -200px;
            border: solid 1px #666666;
        }
        
        .ig-dialog-confirmation1
        {
            display: none;
            height: 150px;
            border: 1px solid #ccc;
            color: #000;
            width: 400px;
            position: absolute;
            left: 50%;
            margin-left: -200px;
            top: 50%;
            margin-top: -75px;
            z-index: 10000;
            background-color: #fff;
        }
        
        .tierTable td
        {
            width: 200px;
        }
        
        #divOutlet td
        {
            width: 94px;
            padding-right: 10px;
        }
        
        #tiertable td, #tiertable td label
        {
            width: 80px;
        }
        
        #Outlettable td label
        {
            width: 94px;
            text-align: left;
            display: inline-block;
        }
        
        #divOutlet td input[type="text"], #divOutlet td select
        {
            width: 90px;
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
        
        #OutletControls td
        {
            padding-right: 10px;
        }
        
        #Outlettable td label
        {
            font-weight: bold;
        }
        
        #divTier td
        {
            font-weight: bold;
        }
        
        .modal
        {
            position: fixed;
            top: 0;
            left: 0;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
        }
        
        .loading
        {
            width: 100px;
            height: 100px;
            display: none;
            position: fixed;
            z-index: 999;
        }
        
        .overlay
        {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            z-index: 10;
            background-color: rgba(0,0,0,0.5); /*dim the background*/
        }
        #OutletControls label
        {
            width: 94px;
            font-weight: bold;
            display: block;
        }
        
        #divCompItem td
        {
            width: 94px;
            padding-right: 10px;
        }
        
        
        #CompItemtable td label
        {
            width: 94px;
            text-align: left;
            display: inline-block;
        }
        
        #divCompItem td input[type="text"], #divCompItem td select
        {
            width: 90px;
        }
        
        #CompItemControls td
        {
            padding-right: 10px;
        }
        
        #CompItemtable td label
        {
            font-weight: bold;
        }
        #CompItemControls label
        {
            width: 94px;
            font-weight: bold;
            display: block;
        }
        
        .filterspan
        {
            font-weight: bold;
        }
        
        .filterddl
        {
            margin-top: 10px;
            width: 180px !important;
            margin-left: -40px !important;
            margin-bottom: 5px;
        }
    </style>
    <script type="text/javascript" language="javascript">

        var TierLabelCount;
        var IsMaimumCount;
        var OutletLenght = 0;
        var CompItemLenght = 0;
        var IsOutletCount;
        var IsCompItemCount;
        var MsgDeleted = "Record Deleted Successfully";
        var MsgSuccess = "Record Saved Successfully";
        var MsgUniqueTier = "Please select unique tier from tier dropdown.";
        var MsgUniqueOutlet = "Please select unique outlet from outlet dropdown.";
        var MsgUniqueCompitem = "Please select unique comp item from comp item dropdown.";
        var MsgConfirmTierDelete = "Are you sure you want to delete this tier limit?";
        var MsgConfirmOutletDelete = "Are you sure you want to delete this outlet limit?";
        var MsgConfirmCompitemDelete = "Are you sure you want to delete this comp item limit?";
        var MsgInfoTierlimit = "You have reached maximum tier.";
        var MsgInfoOutletlimit = "You have reached maximum outlet.";
        var MsgInfoCompItemlimit = "You have reached maximum comp item.";

        function pageLoad() {
            bindOutletTierLabel();
            bindCompItemTierLabel();
            bindTierLimit();
            bindOutletLimit("reload");
            bindGetPropertyLimitComp();
            bindOutletbyProperty();
        }

        function CompControlToggle() {
            if ($("#ddlOutletforItem").val() != 0) {
                $('#divCompItemControls').find('input, select, a').attr('disabled', false);
                $('#divCompItemControls').find('a').removeClass('not-active');
                $('#divCompItemControls').find('select').addClass('UnclockedSelect');
            } else {

                $('#divCompItemControls').find('input, select, a').attr('disabled', 'disabled');
                $('#divCompItemControls').find('a').addClass('not-active');
                $('#divCompItemControls').find('select').removeClass('UnclockedSelect');
            }
        }

        function reloadSave() {
            countOutlet = 1;
            countTier = 1;
            countCompItem = 1;
            $("#TierControls table tbody tr").remove();
            $("#OutletControls table tbody tr").remove();
            $("#CompItemControls table tbody tr").remove();
            bindTierLimit();
            bindOutletLimit("reload");
            bindGetPropertyLimitComp();
            bindOutletbyProperty();
            bindCompItemLimit();
            $("#ddlOutletforItem").attr('disabled', true);
            $("#likOutlet").addClass("not-active");
            $("#likCompItem").addClass("not-active");
        }

        function reloadOutlet() {
            countOutlet = 1;
            $("#OutletControls table tbody tr").remove();
            bindOutletLimit();
            CheckOutletCount();
            $("#likOutlet").removeClass("not-active");
            $("#likOutlet").removeAttr("disabled");
            if ($("#ddlPropertyforOutlet").val() == 0) {
                $("#likOutlet").attr("disabled", "disabled");
                $("#likOutlet").addClass("not-active");
            }
        }

        function reloadCompItem() {
            countCompItem = 1;
            $("#CompItemControls table tbody tr").remove();
            bindCompItemLimit();
            CheckCompItemCount();
            $("#likCompItem").removeClass("not-active");
            $("#likCompItem").removeAttr("disabled");
            if ($("#ddlOutletforItem").val() == 0) {
                $("#likCompItem").attr("disabled", "disabled");
                $("#likCompItem").addClass("not-active");
            }
        }

        $(document).ready(function () {
            $("#chkTier").change(function () {
                if ($(this).is(':checked')) {
                    $('#divTier').find('input, select, a').attr('disabled', false);
                    $('#divTier').find('a').removeClass('not-active');
                    $('#divTier').find('select').addClass('UnclockedSelect');
                }
                else {
                    $('#divTier').find('input, select, a').attr('disabled', 'disabled');
                    $('#divTier').find('a').addClass('not-active');
                    $('#divTier').find('select').removeClass('UnclockedSelect');
                }
                $('#divTier').find('.lockedTier').attr('disabled', 'disabled');
                $('#divTier').find('.lockedTier').removeClass('UnclockedSelect');
            });

            $("#chkOutlet").change(function () {
                if ($(this).is(':checked')) {
                    $('#divOutlet').find('input, select, a').attr('disabled', false);
                    $('#divOutlet').find('a').removeClass('not-active');
                    $('#divOutlet').find('select').addClass('UnclockedSelect');
                }
                else {
                    $('#divOutlet').find('input, select, a').attr('disabled', 'disabled');
                    $('#divOutlet').find('a').addClass('not-active');
                    $('#divOutlet').find('select').removeClass('UnclockedSelect');
                }
                $('#divOutlet').find('.lockedOutlet').attr('disabled', 'disabled');
                $('#divOutlet').find('.lockedOutlet').removeClass('UnclockedSelect');
            });

            $("#chkCompItem").change(function () {
                if ($(this).is(':checked')) {
                    $('#divCompItem').find('input, select, a').attr('disabled', false);
                    $('#divCompItem').find('a').removeClass('not-active');
                    $('#divCompItem').find('select').addClass('UnclockedSelect');
                    CompControlToggle();
                }
                else {
                    $('#divCompItem').find('input, select, a').attr('disabled', 'disabled');
                    $('#divCompItem').find('a').addClass('not-active');
                    $('#divCompItem').find('select').removeClass('UnclockedSelect');
                }
                $('#divCompItem').find('.lockedOutlet').attr('disabled', 'disabled');
                $('#divCompItem').find('.lockedOutlet').removeClass('UnclockedSelect');
                if ($("#ddlPropertyforItem").val() == 0) {
                    $("#ddlOutletforItem").attr('disabled', true);
                }
            });

            $(document).on("keyup", "input[type=text]", function () {
                var $textbox = $("#divLimitContainer").find(this);
                console.log($textbox.val());
                var result = false;
                var Regex = '[-+]?([0-9]*\.[0-9]+|[0-9]+)';
                if (/^[0-9]{1,10}$/.test($textbox.val())) {
                    result = true;
                }
                else {
                    $textbox.val("");
                    $textbox.focus();
                    result = false;
                }
            });

            $(document).on("blur", "input[type=text]", function () {
                var $textbox = $("#divLimitContainer").find(this);
                var limitVal = $textbox.val();
                if ($.isNumeric(limitVal)) {
                    $textbox.val(formatCurrency(limitVal.replace('$', '')));
                }
            });
        });

        // Start Tier functionality.
        var countTier = 1;
        function lnkAddTier() {
            AddTier_New();
            $("#hdnId_" + countTier).val("0");
            bindDropDown_New(countTier, null);
            countTier++;
        }

        function AddTier_New() {
            if (IsMaimumCount()) {
                var rowAdded = "<table><tr><td> <select name='ddlTier'  style='width: 180px;' class='newTier'   id='ddlTier_" + countTier + "'></select></td>" +
                "<input type='hidden' name='hdnId' id='hdnId_" + countTier + "' />" +
                "<td> <input name='Limit' id='txtlimit_" + countTier + "' type='text'/> </td>" +
                "<td> <a id='DeleteLimit_" + countTier + "' onclick=lnkDeleteTier('" + countTier + "'); href='javascript:;'>Delete Limit</a> </td>" +
                "</tr></table>";
                $('#TierControls').append(rowAdded);
            }
        }

        function AddTier() {
            var rowAdded = "<table><tr><td> <select name='ddlTier'  style='width: 180px;' class='lockedTier'   id='ddlTier_" + countTier + "'></select></td>" +
                "<input type='hidden' name='hdnId' id='hdnId_" + countTier + "' />" +
                "<td> <input name='Limit' id='txtlimit_" + countTier + "' type='text'/> </td>" +
                "<td> <a id='DeleteLimit_" + countTier + "' onclick=lnkDeleteTier('" + countTier + "'); href='javascript:;'>Delete Limit</a> </td>" +
                "</tr></table>";
            $('#TierControls').append(rowAdded);
        }

        function IsMaimumCount() {
            var tierCountValidate = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
            var countTierValidate = $('select[name=ddlTier]').length;
            if (tierCountValidate == countTierValidate && countTierValidate != 0) {
                SuccessPopup("INFORMATION", MsgInfoTierlimit);
                return false;
            }
            else {
                return true;
            }
        }

        function bindDropDown(countTier, TierID) {
            var selectlistid = "#" + "ddlTier_" + countTier;
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetTierList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        var options = '';
                        for (var i = 0; i < data.d.length; i++) {
                            if (TierID == data.d[i].TierID)
                                options += '<option value="' + data.d[i].TierID + '" selected>' + data.d[i].TierName + '</option>';
                            else
                                options += '<option value="' + data.d[i].TierID + '" >' + data.d[i].TierName + '</option>';
                        }
                        $(selectlistid).html(options);
                        $(selectlistid).attr('disabled', 'disabled');
                    });
                }
            });
        }

        function bindDropDown_New(countTier, TierID) {
            var selectlistid = "#" + "ddlTier_" + countTier;
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetTierListExcluded",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (datan) {
                    $.each(datan, function () {
                        var options = '';
                        for (var i = 0; i < datan.d.length; i++) {
                            if (TierID == datan.d[i].TierID)
                                options += '<option value="' + datan.d[i].TierID + '" selected>' + datan.d[i].TierName + '</option>';
                            else
                                options += '<option value="' + datan.d[i].TierID + '" >' + datan.d[i].TierName + '</option>';
                        }
                        $(selectlistid).html(options);
                        $(selectlistid).attr('disabled', false);
                    });
                }
            });
        }

        function bindTierLimit() {
            var tierlimit = {};
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetTierLimitList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        tierlimit = data;
                        BindTierLimitData(tierlimit);
                    });
                },
                error: function (data) {
                }
            });
        }

        function BindTierLimitData(tierlimit) {
            var recieveddata = tierlimit;
            if (recieveddata != null && recieveddata.d.length > 0) {
                for (i = 0; i < recieveddata.d.length; i++) {
                    AddTier();
                    bindDropDown(countTier, recieveddata.d[i].TierID);
                    $("#hdnId_" + countTier).val(recieveddata.d[i].ID);
                    $("#txtlimit_" + countTier).val(formatCurrency(recieveddata.d[i].DailyLimit));
                    countTier++;
                }
                if (recieveddata.d[0].Active) {
                    $("#chkTier").prop("checked", true);
                    $('#divTier').find('input, select, a').attr('disabled', false);
                }
                else {
                    $("#chkTier").prop("checked", false);
                    $('#divTier').find('input, select, a').attr('disabled', 'disabled');
                }
            }
        }

        function lnkDeleteTier(RowID) {
            ConfirmationPopup(RowID, "CONFIRMATION", MsgConfirmTierDelete, 1);
        }

        function deleteTier(ID, RowID) {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/DeleteTierData",
                data: JSON.stringify({ 'ID': ID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    $("#DeleteLimit_" + RowID + "").parent().closest('tr').remove();
                },
                error: function (data) {
                }
            });
        }
        // END Tier Functionality.

        // Start Outlet Functionality.
        var countOutlet = 1;
        function lnkAddOutlet() {
            if ($("#ddlPropertyforOutlet").val() == 0)
                return;
            if (IsOutletCount <= 0 || IsOutletCount == undefined) {
                SuccessPopup("INFORMATION", "No outlets are available.", 4);
                return;
            }
            AddOutletTiers_New();
            $("#hdnOldCompOutletID_" + countOutlet).val("0");
            bindOutletDDL_new(countOutlet, null);
            countOutlet++;
        }

        function CheckOutletCount() {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetOutletListExcluded",
                data: '{PropertyID: "' + $("#ddlPropertyforOutlet").val() + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        IsOutletCount = data.d.length;
                    });
                }
            });
        }

        function AddOutletTiers_New() {
            if (IsMaimumOutletCount()) {
                var rowAdded;
                var rowCount = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
                if (rowCount == '') {
                    rowCount = TierLabelCount;
                }
                rowAdded = "<table><tr><td> <select name='ddlOutlet' id='ddlOutlet_" + countOutlet + "' name='ddlOutlet'></td>" +
                "<input type='hidden' name='hdnOldCompOutletID' id='hdnOldCompOutletID_" + countOutlet + "' />";
                for (var i = 1; i <= rowCount; i++) {
                    rowAdded += "<td> <input  name='TierOutletLimit' id='txtOutlet_" + countOutlet + "_TierLimit_" + i + "' type='text' /> </td>";
                }
                rowAdded += "<td><label><a id='DeleteOutletLimit_" + countOutlet + "' onclick=lnkDelOutlet('" + countOutlet + "'); href='javascript:;'>Delete Limit</a></label></td></tr></table>";
                $('#OutletControls').append(rowAdded);
            }
        }

        function AddOutletTiers() {
            var rowAdded;
            var rowCount = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
            if (rowCount == '') {
                rowCount = TierLabelCount;
            }
            rowAdded = "<table><tr><td> <select name='ddlOutlet' class='lockedOutlet' id='ddlOutlet_" + countOutlet + "' name='ddlOutlet'></td>" +
                "<input type='hidden' name='hdnOldCompOutletID' id='hdnOldCompOutletID_" + countOutlet + "' />";
            for (var i = 1; i <= rowCount; i++) {
                rowAdded += "<td> <input  name='TierOutletLimit' id='txtOutlet_" + countOutlet + "_TierLimit_" + i + "' type='text' /> </td>";
            }
            rowAdded += "<td><label><a id='DeleteOutletLimit_" + countOutlet + "' onclick=lnkDelOutlet('" + countOutlet + "'); href='javascript:;'>Delete Limit</a></label></td></tr></table>";
            $('#OutletControls').append(rowAdded);
        }

        function IsMaimumOutletCount() {
            var countOutletValidate = $('select[name=ddlOutlet]').length;
            if (OutletLenght == countOutletValidate && countOutletValidate != 0) {
                SuccessPopup("INFORMATION", MsgInfoOutletlimit);
                return false;
            }
            else {
                return true;
            }
        }

        function lnkDelOutlet(countOutlet) {
            ConfirmationPopup(countOutlet, "CONFIRMATION", MsgConfirmOutletDelete, 2);
        }

        function deleteOutlet(OutletID, countOutlet) {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/DeleteOutletData",
                data: JSON.stringify({ 'OutletID': OutletID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    $("#DeleteOutletLimit_" + countOutlet + "").parent().closest('tr').remove();
                },
                error: function (data) {
                }
            });
        }

        function bindOutletTierLabel() {
            var labeldata = {};
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetTierList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        labeldata = data;
                        BindTierOutletLabelData(labeldata);
                    });
                },
                error: function () {
                }
            });
        }

        function BindTierOutletLabelData(labeldata) {
            var OutletLabelData = labeldata;
            if (OutletLabelData != null) {
                TierLabelCount = OutletLabelData.d.length;
                var rowAdded = "<td><label for='tierName'>Outlet</label></td>";
                for (i = 0; i < OutletLabelData.d.length; i++) {
                    rowAdded += "<td><label for='tierName'>" + OutletLabelData.d[i].TierName + "</label> </td>";
                    rowAdded += "<input type='hidden' name='hdnTierId' id='hdnTierId_" + (i + 1) + "' value='" + OutletLabelData.d[i].TierID + "' />";
                }
                rowAdded += "<td><label><a id='likOutlet' onclick='lnkAddOutlet()'  href='javascript:;' class='not-active' disabled='disabled'>Add Limit</a></td>";
                $('#Outlettable tr').append(rowAdded);
            }
        }

        function bindOutletDDL(countOutlet, outletID) {
            var selectlistid = "#" + "ddlOutlet_" + countOutlet;
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetOutletList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        var options = '';
                        OutletLenght = data.d.length;
                        for (var i = 0; i < data.d.length; i++) {
                            if (outletID == data.d[i].OutletID)
                                options += '<option  value="' + data.d[i].OutletID + '" selected>' + data.d[i].OutletName + '</option>';
                            else
                                options += '<option value="' + data.d[i].OutletID + '">' + data.d[i].OutletName + '</option>';
                        }
                        $(selectlistid).html(options);
                        $(selectlistid).attr('disabled', 'disabled');
                    });
                }
            });
        }

        function bindOutletDDL_new(countOutlet, outletID) {
            var selectlistid = "#" + "ddlOutlet_" + countOutlet;
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetOutletListExcluded",
                data: '{PropertyID: "' + $("#ddlPropertyforOutlet").val() + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        var options = '';
                        OutletLenght = data.d[0].TotalOutletCount
                        for (var i = 0; i < data.d.length; i++) {
                            if (outletID == data.d[i].OutletID)
                                options += '<option value="' + data.d[i].OutletID + '" selected>' + data.d[i].OutletName + '</option>';
                            else
                                options += '<option value="' + data.d[i].OutletID + '">' + data.d[i].OutletName + '</option>';
                        }
                        $(selectlistid).html(options);
                    });
                }
            });
        }


        function bindOutletLimit(result) {
            var outletlimit = {};
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetOutletLimitList",
                data: JSON.stringify({ "PropertyID": result == "reload" ? null : $("#ddlPropertyforOutlet").val() }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        outletlimit = data;
                        BindOutletLimitData(outletlimit);
                        HideProgress();
                    });
                },
                error: function () {
                    HideProgress();
                }
            });
        }

        function BindOutletLimitData(outletlimit) {
            var OutletLimitData = outletlimit;
            var outletID = 0;
            var totRowOutlet = 0;
            var rowOutlet;
            var rowTierOutlet;
            var tierRowCount = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
            if (OutletLimitData != null && OutletLimitData.d.length > 0) {
                for (rowOutlet = 0; rowOutlet < OutletLimitData.d.length; rowOutlet++) {
                    if (outletID != OutletLimitData.d[rowOutlet].OutletID) {
                        outletID = OutletLimitData.d[rowOutlet].OutletID;
                        AddOutletTiers();
                        bindOutletDDL(countOutlet, outletID);
                        $("#hdnOldCompOutletID_" + countOutlet).val(outletID);
                        countOutlet++;
                        totRowOutlet = 1;
                    }
                    for (var checkTier = 1; checkTier <= tierRowCount; checkTier++) {
                        hdnTierId = $("#hdnTierId_" + checkTier).val();
                        if (hdnTierId == OutletLimitData.d[rowOutlet].TierID) {
                            $("#txtOutlet_" + (countOutlet - 1) + "_TierLimit_" + checkTier).val(formatCurrency(OutletLimitData.d[rowOutlet].DailyOutTierLimit));
                            break;
                        }
                    }
                    totRowOutlet++;
                }
                if (OutletLimitData.d[0].Active) {
                    $("#chkOutlet").prop("checked", true);
                    $('#divOutlet').find('input, select, a').attr('disabled', false);
                }
                else {
                    $("#chkOutlet").prop("checked", false);
                    $('#divOutlet').find('input, select, a').attr('disabled', 'disabled');
                }
            }
        }
        //END Outlet functionality.

        //Start Cancel functionality.
        function Cancel() {
            countCompItem = 1;
            reloadSave();
        }
        //END Cancel functionality.

        //Start Save All records functionality.(Tier/ Outlet/ CompItem)
        function SaveOutletTierData() {
            var dataArrayCompItem = [];
            var dataArrayOutlet = [];
            var dataArrayTier = [];
            var chekRepeatedArray = [];
            var OutTierLimits = 0;
            var OldCompOutletID;
            var chkOutletLimit;
            var getDailyLimit;
            var chkTierLimit;
            var OutletID;
            var getTierID;
            var hdnTierID;
            var hdnID;

            if (ValidateTierAndOutlet())
                return;

            for (outletCount = 1; outletCount <= countOutlet; outletCount++) {
                OutletID = $("#ddlOutlet_" + outletCount).val();
                OldCompOutletID = $("#hdnOldCompOutletID_" + outletCount).val();
                chkOutletLimit = $("#chkOutlet").is(':checked');
                for (var tierCount = 1; tierCount <= TierLabelCount; tierCount++) {
                    hdnTierID = $("#hdnTierId_" + tierCount).val();
                    OutTierLimits = $("#txtOutlet_" + outletCount + "_TierLimit_" + tierCount).val()
                    if (OutTierLimits != '' && OutTierLimits != undefined) {
                        OutTierLimits = OutTierLimits.replace('$', '').replace(',', '').replace(',', '');
                        dataArrayOutlet.push({ OldCompOutletID: OldCompOutletID, NewCompOutletID: OutletID, DailyOutTierLimit: OutTierLimits, IsOutletLimit: chkOutletLimit, TierID: hdnTierID });
                    }
                }
            }
            for (CompItemCount = 1; CompItemCount <= countCompItem; CompItemCount++) {
                CompItemID = $("#ddlCompItem_" + CompItemCount).val();
                OldCompItemID = $("#hdnOldCompItemID_" + CompItemCount).val();
                chkCompItemLimit = $("#chkCompItem").is(':checked');
                for (var tierCount = 1; tierCount <= TierLabelCount; tierCount++) {
                    hdnTierID = $("#hdnTierId_" + tierCount).val();
                    OutTierLimits = $("#txtCompItem_" + CompItemCount + "_TierLimit_" + tierCount).val()
                    if (OutTierLimits != '' && OutTierLimits != undefined) {
                        OutTierLimits = OutTierLimits.replace('$', '').replace(',', '').replace(',', '');
                        dataArrayCompItem.push({ OldCompItemID: OldCompItemID, NewCompItemID: CompItemID, DailyCompItemLimit: OutTierLimits, IsCompItemLimit: chkCompItemLimit, TierID: hdnTierID });
                    }
                }
            }
            for (i = 1; i <= countTier; i++) {
                hdnID = $("#hdnId_" + i).val();
                getTierID = $("#ddlTier_" + i).val();
                getDailyLimit = $("#txtlimit_" + i).val();
                if (getDailyLimit != '' && getDailyLimit != undefined)
                    getDailyLimit = getDailyLimit.replace('$', '').replace(',', '').replace(',', '');
                chkTierLimit = $("#chkTier").is(':checked')
                if (getDailyLimit != '' && getDailyLimit != undefined)
                    dataArrayTier.push({ ID: hdnID, TierID: getTierID, DailyLimit: getDailyLimit, IsTierLimit: chkTierLimit });
            }
            InsertValues(dataArrayTier, dataArrayOutlet, dataArrayCompItem);
        }

        function InsertValues(dataArrayTier, dataArrayOutlet, dataArrayCompItem) {
            ShowProgress();
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/SaveTierOutletData",
                data: JSON.stringify({ 'lstCompTierLimit': dataArrayTier, 'lstCompOutletLimit': dataArrayOutlet, 'lstCompItemLimit': dataArrayCompItem }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    HideProgress();
                    SuccessPopup("Success", MsgSuccess, 3);
                },
                error: function (data) {
                    HideProgress();
                }
            });
        }

        function ValidateTierAndOutlet() {
            var flag = false;
            var checkOutletID = "#ddlOutlet_";
            var checkTierID = "#ddlTier_";
            var checkCompId = "#ddlCompItem_"

            flag = CheckRepeatedItems(countOutlet, checkOutletID);
            if (flag == true) {
                SuccessPopup("INFORMATION", MsgUniqueOutlet, 0);
                return true;
            }

            flag = CheckRepeatedItems(countTier, checkTierID);
            if (flag == true) {
                SuccessPopup("INFORMATION", MsgUniqueTier, 0);
                return true;
            }

            flag = CheckRepeatedItems(countCompItem, checkCompId);
            if (flag == true) {
                SuccessPopup("INFORMATION", MsgUniqueCompitem, 0);
                return true;
            }
        }

        function CheckRepeatedItems(RowsCount, ControlId) {
            var matchItems = [];
            for (var i = 1; i <= RowsCount; i++) {
                var getControlID = $(ControlId + i).val();
                if (matchItems.length > 0 && getControlID != undefined)
                    var flag = matchItems.indexOf(getControlID)

                if ((flag == -1 || matchItems.length == 0) && getControlID != undefined)
                    matchItems.push(getControlID);
                else if (getControlID != undefined)
                    return true;
            }
        }

        function formatCurrency(total) {
            var neg = false;
            if (total != 0 && (total == '' || total == null)) {
                return '';
            }
            if (total < 0) {
                neg = true;
                total = Math.abs(total);
            }
            return (neg ? "-$" : '$') + parseFloat(total, 10).toFixed(2).replace(/(\d)(?=(\d{3})+\.)/g, "$1,").toString();
        }
        //END Save All records functionality. 

        //Start Progressbar.
        function ShowProgress() {
            setTimeout(function () {
                var modal = $("#dvLoading");
                $("#attachOverlay").addClass("overlay");
                modal.addClass("modal");
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }

        function HideProgress() {
            $("#dvLoading").removeClass("modal");
            $("#dvLoading").hide();
            $("#attachOverlay").removeClass("overlay");
        }
        // End Progress.

        // Start Success and confirmation Popup.
        function SuccessPopup(MsgLabel, MsgValues, trigger) {
            $("#attachOverlay").addClass("overlay");
            var winH = $(window).height();
            var winW = $(window).width();
            var _defSet = 0;
            $('.ig-dialog-confirmation').css('display', 'block');
            document.getElementById('divConfirmation').innerHTML = '<div class="popup-header bg-color">' + MsgLabel + '</div><div class="popup-content-page"><div class="TextCenter"><br />' + MsgValues + '<br /><br /><button class="btn small" onclick="return SuccessPopupOk(' + trigger + ')">OK</button></div></div>';
            $('#divConfirmation').css('top', (winH + _defSet) / 2 - $('#divConfirmation').height());
            $('#divConfirmation').css('left', winW / 2 - $('#divConfirmation').width() / 2);
        }

        function SuccessPopupOk(trigger) {
            $('.ig-dialog-confirmation').css('display', 'none');
            $("#attachOverlay").removeClass("overlay");
            if (trigger == 3) {
                ShowProgress();
                reloadSave();
            }
            else if (trigger == 4) {
                $("#ddlOutletforItem").prop('selectedIndex', 0);
                $("#ddlOutletforItem").attr('disabled', true);
            }
            return false;
        }

        function ConfirmationPopup(RowID, MsgLabel, MsgValues, trigger) {
            var winH = $(window).height();
            var winW = $(window).width();
            var _defSet = 0;
            $('.ig-dialog-confirmation').css('display', 'block');
            $("#attachOverlay").addClass("overlay");
            document.getElementById('divConfirmation').innerHTML = '<div class="popup-header bg-color">' + MsgLabel + '</div><div class="popup-content-page"><div class="TextCenter"><br />' + MsgValues + '<br /><br /><input type="button" name="Yes" value="yes" class="btn small" onclick="return ConfirmationPopupYes(' + RowID + ',' + trigger + ');"/><button class="btn small" onclick="return ConfirmationPopupNo()">No</button></div></div>';
            //Set the popup window to center
            $('#divConfirmation').css('top', (winH + _defSet) / 2 - $('#divConfirmation').height());
            $('#divConfirmation').css('left', winW / 2 - $('#divConfirmation').width() / 2);
        }

        function ConfirmationPopupYes(RowID, trigger) {
            $("#attachOverlay").addClass("overlay");
            if (trigger == 1) { // 1 for Delete Tier
                var ID = $("#hdnId_" + RowID).val();
                if (ID > 0)
                    deleteTier(ID, RowID);
                else
                    $("#DeleteLimit_" + RowID + "").parent().closest('tr').remove();
            }
            else if (trigger == 2) { // 2 for Delete Outlet
                OldCompOutletID = $("#hdnOldCompOutletID_" + RowID).val();
                if (OldCompOutletID > 0)
                    deleteOutlet(OldCompOutletID, RowID);
                else
                    $("#DeleteOutletLimit_" + RowID + "").parent().closest('tr').remove();
            }
            else if (trigger == 3) { // 3 for Delete Comp Tier
                OldCompItemID = $("#hdnOldCompItemID_" + RowID).val();
                if (OldCompItemID > 0)
                    deleteCompItem(OldCompItemID, RowID);
                else
                    $("#DeleteCompItemLimit_" + RowID + "").parent().closest('tr').remove();
            }
            else if (trigger == 4) { // 4 for Save All Recoreds.
                $('.ig-dialog-confirmation').css('display', 'none');
                SaveOutletTierData();
            }
            else {
            }

            if (trigger != 4) // Do not call when we will save the records.
                SuccessPopup("Success", MsgDeleted);
        }

        function ConfirmationPopupNo() {
            $('.ig-dialog-confirmation').css('display', 'none');
            $("#attachOverlay").removeClass("overlay");
            return false;
        }
        // END Success and confirmation Popup.

        // Start Comp Items
        var countCompItem = 1;
        function lnkAddCompItem() {
            if ($("#ddlOutletforItem").val() == 0)
                return;
            if (IsCompItemCount <= 0 || IsCompItemCount == undefined) {
                SuccessPopup("INFORMATION", "No comp items are available.", null);
                return;
            }
            AddCompItemTiers_New();
            $("#hdnOldCompItemID_" + countCompItem).val("0");
            bindCompItemDDL_new(countCompItem, null);
            countCompItem++;
        }

        function CheckCompItemCount() {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetCompItemListExcluded",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify({ "OutletID": $("#ddlOutletforItem").val() }),
                success: function (data) {
                    $.each(data, function () {
                        IsCompItemCount = data.d.length;
                    });
                }
            });
        }

        function AddCompItemTiers_New() {
            if (IsMaimumCompItemCount()) {
                var rowAdded;
                var rowCount = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
                if (rowCount == '') {
                    rowCount = TierLabelCount;
                }
                rowAdded = "<table><tr><td> <select name='ddlCompItem' id='ddlCompItem_" + countCompItem + "' name='ddlCompItem'></td>" +
                "<input type='hidden' name='hdnOldCompItemID' id='hdnOldCompItemID_" + countCompItem + "' />";
                for (var i = 1; i <= rowCount; i++) {
                    rowAdded += "<td> <input  name='TierCompItemLimit' id='txtCompItem_" + countCompItem + "_TierLimit_" + i + "' type='text' /> </td>";
                }
                rowAdded += "<td><label><a id='DeleteCompItemLimit_" + countCompItem + "' onclick=lnkDelCompItem('" + countCompItem + "'); href='javascript:;'>Delete Limit</a></label></td></tr></table>";
                $('#CompItemControls').append(rowAdded);
            }
        }

        function AddCompItemTiers() {
            var rowAdded;
            var rowCount = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
            if (rowCount == '') {
                rowCount = TierLabelCount;
            }
            rowAdded = "<table><tr><td> <select name='ddlCompItem' class='lockedCompItem' id='ddlCompItem_" + countCompItem + "' name='ddlCompItem'></td>" +
                "<input type='hidden' name='hdnOldCompItemID' id='hdnOldCompItemID_" + countCompItem + "' />";
            for (var i = 1; i <= rowCount; i++) {
                rowAdded += "<td> <input  name='TierCompItemLimit' id='txtCompItem_" + countCompItem + "_TierLimit_" + i + "' type='text' /> </td>";
            }
            rowAdded += "<td><label><a id='DeleteCompItemLimit_" + countCompItem + "' onclick=lnkDelCompItem('" + countCompItem + "'); href='javascript:;'>Delete Limit</a></label></td></tr></table>";
            $('#CompItemControls').append(rowAdded);
        }

        function IsMaimumCompItemCount() {
            var countCompItemValidate = $('select[name=ddlCompItem]').length;
            if (CompItemLenght == countCompItemValidate && countCompItemValidate != 0) {
                SuccessPopup("INFORMATION", MsgInfoCompItemlimit);
                return false;
            }
            else {
                return true;
            }
        }

        function bindCompItemTierLabel() {
            var labeldata = {};
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetTierList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        labeldata = data;
                        BindTierCompItemLabelData(labeldata);
                    });
                },
                error: function () {
                }
            });
        }

        function BindTierCompItemLabelData(labeldata) {
            var CompItemLabelData = labeldata;
            if (CompItemLabelData != null) {
                TierLabelCount = CompItemLabelData.d.length;
                var rowAdded = "<td><label for='tierName'>Comp Item</label></td>";
                for (i = 0; i < CompItemLabelData.d.length; i++) {
                    rowAdded += "<td><label for='tierName'>" + CompItemLabelData.d[i].TierName + "</label> </td>";
                    rowAdded += "<input type='hidden' name='hdnTierId' id='hdnTierId_" + (i + 1) + "' value='" + CompItemLabelData.d[i].TierID + "' />";
                }
                rowAdded += "<td><label><a id='likCompItem' onclick='lnkAddCompItem()' href='javascript:;' class='not-active' disabled='disabled'>Add Limit</a></td>";
                $('#CompItemtable tr').append(rowAdded);
            }
        }

        function lnkDelCompItem(countCompItem) {
            ConfirmationPopup(countCompItem, "CONFIRMATION", MsgConfirmCompitemDelete, 3);
        }

        function deleteCompItem(CompItemID, countCompItem) {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/DeleteCompItemData",
                data: JSON.stringify({ 'CompItemID': CompItemID }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    $("#DeleteCompItemLimit_" + countCompItem + "").parent().closest('tr').remove();
                    CheckCompItemCount();
                },
                error: function (data) {
                }
            });
        }

        function bindCompItemLimit() {
            var CompItemlimit = {};
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetCompItemLimitList",
                data: JSON.stringify({ "OutletID": $("#ddlOutletforItem").val(), "PropertyID": $("#ddlPropertyforItem").val() }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        CompItemlimit = data;
                        BindCompItemLimitData(CompItemlimit);
                        HideProgress();
                    });
                },
                error: function () {
                    HideProgress();
                }
            });
        }

        function BindCompItemLimitData(CompItemlimit) {
            $("#CompItemControls table tbody tr").remove();
            var CompItemLimitData = CompItemlimit;
            var CompItemID = 0;
            var totRowCompItem = 0;
            var rowCompItem;
            var rowTierCompItem;
            var tierRowCount = '<%= HttpContext.Current.Session["sessionLableCount"] %>';
            if (CompItemLimitData != null && CompItemLimitData.d.length > 0) {
                for (rowCompItem = 0; rowCompItem < CompItemLimitData.d.length; rowCompItem++) {
                    if (CompItemID != CompItemLimitData.d[rowCompItem].CompItemID) {
                        CompItemID = CompItemLimitData.d[rowCompItem].CompItemID;
                        AddCompItemTiers();
                        bindCompItemDDL(countCompItem, CompItemID);
                        $("#hdnOldCompItemID_" + countCompItem).val(CompItemID);
                        countCompItem++;
                        totRowCompItem = 1;
                    }
                    for (var checkTier = 1; checkTier <= tierRowCount; checkTier++) {
                        hdnTierId = $("#hdnTierId_" + checkTier).val();
                        if (hdnTierId == CompItemLimitData.d[rowCompItem].TierID) {
                            $("#txtCompItem_" + (countCompItem - 1) + "_TierLimit_" + checkTier).val(formatCurrency(CompItemLimitData.d[rowCompItem].DailyCompItemLimit));
                            break;
                        }
                    }
                    totRowCompItem++;
                }
                if (CompItemLimitData.d[0].Active) {
                    $("#chkCompItem").prop("checked", true);
                    $('#divCompItem').find('input, select, a').attr('disabled', false);
                }
                else {
                    $("#chkCompItem").prop("checked", false);
                    $('#divCompItem').find('input, select, a').attr('disabled', 'disabled');
                }
            }
            else {
                $("#CompItemControls table tbody tr").remove();
            }

            if ($("#ddlPropertyforItem").val() == null || $("#ddlPropertyforItem").val() == 0)
                $("#ddlOutletforItem").attr('disabled', true);
            else
                $("#ddlOutletforItem").removeAttr('disabled');

            CompControlToggle();
        }

        function bindCompItemDDL(countCompItem, CompItemID) {
            var selectlistid = "#" + "ddlCompItem_" + countCompItem;
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetCompItemList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        var options = '';
                        CompItemLenght = data.d.length;
                        for (var i = 0; i < data.d.length; i++) {
                            if (CompItemID == data.d[i].CompItemID)
                                options += '<option  value="' + data.d[i].CompItemID + '" selected>' + data.d[i].CompItemName + '</option>';
                            else
                                options += '<option value="' + data.d[i].CompItemID + '">' + data.d[i].CompItemName + '</option>';
                        }
                        $(selectlistid).html(options);
                        $(selectlistid).attr('disabled', 'disabled');
                    });
                }
            });
        }

        function bindCompItemDDL_new(countCompItem, CompItemID) {
            var selectlistid = "#" + "ddlCompItem_" + countCompItem;
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetCompItemListExcluded",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: JSON.stringify({ "OutletID": $("#ddlOutletforItem").val() }),
                success: function (data) {
                    $.each(data, function () {
                        var options = '';
                        CompItemLenght = data.d[0].TotalCompItemCount;
                        for (var i = 0; i < data.d.length; i++) {
                            if (CompItemID == data.d[i].CompItemID)
                                options += '<option value="' + data.d[i].CompItemID + '" selected>' + data.d[i].CompItemName + '</option>';
                            else
                                options += '<option value="' + data.d[i].CompItemID + '">' + data.d[i].CompItemName + '</option>';
                        }
                        $(selectlistid).html(options);
                    });
                }
            });
        }

        function bindGetPropertyLimitComp() {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetPropertyLimitComp",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        var options = '<option value="' + 0 + '" selected>' + "All" + '</option>';
                        for (var i = 0; i < data.d.length; i++) {
                            options += '<option value="' + data.d[i].TypeID + '">' + data.d[i].TypeName + '</option>';
                        }
                        $("#ddlPropertyforOutlet").html(options);
                        $("#ddlPropertyforItem").html(options);
                    });
                }
            });
        }

        function bindOutletbyProperty() {
            $.ajax({
                type: "POST",
                url: "LimitCompsByTierOutlet.aspx/GetOutletListforProperty",
                data: JSON.stringify({ "PropertyID": $("#ddlPropertyforItem").val() || null }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        if (data.d.length == 0) {
                            $("#CompItemControls table tbody tr").remove();
                            SuccessPopup("INFORMATION", "No outlets are available.", 4);
                            return;
                        }
                        var options = '';
                        if (data.d.length > 0)
                            for (var i = 0; i < data.d.length; i++) {
                                options += '<option value="' + data.d[i].OutletID + '">' + data.d[i].OutletName + '</option>';
                            }

                        var allOptions = '<option value="' + 0 + '" >' + "All" + '</option>';
                        allOptions += options;
                        $("#ddlOutletforItem").html(allOptions);
                        $("#CompItemControls table tbody tr").remove();
                        bindCompItemLimit();
                    });
                }
            });
        }
        // END Comp Items 

    </script>
    <div id="divLimitContainer">
        <div class="SubHeader RevColor H26" style="height: 20px;">
            <span class="GoLeft">Limit Comps by Tier and Outlet</span>
        </div>
        <div id="divPgaeContent" style="margin: 5px;">
            <br />
            <br />
            <span><b>Please Note that the following optional daily comp limits will restrict comp
                issuance by the most restrictive limit.</b></span>
            <br />
            <br />
            <span><i>For example: If both Tier and Outlet limits are used, and a player has a daily
                limit by Tier of $100.00 and a daily limit of $50.00 for an Outlet, the maximum
                comp value issuable against that Outlet is $50.00.</i></span>
            <br />
            <br />
            <h4>
                <div class="squaredchk">
                    <input type="checkbox" name="chkTier" checked="checked" id="chkTier" />
                    &nbsp;&nbsp;(Optional) Limit Daily Comp Redemption by Tier
                    <label style="left: 0;" for="chkTier">
                    </label>
                </div>
            </h4>
            <br />
            <br />
            <span><i>Check this checkbox to define the maximum amount of comp dollars per day that
                may be redeemed against a player’s comp balance by Tier. The day is defined by the
                Oasis Loyalty definition of a gaming day by property. For example, if the gaming day at Property
                1 begins at 4:00 AM, the limit by Tier is defined by the gaming day for the property
                associated with the comp item to be redeemed. If a Tier Limit is not defined for
                a Tier, that Tier is not limited by this limit type.</i></span>
            <br />
            <br />
            <div id="divTier" class="tierTable">
                <table>
                    <tr>
                        <td>
                            <asp:Label Text="Tier" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label Text="Limit" runat="server"></asp:Label>
                        </td>
                        <td>
                            <a id="Add Limit" href="#" onclick="lnkAddTier()">Add Limit</a>
                        </td>
                    </tr>
                </table>
                <br />
                <div id="TierControls">
                    <%-- Bind the dynamic tier controls. --%>
                </div>
            </div>
            <br />
            <div>
                <h4>
                    <div class="squaredchk">
                        <input type="checkbox" name="chkOutlet" checked="checked" id="chkOutlet" />&nbsp;&nbsp;(Optional)
                        Limit Daily Comp Redemption by Outlet
                        <label style="left: 0;" for="chkOutlet">
                        </label>
                    </div>
                </h4>
                <br />
                <br />
                <span><i>Check this checkbox to define the maximum amount of comp dollars per day that
                    may be redeemed against a player’s comp balance by Outlet and Tier. The day is defined
                    by the Oasis Loyalty definition of a gaming day by property. For example, if the gaming day
                    at Property 1 begins at 4:00 AM, the limit by Tier is defined by the gaming day
                    for the property associated with the comp item to be redeemed. If an Outlet Limit
                    is not defined for a Outlet, that Outlet is not limited by this limit type.</i></span>
                <br />
                <br />
                <div id="divOutlet" style="overflow-x: auto">
                    <table>
                        <tr>
                            <td>
                                <span class="filterspan">Property</span>
                            </td>
                            <td>
                                <select name='ddlPropertyforOutlet' class="filterddl" id='ddlPropertyforOutlet' onchange="reloadOutlet();" />
                            </td>
                    </table>
                    <br />
                    <br />
                    <table id="Outlettable">
                        <tr>
                            <%-- Bind the dynamic tier labels --%>
                        </tr>
                    </table>
                    <br />
                    <div id="OutletControls">
                        <%-- Bind the dynamic tier controls. --%>
                    </div>
                    <br />
                </div>
            </div>
            <br />
            <br />
            <div>
                <h4>
                    <div class="squaredchk">
                        <input type="checkbox" name="chkCompItem" checked="checked" id="chkCompItem" />&nbsp;&nbsp;(Optional)
                        Limit Daily Comp Redemption by Outlet Comp Item by Tier
                        <label style="left: 0;" for="chkCompItem">
                        </label>
                    </div>
                </h4>
                <br />
                <br />
                <span><i>Check this checkbox to define the maximum amount of comp dollars per day that
                    may be redeemed against one or more specific outlet comp items. The day is defined
                    by the Oasis Loyalty definition of a gaming day by property. For example, If the gaming day
                    at property 1 begins at 4:00 AM, the limit by outlet comp item is defined by the
                    gaming day for the property associated with the comp item to be redeemed. Outlet
                    comp items not defined here are not affected by outlet comp item limits.</i></span>
                <br />
                <br />
                <div id="divCompItem" style="overflow-x: auto">
                    <table>
                        <tr>
                            <td>
                                <span class="filterspan">Property</span>
                            </td>
                            <td>
                                <select name='ddlPropertyforItem' class="filterddl" id='ddlPropertyforItem' onchange="bindOutletbyProperty();" />
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td>
                                <span class="filterspan">Outlet</span>
                            </td>
                            <td>
                                <select name='ddlOutletforItem' class="filterddl" id='ddlOutletforItem' onchange="reloadCompItem();" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <br />
                    <div id="divCompItemControls">
                        <table id="CompItemtable">
                            <tr>
                                <%-- Bind the dynamic tier labels. --%>
                            </tr>
                        </table>
                        <br />
                        <div id="CompItemControls">
                            <%-- Bind the dynamic tier controls. --%>
                        </div>
                    </div>
                    <br />
                </div>
            </div>
            <div class="ig-dialog displayNone ig_dialog2" style="width: 350px; height: 165px!important;
                margin-top: -80px; background: #fff;" id="dvDilog">
                <div id="dvHeader" class="bg-color">
                    Limit Comps by Tier and Outlet
                </div>
                <div style="text-align: center;" align="left">
                    <div class="grid" style="width: 100%; margin-top: 50px;">
                        <asp:Label ID="lblSucessNotification" runat="server" Style="text-align: center;"
                            Font-Bold="True" Font-Size="Small" ClientIDMode="Static"></asp:Label>
                        <div align="center" style="margin-top: 20px;">
                            <asp:Button runat="server" ID="btnClose" CssClass="btn small okbtn" Text="OK" OnClientClick="return Close();" />
                        </div>
                    </div>
                </div>
            </div>
            <div id="divConfirmation" class="window ig-dialog-confirmation" style="width: 350px;
                height: 120px;">
            </div>
            <br />
            <br />
            <input type="button" id="btnSave" value="Save" onclick="return ConfirmationPopup(null, 'CONFIRMATION', 'Are you sure you want to save these changes?', 4)"
                class="GoRight btn small" />
            <input type="button" id="btnCancel" value="Cancel" onclick="return Cancel()" class="GoRight btn small" />
            <div id="dvLoading" class="loading" align="center">
                <img src="Images/ajax-loader-black.gif" alt="" />
            </div>
            <div id="attachOverlay">
            </div>
        </div>
        <br />
        <br />
        <br />
    </div>
</asp:Content>
