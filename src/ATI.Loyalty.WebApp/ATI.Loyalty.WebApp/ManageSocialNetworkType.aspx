<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageSocialNetworkType.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageSocialNetworkType" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .AddButton
        {
            margin-bottom:1%
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("MANAGE_SOCIAL_NETWORK") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search Social Network" CssClass="form-control form-control-sm" />
                            <asp:DropDownList ID="ddlSocialStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlSocialStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:ListBox ID="lstSocialType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" Style="height: 70%; border-top: none;" OnSelectedIndexChanged="lstSocialType_SelectedIndexChanged" />
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-title">

                                    </div>
                                    <div class="card-tools pt-2">
                                        <asp:LinkButton ID="btnAddSocialNetwork" runat="server" CssClass="btn btn-tool bg-info AddButton" ToolTip="<%$Resources:ADD_SOCIAL_NETWORK %>" OnClick="btnAddSocialNetwork_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblSocialTypeName" runat="server" Text="<%$Resources:SOCIAL_NETWORK_TYPE %>"></asp:Label>
                                            <asp:TextBox ID="txtSocialTypeName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4 form-check mt-3">
                                            <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="Active" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMessage" runat="server" CssClass="error" Text=""></asp:Label>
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

    <asp:HiddenField ID="hdnSocialTypeName" runat="server" />
    <asp:HiddenField ID="hdnSocialTypeID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <script type="text/javascript">
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstSocialType.ClientID %>');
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

        function SuccessMessage(msg) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").text(msg);
            AutoClose();

            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }


    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
