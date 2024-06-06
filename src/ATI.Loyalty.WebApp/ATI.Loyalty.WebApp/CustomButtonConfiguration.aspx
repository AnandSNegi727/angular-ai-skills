<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="CustomButtonConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.CustomButtonConfiguration"  %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <style type="text/css">
         .modal-dialog {
            max-width: 900px !important;
        }
    </style>
    <script type="text/javascript">
        function WebDropDown1_SelectionChanged(sender, eventArgs) {
            //clearSelection();
            var selectedStatus = "";
            var items1 = eventArgs.getNewSelection();
            var count = items1.length;
            var items2 = $find("<%= ddlProperty.ClientID %>").get_items();
            for (var i = 0; i < count; i++) {
                var value = eventArgs.getNewSelection()[i].get_value();
                selectedStatus = value + ',' + selectedStatus;
            }
            $('#hdnStatus').val(selectedStatus);

        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstCustomContent.ClientID %>');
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


        function LaunchCustomPopUp(title) {
            $("#divCustomPreviewPopup .modal-title").html(title);
            $("#divCustomPreviewPopup").modal({ backdrop: 'static', keyboard: false });
        }

    </script>

</asp:Content>

<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Custom Button Configuration</h3>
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
                            <asp:ListBox ID="lstCustomContent" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstCustom_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <span>Custom Button Name</span>
                                            <asp:TextBox ID="txtCustomBtnName" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <span>Custom Button Display Name</span>
                                            <asp:TextBox ID="txtDisplayBtnName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <span>URL</span>
                                            <asp:TextBox ID="txtURL" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                            <asp:CheckBox ID="chkEnable" runat="server" Text="Enable" Checked="true" />
                                        </div>
                                        <div class="col-4 col-md-4 form-check">
                                            <asp:CheckBox ID="chkFunctionMenu" runat="server" Text="Display Link in Player Function Menu" />
                                        </div>
                                        <div class="col-4 col-md-4 form-check">
                                            <asp:CheckBox ID="chkPlayerDashboard" runat="server" Text="Display Button on Player Dashboard" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4 text-bold">
                                            <span>Parameters</span>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-3 col-md-3">
                                            <asp:CheckBox ID="chkSecurity" runat="server" Text="User Security Groups" />
                                        </div>
                                        <div class="col-2 col-md-2 form-check">
                                            <asp:CheckBox ID="chkUserID" runat="server" Text="User ID" />
                                        </div>
                                         <div class="col-2 col-md-2 form-check" style="display:none;">
                                            <asp:CheckBox ID="chkIsChrome" runat="server" Text="Chrome" />
                                        </div>
                                        <div class="col-3 col-md-3 form-check">
                                            <asp:CheckBox ID="chkUserAssociotions" runat="server" Text="User Site Associations" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-3 col-md-3">
                                            <asp:CheckBox ID="chkPropertyDefault" runat="server" Text="Property(Default)" />
                                        </div>
                                        <div class="col-2 col-md-2 form-check">
                                            <asp:CheckBox ID="chkUniversalPlayerID" runat="server" Text="Universal Player ID" />
                                        </div>
                                        <div class="col-4 col-md-4 form-check">
                                            <asp:CheckBox ID="chkProperty" runat="server" AutoPostBack="true" OnCheckedChanged="chkProperty_Checked" />
                                            <ig:WebDropDown ID="ddlProperty" runat="server" ClientIDMode="Static"
                                                Width="215px" EnablePaging="false" ValueField="ID" TextField="Name" CssClass="form-control form-control-sm"
                                                DropDownContainerWidth="210px" DropDownContainerHeight="220px" EnableAutoCompleteFirstMatch="false"
                                                EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                                EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true" EnableCustomValues="false">
                                            </ig:WebDropDown>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-4 col-sm-4">
                                            <span>Universal Player ID</span>
                                            <asp:TextBox ID="txtUniversalPlayerID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblErrorMsg" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnPreview" runat="server" Text="Preview" CssClass="btn btn-sm btn-primary" OnClick="btnPreview_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click"/>
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click"/>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hdnOfferTypeId" runat="server" />

    <div id="divCustomPreviewPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Preview URL</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col col-md">
                            <iframe width="100%" style="min-height:550px!important;" id="theiframe" runat="server" frameborder="0" scrolling="yes"></iframe>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>

