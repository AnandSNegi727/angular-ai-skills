<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" EnableEventValidation="false"
    CodeBehind="CompingGroupPermission.aspx.cs" Inherits="ATI.Loyalty.WebApp.CompingGroupPermission" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Assembly="AjaxControlToolkit, Version=19.1.0.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="js/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
    <link href="CSS/comping-group-permission.css" rel="stylesheet" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^\d*\.?\d*$/ });

            PreventEventBubbling();
        });

        $(document).on('change', 'input', function () {
            $("#ctl00_ContentPlaceHolder1_hidValueChanged").val("1");
        });

        $(".IsChanged").change(function () {
            alert("Handler for .change() called.");
        });

        function SearchCompLimitsGrid() {
            var tb = document.getElementById('<%= txtFilterGrid.ClientID %>');
            var grid = document.getElementById('<%= gvCompLimits.ClientID %>');
            var key = tb.value;
            var rowData;
            for (var i = 1; i < grid.rows.length; i++) {
                rowData = grid.rows[i];
                var styleDisplay = '';
                if (key != null) {
                    if ((rowData.cells[0].innerText).toLowerCase().includes(key))
                        styleDisplay = '';
                    else {
                        styleDisplay = 'none';
                    }
                }
                grid.rows[i].style.display = styleDisplay;
            }
        }

        function PreventEventBubbling() {

          <%--  document.getElementById('<%= cblTargetBucketView.ClientID %>').addEventListener('change', function (event) {
                event.stopPropagation();
            });  --%>        
        }

        function isNumberKey(evt, value) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
            if (value.length >= 9) {
                return false;
            }
            return true;
        }
        function isValidNumber(event) {
            var clipboardData = event.clipboardData || window.clipboardData;
            var pastedData = clipboardData.getData('Text');
            if (pastedData.match(/^\d+$/)) {
                return true;
            }
            return false;
        }

        function allowOnlyDecimal(object, e) {
            var regex = new RegExp("^[0-9\.]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function isValidDecimal(event) {
            var clipboardData = event.clipboardData || window.clipboardData;
            var pastedData = event.clipboardData.getData('text');
            if (pastedData.match(/^[1-9]\d*(\.\d+)?$/)) {
                return true;
            }
            return false;
        }

        $(function () {
            $("[id*=gvADGroupAdjLimit] td").hover(function () {
                $("td", $(this).closest("tr")).addClass("hover_row");
            }, function () {
                $("td", $(this).closest("tr")).removeClass("hover_row");
            });
        });

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstOtltsNongranted1.ClientID %>');
            var tb = document.getElementById('<%= txtFilter1.ClientID %>');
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
        function OtltsgrantedSearch() {

            var selectionEl = document.getElementById('<%= lstOtltsgranted1.ClientID %>');
            var tb = document.getElementById('<%= txtFilter2.ClientID %>');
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Player Transaction Limits</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card">
                    <div class="row">
                        <div class="col-12 col-md-12">
                            <ul class="nav nav-pills ml-auto p-2">                               

                                <li class="nav-item">
                                    <div class="col col-md">
                                        <asp:LinkButton ID="btnComp" runat="server" Text="Comp Limits by Outlet" CssClass="" ToolTip="Comp Limits by Outlet"
                                            OnClick="btnComp_Click" />
                                    </div>
                                </li>
                                <li class="nav-item">
                                    <div class="col col-md">
                                        <asp:LinkButton ID="btnBucket" runat="server" Text="Adjustment Limits by Bucket Type" CssClass="" ToolTip="Adjustment Limits by Bucket Type"
                                            OnClick="btnBucket_Click" />
                                    </div>
                                </li>
                                <li class="nav-item">
                                    <div class="col col-md">
                                        <asp:LinkButton ID="btnTier" runat="server" Text="Tier Adjustment Limits" CssClass="" ToolTip="Tier Adjustment Limits"
                                            OnClick="btnTier_Click" />
                                    </div>
                                </li>
                            </ul>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row">
                            <div class="col-2 col-md-2">
                                <asp:Label runat="server" ID="lblUserId" Text="AD User Group"></asp:Label>
                                <asp:DropDownList ID="ddlUsergrp" CssClass="form-control form-control-sm select2 searchable" runat="server" OnSelectedIndexChanged="ddlUsergrp_SelectedIndexChanged"
                                    AutoPostBack="True">
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>

                <asp:Panel ID="pnlTierLimit" runat="server">
                    <div class="card-body">
                        <div class="form-group">
                            <asp:Label runat="server" ID="lblTireAdjustmentLimits" Text="Tier Adjustment Limits"></asp:Label>
                        </div>
                        <div class="form-group row">
                            <div class="col col-md">
                                <div class="row">
                                    <div class="col-10">
                                        <asp:Label runat="server" ID="lblHighestTier" Text="Highest Tier Authorized for Manual Adjustment" Font-Bold="true"></asp:Label>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-3">
                                        <asp:DropDownList ID="ddlMaxTier" CssClass="form-control form-control-sm select2 searchable" runat="server" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddlMaxTier_SelectedIndexChanged">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-4 col-md-4"></div>
                            <div class="col-8 col-md-8">
                                <asp:Label ID="lblTierLimitMsg" runat="server" Text="" CssClass="error"></asp:Label>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-10 col-md-10"></div>
                            <div class="col-2 col-md-2">
                                <div class="form-group text-right">
                                    <asp:Button ID="btnTierLimitCancel" runat="server" AlternateText="Cancel" CssClass="btn btn-secondary btn-sm"
                                        Text="Cancel" OnClick="btnTierLimitCancel_Click" />
                                    <asp:Button ID="btnTierLimitSave" runat="server" AlternateText="Save" CssClass="btn btn-info btn-sm"
                                        Text="Save" OnClick="btnTierLimitSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>                                

                <asp:UpdatePanel ID="pnlBucketAdjustmentLimits" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlBucketLimit" runat="server">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col col-md">
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <label>Select Bucket</label>
                                                <asp:DropDownList ID="cmbBucketView" Style="z-index: 1" AutoPostBack="true" runat="server" OnSelectedIndexChanged="cmbBucketView_SelectedIndexChanged" CssClass="form-control form-control-sm select2 searchable"></asp:DropDownList>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <label>Maximum Adjustment by Transaction</label>
                                                <asp:TextBox ID="txtMaxAdjustment" runat="server" CssClass="form-control form-control-sm" onpaste="return isValidDecimal(event);" onkeypress="return allowOnlyDecimal(this,event);"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <div style="position: absolute; bottom: 0PX; right: 10Px;">
                                                    <asp:Button ID="btnAddBucketViewAdjLimit" runat="server" ToolTip="Add to list" Text="Add / Update" CssClass="btn btn-info btn-sm"
                                                        OnClick="AddBucketViewAdjLimit_Click" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row form-group" style="height: 250px; overflow-y: scroll;">
                                            <div class="col-12 col-md-12" style="position: relative;">
                                                <asp:GridView ID="gvADGroupAdjLimit" runat="server" AutoGenerateColumns="false" ShowHeaderWhenEmpty="true"
                                                    BorderStyle="None" SelectedIndex="-1" Font-Bold="False" CssClass="table table-head-fixed text-nowrap" GridLines="none"
                                                    DataKeyNames="BucketViewID" OnRowCommand="gvADGroupAdjLimit_RowCommand" OnRowDataBound="OnRowDataBound">
                                                    <Columns>  
                                                        <asp:BoundField DataField="BucketViewName" HeaderText="Bucket Name" HeaderStyle-Width="20%" />
                                                        <asp:TemplateField HeaderText="Bucket Name" Visible="true">
                                                            <HeaderTemplate>
                                                                <asp:LinkButton runat="server" ID="lnkSortBucketNameAsc" Width="5%" CssClass="btn h-auto w-auto" CommandName="Sorting" CommandArgument="Desc">
                                                                    <i class="fa  fa-chevron-circle-up text-success"></i>
                                                                </asp:LinkButton>

                                                                <asp:LinkButton runat="server" ID="lnkSortBucketNameDesc" Width="5%"  CssClass="btn h-auto w-auto" Visible="false" CommandName="Sorting" CommandArgument="Asc" Style="background-color: transparent;">
                                                                    <i class="fa fa-che fa-chevron-circle-down text-success"></i>
                                                                </asp:LinkButton>
                                                            </HeaderTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="MaxAdjustment" HeaderText="Max Adjustment" HeaderStyle-Width="30%" />
                                                    </Columns>
                                                    <EmptyDataTemplate>
                                                        <label style="color: Red; font-weight: bold; vertical-align: top">No records found !</label>
                                                    </EmptyDataTemplate>
                                                    <RowStyle />
                                                    <EmptyDataRowStyle />
                                                </asp:GridView>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-12 col-md-12 text-center">
                                                <asp:Label ID="lblMessageAdjustmentLimit" runat="server" Text="" CssClass="error"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col-10 col-md-10"></div>
                                            <div class="col-2 col-md-2">
                                                <div class="text-right">
                                                    <asp:Button ID="btnCancel1AdjLimit" runat="server" AlternateText="Cancel" CssClass="btn btn-sm btn-secondary"
                                                        Text="Cancel" OnClick="btnCancel_Click" />
                                                    <asp:Button ID="btnSaveAdjLimit" runat="server" AlternateText="Save" CssClass="btn btn-info btn-sm"
                                                        Text="Save" OnClick="btnSave2_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </ContentTemplate>
                </asp:UpdatePanel>

                <asp:Panel ID="pnlCompLimit" runat="server">
                    <div class="card-body">
                        <div>
                            <ig:WebDialogWindow ID="wdgCompLimitsConfirm" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                    HeaderCornerRightCssClass="cancel_title" />
                                <ContentPane CssClass="dialog_content">
                                    <Template>
                                        <div>
                                            <asp:Label ID="lblCancelMessage" runat="server" Text="" CssClass="message"></asp:Label>
                                        </div>
                                        <div class="dialog_buttons">
                                            <asp:Button ID="btnCancel_Yes" runat="server" Text="<%$ Resources: CancelYesButton %>" CssClass="dialog_button" OnClick="btnCancel_Yes_Click" />
                                            <asp:Button ID="btnCancel_No" runat="server" Text="<%$ Resources: CancelNoButton %>" CssClass="dialog_button" OnClick="btnCancel_No_Click" />
                                        </div>
                                    </Template>
                                </ContentPane>
                                <Header CaptionText="<%$ Resources: CompLimitsCaptionText %>" CaptionTextCssClass="cancel_caption">
                                    <CloseBox Visible="false"></CloseBox>
                                </Header>
                            </ig:WebDialogWindow>
                        </div>
                        <asp:UpdatePanel ID="upnlCompLimit" runat="server" >
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col col-md">
                                        <div class="row form-group">
                                            <div class="col-9 col-md-9">
                                                <span id="lblCompLimitsTitle" runat="server" class="GoLeft"><%=Localize("CompLimitsTitle") %></span>
                                            </div>
                                            <div class="col-3 col-md-3" style="text-align: right;">
                                                <asp:Button ID="btnCompLimitCopy" runat="server" Text="<%$ Resources: CompLimitCopyButton %>" class="btn btn-sm btn-warning" OnClick="btnCompLimitCopy_Click" />
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-3 col-md-3  form-group">
                                                <span id="lblBucketView"><%=Localize("BucketViewLable") %></span><span style="color: red;"> *</span>
                                                <asp:DropDownList ID="rblBucketView" AutoPostBack="true" runat="server" OnSelectedIndexChanged="lstBucketView_SelectedIndexChanged" onchange="javascript:setCompLimitsPristine()" CssClass="form-control form-control-sm searchable select2"></asp:DropDownList>
                                            </div>
                                            <div class="col-4 col-md-4"></div>
                                            <div  class="col-3 col-md-3 form-group">
                                                <span id="lblTargetBucketView"><%=Localize("TargetBucketViewLabel") %></span>
                                                <asp:DropDownList ID="cblTargetBucketView" runat="server" CssClass="form-control form-control-sm searchable select2" multiple="multiple"   data-placeholder="Select Bucket" />
                                            </div>
                                        </div>

                                        <div class="row  form-group">
                                            <div class="col-4 col-md-4">
                                                <span id="lblMaxLimitPerTrans"><%=Localize("MaxLimitPerTransLabel") %></span><span style="color: red;"> *</span>
                                            </div>
                                            <div class="col-2 col-md-2">
                                                <asp:TextBox ID="txtMaxLimitPerTrans" CssClass="form-control form-control-sm" runat="server" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setCompLimitsPristine()"></asp:TextBox>
                                            </div>
                                            <div class="col-1 col-md-1"></div>
                                            <div class="col-4 col-md-4">
                                                <asp:CheckBox ID="chkTransactionOverride" runat="server" onchange="javascript:setCompLimitsPristine()" /><span style="padding: 5px;"><%=Localize("TransactionOverrideCheck") %><span>
                                            </div>

                                        </div>
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <span id="lblMaxLimitPerUser"><%=Localize("MaxLimitPerUserLabel") %></span><span style="color: red;"> *</span>
                                            </div>
                                            <div class="col-2 col-md-2">
                                                <asp:TextBox ID="txtMaxLimitPerUser" CssClass="form-control form-control-sm" runat="server" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setCompLimitsPristine()"></asp:TextBox>
                                            </div>
                                            <div class="col-1 col-md-1"></div>
                                            <div class="col-4 col-md-4">
                                                <asp:CheckBox ID="chkUserOverride" runat="server" onchange="javascript:setCompLimitsPristine()" /><span style="padding: 5px;"><%=Localize("UserOverrideCheck") %></span>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <span id="lblMaxLimitPerGuest"><%=Localize("MaxLimitPerGuestLabel") %></span><span style="color: red;"> *</span>
                                            </div>
                                            <div class="col-2 col-md-2">
                                                <asp:TextBox ID="txtMaxLimitPerGuest" CssClass="form-control form-control-sm" runat="server" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setCompLimitsPristine()"></asp:TextBox>
                                            </div>
                                            <div class="col-1 col-md-1"></div>
                                            <div class="col-4 col-md-4">
                                                <asp:CheckBox ID="chkGuestOverride" runat="server" onchange="javascript:setCompLimitsPristine()" /><span style="padding: 5px;"><%=Localize("GuestOverrideCheck") %><span>
                                            </div>
                                        </div>
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <span id="lblMaxNegativeLimit"><%=Localize("MaxNegativeLimitLabel") %></span><span style="color: red;"> *</span>
                                            </div>
                                            <div class="col-2 col-md-2">
                                                <asp:TextBox ID="txtMaxNegativeLimit" CssClass="form-control form-control-sm" runat="server" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setCompLimitsPristine()"></asp:TextBox>
                                            </div>
                                            <div class="col-1 col-md-1"></div>
                                            <div class="col-4 col-md-4">
                                                <asp:CheckBox ID="chkNegativeOverride" runat="server" onchange="javascript:setCompLimitsPristine()" /><span style="padding: 5px;"><%=Localize("NegativeOverrideCheck") %><span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-6 col-md-6 form-group">
                                        <strong><%=Localize("CompOutletsTitle") %></strong>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-12 col-md-12">
                                        <div class="row card-body">
                                            <div class="col-5 col-md-5 col-sm-5 form-group">
                                                <asp:Label ID="Label8" Text="<%$ Resources: OutletsNotAuthorizedLabel %>" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtFilter1" class="form-control form-control-sm" placeholder="Search" runat="server" onkeyup="SearchList()" onsearch="SearchList()"></asp:TextBox>
                                                <asp:ListBox ID="lstOtltsNongranted" runat="server" Visible="false"
                                                    DataTextField="Name" DataValueField="ID" SelectionMode="Multiple"></asp:ListBox>
                                                <asp:ListBox ID="lstOtltsNongranted1" runat="server" Style="height: 200px;" CssClass="form-control form-control-sm"
                                                    DataTextField="Name" DataValueField="ID" SelectionMode="Multiple" onchange="javascript:setCompLimitsPristine()"></asp:ListBox>
                                            </div>
                                            <div style="height: 200px; margin-top: 55Px;">
                                                <div class="form-group">
                                                    <div class="row">
                                                        <asp:LinkButton runat="server" ID="btnAddOne2" class="btn h-auto w-auto" OnClick="BtnAdd_Click">
                                                           <i class="fa fa-2x fa-step-forward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="row">
                                                        <asp:LinkButton runat="server" ID="btnAddAll2" class="btn h-auto w-auto" OnClick="BtnAddall_Click">
                                                         <i class="fa fa-2x fa-fast-forward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="row">
                                                        <asp:LinkButton runat="server" ID="btnRemoveAll2" class="btn h-auto w-auto" OnClick="BtnRemoveall_Click">
                                                             <i class="fa fa-2x fa-fast-backward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                    <div class="row">
                                                        <asp:LinkButton runat="server" ID="btnRemoveOne2" class="btn h-auto w-auto" OnClick="Btnremove_Click">
                                                           <i class="fa fa-2x fa-step-backward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-5 col-md-5 col-sm-5 form-group">
                                                <asp:Label ID="Label11" Style="margin-left: 5px;" Text="<%$ Resources: OutletsAuthorizedLabel %>" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtFilter2" class="form-control form-control-sm" placeholder="Search" runat="server" onkeyup="OtltsgrantedSearch()" onsearch="OtltsgrantedSearch()"></asp:TextBox>
                                                <asp:ListBox ID="lstOtltsgranted" runat="server" Visible="false" CssClass="form-control form-control-sm"
                                                    DataTextField="Name" DataValueField="ID" SelectionMode="Multiple"></asp:ListBox>
                                                <asp:ListBox ID="lstOtltsgranted1" runat="server" CssClass="form-control form-control-sm" Style="height: 200px;"
                                                    DataTextField="Name" DataValueField="ID" SelectionMode="Multiple" onchange="javascript:setCompLimitsPristine()"></asp:ListBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </ContentTemplate>
                            <Triggers>
                                <asp:PostBackTrigger ControlID="lbDownloadSampleXls" />
                                <asp:PostBackTrigger ControlID="btnUploadExcel" />
                                <asp:AsyncPostBackTrigger ControlID="rblBucketView" />
                                <asp:PostBackTrigger ControlID="btnCompLimitCopy" />
                                <asp:PostBackTrigger ControlID="cblTargetBucketView"  />
                            </Triggers>
                        </asp:UpdatePanel>
                        <asp:Panel ID="pnlCommands" runat="server">
                            <div class="row">
                                <div class="col-12 col-md-12">
                                    <div class="row">
                                        <div class="col-5 col-mid-5"></div>
                                        <div class="col">
                                            <asp:Label ID="lblCompLimitMsg" runat="server" Text="" CssClass="error"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <asp:Panel runat="server" ID="pnlExcelError" Visible="false" Style="text-align: center;">
                                            <asp:Label ID="lblExcelError" runat="server" Text="<%$ Resources: ERROR_FILE %>" ForeColor="Red"></asp:Label>
                                            <asp:LinkButton ID="lnkExcelError" runat="server" Text="here" OnClick="lnkExcelError_Click" ForeColor="Red" Font-Underline="true"></asp:LinkButton>
                                        </asp:Panel>
                                        <div>
                                            <ajaxToolkit:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Panl1" TargetControlID="btnUploadFile" CancelControlID="cancelUploadExcel"
                                                BackgroundCssClass="Background" Drag="true">
                                            </ajaxToolkit:ModalPopupExtender>
                                            <asp:Panel ID="Panl1" runat="server" CssClass="Popup" align="center" Style="display: none; border: 1px solid black;">
                                                <div class="GoLeft" style="width: 306px; text-align: center; font-size: 15px; font-weight: bold; background: #6495ed; color: white; height: 23px; padding-top: 2px;">
                                                    <asp:Label ID="lblTitle" runat="server" Text="<%$ Resources: UploadExcelTitle %>"></asp:Label>
                                                </div>
                                                <div class="GoRight">
                                                    <asp:ImageButton ID="cancelUploadExcel" runat="server" ImageUrl="~/Images/cross.png" AlternateText="Close" CssClass="GoRight" />
                                                </div>
                                                <div class="NewLine" style="width: 350px; height: auto;">
                                                    <asp:Panel ID="pnlUpload" runat="server" UpdateMode="Always" EnableViewState="true">
                                                        <asp:Panel ID="pnlUploadExcel" runat="server" CssClass="bootstrap-iso">
                                                            <div style="margin-left: 10px; margin-top: 40px;">
                                                                <asp:FileUpload runat="server" ID="fileUploadxls"></asp:FileUpload>
                                                            </div>
                                                            <div class="NewLine" style="margin-left: 10px; margin-bottom: 10px; margin-top: 10px;">
                                                                <div class="NewLine">
                                                                    <asp:LinkButton ID="lbDownloadSampleXls" runat="server" Font-Size="Small" Font-Underline="true" OnClick="lbDownloadSampleXls_Click">Download Sample</asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <asp:Panel ID="Panel2" runat="server" CssClass="NewLine bootstrap-iso">
                                                                <div style="width: 340px; padding-bottom: 40px;">
                                                                    <asp:Button ID="btnUploadCancel" runat="server" Text="<%$ Resources: UploadCancelButton %>" Style="font: -webkit-control; margin-left: 5px; margin-right: 10px; height: 35px;"
                                                                        CssClass="GoRight btn btn-secondary" OnClick="btnUploadCancel_Click" />
                                                                    <asp:Button ID="btnUploadExcel" runat="server" Text="<%$ Resources: UploadExcelButton %>" CssClass="GoRight btn btn-success" Style="font: -webkit-control; margin-left: 5px; height: 35px;"
                                                                        OnClick="btnUploadExcel_Click" />
                                                                </div>
                                                            </asp:Panel>
                                                        </asp:Panel>
                                                    </asp:Panel>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-4 col-md-4">
                                            <asp:TextBox ID="txtFilterGrid" runat="server" autocomplete="off" CssClass="form-control form-control-sm" TextMode="Search" placeholder="Search" onkeyup="SearchCompLimitsGrid()" onsearch="SearchCompLimitsGrid()"></asp:TextBox>
                                        </div>
                                        <div class="col-8 col-md-8 form-group" style="text-align: right;">
                                            <asp:Button ID="btnUploadFile" runat="server" Text="<%$ Resources: UploadExcelFileButton %>" CssClass="btn btn-sm btn-warning" />
                                            <asp:Button ID="btnCompLimitCancel" runat="server" AlternateText="<%$ Resources: CompLimitCancelButton %>" CssClass="btn btn-sm btn-secondary"
                                                Text="<%$ Resources: CompLimitCancelButton %>" OnClick="btnCompLimitCancel_Click" />
                                            <asp:Button ID="btnCompLimitSave" runat="server" AlternateText="<%$ Resources: CompLimitSaveButton %>" CssClass="btn btn-info btn-sm"
                                                Text="<%$ Resources: CompLimitSaveButton %>" OnClick="btnCompLimitSave_Click" />
                                        </div>
                                    </div>
                                    <div>
                                        <asp:UpdatePanel ID="upnlcompLimitsGrid" runat="server">
                                            <ContentTemplate>
                                                <div class="row form-group">

                                                    <div class="col-12 col-md-12" style="height: 250px; overflow: scroll">
                                                        <asp:GridView ID="gvCompLimits" runat="server" AllowSorting="true" AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap" OnRowCommand="gvCompLimits_RowCommand"
                                                            DataKeyNames="BucketViewID" SelectedIndex="-1" AllowPaging="false" GridLines="none">
                                                            <HeaderStyle />
                                                            <Columns>
                                                                <asp:BoundField DataField="BucketViewName" HeaderText="<%$ Resources: GridBucketColumn %>" HeaderStyle-Width="10%" ItemStyle-Width="10%" />
                                                                <asp:TemplateField HeaderText="<%$ Resources: CompOutletsTitle %>" Visible="true" HeaderStyle-Width="0%" ItemStyle-Width="0%" HeaderStyle-BorderWidth="0" ItemStyle-BorderWidth="0">
                                                                    <HeaderTemplate>
                                                                        <asp:LinkButton runat="server" ID="lnkSortBucketAsc" class="btn h-auto w-auto" CommandName="Sorting" CommandArgument="Desc" Style="background-color: transparent;">
                                                                        <i class="fa  fa-chevron-circle-up text-success"></i>
                                                                        </asp:LinkButton>
                                                                        <asp:LinkButton runat="server" ID="lnkSortBucketDesc" class="btn h-auto w-auto" Visible="false" CommandName="Sorting" CommandArgument="Asc" Style="background-color: transparent;">
                                                                        <i class="fa fa-che fa-chevron-circle-down text-success"></i>
                                                                        </asp:LinkButton>
                                                                    </HeaderTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="LimitsPerTransaction" HeaderText="<%$ Resources: MaxLimitPerTransLabel %>" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                                                                <asp:BoundField DataField="LimitsPerUser" HeaderText="<%$ Resources: MaxLimitPerUserLabel %>" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                                                                <asp:BoundField DataField="LimitsPerGuest" HeaderText="<%$ Resources: MaxLimitPerGuestLabel %>" HeaderStyle-Width="8%" ItemStyle-Width="8%" />
                                                                <asp:BoundField DataField="MaxNegativeLimits" HeaderText="<%$ Resources: MaxNegativeLimitLabel %>" HeaderStyle-Width="9%" ItemStyle-Width="9%" />
                                                                <asp:CheckBoxField DataField="OverrideLimitsPerTransaction" HeaderText="<%$ Resources: TransactionOverrideCheck %>" HeaderStyle-Width="9%" ItemStyle-Width="9%" />
                                                                <asp:CheckBoxField DataField="OverrideLimitsPerUser" HeaderText="<%$ Resources: UserOverrideCheck %>" HeaderStyle-Width="9%" ItemStyle-Width="9%" />
                                                                <asp:CheckBoxField DataField="OverrideLimitsPerGuest" HeaderText="<%$ Resources: GuestOverrideCheck %>" HeaderStyle-Width="9%" ItemStyle-Width="9%" />
                                                                <asp:CheckBoxField DataField="OverrideMaxNegativeLimits" HeaderText="<%$ Resources: NegativeOverrideCheck %>" HeaderStyle-Width="9%" ItemStyle-Width="9%" />
                                                                <asp:TemplateField HeaderText="<%$ Resources: CompOutletsTitle %>" HeaderStyle-Width="20%" ItemStyle-Width="20%">
                                                                    <ItemTemplate>
                                                                        <div style="width: 250px; overflow: hidden; text-overflow: ellipsis; white-space: nowrap;">
                                                                            <asp:Label ID="lblEllipsis" runat="server" Text='<%#Eval("DisplayAuthorizedOutlets") %>' ToolTip='<%#Eval("DisplayAuthorizedOutlets") %>'></asp:Label>
                                                                        </div>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                            <EmptyDataTemplate>
                                                                <label style="color: Red; font-weight: bold; vertical-align: top;">No records found !</label>
                                                            </EmptyDataTemplate>
                                                            <EmptyDataRowStyle />
                                                            <AlternatingRowStyle />
                                                            <RowStyle />
                                                            <SelectedRowStyle />
                                                        </asp:GridView>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </asp:Panel>

            </div>
        </div>
        <div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <ig:WebDialogWindow ID="WebDlogCopyMsgPop" runat="server" Top="200px" Height="180px" Modal="true" Width="384px"
                        WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                        <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                            BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                            HeaderCornerRightCssClass="cancel_title" />
                        <ContentPane CssClass="dialog_content">
                            <Template>
                                <div class="popup-content">
                                    <div class="popup-img">
                                        <img src="images/icon_exclamation.png" />
                                    </div>
                                    <div class="popup-text" id="dvpopupmsg1">
                                    </div>
                                    <div>
                                        <span style="margin-left: 78Px"><%=Localize("COPY_ERROR") %></span>
                                    </div>
                                    <div class="popup-button" style="margin-top: 20px; margin-bottom: 5px; margin-left: 142Px;">
                                        <asp:Button ID="btnCopyMsgPop" runat="server" Text="ok" CssClass="btn btn-secondary" Style="font: -webkit-control; margin-left: 5px; margin-right: 10px; height: 35px;" OnClick="btnCopyMsgPop_Click" />
                                    </div>
                                </div>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="<%$ Resources: COPY_BUCKET_HOST %>" CaptionTextCssClass="cancel_caption">
                            <CloseBox Visible="false"></CloseBox>
                        </Header>
                    </ig:WebDialogWindow>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </div>
    <asp:HiddenField ID="msg1" runat="server" />
    <asp:HiddenField ID="title1" runat="server" />
    <asp:HiddenField ID="hdnDefaultSiteId" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidNextTabName" runat="server" />
    <asp:HiddenField ID="hidTierID" runat="server" />
    <asp:HiddenField ID="hidBucketID" runat="server" />
    <asp:HiddenField ID="hidAwardBucketID" runat="server" />
    <asp:HiddenField ID="hidValueChanged" Value="0" runat="server" />
    <asp:HiddenField ID="hidCompLimitsPristine" Value="true" runat="server" />
    <asp:HiddenField ID="hdTargetBuckets" runat="server" />
    <ig:WebDialogWindow ID="wdwConfirm" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
        WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
        <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
            BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
            HeaderCornerRightCssClass="cancel_title" />
        <ContentPane CssClass="dialog_content">
            <Template>
                <div>
                    <asp:Label ID="Label1" runat="server" Text="Navigating away without saving your changes will cause your changes to be lost" CssClass="message"></asp:Label>
                </div>
                <div class="dialog_buttons">
                    <asp:Button ID="btnOK1" runat="server" Text="OK" CssClass="dialog_button" OnClick="btnOK1_Click" />
                    <asp:Button ID="btnCancel1" runat="server" Text="Cancel" CssClass="dialog_button" OnClick="btnCancel1_Click" />
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Player Transaction Limits" CaptionTextCssClass="cancel_caption">
            <CloseBox Visible="false"></CloseBox>
        </Header>
    </ig:WebDialogWindow>
     <script type="text/javascript">
         $(document).ready(function () {
             $("#ctl00_ContentPlaceHolder1_cblTargetBucketView").change(function () {
                 console.log($(this).val());
                 $('#ctl00_ContentPlaceHolder1_hdTargetBuckets').val($(this).val())
             });
         });
         var prm = Sys.WebForms.PageRequestManager.getInstance();

         prm.add_endRequest(function () {
             $("#ctl00_ContentPlaceHolder1_cblTargetBucketView").change(function () {
                 console.log($(this).val());
                 $('#ctl00_ContentPlaceHolder1_hdTargetBuckets').val($(this).val())
             });
         });
        
         function setCompLimitsPristine() {
             document.getElementById('<%=hidCompLimitsPristine.ClientID %>').value = 'false';
      }
     </script>

        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
