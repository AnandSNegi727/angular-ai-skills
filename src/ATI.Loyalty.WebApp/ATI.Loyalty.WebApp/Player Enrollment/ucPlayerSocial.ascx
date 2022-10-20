<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerSocial.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerSocial" %>
<script src="JS/jquery.min.js" type="text/javascript"></script>

<div class="card">
    <div class="card-header">
        <h5 class="card-title m-0">Social Network</h5>
        <div class="card-tools">
            <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" id="btnDelete" runat="server" visible="false">
                <i class="fas fa-trash"></i>
            </button>
            <asp:HiddenField runat="server" ID="hdnControlId" />
        </div>
    </div>
    <div class="card-body">
        <asp:Panel ID="pnlSocial" runat="server">
            <asp:HiddenField runat="server" ID="hdnId" />
            <div class="form-group row">
                <div class="col-3 col-md-3">
                    <asp:CheckBox ID="chkOptIn" runat="server" Text="Opt-In" Checked="true" />
                    <asp:RadioButton ID="rbtPreferred" runat="server" Text="Preferred" GroupName="optionSetSocial" />
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblType" CssClass="col-form-label" runat="server" Text="Type"></asp:Label>
                    <asp:DropDownList ID="ddlSocialType"  runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                    <asp:Label ID="lblreqSocailType" Text="Required" runat="server" CssClass="error" Visible="false"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label CssClass="col-form-label" ID="lblSocialAccount" runat="server" Text="Account"></asp:Label>
                    <asp:TextBox ID="txtSocialAccount"  MaxLength="32" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                    <asp:Label ID="lblreqAccount" Text="Required" runat="server" CssClass="error" Visible="false"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblSocialstatus" runat="server" Text="Status" CssClass="col-form-label"></asp:Label>
                    <asp:DropDownList ID="ddlStatus"  runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>

<script src="../JS/jquery.min.js"></script>
<script type="text/javascript" data-tag='EnrollmentScript'>
    var isChecked = true;
    $('#<%= rbtPreferred.ClientID %>').click(function () {
        $('#section').find('.divSocial').find('input:radio').prop('checked', false);
        $(this).prop('checked', true);
        isChecked = true;
    });

    $('#<%= btnDelete.ClientID%>').click(function () {
        if (confirm("Are you sure you want to delete Social?")) {
            var id = document.getElementById('<%=hdnId.ClientID%>').value;
            var controlId = document.getElementById('<%=hdnControlId.ClientID%>').value;
            parent.DeleteControl('Social', controlId, id);
            return false;
        }
        return false;
    });

    $('#<%=ddlStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if (selectedStatus == 4) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPreferred.ClientID %>').prop('checked',false)
            $('#<%=txtSocialAccount.ClientID%>').val("");
        }
        else if (selectedStatus == 5) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPreferred.ClientID %>').prop('checked', false)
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

    $('#<%=txtSocialAccount.ClientID %>').change(function () {
        var SocialText = $('#<%=txtSocialAccount.ClientID%>').val();
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($.trim(SocialText).length == 0) {
            return false;
        }
        else {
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

    });
</script>
