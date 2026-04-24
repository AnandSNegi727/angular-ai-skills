<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerAddress.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerAddress" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<script src="JS/jquery.min.js" type="text/javascript"></script>
<style type="text/css">
    .CrLtAdMsg {
        margin-left: 95px;
        font-weight: bold;
        color: red;
    }

    .imagebuttonStyle {
    margin-top: 2px;
}
    
</style>

<div class="card">
    <div class="card-header">
        <h5 class="card-title m-0">Address</h5>
        <div class="card-tools">            
            <asp:ImageButton id="ContactStatusButton" Visible="false" runat="server" ImageAlign="left" Enabled="false" Width="15px" Height="15px" CssClass="imagebuttonStyle" />
            <asp:Label ID="ContactStatusLbl" Text="Not Verified" Visible="false" runat="server" Font-Bold="true"  ForeColor="#dc3545" CssClass="ml-1 mr-3" ></asp:Label>
            
            <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" id="btnDelete" runat="server" visible="false" onclick="return btnDeleteAddressClick(this);">
                <i class="fas fa-trash"></i>
            </button>
            <asp:HiddenField runat="server" ID="hdnControlId" />
        </div>
    </div>
    <div class="card-body">
        <asp:Panel ID="pnlAddress" runat="server">
            <asp:HiddenField runat="server" ID="hdnId" />
            <asp:HiddenField runat="server" ID="hdnCounter" />
            <asp:HiddenField runat="server" ID="hdnContactVerificationId" />
            <div class="form-group row">
                <div class="col-4 col-md-4" id="dvOptInPerferred" runat="server">
                    <asp:CheckBox ID="chkOptIn" runat="server" Text="Opt-In" Checked="true" />
                    <asp:RadioButton ID="rbtPerferred" OnCheckedChanged="rbtPerferred_CheckedChanged" AutoPostBack="true" runat="server" Text="Preferred" />
                    <asp:CheckBox ID="chkBad" runat="server" Text="Bad" />
                </div>
                <div class="col-4 col-md-4" id="dvAddressType" runat="server">
                    <div class="col-form-label">Type</div>
                    <asp:HiddenField ID="hndStateTypeId" runat="server" />
                    <asp:DropDownList ID="ddlAddressType"  runat="server" CssClass="form-control form-control-sm searchable"  AutoPostBack="true" OnSelectedIndexChanged="ddlAddressType_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:Label ID="reqAddressType" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-4 col-md-4" id="dvAddressLine1" runat="server">
                    <div class="col-form-label">Address Line1</div>
                    <asp:TextBox ID="txtAddressLine1"  MaxLength="100" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                    <asp:Label ID="reqAddressLine1" Text="Required" runat="server" CssClass="error"></asp:Label>
                    <asp:Label ID="lblPoBoxMsg" Text="" runat="server" ForeColor="Gray"></asp:Label>
                </div>
            </div>

            <div class="form-group row">
                <div class="col-4 col-md-4" id="dvAddressLine2" runat="server">
                    <div class="col-form-label">Address Line2</div>
                    <asp:TextBox ID="txtAddressLine2"  MaxLength="100" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col-4 col-md-4" id="dvCity" runat="server">
                    <div class="col-form-label">City</div>
                    <asp:TextBox ID="txtCity"  runat="server" MaxLength="50" CssClass="form-control form-control-sm"></asp:TextBox>
                    <asp:Label ID="reqCity" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-4 col-md-4" id="dvCountry" runat="server">
                    <div class="col-form-label">Country</div>
                    <asp:DropDownList ID="ddlCountry"  runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                    </asp:DropDownList>
                    <asp:Label ID="reqCountry" Text="Required" runat="server" CssClass="error"></asp:Label>

                </div>
            </div>

            <div class="form-group row">
                <div class="col-4 col-md-4" id="dvStateProvince" runat="server">
                    <div class="col-form-label">State / Province</div>
                    <asp:HiddenField runat="server" ID="hdnState" />
                    <asp:DropDownList ID="ddlState"  runat="server" CssClass="form-control form-control-sm searchable" onchange="SetSelectedState()">
                        <asp:ListItem Value="-1" Text="-- Select --"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="reqStateProvince" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-4 col-md-4" id="dvZip" runat="server">
                    <div class="col-form-label">Zip / Postal Code</div>
                    <div class="row">
                        <div class="col-8">
                            <asp:TextBox ID="txtZipPostalCode" runat="server" MaxLength="9" CssClass="alphanumeric form-control form-control-sm "></asp:TextBox>
                        </div>
                        <div class="col-4">
                            <asp:TextBox ID="txtZipPlusFour"  runat="server" MaxLength="4" CssClass="alphanumeric form-control form-control-sm "></asp:TextBox>
                        </div>
                    </div>
                    <asp:Label ID="reqZipPostalCode" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-4 col-md-4" id="dvChkTemporaryAddress" runat="server">
                    <asp:CheckBox ID="chkTemporaryAddress" runat="server" Text="This is a seasonal address" />
                </div>
            </div>

            <div class="form-group row">
                <div class="col-4 col-md-4" id="dvDate" runat="server">
                    <div class="row">
                        <div class="col-6">
                            From
                                <asp:TextBox ID="atxtFromDate"  runat="server" CssClass="inputDate form-control form-control-sm" onmouseup="onFocusSearchControl(this.id,'');" Enabled="false" Visible="false"></asp:TextBox>

                            <div class="input-group date datePicker" id="fromDate<%=hdnCounter.Value %>" data-target-input="nearest">
                                <asp:TextBox ID="txtFromDate"  runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#fromDate"></asp:TextBox>
                                <div class="input-group-append" data-target="#fromDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                        </div>
                        <div class="col-6">
                            To
                                <asp:TextBox ID="atxtToDate"  runat="server" Enabled="false" Visible="false" CssClass="form-control form-control-sm"></asp:TextBox>

                            <div class="input-group date datePicker" id="toDate<%=hdnCounter.Value %>" data-target-input="nearest">
                                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#toDate"></asp:TextBox>
                                <div class="input-group-append" data-target="#toDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>

<script type="text/javascript" data-tag='EnrollmentScript'>  
    // for Perferred radio button
    var isChecked = true;
    $('#<%= rbtPerferred.ClientID %>').click(function () {
        $('#section').find('.divAddress').find('input:radio').prop('checked', false);
        $(this).prop('checked', true);
        isChecked = true;
    });

    $('#<%= chkBad.ClientID %>').click(function () {
        if ($('#<%=chkBad.ClientID%>').prop('checked') == true) {
                $('#<%=chkOptIn.ClientID %>').prop('checked', false);
                $('#<%=rbtPerferred.ClientID %>').prop('checked', false);
            }
    });
    $('#<%= rbtPerferred.ClientID %>').click(function () {
        if ($('#<%=rbtPerferred.ClientID%>').prop('checked') == true) {
                $('#<%=chkBad.ClientID %>').prop('checked', false);
            }
    });
    $('#<%= chkOptIn.ClientID %>').click(function () {
        if ($('#<%=chkOptIn.ClientID%>').prop('checked') == true) {
                $('#<%=chkBad.ClientID %>').prop('checked', false);
            }
    });

    // setting value for state

    function SetSelectedState() {
        var e = document.getElementById('<%=ddlState.ClientID%>');
        var state = e.options[e.selectedIndex].value;
        document.getElementById('<%=hdnState.ClientID%>').value = state;
    }

    function SetSelectedAddressType() {
        document.getElementById('<%=hndStateTypeId.ClientID%>').value = document.getElementById('<%=ddlAddressType.ClientID%>');
    }

    // date Validatation-------------------------

    $('#<%= chkTemporaryAddress.ClientID%>').click(function () {
        var status = $('#<%= chkTemporaryAddress.ClientID %>').is(':checked');
        if (status == true) {
            $('#<%= txtFromDate.ClientID%>').removeAttr("disabled");
            <%--$('#<%= img1.ClientID%>').removeAttr("disabled");--%>
            $('#<%= txtToDate.ClientID%>').removeAttr("disabled");
           <%-- $('#<%= img2.ClientID%>').removeAttr("disabled");--%>
        }
        else {

            $('#<%= txtFromDate.ClientID%>').attr("disabled", "disabled");
            $('#<%= txtFromDate.ClientID%>').val("");
          <%--  $('#<%= img1.ClientID%>').attr("disabled", "disabled");--%>
            $('#<%= txtToDate.ClientID%>').attr("disabled", "false");
            $('#<%= txtToDate.ClientID%>').val("");
          <%--  $('#<%= img2.ClientID%>').attr("disabled", "disabled");--%>
        }
    });


    // date validation after page post back

    $(window).bind("load", function () {
        var status = $('#<%= chkTemporaryAddress.ClientID %>').is(':checked');
        if (status == true) {
            $('#<%= txtFromDate.ClientID%>').removeAttr("disabled");
           <%-- $('#<%= img1.ClientID%>').removeAttr("disabled");--%>
            $('#<%= txtToDate.ClientID%>').removeAttr("disabled");
           <%-- $('#<%= img2.ClientID%>').removeAttr("disabled");--%>
        }

    });


    function processAddress(filedata) {
        try {
            var lines = filedata.split(";");
            for (i in lines) {
                var keypair = lines[i].split("|");
                switch (keypair[0]) {
                    case "ADD":
                        document.getElementById('<%= txtAddressLine1.ClientID%>').value = keypair[1];
                        break;
                    case "CITY":
                        document.getElementById('<%= txtCity.ClientID%>').value = keypair[1];
                        if ($('#' + document.getElementById('<%= txtCity.ClientID%>').id).attr("onchange") != null ||
                            $('#' + document.getElementById('<%= txtCity.ClientID%>').id).attr("onchange") != 'undefined') {
                            $('#' + document.getElementById('<%= txtCity.ClientID%>').id).change();
                        }
                        break;
                    case "ST":
                        document.getElementById('<%= ddlState.ClientID%>').value = keypair[1];
                        document.getElementById('<%=hdnState.ClientID%>').value = keypair[1];      
                        var isStateEnabled = document.getElementById('duplicateState') != null ? document.getElementById('duplicateState').value : 'False';
                        if (isStateEnabled == 'True') {
                            $('#hdnLinkButton')[0].click();
                        }                        
                        break;
                    case "ZIP":
                        var zipCode = keypair[1];
                        if (zipCode.length == 9) {
                            document.getElementById('<%= txtZipPostalCode.ClientID%>').value = zipCode.substr(0, 5);
                            document.getElementById('<%= txtZipPlusFour.ClientID%>').value = zipCode.substr(5, 4);
                        }
                        else
                            document.getElementById('<%= txtZipPostalCode.ClientID%>').value = zipCode;
                        break;
                    case "CT":
                        document.getElementById('<%= ddlCountry.ClientID%>').value = keypair[1];
                        break;
                }
            }
        }
        catch (e) {

        }
    }

    function ResetAddressScan() {
        document.getElementById('<%= txtAddressLine1.ClientID%>').value = '';
        document.getElementById('<%= txtAddressLine2.ClientID%>').value = '';
        document.getElementById('<%= txtCity.ClientID%>').value = '';
        document.getElementById('<%= txtZipPostalCode.ClientID%>').value = '';
        document.getElementById('<%= txtZipPlusFour.ClientID%>').value = '';
        document.getElementById('<%= ddlState.ClientID%>').value = '-1';
        document.getElementById('<%= ddlAddressType.ClientID%>').value = '-1';
    }

    $(document).ready(function () {

        isAlphaNumeric();

        var counter = $('#<%= hdnCounter.ClientID%>').val();
        var fromDate = "#fromDate";
        var toDate = "#toDate";
    
        $('#<%= txtFromDate.ClientID%>').attr('data-target', fromDate.concat(counter));
        $('#<%= txtToDate.ClientID%>').attr('data-target', toDate.concat(counter));
        $('#<%= txtFromDate.ClientID%>').next(".input-group-append").attr('data-target', fromDate.concat(counter));
        $('#<%= txtToDate.ClientID%>').next(".input-group-append").attr('data-target', toDate.concat(counter));        
    });

    function btnDeleteAddressClick(btn) {
        if (confirm("Are you sure you want to delete Address?")) {
            var card = btn.closest(".card");
            var id = card.querySelector("input[id$='_hdnId']").value;
            var controlId = card.querySelector("input[id$='_hdnControlId']").value;
            parent.DeleteControl('Address', controlId, id);
            return false;
        }
        return false;
    }

    function isAlphaNumeric() {
        $('.alphanumeric').keydown(function (event) {
            // Allow special chars + arrows                 
            if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9 || event.keyCode == 32
                || event.keyCode == 27 || event.keyCode == 13
                || (event.keyCode == 65 && event.ctrlKey === true)
                || (event.keyCode >= 35 && event.keyCode <= 39)
                || (event.keyCode >= 65 && event.keyCode <= 90)
                || (event.keyCode >= 97 && event.keyCode <= 122)) {
                return;
            }
            else {
                // If it's not a number stop the keypress
                if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                    event.preventDefault();
                }

            }
        });
        $(".alphanumeric").bind("paste", function (e) {
            return false;
        });
        $(".alphanumeric").bind("drop", function (e) {
            return false;
        });
    }
</script>