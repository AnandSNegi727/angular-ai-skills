<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_CustomDataList.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_CustomDataList" %>
<link href="CSS/manage-group.css" rel="stylesheet" />

<div id="divDataList" class="table-responsive p-0 gridview div-datalist" style="height:100px" runat="server" >
    <asp:DataList ID="uc_DataList" runat="server" RepeatColumns="3" RepeatDirection="Horizontal" OnItemDataBound="uc_DataList_ItemDataBound" RepeatLayout="Flow" CssClass="my_datalist_cssclass">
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
