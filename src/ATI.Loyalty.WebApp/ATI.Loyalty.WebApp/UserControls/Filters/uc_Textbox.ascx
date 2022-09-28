<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_Textbox.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.Filters.uc_Textbox" %>
<style type="text/css">
    .form-control-sm-width {
        width: 50%;
    }
</style>
<script>
    function validateTextBox<%= FilterInfo.ParameterName %>(object, validatorControl) {
        var regex = new RegExp('<%=ValidationExpression%>');
        if (regex.test($(object).val())) {

            $(validatorControl).hide();
            manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', true);
            return true;
        }
        else {
            if ($(object).val() == "") {

                $(validatorControl).hide();
                manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', true);
                return true;
            }
            else {

                $(validatorControl).show();
                manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
                return false;
            }
        }
    }
    $(function () {
        getControlValue();
        $('#<%= txtIds.ClientID %>').change(function () {
            getControlValue();
            if (validateTextBox<%= FilterInfo.ParameterName %>(this, $("#<%=RegularExpressionValidator1.ClientID%>"))) {
                validate.ListBox();
            }
        });

        $('#<%= txtPrize.ClientID %>').change(function () {
            getControlValue();
        });
        $('#<%= txtRange.ClientID %>').change(function () {
            handleChange(this);
            getControlValue();
            if (validateTextBox<%= FilterInfo.ParameterName %>(this, $("#<%=RegularExpressionValidator2.ClientID%>"))) {
                validate.ListBox();
            }
        });
        $('#<%= txtNumeric.ClientID %>').change(function () {
            getControlValue();
        });
        function getControlValue() {
            if ($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val() != "") {
                items = JSON.parse($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val());
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>'; });
            }
            var itemId = {};
            itemId['Key'] = '#<%= txtIds.ClientID %>';
            itemId['value'] = $('#<%= txtIds.ClientID %>').val();
            itemId['type'] = '<%= FilterInfo.ParameterName %>';
            var itemPrize = {};
            itemPrize['Key'] = '#<%= txtPrize.ClientID %>';
            itemPrize['value'] = $('#<%= txtPrize.ClientID %>').val();
            itemPrize['type'] = '<%= FilterInfo.ParameterName %>';
            var itemRange = {};
            itemRange['Key'] = '#<%= txtRange.ClientID %>';
            itemRange['value'] = $('#<%= txtRange.ClientID %>').val();
            itemRange['type'] = '<%= FilterInfo.ParameterName %>';
            var itemNumeric = {};
            itemNumeric['Key'] = '#<%= txtNumeric.ClientID %>';
            itemNumeric['value'] = $('#<%= txtNumeric.ClientID %>').val();
            itemNumeric['type'] = '<%= FilterInfo.ParameterName %>';

            items = items.concat(itemId);
            items = items.concat(itemPrize);
            items = items.concat(itemRange);
            items = items.concat(itemNumeric);
            $("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val(JSON.stringify(items));
        }
    });
</script>
<div class="col- col-md-6">
    <div class="form-group">
        <asp:Label ID="lblParamName" runat="server"></asp:Label>
        <asp:RequiredFieldValidator ID="ReqtxtIds" EnableClientScript="true" runat="server" Display="Dynamic" Enabled="false"
            ControlToValidate="txtIds" CssClass="ErrorMsg"
            ErrorMessage="<%$Resources:RequiredTextBoxErrorMessage %>"></asp:RequiredFieldValidator>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtIds"
            ValidationExpression="<%$Resources:RegExAlphaNumeric %>" ErrorMessage="<%$Resources:EnterValidCharacters %>" />
        <asp:TextBox ID="txtIds" CssClass="form-control form-control-sm form-control-sm-width" Visible="false" runat="server"  onkeypress="return allowOnlyAlphaNumeric(this,event)" ToolTip="<%$Resources:ToolTipCommaSeparated %>"></asp:TextBox>
        <asp:TextBox ID="txtPrize" CssClass="form-control form-control-sm form-control-sm-width" Visible="false" Text="" runat="server"></asp:TextBox>

        <asp:TextBox ID="txtRange" CssClass="form-control form-control-sm form-control-sm-width" Visible="false" onkeypress="return onlyNumbers(event)" onchange="handleChange(this);" Text="" runat="server"></asp:TextBox>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtNumeric"
            ValidationExpression="<%$Resources:RegExNumbers %>" ErrorMessage="<%$Resources:EnterValidNumbers %>" />
        <asp:TextBox ID="txtNumeric" CssClass="form-control form-control-sm form-control-sm-width" Visible="false" onkeypress="return allowOnlyNumeric(this,event)" Text="" runat="server"></asp:TextBox>
        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Display="Dynamic" ControlToValidate="txtRange" ForeColor="Red"
            ValidationExpression="^[0-9]*$" ErrorMessage="<%$Resources:EnterValidPercentage %>" />
    </div>
</div>
