<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ConfigureProfitability.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigureProfitability" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style type="text/css">
        select[id*='lstIncludedExpense'] option {
            white-space: normal;
        }

        select[id*='lstEventsNotIncluded'] option {
            white-space: normal;
        }

        select[id*='lstNotIncludedExpense'] option {
            white-space: normal;
        }

        select[id*='lstEventsIncluded'] option {
            white-space: normal;
        }

        .multiselect-container {
            width: 100% !important;
        }      
    </style>
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <asp:UpdatePanel runat="server" ID="upExclusionGrid" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="bootstrap-iso" runat="server" id="dvConfigureProfitability">
                            <div class="container-fluid">
                                <div class="card-header">
                                    <h3 class="card-title"><%=Localize("ConfigProfitability")%></h3>
                                </div>
                                <div class="card-body">
                                    <asp:Panel ID="pnlConfiguration" runat="server">
                                        <div class="row">
                                            <div class="col-6">
                                                <div class="row justify-content-center">
                                                    <div class="col-4">
                                                        <asp:Label ID="lblCrrncy" runat="server" Text="<%$Resources: Currency %>"></asp:Label>
                                                        <asp:DropDownList ID="ddlEBucketCurrency" CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="true" Enabled="true" TabIndex="1" onchange="ShowWaitAnimation();" OnSelectedIndexChanged="ddlEBucketCurrency_SelectedIndexChanged"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-4">
                                                        <asp:Label ID="lblPrcsion" runat="server" Text="<%$Resources:Precision%>"></asp:Label>
                                                        <asp:TextBox ID="txtEBucketPrecision" CssClass="form-control form-control-sm" onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57" runat="server" ValidationGroup="Save" TextMode="Number" min="0" TabIndex="2"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row p-2">
                                            <div class="col text-center">
                                                <h5>
                                                    <asp:Label ID="lblRevenueHeader" CssClass="font-weight-bolder" runat="server" Text="<%$Resources:Revenue%>"></asp:Label>
                                                </h5>
                                            </div>
                                        </div>

                                        <div class="row justify-content-center">
                                            <div class="col-4">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:Label ID="lblExcludedHeader" runat="server" Text="<%$Resources:NotIncluded%>"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-12 col-md-12">
                                                        <asp:TextBox ID="txtNotIncludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchNotIncludedRevenue()" onsearch="SearchNotIncludedRevenue()"
                                                            MaxLength="80" runat="server" placeholder="Search" TabIndex="3"></asp:TextBox>
                                                        <asp:ListBox ID="lstEventsNotIncluded" runat="server" AutoPostBack="true" Height="130px" CssClass="form-control form-control-sm border-top-0" Width="100%" SelectionMode="Multiple" TabIndex="4"></asp:ListBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-2 align-self-center">
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="btnAddOne" class="btn h-auto w-auto" ToolTip="<%$Resources:Include%>" OnClientClick="ShowWaitAnimation();" OnClick="btnAddOne_Click">
                                                    <i class="fa fa-2x fa-angle-right text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="btnAddAll" class="btn h-auto w-auto" ToolTip="<%$Resources:IncludeAll%>" OnClientClick="ShowWaitAnimation();"
                                                            OnClick="btnAddAll_Click">
                                                    <i class="fa fa-2x fa-angle-double-right text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>

                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnRemoveAll" class="btn h-auto w-auto" ToolTip="<%$Resources:ExcludeAll%>" OnClientClick="ShowWaitAnimation();" OnClick="btnRemoveAll_Click">
                                                    <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="btnRemoveOne" class="btn h-auto w-auto" ToolTip="<%$Resources:Exclude%>" OnClientClick="ShowWaitAnimation();" OnClick="btnRemoveOne_Click">
                                                    <i class="fa fa-2x fa-angle-left text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-4">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:Label ID="lblIncludedHeader" runat="server" Text="<%$Resources:Included%>"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="col-12 col-md-12">
                                                    <asp:TextBox ID="txtIncludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchIncludeRevenue()" onsearch="SearchIncludeRevenue()"
                                                        MaxLength="80" runat="server" placeholder="Search" TabIndex="5"></asp:TextBox>
                                                    <asp:ListBox ID="lstEventsIncluded" runat="server" AutoPostBack="true" Height="130px" CssClass="form-control form-control-sm border-top-0" Width="100%" SelectionMode="Multiple" TabIndex="6"></asp:ListBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row text-center p-2">
                                            <div class="col">
                                                <h5>
                                                    <asp:Label ID="lblExpenseHeader" CssClass="font-weight-bolder" runat="server" Text="<%$Resources:Expense%>"></asp:Label>
                                                </h5>
                                            </div>
                                        </div>

                                        <div class="row justify-content-center">
                                            <div class="col-4">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:Label ID="lblNotIncludedExpense" runat="server" Text="<%$Resources:NotIncluded%>"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-12 col-md-12">
                                                        <asp:TextBox ID="txtNotIncludedExpenseFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchNotIncludedExpense()" onsearch="SearchNotIncludedExpense()"
                                                            MaxLength="80" runat="server" placeholder="Search" TabIndex="7"></asp:TextBox>
                                                        <asp:ListBox ID="lstNotIncludedExpense" runat="server" AutoPostBack="true" Height="130px" CssClass="form-control form-control-sm border-top-0" Width="100%" SelectionMode="Multiple" TabIndex="8"></asp:ListBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-2 align-self-center">
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="imgSingleRightExpense" class="btn h-auto w-auto" ToolTip="<%$Resources:Include%>" OnClientClick="ShowWaitAnimation();" OnClick="btnAddOneExpense_Click">
                                                    <i class="fa fa-2x fa-angle-right text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="imgDoubleRightExpense" class="btn h-auto w-auto" ToolTip="<%$Resources:IncludeAll%>" OnClientClick="ShowWaitAnimation();" OnClick="btnAddAllExpense_Click">
                                                    <i class="fa fa-2x fa-angle-double-right text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="imgDoubleLeftExpense" class="btn h-auto w-auto" ToolTip="<%$Resources:ExcludeAll%>" OnClientClick="ShowWaitAnimation();" OnClick="btnRemoveAllExpense_Click">
                                                    <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="imgSingleLeftExpense" class="btn h-auto w-auto" ToolTip="<%$Resources:Exclude%>" OnClientClick="ShowWaitAnimation();" OnClick="btnRemoveOneExpense_Click">
                                                    <i class="fa fa-2x fa-angle-left text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-4">
                                                <div class="row">
                                                    <div class="col-6">
                                                        <asp:Label ID="lblIncludedExpenseHeader" runat="server" Text="<%$Resources:Included%>"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-12 col-md-12">
                                                        <asp:TextBox ID="txtIncludedExpenseFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchIncludedExpense()" onsearch="SearchIncludedExpense()"
                                                            MaxLength="80" runat="server" placeholder="Search" TabIndex="9"></asp:TextBox>
                                                        <asp:ListBox ID="lstIncludedExpense" runat="server" AutoPostBack="true" Height="130px" CssClass="form-control form-control-sm border-top-0" Width="100%" SelectionMode="Multiple" onchange="ShowWaitAnimation();" OnSelectedIndexChanged="lstIncludedExpense_SelectedIndexChanged" TabIndex="10"></asp:ListBox>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                        <div class="row form-group">
                                            <div class="col-12 col-md-12 text-center text-info" id="pageSpinner" style="display: none">
                                                <span class="spinner-border spinner-border-sm" style="width: 3rem; height: 3rem;"></span>
                                            </div>
                                        </div>
                                        <div class="row justify-content-end">
                                            <div class="col-5">
                                                <div class="row">
                                                    <div class="col-8">
                                                        <span><%=Localize("CONSOLIDATED_BUCKET") %></span>
                                                        <asp:ListBox runat="server" ID="ddlBucketType" SelectionMode="Multiple" Height="100%" CssClass="border-0" Width="100%" Visible="true" TabIndex="11"></asp:ListBox>
                                                    </div>
                                                    <div class="col-2" style="margin-top: 20px;">
                                                        <asp:Button ID="btnAddUpdate" ValidationGroup="Save" runat="server" Text="<%$Resources:Global, AddOrUpdate%>" CssClass="btn btn-sm btn-info" OnClick="btnAddUpdate_Click" OnClientClick="ShowWaitAnimation();" Enabled="false" TabIndex="12" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <div class="row form-group">
                                    <div class="col text-center">
                                        <asp:Label ID="lblExpenseBucketMapping" runat="server" Text="<%$Resources: ExpenseBucketMapping %>" Font-Bold="true" Font-Underline="true"></asp:Label>
                                    </div>
                                </div>
                                <div class="row justify-content-center">
                                    <div class="col-6">
                                        <uc1:uc_CustomGridview ID="customViewExpenseBucketMapping" runat="server" PageSize="6" OnRowDataBound="customViewExpenseBucketMapping_RowDataBound" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" TabIndex="13" OnPageIndexChanged="customViewExpenseBucketMapping_PageIndexChanged" OnPageIndexChanging="customViewExpenseBucketMapping_PageIndexChanging" />
                                    </div>
                                </div>                                
                                <div class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <asp:Label ID="lblEBMessage" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel%>" CssClass="btn btn-sm btn-secondary" OnClientClick="ShowWaitAnimation();" OnClick="btnCancel_Click" TabIndex="15" />
                                    <asp:Button ID="btnSave" ValidationGroup="Save" runat="server" Text="<%$Resources:Global, Save%>" OnClientClick="ShowWaitAnimation();"
                                        CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" TabIndex="14"></asp:Button>
                                </div>
                                <div class="row pt-5">
                                </div>
                            </div>
                        </div>
                        <uc:Message ID="ucMessage" runat="server" OnClientClick="ShowWaitAnimation();" OnCancel="MessagePopUp_Cancel" OnProceed="ucMessage_Proceed" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>   
    <script type="text/javascript">
        function RenderddlBucketTypeDropDown() {
            $('#<%=ddlBucketType.ClientID%>').multiselect({
                buttonClass: 'form-control  form-control-sm text-left',
                buttonWidth: '100%',
                includeSelectAllOption: true,
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Globalize("AllSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>',
                enableFiltering: true,
                enableCaseInsensitiveFiltering: true,
                maxHeight: 400,
                includeFilterClearBtn: true
            });
        }

        function SearchNotIncludedExpense() {

            var selectionEl = document.getElementById('<%= lstNotIncludedExpense.ClientID %>');
            var tb = document.getElementById('<%= txtNotIncludedExpenseFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchIncludedExpense() {

            var selectionEl = document.getElementById('<%= lstIncludedExpense.ClientID %>');
            var tb = document.getElementById('<%= txtIncludedExpenseFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchIncludeRevenue() {

            var selectionEl = document.getElementById('<%= lstEventsIncluded.ClientID %>');
            var tb = document.getElementById('<%= txtIncludedFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function SearchNotIncludedRevenue() {

            var selectionEl = document.getElementById('<%= lstEventsNotIncluded.ClientID %>');
            var tb = document.getElementById('<%= txtNotIncludedFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        function ShowWaitAnimation() {
            document.getElementById("pageSpinner").style.display = "block";
        }

        $(document).ready(function () {
            RenderddlBucketTypeDropDown();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                RenderddlBucketTypeDropDown();
            }
        });
    </script>
</asp:Content>
