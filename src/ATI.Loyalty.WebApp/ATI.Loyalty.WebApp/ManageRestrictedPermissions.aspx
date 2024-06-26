<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageRestrictedPermissions.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageRestrictedPermissions" %>


<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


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

        function headerCheckedChangedHandler(checkbox) {
            var grid = $find('<%=wdgEditFunction.ClientID%>');
            var checkBoxState = checkbox.checked;
            var columnKey = checkbox.parentElement.getAttribute("key");
            var rows = grid.get_rows();
            for (i = 0; i < rows.get_length() ; i++) {
                var cell = rows.get_row(i).get_cellByColumnKey(columnKey);
                cell._setCheckState(checkBoxState);
                cell.set_value(checkBoxState);
            }
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Managed Restricted Permissions</h3>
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
                                         <div class="col-3 col-md-3">
                                             <span>Category</span>
                                             <asp:DropDownList ID="ddlEditFunCat" runat="server" CssClass="form-control form-control-sm searchable" ClientIDMode="Static" OnSelectedIndexChanged="ddlEditFunCat_change" AutoPostBack="true">
                                             </asp:DropDownList>
                                         </div>
                                         <div class="col-3 col-md-3">
                                             <asp:Panel runat="server" DefaultButton="btnEditFunSearch">
                                                 <span>Search</span>
                                                 <asp:TextBox ID="txtEditFuncSearch" runat="server" TextMode="Search" PlaceHolder="Search" ClientIDMode="Static" CssClass="form-control form-control-sm"></asp:TextBox>
                                             </asp:Panel>
                                         </div>
                                         <div class="col0 col-md0 mt-4">
                                             <asp:LinkButton runat="server" ID="btnEditFunSearch" CssClass="btn btn-sm btn-info" OnClientClick="setReloadFalse();" OnClick="btnEditFunSearch_click"><i class="fa fa-search" title="Search"></i></asp:LinkButton>
                                         </div>
                                        <div class="col-1 col-md-1 mt-4">
                                              <asp:LinkButton ID="btn_RefreshPermissions" runat="server" CssClass="btn btn-sm bg-info" ToolTip="Refresh" OnClick="btn_RefreshPermissions_Click">
                                            <i class="fas fa-sync-alt"></i>     
                                            </asp:LinkButton>
                                        </div>

                                    </div>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <ig:WebDataGrid ID="wdgEditFunction" runat="server" Width="100%" Height="400px" 
                                                AutoGenerateBands="False" AutoGenerateColumns="False" DataKeyFields="FunctionID" BorderStyle="None"
                                                EnableDataViewState="True" EnableAjax="False" OnDataFiltering="wdgEditFunction_DataFiltering">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="FunctionID" Hidden="true" Key="FunctionID" CssClass="wdgEditFunctionHide" Width="0">
                                                        <Header CssClass="wdgEditFunctionHide" />
                                                    </ig:BoundDataField>
                                                    <ig:BoundCheckBoxField DataFieldName="IsRestricted" Key="IsRestricted"
                                                        Header-Text="<input type='checkbox' Style='margin-left:0px;' onchange='headerCheckedChangedHandler(this);'"
                                                        CssClass="wdgEditFunctionCheck"
                                                        Width="25px">
                                                        <Header CssClass="wdgEditFunctionCheck1" />
                                                    </ig:BoundCheckBoxField>
                                                    <ig:BoundDataField DataFieldName="FunctionCode" Key="FunctionCode" Header-Text="Permission Name" CssClass="wdgEditFunctionPerm">
                                                        <Header CssClass="wdgEditFunctionPerm" />
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="Category" Key="Category" Header-Text="Category" CssClass="wdgEditFunctionCat">
                                                        <Header CssClass="wdgEditFunctionCat" />
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="FunctionDesc" Key="FunctionDesc" Header-Text="Description" CssClass="wdgEditFunctionDesc">
                                                        <Header CssClass="wdgEditFunctionDesc" />
                                                    </ig:BoundDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Filtering Alignment="Top" Enabled="true">
                                                        <FilteringClientEvents DataFiltered="WebDataGridView_DataFiltered" DataFiltering="WebDataGridView_DataFiltering"
                                                            ColumnFilterAdded="WebDataGridView_ColumnFilterAdded" FilterDropdownDisplayed="WebDataGridView_FilterDropdownDisplayed"
                                                            FilterDropdownDisplaying="WebDataGridView_FilterDropdownDisplaying" FilterDropdownHidden="WebDataGridView_FilterDropdownHidden"
                                                            FilterDropdownHiding="WebDataGridView_FilterDropdownHidding" />
                                                    </ig:Filtering>
                                                    <ig:EditingCore>
                                                        <EditingClientEvents CellValueChanged="wdgEditFunction_Editing_CellValueChanged" />
                                                        <Behaviors>
                                                            <ig:CellEditing>
                                                                <ColumnSettings>
                                                                    <ig:EditingColumnSetting ColumnKey="isActive" ReadOnly="false" />
                                                                    <ig:EditingColumnSetting ColumnKey="FunctionCode" ReadOnly="true" />
                                                                    <ig:EditingColumnSetting ColumnKey="Category" ReadOnly="true" />
                                                                    <ig:EditingColumnSetting ColumnKey="FunctionDesc" ReadOnly="true" />
                                                                </ColumnSettings>
                                                            </ig:CellEditing>
                                                        </Behaviors>
                                                    </ig:EditingCore>
                                                </Behaviors>

                                            </ig:WebDataGrid>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblNewMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnEditFunCancel" runat="server" OnClick="btnEditFunCancel_click" Text="Cancel" CssClass="btn btn-sm btn-secondary" />
                                    <asp:Button ID="btnEditFunSave" runat="server" OnClick="btnEditFunSave_click" OnClientClick="setReloadFalse();" Text="Save" CssClass="btn btn-sm btn-info" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        var IsMenu = false;
        function setReloadFalse() {
            IsDataChanged = false;
            return true;
        }

        $('.left-content').click(function (event) {
            var controlid = event.target.id;
            if (controlid.indexOf('main_nav') >= 0)
                IsMenu = true;
            else
                IsMenu = false;

        });

        $('#<%=ddlEditFunCat.ClientID%>').change(function () {
            setReloadFalse();
        });
        function RefreshPermissions() {
            document.getElementById('<%=btn_RefreshPermissions.ClientID%>').click();
        }

        window.onbeforeunload = function () {
            if (IsDataChanged && !IsMenu) {
                return 'Are you sure you want to leave?';
            }
        };
    </script>
    <asp:HiddenField ID="hdnDefaultSiteId" runat="server" />
    <asp:HiddenField ID="hidShowLeave" Value="0" runat="server" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
