<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerTelephone.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerTelephone" %>
<script src="JS/jquery.min.js" type="text/javascript"></script>

<div class="card">
    <div class="card-header">
        <h5 class="card-title m-0">Telephone</h5>
        <div class="card-tools">
            <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" visible="false" id="btnDelete" runat="server" onclick="return btnDeleteTelephoneClick(this);">
                <i class="fas fa-trash"></i>
            </button>
            <asp:HiddenField runat="server" ID="hdnControlId" />
        </div>
    </div>
    <div class="card-body">
        <asp:Panel ID="pnlPlayerTelephone" runat="server">
            <asp:HiddenField runat="server" ID="hdnId" />

            <div class="form-group row">
                <div class="col-3 col-md-3">
                    <asp:CheckBox ID="chkOptIn" runat="server" Text="Opt-In" Checked="true" />
                    <asp:RadioButton ID="rbtPreferred" runat="server" Text="Preferred" GroupName="optionSetTelephone"/>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblType" CssClass="col-form-label" runat="server" Text="Type"></asp:Label>
                    <asp:DropDownList ID="ddlType"  runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                    <asp:Label ID="reqType" Text="Required" runat="server" Visible="false" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblTelephoneNumber" CssClass="col-form-label" runat="server" Text="Telephone Number"></asp:Label>
                    <asp:TextBox ID="txtTelephoneNumber"  runat="server" MaxLength="14" CssClass="form-control form-control-sm"></asp:TextBox>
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
    $(document).ready(function () {
        var phones = [{ "mask": "(###) ###-####" }];
    $('#<%=txtTelephoneNumber.ClientID%>').inputmask({
                mask: phones,
                greedy: false,
                definitions: { '#': { validator: "[0-9]", cardinality: 1 } }
            });        
    });
    var isChecked = true;
    $('#<%= rbtPreferred.ClientID %>').click(function () {
        $('#section').find('.divTelephone').find('input:radio').prop('checked', false);
        $(this).prop('checked', true);
        isChecked = true;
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
                $('#<%=ddlStatus.ClientID%>').val("-1");
                $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            }
            return true;
        }
        else {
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


    function btnDeleteTelephoneClick(btn) {
        if (confirm("Are you sure you want to delete Phone?")) {
            var card = btn.closest(".card");
            var id = card.querySelector("input[id$='_hdnId']").value;
            var controlId = card.querySelector("input[id$='_hdnControlId']").value;
            parent.DeleteControl('Telephone', controlId, id);
            return false;
        }
        return false;
    }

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

</script>
