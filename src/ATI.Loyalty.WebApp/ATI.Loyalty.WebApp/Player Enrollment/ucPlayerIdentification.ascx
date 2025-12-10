<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerIdentification.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerIdentification" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<script src="JS/jquery.min.js" type="text/javascript"></script>

<style type="text/css">
    .CrLtMsg {
        margin-left: 55px;
        font-weight: bold;
        color: red;
    }
    .identityUppercase {
        text-transform: uppercase;
    }
</style>
<script type="text/javascript" data-tag='EnrollmentScript'>
    function restrictHyphen(e) {
        if (event.keyCode == 45) {
            return false;
        }
    }

    function CallTypeDropdownChange(sender) {
        $('#hdnIdentificationButton')[0].click();
    }
</script>
<div>

    <div class="card">
        <div class="card-header">
            <h5 class="card-title m-0">Identification</h5>
            <div class="card-tools">
                <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" id="btnDelete" runat="server" visible="false">
                    <i class="fas fa-trash"></i>
                </button>
                <asp:HiddenField runat="server" ID="hdnControlId" />
            </div>
        </div>
        <div class="card-body">
            <div style="margin-left: 20%;">
                <asp:Label ID="lblTypeChangeError" Text="Identification Type cannot be changed" runat="server" CssClass="error" Visible="false" />
            </div>

            <div class="clear">
                <asp:Panel ID="pnlPlayerIdentification" runat="server">
                    <asp:HiddenField runat="server" ID="hdnId" />
                    <asp:HiddenField runat="server" ID="hdnIdentificationTypeId" />
                    <asp:HiddenField runat="server" ID="hdnCounter" />
                     <asp:LinkButton ID="hdnIdentificationButton" runat="server" ClientIDMode="Static" OnClick="hdnIdentificationButton_Click" style="display:none;"></asp:LinkButton>
                    <div class="form-group row">
                        <div class="col-4 col-md-4">
                            <asp:Label ID="lblType" runat="server" Text="Type" CssClass="col-form-label" />
                            <asp:DropDownList ID="ddlType" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlType_SelectedIndexChanged" />                            
                            <asp:Label ID="reqIdentificationType" Text="Required" runat="server" Visible="false" CssClass="error" />
                        </div>
                        <div class="col-4 col-md-4" id="IDNumberFieldRow" runat="server">
                            <asp:Label ID="lblID" runat="server" Text="ID #" CssClass="col-form-label" />
                            <asp:TextBox ID="txtID" runat="server" CssClass="form-control form-control-sm identityUppercase" AutoPostBack="true" OnTextChanged="txtID_TextChanged" onkeypress="return restrictHyphen(event)" onpaste="return false" />
                            <asp:Label ID="reqID" Text="Required" runat="server" Visible="false" CssClass="error" />
                        </div>
                        <div class="col-4 col-md-4" id="DOBFieldRow" runat="server">
                            <asp:Label ID="lblDOB" runat="server" Text="DOB" CssClass="col-form-label" />

                            <div class="input-group date datePicker" id="txtdobd<%=hdnCounter.Value %>" data-target-input="nearest">
                                <asp:TextBox ID="txtDOB"  placeholder="DOB" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#txtdobd"></asp:TextBox>
                                <div class="input-group-append" data-target="#txtdobd" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                            <asp:Label ID="reqDOB" Text="Required" runat="server" Visible="false" CssClass="error" />
                            <asp:Label ID="lblDOB1" runat="server" CssClass="error" />
                        </div>
                    </div>

                    <div class="form-group row">
                        <div class="col-4 col-md-4" id="ExpireDateFieldRow" runat="server">
                            <asp:Label ID="lblExpireDate" runat="server" Text="Expire Date" CssClass="col-form-label" />
                            <div class="input-group date datePicker" id="expireDate<%=hdnCounter.Value %>" data-target-input="nearest">
                                <asp:TextBox ID="txtExpireDate" placeholder="Expire Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#expireDate"></asp:TextBox>
                                <div class="input-group-append" data-target="#expireDate" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                </div>
                            </div>
                            <asp:Label ID="reqExpireDate" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                            <asp:Label ID="lblIdExpireMsg" runat="server" CssClass="error"></asp:Label>
                        </div>
                        <div class="col-4 col-md-4" id="CountryFieldRow" runat="server">
                            <asp:Label ID="lblCountry" runat="server" Text="Country" CssClass="col-form-label" />
                            <asp:DropDownList ID="ddlCountry" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged" AutoPostBack="true" />
                            <asp:Label ID="reqCountry" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                        </div>
                        <div class="col-4 col-md-4" id="StateFieldRow" runat="server">
                            <asp:Label ID="lblState" runat="server" Text="State" CssClass="col-form-label" />
                            <asp:HiddenField runat="server" ID="hdnStateIdentification" />
                            <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control form-control-sm searchable" onchange="SetSelectedStateForIdentity();">
                            </asp:DropDownList>
                            <asp:Label ID="reqState" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                        </div>
                    </div>
                    <div class="form-group row">
                        <div class="col-4 col-md-4" id="NationalityFieldRow" runat="server">
                            <asp:Label ID="lblNationality" runat="server" Text="Nationality" CssClass="col-form-label" />
                            <asp:DropDownList ID="ddlNationality"  runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                            <asp:Label ID="reqNationality" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                        </div>
                        <div class="col-4 col-md-4" id="GenderFieldRow" runat="server">
                            <asp:Label ID="lblGender" runat="server" Text="Gender" CssClass="col-form-label" />
                            <asp:DropDownList ID="ddlGender"  runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                            <asp:Label ID="reqGender" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                        </div>
                        <div class="col-4 col-md-4">
                            <asp:CheckBox ID="chkPrimary" runat="server" Text="Primary" />
                            <asp:CheckBox runat="server" ID="chkBad" Text="Bad" Visible="false" />
                        </div>
                    </div>

                    <asp:HiddenField runat="server" ID="hdnMinimumAge" />

                </asp:Panel>
            </div>
        </div>
    </div>

</div>
<script type="text/javascript" data-tag='EnrollmentScript'>   
    $(document).ready(function () {
        var counter = $('#<%= hdnCounter.ClientID%>').val();
        var dobDate = "#txtdobd";
        var expireDate = "#expireDate";

        $('#<%= txtDOB.ClientID%>').attr('data-target', dobDate.concat(counter));
        $('#<%= txtExpireDate.ClientID%>').attr('data-target', expireDate.concat(counter));
        $('#<%= txtDOB.ClientID%>').next(".input-group-append").attr('data-target', dobDate.concat(counter));
        $('#<%= txtExpireDate.ClientID%>').next(".input-group-append").attr('data-target', expireDate.concat(counter));        
    });
    
    $('#<%= txtDOB.ClientID %>').blur(function () {
       <%-- document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';--%>
       
        if (document.getElementById('<%=txtDOB.ClientID%>').value) {
           // var parsedDate = Date.parse(document.getElementById('<%=txtDOB.ClientID%>').value);
            if (!isValidDate(document.getElementById('<%=txtDOB.ClientID%>').value))
                document.getElementById('<%= txtDOB.ClientID%>').value = '';
        }
    }
    );


    function isValidDate(s) {
        
        var dt = "";
        var bits = [];
        if (s && s.length >= 6) {
            if (s.indexOf("/") > -1) {
                bits = s.split("/");
                try {
                    if (bits[2] == "0198")
                        return false;
                }
                catch {
                    return false;
                }
            }
            else if (s.indexOf("-") > -1) {
                bits = s.split("-");
            }
            else if (s.indexOf(".") > -1) {
                bits = s.split(".");
            }
            try {
                dt = new Date(bits[2], bits[0] - 1, bits[1]);
            } catch (e) {
                return false;
            }
            if ((dt.getMonth() + 1) === parseInt(bits[0]))
            {
                return true;
            }
            else
            {
                for (var i = 0; i < s.length; i++) {
                    if (s[i] != "/" && s[i] != "." && s[i] != "-") {
                        if (!isFinite(s[i])) {
                            return false;
                        }
                    }
                }
                return true;
            }
        } else {
            return false;
        }
    }

    function SetSelectedStateForIdentity() {
        var e = document.getElementById('<%=ddlState.ClientID%>');
        var state = e.options[e.selectedIndex].value;
        document.getElementById('<%=hdnStateIdentification.ClientID%>').value = state;
    }

    $('#<%= btnDelete.ClientID%>').click(function () {
        if (confirm("Are you sure you want to delete Identification?")) {
            var id = document.getElementById('<%=hdnId.ClientID%>').value;
            var controlId = document.getElementById('<%=hdnControlId.ClientID%>').value;
            parent.DeleteControl('Identification', controlId, id);
            return false;
        }
        return false;


    });

    //todo : not in use now
  <%--  $('#<%= txtExpireDate.ClientID %>').blur(function () {
        document.getElementById('<%=WebMonthCalendar1.ClientID%>').style.display = 'none';
        var string = document.getElementById('<%=txtExpireDate.ClientID%>').value;
        string = new Date(string);
        //string = getFormattedDate(string);
        var currentDate = new Date();
        //var currentDate = getFormattedDate(test);
        if (string < currentDate) {
            document.getElementById('<%=lblIdExpireMsg.ClientID%>').innerText = "ID Expired";
        }
        else {
            document.getElementById('<%=lblIdExpireMsg.ClientID%>').innerText = "";
        }
    });--%>

    function getFormattedDate(date) {
        var year = date.getFullYear();
        var month = (1 + date.getMonth()).toString();
        month = month.length > 1 ? month : '0' + month;
        var day = date.getDate().toString();
        day = day.length > 1 ? day : '0' + day;
        return month + '/' + day + '/' + year;
    }

    // Under Age Check start
    $(document).ready(function () {
        var isInvalid = document.getElementById('<%=txtDOB.ClientID%>') == null || document.getElementById('<%=txtDOB.ClientID%>').value == null
            || document.getElementById('<%=txtDOB.ClientID%>').value == "";
        if (!isInvalid) {
            UnderAge();
        }
    });

    function UnderAge() {
        var today_date = new Date();
        var today_year = today_date.getFullYear();
        var today_month = today_date.getMonth();
        var today_day = today_date.getDate();

        var txtDobValue = document.getElementById('<%=txtDOB.ClientID%>').value;
        txtDobValue = new Date(txtDobValue);

        var birth_year = txtDobValue.getFullYear();
        var birth_month = txtDobValue.getMonth();
        var birth_day = txtDobValue.getDate();

        var age = today_year - birth_year;

        if ((birth_month == today_month) && (today_day < birth_day)) {
            age--;
        }
        else if (today_month < birth_month) {
            age--;
        }

        var minimumAge = document.getElementById('<%=hdnMinimumAge.ClientID%>').value;

        if (age < minimumAge) {
            document.getElementById('<%=lblDOB1.ClientID%>').innerText = "Under Age";
        }
        else {
            document.getElementById('<%=lblDOB1.ClientID%>').innerText = "";
        }
    }

    $('#<%= txtDOB.ClientID %>').blur(function () {
        UnderAge();
    });


    function SetDocType(docType) {
        var textToFind;
        if (docType.indexOf('Passport') > -1)
            textToFind = 'Passport';
        else if (docType.indexOf('Driver') > -1)
            textToFind = 'Driver';
        else if (docType.indexOf('Social') > -1)
            textToFind = 'Social';
        else if (docType.indexOf('State') > -1)
            textToFind = 'State';
        var dd = document.getElementById('<%= ddlType.ClientID%>');
        for (var i = 0; i < dd.options.length; i++) {
            if (dd.options[i].text.indexOf(textToFind) > -1) {
                dd.selectedIndex = i;
                break;
            }
        }
    }

    function SetIdentificationGender(gender) {
        var textToFind;
        if (gender.indexOf('Female') > -1 || gender.indexOf('F') > -1)
            textToFind = 'F';
        else
            textToFind = 'M';
        var dd1 = document.getElementById('<%= ddlGender.ClientID%>');

        for (var i = 0; i < dd1.options.length; i++) {
            if (dd1.options[i].value.indexOf(textToFind) > -1) {
                dd1.selectedIndex = i;
                break;
            }
        }
    }

    function processIdentification(filedata) {
        try {
            var dd = document.getElementById('<%= ddlType.ClientID%>');
            for (var i = 0; i < dd.options.length; i++) {
                if (dd.options[i].text === "Driver's License") {
                    dd.selectedIndex = i;
                    break;
                }
            }
            var lines = filedata.split(";");
            for (i in lines) {
                var keypair = lines[i].split("|");
                switch (keypair[0]) {
                    case "DTYPE":
                        SetDocType(keypair[1]);
                        CallTypeDropdownChange();
                        break;
                    case "DOB":
                        document.getElementById('<%= txtDOB.ClientID%>').value = keypair[1];
                        break;
                    case "DNO":
                        document.getElementById('<%= txtID.ClientID %>').value = keypair[1];
                        break;
                    case "DOE":
                        document.getElementById('<%= txtExpireDate.ClientID%>').value = keypair[1];
                        break;
                    case "SEX":
                        SetIdentificationGender(keypair[1]);
                        break;
                    case "ST":
                        document.getElementById('<%= ddlState.ClientID%>').value = keypair[1];
                        document.getElementById('<%=hdnStateIdentification.ClientID%>').value = keypair[1];
                        break;
                    case "CT":
                        document.getElementById('<%= ddlCountry.ClientID%>').value = keypair[1];
                        break;
                }
            }
            $('select[id$="ddlType"]').change();
        }
        catch (e) {

        }
    }

    function ResetIdentificationScan() {
        document.getElementById('<%= txtDOB.ClientID%>').value = '';
        document.getElementById('<%= txtID.ClientID %>').value = '';
        document.getElementById('<%= txtExpireDate.ClientID%>').value = '';
        document.getElementById('<%= ddlGender.ClientID%>').value = '-1';
        document.getElementById('<%= ddlState.ClientID%>').value = '-1';
        document.getElementById('<%= ddlType.ClientID%>').value = '-1';
    }
</script>
