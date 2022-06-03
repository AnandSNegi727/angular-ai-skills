<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="ReportsConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.ReportsConfiguration" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript" id="igClientScript1">
        var IsDataChanged = false;
        function wdgEditFunction_Editing_CellValueChanged(sender, eventArgs) {
            IsDataChanged = true;
        }

        function WebDataGridView_DataFiltered(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

        function WebDataGridView_DataFiltering(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

        function WebDataGridView_ColumnFilterAdded(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

        function WebDataGridView_FilterDropdownDisplayed(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

        function WebDataGridView_FilterDropdownDisplaying(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

        function WebDataGridView_FilterDropdownHidden(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

        function WebDataGridView_FilterDropdownHidding(webDataGrid, evntArgs) {
            IsDataChanged = false;
        }

    </script>

    <script type="text/javascript">
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstReportTypes.ClientID %>');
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
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Reports Configuration</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstReportTypes" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstReportTypes_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <ig:WebDataGrid ID="whdgReports" runat="server" Width="100%" Height="500px" CssClass="permisson-grid"
                                                        AutoGenerateBands="False" AutoGenerateColumns="False" DataKeyFields="ReportID" BorderStyle="None"
                                                        EnableDataViewState="True" EnableAjax="False" OnDataFiltered="whdgReports_DataFiltered">
                                                        <Columns>
                                                            <ig:BoundDataField DataFieldName="ReportID" Key="ReportID" CssClass="wdgEditFunctionHide" Width="0px">
                                                                <Header CssClass="wdgEditFunctionHide" />
                                                            </ig:BoundDataField>
                                                            <ig:BoundCheckBoxField DataFieldName="Active" Key="Active" Header-Text="Active" CssClass="wdgEditFunctionCheck">
                                                                <Header CssClass="wdgEditFunctionCheck1" />
                                                            </ig:BoundCheckBoxField>
                                                            <ig:BoundDataField DataFieldName="ReportName" Key="ReportName" Header-Text="Report Name" CssClass="wdgEditFunctionPerm">
                                                                <Header CssClass="wdgEditFunctionPerm" />
                                                            </ig:BoundDataField>

                                                            <ig:BoundDataField DataFieldName="ReportDescription" Key="ReportDescription" Header-Text="Report Description" CssClass="wdgEditFunctionDesc">
                                                                <Header CssClass="wdgEditFunctionDesc" />
                                                            </ig:BoundDataField>
                                                        </Columns>
                                                        <Behaviors>
                                                            <ig:Filtering EnableInheritance="true">
                                                                <ColumnFilters>
                                                                </ColumnFilters>
                                                            </ig:Filtering>
                                                            <ig:EditingCore>
                                                                <EditingClientEvents CellValueChanged="wdgEditFunction_Editing_CellValueChanged" />
                                                                <Behaviors>
                                                                    <ig:CellEditing>
                                                                        <ColumnSettings>
                                                                            <ig:EditingColumnSetting ColumnKey="Active" ReadOnly="false" />
                                                                            <ig:EditingColumnSetting ColumnKey="ReportID" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="ReportName" ReadOnly="true" />
                                                                            <ig:EditingColumnSetting ColumnKey="ReportDescription" ReadOnly="true" />
                                                                        </ColumnSettings>
                                                                    </ig:CellEditing>

                                                                </Behaviors>
                                                            </ig:EditingCore>
                                                        </Behaviors>

                                                    </ig:WebDataGrid>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" ValidationGroup="Save" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
