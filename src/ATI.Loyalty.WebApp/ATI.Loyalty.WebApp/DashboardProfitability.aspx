<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardProfitability.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashboardProfitability" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="cgv" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">
    <style type="text/css">
        .dateStyle {
            margin-left: -2% !important;
        }
    </style>

    <script type="text/javascript">
        function RenderMultiSelectDropDown() {
            $('#<%=lstProperty.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                numberDisplayed: 1,
                includeSelectAllOption: true,
                nonSelectedText: '<%= Globalize("NoneSelected")%>',
                nSelectedText: '<%= Globalize("Selected")%>',
                allSelectedText: '<%= Globalize("AllSelected")%>',
                selectAllText: '<%= Globalize("SelectAll")%>'
            });
        }

        function ShowWaitAnimation() {
            document.getElementById("pageSpinner").style.display = "block";
        }

        function DateRange_OnChange() {
            $("#ctl00_ContentPlaceHolder1_ddlTimeFrame").change(function () {
                $('#ctl00_ContentPlaceHolder1_txtStartDate').val('');
                $('#ctl00_ContentPlaceHolder1_txtEndDate').val('');
                $('#ctl00_ContentPlaceHolder1_dvFromDate').hide();
                $('#ctl00_ContentPlaceHolder1_dvToDate').hide();
                ShowCustomDateRange();
            });
        }

        function ShowCustomDateRange() {
            var selectedText = $.trim($("#ctl00_ContentPlaceHolder1_ddlTimeFrame option:selected").text());
            if (selectedText != null && selectedText == 'Custom') {
                $('#ctl00_ContentPlaceHolder1_dvFromDate').show();
                $('#ctl00_ContentPlaceHolder1_dvToDate').show();
            }
        }

        $(document).ready(function () {
            RenderMultiSelectDropDown();
            DateRange_OnChange();
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDown();
                DateRange_OnChange();
            })
        });
    </script>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("Profitability") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <asp:UpdatePanel ID="updDashTier" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="row form-group p-1">
                                <div class="col-3 col-md-3">
                                    <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:Property %>"></asp:Label>
                                    <asp:ListBox runat="server" ID="lstProperty" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%"></asp:ListBox>
                                </div>
                                <div class="col-3 col-md-3">
                                    <asp:Label ID="lblTimeFrame" runat="server" Text="<%$Resources:Timeframe %>"></asp:Label>
                                    <asp:DropDownList runat="server" ID="ddlTimeFrame" Width="100%" AutoPostBack="True" CssClass="form-control form-control-sm">
                                    </asp:DropDownList>
                                </div>
                                <div class="col-3 col-md-3" id="dvFromDate" runat="server">
                                    <div class="form-group">
                                        <asp:Label ID="lblStartDate" runat="server" Text="<%$Resources:FromDate %>"></asp:Label>
                                        <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtStartDate" placeholder="<%$Resources:FromDatePlaceHolder %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                            <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-3 col-md-3" id="dvToDate" runat="server">
                                    <asp:Label ID="lblEndDate" runat="server" Text="<%$Resources:ToDate %>"></asp:Label>
                                    <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                        <asp:TextBox ID="txtEndDate" placeholder="<%$Resources:ToDatePlaceHolder %>" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                        <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-3 col-md-3 align-self-end">
                                    <asp:CheckBox CssClass="checkbox" ID="chkLinkedPlayer" runat="server"></asp:CheckBox>
                                    <asp:Label ID="lblLinkedPlayer" runat="server" Text="<%$Resources:LinkedPlayer%>"></asp:Label>
                                </div>
                            </div>

                            <div class="row pt-1 justify-content-center">
                                <div class="col-1 d-flex justify-content-center text-center">
                                    <asp:Button runat="server" CssClass="btn btn-info h-auto w-auto" Text="<%$Resources:GetResult%>" UseSubmitBehavior="false" ID="btnGetResult" OnClick="btnGetResult_Click" data-dismiss="modal" OnClientClick="ShowWaitAnimation();" />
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
                            <div class="row justify-content-center">
                                <div class="col-3 d-flex justify-content-center text-center">
                                    <asp:Label runat="server" ID="lblTripDetail" CssClass="card-title font-weight-bold"></asp:Label>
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
                                    <asp:Label ID="lblPlayerProfitability" runat="server" Text="<%$Resources:PlayerProfitability%>"></asp:Label>
                                    <asp:TextBox class="form-control form-control-sm" Width="100%" ID="txtPlayerProfitability" ReadOnly="true" runat="server" placeholder="$XXX.XX"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row justify-content-around pt-4">
                                <div class="col-4 border border-Black justify-content-center text-center">
                                    <asp:Label ID="lblRevenueOnGrid" runat="server" style="font-weight:700;" Text="<%$Resources:Revenue%>" Visible ="false"></asp:Label>
                                    <cgv:uc_CustomGridview ID="revenueGrid" runat="server" Height="350px" Width="100%" ShowFooter ="false" OnRowDataBound="revenueGrid_RowDataBound" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" OnPageIndexChanging="revenueGrid_PageIndexChanging"/>
                                </div>
                                <div class="col-2">
                                    <div class="span6">
                                    </div>
                                    <div class="span6">
                                    </div>
                                </div>
                                <div class="col-4 border border-Black justify-content-center text-center">
                                    <asp:Label ID="lblExpenseOnGrid" runat="server" style="font-weight:700;" Text="<%$Resources:Expense%>" Visible ="false"></asp:Label>
                                    <cgv:uc_CustomGridview ID="expenseGrid" runat="server" Height="350px" Width="100%" OnRowDataBound="expenseGrid_RowDataBound" ShowFooter="false" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" OnPageIndexChanging="expenseGrid_PageIndexChanging"/>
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
</asp:Content>

