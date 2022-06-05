<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="CriteriaEditor.aspx.cs" Inherits="DoormanTest.CriteriaEditor" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.GridControls" tagprefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" id="igClientScript1">
<!--

function WebDataGrid1_DropDown_ValueChanged(sender, eventArgs)
{
	///<summary>
	///
	///</summary>
	///<param name="sender" type="Infragistics.Web.UI.WebDropDown"></param>
	///<param name="eventArgs" type="Infragistics.Web.UI.DropDownEditEventArgs"></param>

    var rowindex = $("#" + sender._id).parents("tr").eq(0).index(); //编辑对象所在的tr在表格中的行号
    var columnIndex = $("#" + sender._id).parent().index(); //当前对象的td所在的列
    var columnKey = $find("WebDataGrid1").get_columns().get_column(columnIndex).get_key(); //当前编辑列的key
    var currentValue = eventArgs.getNewValue(); //所择后的值
}// -->

</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <ig:WebDataGrid ID="WebDataGrid1" runat="server" Height="450px" Width="650px" 
        StyleSetName="Default" AutoGenerateColumns="False" 
        onrowupdating="WebDataGrid1_RowUpdating" 
        oncustomdatabinding="WebDataGrid1_CustomDataBinding" 
        ondatabinding="WebDataGrid1_DataBinding" ondatabound="WebDataGrid1_DataBound" 
        oninitializerow="WebDataGrid1_InitializeRow" 
        onitemcommand="WebDataGrid1_ItemCommand" onrowadding="WebDataGrid1_RowAdding" 
        onrowupdated="WebDataGrid1_RowUpdated" >
        <Columns>
            <ig:BoundDataField DataFieldName="CriteriaTypeName" Key="CriteriaTypeID">
                <Header Text="Criteria Type" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="CriteriaName" Key="CriteriaID">
                <Header Text="Criteria" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="CriteriaValue" Key="CriteriaValue">
                <Header Text="Criteria Value" />
            </ig:BoundDataField>
        </Columns>
        <EditorProviders>
            <ig:DropDownProvider ID="WebDataGrid1_DropDownProvider1">
                <EditorControl AutoPostBack="True" DropDownContainerMaxHeight="200px" 
                    EnableAnimations="False" EnableDropDownAsChild="False" TextField="Name" 
                    ValueField="ID" AutoPostBackFlags-ValueChanged="On" DataKeyFields="CriteriaTypeID">

                    <DropDownItemBinding TextField="Name" ValueField="ID" />
                    <ClientEvents ValueChanged="WebDataGrid1_DropDown_ValueChanged" />
                </EditorControl>
            </ig:DropDownProvider>
        </EditorProviders>
        <Behaviors>
            <ig:Filtering>
            </ig:Filtering>
            <ig:RowSelectors>
            </ig:RowSelectors>
            <ig:Selection CellClickAction="Row" CellSelectType="None" 
                RowSelectType="Single">
            </ig:Selection>
            <ig:EditingCore>
                <Behaviors>
                    <ig:RowAdding>
                    </ig:RowAdding>
                    <ig:RowDeleting />
                    <ig:CellEditing>
                        <ColumnSettings>
                            <ig:EditingColumnSetting ColumnKey="CriteriaTypeID" 
                                EditorID="WebDataGrid1_DropDownProvider1" />
                        </ColumnSettings>
                    </ig:CellEditing>
                </Behaviors>
            </ig:EditingCore>
        </Behaviors>
    </ig:WebDataGrid>
</asp:Content>
