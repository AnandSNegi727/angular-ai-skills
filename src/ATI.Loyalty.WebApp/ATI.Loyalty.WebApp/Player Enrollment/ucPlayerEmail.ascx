<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerEmail.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerEmail" %>

<div class="card">
    <div class="card-header">
        <h5 class="card-title m-0">Email Address</h5>
        <div class="card-tools">
            <button type="button" class="btn btn-tool bg-danger" data-card-widget="Delete" id="btnDelete" runat="server" visible="false">
                <i class="fas fa-trash"></i>
            </button>
            <asp:HiddenField runat="server" ID="hdnControlId" />
        </div>
    </div>
    <div class="card-body">
        <asp:Panel ID="pnlAddress" runat="server">
            <asp:HiddenField runat="server" ID="hdnId" />

            <div class="form-group row">
                <div class="col-3 col-md-3" id="dvOptInPerferred" runat="server">
                    <asp:CheckBox ID="chkOptIn" runat="server" Text="Opt-In" Checked="true" />
                    <asp:RadioButton ID="rbtPerferred" runat="server" Text="Preferred" />
                </div>
                <div class="col-3 col-md-3">
                    <label class="col-form-label">Type</label>
                    <asp:DropDownList ID="ddlEmailType"  runat="server" CssClass="form-control form-control-sm searchable">
                    </asp:DropDownList>
                    <asp:Label ID="reqEmailType" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <label class="col-form-label">Email Address</label>
                    <asp:TextBox ID="txtEmailAddress" runat="server" MaxLength="320" CssClass="form-control form-control-sm"></asp:TextBox>
                    <asp:Label ID="reqEmailAddress" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <label class="col-form-label">Status</label>
                    <asp:DropDownList ID="ddlStatus"  runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                    </asp:DropDownList>
                    <asp:Label ID="reqStatus" Text="Required" runat="server" CssClass="error"></asp:Label>
                </div>
            </div>
        </asp:Panel>
    </div>
</div>

<script type="text/javascript" data-tag='EnrollmentScript'>

    var isChecked = true;
    $('#<%= rbtPerferred.ClientID %>').click(function () {
        $('#section').find('.divEmail').find('input:radio').prop('checked', false);
        $(this).prop('checked', true);
        isChecked = true;
    });

    // for Email Validation---------------------------------------------------------------------
    $('#<%=txtEmailAddress.ClientID %>').change(function () {
        var EmailText = $('#<%=txtEmailAddress.ClientID%>').val();
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if ($.trim(EmailText).length == 0) {
            return false;
        }
        if (validateEmail(EmailText)) {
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
            $('#<%=ddlStatus.ClientID%>').val("1");
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            return false;
        }
    });

    function validateEmail(sEmail) {
        // var filter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
        //   var filter = /^([\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))$/; 
        // var filter = /^[-0-9A-Za-z!#$%& '"*+/=?^_`{|}~.]+@[-0-9A-Za-z!#$%&'*+/=?^_`{|}~.]+/;
        // var filter = /^([\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\!#\$%&'\*\+/\=?\^`\{\|\}~a-zA-Z0-9_-]+@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))$/;
        // var filter = /"([\!@ #\$%&<>[\];()\"'\*\+\/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\!@ #\$%&<>[\];()\"'\*\+\/\=?\^`\{\|\}~a-zA-Z0-9_-]"@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))/;
        //  var filtermore = /"([\\!@ #\$%&:<>[\];,\.()\"'\*\+\/\=?\^`\{\|\}~a-zA-Z0-9_-]+[\.]?)*[\\!@ #\$%&:<>[\];,\.()\"'\*\+\/\=?\^`\{\|\}~a-zA-Z0-9_-]"@{1}((([0-9A-Za-z_-]+)([\.]{1}[0-9A-Za-z_-]+)*\.{1}([A-Za-z]){1,6})|(([0-9]{1,3}[\.]{1}){3}([0-9]{1,3}){1}))/;
        var filter = /(^((([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+(\.([a-z]|\d|[!#\$%&'\*\+\-\/=\?\^_`{\|}~]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])+)*)|((\x22)((((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(([\x01-\x08\x0b\x0c\x0e-\x1f\x7f]|\x21|[\x23-\x5b]|[\x5d-\x7e]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(\\([\x01-\x09\x0b\x0c\x0d-\x7f]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF]))))*(((\x20|\x09)*(\x0d\x0a))?(\x20|\x09)+)?(\x22)))@((([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|\d|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.)+(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])|(([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])([a-z]|\d|-|\.|_|~|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])*([a-z]|[\u00A0-\uD7FF\uF900-\uFDCF\uFDF0-\uFFEF])))\.?$)|(^[a-zA-Z0-9.!#$%&’*+\/=?^_`{|}~-]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$)|(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))/;
        //  if ((filter.test(sEmail)) || (filtermore.test(sEmail)))
        if ((filter.test(sEmail))) {
            var mySplitResult = sEmail.trim().substring(sEmail.indexOf("@") + 1);
            if ((mySplitResult.length > 63) || (sEmail.trim().length > 56) || sEmail.indexOf('..') > -1) {
                return false;
            }
            else
                return true;

        }
        else {
            return false;
        }
    }
    //----------------------------------------------------------------------------------------------------------------------


    $('#<%= btnDelete.ClientID%>').click(function () {
        if (confirm("Are you sure you want to delete Email?")) {
            var id = document.getElementById('<%=hdnId.ClientID%>').value;
            var controlId = document.getElementById('<%=hdnControlId.ClientID%>').value;
            parent.DeleteControl('Email', controlId, id);
            return false;
        }
        return false;

    });

    $('#<%=ddlStatus.ClientID %>').change(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();
        if (selectedStatus == 4) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPerferred.ClientID %>').prop('checked', false);
            $('#<%=txtEmailAddress.ClientID%>').val("");
        }
        else if (selectedStatus == 5) {
            $('#<%=chkOptIn.ClientID%>').prop('checked', false);
            $('#<%= rbtPerferred.ClientID %>').prop('checked', false);
        }
    });

    $('#<%= chkOptIn.ClientID %>').click(function () {
        var selectedStatus = $('#<%=ddlStatus.ClientID %>').val();

        if ($('#<%=chkOptIn.ClientID%>').prop('checked') == false && $('#<%=rbtPerferred.ClientID%>').prop('checked') == false) {
            $('#<%=ddlStatus.ClientID %>').val(0)
        }
        else if ($('#<%=chkOptIn.ClientID%>').prop('checked') == true || $('#<%=rbtPerferred.ClientID%>').prop('checked') == true) {
            $('#<%=ddlStatus.ClientID %>').val(2);
        }
    });

</script>
