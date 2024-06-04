<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddOperator.aspx.cs" Inherits="ATI.Loyalty.WebApp.AddOperator" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Loyalty Web</title>

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>


    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>
    <script type="text/javascript">

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        $(document).on("submit", function () {
            $.each(Page_Validators, function (i, v) {
                var strControlToValidateID = v.controltovalidate;
                var $controlToValidate = $("#" + strControlToValidateID);
                var arrInvalidControls = new Array(); //collection of all invalid field ids for later
                if (!v.isvalid) {
                    $controlToValidate.css("border-color", "#D00"); //manually set border-color per OP's question
                    $(".error").eq(0).focus(); /*set focus to top-most invalid field on error, or you can use the v.focusOnError property to check if validator has this set (string "t" if true), but I don't want to have to set this every time*/
                    arrInvalidControls.push(strControlToValidateID);  //collect all invalid field ids for later                    
                } else {
                    $controlToValidate.removeClass("error");
                    $controlToValidate.css("border-color", "");
                }
            });
        });

        $(document).ready(
            function () {
                isNumber();
                chkAddressChange();

                isAlphabet();

            });
        function RefreshGrid() {
            parent.idRefreshOperator.click();
        }


        function isAlphabet() {
            $('.Alphabet').keydown(function (event) {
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
                        // event.preventDefault();
                    }
                    else {
                        event.preventDefault();
                    }

                }
            });
            $(".Alphabet").bind("paste", function (e) {
                return false;
            });
            $(".Alphabet").bind("drop", function (e) {
                return false;
            });
        }

        function isNumberKey(evt) {

            var regex = new RegExp("^[a-zA-Z0-9]+$");
            var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
            if (!regex.test(str)) {
                return false;
            }
        }

        function chkAddressChange() {

            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById("txtInvoiceAddress").value = document.getElementById("txtMainAddress1").value;
                document.getElementById("txtInvoiceAddress2").value = document.getElementById("txtMainAddress2").value;
                document.getElementById("txtInvoiceCity").value = document.getElementById("txtMainCity").value;
                document.getElementById("txtInvoiceState").value = document.getElementById("txtMainState").value;
                document.getElementById("txtInvoiceZip").value = document.getElementById("txtMainZip").value;
                document.getElementById("ddlInvoiceCountry").selectedIndex = document.getElementById("ddlMainCountry").selectedIndex;

                var ddlInvoiceCountry = document.getElementById("ddlInvoiceCountry");

                if (ddlInvoiceCountry.options[ddlInvoiceCountry.selectedIndex].text == "United States") {
                    ValidatorEnable(document.getElementById("RequiredFieldValidator6"), true);
                    document.getElementById("RequiredFieldValidator6").style.display = "none";
                }
                else {
                    ValidatorEnable(document.getElementById("RequiredFieldValidator6"), false);
                    document.getElementById("RequiredFieldValidator6").style.display = "none";
                }


                EnableDisableInvoiceAddress(checkBox);

            }
        }


        function EnableDisableInvoiceAddress(chkAddress) {

            //chkAddressChange();
            var txtInvoiceAddress = document.getElementById("txtInvoiceAddress");
            var txtInvoiceAddress2 = document.getElementById("txtInvoiceAddress2");
            var txtInvoiceCity = document.getElementById("txtInvoiceCity");
            var txtInvoiceState = document.getElementById("txtInvoiceState");
            var txtInvoiceZip = document.getElementById("txtInvoiceZip");
            var ddlInvoiceCountry = document.getElementById("ddlInvoiceCountry");
            txtInvoiceAddress.disabled = chkAddress.checked;
            txtInvoiceAddress2.disabled = chkAddress.checked;
            txtInvoiceCity.disabled = chkAddress.checked;
            txtInvoiceState.disabled = chkAddress.checked;
            txtInvoiceZip.disabled = chkAddress.checked;
            ddlInvoiceCountry.disabled = chkAddress.checked;
        }




        function SameAddress1AsMain() {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById("txtInvoiceAddress").value = document.getElementById("txtMainAddress1").value;
            }
        }

        function SameAddress2AsMain() {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById("txtInvoiceAddress2").value = document.getElementById("txtMainAddress2").value;
            }
        }

        function SameCityAsMain() {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById('txtInvoiceCity').value = document.getElementById('txtMainCity').value;
            }
        }

        function SameStateAsMain() {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById('txtInvoiceState').value = document.getElementById('txtMainState').value;
            }
        }

        function SameZipAsMain() {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById('txtInvoiceZip').value = document.getElementById('txtMainZip').value;
            }
        }

        function SameCountryAsMain() {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById("ddlInvoiceCountry").selectedIndex = document.getElementById("ddlMainCountry").selectedIndex;
            }
        }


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

        function IsDecimal(txt, event) {
            var charCode = (event.which) ? event.which : event.keyCode

            if (charCode == '8') {
                return true;
            }
            if (charCode == 46) {
                if (txt.value.indexOf(".") < 0)
                    return true;
                else
                    return false;
            }

            if (txt.value.indexOf(".") > 0) {
                var txtlen = txt.value.length;
                var dotpos = txt.value.indexOf(".");
                if ((txtlen - dotpos) > 2)
                    return false;
            }

            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;


        }
        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }
    </script>
    <style type="text/css">
        .numeric {
        }

        .someinput::-ms-clear {
            width: 0;
            height: 0;
        }

        .Alphabet {
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
                <center>
                    <table style="height: 53px; width: 36px;">
                        <tr>
                            <td>
                                <img src="Images/ajax-loader-black.gif" />
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
            <div id="dvContent" class="modal-body pt-1 scroll-y" style="height: 400px;">

                <asp:UpdatePanel ID="UpdERTest" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
                    <ContentTemplate>

                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblOperatorName" Text="Operator Name" runat="server"></asp:Label>
                                <asp:TextBox ID="txtOperatorName" CssClass="form-control form-control-sm" runat="server" CausesValidation="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ControlToValidate="txtOperatorName" Display="Dynamic"
                                    ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col col-md mt-3">
                                <div class="form-check">
                                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                </div>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblProperty" Text="Property" runat="server"></asp:Label>
                                <ig:WebDropDown CssClass="form-control form-control-sm" ID="wddProperty" Enabled="true" runat="server" ClientIDMode="Static"
                                    EnablePaging="false" ValueField="ID" TextField="Name" class="form-control"
                                    DropDownContainerWidth="132px" DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false"
                                    EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                    EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true"
                                    EnableCustomValues="false" EnableCustomValueSelection="false" EmptyFilterBehavior="EmptyItemsList">
                                    <ClientEvents Initialize="initDropDown" />
                                </ig:WebDropDown>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblTax" Text="Tax" runat="server"></asp:Label>
                                <asp:TextBox ID="txtTax" onkeypress="return IsDecimal(this,event);" CssClass="form-control form-control-sm"
                                    runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblVendor" Text="Vendor #" runat="server"></asp:Label>
                                <asp:TextBox ID="txtVendor" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lbpelTy" Text="Type" runat="server"></asp:Label>
                                <asp:DropDownList ID="ddlType" CssClass="form-control form-control-sm" ToolTip="Type" runat="server">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ControlToValidate="ddlType"
                                    Display="Dynamic" ErrorMessage="*" InitialValue="-1" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">

                                <div class="form-group">
                                    <asp:Label ID="lblMainAddress" Text="Main Address" runat="server"></asp:Label>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblMainAddress1" Text="Address 1" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtMainAddress1" runat="server" onkeyup="SameAddress1AsMain();"
                                        oninput="SameAddress1AsMain();" onchange="SameAddress1AsMain();" CssClass="form-control form-control-sm"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtMainAddress1"
                                        Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtMainAddressID" runat="server" Visible="false"></asp:TextBox>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="lblMainAddress2" Text="Address 2" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtMainAddress2" CssClass="form-control form-control-sm" onkeyup="SameAddress2AsMain();" onchange="SameAddress2AsMain();"
                                        oninput="SameAddress2AsMain();" runat="server"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblMainCity" Text="City" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtMainCity" CssClass="Alphabet form-control form-control-sm" onkeyup="SameCityAsMain();" oninput="SameCityAsMain();"
                                        onchange="SameCityAsMain();" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtMainCity"
                                        Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblMainState" Text="State" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtMainState" CssClass="Alphabet form-control form-control-sm" onkeyup="SameStateAsMain();"
                                        onkeyPress="isAlphabet();" onchange="SameStateAsMain();" oninput="SameStateAsMain();"
                                        runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtMainState"
                                        Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server" Enabled="false"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblMainZip" Text="Zip Code" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtMainZip" CssClass="form-control form-control-sm" onkeyup="SameZipAsMain();" oninput="SameZipAsMain();"
                                        onchange="SameZipAsMain();" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtMainZip"
                                        Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="lblMainCountry" Text="Country" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlMainCountry" onchange="SameCountryAsMain();" CssClass="form-control form-control-sm"
                                        ToolTip="Country" runat="server" CausesValidation="false" AutoPostBack="true"
                                        OnSelectedIndexChanged="ddlMainCountry_SelectionChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" ValidateEmptyText="true"
                                        ControlToValidate="ddlMainCountry" Display="Dynamic" ErrorMessage="*" InitialValue="0" ValidationGroup="Save"
                                        runat="server"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                </div>
                            </div>
                            <div class="col col-md">
                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceAddress" Text="Invoice Address" runat="server"></asp:Label>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceAddress1" Text="Address 1" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtInvoiceAddress" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvInvoiceAddress" ValidateEmptyText="true" ControlToValidate="txtInvoiceAddress"
                                        Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtInvoiceAddressID" runat="server" Visible="false"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceAdddress2" Text="Address 2" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtInvoiceAddress2" CssClass="form-control form-control-sm" runat="server" />
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceCity" Text="City" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtInvoiceCity" CssClass="Alphabet form-control form-control-sm" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ValidateEmptyText="true"
                                        ControlToValidate="txtInvoiceCity" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                                        runat="server"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceState" Text="State" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtInvoiceState" CssClass="Alphabet form-control form-control-sm" runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ValidateEmptyText="true"
                                        ControlToValidate="txtInvoiceState" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                                        runat="server" Enabled="false"></asp:RequiredFieldValidator>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceZip" Text="Zip Code" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtInvoiceZip" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)"
                                        runat="server" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ValidateEmptyText="true"
                                        ControlToValidate="txtInvoiceZip" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                                        runat="server"></asp:RequiredFieldValidator>
                                </div>
                                <div class="form-group">
                                    <asp:Label ID="lblInvoiceCountry" Text="Country" runat="server"></asp:Label>
                                    <asp:DropDownList ID="ddlInvoiceCountry" CssClass="form-control form-control-sm" ToolTip="Country"
                                        runat="server" CausesValidation="false" AutoPostBack="true" OnSelectedIndexChanged="ddlInvoiceCountry_SelectionChanged">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ValidateEmptyText="true"
                                        ControlToValidate="ddlInvoiceCountry" Display="Dynamic" ErrorMessage="*" InitialValue="0" ValidationGroup="Save"
                                        runat="server"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col col-md text-center">
                                <div class="form-check">
                                    <asp:CheckBox ID="chkAddress" onchange="chkAddressChange();" onclick="EnableDisableInvoiceAddress(this)" runat="server" Text="Invoice Address same as Main" />
                                </div>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblContact1" Text="Contact Name 1" runat="server"></asp:Label>
                                <asp:TextBox ID="txtContact1" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblPrimaryPhone" Text="Primary Phone #" runat="server"></asp:Label>
                                <asp:TextBox ID="txtPrimaryPhone" CssClass="numeric someinput form-control form-control-sm" MaxLength="15" runat="server" />
                                <asp:CustomValidator ID="CustomValidator1" ControlToValidate="txtPrimaryPhone" runat="server"
                                    ErrorMessage="*" ValidationGroup="Save" Display="Dynamic" OnServerValidate="CustomValidator1_ServerValidate"></asp:CustomValidator>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblContact2" Text="Contact Name 2" runat="server"></asp:Label>
                                <asp:TextBox ID="txtContact2" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblAlternatePhone" Text="Alternative Phone #" runat="server"></asp:Label>
                                <asp:TextBox ID="txtAlternatePhone" CssClass="numeric someinput form-control form-control-sm" MaxLength="15"
                                    runat="server" />
                                <asp:CustomValidator ID="CustomValidator2" ControlToValidate="txtAlternatePhone"
                                    runat="server" ErrorMessage="*" ValidationGroup="Save" Display="Dynamic" OnServerValidate="CustomValidator2_ServerValidate"></asp:CustomValidator>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblInvoiceTo" Text="Invoice To " runat="server"></asp:Label>
                                <asp:TextBox ID="txtInvoiceTo" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblEmergencyPhone" Text="Emergency Phone #" runat="server"></asp:Label>
                                <asp:TextBox ID="txtEmergencyPhone" CssClass="numeric someinput form-control form-control-sm" MaxLength="15"
                                    runat="server" />
                                <asp:CustomValidator ID="CustomValidator3" ControlToValidate="txtEmergencyPhone"
                                    runat="server" ErrorMessage="*" ValidationGroup="Save" Display="Dynamic" OnServerValidate="CustomValidator3_ServerValidate"></asp:CustomValidator>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblEmail" Text="Email Address" runat="server"></asp:Label>
                                <asp:TextBox ID="txtEmail" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="rgvEmail" runat="server" ErrorMessage="*" ValidationGroup="Save"
                                    ControlToValidate="txtEmail" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*">
                                </asp:RegularExpressionValidator>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblFax" Text="Fax #" runat="server"></asp:Label>
                                <asp:TextBox ID="txtFax" CssClass="someinput form-control form-control-sm" runat="server" />
                                <asp:CustomValidator ID="CustomValidator4" ControlToValidate="txtFax" runat="server"
                                    ErrorMessage="*" ValidationGroup="Save" Display="Dynamic" OnServerValidate="CustomValidator4_ServerValidate"></asp:CustomValidator>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblComment" Text="Comments" runat="server"></asp:Label>
                                <textarea cols="51" rows="3" class="form-control form-control-sm" id="txtComments" runat="server"></textarea>
                            </div>
                        </div>

                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnSave" />
                        <asp:AsyncPostBackTrigger ControlID="chkAddress" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>

            <asp:HiddenField ID="txtOperatorId" Value="0" runat="server" />
            <asp:Panel ID="pnlCommand" runat="server" CssClass="modal-footer text-right">
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClientClick="Cancel()" />
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" ValidationGroup="Save"
                    CausesValidation="true" OnClick="btnSave_Click" />
            </asp:Panel>
        </div>
    </form>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>

    <script type="text/javascript" src="Scripts/webapp-master.js"></script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</body>
</html>
