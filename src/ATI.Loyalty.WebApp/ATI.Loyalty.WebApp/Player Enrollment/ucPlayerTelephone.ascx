<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerTelephone.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerTelephone" %>
<script src="JS/jquery.min.js" type="text/javascript"></script>

<div class="card">
    <div class="card-header">
        <h5 class="card-title m-0">Telephone</h5>
        <div class="card-tools">
            <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" id="btnDelete" runat="server" visible="false">
                <i class="fas fa-trash"></i>
            </button>
            <asp:HiddenField runat="server" ID="hdnControlId" />
        </div>
    </div>
    <div class="card-body">
        <asp:Panel ID="pnlPlayerIdentification" runat="server">
            <asp:HiddenField runat="server" ID="hdnId" />
            <div class="form-group row">
                <div class="col-3 col-md-3">
                    <asp:CheckBox ID="chkOptIn" runat="server" Text="Opt-In" Checked="true" />
                    <asp:RadioButton ID="rbtPreferred" runat="server" Text="Preferred" GroupName="optionSetTelephone" />
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblType" CssClass="col-form-label" runat="server" Text="Type"></asp:Label>
                    <asp:DropDownList ID="ddlType"  runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                    <asp:Label ID="reqType" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblTelephoneNumber" CssClass="col-form-label" runat="server" Text="Telephone Number"></asp:Label>
                    <asp:TextBox ID="txtTelephoneNumber"  runat="server" MaxLength="13" CssClass="form-control form-control-sm"></asp:TextBox>
                    <asp:Label ID="reqTelephoneNumber" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblStatus" CssClass="col-form-label" runat="server" Text="Status"></asp:Label>
                    <asp:DropDownList ID="ddlStatus"  runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    <asp:Label ID="reqStatus" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>

<script type="text/javascript" data-tag='EnrollmentScript'>

    var isChecked = true;
    $('#<%= rbtPreferred.ClientID %>').click(function () {
        $('#section').find('.divTelephone').find('input:radio').prop('checked', false);
        $(this).prop('checked', true);
        isChecked = true;
        if ($('#<%=chkOptIn.ClientID%>').prop('checked') == false && $('#<%=rbtPreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
        }
        else if ($('#<%=chkOptIn.ClientID%>').prop('checked') == true || $('#<%=rbtPreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
        }
    });

    // for telephone Validation---------------------------------------------------------------------
    $('#<%=txtTelephoneNumber.ClientID %>').change(function () {
        var TelephoneText = $('#<%=txtTelephoneNumber.ClientID%>').val();
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($.trim(TelephoneText).length == 0) {
            return false;
        }
        if (validatePhone(TelephoneText)) {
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

    function validatePhone(sPhone) {
        var filter = /[^0-9\.]/;
        if (filter.test(sPhone)) {
            return true;
        }
        else {
            return false;
        }
    }

    $('#<%= btnDelete.ClientID%>').click(function () {
        if (confirm("Are you sure you want to delete Phone?")) {
            var id = document.getElementById('<%=hdnId.ClientID%>').value;
            var controlId = document.getElementById('<%=hdnControlId.ClientID%>').value;
            parent.DeleteControl('Telephone', controlId, id);
            return false;
        }
        return false;
    });



    $('#<%=ddlStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if (selectedStatus == 4) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPreferred.ClientID %>').prop('checked', false);
            $('#<%=txtTelephoneNumber.ClientID%>').val("");
        }
        else if (selectedStatus == 5) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPreferred.ClientID %>').prop('checked', false);
        }
    });

    $('#<%= chkOptIn.ClientID %>').click(function () {
        if ($('#<%=chkOptIn.ClientID%>').prop('checked') == false && $('#<%=rbtPreferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
        }
        else if ($('#<%=chkOptIn.ClientID%>').prop('checked') == true || $('#<%=rbtPreferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
        }
    });

</script>
