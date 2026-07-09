<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="ManageGroupOptions.aspx.cs" EnableEventValidation="false" Inherits="ATI.Loyalty.WebApp.ManageGroupOptions" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc2" %>
<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>
<%@ Register Src="~/UserControls/uc_AdvanceOfferSearch.ascx" TagPrefix="ucAOS" TagName="uc_AdvanceOfferSearch" %>
<%@ Register Src="~/UserControls/uc_CustomDataList.ascx" TagPrefix="ucCDLOffer" TagName="uc_CustomDataListOffer" %>
<%@ Register Src="~/UserControls/uc_AdvanceAwardSearch.ascx" TagPrefix="ucAAS" TagName="uc_AdvanceAwardSearch" %>
<%@ Register Src="~/UserControls/uc_CustomDataList.ascx" TagPrefix="ucCDLAward" TagName="uc_CustomDataListAward" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <link href="CSS/manage-group.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <style>
        #tblPeriodicMultiplier {
            border: 0.15px solid rgba(144, 164, 174, 0.6);
        }

            #tblPeriodicMultiplier th,
            #tblPeriodicMultiplier td {
                border-color: rgba(144, 164, 174, 0.6) !important;
                border-width: 0.15px !important;
            }

            #tblPeriodicMultiplier thead th {
                box-shadow: inset 0 0.15px rgba(144, 164, 174, 0.6), inset 0 -0.15px rgba(144, 164, 174, 0.6) !important;
            }

.config-multiplier-disabled,
.config-multiplier-disabled:hover,
        .config-multiplier-disabled:focus {
            background-color: #6fc9d8 !important;
            border-color: #6fc9d8 !important;
            color: #fff !important;
            cursor: not-allowed !important;
            opacity: 1 !important;
            text-decoration: none !important;
        }

        .rule-name-link.aspNetDisabled,
        .rule-name-link[disabled] {
            color: #6c757d !important;
            cursor: not-allowed !important;
            opacity: 0.65;
            text-decoration: none !important;
        }

        .rule-name-link.aspNetDisabled:hover,
        .rule-name-link.aspNetDisabled:focus,
        .rule-name-link[disabled]:hover,
        .rule-name-link[disabled]:focus {
            color: #6c757d !important;
            cursor: not-allowed !important;
            text-decoration: none !important;
        }

        .rule-action-button.aspNetDisabled,
        .rule-action-button[disabled] {
            cursor: not-allowed !important;
        }
    </style>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("MANAGEGROUPOPTIONS") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <em class="fas fa-expand"></em>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updGroupOptionsDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageGroupOptions" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12s">
                                        <div class="card">
                                            <asp:UpdatePanel runat="server" ID="upAddExclusion">
                                                <ContentTemplate>
                                                    <div class="card-header" style="margin-top: 0">
                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                            </div>
                                                            <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div runat="server" id="dvContent" class="card-body">
                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <div class="card">
                                                                    <div class="p-2 scroll-y-auto" style="max-height: 550px; min-height: 400px; overflow-y: auto">

                                                                        <div class="row pb-2 align-items-center">
                                                                            <div class="col-1 font-weight-bold">
                                                                                <asp:Label ID="lblBenefitsHeader" runat="server" Text='<%$Resources:BENEFITS%>'></asp:Label>
                                                                            </div>
                                                                            <div class="col-9">
                                                                                <asp:ListBox runat="server" ID="lstBenefits" SelectionMode="Multiple" Height="100%" CssClass="border-0 multiselected-list" Width="100%"></asp:ListBox>
                                                                            </div>
                                                                            <div class="col-1">
                                                                                <asp:Button ID="btnAdd" runat="server" Text='<%$Resources:ADDUPDATE%>' CssClass="btn btn-sm btn-info" OnClick="btnAdd_Click" />
                                                                            </div>
                                                                        </div>
                                                                        <div class="row pb-2">
                                                                            <div class="col-12 align-items-center" style="border-block-end: solid 1px #dfdfdf"></div>
                                                                        </div>

                                                                        <div class="row form-group">
                                                                            <div class="col-12 col-md-12">
                                                                                <asp:Repeater ID="rptConfigureBenefits" runat="server" OnItemCommand="rptConfigureBenefits_ItemCommand">
                                                                                    <ItemTemplate>
                                                                                        <div class="row pt-3 align-items-center">
                                                                                            <div class="col"></div>
                                                                                            <div class="col-2">
                                                                                                <asp:Label runat="server" ID="lblBenefitId" Visible="false" Width="0px" Text='<%# Eval("BenefitID") %>' />
                                                                                                <asp:Label runat="server" ID="lblBenefitName" Text='<%# Eval("BenefitName") %>' />
                                                                                            </div>
                                                                                            <div class="col-9">
                                                                                                <asp:Button ID="btnConfigureBenefits" runat="server" Enabled='<%# Convert.ToBoolean(AddBenefitPermission)? true :false %>' Text='<%$Resources:CONFIGURE%>' CssClass="btn btn-sm btn-info" OnClick="btnConfigureBenefits_Click" OnCommand="btnConfigureBenefits_Command" CommandName="Configure" CommandArgument='<%#Eval("BenefitID") %>' />
                                                                                                <asp:Label runat="server" ID="LblStatus" CssClass='<%# Convert.ToBoolean(Eval("IsConfigured")) ? "btn-circle btn-sm bg-green ml-3" : "btn-circle btn-sm bg-danger ml-3"%>' />
                                                                                            </div>
                                                                                        </div>
                                                                                    </ItemTemplate>
                                                                                </asp:Repeater>
                                                                            </div>
                                                                        </div>
                                                                        <div id="divNonConfiguredControls" runat="server">
                                                                            <div class="row align-items-center" id="divAwards" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblAwardsHeader" runat="server" Text='<%$Resources:AWARDS%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-7">
                                                                                    <ucCDLAward:uc_CustomDataListAward runat="server" ID="uc_CustomDataListAward"
                                                                                        DeleteVisible="true"
                                                                                        RepeatColumns="4"
                                                                                        OnDeleting="uc_CustomDataListAward_Deleting" />
                                                                                </div>
                                                                                <div class="col-2">
                                                                                    <asp:Button ID="btnAddAward" BorderStyle="None" CssClass="btn btn-sm btn-info" runat="server" Enabled='<%# Convert.ToBoolean(AddBenefitPermission)? true :false %>' Text='<%$Resources:ADD_UPDATE_AWARD%>' OnClick="btnAddAward_Click" />
                                                                                </div>
                                                                            </div>

                                                                            <div class="row pt-3 align-items-center" id="divDiscounts" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblDiscountsHeader" runat="server" Text='<%$Resources:DISCOUNTS%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-9">
                                                                                    <asp:ListBox runat="server" ID="lstDiscounts" SelectionMode="Multiple" Height="100%" CssClass="border-0 multiselected-list" Width="100%"></asp:ListBox>
                                                                                </div>
                                                                            </div>

                                                                            <div class="row pt-3 align-items-center" id="divEventBlocks" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblEventBlocksHeader" runat="server" Text='<%$Resources:EVENTBLOCK%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-1">
                                                                                    <asp:Button ID="btnEventConfigureBenefits" runat="server" Enabled='<%# Convert.ToBoolean(AddBenefitPermission)? true :false %>' Text='<%$Resources:CONFIGURE%>' CssClass="btn btn-sm btn-info" OnClick="btnEventConfigureBenefits_Click" />
                                                                                    <asp:Label runat="server" ID="lblEventBlockStatus" />
                                                                                </div>
                                                                            </div>

                                                                            <div class="row pt-3 align-items-center" id="divGroupMultiplier" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblGroupMultiplierHeader" runat="server" Text='<%$Resources:GROUPMULTIPLIER%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-2">
                                                                                    <asp:TextBox ID="txtGroupMultiplier" MaxLength="7" onfocusout="return DefaultValueMultiplier(this,event);" onpaste="return isValidDecimal(event);"
                                                                                        onkeypress="return allowOnlyDecimal(this,event);" runat="server" CssClass="form-control form-control-sm lvTier" />
                                                                                </div>
                                                                                <div class="col-7">
                                                                                </div>
                                                                            </div>

                                                                            <div class="row pt-3 align-items-center" id="divPeriodicMultiplier" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblPeriodicMultiplierHeader" runat="server" Text='<%$Resources:PERIODICMULTIPLIER%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-2" style="display: none;">
                                                                                    <asp:ListBox ID="ddlPeriodicMultiplier" runat="server" SelectionMode="Multiple" Height="100%" CssClass="border-0 multiselected-list" Width="100%"></asp:ListBox>
                                                                                </div>
                                                                                <div class="col-3" style="display: none;">
                                                                                </div>

                                                                                <div id="htmltable" class="col-9">
                                                                                    <div>
                                                                                        <asp:LinkButton
                                                                                            ID="lkbConfigMultiplier"
                                                                                            runat="server"
                                                                                            OnClick="lkbConfigMultiplier_Click"
                                                                                            OnClientClick="return ConfigMultiplierClientClick(this);"
                                                                                            CssClass="btn btn-sm btn-info"
                                                                                            Style="color: rgba(255, 255, 255, 1); font-size: 14px; display: inline-flex; align-items: center; gap: 4px; white-space: nowrap;"
                                                                                            Text="Configure in Rewards Management &lt;img src='Images/btnConfigLink.png' style='border-width:0px;width:14px; height:14px; padding-bottom:0; vertical-align:middle;' /&gt;">
                                                                                        </asp:LinkButton>
                                                                                    </div>
                                                                                    <div>
                                                                                        <asp:Label runat="server" ID="lblConfigureMultiplier" Style="font-size: 12px; height: 18px; width: 313px; color: rgba(74, 85, 101, 1);"
                                                                                            Text="Multipliers are now configured in Rewards Management" />
                                                                                    </div>

                                                                                    <div style="max-height: 250px; overflow-y: auto; overflow-x: hidden;">
                                                                                        <table class="table table-bordered table-sm text-nowrap" id="tblPeriodicMultiplier" style="width: 100%; table-layout: fixed; border-collapse: separate; border-spacing: 0;">
                                                                                            <colgroup>
                                                                                                <col style="width: 45%;" />
                                                                                                <col style="width: 45%;" />
                                                                                                <col style="width: 5%; min-width: 95px;" />
                                                                                                <col style="width: 5%; min-width: 95px;" />
                                                                                            </colgroup>
                                                                                            <thead>
                                                                                                <tr>
                                                                                                    <th style="width: 45%; position: sticky; top: 0; z-index: 2; background-color: #fff; color: rgba(10, 10, 10, 1);">Multiplier</th>
                                                                                                    <th style="width: 45%; position: sticky; top: 0; z-index: 2; background-color: #fff; color: rgba(10, 10, 10, 1);">Rule Name</th>
                                                                                                    <th class="text-center" style="width: 5%; min-width: 95px; position: sticky; top: 0; z-index: 2; background-color: #fff; white-space: normal; color: rgba(10, 10, 10, 1);">Status</th>
                                                                                                    <th class="text-center" style="width: 5%; min-width: 95px; position: sticky; top: 0; z-index: 2; background-color: #fff; color: rgba(10, 10, 10, 1);">Action</th>
                                                                                                </tr>
                                                                                            </thead>
                                                                                            <tbody id="tblPeriodicMultiplierBody">
                                                                                                <asp:Repeater ID="rptPeriodicMultiplier" runat="server" OnItemCommand="rptPeriodicMultiplier_ItemCommand">
                                                                                                    <ItemTemplate>
                                                                                                        <tr>
                                                                                                            <td style="width: 33%; white-space: normal; word-wrap: break-word; overflow-wrap: break-word; color: rgba(74, 85, 101, 1);">
                                                                                                                <%# Eval("MultiplierText") %>
                                                                                                            </td>
                                                                                                            <td style="width: 43%; white-space: normal; word-wrap: break-word; overflow-wrap: anywhere; vertical-align: middle; text-align: left;">
                                                                                                                <asp:LinkButton ID="lkbRuleName" runat="server" OnClick="lkbRuleName_Click" CausesValidation="false"
                                                                                                                    CssClass="rule-name-link"
                                                                                                                    Style="display: inline-block; max-width: 100%; width: 100%; white-space: normal; word-wrap: break-word; overflow-wrap: anywhere; text-align: left; color: rgba(71, 106, 245, 1);"
                                                                                                                    Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("RuleID") + "," + Eval("RewardRuleStatusName") %>'
                                                                                                                    Enabled='<%# Convert.ToBoolean(BuildRulesPermission) && !Convert.ToBoolean(IsGroupExpired) %>' />
                                                                                                            </td>
                                                                                                            <td class="text-center" style="width: 12%; min-width: 95px; white-space: normal; overflow-wrap: break-word; line-height: 16px; vertical-align: middle; text-align: center;">
                                                                                                                <span style="color: rgba(12, 169, 75, 1); display: inline-block; max-width: 100%; width: 100%; text-align: center;"><%# Eval("RewardRuleStatusName") %></span>
                                                                                                            </td>
                                                                                                            <td class="text-center" style="width: 12%; min-width: 95px; white-space: nowrap; vertical-align: middle; text-align: center;">
                                                                                                                <span style="display: inline-flex; align-items: center; justify-content: center; gap: 4px; width: 100%;">
                                                                                                                    <asp:ImageButton ID="imgEdit" runat="server" CssClass="rule-action-button" ImageUrl='<%# (!Convert.ToBoolean(BuildRulesPermission) || Convert.ToBoolean(IsGroupExpired) || string.Equals(Convert.ToString(Eval("RewardRuleStatusName")), "Active", StringComparison.OrdinalIgnoreCase)) ? "~/Images/btnEditDisable.png" : "~/Images/btnEdit.png" %>' AlternateText="Edit" ToolTip="Edit" CommandName="Edit" CommandArgument='<%# Eval("RuleID") + "," + Eval("RewardRuleStatusName") %>' Enabled='<%# Convert.ToBoolean(BuildRulesPermission) && !Convert.ToBoolean(IsGroupExpired) && !string.Equals(Convert.ToString(Eval("RewardRuleStatusName")), "Active", StringComparison.OrdinalIgnoreCase) %>' />
                                                                                                                    <asp:ImageButton ID="imgDelete" runat="server"
                                                                                                                        ImageUrl='<%# (!Convert.ToBoolean(BuildRulesPermission) || Convert.ToBoolean(IsGroupExpired) || string.Equals(Convert.ToString(Eval("RewardRuleStatusName")), "Active", StringComparison.OrdinalIgnoreCase)) ? "~/Images/btnDeleteDisble.png" : "~/Images/btnDelete.png" %>'
                                                                                                                        CssClass="rule-action-button" AlternateText="Delete" ToolTip="Delete" CommandName="Delete" CommandArgument='<%# Eval("ID") + "," + Eval("RuleID") + "," + Eval("RewardRuleStatusName") %>'
                                                                                                                        Enabled='<%# Convert.ToBoolean(BuildRulesPermission) && !Convert.ToBoolean(IsGroupExpired) && !string.Equals(Convert.ToString(Eval("RewardRuleStatusName")), "Active", StringComparison.OrdinalIgnoreCase) %>'
                                                                                                                        OnClientClick="return ConfirmDeleteMultiplierModal(this);" />
                                                                                                                </span>
                                                                                                            </td>
                                                                                                        </tr>
                                                                                                    </ItemTemplate>
                                                                                                </asp:Repeater>
                                                                                            </tbody>
                                                                                        </table>
                                                                                    </div>
                                                                                </div>

                                                                            </div>


                                                                            <div class="row pt-3 align-items-center" id="divOffers" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblOffersHeader" runat="server" Text='<%$Resources:OFFERS%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-7">
                                                                                    <ucCDLOffer:uc_CustomDataListOffer runat="server" ID="uc_CustomDataListOffer"
                                                                                        DeleteVisible="true"
                                                                                        RepeatColumns="4"
                                                                                        OnDeleting="uc_CustomDataListOffer_Deleting" />
                                                                                </div>
                                                                                <div class="col-2">
                                                                                    <asp:Button ID="btnAddOffer" BorderStyle="None" CssClass="btn btn-sm btn-info" runat="server" Enabled='<%# Convert.ToBoolean(AddBenefitPermission)? true :false %>' Text='<%$Resources:ADD_UPDATE_OFFER%>' OnClick="btnAddOffer_Click" />
                                                                                </div>
                                                                            </div>



                                                                            <div class="row pt-3 align-items-center" id="divPrizeEvent" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblPrizeEventHeader" runat="server" Text='<%$Resources:PRIZE_EVENT%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-9">
                                                                                    <asp:ListBox runat="server" ID="lbPrizeEvent" SelectionMode="Multiple" Height="100%" CssClass="border-0 multiselected-list" Width="100%"></asp:ListBox>
                                                                                </div>
                                                                            </div>
                                                                            <div class="row pt-3 align-items-center" id="divRewards" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="lblRewardsHeader" runat="server" Text='<%$Resources:REWARDS%>'></asp:Label>
                                                                                </div>
                                                                                <div class="col-3">
                                                                                    <asp:DropDownList ID="ddlRewards" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlRewards_SelectedIndexChanged" CssClass="form-control form-control-sm"></asp:DropDownList>
                                                                                </div>
                                                                                <div class="col-3">
                                                                                    <asp:Button ID="btnRewardsMatrix" runat="server" CssClass="btn btn-sm btn-info" Enabled='<%# Convert.ToBoolean(AddBenefitPermission)? true :false %>' OnClick="btnRewardsMatrix_Click" Text='<%$Resources:CONFIGURE_REWARD_MATRIX%>' />
                                                                                    <asp:Label runat="server" ID="LblRewardMatrixStatus" CssClass="btn-circle btn-sm bg-danger ml-3" />
                                                                                </div>
                                                                            </div>
                                                                            <div class="row pt-3 align-items-center" id="divTransportationManagement" runat="server" visible="false">
                                                                                <div class="col-1"></div>
                                                                                <div class="col-2">
                                                                                    <asp:Label ID="Label1" runat="server" Text="Transportation Management"></asp:Label>
                                                                                </div>
                                                                                <div class="col-1">
                                                                                    <asp:Button ID="btnTransportationManagementConfigure" runat="server" Enabled='<%# Convert.ToBoolean(AddBenefitPermission)? true :false %>' Text='<%$Resources:CONFIGURE%>' CssClass="btn btn-sm btn-info" OnClick="btnTransportationManagementConfigure_Click" />
                                                                                    <asp:Label runat="server" ID="lblTransportationStatus" />
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>


                                                        <div class="row">
                                                            <div class="col-12 text-center" style="color: red">
                                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>


                                                    <div class="card-footer text-right">
                                                        <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" />
                                                        <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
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
    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for View Detail button DComp modal-dialog-scrollable--%>
            <div id="ConfigureCateringPopUp" class="modal fade">
                <div class="modal-dialog" style="max-width: 860px">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" onclick="Refresh();" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upCateringBenefit" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="pnlConfigureCateringbenefit" runat="server" CssClass="pnlEUniversalLimits">
                                        <div class="row">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:CATERINGTYPE%>' Visible="true" />
                                                <asp:DropDownList ID="ddlCateringType" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:DATETIME%>' Visible="true" />
                                                <div class="input-group date datepicker" id="startDate" style="padding: 1px;">
                                                    <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" AutoPostBack="false" placeholder="MM/DD/YYYY" ToolTip='<%$Resources:DATETIME%>' />
                                                    <span class="input-group-addon cal">
                                                        <em class="fa fa-calendar p-2"></em>
                                                    </span>
                                                </div>
                                            </div>
                                            <div class="col-2 col-md-2 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:TIME%>' Visible="true" />
                                                <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><em class="far fa-clock"></em></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label ID="lblLocation" runat="server" Text='<%$Resources:LOCATION%>' Visible="true" />
                                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:VENUE%>' Visible="true" />
                                                <asp:DropDownList ID="ddlVenue" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:NOOFGUESTS%>' Visible="true" />
                                                <asp:TextBox ID="txtNoOfGuests" onkeypress="return ValidateDecimal(this);" MaxLength="6" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:COMPAMOUNT%>' Visible="true" />
                                                <asp:TextBox ID="txtCompAmount" onkeypress="return ValidateDecimal(this);" MaxLength="10" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:TOTALCOST%>' Visible="true" />
                                                <asp:TextBox ID="txtTotalCost" onkeypress="return ValidateDecimal(this);" MaxLength="10" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:NOTES%>' Visible="true" />
                                                <asp:TextBox ID="txtNotes" MaxLength="2000" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-right">
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-right">
                                                <asp:Button ID="btnCancelSave" runat="server" OnClick="btnCancelSave_Click" Text='<%$Resources:CANCEL%>' CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnAddUpdate" runat="server" OnClick="btnAddUpdate_Click" Text='<%$Resources:ADDUPDATE%>' CssClass="btn btn-sm btn-info m-1"></asp:Button>
                                                <asp:UpdatePanel runat="server" ID="upAttachmentCatering" RenderMode="Inline" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <asp:Button ID="btnAttachment" runat="server" OnClick="btnAttachmentCatering_Click" Text="<%$Resources:ATTACHMENT%>" CssClass="btn btn-sm btn-success" />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlCateringBenefits" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row">
                                            <div class="col-md-12 col-sm-col-12 text-left">
                                                <div id="dvGrid" class="p-1">
                                                    <uc2:uc_CustomGridview ID="CateringTypesGrid" PageSize="11" OnPageIndexChanging="CateringTypesGrid_PageIndexChanging" runat="server" OnRowDataBound="CateringTypes_RowDataBound" OnSelectedIndexChanged="CateringTypes_SelectedIndexChanged" OnDeleting="CateringTypes_Deleting" ActionText="Delete" ActionCss="btn btn-danger" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12">
                                                <asp:Label ID="lblCateringErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for View Detail button DComp modal-dialog-scrollable--%>
            <div id="ConfigureTransportationPopUp" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" onclick="Refresh();" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upTransportation" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="Panel1" runat="server" CssClass="pnlEUniversalLimits">
                                        <div class="row">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:TRANSPORTATIONTYPE%>' Visible="true" />
                                                <asp:DropDownList ID="ddlTransportationType" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label ID="lblVendor" runat="server" Text='<%$Resources:VENDOR%>' Visible="true" />
                                                <asp:DropDownList ID="ddlVendor" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:DATETIME%>' Visible="true" />
                                                <div class="input-group date datepicker" style="margin-top: -5px;" id="transportationStartDate">
                                                    <asp:TextBox CssClass="form-control form-control-sm dateStyle" Style="margin-left: -4px;" runat="server" ID="txtTransportationStartDate" AutoPostBack="false" placeholder="MM/DD/YYYY" ToolTip='<%$Resources:DATETIME%>' />
                                                    <span class="input-group-addon cal">
                                                        <em class="fa fa-calendar p-2"></em>
                                                    </span>
                                                </div>
                                            </div>
                                            <div class="col-2 col-md-2 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:TIME%>' Visible="true" />
                                                <div class="input-group date timePicker" id="transportationStartTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtTransportationStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#transportationStartTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#transportationStartTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><em class="far fa-clock"></em></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:NOOFUNITS%>' Visible="true" />
                                                <asp:TextBox ID="txtNoOfUnits" MaxLength="6" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:TOTALCOST%>' Visible="true" />
                                                <asp:TextBox ID="txtTotalCostTransportation" MaxLength="10" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:NOTES%>' Visible="true" />
                                                <asp:TextBox ID="txtNotesTransportation" MaxLength="2000" TextMode="MultiLine" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-right">
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-right">
                                                <asp:Button ID="btnCancelTransportation" OnClick="btnCancelTransportation_Click" runat="server" Text='<%$Resources:CANCEL%>' CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnSaveTransportation" OnClick="btnSaveTransportation_Click" runat="server" Text='<%$Resources:ADDUPDATE%>' CssClass="btn btn-sm btn-info m-1"></asp:Button>
                                                <asp:UpdatePanel runat="server" ID="upAttachmentTransportation" RenderMode="Inline" UpdateMode="Conditional">
                                                    <ContentTemplate>                                                        
                                                        <asp:Button ID="btnAttachmentTransportation" runat="server" Text="Attachment" CssClass="btn btn-sm btn-success" OnClick="btnAttachmentTransportation_Click" />                                                       
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="Panel2" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row">
                                            <div class="col-md-12 col-sm-col-12 text-left">
                                                <div id="dvGridTransportation" class="p-1">
                                                    <uc2:uc_CustomGridview ID="uc_TransportationTypesGrid" PageSize="11" OnPageIndexChanging="uc_TransportationTypesGrid_PageIndexChanging" runat="server" OnRowDataBound="uc_TransportationTypesGrid_RowDataBound" OnSelectedIndexChanged="uc_TransportationTypesGrid_SelectedIndexChanged" OnDeleting="uc_TransportationTypesGrid_Deleting" ActionText="Delete" ActionCss="btn btn-danger" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12">
                                                <asp:Label ID="lblTransportationErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for View Detail button DComp modal-dialog-scrollable--%>
            <div id="ConfigureOtherNShowsPopUp" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" onclick="Refresh();" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upOthernShows" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="Panel3" runat="server" CssClass="pnlEUniversalLimits">
                                        <div class="row">
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text="Event Activities" Visible="true" />
                                                <asp:TextBox ID="txtEventActivities" runat="server" CssClass="form-control form-control-sm" MaxLength="128"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:LOCATION%>' Visible="true" />
                                                <asp:DropDownList ID="ddlOtheLocation" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:VENUE%>' Visible="true" />
                                                <asp:DropDownList ID="ddlOtherVenue" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>

                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:DATETIME%>' Visible="true" />
                                                <div class="input-group date datepicker" id="otherStartDate">
                                                    <asp:TextBox CssClass="form-control form-control-sm dateStyle" Style="margin-left: -6px;" runat="server" ID="txtOtherStartDate" AutoPostBack="false" placeholder="MM/DD/YYYY" ToolTip='<%$Resources:DATETIME%>' />
                                                    <span class="input-group-addon cal">
                                                        <em class="fa fa-calendar p-2"></em>
                                                    </span>
                                                </div>
                                            </div>
                                            <div class="col-4 col-md-4 text-left mt-1">
                                                <asp:Label runat="server" Text='<%$Resources:TIME%>' Visible="true" />
                                                <div class="input-group date timePicker" id="otherStartTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtOtherStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#otherStartTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#otherStartTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><em class="far fa-clock"></em></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:NOOFGUESTS%>' Visible="true" />
                                                <asp:TextBox ID="txtOtherNoOfGuests" MaxLength="6" Style="margin-top: 4px;" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:COMPAMOUNT%>' Visible="true" />
                                                <asp:TextBox ID="txtOtherCompAmount" MaxLength="10" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:TOTALCOST%>' Visible="true" />
                                                <asp:TextBox ID="txtIOtherTotalCost" MaxLength="10" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text='<%$Resources:NOTES%>' Visible="true" />
                                                <asp:TextBox ID="txtOtherNotes" MaxLength="2000" TextMode="MultiLine" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-right">
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-right">
                                                <asp:Button ID="btnCancelOther" OnClick="btnCancelOther_Click" runat="server" Text='<%$Resources:CANCEL%>' CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnSaveOther" OnClick="btnSaveOther_Click" runat="server" Text='<%$Resources:ADDUPDATE%>' CssClass="btn btn-sm btn-info m-1"></asp:Button>
                                                <asp:UpdatePanel runat="server" ID="upOtherAttachment" RenderMode="Inline" UpdateMode="Conditional">
                                                    <ContentTemplate>                                                        
                                                        <asp:Button ID="btnAttachmentOther" runat="server" Text="Attachment" CssClass="btn btn-sm btn-success" OnClick="btnAttachmentOther_Click" />
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="Panel4" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row">
                                            <div class="col-md-12 col-sm-col-12 text-left">
                                                <div id="dvGridOthersnShows" class="p-1">
                                                    <uc2:uc_CustomGridview ID="OtherNShowsGrid" PageSize="11" OnPageIndexChanging="OtherNShowsGrid_PageIndexChanging" runat="server" OnRowDataBound="OtherNShowsGrid_RowDataBound" OnSelectedIndexChanged="OtherNShowsGrid_SelectedIndexChanged" OnDeleting="OtherNShowsGrid_Deleting" ActionText="Delete" ActionCss="btn btn-danger" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12">
                                                <asp:Label ID="lblOthersNShowErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for Transportation Management modal-dialog-scrollable--%>
            <div id="ConfigureEventBlockPopUp" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" onclick="Refresh();" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="updEventBlock" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="Panel5" runat="server" CssClass="pnlEUniversalLimits">
                                        <div class="row">
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text="Event Name" Visible="true" />
                                                <asp:DropDownList ID="ddlEvent" runat="server" OnSelectedIndexChanged="ddlEvent_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text="Schedule" Visible="true" />
                                                <asp:DropDownList ID="ddlSchedule" runat="server" OnSelectedIndexChanged="ddlEBSchedule_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-4 col-sm-4 text-left">
                                                <asp:Label runat="server" Text="Block" Visible="true" />
                                                <asp:DropDownList ID="ddlBlock" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>

                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-right">
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-right">
                                                <asp:Button ID="btnCancelEventBlock" OnClick="btnCancelEventBlock_Click" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnAddEventBlock" OnClick="btnAddEventBlock_Click" runat="server" Text="Add" CssClass="btn btn-sm btn-info m-1"></asp:Button>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="Panel6" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row">
                                            <div class="col-md-12 col-sm-col-12 text-left">
                                                <div id="dvEventBlock" class="p-1">
                                                    <uc2:uc_CustomGridview ID="EventBlockGrid" PageSize="11" OnPageIndexChanging="EventBlockGrid_PageIndexChanging" runat="server" OnRowDataBound="EventBlockGrid_RowDataBound" OnSelectedIndexChanged="EventBlockGrid_SelectedIndexChanged" OnDeleting="EventBlockGrid_Deleting" ActionText="Delete" ActionCss="btn btn-danger" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12">
                                                <asp:Label ID="lblEventBlockError" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for Transportation Management modal-dialog-scrollable--%>
            <div id="ConfigureTransportationManagementPopUp" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content" style="width: 1000px;">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                        </div>
                        <asp:UpdatePanel runat="server" ID="updTransportationManagement" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="Panel8" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row">
                                            <div class="col-md-12 col-sm-col-12 text-left">
                                                <div id="dvTranportationManagement" class="p-1">
                                                    <uc2:uc_CustomGridview ID="TransportationManagementGrid" PageSize="11" OnPageIndexChanging="TransportationManagementGrid_PageIndexChanging" runat="server" OnRowDataBound="TransportationManagementGrid_RowDataBound" OnSelectedIndexChanged="TransportationManagementGrid_SelectedIndexChanged" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" CheckBoxVisible="true" OnCheckedChanged="TransportationManagementGrid_CheckedChanged" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row p-1">
                                            <div class="col-md-6 col-sm-6 text-right">
                                            </div>
                                            <div class="col-md-6 col-sm-6 text-right">
                                                <asp:Button ID="btnTransportationCancel" OnClick="btnTransportationCancel_Click" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary m-1"></asp:Button>
                                                <asp:Button ID="btnTransportationSave" OnClick="btnTransportationSave_Click" runat="server" Text="Select" CssClass="btn btn-sm btn-info m-1"></asp:Button>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12">
                                                <asp:Label ID="lblTransportationManagementError" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Offer Search model popup --%>
    <div id="divAdvanceOfferSearchPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content" style="width: 900px !important">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%=Localize("OFFER_SEARCH") %></h4>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlOfferSearch" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <ucAOS:uc_AdvanceOfferSearch runat="server" ID="uc_AdvanceOfferSearch"
                                    DownloadVisible="false"
                                    CheckBoxVisible="true"
                                    PositiveActionVisible="false" />
                            </div>

                            <div class="row">
                                <div class="col-12 text-right">
                                    <asp:Button ID="btnCancelOfferSearch" OnClick="btnCancelOfferSearch_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:CANCEL%>" ToolTip="<%$Resources:CANCEL%>" />
                                    <asp:Button ID="btnSelectOfferSearch" OnClick="btnSelectOfferSearch_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:SELECT%>" ToolTip="<%$Resources:SELECT%>" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Award Search model popup --%>
    <div id="divAdvanceAwardSearchPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content" style="width: 900px !important">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%=Localize("AWARD_SEARCH") %></h4>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlAwardSearch" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <ucAAS:uc_AdvanceAwardSearch runat="server" ID="uc_AdvanceAwardSearch"
                                    DownloadVisible="false"
                                    CheckBoxVisible="true"
                                    PositiveActionVisible="false" />
                            </div>

                            <div class="row">
                                <div class="col-12 text-right">
                                    <asp:Button ID="btnCancelAwardSearch" OnClick="btnCancelAwardSearch_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:CANCEL%>" ToolTip="<%$Resources:CANCEL%>" />
                                    <asp:Button ID="btnSelectAwardSearch" OnClick="btnSelectAwardSearch_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:SELECT%>" ToolTip="<%$Resources:SELECT%>" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <asp:UpdatePanel ID="updModel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <%--Modal for View Detail button DComp modal-dialog-scrollable--%>
                    <div id="ConfigureRewardMatrixPopUp" class="modal fade">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header alert-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" onclick="Refresh();" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <asp:Repeater ID="rptRewardMatrix" runat="server" OnItemDataBound="rptRewardMatrix_ItemDataBound">
                                                <HeaderTemplate>
                                                    <table id="tblRewardMatrix" class="table table-head-fixed text-nowrap">
                                                        <tr>
                                                            <th id ="thRatingType" style="width: 25%;"><%=Localize("RATING_TYPE_LABEL") %></th>
                                                            <th id ="thEarningSource" style="width: 25%;"><%=Localize("EARNING_SOURCE_LABEL") %></th>
                                                            <th id ="thMultiplier" style="width: 25%;"><%=Localize("MULTIPLIER") %></th>
                                                            <th id ="thActive" style="width: 25%;"><%=Localize("ACTIVE") %></th>
                                                        </tr>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <asp:HiddenField ID="hdnGRMatrixId" runat="server" Value='<%# GetOptions( Eval("Key"), "GRMatrixId") %>' />
                                                            <asp:Label ID="RatingTypeID" runat="server" Text='<%# Eval("Key") %>' Width="0px" />
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlEarningSourceList" runat="server" CssClass="form-control form-control-sm"
                                                                DataSource='<%# GetOptions( Eval("Key")) %>' DataTextField="SourceName" DataValueField="SourceId">
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtMultiPlier" runat="server" Text='<%# GetOptions(Eval("Key"), "txtMultiPlier" )%>'
                                                                CssClass="form-control form-control-sm" MaxLength="9" onkeypress="return allowOnlyDecimal(this,event);" />
                                                        </td>
                                                        <td>
                                                            <asp:CheckBox ID="chkIsActive" runat="server" Checked='<%# Convert.ToBoolean(GetOptions(Eval("Key"), "chkIsActive" ))%>' />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </table>
                                               
                                                </FooterTemplate>
                                            </asp:Repeater>
                                            <table class="table table-head-fixed text-nowrap">
                                                <tr>
                                                    <td style="width: 75%;">
                                                        <label id="lblRewardMatrixErrorMessage" style="color: Red;"></label>
                                                    </td>
                                                    <td style="width: 25%;">
                                                        <asp:Button ID="btnCancelRewardMatrix" runat="server" OnClientClick="return HideModelPopUp('ConfigureRewardMatrixPopUp');" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CANCEL%>" ToolTip="<%$Resources:CANCEL%>" />
                                                        <asp:Button ID="btnSaveRewardMatrix" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:Global, Save %>" ValidationGroup="Save" OnClientClick="return validateRewardMatrixMultiplier();" OnClick="btnSaveRewardMatrix_Click" />

                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>

    <%--Modal for add attachment--%>

    <div class="bootstrap-iso">
        <div class="container-fluid">
            <div id="AddAttachmentPopUp" class="modal fade" style="padding-top: 100px">
                <div class="modal-dialog" style="max-width: 720px">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upAttachement" UpdateMode="Conditional">
                            <Triggers>
                                <asp:PostBackTrigger ControlID="btnAddAttachment" />
                            </Triggers>
                            <ContentTemplate>
                                <asp:Panel ID="pnlGroupFileAttachment" runat="server">
                                    <div class="card-body" id="fileattach">
                                        <div class="row">
                                            <div class="col-12 col-md-12s">
                                                <div class="card">
                                                    <div class="card-body">
                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <div class="row">
                                                                    <div class="col-6 col-md-6">
                                                                        <asp:Label ID="lblUploadFile" runat="server" Text="<%$Resources:UPLOAD_FILE%>"></asp:Label>
                                                                        <asp:FileUpload ID="flUpload" AllowMultiple="true" runat="server" CssClass="form-control form-control-sm setHeight" accept=".xls,.xlsx,.pdf,.png,.jpg,.docx" Style="padding-bottom: 36px;" ClientIDMode="Static" />
                                                                        <asp:Label ID="lblmsg" runat="server"></asp:Label>
                                                                    </div>
                                                                    <div class="col-5 col-md-5">
                                                                        <asp:Label ID="lblComment" runat="server" Text="<%$Resources:COMMENT%>"></asp:Label>
                                                                        <asp:TextBox ID="txtComment" TextMode="MultiLine" CssClass="form-control" runat="server" />
                                                                    </div>
                                                                    <div class="col-1 col-md-1">
                                                                        <asp:Button ID="btnAddAttachment" Text="<%$Resources:ADD%>" OnClick="btnAddAttachment_Click" CssClass="btn btn-sm btn-info" Style="margin-top: 30px; margin-left: -8px;" runat="server" />
                                                                    </div>
                                                                </div>

                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col gridview ml-1 mr-1" style="overflow-x: auto">
                                                        <asp:GridView runat="server" ID="gvGroupAttachement" AllowSorting="true" AllowPaging="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                                            PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" OnRowDataBound="GridView1_RowDataBound" OnPageIndexChanging="gvGroupAttachement_PageIndexChanging1" PageSize="6"
                                                            DataKeyNames="FileID" SelectedIndex="-1" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnSelectedIndexChanged="gvGroupAttachement_SelectedIndexChanged">
                                                            <EmptyDataTemplate>
                                                                <div class="row">
                                                                    <div class="col text-center">
                                                                        <label class="text-danger">No records found.</label>
                                                                    </div>
                                                                </div>
                                                            </EmptyDataTemplate>
                                                            <Columns>
                                                                <asp:BoundField DataField="FileID" Visible="false" HeaderText="Id" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="FileName" HeaderText="FileName" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="30%" ItemStyle-Width="30%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:BoundField DataField="FileDescription" HeaderText="Comment" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="30%" ItemStyle-Width="30%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                                                <asp:TemplateField Visible="true" HeaderStyle-Width="20%" ItemStyle-Width="20%" HeaderText="Action">
                                                                    <ItemTemplate>
                                                                        <div class="py-0 align-middle">
                                                                            <div class="btn-group btn-group-sm">

                                                                                <div>
                                                                                    <asp:LinkButton ID="btnDownload" runat="server" ToolTip="<%$Resources:DOWNLOAD%>" OnClick="btnDownload_Click" CommandArgument='<%# Container.DataItemIndex %>'>
                                                                                      <em class="fa fa-solid fa-download"></em>
                                                                                    </asp:LinkButton>
                                                                                </div>

                                                                                <div class="col-2 col-md-2 col-sm-2 text-right">
                                                                                    <asp:LinkButton ID="btnDelete" runat="server" ToolTip="<%$Resources:DELETE%>" CssClass="btn btn-tool bg-danger" CommandArgument='<%# Container.DataItemIndex %>' OnClick="btnDeleteAttachment_Click">
                                                                                      <em class="fa fa-trash"></em>     
                                                                                    </asp:LinkButton>
                                                                                </div>

                                                                            </div>
                                                                        </div>
                                                                        <asp:HiddenField ID="hdnRowIndexdel" runat="server" Value='<%# Container.DataItemIndex + 1 %>' />
                                                                        <asp:HiddenField ID="hdnRowIndexDownload" runat="server" Value='<%# Container.DataItemIndex + 1 %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                                <div cllass="row">
                                                    <div class="col-md-12 col-sm-12 mb-1">
                                                        <asp:Label ID="lblErrorMessageAttachment" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>



    <%--Modal for Validation Errors--%>
    <div id="ValidationErrorModal" class="modal fade">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title">Warning</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upValidationModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center" style="max-width: 100%; overflow-wrap: anywhere; word-break: break-word;">
                                    <asp:Label ID="lblValidationMessage" runat="server" Style="display: block; max-width: 100%; white-space: normal; overflow-wrap: anywhere; word-break: break-word;"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnCancelDelete" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="return HideValidationModal();" />
                                    <asp:Button ID="btnDelete" runat="server" Text="Remove" CssClass="btn btn-sm btn-info" OnClick="btnDelete_Click" OnClientClick="return HandleContinue();" />                                    
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnRowIndex" runat="server" />
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <script src="JS/utility.js" type="text/javascript"></script>
    <script type="text/javascript">
        function ValidateDecimal(evt) {
            var e = event || evt;
            var charCode = e.which || e.keyCode;
            var dot;
            if (charCode == 13) {
                return false;
            }
            if (charCode == 46) {
                // Allow only 1 decimal point ('.')...
                if ((evt.value) && (evt.value.indexOf('.') >= 0))
                    return false;
                else
                    return true;
            }
            else if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
        }

        function ValidateDeciamlScale(evt) {
            if (evt.value != null && evt.value.includes('.')) {
                const values = evt.value.split('.');
                if (values.length > 1) {
                    var scalingLength = $("[id$='hdnScalingLength']").val();
                    scalingLength = scalingLength == '' || scalingLength == undefined ? 4 : scalingLength;
                    if (values[1].length == scalingLength) {
                        return true;
                    }
                    else if (values[1].length > scalingLength) {
                        values[1] = values[1].substring(0, scalingLength);
                        $('#' + evt.id).val(values[0] + '.' + values[1]);
                    }
                }
            }
        }

        function RenderPlanNamesMultiSelectDropDown() {
            $('.multiselected-list').multiselect({
                buttonClass: 'form-control text-left',
                buttonWidth: '100%',
                includeSelectAllOption: true,
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Globalize("AllSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>',
                enableFiltering: true,
                enableCaseInsensitiveFiltering: true,
                maxHeight: 300,
                includeFilterClearBtn: true,
                numberDisplayed: 10
            });
        };

        function SetMultiselectDropdown() {
            $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        function TogglePeriodicMultiplierTable() {
            if ($('#tblPeriodicMultiplierBody tr').length > 0) {
                $('#tblPeriodicMultiplier').show();
            } else {
                $('#tblPeriodicMultiplier').hide();
            }
        }

        $(document).ready(function () {
            RenderPlanNamesMultiSelectDropDown();
            SetMultiselectDropdown();
            RenderDatePicker();
            RenderTransportationDatePicker();
            RenderOthersDatePicker();
            TogglePeriodicMultiplierTable();
            $('#htmltable').on('click', 'a', function (e) {
                if ($(this).attr('href') === '#') {
                    e.preventDefault();
                }
            });
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                RenderPlanNamesMultiSelectDropDown();
                SetMultiselectDropdown();
                RenderDatePicker();
                RenderTransportationDatePicker();
                RenderOthersDatePicker();
                TogglePeriodicMultiplierTable();
            }
        });
        function ShowCateringModal(title) {
            $("#ConfigureCateringPopUp .modal-title").html(title);
            $("#ConfigureCateringPopUp").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowTransportationModal(title) {
            $("#ConfigureTransportationPopUp .modal-title").html(title);
            $("#ConfigureTransportationPopUp").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowOthersNShowsModal(title) {
            $("#ConfigureOtherNShowsPopUp .modal-title").html(title);
            $("#ConfigureOtherNShowsPopUp").modal({ backdrop: 'static', keyboard: false });
        }
        function ShowRewardMatrixModal(title) {
            $("#ConfigureRewardMatrixPopUp .modal-title").html(title);
            $("#ConfigureRewardMatrixPopUp").modal({ backdrop: 'static', keyboard: false });
        }

        function ConfigMultiplierClientClick(linkButton) {
            return true;
        }

        function ShowEventBlockModal(title) {
            $("#ConfigureEventBlockPopUp .modal-title").html(title);
            $("#ConfigureEventBlockPopUp").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowTransportationManagement(title) {
            $("#ConfigureTransportationManagementPopUp .modal-title").html(title);
            $("#ConfigureTransportationManagementPopUp").modal({ backdrop: 'static', keyboard: false });
        }
        function HideModal() {
            $('#ConfigureCateringPopUp').modal('hide');
            $('#ConfigureTransportationPopUp').modal('hide');
            $('#ConfigureOtherNShowsPopUp').modal('hide');
            $('#ConfigureRewardMatrixPopUp').modal('hide');
            $('#ConfigureEventBlockPopUp').modal('hide');
            $("#ConfigureTransportationManagementPopUp").modal('hide');
        }
        function OnCheckChanged(checkBox) {
            var id = checkBox.children[0].id;
            $('#' + id).closest("tr").find("[id*=lnkActive]")[0].click();
            ShowProgress();
        }
        function RenderDatePicker() {
            $("#startDate").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                //endDate: "dateToday",
                todayHighlight: true,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyStartDate', 'clear');
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyStartDate', e.date);
                }
                else {
                    $(this).data('stickyStartDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyStartDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyStartDate', null);
                }
            });

        }
        function RenderTransportationDatePicker() {
            $("#transportationStartDate").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                //endDate: "dateToday",
                todayHighlight: true,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyStartDate', 'clear');
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyStartDate', e.date);
                }
                else {
                    $(this).data('stickyStartDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyStartDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyStartDate', null);
                }
            });

        }

        function RenderOthersDatePicker() {
            $("#otherStartDate").datepicker({
                format: '<%= Globalize("OFFER_DATE_FORMAT_JS") %>',
                //endDate: "dateToday",
                todayHighlight: true,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyStartDate', 'clear');
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyStartDate', e.date);
                }
                else {
                    $(this).data('stickyStartDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyStartDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyStartDate', null);
                }
            });

        }
        $(document).on('click', '#startTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged1);
        });

        function startTimeChanged1(ev) {
            if (ev != undefined) {
                var output = $('#startTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime.ClientID%>").value = output;
            }
        };
        function Refresh() {
            var id = "<%=btnAdd.ClientID%>";
            $('#' + id).click();
        }

        $(document).on('click', '#transportationStartTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged2);
        });

        function startTimeChanged2(ev) {
            if (ev != undefined) {
                var output = $('#transportationStartTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtTransportationStartTime.ClientID%>").value = output;
            }
        };

        $(document).on('click', '#otherStartTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged3);
        });

        function startTimeChanged3(ev) {
            if (ev != undefined) {
                var output = $('#otherStartTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtOtherStartTime.ClientID%>").value = output;
            }
        };

        function OfferSearchPopUp(title) {
            $("#divAdvanceOfferSearchPopup .modal-title").html(title);
            $("#divAdvanceOfferSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function AwardSearchPopUp(title) {
            $("#divAdvanceAwardSearchPopup .modal-title").html(title);
            $("#divAdvanceAwardSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function RemoveMatrixModelPopupDiv() {
            $('.modal-backdrop').remove();
        }

        function validateRewardMatrixMultiplier() {
            var count = 0;
            var isZero = false;
            $('#tblRewardMatrix :input[type=text]').each(function () {
                let val = $("#" + this.id).val();
                if (val > 0) count++;
                if (val == 0 && val.length > 0)
                    isZero = true;
            })
            if (isZero == true) {
                $('#lblRewardMatrixErrorMessage').html('Zero is not valid multiplier.');
                return false;
            }
            else if (count > 0) {
                $('body').eq(0).css({ 'overflow-y': 'auto' });
                return true;
            }
            else {
                $('#lblRewardMatrixErrorMessage').html('Enter atleast one multiplier.');
                return false;
            }
        }

        function ShowAttachmentModal(title) {
            $("#AddAttachmentPopUp .modal-title").html(title);
            $("#AddAttachmentPopUp").modal({ backdrop: 'static', keyboard: true });
        }

        function ShowValidationModal() {
            setTimeout(function () {
                $("#ValidationErrorModal").modal({ backdrop: 'static', keyboard: false });
            }, 200);
        };

        function HideValidationModal() {
            $('#ValidationErrorModal').modal('hide');
            $('.modal-backdrop').hide();
            return false;
        };

        var _pendingDeleteBtn = null;
        var _pendingAction = '';
        var _skipDeleteConfirm = false;

        function ConfirmDeleteMultiplierModal(btn) {
            if (_skipDeleteConfirm) {
                _skipDeleteConfirm = false;
                return true;
            }
            var row = $(btn).closest('tr');
            var multiplierName = row.find('td:eq(1) a').text().trim();
            _pendingDeleteBtn = btn;
            _pendingAction = 'Delete';
            document.getElementById('<%=lblValidationMessage.ClientID%>').innerText = 'Do you want to Remove ' + multiplierName + ' from this group?';
            ShowValidationModal();
            return false;
        }

        function HandleContinue() {
            if (_pendingAction === 'Delete' && _pendingDeleteBtn) {
                var btn = _pendingDeleteBtn;
                _pendingDeleteBtn = null;
                _pendingAction = '';
                _skipDeleteConfirm = true;
                HideValidationModal();
                btn.click();
                return false;
            }
            _pendingDeleteBtn = null;
            _pendingAction = '';
            return true;
        }

    </script>

</asp:Content>
