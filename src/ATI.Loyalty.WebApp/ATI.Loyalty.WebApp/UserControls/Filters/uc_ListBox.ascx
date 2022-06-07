<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ListBox.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.Filters.uc_ListBox" %>
<script type="text/javascript">  
    $(document).ready(function () {
        validateListBox<%= FilterInfo.ParameterName %>();
        function validateListBox<%= FilterInfo.ParameterName %>() {
            var count = $('#<%=lstShared.ClientID%> option').length;
            if (count == 0) {
                $('#<%= messageDiv.ClientID %>').css("display", "block");
                    $('#<%= lblEBMessage.ClientID %>').css("color", "red");
                    $('#<%= lblEBMessage.ClientID %>').text("Please select at least one Property.");

                    manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', false);
                    return false;
                }
                else {
                    $('#<%= messageDiv.ClientID %>').css("display", "none");
                    $('#<%= lblEBMessage.ClientID %>').text("");

                    manageErrorByJSON('<%= FilterInfo.ParameterName %>Error', true);
                return true;
            }
        }
        function disabledEnabledBtn<%= FilterInfo.ParameterName %>() {
            if ($('#<% = txtNotShared.ClientID %>').val() != '' || $('#<% = txtTypeShared.ClientID %>').val() != '') {
                $("#btnAddAll<%= FilterInfo.ParameterName %>").attr("class", "btn disabled");
                $("#btnRemoveAll<%= FilterInfo.ParameterName %>").attr("class", "btn disabled");
            }
            else {
                $("#btnAddAll<%= FilterInfo.ParameterName %>").attr("class", "btn");
                $("#btnRemoveAll<%= FilterInfo.ParameterName %>").attr("class", "btn");
            }
        }
        getControlValue<%= FilterInfo.ParameterName %>();
        $('#<% = txtNotShared.ClientID %>').change(function () {
            disabledEnabledBtn<%= FilterInfo.ParameterName %>();
        });
        $('#<% = txtTypeShared.ClientID %>').change(function () {
            disabledEnabledBtn<%= FilterInfo.ParameterName %>();
        });
        $('#<% = txtNotShared.ClientID %>').keyup(function () {
            disabledEnabledBtn<%= FilterInfo.ParameterName %>();
            var valThis = $(this).val();
            $('#<%=lstNotShared.ClientID%> > option').each(function () {
                var text = $(this).text().toLowerCase();
                (text.indexOf(valThis) == 0) ? $(this).show() : $(this).hide();
            });
        });
        $('#<% = txtTypeShared.ClientID %>').keyup(function () {
            disabledEnabledBtn<%= FilterInfo.ParameterName %>();
            var valThis = $(this).val();
            $('#<%=lstShared.ClientID%> > option').each(function () {
                var text = $(this).text().toLowerCase();
                (text.indexOf(valThis) == 0) ? $(this).show() : $(this).hide();
            });
        });
        $("#btnAdd<%= FilterInfo.ParameterName %>").click(
            function (e) {
                $('#<%=lstNotShared.ClientID%> > option:selected').appendTo('#<%=lstShared.ClientID%>');
                e.preventDefault();
                $('#<% = txtNotShared.ClientID %>').val('');
                getControlValue<%= FilterInfo.ParameterName %>();
                $('#<%=lstNotShared.ClientID%> > option').each(function () {
                    $(this).show();
                });
                validateListBox<%= FilterInfo.ParameterName %>();
            });
        $("#btnAddAll<%= FilterInfo.ParameterName %>").click(
            function (e) {
                $("#<%=lstNotShared.ClientID%> > option").prop("style", "block").appendTo('#<%=lstShared.ClientID%>');
                e.preventDefault();
                $('#<% = txtNotShared.ClientID %>').val('');
                getControlValue<%= FilterInfo.ParameterName %>();
                $('#<%=lstNotShared.ClientID%> > option').each(function () {
                    $(this).show();
                });
                validateListBox<%= FilterInfo.ParameterName %>();
            });
        $("#btnRemove<%= FilterInfo.ParameterName %>").click(
            function (e) {
                $('#<%=lstShared.ClientID%> > option:selected').appendTo('#<%=lstNotShared.ClientID%>');
                e.preventDefault();
                $('#<% = txtTypeShared.ClientID %>').val('');
                getControlValue<%= FilterInfo.ParameterName %>();
                $('#<%=lstShared.ClientID%> > option').each(function () {
                    $(this).show();
                });
                validateListBox<%= FilterInfo.ParameterName %>();
            });
        $("#btnRemoveAll<%= FilterInfo.ParameterName %>").click(
            function (e) {
                $('#<%=lstShared.ClientID%> > option').appendTo('#<%=lstNotShared.ClientID%>');
                e.preventDefault();
                $('#<% = txtTypeShared.ClientID %>').val('');
                getControlValue<%= FilterInfo.ParameterName %>();
                $('#<%=lstShared.ClientID%> > option').each(function () {
                    $(this).show();
                });
                validateListBox<%= FilterInfo.ParameterName %>();
            });


        function getControlValue<%= FilterInfo.ParameterName %>() {
            disabledEnabledBtn<%= FilterInfo.ParameterName %>();
            if ($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val() != "") {
                items = JSON.parse($("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val());
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>Shared'; });
                items = items.filter(function (item) { return item.type !== '<%= FilterInfo.ParameterName %>NonShared'; });
            }
            var itemsShared = $("#<%=lstShared.ClientID%> > option").map(function () {
                var opt = {};
                opt['Key'] = $(this).val();
                opt['value'] = $(this).text();
                opt['type'] = '<%= FilterInfo.ParameterName %>Shared';
                return opt;
            }).get();
            var itemsNonShared = $("#<%=lstNotShared.ClientID%> > option").map(function () {
                var opt = {};
                opt['Key'] = $(this).val();
                opt['value'] = $(this).text();
                opt['type'] = '<%= FilterInfo.ParameterName %>NonShared';
                return opt;
            }).get();
            items = items.concat(itemsShared);
            items = items.concat(itemsNonShared);
            $("#<%=this.Parent.FindControl("hdnTransactionType").ClientID%>").val(JSON.stringify(items));
            $("#<%=lstShared.ClientID%>").find("option").attr("selected", false);
            $("#<%=lstNotShared.ClientID%>").find("option").attr("selected", false);
        }
    });
</script>
<style>
    .pt-4 {
        padding-top: 3.0rem !important;
    }

    .form-group-margin {
        margin-bottom: 0rem;
    }
</style>
<div class="col-12 col-md-12">
    <div id="dvShare" class="form-group row" runat="server">
        <div class="col-5 col-md-5">
            <asp:Label ID="lblParamName" runat="server"></asp:Label>
            <asp:TextBox ID="txtNotShared" MaxLength="80" runat="server" placeholder="<%$ Resources: SearchText %>" CssClass="form-control form-control-sm"></asp:TextBox>
            <asp:ListBox ID="lstNotShared" runat="server" SelectionMode="Multiple" placeholder="<%$ Resources: SearchText %>" Style="height: 200px;" CssClass="form-control form-control-sm"></asp:ListBox>
        </div>
        <div class="col-2 col-md-2 pt-4">
            <div class="form-group text-center">
                <a id="btnAdd<%= FilterInfo.ParameterName %>" class="btn btn-sm"><i class="fa fa-2x fa-angle-right text-info"></i></a>
            </div>
            <div class="form-group text-center">
                <a id="btnAddAll<%= FilterInfo.ParameterName %>" class="btn"><i class="fa fa-2x fa-angle-double-right text-info"></i></a>
            </div>
            <div class="form-group text-center">
                <a id="btnRemoveAll<%= FilterInfo.ParameterName %>" class="btn"><i class="fa fa-2x fa-angle-double-left text-info"></i></a>
            </div>
            <div class="form-group text-center form-group-margin">
                <a id="btnRemove<%= FilterInfo.ParameterName %>" class="btn"><i class="fa fa-2x fa-angle-left text-info"></i></a>
            </div>
        </div>
        <div class="col-5 col-md-5">
            <span>Selected</span>
            <asp:Label ID="lblselected" runat="server"></asp:Label>
            <asp:TextBox ID="txtTypeShared" TextMode="Search" onkeyup="SharedSearchList()" onsearch="SharedSearchList()" MaxLength="80"
                runat="server" placeholder="<%$ Resources: SearchText %>" CssClass="form-control form-control-sm"></asp:TextBox>
            <asp:ListBox ID="lstShared" runat="server" SelectionMode="Multiple" Style="height: 200px;" CssClass="form-control form-control-sm"></asp:ListBox>
        </div>
    </div>
    <div class="col-12 col-md-12" id="messageDiv" runat="server" style="display: none;">
        <div class="row form-group">
            <div class="col-12 col-md-12 text-center">
                <asp:Label ID="lblEBMessage" Display="Dynamic" runat="server" Text=""></asp:Label>
            </div>
        </div>
    </div>
</div>
