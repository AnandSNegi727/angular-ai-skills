<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConfigScreenOLD.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigScreen"
    MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .gridLinkButton
        {
            font-weight: bold;
            text-decoration: none;
            color: #000000;
            padding-left: 5px;
            font-size: 11px;
        }
    </style>

    <script type="text/javascript">
        function WebHierarchicalDataGrid1_ContainerGrid_Initialize(sender, eventArgs) {

        }

        var grdCell; // global variable for the edited cell
        var count = 0; // counter

        function WebHierarchicalDataGrid1_Selection_RowSelectionChanging(sender, eventArgs) {
            var editing = sender.get_behaviors().get_editingCore();
            editing.commit();
        }

        function WHDGChildGrid_CellEditing_EnteringEditMode(sender, eventArgs) {
            var IsEditableColumn;
            IsEditableColumn = eventArgs._cell.get_row().get_cellByColumnKey("Editable");
            if (document.getElementById(IsEditableColumn._element.all[0].id).value == "False") {
                eventArgs.set_cancel(true);
            }

        }


    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="main-content">
        <div>
            <asp:UpdatePanel ID="updVariables" runat="server">
                <ContentTemplate>
                    <ig:WebHierarchicalDataGrid ID="whgrdVariables" runat="server" Height="1800px" Width="100%"
                        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                        DataKeyFields="ConfigID" Key="ConfigID" OnRowUpdating="whgrdVariables_RowUpdating"
                        OnRowsDeleting="whgrdVariables_RowDeleting" OnRowAdding="whgrdVariables_RowAdding"
                        StyleSetName="Default" EnableAjax="true" 
                        ClientEvents-RowExpanding="Expand_Row" 
                        oninitializeband="whgrdVariables_InitializeBand" 
                        onrowislanddatabinding="whgrdVariables_RowIslandDataBinding" 
                        onrowislanddatabound="whgrdVariables_RowIslandDataBound" 
                        oninitializerow="whgrdVariables_InitializeRow" 
                        oncellselectionchanged="whgrdVariables_CellSelectionChanged" 
                        onrowislandspopulating="whgrdVariables_RowIslandsPopulating">
                        <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                            SlideOpenDuration="300" />
                        <EditorProviders>
                            <ig:DropDownProvider ID="ddlpAcitve" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                <EditorControl ID="EditorControl1" runat="server" DisplayMode="DropDown" TextField="Text"
                                    ValueField="Value" Width="100px">
                                    <DropDownItemBinding TextField="Text" ValueField="Value"></DropDownItemBinding>
                                </EditorControl>
                            </ig:DropDownProvider>
                            <ig:DropDownProvider ID="ddlpGropFlag" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                <EditorControl ID="EditorControl3" runat="server" DisplayMode="DropDown" TextField="Value"
                                    ValueField="Value" Width="100px">
                                    <DropDownItemBinding TextField="Value" ValueField="Value"></DropDownItemBinding>
                                </EditorControl>
                            </ig:DropDownProvider>
                            <ig:TextEditorProvider ID="wdg_MultilineEditor">
                                <EditorControl TextMode="MultiLine">
                                    <MultiLine Overflow="Scroll" Rows="20" Columns="10" />
                                </EditorControl>
                            </ig:TextEditorProvider>
                        </EditorProviders>
                        <Columns>
                            <ig:BoundDataField Key="ConfigID" DataFieldName="ConfigID" Header-Text="ID" Width="15px">
                                <Header Text="ID"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="ConfigCode" DataFieldName="ConfigCode" Header-Text="Code"
                                Width="198px">
                                <Header Text="Code"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="ConfigDescription" DataFieldName="ConfigDescription" Header-Text="Description"
                                Width="130px">
                                <Header Text="Description"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="ConfigValue1" DataFieldName="ConfigValue1" Header-Text="Value1"
                                Width="40px">
                                <Header Text="Value1"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="ConfigValue2" DataFieldName="ConfigValue2" Header-Text="Value2"
                                Width="40px">
                                <Header Text="Value2"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="GroupFlag" DataFieldName="GroupFlag" Header-Text="Group Flag"
                                Width="50px">
                                <Header Text="Group Flag"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField Key="GroupDictionary" DataFieldName="GroupDictionary" Header-Text="Group Dictionary"
                                Width="95px">
                                <Header Text="Group Dictionary"></Header>
                            </ig:BoundDataField>
                            <ig:TemplateDataField Key="EditItem">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteParentRow(); return false;"
                                        ImageUrl="~/Images/delete_icon.png" ToolTip="Delete" />
                                    <asp:HiddenField runat="server" ID="hdnParent" Value='<%# Eval("ConfigID") %>' />
                                </ItemTemplate>
                            </ig:TemplateDataField>
                            <ig:TemplateDataField Key = "Editable">
                            <ItemTemplate>
                            <asp:HiddenField ID = "hdnEditable" runat = "server" Value = '<%#Eval("Editable") %>' />
                            </ItemTemplate>                            
                            </ig:TemplateDataField>
                        </Columns>
                        <Bands>
                            <ig:Band DataKeyFields="ConfigDetailId" Key="ConfigDetailId" DataMember="Table1"
                                AutoGenerateColumns="false">
                                <Columns>
                                    <ig:BoundDataField DataFieldName="ConfigDetailId" Key="ConfigDetailId" Header-Text="Id" Width="50px">
                                        <Header Text="Id"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ConfigDetailValue1" DataFieldName="ConfigDetailValue1" Header-Text="Value 1" Width="70px">
                                        <Header Text="Value 1"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ConfigDetailValue2" DataFieldName="ConfigDetailValue2" Header-Text="Value 2" Width="70px">
                                        <Header Text="Value 2"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ConfigDetailValue3" DataFieldName="ConfigDetailValue3" Header-Text="Value 3" Width="70px">
                                        <Header Text="Value 3"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ConfigDetailValue4" DataFieldName="ConfigDetailValue4" Header-Text="Value 4" Width="70px">
                                        <Header Text="Value 4"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ConfigDetailValue5" DataFieldName="ConfigDetailValue5" Header-Text="Value 5" Width="70px">
                                        <Header Text="Value 5"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ConfigDetailValue6" DataFieldName="ConfigDetailValue6" Header-Text="Value 6" Width="70px">
                                        <Header Text="Value 6"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField Key="ActiveFlag" DataFieldName="ActiveFlag" Header-Text="Active" Width="70px">
                                        <Header Text="Active"></Header>
                                    </ig:BoundDataField>
                                    <ig:TemplateDataField Key="EditChild" Width="40px">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteChildRow(); return false;"
                                                ImageUrl="~/Images/delete_icon.png" ToolTip="Delete" />
                                            <asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("ConfigDetailId") %>' />
                                        </ItemTemplate>
                                    </ig:TemplateDataField>
                                    <ig:TemplateDataField Key = "Editable">
                                    <ItemTemplate>
                                    <asp:HiddenField ID = "hdnEditable" runat = "server" Value = '<%#Eval("Editable") %>' />
                                    </ItemTemplate>                            
                                    </ig:TemplateDataField>
                                </Columns>
                                <Behaviors>
                                    <ig:EditingCore Enabled="true" EnableInheritance="true" AutoCRUD="false">
                                        <Behaviors>
                                            <ig:CellEditing Enabled="true" EnableInheritance="true" CellEditingClientEvents-EnteringEditMode = "WHDGChildGrid_CellEditing_EnteringEditMode" EditModeActions-EnableF2="true">
                                                <ColumnSettings>
                                                    <ig:EditingColumnSetting ColumnKey="ActiveFlag" EditorID="ddlpAcitve" />
                                                    <ig:EditingColumnSetting ColumnKey="ConfigDetailId" ReadOnly="true" />
                                                </ColumnSettings>
                                            </ig:CellEditing>
                                            <ig:RowAdding EnableInheritance="true" Alignment="Top">
                                                <ColumnSettings>
                                                    <ig:RowAddingColumnSetting ColumnKey="ActiveFlag" EditorID="ddlpAcitve" />
                                                    <ig:RowAddingColumnSetting ColumnKey="ConfigDetailId" ReadOnly="true" />
                                                </ColumnSettings>
                                            </ig:RowAdding>
                                            <ig:RowDeleting EnableInheritance="true" />
                                        </Behaviors>
                                    </ig:EditingCore>
                                </Behaviors>
                            </ig:Band>
                        </Bands>
                        <Behaviors>
                            <ig:EditingCore Enabled="true" EnableInheritance="true" AutoCRUD="false">
                                <Behaviors>
                                
                                    <ig:CellEditing  Enabled="true" EnableInheritance="true" CellEditingClientEvents-EnteringEditMode = "WHDGChildGrid_CellEditing_EnteringEditMode" EditModeActions-EnableF2="true">
                                        <ColumnSettings>
                                            <ig:EditingColumnSetting ColumnKey="ConfigID" ReadOnly="true" />
                                            <ig:EditingColumnSetting ColumnKey="GroupFlag" EditorID="ddlpGropFlag" />
                                            <ig:EditingColumnSetting ColumnKey="ConfigDescription" EditorID="wdg_MultilineEditor" />
                                        </ColumnSettings>
                                    </ig:CellEditing>
                                    <ig:RowAdding EnableInheritance="true" Alignment="Top">
                                        <ColumnSettings>
                                            <ig:RowAddingColumnSetting ColumnKey="ConfigID" ReadOnly="true" />
                                            <ig:RowAddingColumnSetting ColumnKey="GroupFlag" EditorID="ddlpGropFlag" />
                                        </ColumnSettings>
                                    </ig:RowAdding>
                                    <ig:RowDeleting EnableInheritance="true" />
                                </Behaviors>
                            </ig:EditingCore>
                            <ig:Selection RowSelectType="Single" CellClickAction="Row">
                                <SelectionClientEvents RowSelectionChanged="WebHierarchicalDataGrid1_Selection_RowSelectionChanging" />
                            </ig:Selection>
                            <ig:Paging PageSize="10">
                            </ig:Paging>
                            <ig:Filtering>
                            <ColumnFilters>
                            <ig:ColumnFilter ColumnKey="ConfigCode">
                                    <ConditionWrapper>
                                        <ig:RuleTextNode Rule="All" />
                                    </ConditionWrapper>
                             </ig:ColumnFilter>
                            </ColumnFilters>
                            <ColumnSettings>
                            <ig:ColumnFilteringSetting ColumnKey="ConfigID" Enabled="false" />
                            <ig:ColumnFilteringSetting ColumnKey="ConfigDescription" Enabled="false" />
                            <ig:ColumnFilteringSetting ColumnKey="ConfigValue1" Enabled="false" />
                            <ig:ColumnFilteringSetting ColumnKey="ConfigValue2" Enabled="false" />
                            <ig:ColumnFilteringSetting ColumnKey="GroupFlag" Enabled="false" />
                            <ig:ColumnFilteringSetting ColumnKey="GroupDictionary" Enabled="false" />
                            </ColumnSettings>
                            </ig:Filtering> 
                        </Behaviors>
                    </ig:WebHierarchicalDataGrid>

                    <script type="text/javascript" language="javascript">
                        function DeleteParentRow() {
                            var grid = $find('<%= this.whgrdVariables.ClientID %>');
                            var gridRows = grid.get_gridView().get_rows();

                            var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                            for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                                var row = selectedRows.getItem(i);
                                gridRows.remove(row);
                            }
                        }

                        function DeleteChildRow() {
                            var grid = $find('<%= this.whgrdVariables.ClientID %>');
                            var gridRows = grid.get_gridView().get_rows();
                            var childRows = [];
                            var selectedRows = [];

                            for (var i = 0; i < gridRows.get_length(); i++) {
                                childRows[i] = gridRows.get_row(i).get_rowIslands()[0].get_rows();
                                selectedRows[i] = gridRows.get_row(i).get_rowIslands()[0].get_behaviors().get_selection().get_selectedRows();
                            }
                            for (var i = 0; i < gridRows.get_length(); i++) {
                                for (var j = selectedRows[i].get_length() - 1; j >= 0; j--) {
                                    childRows[i].remove(selectedRows[i].getItem(j));
                                }
                            }

                        }
                        function Expand_Row(sender, args) {
                            var grid = $find('<%= this.whgrdVariables.ClientID %>');

                            //var gridRows = grid.get_gridView().get_rows();
                        }

                    </script>

                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
</asp:Content>
