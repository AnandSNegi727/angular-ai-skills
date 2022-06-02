<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="PlayerEnrollmentConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerEnrollmentConfiguration" %>

<%@ Register Src="~/Player Enrollment Configuration/ucIdentification.ascx" TagName="ucIdentification"
    TagPrefix="uc1" %>
<%@ Register Src="~/Player Enrollment Configuration/ucEnrollmentType.ascx" TagName="ucEnrollmentType"
    TagPrefix="uc1" %>
<%@ Register Src="~/Player Enrollment Configuration/ucDuplicate.ascx" TagName="ucDuplicate"
    TagPrefix="uc1" %>
<%@ Register Src="~/Player Enrollment Configuration/ucOther.ascx" TagName="ucOther"
    TagPrefix="uc1" %>
<%@ Register Src="~/Player Enrollment Configuration/ucEnrollmentDefaults.ascx" TagName="ucEnrollmentDefaults"
    TagPrefix="uc1" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
    
    <script type="text/javascript">

        var MsgUniqueProperty = "Please select unique property from property dropdown.";

        $(document).ready(function () {
            $("#ctl00_ContentPlaceHolder1_ucOther_btnSave").click(function (e) {
                return SaveException(e);
            });
        });

        function pageLoad() {
            bindExceptionsList();
        }

        var countException = 1;
        function lnkAddException() {
            AddException();
            $("#hdnId_" + countException).val("0");
            bindProperty(countException, null);
            countException++;
        }

        function bindProperty(countException, propertyId) {
            var selectlistid = "#" + "ddlProperty_" + countException;
            $.ajax({
                type: "POST",
                url: "PlayerEnrollmentConfiguration.aspx/GetExceptionProperty",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (datan) {
                    $.each(datan, function () {
                        var options = '';
                        for (var i = 0; i < datan.d.length; i++) {
                            if (propertyId == datan.d[i].PropertyID)
                                options += '<option value="' + datan.d[i].PropertyID + '" selected>' + datan.d[i].PropertyName + '</option>';
                            else
                                options += '<option value="' + datan.d[i].PropertyID + '" >' + datan.d[i].PropertyName + '</option>';

                        }
                        $(selectlistid).html(options);
                        $(selectlistid).attr('disabled', false);
                    });
                }
            });
        }

        function AddException() {
            var rowAdded = "<div class='row form-group'><div class='col-3 col-md-3'>Exceptions <select name='ddlProperty'  class='form-control form-control-sm searchable'  id='ddlProperty_" + countException + "'></select></div>" +
                "<div class='col0 col-md0'><input type='hidden' name='hdnId' id='hdnId_" + countException + "' /></div>" +
                "<div class='col-4 col-md-4'><span>Age</span><input name='Limit' id='txtAge_" + countException + "' type='text' class='form-control form-control-sm'/> </div>" +
                "<div class='col-4 col-md-4 mt-3'> <input value='Delete' type='button'  class='btn btn-sm btn-danger' onClick='lnkDeleteException(" + countException + ")' id='DeleteLimit_" + countException + "'/></div>" +
                "</div>";
            $('#ExceptionControls').append(rowAdded);
        }

        function lnkDeleteException(RowID) {
            $("#DeleteLimit_" + RowID + "").parent().closest('div').remove();
        }

        function SaveException(e) {
            var dataArrayExceptionItem = [];
            var PropertyID;
            var age;
            if (ValidateException()) {
                e.stopPropagation();
                var labelelement = document.getElementById("ctl00_ContentPlaceHolder1_ucOther_lblErrorException");
                labelelement.innerText = "Please Select unique Property";
                labelelement.style.display = 'block';
                // document.getElementById("ctl00_ContentPlaceHolder1_ucOther_lblErrorException").style.display = 'inherit';
                return false;

            } else {

                for (var exceptionCount = 1; exceptionCount < countException; exceptionCount++) {
                    propertyID = $("#ddlProperty_" + exceptionCount).val();
                    age = $("#txtAge_" + exceptionCount).val();
                    if (age == '' || age == '0') {
                        e.stopPropagation();
                        var labelelement = document.getElementById("ctl00_ContentPlaceHolder1_ucOther_lblErrorException");
                        labelelement.innerText = "Please Select a valid age for exception property";
                        labelelement.style.display = 'block';
                        // document.getElementById("ctl00_ContentPlaceHolder1_ucOther_lblErrorException").style.display = 'inherit';
                        return false;
                    }
                    if (propertyID != undefined && age != undefined) {
                        dataArrayExceptionItem.push({ PropertyID: propertyID, Age: age });
                    }
                }

                $.ajax({
                    type: "POST",
                    url: "PlayerEnrollmentConfiguration.aspx/InsertException",
                    data: JSON.stringify({ 'lstEnrollmentException': dataArrayExceptionItem }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                    },
                    error: function (data) {
                    }
                });
                return true;
            }
        }

        function ValidateException() {
            var flag = false;
            var checkExceptionID = "#ddlProperty_";

            flag = CheckRepeatedItems(countException, checkExceptionID);
            if (flag == true) {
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

        function bindExceptionsList() {
            var ExceptionsList = {};
            $.ajax({
                type: "POST",
                url: "PlayerEnrollmentConfiguration.aspx/GetExceptionList",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    $.each(data, function () {
                        ExceptionsList = data;
                        BindExceptions(ExceptionsList);
                    });
                },
                error: function () {
                }
            });
        }

        function BindExceptions(ExceptionsList) {
            var ExceptionsListData = ExceptionsList;
            if (ExceptionsList != null) {
                for (i = 0; i < ExceptionsList.d.length; i++) {
                    AddException();
                    bindProperty(countException, ExceptionsList.d[i].PropertyID);
                    $("#txtAge_" + countException).val(ExceptionsList.d[i].Age);
                    countException++;
                }
            }
        }
    </script>

</asp:Content>
<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="row form-group">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-header">
                                <ul class="card-title nav nav-pills">
                                    <li class="nav-item">
                                        <asp:LinkButton ID="btnEnrollmentType" runat="server" CssClass="nav-link" Text="Enrollment Type" OnClick="imgBtn_OnClick" />
                                    </li>
                                    <li class="nav-item">
                                        <asp:LinkButton ID="btnIdentification" runat="server" CssClass="nav-link" Text="Identification" OnClick="imgBtn_OnClick" />
                                    </li>
                                    <li class="nav-item">
                                        <asp:LinkButton ID="btnDuplicate" runat="server" CssClass="nav-link" Text="Duplicate" OnClick="imgBtn_OnClick" />
                                    </li>
                                    <li class="nav-item">
                                        <asp:LinkButton ID="btnOther" runat="server" CssClass="nav-link" Text="Other" OnClick="imgBtn_OnClick" />
                                    </li>
                                    <li class="nav-item">
                                        <asp:LinkButton ID="btnEnrollmentDefaults" runat="server" CssClass="nav-link" Text="Enrollment Defaults" OnClick="imgBtn_OnClick" />
                                    </li>
                                </ul>
                            </div>

                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div id="divIdentificationControl" runat="server" visible="false">
                                            <uc1:ucIdentification ID="ucIdentification" runat="server" />
                                        </div>
                                        <div id="divEnrollmentTypeControl" runat="server" visible="false">
                                            <uc1:ucEnrollmentType ID="ucEnrollmentType" runat="server" />
                                        </div>
                                        <div id="divDuplicate" runat="server" visible="false">
                                            <uc1:ucDuplicate ID="ucDuplicate" runat="server" />
                                        </div>
                                        <div id="divOther" runat="server" visible="false">
                                            <uc1:ucOther ID="ucOther" runat="server" />
                                        </div>
                                        <div id="divEnrollmentDefaults" runat="server" visible="false">
                                            <uc1:ucEnrollmentDefaults ID="ucEnrollmentDefaults" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
