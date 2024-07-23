<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PumaMenuTree.aspx.cs" Inherits="ATI.Loyalty.WebApp.PumaMenuTree"
    MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.NavigationControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="MenuTrue" ContentPlaceHolderID="head" runat="server">

    <script language="javascript" type="text/javascript">
        function NodeDropping(sender, args) {
            //if (args.get_destNode().get_level() >= 2) { args._cancel = true; PumaMessage('Invalid Operation', 'Edit Menu'); }
            if (args.get_destNode().get_level() == 0 && args.get_dragDropPoint() != 0) { args._cancel = true; PumaMessage('Invalid Operation', 'Edit Menu'); }
            if (args.get_sourceNodes()[0].get_level() == 0) { args._cancel = true; PumaMessage('Invalid Operation', 'Edit Menu'); }
            else {
                if (args.get_sourceNodes() != null) {
                    if (args.get_dragDropPoint() == 0) {
                        if (args.get_sourceNodes()[0].hasChildren() && args.get_sourceNodes()[0].get_level() >= 1 && args.get_destNode().get_level() >= 1) { args._cancel = true; PumaMessage('Invalid Operation', "Edit Menu"); }
                        if (args.get_destNode().get_level() >= 2) { args._cancel = true; PumaMessage('Invalid Operation', 'Edit Menu'); }
                    }
                    else {
                        if (args.get_destNode().get_parentNode() != null) {
                            if (args.get_sourceNodes()[0].hasChildren() && args.get_sourceNodes()[0].get_level() >= 1 && args.get_destNode().get_parentNode().get_level() >= 1) { args._cancel = true; PumaMessage('Invalid Operation', "Edit Menu"); }
                        }
                        if (args.get_destNode().get_level() > 2) { args._cancel = true; PumaMessage('Invalid Operation', 'Edit Menu'); }
                    }
                }
            }
        }
    </script>

</asp:Content>

<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ID="CphPumaMenu">
    <style type="text/css">
        .igdt_NodeSelected {
             background-color: white !important;
            color: red !important;
            border: 1px solid !important;
        }
    </style>
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Menu Items</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:UpdatePanel ID="updatep2" runat="server">
                                <ContentTemplate>
                                    <div class="scrollarea4">
                                        <asp:HiddenField ID="hdnMenuId" runat="server" />
                                        <asp:HiddenField ID="hdnCreatedBy" runat="server" />
                                        <asp:HiddenField ID="hdnCreatedDate" runat="server" />
                                        <asp:HiddenField ID="hdnStatus" runat="server" />
                                        <ig:WebDataTree ID="DDWebDataTree" Width="100%" Height="555px" runat="server" Font-Size="Small"
                                            SelectionType="Single" EnableAjax="true" EnableConnectorLines="true" ClientEvents-NodeDropping="NodeDropping"
                                            OnDataBound="DDWebDataTree_DataBound" OnNodeClick="DDWebDataTree_NodeClick" OnNodeDropped="DDWebDataTree_NodeDropped">
                                            <DataBindings>
                                                <ig:DataTreeNodeBinding DataMember="ParentData" TextField="MenuDescription" ValueField="AccessMenuId" />
                                                <ig:DataTreeNodeBinding DataMember="ChildData" TextField="MenuDescription" ValueField="AccessMenuId" />
                                                <ig:DataTreeNodeBinding DataMember="ChildData2" TextField="MenuDescription" ValueField="AccessMenuId" />
                                            </DataBindings>
                                            <%--<NodeSettings LeafNodeImageUrl="/Images/Generic.gif" />--%>
                                            <%--<NodeEditing Enabled="true" EnableOnDoubleClick="true" EnableOnF2="true" />--%>
                                            <AutoPostBackFlags NodeDropped="On" NodeClick="On" />
                                            <DragDropSettings AllowDrop="true" EnableDragDrop="true">
                                            </DragDropSettings>
                                        </ig:WebDataTree>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">

                                    <asp:UpdatePanel ID="Upd_RightPanel" runat="server">
                                        <ContentTemplate>
                                            <div class="row form-group">
                                                <div class="col-4 col-md-4">
                                                    <asp:TextBox ID="txtEditmenuItemsID" runat="server" Enabled="false" Visible="false"></asp:TextBox>
                                                    <span>Menu Name</span>
                                                    <asp:TextBox ID="txtMenuName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <span>Function</span>
                                                    <asp:DropDownList ID="drpFunction" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                </div>
                                                <div class="col-2 col-md-2 form-check mt-3">
                                                    <asp:CheckBox ID="chkActiveFlag" runat="server" Text="Active" />
                                                </div>
                                                <div class="col-2 col-md-2 form-check mt-3">
                                                    <asp:CheckBox ID="chkCustomContentFlag" runat="server" Text="Custom Content" OnCheckedChanged="chkCustomContentFlag_CheckedChanged" AutoPostBack="true" />
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-5 col-md-5">
                                                    <span>Menu Description</span>
                                                    <asp:TextBox ID="txtMenuDescription" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                                <div class="col-5 col-md-5">
                                                    <span>Custom Content Item</span>
                                                    <asp:DropDownList ID="ddlCustomContentItem" runat="server" Enabled="false" CssClass="form-control form-control-sm">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-2 col-md-2">
                                                    <asp:TextBox ID="txtSortOrder" runat="server" CssClass="form-control form-control-sm" Visible="false"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:UpdatePanel ID="Upd_Save" runat="server">
                                        <ContentTemplate>
                                            <asp:Button ID="btnAdd" runat="server" CssClass="btn btn-sm btn-primary" Text="Add" OnClick="btnAdd_Click" />
                                            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" Text="Save" />
                                            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" Text="Cancel" />
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
