<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardDiscretionaryComps.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardDiscretionaryComps" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc2" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
     <style type="text/css">
        .select2-container {
            width: 100% !important;
        }

        .multiselect-container {
            width: 100% !important;
        }     

        .hide-button{
            display:none !important
        }
      </style>

    <script type="text/javascript">

        function ShowDCompModal(title) {
            $("#ViewDetailModalDComp .modal-title").html(title);
            $("#ViewDetailModalDComp").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowDCompModalPopup(popupType, title) {
            if (popupType == "redeem") {
                $("#redeemDCompModalPopup .modal-title").html(title);
                $("#redeemDCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == "void") {
                $("#voidDCompModalPopup .modal-title").html(title);
                $("#voidDCompModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (popupType == 'alert') {
                $('#voidDCompModalPopup').modal('hide');
                $('#redeemDCompModalPopup').modal('hide');
            }
        }

        function HideDCompModalPopup(popupType) {
            if (popupType == "redeem") {
                $('#redeemDCompModalPopup').modal('hide');
            }
            else if (popupType == "void") {
                $('#voidDCompModalPopup').modal('hide');
            }
            else if (popupType == 'alert') {
                $('#alertModalPopup').modal('hide');
            }
        }

        function HideCompModal() {
            $('#ViewDetailModalDComp').modal('hide');
        }

        function formatedRedeemAmount(object) {
            var curSymbol = $.trim($("#ctl00_ContentPlaceHolder1_hdnCurrency").val());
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
        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function ShowVoidLoadButton()
        {
            document.getElementById("void-authorizing").style.display = "block";
            document.getElementById("<%=btnVoidOK.ClientID%>").style.display = "none";
        }

        function ShowRedeemLoadButton() {
            document.getElementById("redeem-authorizing").style.display = "block";
            document.getElementById("<%=btnRedeemOK.ClientID%>").style.display = "none";
        }
    </script>

</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">    
     <uc2:ucMessage runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <asp:UpdatePanel ID="updDashTransaction" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("DISCRETIONARYCOMPS") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnGetResult">
                                <div class="row ">
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:SELECT_CONSOLIDATED_BUCKET %>" Visible="false" />
                                            <asp:ListBox ID="lstBuckets" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <asp:Label runat="server" Text="<%$Resources:STATUS %>" Visible="false" />                                        
                                        <asp:ListBox ID="lstStatus" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:PROPERTY %>" Visible="false" />                                            
                                            <asp:ListBox ID="lstProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                                            <asp:Button ID="btnPropertyChange" runat="server" CssClass="btn btn-info hide-button" OnClick="btnPropertyChange_Click"></asp:Button>
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left ">
                                        <div class="btn-group btn-group-sm">
                                            <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-info" Text="<%$Resources:BTN_GET_RESULTTEXT %>" ToolTip="<%$Resources:GetResultTooltip %>"  OnClick="btnGetResult_Click" OnClientClick="ShowProgress();"></asp:Button>
                                            <button type="button" class="btn btn-secondary" onclick="toggleFilter('dvCollapseDCompFilters','btnEarningSearchIcon')">
                                                <i id="btnEarningSearchIcon" class="fa fa-chevron-circle-right"></i>
                                            </button>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" id="dvCollapseDCompFilters" style="display: none;">
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:Outlet %>" Visible="false" />
                                            <asp:DropDownList ID="ddlOutlet" runat="server" CssClass="form-control form-control-sm searchable" />
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left">
                                        <asp:Label runat="server" Font-Size="Small" Style="font-weight: bold" Text="<%$Resources:DATE_RANGE %>" Visible="false"></asp:Label>
                                        <asp:DropDownList ID="ddlDateRange" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="false"></asp:DropDownList>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left" id="dvFromDate" runat="server" style="display: none;">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:FROM_DATE %>" Visible="false" />
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" placeholder="<%$Resources:FROM_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-3 col-md-3 col-sm-3 text-left" id="dvToDate" runat="server" style="display: none;">
                                        <div class="form-group">
                                            <asp:Label runat="server" Text="<%$Resources:TO_DATE %>" Visible="false" />
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" placeholder="<%$Resources:TO_DATE %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="row">
                                <div class="form-group text-center">
                                    <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red" />
                                </div>
                            </div>
                            <div class="row p-1 justify-content-center">
                                <div class="col-1 align-self-center">
                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                        <span class="sr-only">Loading...</span>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col GoLeft">
                                    <uc1:uc_CustomGridview ID="DCompGridView" runat="server" OnSelectedIndexChanged="DCompGridView_OnSelectedIndexChanged" OnPageIndexChanged="DCompGridView_OnPageIndexChanged" OnRowDataBound="DCompGridView_OnRowDataBound" OnPositiveClicking="DCompGridView_RedeemClicking" OnNegetiveClicking="DCompGridView_VoidClicking" PositiveActionVisible="true" NegativeActionVisible="true" ActionVisible="false" CheckBoxVisible="false"/>
                                    <asp:HiddenField ID="hdnTransID" runat="server" />
                                    <asp:HiddenField ID="hdnCompAmount" runat="server" />
                                    <asp:HiddenField ID="hdnDataPrecision" runat="server" />
                                    <asp:HiddenField ID="hdnCurrency" runat="server" />
                                    <asp:HiddenField ID="hdnPitCompStatus" runat="server" />
                                    <asp:HiddenField ID="hdnTransDate" runat="server" />
                                    <asp:HiddenField ID="hdnOutlet" runat="server" />
                                    <asp:HiddenField ID="hdnProperty" runat="server" />
                                    <asp:HiddenField ID="hdnSelectedBucket" runat="server" Value="" />

                                    <input type="hidden" id="hdnRedeemDataPrecision" runat="server" />
                                    <input type="hidden" id="hdnRedeemNumericCurrency" runat="server" />                                                                
                                    <input type="hidden" id="hdnRedeemCoversionRate" runat="server" />
                                </div>
                            </div>
                            <div class="row">
                                <asp:Button ID="btnViewDetail" Font-Size="Small" Text="<%$Resources:VIEW_DETAIL %>" Width="200px" CssClass="btn btn-info" Style="margin-left: 30px;" runat="server" OnClick="btnViewDetail_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <uc2:ucMessage ID="ucAlert" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for View Detail button DComp modal-dialog-scrollable--%>

            <div id="ViewDetailModalDComp" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upDCompModal" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblOutletType_Comp" runat="server" Text="<%$Resources:OUTLET_TYPE_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtOutletType_Comp" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblCompItem" runat="server" Text="<%$Resources:COMP_ITEM_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtCompItem" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="Label5" runat="server" Text="<%$Resources:STATUS_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtStatus" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblIssueDate" runat="server" Text="<%$Resources:ISSUED_DATE %>"></asp:Label>
                                                <asp:TextBox ID="txtIssuedDate" CssClass="form-control form-control-sm" ReadOnly="true" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblIssuedAmount" runat="server" Text="<%$Resources:ISSUED_AMOUNT %>"></asp:Label>
                                                <div class="input-group">
                                                    <div class="input-group-prepend">
                                                        <asp:Label ID="lblActualIssuedAmount" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtIssuedAmount" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                </div> 
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblIssuedy" runat="server" Text="<%$Resources:ISSUED_BY %>"></asp:Label>
                                                <asp:TextBox ID="txtIssuedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblRedeemedDate" runat="server" Text="<%$Resources:REDEEMED_DATE%>"></asp:Label>
                                                <asp:TextBox ID="txtRedeemedDate" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblRedeemedAmount" runat="server" Text="<%$Resources:REDEEMED_AMOUNT %>"></asp:Label>
                                                <div class="input-group">
                                                    <div class="input-group-prepend">
                                                        <asp:Label ID="lblActualRedeemedAmount" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                    </div> 
                                                    <asp:TextBox ID="txtRedeemedAmount" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblRedeemedBy" runat="server" Text="<%$Resources:REDEEMED_BY %>"></asp:Label>
                                                <asp:TextBox ID="txtRedeemedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblProperty_Comp" runat="server" Text="<%$Resources:PROPERTY_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtProperty_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblCompRemaining" runat="server" Text="<%$Resources:COMP_REMAINING %>"></asp:Label>
                                                <div class="input-group">
                                                    <div class="input-group-prepend">
                                                        <asp:Label ID="lblActualCompRemaining" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtCompRemaining" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                </div> 
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblOutletName_Comp" runat="server" Text="<%$Resources:OUTLET_NAME_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtOutletName_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblExpirationDate" runat="server" Text="<%$Resources:EXPIRATION_DATE %>"></asp:Label>
                                                <asp:TextBox ID="txtExpirationDate" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="Label6" runat="server" Text="<%$Resources:COMP_VALUE %>"></asp:Label>
                                                <asp:TextBox ID="txtCompValue" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblCostToPlayer" runat="server" Text="<%$Resources:COST_TO_PLAYER %>"></asp:Label>
                                                <div class="input-group">
                                                    <div class="input-group-prepend">
                                                        <asp:Label ID="lblActualCostToPlayer" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                    </div>
                                                    <asp:TextBox ID="txtCostToPlayer" ReadOnly="true" CssClass="form-control form-control-sm text-align-right left-radius" runat="server"></asp:TextBox>
                                                </div> 
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblVoidedBy" runat="server" Text="<%$Resources:VOIDED_BY %>"></asp:Label>
                                                <asp:TextBox ID="txtVoidedBy" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblVoidedDate" runat="server" Text="<%$Resources:VOIDED_DATE %>"></asp:Label>
                                                <asp:TextBox ID="txtVoidedDate" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblReason_Comp" runat="server" Text="<%$Resources:REASON_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtReason_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblComments_Comp" runat="server" Text="<%$Resources:COMMENT_COLON %>"></asp:Label>
                                                <asp:TextBox ID="txtComments_Comp" ReadOnly="true" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"></asp:TextBox>

                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                                <asp:Label ID="lblCompNumber" runat="server" Text="<%$Resources:COMP_NUMBER %>"></asp:Label>
                                                <asp:TextBox ID="txtCompNumber" ReadOnly="true" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-4 col-sm-4 text-left">
                                            <div class="form-group">
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <%-- Model for redeem DComp --%>

            <div id="redeemDCompModalPopup" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header  bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="pnlRedeemDCompModalPopup1" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <asp:Panel ID="redeemDcomp" runat="server" Width="75%" Height="100%" Style="margin-left: 50px;">
                                            <div>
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
                                                            <asp:TextBox ID="txtrCompValue" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" Enabled="false" ></asp:TextBox>
                                                        </div> 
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
                                                            <asp:TextBox ID="txtAmounttoRedeem" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" MaxLength="10" onfocusout="return formatedRedeemAmount(this);" 
                                                            onpaste="return allowOnlyDecimal(this,event);" onkeypress="return allowOnlyDecimal(this,event);" onkeyup="return ValidateDeciamlScale(this);"  onchange="return ActualAmountToRedeem(this);"></asp:TextBox>  <%--AutoPostBack="true" OnTextChanged="txtAmounttoRedeem_TextChanged"--%>
                                                        </div> 
                                                    </td>
                                                </tr>
                                            </table>
                                            <div align="left" style="padding-top: 5px">
                                                <asp:Label ID="lblRedeemError" runat="server" ForeColor="Red">
                                                </asp:Label>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <asp:Button ID="btnRedeemCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                                     <button class="btn btn-info w-auto h-auto pull-right" id="redeem-authorizing" style="display: none" disabled>
                                        <span class="spinner-border spinner-border-sm"></span>
                                        <%= Localize("LBL_REDEEM_OK") %>
                                    </button>
                                    <asp:Button ID="btnRedeemOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnRedeemOK_Click" Text="<%$Resources:LBL_REDEEM_OK %>" OnClientClick="ShowRedeemLoadButton();"/>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

            <%-- Model for void Dcomp --%>

            <div id="voidDCompModalPopup" class="modal fade">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header bg-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="pnlVoidDCompModalPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <asp:Panel ID="pnlVoidInfo" runat="server" Width="90%" Style="margin-left: 50px;">
                                            <table>
                                                <tr>
                                                    <td></td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblCompDesc" runat="server"></asp:Label>
                                                    </td>
                                                </tr>

                                            </table>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlPopupValidation" runat="server" Width="100%" Style="margin-left: 50px; margin-top: 20px;" Visible="false">
                                            <table style="vertical-align: top; margin: 0 auto; width: 100%"
                                                border="0">
                                                <tr id="trPassword" runat="server" visible="false">
                                                    <td style="vertical-align: top; min-height: 40px;">
                                                        <%=Localize("LBL_PASSWORD_COLON") %>
                                                    </td>
                                                    <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="300px" TextMode="Password"></asp:TextBox>
                                                        <asp:Label ID="PasswordRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                                    </td>
                                                </tr>

                                                <tr id="trReason" runat="server" visible="false">
                                                    <td style="vertical-align: top; min-height: 40px;">
                                                        <%=Localize("REASON_COLON") %>
                                                    </td>
                                                    <td style="vertical-align: top; min-height: 40px; padding-bottom: 15px;">
                                                        <asp:DropDownList ID="ddlReason" runat="server" Width="300px" Height="28" DataTextField="Reason"
                                                            DataValueField="ID">
                                                        </asp:DropDownList>
                                                        <asp:Label ID="ReasonRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                                    </td>
                                                </tr>

                                                <tr id="trComment" runat="server" visible="false">
                                                    <td style="vertical-align: top;">
                                                        <%=Localize("COMMENT_COLON") %>
                                                    </td>
                                                    <td style="vertical-align: top; padding-bottom: 15px;">
                                                        <asp:TextBox ID="TxtAuthComment" runat="server" Width="300px" TextMode="MultiLine" Height="70px"></asp:TextBox>
                                                        <asp:Label ID="CommentRequired" runat="server" class="text-danger" Visible="false">*Required</asp:Label>
                                                    </td>
                                                </tr>

                                            </table>
                                        </asp:Panel>
                                    </div>
                                    <div class="row pt-2" style="padding-left: 40px;">
                                        <div class="col text-danger">
                                            <asp:Label ID="lblVoidError" runat="server" />
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <asp:Button ID="btnVoidCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                                    <button class="btn btn-info w-auto h-auto pull-right" id="void-authorizing" style="display: none" disabled>
                                        <span class="spinner-border spinner-border-sm"></span>
                                        <%= Localize("VOID") %>
                                    </button>
                                    <asp:Button ID="btnVoidOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="BtnVoidOK_Click" UseSubmitBehavior="False" Text="<%$Resources:VOID %>" OnClientClick="ShowVoidLoadButton();"/>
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
                            <h6 class="modal-title"></h6>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="UpdateAlertModelPopup" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div style="margin-left: 10px; text-align: center;">
                                        <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                                    </div>
                                    <div style="text-align: center; padding-top: 25px;">
                                        <asp:Button ID="btnStatusOk" runat="server" class="btn btn-info" Text="OK"
                                            OnClientClick="reloadPlayerTransactions();" Width="60px" />
                                    </div>
                                </div>                                
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>            
        </div>
    </div>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script type="text/javascript">
        var hidePropertyDropdown = false;
        function showLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("btnVoidOK").style.display = "none";
        }

        function RenderDatePicker() {
            $("#startDate").datepicker({
                format: 'mm/dd/yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#endDate').datepicker('setStartDate', null);
            });

            $("#endDate").datepicker({
                format: 'mm/dd/yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#startDate').datepicker('setEndDate', null);
            });

            var startDate = $("#txtStartDate").val();
            if (startDate != undefined && startDate != '') {
                var selectedStartDate = startDate.split('-').reverse().join('/');
                var newDate = new Date(selectedStartDate);
                newDate.setDate(newDate.getDate() + 1)
            }

            var endDate = $("#txtEndDate").val();
            if (endDate != undefined && endDate != '') {
                var selectedEndDate = endDate.split('-').reverse().join('/');
                var newDate = new Date(selectedEndDate);
                newDate.setDate(newDate.getDate() - 1)
            }
        }

        function ShowdvDatesForCustomDateRange() {
            var selectedText = $.trim($("#ctl00_ContentPlaceHolder1_ddlDateRange option:selected").text());
            var selectedVal = $.trim($("#ctl00_ContentPlaceHolder1_ddlDateRange option:selected").val());
            if (selectedVal != "0" && selectedText == 'Custom') {
                $('#ctl00_ContentPlaceHolder1_dvFromDate').show();
                $('#ctl00_ContentPlaceHolder1_dvToDate').show();
            }
        }

        function DateRangeOnChnage() {
            $("#ctl00_ContentPlaceHolder1_ddlDateRange").change(function () {
                $('#ctl00_ContentPlaceHolder1_txtStartDate').val('');
                $('#ctl00_ContentPlaceHolder1_txtEndDate').val('');
                $('#ctl00_ContentPlaceHolder1_dvFromDate').hide();
                $('#ctl00_ContentPlaceHolder1_dvToDate').hide();
                ShowdvDatesForCustomDateRange();                
            });
        }     
        
        function RenderMultiSelectDropDown() {
            $('#<%=lstBuckets.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                selectAllNumber: false,
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllBucketSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });

            $('#<%=lstStatus.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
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
                buttonClass: 'form-control form-control-sm text-left property-class',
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

            $('.property-class').click(function (e) {
                hidePropertyDropdown = true;
                $('#<%=btnGetResult.ClientID%>').prop("disabled", true);
                $(this).next('.dropdown-menu').show();
                e.stopPropagation();
            })

            $('.property-class').next('.dropdown-menu').mouseleave(function () {
                t = setTimeout(function () {
                    hidePropertyDropdown = true;
                }, 100);                
            })

            $("html").click(function () {
                if (hidePropertyDropdown)
                {
                    hidePropertyDropdown = false;
                    ShowProgress();
                    $('.dropdown-menu').hide();
                    $('#<%=btnPropertyChange.ClientID%>').click();
                }
            });
        }

        function SetMultiselectDropdown() {
			$(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
            $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
        }

        $(document).ready(function () {           
            RenderMultiSelectDropDown();
            DateRangeOnChnage();
            SetMultiselectDropdown();
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {                              
                RenderMultiSelectDropDown();
                DateRangeOnChnage();
                ShowdvDatesForCustomDateRange();
                SetMultiselectDropdown();                
            })
        });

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
                        url: 'DashBoardDiscretionaryComps.aspx/GetFormattedAmount',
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
   


</asp:Content>
