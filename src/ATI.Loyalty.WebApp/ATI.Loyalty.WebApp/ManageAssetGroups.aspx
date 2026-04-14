<%@ Page Title="Asset Groups" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageAssetGroups.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageAssetGroups" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

      <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">
        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        function LaunchAssociatedAssetListPopUp(title) {
            $("#divAssociatedAssetListPopup .modal-title").html(title);
            $("#divAssociatedAssetListPopup").modal({ backdrop: 'static', keyboard: false });

        }

        function SearchList() {
            var selectionEl = document.getElementById('<%= lstAssetGroups.ClientID %>');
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

        function UnSelectedSearchList() {
            var selectionEl = document.getElementById('<%= lstByAssetsLeft.ClientID %>');
            var tb = document.getElementById('<%= txtUnSelectedFilter.ClientID %>');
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

        function SelectedSearchList() {
            var selectionEl = document.getElementById('<%= lstByAssetsRight.ClientID %>');
            var tb = document.getElementById('<%= txtSelectedFilter.ClientID %>');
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
                    <h3 class="card-title">Manage Asset Group</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updPanel" runat="server" UpdateMode="Always">
                    <ContentTemplate>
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
                                    <asp:ListBox ID="lstAssetGroups" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 92%; border-top: none;" DataValueField="GroupId" DataTextField="Name" OnSelectedIndexChanged="lstAssetGroups_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills ml-auto p-2">
                                              
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnAssetGroup" runat="server" CssClass="nav-link active" Text="Manage Asset Groups" OnClick="btnAssetGroup_Click"/>
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnReprocessMultiplier" runat="server" CssClass="nav-link" Text="Reprocess Multiplier" OnClick="btnReprocessMultiplier_Click"/>
                                                </li>
                                            </ul>
                                            <div class="card-tools p-2">
                                                <asp:LinkButton ID="btnAddAssetGroup" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add" OnClick="btnAddAssetGroup_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="card-body" style="min-height: 500px;">

                                            <div class="row form-group">
                                                <div class="col-5 col-md-5">
                                                    <asp:Label ID="lblName" runat="server" CssClass="required" Text="Name"></asp:Label>
                                                    <asp:TextBox ID="txtName" runat="server" MaxLength="100" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                                <div class="col-5 col-md-5">
                                                    <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                                    <asp:DropDownList ID="ddlProperty" CssClass="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged"></asp:DropDownList>
                                                </div>
                                                <div class="col-2 col-md-2 form-check mt-3">
                                                    <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="Active" />
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-4 col-md-4">
                                                    <span>Add Assets</span>
                                                    <asp:FileUpload runat="server" CssClass="form-control form-control-sm border-0" ID="fuBulkImportList" />
                                                </div>
                                                <div class="col-2 col-md-2 mt-3">
                                                    <asp:Button ID="imgBtnBulkImportSave" runat="server" Text="Save" CssClass="btn btn-sm btn-primary"
                                                        OnClientClick="$('#mask').hide();$('.window').hide();" OnClick="imgBtnBulkImportSave_OnClick" />
                                                </div>
                                            </div>

                                            <asp:Panel ID="pnlAssets" runat="server" CssClass="row form-group">
                                                <div class="col-5 col-md-5">
                                                    <span class="text-bold">NOT Associated Assets</span>
                                                    <asp:TextBox ID="txtUnSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnSelectedSearchList()" onsearch="UnSelectedSearchList()"
                                                        MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                    <asp:ListBox ID="lstByAssetsLeft" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                </div>

                                                <div class="col-2 col-md-2 pt-4">
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddOne_Click">
		                                                    <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddAll_Click">
		                                                    <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAll_Click">
		                                                    <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOne_Click">
		                                                    <i class="fa fa-2x fa-angle-left text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>

                                                <div class="col-5 col-md-5">
                                                    <span class="text-bold">Associated Assets</span>
                                                    <asp:TextBox ID="txtSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedSearchList()" onsearch="SelectedSearchList()" MaxLength="80"
                                                        runat="server" placeholder="Search"></asp:TextBox>
                                                    <asp:ListBox ID="lstByAssetsRight" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                </div>
                                            </asp:Panel>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblManageAssetErrorMsg" ForeColor="Red" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="card-footer text-right">
                                            <div class="row">
                                    <div class="col-8 text-left">
                                        <span id="ctl00_ContentPlaceHolder1_ucIdentification_lblStateWarning" class="text-danger">
                                            Upload Asset Number for Property version 15.2 and above. 
                                            For Property version below 15.2, upload Slot Mast Id.</span>
                                    </div>
                                    <div class="col-4 text-right">
                                            <asp:Button ID="btnViewAssetsList" runat="server" CssClass="btn btn-sm btn-primary" OnClick="btnViewAssets_Click" Text="View Assets" />
                                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info" Text="Save" />
                                            <asp:Button ID="btnCancel" runat="server" OnClick="btnCancel_Click" CssClass="btn btn-sm btn-secondary" Text="Cancel" />
                                        </div>
                                                </div>
                                    </div>
                                        <uc:Message ID="ucMessage" runat="server" OnProceed="ucMessage_Proceed" />
                                </div>
                            </div>

                            <div id="divAssociatedAssetListPopup" class="modal fade">
                                <div class="modal-dialog">
                                    <div class="modal-content">
                                        <div class="modal-header bg-info">
                                            <h4 class="modal-title">Asset List</h4>
                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                <span aria-hidden="true">&times;</span>
                                            </button>
                                        </div>
                                        <div class="modal-body">
                                            <div class="row">
                                                <div class="col-12 col-md-12">
                                                    <asp:UpdatePanel ID="updAssetList" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <ig:WebDataGrid ID="wdgAssociatedAssetList" runat="server" Width="100%" Height="300px" AutoGenerateColumns="False" EnableDataViewState="true"
                                                                Border="1" key="pdID" StyleSetName="Default">
                                                                <Columns>
                                                                    <ig:BoundDataField DataFieldName="Key" Width="50%" Key="PropertyName">
                                                                        <Header Text="Property"></Header>
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="Value" Width="50%" Key="AssetIdentifiers">
                                                                        <Header Text="Assets"></Header>
                                                                    </ig:BoundDataField>
                                                                </Columns>
                                                                <EditorProviders>
                                                                    <ig:TextBoxProvider ID="TextBoxProvider" />
                                                                </EditorProviders>
                                                                <Behaviors>
                                                                    <ig:Filtering Alignment="Top" Visibility="Visible" Enabled="true" AnimationEnabled="true" />
                                                                </Behaviors>
                                                            </ig:WebDataGrid>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row pt-2">
                                                <div class="col-12">
                                                    <asp:Button ID="Button1" runat="server" CssClass="btn btn-sm btn-secondary" Text="Close" OnClientClick="HideModelPopUp('divAssociatedAssetListPopup');" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:HiddenField ID="hdnAssetGroupID" runat="server" />
                        <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
                        <asp:HiddenField ID="hidTabName" runat="server" />

                        <asp:HiddenField ID="hidID" runat="server" />
                        <asp:HiddenField ID="hidActiveFilter" runat="server" />
                        <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="imgBtnBulkImportSave" />
                    </Triggers>
                </asp:UpdatePanel>
              
            </div>
        </div>
    </div>

    

    <div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 200px; width: 400px; top: 17%; left: 40%; border: 0" class="window">

        <div class="popup-header bg-color" id="dvpopupheader">
            Manage Multiplier
        </div>
        <div id="loginmodal" style="margin-top: 13%">

            <div id="messagearea" style="text-align: center;">
            </div>
            <div id="buttonarea" style="margin-top: 15%">

                <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                    <tr>

                        <td width="52%">
                            <asp:Button runat="server" ID="btnClose" CssClass="btn small" Style="margin-right: 20px;" Text="OK" />
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btnCloseOnly" CssClass="btn small" Text="OK" Visible="false" />
                        </td>

                    </tr>
                </table>

            </div>
        </div>
    </div>

    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    
</asp:Content>
