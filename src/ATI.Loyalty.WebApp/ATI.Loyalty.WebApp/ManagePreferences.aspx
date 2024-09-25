<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManagePreferences.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManagePreferences" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


     <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Preference Categories</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">          
                             <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>

                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search Interests" CssClass="form-control form-control-sm mt-1" />

                            <asp:ListBox ID="lstPreferenceCategory" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstPreferenceCategory_SelectedIndexChanged"/>

                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                        <h3 class="card-title">Preference Category Detail</h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddPreferencesCategories" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Preference Category" OnClick="btnAddPreferencesCategories_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>

                                </div>
                                <div class="card-body">
                                        <div class="row">
                                            <div class="col-12 col-md-12">
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label ID="lblPreferencesCategory" runat="server" Text="Preference Category Name"></asp:Label>
                                                        <asp:TextBox ID="txPreferenceCategory" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>

                                                    </div>

                                                    <div class="col-2 col-md-2 form-check mt-3">
                                                        <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="Active" />
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col col-md scroll-y" style="height:400px;">
                                                        <asp:Label ID="lblProperty" runat="server" Text="Select Property"></asp:Label>
                                                        <asp:CheckBoxList ID="chklstProperty" runat="server">
                                                        </asp:CheckBoxList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col col-md text-center">
                                                <asp:Label ID="lblMessage" runat="server" CssClass="error" ></asp:Label>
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
    <asp:HiddenField ID="hidActiveFilter" runat="server" />

    <script type="text/javascript">

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstPreferenceCategory.ClientID %>');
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
