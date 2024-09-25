<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="PropertyDetail.aspx.cs" Inherits="ATI.Loyalty.WebApp.PropertyDetail" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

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
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Property Details</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row">
                                        <div class="form-group col-12 col-md-12">
                                            <asp:UpdatePanel ID="updProperty" runat="server">
                                                <ContentTemplate>
                                                    <ig:WebHierarchicalDataGrid ID="whgrdProperty" runat="server" Width="100%"
                                                        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                                        DataKeyFields="ConfigID" Key="ConfigID" StyleSetName="Default" OnRowAdding="whgrdProperty_RowAdding"
                                                        OnRowUpdating="whgrdProperty_RowUpdating" OnRowsDeleting="whgrdProperty_RowDeleting">
                                                        <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                                            SlideOpenDuration="300" />
                                                        <EditorProviders>
                                                            <ig:DropDownProvider ID="ddlpAcitve" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                                                <EditorControl ID="EditorControl1" runat="server" DisplayMode="DropDown" TextField="Text"
                                                                    ValueField="Value" Width="65px">
                                                                    <DropDownItemBinding TextField="Text" ValueField="Value"></DropDownItemBinding>
                                                                </EditorControl>
                                                            </ig:DropDownProvider>
                                                            <ig:DropDownProvider ID="ddlpConfigPropertyID" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                                                <EditorControl ID="EditorControl2" runat="server" DisplayMode="DropDown" TextField="PropertyID"
                                                                    ValueField="PropertyID" Width="65px">
                                                                    <DropDownItemBinding TextField="PropertyID" ValueField="PropertyID"></DropDownItemBinding>
                                                                </EditorControl>
                                                            </ig:DropDownProvider>
                                                            <ig:DropDownProvider ID="ddlpGropFlag" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                                                <EditorControl ID="EditorControl3" runat="server" DisplayMode="DropDown" TextField="Value"
                                                                    ValueField="Value" Width="65px">
                                                                    <DropDownItemBinding TextField="Value" ValueField="Value"></DropDownItemBinding>
                                                                </EditorControl>
                                                            </ig:DropDownProvider>
                                                            <ig:TextEditorProvider ID="wdg_MultilineEditor">
                                                                <EditorControl TextMode="MultiLine">
                                                                    <MultiLine Overflow="Scroll" Rows="20" Columns="20" />
                                                                </EditorControl>
                                                            </ig:TextEditorProvider>
                                                        </EditorProviders>
                                                        <Columns>
                                                            <ig:BoundDataField Key="ConfigID" DataFieldName="ConfigID" Header-Text="ID">
                                                                <Header Text="ID"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="ConfigCode" DataFieldName="ConfigCode" Header-Text="Code">
                                                                <Header Text="Code"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="ConfigDescription" DataFieldName="ConfigDescription" Header-Text="Description">
                                                                <Header Text="Description"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="ConfigValue1" DataFieldName="ConfigValue1" Header-Text="Value1">
                                                                <Header Text="Value1"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="ConfigValue2" DataFieldName="ConfigValue2" Header-Text="Value2">
                                                                <Header Text="Value2"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="GroupFlag" DataFieldName="GroupFlag" Header-Text="Group Flag">
                                                                <Header Text="Group Flag"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="GroupDictionary" DataFieldName="GroupDictionary" Header-Text="Group Dictionary">
                                                                <Header Text="Group Dictionary"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:TemplateDataField Key="EditItem">
                                                                <ItemTemplate>
                                                                    <%--   <asp:ImageButton ID="imgbtnUpdate" runat="server" AlternateText="Update" ImageUrl="~/Images/icon_edit.png"
                                ToolTip="Update" />--%>
                                                                    <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteParentRow(); return false;"
                                                                        ImageUrl="~/Images/delete_icon.png" ToolTip="Delete" />
                                                                    <%--   <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" OnClientClick="DeleteParentRow(); return false;"
                        CssClass="gridLinkButton" />--%>
                                                                    <asp:HiddenField runat="server" ID="hdnParent" Value='<%# Eval("ConfigID") %>' />
                                                                    <%--  <asp:LinkButton ID="lnkUpdate" runat="server" Text="Update" CssClass="gridLinkButton" />--%>
                                                                </ItemTemplate>
                                                            </ig:TemplateDataField>
                                                        </Columns>
                                                        <Bands>
                                                            <ig:Band DataKeyFields="ConfigPropDetailID" Key="ConfigPropDetailID" DataMember="Table1"
                                                                AutoGenerateColumns="false">
                                                                <Columns>
                                                                    <ig:BoundDataField DataFieldName="ConfigPropDetailID" Key="ConfigPropDetailID" Header-Text="Id"
                                                                        Width="50px">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField DataFieldName="PropertyID" Key="PropertyID" Header-Text="Prop ID">
                                                                    </ig:BoundDataField>
                                                                    <%--   <ig:BoundDataField DataFieldName="ConfigId" Key="ConfigId" Hidden="true">
                    </ig:BoundDataField>--%>
                                                                    <ig:BoundDataField Key="ConfigValue1" DataFieldName="ConfigValue1" Header-Text="Value 1">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField Key="ConfigValue2" DataFieldName="ConfigValue2" Header-Text="Value 2">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField Key="ConfigValue3" DataFieldName="ConfigValue3" Header-Text="Value 3">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField Key="ConfigValue4" DataFieldName="ConfigValue4" Header-Text="Value 4">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField Key="ConfigValue5" DataFieldName="ConfigValue5" Header-Text="Value 5">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField Key="ConfigValue6" DataFieldName="ConfigValue6" Header-Text="Value 6">
                                                                    </ig:BoundDataField>
                                                                    <ig:BoundDataField Key="ActiveFlag" DataFieldName="ActiveFlag" Header-Text="Active">
                                                                    </ig:BoundDataField>
                                                                    <ig:TemplateDataField Key="EditChild">
                                                                        <ItemTemplate>
                                                                            <%--   <asp:ImageButton ID="imgbtnUpdate" runat="server" AlternateText="Update" ImageUrl="~/Images/icon_edit.png"
                                        ToolTip="Update" />--%>
                                                                            <%--  <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" OnClientClick="DeleteChildRow(); return false;"
                                        CssClass="gridLinkButton" />--%>
                                                                            <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" OnClientClick="DeleteChildRow(); return false;"
                                                                                ImageUrl="~/Images/delete_icon.png" ToolTip="Delete" />
                                                                            <asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("ConfigPropDetailID") %>' />
                                                                            <%-- <asp:LinkButton ID="lnkUpdate" runat="server" Text="Update" CssClass="gridLinkButton" />--%>
                                                                        </ItemTemplate>
                                                                    </ig:TemplateDataField>
                                                                </Columns>
                                                                <Behaviors>
                                                                    <ig:EditingCore Enabled="true" EnableInheritance="true" AutoCRUD="false">
                                                                        <Behaviors>
                                                                            <ig:CellEditing Enabled="true" EditModeActions-EnableF2="true">
                                                                                <ColumnSettings>
                                                                                    <ig:EditingColumnSetting ColumnKey="ActiveFlag" EditorID="ddlpAcitve" />
                                                                                    <ig:EditingColumnSetting ColumnKey="PropertyID" EditorID="ddlpConfigPropertyID" />
                                                                                    <ig:EditingColumnSetting ColumnKey="ConfigPropDetailID" ReadOnly="true" />
                                                                                </ColumnSettings>
                                                                            </ig:CellEditing>
                                                                            <ig:RowAdding EnableInheritance="true" Alignment="Top">
                                                                                <ColumnSettings>
                                                                                    <ig:RowAddingColumnSetting ColumnKey="ActiveFlag" EditorID="ddlpAcitve" />
                                                                                    <ig:RowAddingColumnSetting ColumnKey="PropertyID" EditorID="ddlpConfigPropertyID" />
                                                                                    <ig:RowAddingColumnSetting ColumnKey="ConfigPropDetailID" ReadOnly="true" />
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
                                                                    <ig:CellEditing Enabled="true" EditModeActions-EnableF2="true">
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
                                                            <ig:Paging PageSize="10" Enabled="true">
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
                                                            var grid = $find('<%= this.whgrdProperty.ClientID %>');
                                                            var gridRows = grid.get_gridView().get_rows();

                                                            var selectedRows = grid.get_gridView().get_behaviors().get_selection().get_selectedRows();
                                                            for (var i = selectedRows.get_length() - 1; i >= 0; i--) {
                                                                var row = selectedRows.getItem(i);
                                                                gridRows.remove(row);
                                                            }
                                                        }

                                                        function DeleteChildRow() {
                                                            var grid = $find('<%= this.whgrdProperty.ClientID %>');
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

                                                    </script>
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
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
