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
</script>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card card-outline">
            <div class="row form-group">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body" style="min-height: 500px;">

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <asp:CheckBox runat="server" ID="chkEnableContactPreference" Text="Enable contact preferences (Opt-In, Preference, Global Preference)" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <asp:CheckBox runat="server" ID="chkDefaultOptIn" Text="Default Opt In" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <asp:CheckBox runat="server" ID="chkEnablePrintCard" Text="Enable Print Card" />
                                </div>
                            </div>

                            <div class="row form-group ml-3">
                                <div class="col-6 col-md-6">
                                    <asp:RadioButton ID="rblPrintOption1" runat="server" GroupName="EnablePrint" Text="Option 1: Prompt for Default # of cards to print when Enroll & Print button selected" />
                                </div>
                                <div class="col-4 col-md-4">
                                    <asp:TextBox ID="txtPrintOption1" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="1"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group ml-3">
                                <div class="col-10 col-md-10">
                                    <asp:RadioButton ID="rblPrintOption2" runat="server" GroupName="EnablePrint" Text="Option 2: Prompt for user defined # of cards to print when Enroll & Print button selected" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <asp:CheckBox runat="server" ID="chkDuplicateChecking" Text="Enable Duplicate Checking" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    <asp:CheckBox runat="server" ID="chkPOBox" Text="Disable PO Box for" />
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
                                    <asp:CheckBox runat="server" ID="chkTemporaryAddress" Text="Enable temporary address" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    <asp:Label ID="lblMinimumAge" runat="server" Text="Minimum Enrollment Age" />
                                </div>
                                <div class="col-4 col-md-4">
                                    <asp:TextBox runat="server" ID="txtminimumAge" CssClass="form-control form-control-sm numeric"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4">
                                    <asp:Label ID="lblRequiredMSG" runat="server" ForeColor="Red" Visible="false" Text="Required"></asp:Label>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <input type="button" class="btn btn-sm btn-primary" onclick="lnkAddException();" value="+ Add Exception" />
                                </div>
                            </div>

                            <div id="ExceptionControls">
                            </div>

                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <asp:Label ID="lblErrorException" runat="server"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="card-footer text-right">
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hdnstatus" runat="server" />
    <asp:HiddenField ID="hdnExceptionCount" runat="server" />
    <asp:HiddenField ID="hdnEnrollmentOtherCriteriaID" runat="server" />
</div>
