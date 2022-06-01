<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="OutletPosMapping.aspx.cs" Inherits="Ati.Oasis.Loyalty.WebApp.OutletPosMapping" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="OutletPosMapping" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function SearchList() {
            var selection = document.getElementById('<%= lstOutlets.ClientID %>');
            var tb = document.getElementById('<%= txtSearchOutlets.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            var $el = $(selection);
            if (!$el.data("options")) {
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        $(document).ready(function () {
            SearchList();
            RenderMultiSelectDropDown();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                SearchList();
                RenderMultiSelectDropDown();
            }
        });

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }
        function isDecimalKey(evt) {

            var charCode = (evt.which) ? evt.which : event.keyCode;
            if (charCode == 46 && evt.srcElement.value.split('.').length > 1) {
                return false;
            }
            if (evt.srcElement.value.split('.').length > 1 && evt.srcElement.value.split('.')[1].length > 1) {
                return false;
            }
            if (charCode != 46 && charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;

        }

        function isValidNumber(event) {
            var clipboardData = event.clipboardData || window.clipboardData;
            var pastedData = clipboardData.getData('Text');
            if (pastedData.match(/^\d+$/)) {
                return true;
            }
            return false;
        }

        function RenderMultiSelectDropDown() {
            $('#<%=ddlBucketViews.ClientID %>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                dropUp: false,
                maxHeight: 400,
                filterPlaceholder: '<%= Globalize("Search") %>',
                enableFiltering: true,
                enableCaseInsensitiveFiltering: true,
                onChange: function (option, checked, select) {
                    $('#<%=ddlBucketViews.ClientID %>').click();
                },
                templates: {
                    filterClearBtn: '',
                    filter: '<div class="row m-1"><div class="col-12"><input type="text" style="width:100%" class="form-control m-auto"/></div></div>',
                    li: '<li><a tabindex="0"><label class="text-left" style="width:100%;"></label></a></li>',
                }
            });
        }
        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        };
    </script>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Payment Identifier-Bucket Mapping</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtSearchOutlets" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:ListBox ID="lstOutlets" runat="server" onchange="ShowProgress()" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 492px; border-top: none;" OnSelectedIndexChanged="lstOutlets_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOutletTypes" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutletTypes %>" OnClick="btnOutletTypes_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOutlets" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutlet %>" OnClick="btnOutlets_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnPosMapping" runat="server" CssClass="nav-link active" Text="<%$Resources:Global, PaymentMapping %>" OnClick="btnPosMapping_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCompItems" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageCompItems %>" OnClick="btnCompItems_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTerminalGroupMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, RevenueCenterGroupMapping %>" OnClick="btnTerminalGroupMapping_Click" />
                                        </li>
                                    </ul>
                                </div>

                                <div class="card-body" style="min-height: 425px;">
                                    <div class="row">
                                        <div class="col-4 col-md-4">
                                            <div class="form-group">
                                                <asp:Label ID="lblBucket" runat="server" Text="<%$Resources:PaymentIdentifier%>" />
                                                <asp:DropDownList runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlPaymentIdentifier_SelectedIndexChanged" AutoPostBack="true" ID="ddlPaymentIdentifier">
                                                    <asp:ListItem Text="<%$Resources:Global, Select %>"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-4 col-md-4">
                                            <div class="form-group">
                                                <asp:Label ID="lblBucketView" runat="server" Text="<%$Resources:Global, Bucket %>" />
                                                <asp:DropDownList runat="server" CssClass="form-control form-control-sm" AutoPostBack="false" ID="ddlBucketViews">
                                                    <asp:ListItem Text="<%$Resources:Global, NoneSelected %>"></asp:ListItem>
                                                </asp:DropDownList>

                                            </div>
                                        </div>

                                        <div class="col-4 col-md-4">
                                            <div class="form-group">
                                                <asp:Label ID="lblRatio" runat="server" Text="<%$Resources:Ratio%>" />
                                                <asp:TextBox ID="txtRatio" runat="server" CssClass="form-control form-control-sm" onkeypress="return isDecimalKey(event)" MaxLength="18"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row justify-content-center">
                                        <div class="col-1 align-self-center">
                                            <div class="spinner-border text-success" style="display: none;" id="page-spinner" role="status">
                                                <span class="sr-only">Loading...</span>
                                            </div>
                                        </div>
                                    </div>

                                    <asp:Panel ID="pnlConfigurePaymentMapping" runat="server">
                                        <div class="row">
                                            <div class="col col-md">
                                                <asp:UpdatePanel runat="server" ID="upPaymentMapping" UpdateMode="Conditional">
                                                    <ContentTemplate>
                                                        <div class="row justify-content-center pt-5">
                                                            <div class="col col-md text-center font-weight-bolder">
                                                                <u><%= Localize("OutletBucketViewMapping") %></u>
                                                            </div>
                                                        </div>

                                                        <div class="row justify-content-center pt-12">
                                                            <div class="col  col-md align-content-center mw-100">
                                                                <asp:GridView ID="gvOutletPosMapping" runat="server" UseAccessibleHeader="true" AutoGenerateColumns="false" DataKeyField="PaymentMethodId" CssClass="table table-head-fixed text-nowrap" GridLines="None">
                                                                    <Columns>
                                                                        <asp:TemplateField>
                                                                            <HeaderTemplate>
                                                                                <div>
                                                                                    <%= GetLocalResourceObject("PaymentIdentifier") %>
                                                                                </div>
                                                                            </HeaderTemplate>
                                                                            <ItemTemplate>
                                                                                <asp:HiddenField Value='<%# DataBinder.Eval(Container.DataItem, "PaymentMethodId") %>' ID="hdnPaymentMethodId" runat="server" />
                                                                                <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "DisplayName") %>' runat="server">
                                    <%# DataBinder.Eval(Container.DataItem, "DisplayName").ToString().Length > 20 ? DataBinder.Eval(Container.DataItem, "DisplayName").ToString().Substring(0, 20) + ".." : DataBinder.Eval(Container.DataItem, "DisplayName") %>
                                                                                </asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>

                                                                        <asp:TemplateField>
                                                                            <HeaderTemplate>
                                                                                <div>
                                                                                    <%= Globalize("Bucket") %> Display Name
                                                                                </div>
                                                                            </HeaderTemplate>
                                                                            <ItemTemplate>
                                                                                <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "BucketView") %>' runat="server">
                                    <%# DataBinder.Eval(Container.DataItem, "BucketView").ToString().Length > 20 ? DataBinder.Eval(Container.DataItem, "BucketView").ToString().Substring(0, 20) + ".." : DataBinder.Eval(Container.DataItem, "BucketView") %>
                                                                                </asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField>
                                                                            <HeaderTemplate>
                                                                                <div>
                                                                                    <%= GetLocalResourceObject("Ratio") %>
                                                                                </div>
                                                                            </HeaderTemplate>
                                                                            <ItemTemplate>
                                                                                <asp:HiddenField Value='<%# DataBinder.Eval(Container.DataItem, "Ratio") %>' ID="hdnratio" runat="server" />
                                                                                <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "Ratio") %>' runat="server" Width="100%">
                                  <%# DataBinder.Eval(Container.DataItem, "Ratio").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Ratio").ToString().Substring(0, 10)+".." : DataBinder.Eval(Container.DataItem, "Ratio") %>
                                                                                </asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                    <EmptyDataTemplate>
                                                                        <div class="text-center">
                                                                            <span><%= Localize("OutletBucketViewMappingNotConfigured") %></span>
                                                                        </div>
                                                                    </EmptyDataTemplate>
                                                                    <HeaderStyle Wrap="False" />
                                                                </asp:GridView>
                                                            </div>
                                                        </div>

                                                        <div class="row pt-3 justify-content-center">
                                                            <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="successmessage">
                                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                                <asp:Label ID="lblOutletPosMappingSuccessMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="row pt-3 justify-content-center">
                                                            <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                                <asp:Label ID="lblOutletPosMappingErrorMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="ShowProgress();" OnClick="btnCancelPage_Click" />
                                    <asp:Button ID="btnDeletePaymentMapping" runat="server" Text="Delete" Visible="false" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-danger" OnClick="btnDeletePaymentMapping_Click" />
                                    <asp:Button ID="btnAddPaymentMapping" runat="server" Text="Add" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnAddPaymentMapping_Click" />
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
     <div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Payment Mapping</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("ContinueText") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn small btn-secondary" OnClick="btnDialogCancel_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="btn small btn-primary" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidFilter" runat="server" />
    <uc:Message runat="server" ID="CommonPopup" OnCancel="ucMessage_Cancel" Visible="false" />

</asp:Content>
