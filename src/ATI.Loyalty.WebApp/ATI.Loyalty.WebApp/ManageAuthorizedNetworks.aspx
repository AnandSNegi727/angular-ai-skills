<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageAuthorizedNetworks.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageAuthorizedNetworks" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">  
    
    <script src="JS/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () { $(".numeric").limitkeypress(); });
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstAuthorizedNetwork.ClientID %>');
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
                    <h3 class="card-title">Manage Authorized Networks</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstAuthorizedNetwork" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstAuthorizedNetwork_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddAuthorizeNetwork" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Authorized Network" OnClick="btnAddAuthorizeNetwork_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>

                                         <asp:LinkButton ID="btnDeleteAuthorizeNetwork" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="Delete Authorized Network" OnClick="btnDeleteAuthorizeNetwork_Click">
                                            <i class="fa fa-trash"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel ID="pnlConfiguration" runat="server">
                                        <div class="row form-group">
                                            <div class="col-12 col-md-12 text-bold">
                                                <asp:Label ID="lblIPRange" runat="server" Text="Authorized IP Range"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:TextBox ID="txtIPRange1" runat="server" MaxLength="3" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:TextBox ID="txtIPRange2" runat="server" MaxLength="3" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:TextBox ID="txtIPRange3" runat="server" MaxLength="3" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:TextBox ID="txtIPRange4" runat="server" MaxLength="3" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row form-group ml-1">
                                            <div class="col-3 col-md-3 form-check">
                                                <asp:RadioButtonList runat="server" ID="rdbLstIPRange1"
                                                    RepeatDirection="Horizontal" Width="100%" AutoPostBack="True"
                                                    OnSelectedIndexChanged="rdbLstIPRange1_SelectedIndexChanged">
                                                    <asp:ListItem Text="Limit" Value="Limit"></asp:ListItem>
                                                    <asp:ListItem Text="Allow Any" Value="AllowAny"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-3 col-md-3 form-check">

                                                <asp:RadioButtonList runat="server" ID="rdbLstIPRange2"
                                                    RepeatDirection="Horizontal" Width="100%" AutoPostBack="True"
                                                    OnSelectedIndexChanged="rdbLstIPRange2_SelectedIndexChanged">
                                                    <asp:ListItem Text="Limit" Value="Limit"></asp:ListItem>
                                                    <asp:ListItem Text="Allow Any" Value="AllowAny"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>

                                            <div class="col-3 col-md-3 form-check">
                                                <asp:RadioButtonList runat="server" ID="rdbLstIPRange3"
                                                    RepeatDirection="Horizontal" Width="100%" AutoPostBack="True"
                                                    OnSelectedIndexChanged="rdbLstIPRange3_SelectedIndexChanged">
                                                    <asp:ListItem Text="Limit" Value="Limit"></asp:ListItem>
                                                    <asp:ListItem Text="Allow Any" Value="AllowAny"></asp:ListItem>
                                                </asp:RadioButtonList>

                                            </div>

                                            <div class="col-3 col-md-3 form-check">
                                                <asp:RadioButtonList runat="server" ID="rdbLstIPRange4"
                                                    RepeatDirection="Horizontal" Width="100%" AutoPostBack="True"
                                                    OnSelectedIndexChanged="rdbLstIPRange4_SelectedIndexChanged">
                                                    <asp:ListItem Text="Limit" Value="Limit"></asp:ListItem>
                                                    <asp:ListItem Text="Allow Any" Value="AllowAny"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3 ml-1">
                                                <asp:Label ID="lblStatus" runat="server" Text="Status" CssClass="text-bold"></asp:Label>
                                                <asp:RadioButtonList runat="server" ID="rdbLstStatus" RepeatDirection="Horizontal" Width="100%">
                                                    <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" ForeColor="Red" runat="server" Text="Error Message"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card-footer text-right">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-info btn-sm" OnClick="btnSave_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidAuthorizeNetworkID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hidDeleteFlag" runat="server" Value="false" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
