<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigurationTiersSlice.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigurationTiersSlice" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function allowOnlyNumber(object, e) {
            var regex = new RegExp("^[0-9]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            if (object.text == "") {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function ShowAlertPopup() {
            $("#alertModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAlertPopup() {
            $('#alertModalPopup').modal('hide');
            closeModalPopup();
        }

        function ShowConfirmPopup() {
            $("#confirmPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideConfirmPopup() {
            $('#confirmPopup').modal('hide');
            closeModalPopup();
        }

        function closeModalPopup() {
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlTier" runat="server">
    <asp:UpdatePanel ID="updTierConfiguration" runat="server">
        <ContentTemplate>
            <%-- Alert model popup --%>
            <div id="alertModalPopup" class="modal fade border-warning" role="dialog">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header alert-warning">
                            <h6 class="modal-title"><%= Localize("TIER_BONUS") %></h6>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideAlertPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="UpdateAlertModelPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Label ID="lblAlertMessage" runat="server" Text="<%$Resources:LocalControlledUniversalPromoWarning %>"></asp:Label>
                                </div>
                                <div class="modal-footer text-center">
                                    <asp:Button ID="btnAlertOk" runat="server" class="btn btn-warning h-auto" Text="<%$Resources:Global, Ok %>" OnClientClick="HideAlertPopup();" />
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <div id="confirmPopup" class="modal fade border-warning" role="dialog">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header alert-warning">
                            <h6 class="modal-title"><%= Localize("TIER_BONUS") %></h6>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideConfirmPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="updConfirmation" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Label ID="lblConfirmMsg" runat="server" Text="<%$Resources:CONFIRM_TIER_UPDATE_MSG %>"></asp:Label>


                                </div>
                                <div class="modal-footer">
                                    <asp:Button ID="btnConfirmCancel" runat="server" CssClass="btn btn-secondary" Text="<%$Resources:Global, Cancel %>" OnClientClick="HideConfirmPopup()" />
                                    <asp:Button ID="btnConfirmOk" runat="server" class="btn btn-warning h-auto" Text="<%$Resources:Global, Ok %>" OnClick="btnConfirmOk_Click" />

                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12 col-md-12 ">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("CONFIGURE_TIER") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <div class="row">
                                <div class="col-3 col-md-3">
                                    <asp:Panel runat="server" DefaultButton="btnApplyFilter">
                                        <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm" placeholder="Search" OnTextChanged="TxtFilter_OnTextChanged" AutoPostBack="true"></asp:TextBox>
                                        <asp:ListBox ID="lstTier" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" Style="height: 278px; border-top: none;" OnSelectedIndexChanged="lstTier_SelectedIndexChanged"></asp:ListBox>
                                        <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter" ToolTip="Apply Filter" OnClick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px; display: none" />
                                    </asp:Panel>
                                </div>
                                <div class="col-9 col-md-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkTierDefinition" runat="server" Text="<%$Resources:TIER_DETAIL %>" CssClass="nav-link active" OnClick="lnkTierDefinition_Click"></asp:LinkButton>
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkTierBonus" runat="server" Text="<%$Resources:CONFIGURE_TIER_BONUS %>" CssClass="nav-link" OnClick="lnkTierBonus_Click"></asp:LinkButton>
                                                </li>
                                            </ul>

                                            <div class="card-tools">
                                                <asp:LinkButton ID="lnkAddTier" runat="server" CssClass="btn btn-tool bg-info" OnClick="btnAddTier_Click" Visible="false">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>                                               
                                            </div>
                                        </div>
                                        <div class="card-body">
                                            <asp:Panel ID="pnlInnerProperty" runat="server">
                                                <asp:UpdatePanel ID="updTierProperty" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="row">
                                                            <div class="col-4 col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblTierName" runat="server" Text="<%$Resources: NAME%>" CssClass="GoLeft"></asp:Label>
                                                                    <asp:TextBox ID="txtTierName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblThreshold" runat="server" Text="<%$Resources: Threshold%>" CssClass="GoLeft"></asp:Label>
                                                                    <asp:TextBox ID="txtThreshold" runat="server" MaxLength="9" CssClass="form-control form-control-sm" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                                </div>
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblBallyCardLevel" runat="server" Text="<%$Resources: BallyCardLevel%>"></asp:Label>
                                                                    <asp:TextBox ID="txtBallyCardLevel" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-4 col-md-4">
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblSortOrder" runat="server" Text="<%$Resources: SortOrder %>" CssClass="GoLeft"></asp:Label>
                                                                    <asp:TextBox ID="txtSortOrder" runat="server" MaxLength="9" CssClass="form-control form-control-sm" AutoPostBack="true" OnTextChanged="txtSortOrder_TextChanged" onpaste="return allowOnlyNumber(this,event);" onkeypress="return allowOnlyNumber(this,event);"></asp:TextBox>
                                                                </div>
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblAtiTierID" runat="server" Text="<%$Resources: ATI_TIER_ID %>"></asp:Label>
                                                                    <asp:TextBox ID="txtAtiTierID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                                <div class="form-group">
                                                                    <asp:Label ID="lblBallyTierLevel" runat="server" Text="<%$Resources: SEC_SYS_CARD_LAVEL %>"></asp:Label>
                                                                    <asp:TextBox ID="txtBallyTierLevel" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                </div>
                                                            </div>
                                                            <div class="col-4 col-md-4">
                                                                <div class="form-check mt-3">
                                                                    <asp:CheckBox ID="chkActive" runat="server" Text="<%$Resources: ACTIVE %>" />
                                                                </div>
                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkAutoPromote" runat="server" Text="<%$Resources: AutoPromote %>" />
                                                                </div>
                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkAutoDemote" runat="server" Text="<%$Resources: AutoDemote %>" />
                                                                </div>
                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkVisible" runat="server" Text="Visible" />
                                                                </div>
                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkInvitationOnly" runat="server" Text="<%$Resources: INVITATION_ONLY %>" />
                                                                </div>
                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkDiaplayExpiration" runat="server" Text="<%$Resources: DISPLAY_EXPIRATION %>" />
                                                                </div>
                                                                <div class="form-check">
                                                                    <asp:CheckBox ID="chkPrintExpirationDate" runat="server" Text="<%$Resources: PRINT_EXPIRATION_DATE %>" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </asp:Panel>
                                            <asp:Panel ID="pnlTierBouns" runat="server" Visible="false">
                                                <asp:UpdatePanel ID="updTierBonus" runat="server" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="row form-group">
                                                            <div class="col-12">
                                                                <asp:Label runat="server" ID="lblEtnrtyLimits" Text="<%$Resources:MsgReachingTier %>" Font-Bold="true"></asp:Label>

                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-6">
                                                                <asp:Label ID="lblBucket" runat="server" Text="<%$Resources: BUCKET %>"  CssClass="font-weight-bold"></asp:Label>
                                                                <asp:DropDownList ID="ddlDefaultBuckets" runat="server" CssClass="form-control form-control-sm select2 searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlDefaultBuckets_SelectedIndexChanged"></asp:DropDownList>

                                                            </div>
                                                            <div class="col-6">
                                                                <asp:Label ID="lblBonus" runat="server" Text="<%$Resources:Bonus%>"  CssClass="font-weight-bold"></asp:Label>
                                                                <asp:TextBox ID="txtBonus" runat="server" CssClass="form-control form-control-sm" MaxLength="9"  onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ControlToValidate="txtBonus" runat="server" ValidationGroup="tierbonus" Font-Size="Larger" Font-Bold="true"></asp:RequiredFieldValidator>
                                                            </div>
                                                        </div>
                                                        <div class="row form-group" id="dvExpiration" runat="server" visible="false">
                                                            <div class="col-6 col-md-6 text-center">
                                                                <asp:Label CssClass="font-weight-bold" ID="lblNoExpiration" runat="server" Text="<%$Resources:NoExpiration%>" />
                                                               <div class="form-check ">
                                                                    <asp:CheckBox ID="chkNoExpiration" runat="server" OnCheckedChanged="chkNoExpiration_CheckedChanged" AutoPostBack="true" />
                                                                </div>
                                                            </div>
                                                            
                                                            <disv class="col-3 col-md-3 text-left">
                                                                <asp:Label CssClass="font-weight-bold" ID="lblGamingDay" runat="server" Text="<%$Resources:Global, GamingDays %>" />
                                                                <asp:Label runat="server" ID="lblExpiryDaysStar" CssClass="text-danger font-weight-bolder" Text="*"  />
                                                                <asp:TextBox ID="txtExpirationDays" runat="server" placeholder="Days" CssClass="form-control form-control-sm" MaxLength="6"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="rfv_txtExpirationDays" ControlToValidate="txtExpirationDays" runat="server" ValidationGroup="tierbonus" Font-Size="Larger" Font-Bold="true"></asp:RequiredFieldValidator>
                                                            </disv>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col text-center">
                                                                <asp:Label ID="lblTierBonuses" runat="server" Text="<%$Resources: TIER_BONUSES %>" Font-Bold="true" Font-Underline="true"></asp:Label>

                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col GoLeft">
                                                                <uc1:uc_CustomGridview ID="uc_CustomGridview1" runat="server" OnRowDataBound="uc_CustomGridview1_RowDataBound" OnSelectedIndexChanged="uc_CustomGridview1_SelectedIndexChanged" 
                                                                    OnPageIndexChanged="uc_CustomGridview1_PageIndexChanged" OnPageIndexChanging="uc_CustomGridview1_PageIndexChanging" ActionVisible="false" 
                                                                    PositiveActionVisible="false" NegativeActionVisible="false" EmptyDataText="<%$Resources:TierBonusNotConfigured%>" />
                                                                <asp:HiddenField ID="hdnRowIndex" runat="server" />
                                                                <asp:HiddenField ID="hdnBonusAmount" runat="server" />
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>

                                            </asp:Panel>

                                            <div class="row pt-3 justify-content-center">
                                                <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="successmessage">
                                                    <a href="#" class="close text-white" data-dismiss="alert" aria-label="close">&times;</a>
                                                    <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row pt-3 justify-content-center">
                                                <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                    <a href="#" class="close text-white" data-dismiss="alert" aria-label="close">&times;</a>
                                                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" Visible="false" />
                                            <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, SAVE %>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" Visible="false" />
                                            <asp:Button ID="btnCancelTierBonus" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" Visible="false" OnClick="btnCancelTierBonus_Click1" />
                                            <asp:Button ID="btnSaveTierBonus" runat="server" Text="<%$Resources:Global, Add %>" CssClass="btn btn-sm btn-info" Visible="false" OnClick="btnSaveTierBonus_Click" />
                                            <asp:Button ID="btnDelTierBonus" runat="server" Text="<%$Resources:Global, Delete %>" CssClass="btn btn-sm btn-danger" OnClick="btnDelTierBonus_Click" Visible="false" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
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
    </asp:Panel>
    <uc:Message runat="server" ID="CommonPopup" OnCancel="CancelTierConfigurationAction" Visible="false" />

    <asp:HiddenField ID="hidTierID" runat="server" />

</asp:Content>
