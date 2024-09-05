<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="InterestInventory.aspx.cs" Inherits="ATI.Loyalty.WebApp.InterestInventory" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Interest</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">                        
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search Interests" CssClass="form-control form-control-sm mt-1" />
                            <asp:ListBox ID="lstInterest" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstInterest_SelectedIndexChanged"/>
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnInterests" OnClick="imgBtn_OnClick" runat="server" CssClass="nav-link active" Text="Interests" ToolTip="Interests" />
                                        </li>

                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnInterestCategory" runat="server" Text="Interests Categories" CssClass="nav-link" ToolTip="Interests Categories" OnClick="imgBtn_OnClick" />
                                        </li>
                                    </ul>
                                    <div class="card-tools pt-3">
                                        <asp:LinkButton ID="btnAddInterest" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Property" OnClick="btnAddInterest_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>

                                </div>
                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblInterest" runat="server" Text="Interest Name"></asp:Label>
                                            <asp:TextBox ID="txtInterest" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="lblInterestCategoryName" runat="server" Text="Interest Category Name"></asp:Label>
                                            <asp:DropDownList ID="ddlInterestCategoryName" CssClass="form-control form-control-sm searchable" runat="server" />
                                        </div>
                                        <div class="col col-md form-check mt-3">
                                            <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="Active" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMessage" runat="server" CssClass="error" Text="Error Message"></asp:Label>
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


    <asp:HiddenField ID="hidID" runat="server" />

     <script type="text/javascript">

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstInterest.ClientID %>');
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
