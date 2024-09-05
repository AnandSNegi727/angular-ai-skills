<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigTheoWinRange.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigTheoWinRange" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Theoretical Win Ranges</h3>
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
                            <asp:ListBox ID="lstTheoWinRange" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstTheoWinRange_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddTheoWinRange" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add TheoWinRange" OnClick="btnAddTheoWinRange_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnDeleteTheoWinRange" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="Delete TheoWinRange" OnClick="btnDeleteTheoWinRange_Click">
                                            <i class="fa fa-trash"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:Panel ID="pnlTheoWin" runat="server" CssClass="card-body" Enabled="false">
                                    <div class="row form-group">
                                        <div class="col-5 col-md-5">
                                            <asp:Label ID="lblTheoWinRangeName" runat="server" Text="Theoretical Win Range Description"></asp:Label>
                                            <asp:TextBox ID="txtTheoWinRangeName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-3 col-md-3 form-check mt-3">
                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-5 col-md-5">
                                            <asp:Label ID="Label1" runat="server" Text="From Theoretical Win"></asp:Label>
                                            <asp:TextBox ID="txtFromValue" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                        <div class="col-3 col-md-3 form-check mt-3">
                                            <asp:CheckBox ID="chkAndGreater" runat="server" Text="And Greater" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-5 col-md-5">
                                            <asp:Label ID="Label2" runat="server" Text="To Theoretical Win"></asp:Label>
                                            <asp:TextBox ID="txtToValue" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>
                                </asp:Panel>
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

<asp:HiddenField ID="hidID" runat="server" />

    <script type="text/javascript">

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstTheoWinRange.ClientID %>');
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
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
 
</asp:Content>
