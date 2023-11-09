<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="GroupProfitability.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupProfitability" %>

<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="cgv" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <link href="CSS/manage-group.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .dateStyle {
            margin-left: -2% !important;
        }
    </style>
     <script type="text/javascript">        
        function ShowWaitAnimation() {
            document.getElementById("pageSpinner").style.display = "block";
        }
     </script>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row grp-ptrn">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("GROUP_PROFITABILITY")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body" id="expandCard">
                    <div class="row">
                        <div class="col-12 col-md-12s">
                            <div class="card">
                                <div class="card-header" style="margin-top: 0">
                                    <div class="row">
                                        <div class="col-12 col-md-12">
                                            <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                        </div>
                                        <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                        </div>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <asp:UpdatePanel ID="updDashTier" runat="server" UpdateMode="Conditional">
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="downloadSample" />
                                        </Triggers>
                                        <ContentTemplate>
                                            <div class="row form-group p-1">
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblUniversalPlayerId" runat="server" Text='<%$Resources:UNIVERSALID%>'></asp:Label>
                                                    <asp:TextBox ID="txtUniversalPlayerId" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3 mt-3 pt-1 ">
                                                    <asp:Button runat="server" CssClass="btn btn-info h-auto w-auto" Text="<%$Resources:GetResult%>" UseSubmitBehavior="false" ID="btnGetResult" OnClick="btnGetResult_Click" data-dismiss="modal" OnClientClick="ShowWaitAnimation();" />
                                                </div>
                                                <div class="form-group offset-5 col-1 col-md-1 mt-3 pt-1 ">
                                                    <asp:LinkButton runat="server" ID="downloadSample" class="btn h-auto w-auto pull-right" ToolTip="<%$Resources:Download %>" OnClick="btnDownload_Click">
                                                        <i class="fa fa-2x fa-download text-primary"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                            <div class="row pt-3 justify-content-around">
                                                <div class="col-1 d-flex justify-content-center text-center">
                                                    <div class="col-12 col-md-12 text-left text-info align-content-center" id="pageSpinner" style="display: none">
                                                        <span class="spinner-border spinner-border-sm" style="width: 3rem; height: 3rem;"></span>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row pt-3 justify-content-center">
                                                <div class="col-3 d-flex justify-content-center text-center">
                                                    <h3 class="card-title font-weight-bold align-content-center"><u><%= Localize("ProfitabilityDetail") %></u></h3>
                                                </div>
                                            </div>
                                            <div class="row pt-3 justify-content-center">
                                                <div class="span6">
                                                </div>
                                            </div>
                                            <div class="row form-group justify-content-around">
                                                <div class="col-3 col-md-3">
                                                    <asp:Label ID="lblRevenue" runat="server" Text="<%$Resources:Revenue%>"></asp:Label>
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtRevenue" Width="100%" runat="server" ReadOnly="true" placeholder="$XXX.XX"></asp:TextBox>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:Label ID="lblExpense" runat="server" Text="<%$Resources:Expense%>"></asp:Label>
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtExpense" runat="server" Width="100%" ReadOnly="true" placeholder="$XXX.XX"></asp:TextBox>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:Label ID="lblGroupProfitability" runat="server" Text="<%$Resources:GroupProfitability%>"></asp:Label>
                                                    <asp:TextBox class="form-control form-control-sm" Width="100%" ID="txtGroupProfitability" ReadOnly="true" runat="server" placeholder="$XXX.XX"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row justify-content-around pt-4">
                                                <div class="col-5 border border-Black justify-content-center text-center">
                                                    <asp:Label ID="lblRevenueOnGrid" runat="server" Style="font-weight: 700;" Text="<%$Resources:Revenue%>" Visible="false"></asp:Label>
                                                    <cgv:uc_CustomGridview ID="revenueGrid" runat="server" Height="350px" Width="100%" ShowFooter="false" OnRowDataBound="revenueGrid_RowDataBound" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" OnPageIndexChanging="revenueGrid_PageIndexChanging" />
                                                </div>
                                                <div class="col-2">
                                                    <div class="span6">
                                                    </div>
                                                    <div class="span6">
                                                    </div>
                                                </div>
                                                <div class="col-5 border border-Black justify-content-center text-center">
                                                    <asp:Label ID="lblExpenseOnGrid" runat="server" Style="font-weight: 700;" Text="<%$Resources:Expense%>" Visible="false"></asp:Label>
                                                    <cgv:uc_CustomGridview ID="expenseGrid" runat="server" Height="350px" Width="100%" OnRowDataBound="expenseGrid_RowDataBound" ShowFooter="false" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" OnPageIndexChanging="expenseGrid_PageIndexChanging" />
                                                </div>
                                            </div>
                                            <div class="row pt-3">
                                                <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                </div>                                                
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                    <uc:Message runat="server" ID="CommonPopup" OnCancel="CancelProfitabilityView" Visible="false" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
</asp:Content>
