<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageFunctionAuthorization.aspx.cs" Inherits="HA.HALo.WebApp.ManageFunctionAuthorization" %>

<asp:Content ID="manageFunctionAuth" ContentPlaceHolderID="head" runat="server">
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
                    <h3 class="card-title">Manage Function</h3>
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
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstADGroup_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Function Details</h3>
                                    <asp:ImageButton ID="btnAddADGroup" runat="server" AlternateText="Add" Visible="false"
                                        ImageUrl="~/Images/AddEvent.png" ToolTip="Add AD Group"
                                        OnClick="btnAddADGroup_Click" />
                                    <asp:ImageButton ID="btnDeleteADGroup" runat="server" AlternateText="Delete" Visible="false"
                                        ImageUrl="~/Images/iconDelete.png" ToolTip="Delete AD Group"
                                        OnClick="btnDeleteADGroup_Click"/>
                                </div>

                                <div class="card-body" style="min-height: 500px;">

                                    <asp:Panel ID="pnlBucketDetail" runat="server">
                                        <asp:UpdatePanel ID="updPanel" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="form-group col-2 col-md-3">
                                                    </div>
                                                    <div class="form-group col-2 col-md-2">
                                                        <span>Required</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2">
                                                        <span>Visible</span>
                                                    </div>
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:Label ID="lblSecUserAuth" runat="server" Visible="false" Text="Secondary User Authorization"></asp:Label>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-2 col-md-3">
                                                        <span>Password</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                        <asp:CheckBox ID="chkRequirePassword" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check">
                                                        <asp:CheckBox ID="chkShowPassword" runat="server"  OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check">
                                                        <asp:CheckBox ID="chkSecUserAuth" runat="server" Visible="false" AutoPostBack="True" OnCheckedChanged="chkSecUserAuth_CheckedChanged" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-2 col-md-3">
                                                        <span>Reason</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                        <asp:CheckBox ID="chkRequireReason" runat="server"  OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check">
                                                        <asp:CheckBox ID="chkShowReason" runat="server"  OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-2 col-md-3">
                                                        <span>Comment</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                        <asp:CheckBox ID="chkRequireComment" runat="server"  OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check">
                                                        <asp:CheckBox ID="chkShowComment" runat="server"  OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-2 col-md-3">
                                                        <asp:Label ID="lblPlayerPIN" runat="server" Text="Player PIN"  Visible="false"></asp:Label>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                        <asp:CheckBox ID="chkRequirePlayerPIN" runat="server"  Visible="false" />
                                                    </div>
                                                    <div class="form-group col-2 col-md-2 form-check">
                                                        <asp:CheckBox ID="chkShowPlayerPIN" runat="server"  Visible="false" />
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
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
    <asp:HiddenField ID="hidADGroupID" runat="server" />
</asp:Content>
