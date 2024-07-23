<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Alerts.aspx.cs" Inherits="ATI.Loyalty.WebApp.Alerts" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">

</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Alerts</h3>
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

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12 scroll-y" style="height:500px;">
                                            <ig:WebDataGrid ID="wdgCompDetails" runat="server" Width="100%" InitialDataBindDepth="-1"
                                                AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0"
                                                DataKeyFields="ErrorLogID" key="ErrorLogID" StyleSetName="Default"
                                                OnRowUpdating="wdgAlertDetails_RowUpdating">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="ErrorLogID" Key="ErrorLogID">
                                                        <Header Text="Alert ID"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="LogDateTime" Key="LogDateTime" DataFormatString="{0:MM/dd/yyyy HH:mm}">
                                                        <Header Text="Date/Time"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="SourceType" Key="SourceType">
                                                        <Header Text="Source"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="LogMessage" Key="LogMessage">
                                                        <Header Text="Alert"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="Cleared" Key="Cleared">
                                                        <Header Text="Cleared"></Header>
                                                    </ig:BoundDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Activation />
                                                    <ig:EditingCore>
                                                        <Behaviors>
                                                            <ig:CellEditing>
                                                                <ColumnSettings>
                                                                    <ig:EditingColumnSetting ColumnKey="Cleared" EditorID="ddlpAcitve" />
                                                                    <ig:EditingColumnSetting ColumnKey="ErrorLogID" ReadOnly="true" />
                                                                    <ig:EditingColumnSetting ColumnKey="LogDateTime" ReadOnly="true" />
                                                                    <ig:EditingColumnSetting ColumnKey="SourceType" ReadOnly="true" />
                                                                    <ig:EditingColumnSetting ColumnKey="LogMessage" ReadOnly="true" />
                                                                </ColumnSettings>
                                                            </ig:CellEditing>
                                                        </Behaviors>
                                                    </ig:EditingCore>
                                                    <ig:Filtering EnableInheritance="True">
                                                        <ColumnFilters>
                                                        </ColumnFilters>
                                                    </ig:Filtering>
                                                    <ig:ColumnResizing Enabled="true">
                                                        <ColumnSettings>
                                                            <ig:ColumnResizeSetting EnableResize="true" />
                                                        </ColumnSettings>
                                                    </ig:ColumnResizing>
                                                    <ig:Selection CellClickAction="Row" RowSelectType="Single">
                                                        <SelectionClientEvents RowSelectionChanged="onRowSelectionChanged" />
                                                    </ig:Selection>
                                                    <ig:Paging PageSize="20">
                                                    </ig:Paging>
                                                </Behaviors>
                                                <EditorProviders>
                                                    <ig:DropDownProvider ID="ddlpAcitve" EditorControl-EnableAutoCompleteFirstMatch="False" EditorControl-EnableAutoFiltering="Client">
                                                        <EditorControl ID="EditorControl1" DisplayMode="DropDown" DropDownContainerMaxHeight="200px"
                                                            EnableAnimations="false" EnableDropDownAsChild="false" TextField="Text" ValueField="Value"
                                                            Width="65px">
                                                            <DropDownItemBinding TextField="Text" ValueField="Value" />
                                                        </EditorControl>
                                                    </ig:DropDownProvider>
                                                </EditorProviders>
                                            </ig:WebDataGrid>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

            
        <script type="text/javascript" language="javascript">
              

        function onRowSelectionChanged(sender, eventArgs) {
            var rows = eventArgs.getSelectedRows();
            var selectedRow = rows.getItem(0);
            if (selectedRow) {
                selectedDataKey = selectedRow.get_dataKey();
            }

        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
