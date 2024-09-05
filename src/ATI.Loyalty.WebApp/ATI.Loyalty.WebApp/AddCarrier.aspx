<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddCarrier.aspx.cs" Inherits="ATI.Loyalty.WebApp.AddCarrier" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
    <%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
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

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        //        $(function () {
        //            $.mask.definitions['~'] = "[+-]";

        //            $("#txtPrimaryPhone").mask("(999) 999-9999");
        //            $("#txtAlternatePhones").mask("(999) 999-9999");
        //            $("#txtEmergencyPhone").mask("(999) 999-9999");
        //            $("#txtFax").mask("(999) 999-9999");

        //            $("input").blur(function () {
        //                $("#info").html("Unmasked value: " + $(this).mask());
        //            }).dblclick(function () {
        //            });
        //        });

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

        function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtExpiration').focus();

            document.getElementById('txtExpiration').value = Dt.format("MM/dd/yyyy");
        }
       

        //function Cancel() {
        //    parent.dlgIFrame.src = "about:blank";
        //    parent.dialogBox.style.display = 'None';
        //    parent.mask.style.display = 'None';
        //}
        function chkAddressChange(chkBox) {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById("txtInvoiceAddress").value = document.getElementById("txtMainAddress1").value;
                document.getElementById("txtInvoiceAddress2").value = document.getElementById("txtMainAddress2").value;
                document.getElementById("txtInvoiceCity").value = document.getElementById("txtMainCity").value;
                document.getElementById("txtInvoiceState").value = document.getElementById("txtMainState").value;
                document.getElementById("txtInvoiceZip").value = document.getElementById("txtMainZip").value;
                document.getElementById("ddlInvoiceCountry").selectedIndex = document.getElementById("ddlMainCountry").selectedIndex;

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

        function RefreshGrid() {
            parent.idRefreshCarrier.click();
        }

        $(document).ready(
             function () {
                 isNumber();
                 isAlphabet();
             });
       

        function chkAddressChange(chkBox) {
            var checkBox = document.getElementById("chkAddress");
            if (checkBox.checked) {
                document.getElementById("txtInvoiceAddress").value = document.getElementById("txtMainAddress1").value;
                document.getElementById("txtInvoiceAddress2").value = document.getElementById("txtMainAddress2").value;
                document.getElementById("txtInvoiceCity").value = document.getElementById("txtMainCity").value;
                document.getElementById("txtInvoiceState").value = document.getElementById("txtMainState").value;
                document.getElementById("txtInvoiceZip").value = document.getElementById("txtMainZip").value;
                document.getElementById("ddlInvoiceCountry").selectedIndex = document.getElementById("ddlMainCountry").selectedIndex;
            }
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

        function isNumberKey(evt) {

            var regex = new RegExp("^[a-zA-Z0-9]+$");
            var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
            if (!regex.test(str)) {
                return false;
            }
        }

        function CheckDate() {
            var plaintext = document.getElementById("txtExpiration").value;
            var d = new Date(plaintext);
            if (Object.prototype.toString.call(d) === "[object Date]") {
                // it is a date
                if (isNaN(d.getTime())) {  // d.valueOf() could also work
                    document.getElementById("lblError").value = "Expired"
                }
                else {
                    var today = new Date();
                    var dd = today.getDate();
                    var mm = today.getMonth() + 1; //January is 0!

                    var yyyy = today.getFullYear();
                    if (dd < 10) {
                        dd = '0' + dd
                    }
                    if (mm < 10) {
                        mm = '0' + mm
                    }
                    var today = mm + '/' + dd + '/' + yyyy;
                    if ((new Date(today).getTime() > new Date(plaintext).getTime())) {
                        document.getElementById("lblError").innerHTML = "Expired";
                    }
                    else {
                        document.getElementById("lblError").innerHTML = "";
                    }
                }
            }
            else {
                document.getElementById("lblError").innerHTML = "Expired";
            }
        }

    </script>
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


            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div id="dvContent" class="card-body scroll-y" style="height: 500px;">
                        <asp:UpdatePanel ID="UpdERTest" runat="server">
                            <ContentTemplate>
                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblCarrierName" Text="Carrier Name" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="reqCarrierName" ControlToValidate="txtCarrierName"
                                            Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtCarrierName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblProperty" Text="Property" runat="server"></asp:Label>
                                        <ig:WebDropDown CssClass="form-control" ID="wddProperty" Enabled="true" runat="server" ClientIDMode="Static"
                                            EnablePaging="false" ValueField="ID" TextField="Name" class="form-control form-control-sm"
                                            DropDownContainerWidth="132px" DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false"
                                            EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                            EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true"
                                            EnableCustomValues="false" EnableCustomValueSelection="false" EmptyFilterBehavior="EmptyItemsList">
                                            <ClientEvents Initialize="initDropDown" />
                                        </ig:WebDropDown>
                                    </div>
                                    <div class="col-4 col-md-4 form-check mt-3">
                                        <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6 text-bold">
                                        <span>Main Address</span>
                                    </div>
                                    <div class="col-6 col-md-6 text-bold">
                                        <span>Invoice Address</span>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblMainAddress1" Text="Address 1" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtInvoiceAddressID" CssClass="form-control form-control-sm" runat="server" Visible="False"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="reqMainAddress" ControlToValidate="txtMainAddress1"
                                            Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtMainAddress1" onkeyup="SameAddress1AsMain();" oninput="SameAddress1AsMain();"
                                            onchange="SameAddress1AsMain();" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control form-control-sm" Visible="false"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceAddress1" Text="Address 1" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvInvoiceAddress" ValidateEmptyText="true" ControlToValidate="txtInvoiceAddress"
                                            Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtInvoiceAddress" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        <asp:TextBox ID="txtMainAddressID" runat="server" CssClass="form-control form-control-sm" Visible="False"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblMainAddress2" Text="Address 2" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtMainAddress2" onkeyup="SameAddress2AsMain();" CssClass="form-control form-control-sm" oninput="SameAddress2AsMain();"
                                            onchange="SameAddress2AsMain();" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceAdddress2" Text="Address 2" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtInvoiceAddress2" runat="server" CssClass="form-control form-control-sm" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblMainCity" Text="City" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtMainCity"
                                            Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtMainCity" CssClass="form-control form-control-sm Alphabet" onkeyup="SameCityAsMain();" onchange="SameCityAsMain();"
                                            oninput="SameCityAsMain();" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceCity" Text="City" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ValidateEmptyText="true"
                                            ControlToValidate="txtInvoiceCity" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                                            runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtInvoiceCity" CssClass="form-control form-control-sm Alphabet" runat="server" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblMainState" Text="State" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtMainState"
                                            Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtMainState" CssClass="form-control form-control-sm Alphabet" onkeyup="SameStateAsMain();" oninput="SameStateAsMain();"
                                            onchange="SameStateAsMain();" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceState" Text="State" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ValidateEmptyText="true"
                                            ControlToValidate="txtInvoiceState" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                                            runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtInvoiceState" CssClass="form-control form-control-sm Alphabet" runat="server" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblMainZip" Text="Zip Code" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtMainZip"
                                            Display="Dynamic" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtMainZip" CssClass="form-control form-control-sm" oninput="SameZipAsMain();" onkeyup="SameZipAsMain();"
                                            onchange="SameZipAsMain();" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceZip" Text="Zip Code" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" ValidateEmptyText="true"
                                            ControlToValidate="txtInvoiceZip" Display="Dynamic" ErrorMessage="*" ValidationGroup="Save"
                                            runat="server"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtInvoiceZip" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblMainCountry" Text="Country" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="ddlMainCountry"
                                            Display="Dynamic" InitialValue="0" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:DropDownList ID="ddlMainCountry" onchange="SameCountryAsMain();" CssClass="form-control form-control-sm" ToolTip="Country" runat="server">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceCountry" Text="Country" runat="server"></asp:Label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" ControlToValidate="ddlInvoiceCountry"
                                            Display="Dynamic" InitialValue="0" ErrorMessage="*" ValidationGroup="Save" runat="server"></asp:RequiredFieldValidator>
                                        <asp:DropDownList ID="ddlInvoiceCountry" CssClass="form-control form-control-sm" ToolTip="Country"
                                            runat="server">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-8 col-md-8 text-bold">
                                        <asp:CheckBox ID="chkAddress" runat="server" Text="Invoice Address Same as Main" onchange="chkAddressChange();" onclick="EnableDisableInvoiceAddress(this)" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblContact1" Text="Contact Name1" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtContact1" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblPrimaryPhone" Text="Primary Phone #" runat="server"></asp:Label>
                                        <asp:CustomValidator ID="CustomValidator1" ControlToValidate="txtPrimaryPhone"
                                            runat="server" ErrorMessage="*" ValidationGroup="Save"
                                            Display="Dynamic" OnServerValidate="CustomValidator1_ServerValidate">
                                        </asp:CustomValidator>
                                        <asp:TextBox ID="txtPrimaryPhone" CssClass="form-control form-control-sm numeric" MaxLength="15" runat="server" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblContact2" Text="Contact Name2" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtContact2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblAlternatePhone" Text="Alternative Phone #" runat="server"></asp:Label>
                                        <asp:CustomValidator ID="CustomValidator2" ControlToValidate="txtAlternatePhones"
                                            runat="server" ErrorMessage="*" ValidationGroup="Save"
                                            Display="Dynamic" OnServerValidate="CustomValidator2_ServerValidate"></asp:CustomValidator>
                                        <asp:TextBox ID="txtAlternatePhones" CssClass="form-control form-control-sm numeric" MaxLength="15" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInvoiceTo" Text="Invoice To " runat="server"></asp:Label>
                                        <asp:TextBox ID="txtInvoiceTo" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblEmergencyPhone" Text="Emergency Phone #" runat="server"></asp:Label>
                                        <asp:CustomValidator ID="CustomValidator3" ControlToValidate="txtEmergencyPhone"
                                            runat="server" ErrorMessage="*" ValidationGroup="Save"
                                            Display="Dynamic" OnServerValidate="CustomValidator3_ServerValidate"></asp:CustomValidator>
                                        <asp:TextBox ID="txtEmergencyPhone" CssClass="form-control form-control-sm numeric" MaxLength="15" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblEmail" Text="Email Address" runat="server"></asp:Label>
                                        <asp:RegularExpressionValidator ID="rgvEmail" runat="server" ErrorMessage="*" ValidationGroup="Save"
                                            ControlToValidate="txtEmail" ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"> </asp:RegularExpressionValidator>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblFax" Text="Fax #" runat="server">
                                            <asp:CustomValidator ID="CustomValidator4" ControlToValidate="txtFax"
                                                runat="server" ErrorMessage="*" ValidationGroup="Save"
                                                Display="Dynamic" OnServerValidate="CustomValidator4_ServerValidate"></asp:CustomValidator>
                                        </asp:Label>
                                        <asp:TextBox ID="txtFax" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblLicense" Text="License #" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtLicense" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                    <div class="col-6 col-md-6">
                                        <asp:Label ID="lblInsurance" Text="Insurance #" runat="server"></asp:Label>
                                        <asp:TextBox ID="txtInsurance" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-6 col-md-6">
                                        <span>Expiration</span>
                                        <div id="exprDate" data-target="#exprDate">
                                            <asp:TextBox ID="txtExpiration" runat="server" MaxLength="10" AutoPostBack="false" onblur="CheckDate();" />
                                            <i class="fa fa-calendar"></i>
                                        </div>

                                        
                                        
                                    </div>
                                    <div class="col-6 col-md-6 text-center text-bold">
                                        <asp:Label ID="Label1" Text="Comments" runat="server"></asp:Label>
                                        <textarea cols="51" rows="3" runat="server" class="form-control form-control-sm" id="txtComments"></textarea>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                    <div class="card-footer text-right">
                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" ValidationGroup="Save" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" OnClientClick="Cancel();" CssClass="btn btn-sm btn-secondary" Text="Cancel" />
                    </div>
                </div>
            </div>
        </div>
            <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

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

    <script type="text/javascript">

       

        $('#txtExpiration').daterangepicker({
            format: 'MM/DD/yyyy',
            minDate: new Date(Date.now()),
            singleDatePicker: true,
            drops: 'up',
            autoApply: true,
            autoUpdateInput:true,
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

            $('#txtExpiration').daterangepicker({
                format: 'MM/DD/yyyy',
                minDate: new Date(Date.now()),
                singleDatePicker: true,
                drops: 'up',
                autoApply: true,
                autoUpdateInput:true,
                useCurrent: false
            });

            $('.timePicker').datetimepicker({
                format: 'LT',
                useCurrent: false
            });

        }

    </script>
</body>
</html>
