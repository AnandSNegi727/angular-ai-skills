<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageRewardsRuleList.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageRewardsRuleList" %>

<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.LayoutControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
        .igdw_BodyEdgeRight {
            width: 0px;
            border-left: solid 1px #666666;
        }

        .igdw_BodyEdgeLeft {
            width: 0px;
            border-left: solid 1px #666666;
        }

        .igdw_BodyContent {
            height: 166px !important;
            border-bottom: solid 1px #666666;
        }

        .igdw_HeaderCornerLeft {
            width: 0px;
        }

        .igdw_HeaderCornerRight {
            width: 1px;
        }

        .hideMyRow {
            display: none;
        }

        .InactiveButton {
            cursor: not-allowed !important;
            background-color: grey !important;
        }
    </style>
    <script type="text/javascript">
        function LaunchRewardRuleListPopUp(title) {
            $("#divRewardRuleListPopup .modal-title").html(title);
            $("#divRewardRuleListPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        $(document).ready(function () {
            $("body").on("click", ".close", function (e) {
                RefreshUrl();
            });
        });

        function RefreshUrl() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:HiddenField ID="hidSourceID" runat="server" />
    <asp:HiddenField ID="hidTargetID" runat="server" />

    <div class="row">
        <ul class="card-title nav nav-pills ml-auto p-2">
            <li class="nav-item">
                <asp:LinkButton ID="btnActive" runat="server" CssClass="nav-link" Text="Active" OnClick="btnActive_Click" />
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="btnPendingApproval" runat="server" CssClass="nav-link" Text="Awaiting Approval" OnClick="btnPendingApproval_Click" />
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="btnInDevelopment" runat="server" CssClass="nav-link" Text="In Development" OnClick="btnInDevelopment_Click" />
            </li>
            <li class="nav-item">
                <asp:LinkButton ID="btnInactive" runat="server" CssClass="nav-link" Text="Inactive" OnClick="btnInactive_Click" />
            </li>
        </ul>

        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Rewards Rule</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel runat="server" ID="UpdPnlRwrdRule">
                    <ContentTemplate>
                        <div class="card-body">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools mb-2">
                                        <asp:LinkButton ID="btnAddRewardsRule" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Comp Item" OnClick="btnAddRewardsRule_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <asp:Label ID="lblMessage" runat="server" Text="" CssClass="success-msg"></asp:Label>
                                    <div id="dropDestination" class="NewLine">
                                        <ig:WebDataGrid ID="wdgList" runat="server" Style="width: 99.8%;" Height="610px"
                                            AutoGenerateColumns="False" EnableAjax="false" DataSourceID="odsRule" DataKeyFields="RuleID">
                                            <Columns>
                                                <ig:BoundDataField DataFieldName="RuleID" Key="RuleID" Width="10%">
                                                    <Header Text="RuleID" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="RuleName" Key="RuleName" Width="250px">
                                                    <Header Text="RuleName" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="ActivationDate" Key="ActivationDate" Width="80px">
                                                    <Header Text="FromDate" />
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="DeactivationDate" Key="DeactivationDate" Width="100px">
                                                    <Header Text="ToDate" />
                                                </ig:BoundDataField>
                                                <ig:BoundCheckBoxField DataFieldName="CombinableFlag" Key="CombinableFlag" Width="60px">
                                                    <Header Text="Combinable" />
                                                </ig:BoundCheckBoxField>
                                                <ig:BoundDataField DataFieldName="RuleString" Key="RuleString" Width="250px" Hidden="true">
                                                </ig:BoundDataField>
                                                <ig:TemplateDataField Key="TemplateField_0" Width="60">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnRewardsRuleEdit" runat="server" ImageUrl="<%# EditIcon() %>"
                                                            Text="" Visible="true" OnClick="btnRewardsRuleEdit_Click" />
                                                        <asp:ImageButton ID="btnRewardsRuleCopy" runat="server" ImageUrl="~/Images/icon-copy.png"
                                                            OnClick="btnRewardsRuleCopy_Click" ToolTip="Copy" />
                                                        <asp:ImageButton ID="btnRewardsRuleDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png"
                                                            Text="" Visible='<%# Eval("AllowDelete") %>' OnClick="btnRewardsRuleDelete_Click" />
                                                    </ItemTemplate>
                                                    <Header Text="Command" />
                                                </ig:TemplateDataField>
                                            </Columns>
                                            <Behaviors>
                                                <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                </ig:Selection>
                                            </Behaviors>
                                        </ig:WebDataGrid>
                                    </div>
                                    <asp:ObjectDataSource ID="odsRule" runat="server" SelectMethod="ListRules" TypeName="ATI.Loyalty.Rewards.DAL.RulesDAL">
                                        <SelectParameters>
                                            <asp:SessionParameter DefaultValue="" Name="ruleStatus" SessionField="RuleStatus"
                                                Type="Int64" />
                                            <asp:SessionParameter DefaultValue="" Name="assignedProperties" SessionField="AssignedProperties"
                                                Type="String" />
                                            <asp:SessionParameter DefaultValue="" Name="viewPropRuleOnly" SessionField="ViewPropRuleOnly"
                                                Type="Boolean" />
                                            <asp:SessionParameter DefaultValue="" Name="inactivatePropRuleOnly" SessionField="InactivatePropRuleOnly"
                                                Type="Boolean" />
                                            <asp:SessionParameter DefaultValue="" Name="inactivateallrule" SessionField="InactivateAllRule"
                                                Type="Boolean" />
                                            <asp:SessionParameter DefaultValue="" Name="viewAllRules" SessionField="ViewAllRules"
                                                Type="Boolean" />
                                        </SelectParameters>
                                    </asp:ObjectDataSource>
                                    <asp:LinkButton ID="btnDD" runat="server" CssClass="displayNone" OnClick="btnDD_Click"></asp:LinkButton>


                                    <asp:HiddenField ID="hdnRewardsId" runat="server" />
                                    <asp:HiddenField ID="hidStatus" runat="server" Value="1" />
                                    <asp:HiddenField ID="hdnIsCopy" runat="server" Value="0" />
                                </div>
                            </div>
                        </div>

                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div id="divRewardRuleListPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Manage Rewards Rules</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="UpdatePanel1">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-bold">
                                    <asp:Label ID="lblconfirmText" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <button type="button" class="btn btn-sm btn-secondary" id="btnNo" value="No" data-dismiss="modal">No</button>
                                    <asp:Button CssClass="btn btn-sm btn-info" ID="btnConfirm" Text="Yes" runat="server" OnClick="btnYes_OnClick" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 200px; width: 400px; top: 17%; left: 40%; border: 0" class="window">

        <div class="popup-header bg-color" id="dvpopupheader">
            Alert!
        </div>
        <div id="loginmodal" style="margin-top: 13%">

            <div id="messagearea" style="text-align: center;">
            </div>
            <div id="buttonarea" style="margin-top: 15%">

                <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                    <tr>

                        <td width="52%"></td>
                        <td>
                            <asp:Button runat="server" ID="btnCloseOnly" CssClass="btn small" Style="margin-right: 12px;" Text="OK" OnClientClick="Close" />
                        </td>

                    </tr>
                </table>

            </div>
        </div>
    </div>
    <div id="mask">
    </div>
    <script type="text/javascript">
        var _dd;
        var rowToMove;
        Sys.Application.add_load(app_loaded);

        function app_loaded() {
            _dd = new $IG.DragDropBehavior();

            _dd.get_events().addDragMoveHandler(move);
            _dd.get_events().addDropHandler(drop);

            var datagrid = $find("<%= wdgList.ClientID %>");
            var datagridrows = datagrid.get_rows()
            var count = datagridrows.get_length();

            for (var i = 0; i < count; i++) {
                var row = datagridrows.get_row(i).get_element();
                _dd.addSourceElement(row);
                _dd.addTargetElement(row);
            }
        }

        function move(sender, eventArgs) {
            var datagrid = $find("dropDestination");
            var manager = eventArgs.get_manager();
            var targetRow = manager.get_target().element;
        }

        function drop(sender, eventArgs) {
            var source = eventArgs.get_manager().get_source().element;
            var id;
            var manager = eventArgs.get_manager();
            var targetRow = manager.get_target().element;
            var hiddenfield3 = document.getElementById("<%= hidTargetID.ClientID %>");
            hiddenfield3.value = targetRow.cells[0].innerHTML;
            $get("<%= hidSourceID.ClientID %>").value = source.cells[0].innerHTML;
            __doPostBack("ctl00$ContentPlaceHolder1$btnDD", "");
        }

        function PopMessage(msg) {
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            document.getElementById('dvDilog').style.display = 'block';
            document.getElementById('messagearea').innerHTML = msg;
        }

        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#messagearea").text('');
            return false;
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
