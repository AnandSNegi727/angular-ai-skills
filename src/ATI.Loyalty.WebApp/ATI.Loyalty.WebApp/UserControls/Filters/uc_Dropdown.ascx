<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_Dropdown.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.Filters.uc_Dropdown" %>

<style type="text/css">
    .multiselect.dropdown-toggle {
        text-align: left !important;
    }

        .multiselect.dropdown-toggle::after {
            content: none;
        }

    .multiselect-container {
        width: 100%;
        z-index: 9999;
    }

    .custom-select {
        height: auto;
        padding: 0.200rem 0.50rem .200rem .75rem;
        color: inherit;
        box-shadow: none;
    }
</style>
<style type="text/css">
    .form-control-sm-width {
        width: 50%;
    }
</style>
<script type="text/javascript">  
    $(document).ready(function () {
        var allSelected = <%= IsAllOptionSelected.ToString().ToLower() %>;
        <% if (FilterInfo.Attributes.ContainsKey(ATI.Loyalty.Common.Shared.ReportAttribute.IsDropdown) == false)
    {
        if (FilterInfo.Attributes.ContainsKey(ATI.Loyalty.Common.Shared.ReportAttribute.IsMandatory) == false)
        {%>

        $('#<%= lstTransactionType.ClientID %>').multiselect({
            includeSelectAllOption: true,
            nonSelectedText: '<%= Initialval.Value %>',
            selectAllText: "All",
            enableFiltering: true,
            buttonWidth: '50%',
            maxHeight: 350,
            dropRight: true,
            enableCaseInsensitiveFiltering: true,
            onSelectAll: function () {
                allSelected = true;
            },
            onChange: function () {
                allSelected = false;
            }
        });
        if ($("#<%= lstTransactionType.ClientID %> > option:selected").length == $("#<%= lstTransactionType.ClientID %> > option").length || $("#<%= lstTransactionType.ClientID %> > option:selected").length == 0) {
            $('#<%= lstTransactionType.ClientID %>').multiselect('selectAll');
            allSelected = true;
        }
        <%}
    else
    {
        if (Convert.ToBoolean(FilterInfo.Attributes[ATI.Loyalty.Common.Shared.ReportAttribute.IsMandatory]))
        {
        %> 
        $('#<%= lstTransactionType.ClientID %>').multiselect({
            includeSelectAllOption: true,
            nonSelectedText: '<%= Initialval.Value %>',
            selectAllText: "All",
            enableFiltering: true,
            buttonWidth: '50%',
            maxHeight: 350,
            dropRight: true,
            enableCaseInsensitiveFiltering: true,
            onSelectAll: function () {
                allSelected = true;
            },
            onChange: function () {
                allSelected = false;
            }
        });
        if ($("#<%= lstTransactionType.ClientID %> > option:selected").length == $("#<%= lstTransactionType.ClientID %> > option").length || $("#<%= lstTransactionType.ClientID %> > option:selected").length == 0) {
            $('#<%= lstTransactionType.ClientID %>').multiselect('selectAll');
            allSelected = true;
        }
         <%}
    else
    {%>
        $('#<%= lstTransactionType.ClientID %>').multiselect({
            includeSelectAllOption: true,
            nonSelectedText: '<%= Initialval.Value %>',
            selectAllText: "All",
            enableFiltering: true,
            buttonWidth: '50%',
            maxHeight: 350,
            dropRight: true,
            enableCaseInsensitiveFiltering: true,
            onSelectAll: function () {
                allSelected = true;
            },
            onChange: function () {
                allSelected = false;
            }
        });
        if ($("#<%= lstTransactionType.ClientID %> > option:selected").length == $("#<%= lstTransactionType.ClientID %> > option").length || $("#<%= lstTransactionType.ClientID %> > option:selected").length == 0) {
            $('#<%= lstTransactionType.ClientID %>').multiselect('selectAll');
            allSelected = true;
        }
            <%}
        }
    }%>
        $('#uc_Dropdown_divMain<%= FilterInfo.ParameterName %>').show();

        getControlValue();
        $("#<%= ReqDropDown.ClientID %>").hide();
        $("#<%= ReqStatus.ClientID %>").hide();
        var itemsTransaction = []; var itemsTransactionAll = []; var itemsStatus = []; var itemsStatusAll = [];
        $('#<%= lstTransactionType.ClientID %>').change(function () {
            getControlValue();
            IsMandatory();
        });
        $('#<%= ddlStatus.ClientID %>').change(function () {
            getControlValue();
            IsMandatory();
        });
        function getControlValue() {
            if ($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val() != "") {
                items = JSON.parse($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val());
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>_OnAllSelected'; });
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>_selected'; });
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>'; });
            }
            itemsTransaction = $("#<%= lstTransactionType.ClientID %> > option:selected").map(function () {
                var opt = {};
                opt['Key'] = $(this).val();
                opt['value'] = $(this).text();
                opt['type'] = '<%= FilterInfo.ParameterName %>_selected';
                return opt;
            }).get();
            itemsTransactionAll = $("#<%= lstTransactionType.ClientID %> > option").map(function () {
                var opt = {};
                opt['Key'] = $(this).val();
                opt['value'] = $(this).text();
                opt['type'] = '<%= FilterInfo.ParameterName %>';
                return opt;
            }).get();
            itemsStatus = $("#<%= ddlStatus.ClientID %> > option:selected").map(function () {
                var opt = {};
                opt['Key'] = $(this).val();
                opt['value'] = $(this).text();
                opt['type'] = '<%= FilterInfo.ParameterName %>_selected';
                return opt;
            }).get();
            itemsStatusAll = $("#<%= ddlStatus.ClientID %> > option").map(function () {
                var opt = {};
                opt['Key'] = $(this).val();
                opt['value'] = $(this).text();
                opt['type'] = '<%= FilterInfo.ParameterName %>';
                return opt;
            }).get();
            if (allSelected && itemsTransaction.length > 1) {
                itemsTransaction = itemsTransaction.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>_OnAllSelected'; });
                itemsTransaction.push({ Key: allSelected, value: allSelected, type: '<%= FilterInfo.ParameterName %>_OnAllSelected' });
            }
            else {
                itemsTransaction = itemsTransaction.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>_OnAllSelected'; });
            }
            items = items.concat(itemsTransaction);
            items = items.concat(itemsTransactionAll);
            items = items.concat(itemsStatus);
            items = items.concat(itemsStatusAll);
            $("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val(JSON.stringify(items));
        }
        <%if (Initialval.Value == "Select One")
    {%>
        getControlValue();
        IsMandatory();
        <%}%>
        function IsMandatory() {
            if ('<%= Initialval.Value %>' == "Select One" && itemsTransactionAll.filter(function (item) { return item.type === '<%= FilterInfo.ParameterName %>'; }).length > 0) {
                if (itemsTransaction.length > 0) {

                    $("#<%= ReqDropDown.ClientID %>").hide();
                    manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', true);
                    return true;
                }
                else {

                    $("#<%= ReqDropDown.ClientID %>").show();
                    manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
                    return false;
                }
            }
            if ('<%= Initialval.Value %>' == "Select One" && itemsStatusAll.filter(function (item) { return item.type === '<%= FilterInfo.ParameterName %>'; }).length > 0) {

                if ($("#<%= ddlStatus.ClientID %>").val() != "0") {

                    $("#<%= ReqStatus.ClientID %>").hide();
                    manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', true);
                    return true;
                }
                else {

                    $("#<%= ReqStatus.ClientID %>").show();
                    manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
                    return false;
                }
            }
        }
    });
</script>
<div class="col-6 col-md-6">
    <div class="form-group">
        <asp:Label ID="lblParamName" runat="server"></asp:Label>
        <asp:RequiredFieldValidator ID="ReqStatus" EnableClientScript="true" runat="server" Display="Dynamic" Enabled="false"
            ControlToValidate="ddlStatus" CssClass="ErrorMsg"
            ErrorMessage="Select a bucket to generate the Report." InitialValue="0"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="ReqDropDown" EnableClientScript="true" ControlToValidate="lstTransactionType" InitialValue="" Display="Dynamic" runat="server" Enabled="false" ErrorMessage="<%$Resources:PleaseSelectAtleastOneItem %>"></asp:RequiredFieldValidator>
        <div id="uc_Dropdown_divMain<%= FilterInfo.ParameterName %>" style="display: none;">
            <asp:ListBox ID="lstTransactionType" Visible="false" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" runat="server" SelectionMode="Multiple"></asp:ListBox>
            <asp:DropDownList ID="ddlStatus" Visible="false" runat="server" CssClass="form-control form-control-sm form-control-sm-width">
            </asp:DropDownList>
            <asp:HiddenField ID="Initialval" runat="server" />
        </div>
    </div>
</div>
