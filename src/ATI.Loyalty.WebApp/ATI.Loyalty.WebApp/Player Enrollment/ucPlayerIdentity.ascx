<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerIdentity.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerIdentity" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ige" %>
<script src="JS/jquery.min.js" type="text/javascript"></script>
<script type="text/javascript" data-tag='EnrollmentScript'>
    function AskConfirmation1() {
        //todo :need to remove
       <%-- if (disableCalendar == 'True') {
            document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';
            return;
        }

        if (document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display == 'block') {
            document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';
        }
        else {
            document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'block';
        }--%>
    }
    function set_str_date1(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById('<%=txtBirthDate.ClientID%>').focus();
        document.getElementById('<%=txtBirthDate.ClientID%>').value = Dt.format("MM/dd/yyyy");
        <%--document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';--%>
    }

    $(document).click(function (e) {

        <%--var img1 = document.getElementById('<%=img1.ClientID%>');
        var targetId = e.target.id;

        if (targetId == img1.id) {
            document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'block';
            parent.displayNoneCalendar("ucPlayerIdentity");
        }
        else if (e.target.localName == "img" || e.target.localName == "span" || e.target.localName == "td") {
            // Nothing to do. but prevent the calendar state.
        }
        else {
            document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';
        }--%>
    });

    function disNoneCalIdentity() {
      <%--  document.getElementById('<%=CalendarViewmaster.ClientID%>').style.display = 'none';--%>
    }

    $(document).ready(function () {
        <%--if (disableCalendar == 'True') {
            $('#<%=imgdisablecalendar.ClientID%>').show();
            $('#<%=img1.ClientID%>').hide();
        }
        else {
            $('#<%=imgdisablecalendar.ClientID%>').hide();
            $('#<%=img1.ClientID%>').show();
        }--%>
    });

</script>
<asp:Panel ID="pnlPlayerIdentity" runat="server" CssClass="GoLeft">
    <div class="GoLeft" style="width: 100%;">
        <asp:HiddenField runat="server" ID="hdnId" />
        <asp:HiddenField runat="server" ID="hdnMinimumAge" />

        <div class="form-group row">
            <div class="col-4 col-md-4" id="dvPrefix" runat="server">
                <asp:Label ID="lblPrefix" runat="server" Text="Prefix" CssClass="col-form-label" />
                <asp:DropDownList ID="ddlPrefix" runat="server" CssClass="form-control form-control-sm searchable" />
                <asp:Label ID="lblPrefixErrorMsg" runat="server" Text="Required" CssClass="error" />
            </div>
            <div class="col-4 col-md-4" id="dvFirstName" runat="server">
                <asp:Label ID="lblFirstName" runat="server" Text="First Name" CssClass="col-form-label" />
                <asp:TextBox ID="txtFirstName" runat="server" MaxLength="50" CssClass="form-control form-control-sm" />
                <asp:Label ID="lblFNameErrorMsg" runat="server" Text="Required" CssClass="error" />
            </div>
            <div class="col-4 col-md-4" id="dvMiddleName" runat="server">
                <asp:Label ID="lblMiddleName" runat="server" Text="Middle Name / Initial" CssClass="col-form-label" />
                <asp:TextBox ID="txtMiddleName" runat="server" MaxLength="50" CssClass="form-control form-control-sm" />
                <asp:Label ID="lblMiddleNameErrorMsg" runat="server" Text="Required" CssClass="error" />
            </div>
        </div>

        <div class="form-group row">
            <div class="col-4 col-md-4" id="dvLastName" runat="server">
                <asp:Label ID="lblLastName" runat="server"  Text="Last Name" CssClass="col-form-label" />
                <asp:TextBox ID="txtLastName" runat="server" MaxLength="50" CssClass="form-control form-control-sm" />
                <asp:Label ID="lblLNameErrorMsg" runat="server" Text="Required" CssClass="error" />
            </div>
            <div class="col-4 col-md-4" id="dvSuffix" runat="server">
                <asp:Label ID="lblSuffix" runat="server" Text="Suffix" CssClass="col-form-label" />
                <asp:DropDownList ID="ddlSuffix" runat="server" CssClass="form-control form-control-sm searchable" />
                <asp:Label ID="lblSuffixErrorMsg" runat="server" Text="Required" CssClass="error" />
            </div>
            <div class="col-4 col-md-4" id="dvBirthDate" runat="server">
                <asp:Label ID="lblBirthDate" runat="server" Text="Birth Date" CssClass="col-form-label" />
                <div class="input-group date datePicker" id="birthdate" data-target-input="nearest">
                    <asp:TextBox ID="txtBirthDate" placeholder="Birth Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#birthdate"></asp:TextBox>
                    <div class="input-group-append" data-target="#birthdate" data-toggle="datetimepicker">
                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                    </div>
                </div>
                <asp:Label ID="lblBirthErrorMsg" runat="server" Text="Required" CssClass="error" />
                <asp:Label ID="lblDOB1" runat="server" CssClass="error" />
            </div>
        </div>

        <div class="form-group row">
            <div class="col-4 col-md-4" id="dvGender" runat="server">
                <asp:Label ID="lblGender" runat="server" Text="Gender" CssClass="col-form-label" />
                <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-control form-control-sm searchable" />
                <asp:Label ID="lblGenderErrorMsg" runat="server" Text="Required" CssClass="error" />
            </div>
            <div class="col-4 col-md-4" id="dvOccupation" runat="server">
                <asp:Label ID="lblOccupation" runat="server" Text="Occupation" CssClass="col-form-label" />
                <asp:TextBox ID="txtOccupation" MaxLength="75" runat="server" CssClass="form-control form-control-sm" />
                <asp:Label ID="lblOccupationMsg" runat="server" Text="Required" CssClass="error" />
            </div>
        </div>
    </div>
</asp:Panel>
<script type="text/javascript" data-tag='EnrollmentScript'>
    $('#<%= txtBirthDate.ClientID %>').blur(function () {
        var today_date = new Date();
        var today_year = today_date.getFullYear();
        var today_month = today_date.getMonth();
        var today_day = today_date.getDate();

        var txtDobValue = document.getElementById('<%=txtBirthDate.ClientID%>').value;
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
    });

    $(document).ready(function () {
        if (document.getElementById('<%=txtBirthDate.ClientID%>').value != "") {
            var today_date = new Date();
            var today_year = today_date.getFullYear();
            var today_month = today_date.getMonth();
            var today_day = today_date.getDate();

            var txtDobValue = document.getElementById('<%=txtBirthDate.ClientID%>').value;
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
    });

    function SetIdentityGender(gender) {
        if (document.getElementById('<%= ddlGender.ClientID%>') != null) {
            var textToFind;
            if (gender.indexOf('Female') > -1 || gender.indexOf('F') > -1)
                textToFind = 'F';
            else
                textToFind = 'M';
            var dd = document.getElementById('<%= ddlGender.ClientID%>');
            for (var i = 0; i < dd.options.length; i++) {
                if (dd.options[i].value.indexOf(textToFind) > -1) {
                    dd.selectedIndex = i;
                    break;
                }
            }
        }
    }

    

    function processIdentity(filedata) {
        try {
            var lines = filedata.split(";");
            for (i in lines) {
                var keypair = lines[i].split("|");
                switch (keypair[0]) {
                    case "FNAME":
                        document.getElementById('<%= txtFirstName.ClientID %>').value = keypair[1];
                        if ($('#' + document.getElementById('<%= txtFirstName.ClientID%>').id).attr("onchange") != null ||
                            $('#' + document.getElementById('<%= txtFirstName.ClientID%>').id).attr("onchange") != 'undefined') {
                            $('#' + document.getElementById('<%= txtFirstName.ClientID%>').id).change();
                        }
                      
                        break;
                    case "LNAME":
                        document.getElementById('<%= txtLastName.ClientID%>').value = keypair[1];
                        if ($('#' + document.getElementById('<%= txtLastName.ClientID%>').id).attr("onchange") != null ||
                            $('#' + document.getElementById('<%= txtLastName.ClientID%>').id).attr("onchange") != 'undefined') {
                             $('#' + document.getElementById('<%= txtLastName.ClientID%>').id).change();
                         }
                        break;
                    case "MNAME":
                        if (document.getElementById('<%= txtMiddleName.ClientID%>') != null)
                            document.getElementById('<%= txtMiddleName.ClientID%>').value = keypair[1];
                        break;
                    case "DOB":
                        document.getElementById('<%= txtBirthDate.ClientID%>').value = keypair[1];
                        if ($('#' + document.getElementById('<%= txtBirthDate.ClientID%>').id).attr("onchange") != null ||
                            $('#' + document.getElementById('<%= txtBirthDate.ClientID%>').id).attr("onchange") != 'undefined') {
                             $('#' + document.getElementById('<%= txtBirthDate.ClientID%>').id).change();
                         }
                        break;
                    case "SEX":
                        SetIdentityGender(keypair[1]);
                        if ($('#' + document.getElementById('<%= ddlGender.ClientID%>').id).attr("onchange") != null ||
                            $('#' + document.getElementById('<%= ddlGender.ClientID%>').id).attr("onchange") != 'undefined') {
                             $('#' + document.getElementById('<%= ddlGender.ClientID%>').id).change();
                         }
                        break;
                }
            }
        }
        catch (e) {

        }
    }

    function ResetIdentityScan() {
        document.getElementById('<%= txtFirstName.ClientID %>').value = '';
        document.getElementById('<%= txtLastName.ClientID%>').value = '';
        document.getElementById('<%= txtMiddleName.ClientID%>').value = '';
        document.getElementById('<%= txtBirthDate.ClientID%>').value = '';
        document.getElementById('<%= ddlGender.ClientID%>').value = '-1';
        document.getElementById('<%= ddlSuffix.ClientID%>').value = '-1';
        document.getElementById('<%= ddlPrefix.ClientID%>').value = '-1';
        document.getElementById('<%=lblDOB1.ClientID%>').value = '';
    }
    function ResetIdentityDropdownScan() {
        document.getElementById('<%= ddlSuffix.ClientID%>').value = '-1';
        document.getElementById('<%= ddlPrefix.ClientID%>').value = '-1';
    }
</script>
