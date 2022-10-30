<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerSMS.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerSMS" %>

<div class="card">
    <div class="card-header">
        <h5 class="card-title m-0">SMS</h5>
        <div class="card-tools">
            <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" id="btnDelete" runat="server" visible="false">
                <i class="fas fa-trash"></i>
            </button>
            <asp:HiddenField runat="server" ID="hdnControlId" />
        </div>
    </div>
    <div class="card-body">
        <asp:Panel ID="pnlSms" runat="server">
            <asp:HiddenField runat="server" ID="hdnId" />
            <div class="form-group row">
                <div class="col-3 col-md-3">
                    <asp:CheckBox ID="chkOptIn" runat="server" Text="Opt-In" Checked="true" />
                    <asp:RadioButton ID="rbtPreferred" runat="server" Text="Preferred" GroupName="optionSetSMS" />
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblType" runat="server" Text="Type" CssClass="col-form-label"></asp:Label>
                    <asp:DropDownList ID="ddlSMSType" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                    <asp:Label ID="lblreqSmsType" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblSMS" runat="server" Text="Account" CssClass="col-form-label"></asp:Label>
                    <asp:TextBox ID="txtSMS" runat="server" MaxLength="13" CssClass="form-control form-control-sm"></asp:TextBox>
                    <asp:Label ID="lblreqAccount" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblStatus" runat="server" Text="Status"></asp:Label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>

<script type="text/javascript" data-tag='EnrollmentScript'>
    var isChecked = true;
    $('#<%= rbtPreferred.ClientID %>').click(function () {
        $('#section').find('.divSMS').find('input:radio').prop('checked', false);
        $(this).prop('checked', true);
        isChecked = true;
    });

    $('#<%= btnDelete.ClientID%>').one('click', function () {
        if (confirm("Are you sure you want to delete SMS?")) {
            var id = document.getElementById('<%=hdnId.ClientID%>').value;
            var controlId = document.getElementById('<%=hdnControlId.ClientID%>').value;
            parent.DeleteControl('SMS', controlId, id);
            return false;
        }
        return false;
    });

    $('#<%=ddlStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if (selectedStatus == 4) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPreferred.ClientID %>').prop('checked', false);
            $('#<%=txtSMS.ClientID%>').val("");
        }
        else if (selectedStatus == 5) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPreferred.ClientID %>').prop('checked', false);
        }
    });

    $('#<%= chkOptIn.ClientID %>').click(function () {

        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();

        if ($('#<%=chkOptIn.ClientID%>').prop('checked') == false && $('#<%=rbtPreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
        }
        else if ($('#<%=chkOptIn.ClientID%>').prop('checked') == true || $('#<%=rbtPreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
        }
    });

    $('#<%=txtSMS.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        var SMSText = $('#<%=txtSMS.ClientID%>').val();
        if ($.trim(SMSText).length == 0) {
            return false;
        }
        if (validatePhone(SMSText)) {
            if (selectedStatus == 2) {
                $('#<%=ddlStatus.ClientID%>').val("2");
                $('#<%=chkOptIn.ClientID%>').prop('checked', true);
            }
            else if (selectedStatus == 5) {
                $('#<%=ddlStatus.ClientID%>').val("5");
                $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            }
            else if (selectedStatus == 4) {
                $('#<%=ddlStatus.ClientID%>').val("0");
                $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            }
            return true;
        }
        else {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            return false;
        }
    });

    function validatePhone(sSMS) {
        var filter = /[^0-9\.]/;
        if (filter.test(sSMS)) {
            return true;
        }
        else {
            return false;
        }
    }

</script>
