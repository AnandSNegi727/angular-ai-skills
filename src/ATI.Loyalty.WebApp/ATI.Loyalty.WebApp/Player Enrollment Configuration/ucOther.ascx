<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucOther.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment_Configuration.ucOther" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

<script type="text/javascript">
    $(document).ready(function () {
        isNumber();
    });
    function isNumber() {
        $('.numeric').keydown(function (event) {
            // Allow special chars + arrows 

            if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                || event.keyCode == 27 || event.keyCode == 13
                || (event.keyCode == 65 && event.ctrlKey === true)
                || (event.keyCode >= 35 && event.keyCode <= 39)) {
                return;
            }
            else {
                // If it's not a number stop the keypress
                if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                    event.preventDefault();
                }

            }
        });
        $(".numeric").bind("paste", function (e) {
            return false;
        });
        $(".numeric").bind("drop", function (e) {
            return false;
        });
    }

    function chkNoLimitChange() {
        var checkBox = document.getElementById("<%= chkNoLimit.ClientID %>");
        if (checkBox.checked) {
            document.getElementById("<%= txtMaxCards.ClientID %>").value = "";
            document.getElementById("<%= txtMaxCards.ClientID %>").disabled = true;
        }
        else {
            document.getElementById("<%= txtMaxCards.ClientID %>").disabled = false;
        }
        validateCardCount();
    }


    function validateCardCount() {

        var maxCardText = document.getElementById("<%= txtMaxCards.ClientID %>");
        if (maxCardText != null) {            
            var maxCardValue = document.getElementById("<%= txtMaxCards.ClientID %>").value;
            var printCardValue = document.getElementById("<%= txtPrintOption1.ClientID %>").value;
            var lblError = document.getElementById("<%= lblErrorException.ClientID %>")
            var checkBox = document.getElementById("<%= chkNoLimit.ClientID %>");
            var rbtnPrintOption1 = document.getElementById("<%= rblPrintOption1.ClientID %>");
            if (maxCardValue == "" && !checkBox.checked) {
                lblError.innerHTML = "<%= Localize("MaxActiveCardValidation") %>";
                lblError.style.color = "red";
                document.getElementById("<%= btnSave.ClientID %>").disabled = true;
            }
            else if (maxCardValue == "0" && !checkBox.checked) {
                lblError.innerHTML = "<%= Localize("MaxCardZeroValidation") %>";
                lblError.style.color = "red";
                document.getElementById("<%= btnSave.ClientID %>").disabled = true;
            }
            else if (maxCardValue != "" && printCardValue != "" && rbtnPrintOption1.checked && parseInt(maxCardValue) < parseInt(printCardValue)) {
                lblError.innerHTML = "<%= Localize("MaxAndDefaultCardValidation") %>";
                lblError.style.color = "red";
                document.getElementById("<%= btnSave.ClientID %>").disabled = true;
            }
            else {
                lblError.innerHTML = "";
                document.getElementById("<%= btnSave.ClientID %>").disabled = false;
            }
        }
    }

    function validatePrintOption() {
        var rbtnPrintOption1 = document.getElementById("<%= rblPrintOption1.ClientID %>");
        var rbtnPrintOption2 = document.getElementById("<%= rblPrintOption2.ClientID %>");

        if (rbtnPrintOption2.checked) {
            document.getElementById("<%= txtPrintOption1.ClientID %>").value = "";
            document.getElementById("<%= txtPrintOption1.ClientID %>").disabled = true;
        }
        else if (!rbtnPrintOption2.checked && rbtnPrintOption1.checked) {
            document.getElementById("<%= txtPrintOption1.ClientID %>").disabled = false;
        }
    }
</script>

<div class="card">
    <div class="card-body" style="min-height: 500px;">

        <div class="row form-group">
            <div class="col-12 col-md-12">
                <asp:CheckBox runat="server" ID="chkEnableContactPreference" Text="<%$Resources:EnableContactPreference%>" />
            </div>
        </div>

        <div class="row form-group">
            <div class="col-12 col-md-12">
                <asp:CheckBox runat="server" ID="chkDefaultOptIn" Text="<%$Resources:DefaultOptIn%>" />
            </div>
        </div>

        <div class="row form-group">
            <div class="col-12 col-md-12">
                <asp:Label  runat="server" CssClass="font-weight-bold" Text="<%$Resources:PrintCard%>" ></asp:Label>                    
            </div>
        </div>

        <div class="row form-group ml-3">
            <div class="col-6 col-md-6">
                <asp:Label  runat="server" ID="lblMaxActiveCards" Text="<%$Resources:MaximumActiveCards%>" ></asp:Label>                                    
            </div>
            <div class="col-4 col-md-4">
                <asp:TextBox ID="txtMaxCards" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="9" onblur="return validateCardCount();"></asp:TextBox>
            </div>
            <div class="col-2 col-md-2">
                <asp:CheckBox ID="chkNoLimit" runat="server" Text="<%$Resources:NoLimit%>" onclick="return chkNoLimitChange();" />
            </div>
        </div>

        <div class="row form-group ml-3">
            <div class="col-6 col-md-6">
                <asp:RadioButton ID="rblPrintOption1" runat="server" GroupName="EnablePrint" Text="<%$Resources:PrintCardOption1%>" onchange="return validatePrintOption();" />
            </div>
            <div class="col-4 col-md-4">
                <asp:TextBox ID="txtPrintOption1" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="9" onblur="return validateCardCount();"></asp:TextBox>
            </div>
        </div>

        <div class="row form-group ml-3">
            <div class="col-10 col-md-10">
                <asp:RadioButton ID="rblPrintOption2" runat="server" GroupName="EnablePrint" Text="<%$Resources:PrintCardOption2%>" onchange="return validatePrintOption();" />
            </div>
        </div>

        <div class="row form-group">
            <div class="col-12 col-md-12">
                <asp:CheckBox runat="server" ID="chkDuplicateChecking" Text="<%$Resources:EnableDuplicateChecking%>" />
            </div>
        </div>

        <div class="row form-group">
            <div class="col-4 col-md-4">
                <asp:CheckBox runat="server" ID="chkPOBox" Text="<%$Resources:DisablePOBox%>" />
            </div>
            <div class="col-4 col-md-4">
                <ig:WebDropDown CssClass="form-control" ID="ddlPOBoxProperty" runat="server" ClientIDMode="Static"
                    Style="vertical-align: middle; display: inline-block;" EnablePaging="false"
                    ValueField="AddressTypeMasterID" TextField="AddressTypeMaster" class="form-control form-control-sm"
                    DropDownContainerWidth="176px" DropDownContainerHeight="90px" EnableAutoCompleteFirstMatch="false"
                    EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                    EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true">
                </ig:WebDropDown>
            </div>
            <div class="col-4 col-md-4">
                <asp:Label ID="lblPOBOXError" runat="server" ForeColor="Red" Visible="false" Text="Required"></asp:Label>
            </div>
        </div>

        <div class="row form-group">
            <div class="col-12 col-md-12">
                <asp:CheckBox runat="server" ID="chkTemporaryAddress" Text="<%$Resources:EnableTemporaryAddress%>" />
            </div>
        </div>

        <div class="row form-group">
            <div class="col-4 col-md-4">
                <asp:Label ID="lblMinimumAge" runat="server" Text="<%$Resources:MinimumEnrollmentAge%>" />
            </div>
            <div class="col-4 col-md-4">
                <asp:TextBox runat="server" ID="txtminimumAge" CssClass="form-control form-control-sm numeric"></asp:TextBox>
            </div>
            <div class="col-4 col-md-4">
                <asp:Label ID="lblRequiredMSG" runat="server" ForeColor="Red" Visible="false" Text="<%$Resources:Required%>"></asp:Label>
            </div>
        </div>

        <div class="row form-group">
            <div class="col-12 col-md-12">
                <input type="button" class="btn btn-sm btn-primary" onclick="lnkAddException();" value="<%= Localize("AddException") %>" />
            </div>
        </div>

        <div id="ExceptionControls">
        </div>

        <div class="row">
            <div class="form-group col-12 col-md-12 text-center">
                <asp:Label ID="lblErrorException" runat="server" ForeColor="Red"></asp:Label>
            </div>
        </div>

    </div>

    <div class="card-footer text-right">
        <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
        <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
    </div>

    <asp:HiddenField ID="hdnstatus" runat="server" />
    <asp:HiddenField ID="hdnExceptionCount" runat="server" />
    <asp:HiddenField ID="hdnEnrollmentOtherCriteriaID" runat="server" />
</div>