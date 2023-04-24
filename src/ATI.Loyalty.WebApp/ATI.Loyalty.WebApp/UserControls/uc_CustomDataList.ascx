<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_CustomDataList.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_CustomDataList" %>
<%--<link href="CSS/font-awesome.min.css" rel="stylesheet" />
<script type="text/javascript" src="JS/jquery.min.js"></script>
<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->
<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>--%>
<style>
    .btn-datalist-delete
    {
        line-height: 0.3 !important;
        padding: 0.275rem 0.275rem !important;
        margin-top: -10px !important;
    }
    .div-datalist
    {
        border: 1px solid #ccc;
        border-radius: 3px;
    }
    .div-datalist-item
    {
        color: white; 
        background-color: #17a2b8; 
        border-radius: 3px; 
        padding:2px; 
        height:25px; 
        margin: 2px;
    }
</style>
<div id="divDataList" class="table-responsive p-0 gridview div-datalist" style="height:100px" runat="server" >
    <asp:DataList ID="uc_DataList" runat="server" RepeatColumns="3" RepeatDirection="Horizontal" OnItemDataBound="uc_DataList_ItemDataBound">
        <HeaderTemplate></HeaderTemplate>
        <ItemTemplate>
            <div class="div-datalist-item">
                <asp:HiddenField ID="hdnDataKeyValue" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, DataKeyName)%>' />
               <asp:Label ID="lblDIsplayField" runat="server" Text='<%# DataBinder.Eval(Container.DataItem, DisplayFieldName)%>'></asp:Label>
               <asp:button ID="btnDelete" CssClass="btn btn-info btn-datalist-delete" runat="server" OnClick="btnDelete_Click" Text ="x"  />
            </div>
        </ItemTemplate>
    </asp:DataList>
</div>
