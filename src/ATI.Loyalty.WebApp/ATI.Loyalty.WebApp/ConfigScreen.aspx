<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigScreen.aspx.cs" Inherits="ATI.Loyalty.WebApp.VariableDetails" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstUniversalVariables.ClientID %>');
            var tb = document.getElementById('<%= txtVariableFilter.ClientID %>');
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
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Universal Variable List</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:TextBox ID="txtVariableFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstUniversalVariables" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstUniversalVariables_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel ID="pnlInnerVariable" runat="server">
                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblVariableId" runat="server" Text="Universal Variable ID"></asp:Label>
                                                <asp:TextBox ID="txtVariableId" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblCode" runat="server" Text="Code"></asp:Label>
                                                <asp:TextBox ID="txtCode" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblValue1" runat="server" Text="Value 1"></asp:Label>
                                                <asp:TextBox ID="txtValue1" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblValue2" runat="server" Text="Value 2"></asp:Label>
                                                <asp:TextBox ID="txtValue2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblGroupFlagDictionary" runat="server" Text="Group Flag Dictionary"></asp:Label>
                                                <asp:TextBox ID="txtGroupFlagDictionary" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Wrap="true"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-12 col-sm-12 text-center">
                                                <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnGotoConfigurationDetail" runat="server" Text="Go to Universal Configuration Detail" CssClass="btn btn-sm btn-primary" PostBackUrl="~/ConfigDetailsScreen.aspx" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

    <asp:HiddenField ID="hidPropertyID" runat="server" />
</asp:Content>
