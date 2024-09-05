<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" EnableEventValidation="false"
    CodeBehind="ManageCompAccounting.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCompAccounting" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%--<script type="text/javascript" src="JS/jquery.min.js"></script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        .multiselect-container {
            width: 100% !important;
        }

        .multiselect.dropdown-toggle {
            text-align: left !important
        }

        .card.maximized-card {
            z-index: 1040 !important;
        }
    </style>
    <input type="password" style="width: 0; height: 0; visibility: hidden; position: absolute; left: 0; top: 0" />

    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Comp Accounting</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <asp:UpdatePanel ID="updTransactions" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="card-body">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch">
                                <div class="row form-group">
                                    <div class="col-4">
                                        <asp:TextBox CssClass="form-control form-control-sm" runat="server" ID="txtPlayerId" AutoPostBack="true" placeholder="<%$Resources:PLACE_PLAYER_ID %>" OnTextChanged="TxtPlayerId_OnTextChanged" MaxLength="12"></asp:TextBox>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox CssClass="form-control form-control-sm" runat="server" ID="txtFirstName" AutoPostBack="false" placeholder="<%$Resources:PLACE_PLAYER_FIRST_NAME %>"></asp:TextBox>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox CssClass="form-control form-control-sm" runat="server" ID="txtLastName" AutoPostBack="false" placeholder="<%$Resources:PLACE_PLAYER_LAST_NAME %>"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-4">
                                        <asp:TextBox CssClass="form-control form-control-sm" runat="server" ID="txtIssuedBy" AutoPostBack="false" placeholder="<%$Resources:PLACE_ISSUED_BY %>"></asp:TextBox>
                                    </div>
                                    <div class="col-4">
                                        <div class="input-group date datePicker" id="issuedDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtIssuedDate" placeholder="<%$Resources:PLACE_ISSUED_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#issuedDate" />
                                            <div class="input-group-append" data-target="#issuedDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox CssClass="form-control form-control-sm" runat="server" ID="txtIssuedAmount" AutoPostBack="false" placeholder="<%$Resources:PLACE_ISSUED_AMOUNT %>" onpaste="return allowOnlyDecimal(this,event);" onkeypress="return allowOnlyDecimal(this,event);"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-4">
                                        <div class="input-group date datePicker" id="transactionDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtTransactionDate" placeholder="<%$Resources:PLACE_TRANSACTION_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#transactionDate" />
                                            <div class="input-group-append" data-target="#transactionDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-4">
                                        <div class="input-group date datePicker" id="redeemedDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtRedeemedDate" placeholder="<%$Resources:PLACE_REDEEMED_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#redeemedDate" />
                                            <div class="input-group-append" data-target="#redeemedDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-4">
                                        <asp:TextBox CssClass="form-control form-control-sm" runat="server" ID="txtRedeemAmount" autocomplete="off" AutoPostBack="false" placeholder="<%$Resources:PLACE_REDEEMED_AMOUNT %>" onpaste="return allowOnlyDecimal(this,event);" onkeypress="return allowOnlyDecimal(this,event);"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-4">
                                        <asp:ListBox ID="lstProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                    </div>
                                    <div class="col-4">
                                         <%--<asp:UpdatePanel runat="server" ID="UpdatePanel1" CssClass="form-group">
                                            <ContentTemplate>--%>
                                        <asp:DropDownList ID="ddlOutlet" AutoPostBack="false" runat="server" CssClass="form-control form-control-sm searchable" Width="100%"></asp:DropDownList>
                                            <%-- </ContentTemplate>
                                        </asp:UpdatePanel>--%>
                                    </div>
                                    <div class="col-4">
                                        <asp:DropDownList ID="ddlComp" AutoPostBack="false" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-4">
                                        <asp:DropDownList ID="ddlBucket" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="DdlBucket_OnSelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-4">
                                        <asp:ListBox ID="lstStatus" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                    </div>
                                    <div class="col-4">
                                        <div class="btn-group btn-group-sm">
                                            <asp:Button ID="btnSearch" Text="<%$Resources:BTN_SEARCH_TEXT %>" CssClass="btn btn-info" runat="server" OnClick="btnSearch_OnClick" />
                                            <button type="button" class="btn btn-secondary" onclick="resetControl()">
                                                <i id="btnEarningSearchIcon" class="far fa-times-circle"></i>
                                            </button>
                                        </div>

                                        <asp:Button ID="btnClear" Text="<%$Resources:BTN_CLEAR_TEXT %>" CssClass="btn btn-secondary displayNone" runat="server" OnClick="btnClear_OnClick" />
                                    </div>

                                </div>

                                <div class="row">
                                    <div class="col-12 text-center">
                                        <asp:Label ID="lblSearchError" runat="server" CssClass="error"></asp:Label>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="row form-group">
                                <div class="col-12 col-md-12 text-center text-info" id="pageSpinner" style="display: none">
                                    <span class="spinner-border spinner-border-sm" style="width: 3rem; height: 3rem;"></span>
                                </div>
                            </div>
                            <div id="divGrid" class="row overflow-auto pt-3">
                                <div class="col overflow-auto">
                                    <asp:GridView runat="server" ID="compTransactionsGrid" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" DataKeyNames="PlayerId" GridLines="None" HeaderStyle-Height="5%" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" AllowPaging="True" OnSelectedIndexChanged="OnSelectedIndexChanged"
                                        OnPageIndexChanged="CompTransactionsGrid_PageIndexChanged"
                                        OnPageIndexChanging="CompTransactionsGrid_PageIndexChanging"
                                        OnRowDataBound="CompTransactionsGrid_RowDataBound">
                                        <EmptyDataTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <label class="text-danger font-weight-bold">
                                                        <%= Localize("NO_TRANS_AVAILABLE") %>
                                                    </label>
                                                </div>
                                            </div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:BoundField DataField="Bucket" HeaderText="<%$Resources:GRD_BUCKET %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="IssuedLocalDate" HeaderText="<%$Resources:GRD_ISSUE_DATE %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="TransactionLocalDate" HeaderText="<%$Resources:GRD_TRANSACTION_DATE %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="RedeemLocalDate" HeaderText="<%$Resources:GRD_REDEEMED_DATE %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="UniversalPlayerId" HeaderText="<%$Resources:GRD_PLAYER_ID %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="PlayerFullName" HeaderText="<%$Resources:GRD_PLAYER_NAME %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="PropertyName" HeaderText="<%$Resources:GRD_PROPERTY %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="OutletName" HeaderText="<%$Resources:GRD_OUTLET %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="CompName" HeaderText="<%$Resources:GRD_COMP %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="IssuedBy" HeaderText="<%$Resources:GRD_ISSUED_BY %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:TemplateField HeaderText="<%$Resources:GRD_COMP_VALUE %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="" HeaderStyle-CssClass="hdpad10">
                                                <ItemTemplate>
                                                    <asp:Label ID="gvLblCompValue" runat="server"> </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="FormatedIssuedAmount" HeaderText="<%$Resources:GRD_ISSUED_AMOUNT %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />
                                            <asp:BoundField DataField="FormatedRedeemAmount" HeaderText="<%$Resources:GRD_REDEEMED_AMOUNT %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="hdpad10" />

                                            <asp:TemplateField HeaderText="<%$Resources:GRD_STATUS %>" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="" HeaderStyle-CssClass="hdpad10">
                                                <ItemTemplate>
                                                    <asp:Label ID="gvLblCompStatus" runat="server" Text='<%# Eval("Status") %>'> </asp:Label>
                                                    <asp:HiddenField ID="gvHdnIssuedAmount" runat="server" Value='<%# Eval("IssuedAmount") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnRedeemAmount" runat="server" Value='<%# Eval("RedeemAmount") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnPlayerID" runat="server" Value='<%# Eval("PlayerId") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnDataPrecision" runat="server" Value='<%# Eval("DataPrecision") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnCurrencySymbol" runat="server" Value='<%# Eval("CurrencySymbol") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnTransactionID" runat="server" Value='<%# Eval("TransactionId") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnCompItem" runat="server" Value='<%# Eval("CompName") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnUniversalPlayerId" runat="server" Value='<%# Eval("UniversalPlayerId") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnIssuedDate" runat="server" Value='<%# Eval("IssuedDate") %>'></asp:HiddenField>
                                                    <asp:HiddenField ID="gvHdnInterfaceName" runat="server" Value='<%# Eval("InterfaceName") %>'></asp:HiddenField>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderStyle-Width="10%">
                                                <HeaderTemplate>
                                                    <div>Action</div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <div class="text-center py-0 align-middle">
                                                        <div class="btn-group btn-group-sm">
                                                            <asp:LinkButton ID="lnkRedeem" CssClass="btn btn-info" runat="server" ToolTip='Redeem' Text='Redeem' CommandArgument='<%# Container.DataItemIndex %>' CommandName="redeem" OnClick="btnRedeemComp_OnClick" OnClientClick="ShowWaitAnimation();" />
                                                            <asp:LinkButton ID="lnkVoid" CssClass="btn btn-danger" runat="server" ToolTip='Void' Text='Void' CommandArgument='<%# Container.DataItemIndex %>' CommandName="void" OnClick="btnVoidComp_OnClick" OnClientClick="ShowWaitAnimation();" />
                                                        </div>
                                                    </div>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>

                                        <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                        <SortedAscendingHeaderStyle BackColor="Gray" />
                                        <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                        <SortedDescendingHeaderStyle BackColor="#383838" />
                                    </asp:GridView>
                                </div>



                            </div>
                        </div>

                        <div class="card-footer displayNone">
                            <div class="col-12" style="padding-bottom: 5px;">
                                <asp:Button ID="btnRedeemComp" Text="<%$Resources:REDEEM %>" Width="108px" Height="35px" CssClass="btn btn-success" Enabled="false" Style="margin-left: 5px; float: right;" runat="server" OnClick="btnRedeemComp_OnClick" />
                                <asp:Button ID="btnVoidComp" Text="<%$Resources:VOID %>" Width="108px" Height="35px" CssClass="btn btn-success" Enabled="false" Style="float: right;" runat="server" OnClick="btnVoidComp_OnClick" />
                            </div>
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>

            </div>
        </div>
    </div>


    <%-- Model for redeem comp --%>
    <div id="manageCompRedeemModalPopup" class="modal fade" role="dialog">
        <div class="modal-dialog ">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlManageCompRedeemModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <asp:Panel ID="Panel1" runat="server" Width="75%" Height="100%" Style="margin-left: 50px;">
                                    <div class="row form-group">
                                        <input type="hidden" id="hdnTransactionID" runat="server" />
                                        <input type="hidden" id="hdnRedeemCompItem" runat="server" />
                                        <asp:Label ID="lblRedeemCompItem" runat="server"></asp:Label>
                                    </div>
                                    <table class="grid width-auto" style="margin-top: 30px; width: 100%">
                                        <tr>
                                            <td style="width: 150px;">
                                                <%=Localize("LBL_COST_TO_PLAYER") %>
                                            </td>
                                            <td>
                                                <div class="input-group">
                                                    <div class="input-group-prepend">
                                                        <asp:Label ID="lblActualIssueCompValue" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtrCompValue" runat="server" Width="250px" Enabled="false" CssClass="form-control form-control-sm text-align-right left-radius"></asp:TextBox>
                                                </div> 
                                                <input type="hidden" id="hdnCurSymbol" runat="server" />
                                                <input type="hidden" id="hdnCompValue" runat="server" />
                                                <input type="hidden" id="hdnRedeemUnvPlayerId" runat="server" />
                                                <input type="hidden" id="hdnRedeemPlayerId" runat="server" />
                                                <input type="hidden" id="hdnRedeemTransactionId" runat="server" />                                                               
                                                <input type="hidden" id="hdnInterfaceName" runat="server" />
                                                <input type="hidden" id="hdnRedeemDataPrecision" runat="server" />                                                        
                                                <input type="hidden" id="hdnRedeemNumericCurrency" runat="server" />                                                                
                                                <input type="hidden" id="hdnRedeemCoversionRate" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 150px; padding-top: 20px;">
                                                <%=Localize("LBL_AMOUNT_TO_REDEEM") %>
                                            </td>
                                            <td style="padding-top: 20px;">
                                                <div class="input-group">
                                                    <div class="input-group-prepend">
                                                        <asp:Label ID="lblActualAmountToRedeem" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtAmounttoRedeem" runat="server" Width="250px" MaxLength="10" onfocusout="return formatedRedeemAmount(this);" onpaste="return allowOnlyDecimal(this,event);" 
                                                    onkeypress="return allowOnlyDecimal(this,event);" onkeyup="return ValidateDeciamlScale(this);" CssClass="form-control form-control-sm text-align-right left-radius" onchange="return ActualAmountToRedeem(this);"></asp:TextBox>
                                                </div>                                                 
                                            </td>
                                        </tr>
                                    </table>
                                    <div class="row form-group">
                                        <div class="text-center">
                                            <asp:Label ID="lblRedeemError" runat="server" ForeColor="Red">
                                            </asp:Label>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button1" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                            <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                <span class="spinner-border spinner-border-sm"></span>
                                <%= Localize("LBL_REDEEM_OK") %>
                            </button>
                            <asp:Button ID="Button2" CssClass="btn btn-sm btn-info" OnClientClick="ShowLoadButton();" runat="server" Text="<%$Resources:LBL_REDEEM_OK %>" OnClick="btnRedeemOK_Click" />
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Model for void comp --%>
    <div id="voidCompModalPopup" class="modal fade" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlVoidCompModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <asp:Panel ID="pnlVoidInfo" runat="server" Width="90%" Style="margin-left: 50px;">
                                    <table>
                                        <tr>
                                            <td>
                                                <input type="hidden" id="lblTransStatusType" runat="server" />
                                                <input type="hidden" id="hdnVoidTransactionId" runat="server" />
                                                <input type="hidden" id="hdnVoidCompValue" runat="server" />
                                                <input type="hidden" id="hdnVoidPlayerID" runat="server" />
                                                <input type="hidden" id="hdnVoidIssuedAmount" runat="server" />
                                                <input type="hidden" id="hdnVoidRedeemAmount" runat="server" />
                                                <input type="hidden" id="hdnVoidCompStatus" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCompDesc" runat="server"></asp:Label>
                                            </td>
                                        </tr>

                                    </table>
                                </asp:Panel>
                                <asp:Panel ID="pnlPopupValidation" runat="server" Width="100%" Style="margin-left: 50px; margin-top: 20px;" Visible="false">
                                    <table style="width: 100%" border="0">
                                        <tr>
                                            <td colspan="2" style="display: none;">
                                                <input id="username" style="opacity: 0; height: 0!important;" type="text" name="tempUsernameRemembered">
                                            </td>
                                        </tr>
                                        <tr id="trPassword" runat="server" visible="false">
                                            <td style="vertical-align: top; min-height: 40px;">
                                                <%=Localize("LBL_PASSWORD_COLON") %>
                                            </td>
                                            <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="80%" Text="" TextMode="Password" CssClass="form-control form-control-sm"></asp:TextBox>
                                                <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red" Visible="false">*Required</asp:Label>
                                            </td>
                                        </tr>

                                        <tr id="trReason" runat="server" visible="false">
                                            <td style="vertical-align: top; min-height: 40px;">
                                                <%=Localize("REASON_COLON") %>
                                            </td>
                                            <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                <asp:DropDownList ID="ddlReason" runat="server" Width="80%" DataTextField="Reason" DataValueField="ID" CssClass="form-control form-control-sm searchable">
                                                </asp:DropDownList>
                                                <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red" Visible="false">*Required</asp:Label>
                                            </td>
                                        </tr>

                                        <tr id="trComment" runat="server" visible="false">
                                            <td style="vertical-align: top;">
                                                <%=Localize("COMMENT_COLON") %>
                                            </td>
                                            <td style="vertical-align: top;">
                                                <asp:TextBox ID="TxtAuthComment" runat="server" Width="80%" TextMode="MultiLine" Height="70px" CssClass="form-control form-control-sm"></asp:TextBox>
                                                <asp:Label ID="CommentRequired" runat="server" ForeColor="Red" Visible="false">*Required</asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                            <div class="row">
                                <div class="col text-center">
                                    <asp:Label ID="lblVoidError" runat="server" ForeColor="Red" />
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnVoidCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                            <button class="btn btn-info w-auto h-auto pull-right" id="voidAuthorizing" style="display: none" disabled>
                                <span class="spinner-border spinner-border-sm"></span>
                                OK
                            </button>
                            <asp:Button ID="btnVoidOK" CssClass="btn btn-sm btn-info" OnClientClick="ShowLoadButtonForVoid();" runat="server" OnClick="btnVoidOK_OnClick" UseSubmitBehavior="False" Text="OK" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <%-- Alert model popup --%>
    <div id="alertModalPopup" class="modal fade" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="UpdateAlertModelPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div style="margin-left: 10px; text-align: center; font-weight:bold">
                                <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                            </div>
                            <div style="text-align: center; padding-top: 25px;">
                                <asp:Button ID="btnStatusOk" runat="server" class="btn btn-sm btn-info" Text="OK" OnClick="btnStatusOk_OnClick" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            //$('#calIssuedDate').datepicker();
            //$('#calTransactionDate').datepicker();
            //$('#calRedeemedDate').datepicker();         
            RenderMultiSelectDropDown();
            SetMultiselectDropdown();
            $("#<%=lstStatus.ClientID%>").multiselect('selectAll', false);
            $("#<%=lstStatus.ClientID%>").multiselect('updateButtonText');
            $("#<%=lstProperty.ClientID%>").multiselect('selectAll', false);
            $("#<%=lstProperty.ClientID%>").multiselect('updateButtonText');
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDown();
                SetMultiselectDropdown();
            });
        });

        function RenderMultiSelectDropDown() {
            $('#<%=lstStatus.ClientID%>').multiselect({              
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedStatus") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllStatusSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });

            $('#<%=lstProperty.ClientID%>').multiselect({                
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%=Localize("NoneSelectedProperty") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllPropertySelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });
        }

        $(document).on('click', '#calIssuedDate', function () {
            //$(this).datepicker().on('changeDate', issueDateChanged);
        })
        function issueDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtIssuedDate.ClientID%>").value = output;
            }
        }

        $(document).on('click', '#calTransactionDate', function () {
            //$(this).datepicker().on('changeDate', transactionDateChanged);
        })
        function transactionDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtTransactionDate.ClientID%>").value = output;
                //CompareDatesStartNew();
            }
        }

        $(document).on('click', '#calRedeemedDate', function () {
            //$(this).datepicker().on('changeDate', redeemDateChanged);
        })
        function redeemDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtRedeemedDate.ClientID%>").value = output;
                //CompareDatesStartNew();
            }
        }

        function ShowCompModalPopup(popupType, title) {

            if (popupType == "redeem") {
                $("#manageCompRedeemModalPopup .modal-title").html(title);
                $("#manageCompRedeemModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == "void") {
                $("#voidCompModalPopup .modal-title").html(title);
                $("#voidCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == 'alert') {

                if (title == 'VOID COMP') {
                    $('#voidCompModalPopup').modal('hide');
                }
                else if (title == '<%=Localize("VOID_DCOMP_HEADER") %>') {
                    $('#voidCompModalPopup').modal('hide');
                }
                else {
                    $('#manageCompRedeemModalPopup').modal('hide');
                }

                $("#alertModalPopup .modal-title").html(title);
                $("#alertModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
        }

        function resetControl() {
            $('#ctl00_ContentPlaceHolder1_btnClear').click();
        }
        function formatedRedeemAmount(object) {
            var curSymbol = $.trim($("#ctl00_ContentPlaceHolder1_hdnCurSymbol").val());
            if (curSymbol != ""
                && object.value.indexOf(curSymbol) < 0) {
                object.value = curSymbol + object.value;
            }
        }

        function allowOnlyDecimal(object, e) {
            var regex = new RegExp("^[0-9\.]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function ShowWaitAnimation() {
            document.getElementById("pageSpinner").style.display = "block";
        }
        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=Button2.ClientID%>").style.display = "none";
        }
        function ShowLoadButtonForVoid() {
            document.getElementById("voidAuthorizing").style.display = "block";
            document.getElementById("<%=btnVoidOK.ClientID%>").style.display = "none";
        }
		function SetMultiselectDropdown() {
			$(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        function ActualAmountToRedeem(e) {
            if ($("#ctl00_ContentPlaceHolder1_lblActualIssueCompValue").length > 0 && $("#ctl00_ContentPlaceHolder1_lblActualIssueCompValue").text().length > 0 && e.value.length > 0 && e.value != ".") {
                var numericCurrencySymbol = $.trim($("#ctl00_ContentPlaceHolder1_hdnRedeemNumericCurrency").val());
                var numericDataPrecision = $.trim($("#ctl00_ContentPlaceHolder1_hdnRedeemDataPrecision").val());
                var numericCoversionRate = $.trim($("#ctl00_ContentPlaceHolder1_hdnRedeemCoversionRate").val());
                var amount = parseFloat(e.value) * parseFloat(numericCoversionRate);
                var param = "{'currency': '" + numericCurrencySymbol + "','amount': '" + amount + "','precision': '" + numericDataPrecision + "'}";
                try {
                    $.ajax({
                        type: "POST",
                        url: 'ManageCompAccounting.aspx/GetFormattedAmount',
                        data: param,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.d != null) {
                                $('#ctl00_ContentPlaceHolder1_lblActualAmountToRedeem').text(data.d);
                            }
                        }
                    });
                }
                catch (e) {
                }
            }
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
