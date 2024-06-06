<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageADGroups.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageADGroups" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="manageAdGroup" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" language="javascript">
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstADGroup.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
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
                    <h3 class="card-title">Manage AD Groups</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstADGroup" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 81%; border-top: none;" OnSelectedIndexChanged="lstADGroup_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools pb-2">
                                        <asp:LinkButton ID="btnAddADGroup" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Ad Group" OnClick="btnAddADGroup_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnDeleteADGroup" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="Delete Ad Group" OnClick="btnDeleteADGroup_Click1">
                                            <i class="fa fa-trash"></i>     
                                        </asp:LinkButton>

                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 300px;">
                                    <asp:Panel ID="pnlInnerBucket" runat="server">
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblActiveDirectoryGroup" runat="server" Text="Active Directory Group"></asp:Label>
                                                <asp:TextBox ID="txtActiveDirectoryGroup" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                                <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-2 col-md-2 form-check mt-3">
                                                <asp:CheckBox ID="checkBoxGlobal" Text="Global" runat="server"></asp:CheckBox>
                                            </div>
                                            <div class="col-2 col-md-2 form-check mt-3">
                                                <asp:CheckBox ID="checkBoxActive" Text="Active" runat="server" Visible="false"></asp:CheckBox>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

    <asp:HiddenField ID="hidADGroupID" runat="server" />
</asp:Content>
