<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigDetailsScreen.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigDetailsScreen" %>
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
                    <h3 class="card-title">Manage Config Details</h3>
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
                                    <asp:Panel ID="Panel1" runat="server">
                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblConfigDetailId" runat="server" Text="Config Detail ID"></asp:Label>
                                                <asp:TextBox ID="txtConfigDetailId" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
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
                                                <asp:Label ID="lblValue3" runat="server" Text="Value 3"></asp:Label>
                                                <asp:TextBox ID="txtValue3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblValue4" runat="server" Text="Value 4"></asp:Label>
                                                <asp:TextBox ID="txtValue4" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblValue5" runat="server" Text="Value 5"></asp:Label>
                                                <asp:TextBox ID="txtValue5" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>    
                                            </div>
                                        </div>
                                         <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblValue6" runat="server" Text="Value 6"></asp:Label>
                                                <asp:TextBox ID="txtValue6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblGroupFlagDictionary" runat="server" Text="Group Flag Dictionary"></asp:Label>
                                                <asp:TextBox ID="txtGroupFlagDictionary" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>    
                                            </div>
                                        </div>
                                         <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>    
                                            </div>
                                             <div class="col-6 col-md-6" style="padding-top:15px">
                                                 <asp:CheckBox ID="chkActive" runat="server" Text="Active"  />
                                             </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-primary" OnClick="btnSave_Click" />
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-info" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnReturnToConfiguration" PostBackUrl="~/ConfigScreen.aspx" runat="server" Text="Return to Universal Variable" CssClass="btn btn-sm btn-secondary" OnClick="btnReturnToConfiguration_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidPropertyID" runat="server" />
</asp:Content>
