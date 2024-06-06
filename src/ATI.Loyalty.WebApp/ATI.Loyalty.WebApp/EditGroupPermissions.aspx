<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="EditGroupPermissions.aspx.cs" Inherits="ATI.Loyalty.WebApp.EditGroupPermissions" %>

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

    <script language="javascript" type="text/javascript">

        function checkdefaultsitesetting() {

            var lstselsites = document.getElementById("<%=lstselectedSites.ClientID%>").value;
            var _hdnvalue = document.getElementById("<%=hdnDefaultSiteId.ClientID%>").value;

            //listbox selection defaultvalue
            if (lstselsites == _hdnvalue) {
                document.getElementById("<%=chkDefaultSite.ClientID%>").checked = true;
            }
            else {
                document.getElementById("<%=chkDefaultSite.ClientID%>").checked = false;
            }

        }

        function setdefaultsitevalue() {
            var lstselsites1 = document.getElementById("<%=lstselectedSites.ClientID %>").value;
            var _checkstatus = document.getElementById("<%=chkDefaultSite.ClientID %>").checked;

            if (_checkstatus == true) {
                document.getElementById("<%=hdnDefaultSiteId.ClientID %>").value = lstselsites1;

            }
            else {
                document.getElementById("<%=hdnDefaultSiteId.ClientID %>").value = "0";
            }
        }

    </script>

    <style type="text/css">
        .grid table td {
            padding: 2px !important;
        }

        .wdgEditFunctionHide {
            display: none;
        }

        .wdgEditFunctionCheck {
            width: 20px;
        }

        .wdgEditFunctionPerm {
            width: 300px;
        }

        .wdgEditFunctionCat {
            width: 100px;
        }

        .wdgEditFunctionDesc {
            width: 300px;
        }

        .permisson-grid div[mkr="container"] {
            overflow: hidden !important;
            overflow-y: hidden !important;
        }

        .permisson-grid col[sub="vScrWidth"] {
            display: none;
        }

        .permisson-grid div[mkr="vScrBar"] {
            display: none;
        }

        .permisson-grid tr[mkr="hScrHeight"] {
            display: none;
        }

        .permisson-grid .wdgEditFunctionDesc {
            padding-right: 10px !important;
        }

        .collapsed-row {
            display: none;
            padding: 0px;
            margin: 0px;
        }

        .chkPrntRow:indeterminate {
            box-shadow: 0 0 0px 0px;
        }

        .chkDefaultMargin {
            margin-left: 61px !important;
            /*height: 20px;
            width: 17px;*/
        }

        .chkChildAttr {
            /*height: 20px !important;
            width: 17px !important;*/
            margin-left: 15px !important;
        }

        .chkConsolidatedAtrr {
            /*height: 20px;
            width: 18px;*/
            margin: 0px 0px 0px 17px !important;
        }

        #ctl00_ContentPlaceHolder1_grdPrntBckt_ctl01_chkPrntchkdAll {
            /*height: 25px; 
            width: 18px;*/
            margin-left: 62px;
        }

        .SearchBtn {
            background-image: url('./Images/buttonView.png')
        }

        .btn-expnd {
            padding: .175rem .75rem !important;
            vertical-align: top !important;
        }
    </style>

    <script type="text/javascript">

        $(document).ready(function () {
            ExpandCollapseBtnHide();
        });

        function checkAllGridRows(objRef) {
            var isParentChecked = $('#' + objRef.id)[0].checked;

            var consolidatedLength = $("#<%=grdPrntBckt.ClientID%> input[class*='chkConsolidatedAtrr']:checkbox").length;
            for (var i = 0; i < consolidatedLength; i++) {
                //Check/uncheck all checkboxes in childgrid list according to main checkbox 
                var childChkBoxRef = $("#<%=grdPrntBckt.ClientID%> input[class*='chkConsolidatedAtrr']:checkbox")[i];
                checkChildAll(childChkBoxRef, isParentChecked);
            }

            //Check/uncheck all checkboxes in list according to main checkbox 
            $("#<%=grdPrntBckt.ClientID %> tr").each(function (index, value) {
                var checkboxId = $("#<%=grdPrntBckt.ClientID %> input[id*='chkPrntRow']:checkbox")[index].id;
                     if (checkboxId != " ") {
                         $("#" + checkboxId).prop("checked", isParentChecked);
                     }
                 });
        }

        function checkChildAll(objRef, isTrue) {
            var parentRow = objRef.parentNode.parentNode.nextSibling;
            var childTableId = $('#' + parentRow.id).find('table')[0].id;

            $('#' + childTableId + ' tr').each(function (index, value) {
                //Skip first(header) row
                var $tds = $(this).find('td');
                if ($tds[0].children.length >= 0) {
                    var cntrdId = $tds[0].children[0].id;
                    var cntrlType = $('#' + cntrdId).attr('type');
                    if (cntrlType == "checkbox") {
                        $("#" + cntrdId).prop("checked", isTrue);
                    }
                }
            });
        }


        function ExpandCollapseBtnHide() {
            $("#<%=grdPrntBckt.ClientID %> tr").each(function (index, value) {
                //Skip first(header) row
                if (!this.rowIndex) return;

                var $tds = $(this).find('td');

                if (value.id == "") {
                    if ($tds[0].children.length >= 2) {
                        var bucketViewType = $.trim($('#' + $tds[0].children[0].id).attr('bucketType'));
                        var btnId = $tds[0].children[0].id;
                        var chkId = $tds[0].children[1].id;
                        if (bucketViewType == 'Default') {
                            $('#' + btnId).hide();
                            $('#' + chkId).addClass('chkDefaultMargin');
                        }
                        if (bucketViewType == 'Consolidated') {
                            $('#' + chkId).addClass('chkConsolidatedAtrr');
                        }
                    }
                }
            });
        }

        function ToggleGridPanel(btn, row) {
            var current = $('#' + row).css('display');
            if (current == 'none') {
                $('#' + row).show();
                $('#' + btn.childNodes[1].id).removeClass('fa fa-chevron-circle-right text-info')
                $('#' + btn.childNodes[1].id).addClass('fa fa-chevron-circle-down text-info')
            } else {
                $('#' + row).hide();
                $('#' + btn.childNodes[1].id).removeClass('fa fa-chevron-circle-down text-info')
                $('#' + btn.childNodes[1].id).addClass('fa fa-chevron-circle-right text-info')
            }
            return false;
        }

        function Check_Click(objRef) {

            var isChildChecked = $('#' + objRef.id)[0].checked;

            var beforeRow = objRef.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode.previousElementSibling.firstElementChild;

            var prntChckBoxId = beforeRow.children[1].id;

            var childTable = objRef.parentNode.parentNode.parentNode.parentNode;

            var countLoop = 0;
            var countTrue = 0;
            var countFalse = 0;

            if (!isChildChecked) {
                var checkbox = document.getElementById(prntChckBoxId);
                checkbox.indeterminate = true;
            }

            $('#' + childTable.id + ' tr').each(function (index, value) {
                //Skip first(header) row
                countLoop++;
                var $tds = $(this).find('td');
                if ($tds[0].children.length >= 0) {
                    var cntrdId = $tds[0].children[0].id;
                    var cntrlType = $('#' + cntrdId).attr('type');
                    if (cntrlType == "checkbox") {
                        if ($('#' + cntrdId)[0].checked == false) {
                            //Header checkbox uncheck
                            $("#ctl00_ContentPlaceHolder1_grdPrntBckt_ctl01_chkPrntchkdAll").prop("checked", $('#' + cntrdId)[0].checked);
                            countFalse++;
                        }
                        else {
                            countTrue++;
                        }
                    }
                }
            });

            if (countFalse >= countTrue) {
                var checkbox = document.getElementById(prntChckBoxId);
                checkbox.indeterminate = true;
            }
            if (countTrue == countLoop) {
                var checkbox = document.getElementById(prntChckBoxId);
                checkbox.indeterminate = false;
                $("#" + prntChckBoxId).prop("checked", true);
            }
            if (countFalse == countLoop) {
                var checkbox = document.getElementById(prntChckBoxId);
                checkbox.indeterminate = false;
                $("#" + prntChckBoxId).prop("checked", false);
            }
        }

        function checkAll(objRef) {

            if (objRef.checked == false) {
                $("#ctl00_ContentPlaceHolder1_grdPrntBckt_ctl01_chkPrntchkdAll").prop("checked", false);
            }
            var parentRow = objRef.parentNode.parentNode.nextSibling;
            var childTableId = $('#' + parentRow.id).find('table')[0].id;

            $('#' + childTableId + ' tr').each(function (index, value) {
                //Skip first(header) row
                var $tds = $(this).find('td');
                if ($tds[0].children.length >= 0) {
                    var cntrdId = $tds[0].children[0].id;
                    var cntrlType = $('#' + cntrdId).attr('type');
                    if (cntrlType == "checkbox") {
                        $("#" + cntrdId).prop("checked", $('#' + objRef.id)[0].checked);
                    }
                }
            });
        }

        function CallPopUp()
        {
           
            var queryParam = "BrowseFile.aspx?adgroupid=" + <%= ddlUsergrp.SelectedValue%>;
            showModelPopup('Browse File', queryParam , '', '', '', '100px');
            return false;
        }



    </script>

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
            for (i = 0; i < rows.get_length(); i++) {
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
                    <h3 class="card-title"><%=Localize("ScreenName") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-2">
                            <asp:Label runat="server" ID="lblUserId" Text="<%$ Resources: Lbl_UsrGrp %>" />
                            <asp:DropDownList ID="ddlUsergrp" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlUsergrp_SelectedIndexChanged" AutoPostBack="True">
                            </asp:DropDownList>
                        </div>

                        <div class="col-10">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="Btneditfns" runat="server" CssClass="nav-link" Text="<%$ Resources: Btn_Prmssion %>" OnClick="Btneditfns_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="Btneditsites" runat="server" CssClass="nav-link" Text="<%$ Resources: Btn_Edit_Site %>" OnClick="Btneditsites_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="Btneditlocation" runat="server" CssClass="nav-link" Text="<%$ Resources: Btn_Edit_Dept %>" OnClick="Btneditlocation_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCopyPermissions" runat="server" CssClass="nav-link" Text="<%$ Resources: Btn_Copy_User %>" OnClick="btnCopyPermissions_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnBucketAssociation" runat="server" CssClass="nav-link" Text="<%$ Resources: Btn_Bucket_Perm %>" OnClick="btnBucketAssociation_Click" />
                                        </li>
                                    </ul>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel runat="server" Visible="false" ID="tdfns">
                                        <div class="row">
                                            <div class="form-group col-6 col-md-6">
                                                <span><%=Localize("Dv_Ctrgry") %></span>
                                                <asp:DropDownList ID="ddlEditFunCat" runat="server" CssClass="form-control form-control-sm searchable" ClientIDMode="Static" OnSelectedIndexChanged="ddlEditFunCat_change" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>

                                            <div class="form-group col-4 col-md-4">
                                                <asp:Panel runat="server" DefaultButton="btnEditFunSearch">
                                                    <span>Search Permissions</span>
                                                    <asp:TextBox ID="txtEditFuncSearch" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </asp:Panel>
                                            </div>

                                            <div class="form-group col-2 col-md-2 mt-3 pt-1">
                                                <asp:ImageButton ID="iBtnClearSearch" runat="server" CssClass="btn btn-sm btn-secondary" OnClick="iBtnClearSearch_click" Visible="false" />
                                                <asp:Button ID="btnEditFunSearch" runat="server" OnClick="btnEditFunSearch_click" CssClass="btn btn-sm btn-success"
                                                    Text="<%$ Resources: Btn_Srch %>" OnClientClick="setReloadFalse();" />
                                                <div style="display: none">
                                                    <asp:Button ID="btn_RefreshPermissions" runat="server" CssClass="btn btn-sm btn-secondary" OnClick="btn_RefreshPermissions_Click" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 scroll-y" style="height: 400px;">
                                                <ig:WebDataGrid ID="wdgEditFunction" runat="server" CssClass="permisson-grid"
                                                    AutoGenerateBands="False" AutoGenerateColumns="False" DataKeyFields="FunctionId" BorderStyle="None"
                                                    EnableDataViewState="True" EnableAjax="False" OnDataFiltering="wdgEditFunction_DataFiltering" Width="100%">
                                                    <Columns>
                                                        <ig:BoundDataField DataFieldName="FunctionId" Key="FunctionId" CssClass="wdgEditFunctionHide">
                                                            <Header CssClass="wdgEditFunctionHide" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundCheckBoxField DataFieldName="isActive" Key="isActive" Header-Text="<input type='checkbox' onchange='headerCheckedChangedHandler(this);'" CssClass="wdgEditFunctionCheck">
                                                            <Header CssClass="wdgEditFunctionCheck1" />
                                                        </ig:BoundCheckBoxField>
                                                        <ig:BoundDataField DataFieldName="FunctionCode" Key="FunctionCode" Header-Text="<%$ Resources: IgGridColumn_FnCd %>" CssClass="wdgEditFunctionPerm">
                                                            <Header CssClass="wdgEditFunctionPerm" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="Category" Key="Category" Header-Text="<%$ Resources: IgGridColumn_FnCtgry %>" CssClass="wdgEditFunctionCat">
                                                            <Header CssClass="wdgEditFunctionCat" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="FunctionDesc" Key="FunctionDesc" Header-Text="<%$ Resources: IgGridColumn_FnDesc %>" CssClass="wdgEditFunctionDesc">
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
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel runat="server" Visible="false" ID="tdsites">
                                        <div class="row">
                                            <div class="form-group col-3 col-md-3 form-check mt-2 ml-3">
                                                <asp:CheckBox ID="chkDefaultSite" runat="server" Text="SET AS DEFAULT SITE" onclick="setdefaultsitevalue()" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-bold">
                                                <span>Add or Remove Site Associations</span>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-5 col-md-5">
                                                <span class="text-bold">Sites NOT Associated</span>
                                                <asp:TextBox ID="txtSitesFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnSelectedSearchList()" onsearch="UnSelectedSearchList()"
                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                <asp:ListBox ID="LstNonselectedsites" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                            </div>

                                            <div class="col-2 col-md-2 pt-4">
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnAddSites" runat="server" CssClass="btn btn-sm" OnClick="BtnAddSites_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnAddAllSites" runat="server" CssClass="btn btn-sm" OnClick="BtnAddAllSites_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnRemoveAllSites" runat="server" CssClass="btn btn-sm" OnClick="BtnRemoveAllSites_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnRemoveSites" runat="server" CssClass="btn btn-sm" OnClick="BtnRemoveSites_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>

                                            <div class="col-5 col-md-5">
                                                <span class="text-bold">Sites Associated</span>
                                                <asp:TextBox ID="txtSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedSearchList()" onsearch="SelectedSearchList()" MaxLength="80"
                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                <asp:ListBox ID="lstselectedSites" runat="server" Height="200px" onchange="checkdefaultsitesetting();" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel runat="server" Visible="false" ID="tdloc">
                                        <div class="row">
                                            <div class="col-5 col-md-5">
                                                <span class="text-bold">NOT Associated</span>
                                                <asp:TextBox ID="txtFilterLoc" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnLocSelectedSearchList()" onsearch="UnLocSelectedSearchList()"
                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                <asp:ListBox ID="LstNonSelectedLocation" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                            </div>

                                            <div class="col-2 col-md-2 pt-4">
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnAddLocation" runat="server" CssClass="btn btn-sm" OnClick="BtnAddLocation_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnAddAllLocation" runat="server" CssClass="btn btn-sm" OnClick="BtnAddAllLocation_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnRemoveAllLocation" runat="server" CssClass="btn btn-sm" OnClick="BtnRemoveAllLocation_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="BtnRemoveLocation" runat="server" CssClass="btn btn-sm" OnClick="BtnRemoveLocation_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>

                                            <div class="col-5 col-md-5">
                                                <span class="text-bold">Associated</span>
                                                <asp:TextBox ID="txtFilterSlctdLoc" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="LocSelectedSearchList()" onsearch="LocSelectedSearchList()" MaxLength="80"
                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                <asp:ListBox ID="LstSelectedLocation" runat="server" Height="200px" onchange="checkdefaultsitesetting();" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel runat="server" Visible="false" ID="tdCopyPermissions">
                                        <div class="row">
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label runat="server" ID="lblUserGroup" Text="<%$ Resources: Lbl_Srce_Usr_Grup %>" CssClass="mrgn-lft5px" />
                                                <asp:DropDownList ID="ddlCopyFrom" CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCopyFrom_SelectedIndexChanged">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-4 col-md-4">
                                                <span><%=Localize("Lbl_Dstnatn") %></span>
                                                <asp:DropDownList ID="ddlCopyTo" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-4 col-md-4 form-check mt-3">
                                                <asp:CheckBox ID="chkCopyBucketViewPrmsn" runat="server" Checked="false" /><span><%=Localize("Chk_Bckt_Prmsn") %></span>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div id="tdBucketAssociation" runat="server" visible="false">

                                        <div class="row">
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Panel ID="p1" runat="server" DefaultButton="btnPrmsnSrch">
                                                    <asp:TextBox ID="txtBcktPrmsnFltr" runat="server" CssClass="form-control form-control-sm" AutoCompleteType="Search" MaxLength="50" TextMode="Search" Placeholder="Search">
                                                    </asp:TextBox>
                                                </asp:Panel>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <asp:Button ID="btnPrmsnSrch" runat="server" Text="Search" CssClass="btn btn-sm btn-success" OnClick="btnPrmsnSrch_Click" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 scroll-y" style="height: 500px;">
                                                <asp:UpdatePanel ID="updtePnlBcktAsstn" runat="server">
                                                    <ContentTemplate>
                                                        <asp:GridView ID="grdPrntBckt" runat="server" DataKeyNames="BucketViewId" Width="100%" GridLines="None"
                                                            AutoGenerateColumns="False" OnRowDataBound="grdBcktAssociation_RowDataBound" CssClass="table table-head-fixed text-nowrap"
                                                            CellPadding="3" ShowHeaderWhenEmpty="True" EmptyDataText="<%$ Resources: Grid_Empty_ErrMsg %>">
                                                            <Columns>
                                                                <asp:TemplateField>
                                                                    <HeaderTemplate>
                                                                        <asp:CheckBox runat="server" ID="chkPrntchkdAll" onclick="checkAllGridRows(this);" />
                                                                    </HeaderTemplate>
                                                                    <ItemTemplate>
                                                                        <button id='btnExpndCllpse<%# Eval("BucketViewId") %>' buckettype='<%# Eval("BucketViewType") %>' class="btn h-auto w-auto btn-expnd" onclick="return ToggleGridPanel(this, 'tr<%# Eval("BucketViewId") %>')">
                                                                            <i id='iExpndCllpse<%# Eval("BucketViewId") %>' class="fa fa-chevron-circle-right text-info"></i>
                                                                        </button>
                                                                        <asp:CheckBox ID="chkPrntRow" runat="server" onclick="checkAll(this);" />
                                                                        <asp:HiddenField ID="hdnBcktVwId" runat="server" Value='<%# Eval("BucketViewId") %>' />
                                                                        <asp:HiddenField ID="hdnBcktVwTpe" runat="server" Value='<%# Eval("BucketViewType") %>' />
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$ Resources: Grid_HdrName %>" ItemStyle-Width="85%">
                                                                    <ItemTemplate>
                                                                        <%# Eval("BucketViewName") %>
                                                                        <%# MyNewRow(Eval("BucketViewId"),Eval("BucketViewType")) %>
                                                                        <asp:GridView ID="chldGrdBckts" runat="server" Width="100%" GridLines="None" ShowHeader="false"
                                                                            AutoGenerateColumns="false" DataKeyNames="BucketInfoId" AllowPaging="false" RowStyle-Height="40px">
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <asp:CheckBox ID="chkChld" runat="server" onclick="Check_Click(this);" />
                                                                                    </ItemTemplate>
                                                                                </asp:TemplateField>
                                                                                <asp:BoundField DataField="BucketViewId" HeaderText="Bucket ID" Visible="false" />
                                                                                <asp:BoundField DataField="BucketInfoId" HeaderText="BucketInfo ID" Visible="false" />
                                                                                <asp:BoundField DataField="BucketName" ItemStyle-Width="88%" />
                                                                            </Columns>
                                                                        </asp:GridView>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <EmptyDataRowStyle ForeColor="Red" HorizontalAlign="Center" Font-Size="Medium" />
                                                        </asp:GridView>
                                                    </ContentTemplate>
                                                </asp:UpdatePanel>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer ">
                                    <asp:Panel runat="server" ID="pnltdfns" Visible="false">
                                        <div class="row form-group">
                                            <div class="col text-left">
                                                <asp:Button ID="btnImportPermissions" runat="server" CssClass="btn btn-sm btn-info " OnClientClick="return CallPopUp()" Text="<%$ Resources: ImportPermissions %>" />
                                                <asp:Button ID="btnExportPermissions" runat="server" CssClass="btn btn-sm btn-info " OnClick="btnExportPermissions_Click" Text="<%$ Resources: ExportPermissions %>" />
                                                <asp:LinkButton ID="lbDownloadSampleXls" runat="server" Font-Underline="true" OnClick="lbDownloadSampleXls_Click" Text="<%$ Resources: DownloadSample %>"></asp:LinkButton>
                                            </div>
                                            <div class="col text-right">
                                                <asp:Button ID="btnEditFunSave" runat="server" OnClick="btnEditFunSave_click" CssClass="btn btn-sm btn-info " OnClientClick="setReloadFalse();" Text="<%$ Resources: Btn_Save %>" />
                                                <asp:Button ID="btnEditFunCancel" runat="server" OnClick="btnEditFunCancel_click" CssClass="btn btn-sm btn-secondary" Text="<%$ Resources: Btn_Cancel %>" />
                                            </div>
                                        </div>

                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnltdsites" Visible="false" CssClass="text-right">
                                        <asp:Button ID="BtnSaveSites" runat="server" Text="<%$ Resources: Btn_Save %>" CssClass="btn-sm btn btn-info" OnClick="BtnSaveSites_Click" />
                                        <asp:Button ID="btnCancelSites" runat="server" Text="<%$ Resources: Btn_Cancel %>" CssClass="btn-sm btn btn-secondary"
                                            OnClick="btnCancelSites_Click" />
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnltdloc" Visible="false" CssClass="text-right">
                                        <asp:Button ID="BtnSaveLocation" runat="server" Text="<%$ Resources: Btn_Save %>" CssClass="btn btn-sm btn-info"
                                            OnClick="BtnSaveLocation_Click" />
                                        <asp:Button ID="BtnCancelLocation" runat="server" Text="<%$ Resources: Btn_Cancel %>" CssClass="btn btn-sm btn-secondary"
                                            OnClick="BtnCancelLocation_Click" />
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnltdCopyPermissions" Visible="false" CssClass="text-right">
                                        <asp:Button ID="btnSave" runat="server" Text="<%$ Resources: Btn_Save %>" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info" />
                                        <asp:Button ID="btnCancel" runat="server" Text="<%$ Resources: Btn_Cancel %>" OnClick="btnCancel_Click" CssClass="btn btn-sm btn-secondary" />
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnltdBucketAssociation" Visible="false" CssClass="text-right">
                                        <asp:Button ID="btnPrmsnSave" runat="server" Text="<%$ Resources: Btn_Save %>" OnClick="btnPrmsnSave_Click" CssClass="btn btn-sm btn-info" />
                                        <asp:Button ID="btnBcktCancel" runat="server" Text="<%$ Resources: Btn_Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnBcktCancel_Click" />
                                    </asp:Panel>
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

    <script type="text/javascript" language="javascript">
        function UnSelectedSearchList() {

            var selectionEl = document.getElementById('<%= LstNonselectedsites.ClientID %>');
                            var tb = document.getElementById('<%= txtSitesFilter.ClientID %>');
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

            var selectionEl = document.getElementById('<%= lstselectedSites.ClientID %>');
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

        function UnLocSelectedSearchList() {

            var selectionEl = document.getElementById('<%= LstNonSelectedLocation.ClientID %>');
                var tb = document.getElementById('<%= txtFilterLoc.ClientID %>');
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

        function LocSelectedSearchList() {

            var selectionEl = document.getElementById('<%= LstSelectedLocation.ClientID %>');
            var tb = document.getElementById('<%= txtFilterSlctdLoc.ClientID %>');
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

    <asp:HiddenField ID="hdnDefaultSiteId" runat="server" />
    <asp:HiddenField ID="hidShowLeave" Value="0" runat="server" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
