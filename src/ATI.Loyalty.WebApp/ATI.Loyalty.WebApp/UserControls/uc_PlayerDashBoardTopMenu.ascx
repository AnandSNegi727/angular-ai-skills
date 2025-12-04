<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_PlayerDashBoardTopMenu.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_PlayerDashBoardTopMenu" %>

<script src="Scripts/webapp-playerDashboard.js" type="text/javascript"></script>
<asp:HiddenField ID="hdnOverrideTypeID" Value="0" runat="server" ClientIDMode="Static" />

<% if (!PlayerId.Equals(0))
    {%>
<asp:LinkButton ID="lnkTabPage" Style="display: none;" OnClick="LnkTabPage_Click" runat="server" />
<asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
<asp:HiddenField ID="hdnTabName" Value="0" runat="server" />

<nav class="navbar navbar-expand-md navbar-light navbar-white">
    <div id="navbarCollapse">
        <!-- Left navbar links -->
        <div class="card card-info card-outline card-outline-tabs">
            <div class="card-header p-0 border-bottom-0">
                <ul class="nav nav-tabs" id="custom-tabs-four-tab" role="tablist">
                    <li class="nav-item">
                        <a id="alnkPlayerInfo" onclick="LoadTabPage(1,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(1,'');" runat="server" tabindex="0" class="nav-link linkClr" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("PlayerInfo") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkTrips" onclick="LoadTabPage(3,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(3,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Trips") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkTierHistory" onclick="LoadTabPage(4,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(4,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("TierHistory") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="a1nkProfitability" onclick="LoadTabPage(33,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(33,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Profitability") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkContactInformation" onclick="LoadTabPage(17,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(17,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("ContactInformation") %></a>
                    </li>

                    <li class="nav-item">
                        <a id="alnkPlayerTransaction" onclick="LoadTabPage(31,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(31,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("PlayerTransactions") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkUPTranasaction" onclick="LoadTabPage(24,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(24,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameUniversalPromo %> Transactions</a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkDiscretionaryComp" onclick="LoadTabPage(18,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(18,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("DiscretionaryComps") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkRunningBalances" onclick="LoadTabPage(11,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(11,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("RunningBalances") %></a>
                    </li>

                    <li class="nav-item">
                        <a id="alnkEarnings" onclick="LoadTabPage(32,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(32,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Earnings") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkTierPointsEarnings" onclick="LoadTabPage(5,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(5,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameTierPoints %> Earnings</a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkPendingEarnings" onclick="LoadTabPage(12,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(12,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("PendingEarnings") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkOverflowEarnings" onclick="LoadTabPage(16,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(16,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("OverflowEarnings") %></a>
                    </li>


                    <li class="nav-item">
                        <a id="alnkOffers" onclick="LoadTabPage(8,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(8,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Offers") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkAwards" onclick="LoadTabPage(15,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(15,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Awards") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkEventBlock" onclick="LoadTabPage(19,'');" onkeyup="javascript: if (event.keyCode==19) LoadTabPage(19,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("EventBlock") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkDiscounts" onclick="LoadTabPage(21,'');" onkeyup="javascript: if (event.keyCode==21) LoadTabPage(21,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Discounts") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkKioskPromotions" runat="server" class="nav-link linkClr" data-toggle="pill" role="tab" tabindex="0" aria-selected="false"><%=Localize("KioskPromotions") %></a>
                    </li>
                    <li class="nav-item">
                        <a id="alnkGroups" onclick="LoadTabPage(34,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(34,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"><%=Localize("Groups") %></a>
                    </li>
                    
                    <li class="nav-item">
                        <a id="alnkCustomBtn1" onclick="LoadTabPage(25,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(25,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"></a>
                    </li>                                                                                   
                    <li class="nav-item">                                                                   
                        <a id="alnkCustomBtn2" onclick="LoadTabPage(26,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(26,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"></a>
                    </li>                                                                                   
                    <li class="nav-item">                                                                   
                        <a id="alnkCustomBtn3" onclick="LoadTabPage(27,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(27,'');" runat="server" class="nav-link linkClr"  tabindex="0" data-toggle="pill" role="tab" aria-selected="false"></a>
                    </li>                                                                                   
                    <li class="nav-item">                                                                   
                        <a id="alnkCustomBtn4" onclick="LoadTabPage(28,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(28,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"></a>
                    </li>                                                                                   
                    <li class="nav-item">                                                                   
                        <a id="alnkCustomBtn5" onclick="LoadTabPage(29,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(29,'');" runat="server" class="nav-link linkClr" tabindex="0" data-toggle="pill" role="tab" aria-selected="false"></a>
                    </li>                                                                                   
                    <li class="nav-item">                                                                   
                        <a id="alnkCustomBtn6" onclick="LoadTabPage(30,'');" onkeyup="javascript: if (event.keyCode==13) LoadTabPage(30,'');" runat="server" class="nav-link linkClr"  tabindex="0" data-toggle="pill" role="tab" aria-selected="false"></a>
                    </li>
                </ul>
            </div>
        </div>
    </div>
</nav>

<%} %>

<div class="modal fade" id="divSecAuthorizeModalPopup" style="z-index: 9999 !important">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header bg-info">
                <h4 class="modal-title" id="modelTitle"><%=Globalize("Authorization") %></h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblError" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
                            </div>
                        </div>
                        <div class="row p-1 justify-content-center">
                            <div class="col-1 align-self-center">
                                <div class="spinner-border text-info" style="display: none;" id="auth-page-spinner" role="status">
                                    <span class="sr-only"><%=Globalize("Loading") %></span>
                                </div>
                            </div>
                        </div>
                        <div class="row form-group">
                            <asp:Panel ID="pnlLoginName" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                                <asp:Label ID="lblUserId" Text="<%$Resources:Global, UserId%>" runat="server"></asp:Label>
                                <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:Label ID="reqUsername" Text="<%$Resources:Global, Required%>" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
                            </asp:Panel>
                            <asp:Panel ID="pnlPass" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                                <asp:Label ID="Label1" Text="<%$Resources:Global, Password%>" runat="server"></asp:Label>
                                <asp:TextBox ID="TxtAuthorisationPwd" runat="server" TextMode="Password" CssClass="form-control form-control-sm" />
                                <asp:Label ID="reqPass" Text="<%$Resources:Global, Required%>" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
                            </asp:Panel>
                        </div>
                        <div class="row form-group">
                            <asp:Panel ID="pnlReason" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                                <asp:Label ID="Label2" Text="<%$Resources:Global, ReasonWithColon%>" runat="server"></asp:Label>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlLinkReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlUnLinkReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlTierReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlAdjustChoiceCredit" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlAdjustGift" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlAdjustBalance" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlAdjustEntriesReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlPendingEarningReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlDeleteDAPReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlPropertyDAPReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlDeleteProperty86" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlEditDapAccount" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlExclusionReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control form-control-sm" ClientIDMode="Static" ID="ddlDeleteExclusionReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control  form-control-sm" ClientIDMode="Static" ID="ddlIssueComp" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control  form-control-sm" ClientIDMode="Static" ID="ddlBucketReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control  form-control-sm" ClientIDMode="Static" ID="ddlAddExclusion" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control  form-control-sm" ClientIDMode="Static" ID="ddlRemoveExclusion" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control  form-control-sm" ClientIDMode="Static" ID="ddlAdjustGroupRewardBalanceReason" runat="server"></asp:DropDownList>
                                <asp:DropDownList CssClass="form-control  form-control-sm" ClientIDMode="Static" ID="ddlPinReason" runat="server"></asp:DropDownList>
                                <asp:Label ID="reqReason" Text="<%$Resources:Global, Required%>" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
                            </asp:Panel>
                            <asp:Panel ID="pnlComment" runat="server" CssClass="col-6 col-md-6 text-left" ClientIDMode="Static">
                                <asp:Label ID="Label4" Text="<%$Resources:Global, Comment%>" runat="server"></asp:Label>
                                <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine" Rows="1" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:Label ID="reqComment" Text="<%$Resources:Global, Required%>" runat="server" CssClass="error" ClientIDMode="Static"></asp:Label>
                            </asp:Panel>
                        </div>
                    </div>

                    <div class="modal-footer text-right">
                        <asp:Button ID="btnpopupCancel" runat="server" Text="<%$Resources:Global, Cancel%>" CssClass="btn btn-sm btn-secondary" OnClientClick="hideSecAuthorizeModalPopup();" OnClick="btnPopupCancel_Click" />
                        <asp:Button ID="btnPopupSubmit" OnClientClick="ShowSpinner();" Text="<%$Resources:Global, Submit%>" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnPopupSubmit_Click" />
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

        </div>
    </div>
</div>


