<%@ Page Language="C#" Title="Group Management" Async="true" UICulture="auto" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" Culture="auto" CodeBehind="GroupManagement.aspx.cs" Inherits="ATI.Loyalty.WebApp.GroupManagement" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />

    <script type="text/javascript">

        function setPristine() {
            document.getElementById('<% =hidBucketPristine.ClientID %>').value = 'false';
        }

        function setTierPristine() {
            document.getElementById('<% =hidTierPristine.ClientID %>').value = 'false';
        }

        function setLimitsPristine() {
            document.getElementById('<% =hidLimitsPristine.ClientID %>').value = 'false';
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

        function isValidDecimal(event) {
            var pastedData = event.clipboardData.getData('text');
            if (pastedData.match(/^[1-9]\d*(\.\d+)?$/)) {
                return true;
            }
            return false;
        }

        function isDecimalKey(evt) {
            var e = event || evt;
            // Depends on browser supporte e.which or e.keyCode;
            var charCode = e.which || e.keyCode;
            if (charCode == 46) {
                // Allow only 1 decimal point ('.')...
                if ((evt.value) && (evt.value.indexOf('.') >= 0))
                    return false;
                else
                    return true;

            }
            else if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function minmax(value, min, max) {
            if (parseInt(value) < min || isNaN(parseInt(value)))
                return "";
            else if (parseInt(value) > max)
                return max;
            else return value;
        }

        function BucketTypeRadioClicked() {
            if (document.getElementById('<%= rblEBucketType.ClientID %>') != null)
                var radios = document.getElementById('<%= rblEBucketType.ClientID %>').getElementsByTagName('input');
            if (radios != null) {
                for (i = 0; i < radios.length; i++) {
                    if (radios[i].checked) {
                        if (radios[i].value == "1") {
                            document.getElementById('<%=ddlEBucketCurrency.ClientID%>').disabled = true;
                            document.getElementById('<%=ddlEBucketCurrency.ClientID%>').value = "0";
                        }
                        else {
                            document.getElementById('<%=ddlEBucketCurrency.ClientID%>').disabled = false;
                        }
                    }
                }
            }
        }

        function SelectItemInTheList() {
            var l = document.getElementById('<%= lstBucket.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            if (tb.value == "") {
                ClearSelection(l);
            }
            else {
                for (var i = 0; i < l.options.length; i++) {
                    if (l.options[i].text.toLowerCase().match(tb.value.toLowerCase())) {
                        l.options[i].selected = true;
                        return false;
                    }
                    else {
                        ClearSelection(l);
                    }
                }
            }
        }

        function ClearSelection(lb) {
            lb.selectedIndex = -1;
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstBucket.ClientID %>');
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

        function OnSearch(input) {
            if (input.value == "") {
                alert("You either clicked the X or you searched for nothing.");
            }
            else {
                alert("You searched for " + input.value);
            }
        }

        function checkTextAreaMaxLength(textBox, e, length) {
            if (textBox != null) {
                var mLen = textBox["MaxLength"];
                if (null == mLen)
                    mLen = length;
                var maxLength = parseInt(mLen);
                if (textBox.value.length > maxLength - 1) {
                    if (window.event)//IE
                        e.preventDefault();
                }
            }
        }
    </script>
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Group Management</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="pnlUpdteGroupMgmtLst" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlGroupMgmt" runat="server">
                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row form-group">
                                                    <div class="col-10 col-md-10">
                                                        <ul class="nav nav-pills ml-auto p-2">
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnGroups" runat="server" OnClick="groupsTab_OnClick" CssClass="nav-link active" Text="Groups" ToolTip="Groups" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnMasterOptions" runat="server" OnClick="masterOptionTab_OnClick" CssClass="nav-link" Text="Master Options" ToolTip="Master Options" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnStatistics" runat="server" OnClick="statisticsTab_OnClick" CssClass="nav-link" Text="Statistics" ToolTip="Statistics" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="btnProfitability" runat="server" OnClick="profitabilityTab_OnClick" CssClass="nav-link" Text="Profitability" ToolTip="Profitability" />
                                                            </li>
                                                        </ul>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="card-body">
                                                <asp:Panel ID="pnlGroupSearch" Width="100%" runat="server">
                                                    <div class="row align-items-center p-1">
                                                        <div class="col-2">
                                                            <%--<asp:Label runat="server" Text="Group Name" Visible="true" />--%>
                                                            <asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control form-control-sm" placeholder="Group Name" ToolTip="Group Name" TextMode="Search" autocomplete="off"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2 col-sm-2 text-left">
                                                            <%--<asp:Label runat="server" Text="Group Type" Visible="true" />--%>
                                                            <asp:ListBox ID="lstGroupTypeSearch" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" ToolTip="Group Type" />
                                                        </div>
                                                        <div class="col-2">
                                                            <%--<asp:Label runat="server" Text="Point of Contact" Visible="true" />--%>
                                                            <asp:TextBox ID="txtPointOfContact" runat="server" CssClass="form-control form-control-sm" placeholder="Point of Contact" TextMode="Search" autocomplete="off" ToolTip="Point of Contact"></asp:TextBox>
                                                        </div>

                                                        <div class="col-2">
                                                            <div class="input-group date datepicker" id="startDate">
                                                                <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" AutoPostBack="true" placeholder="Start Date" OnTextChanged="txtStartDate_OnTextChanged" ToolTip="Start Date"></asp:TextBox>
                                                                <span class="input-group-addon cal">
                                                                    <em class="fa fa-calendar p-2"></em>
                                                                </span>
                                                            </div>
                                                        </div>
                                                        <div class="col-2">
                                                            <div class="input-group date datepicker" id="endDate">
                                                                <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtEndDate" AutoPostBack="false" placeholder="End Date" ToolTip="End Date"></asp:TextBox>
                                                                <span class="input-group-addon cal">
                                                                    <em class="fa fa-calendar p-2"></em>
                                                                </span>
                                                            </div>
                                                        </div>
                                                        <div class="col-1">
                                                            <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="Active" AutoPostBack="true"
                                                                OnCheckedChanged="chkStatusChanged" />
                                                        </div>
                                                        <div class="col-2">
                                                            <asp:Button ID="btnSearchResult" Text="Search" runat="server" OnClientClick="ShowProgress();" CssClass="btn btn-sm btn-info" Font-Size="Small" OnClick="btnSearchResult_Click" />
                                                        </div>
                                                    </div>
                                                    <div class="col-2 col-md-2 txtAlignRT" style="margin-top: 10PX; position: relative">
                                                        <asp:LinkButton ID="btnAddGroup" OnClick="btnAddGroup_Click" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Group">
                                                        <i class="fa fa-plus"></i>     
                                                        </asp:LinkButton>
                                                        <asp:LinkButton ID="btnDeleteGroup" OnClick="btnDeleteGroup_Click" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="Delete Group">
                                                    <i class="fas fa-trash"></i>
                                                        </asp:LinkButton>
                                                    </div>

                                                    <ig:WebDataGrid ID="wdgList" runat="server" Style="width: 99.8%;" Height="610px"
                                                        AutoGenerateColumns="False" EnableAjax="false" DataSourceID="odsRule" DataKeyFields="RuleID">
                                                        <columns>
                                                            <ig:BoundDataField DataFieldName="GroupName" Key="GroupName" Width="10%">
                                                                <header text="GroupName" />
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="GroupType" Key="GroupType" Width="250px">
                                                                <header text="GroupType" />
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="PointOfContact" Key="PointOfContact" Width="80px">
                                                                <header text="PointOfContact" />
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" Width="100px">
                                                                <header text="StartDate" />
                                                            </ig:BoundDataField>
                                                            <ig:BoundCheckBoxField DataFieldName="EndDate" Key="EndDate" Width="60px">
                                                                <header text="EndDate" />
                                                            </ig:BoundCheckBoxField>
                                                            <ig:BoundDataField DataFieldName="RuleString" Key="RuleString" Width="250px" Hidden="true">
                                                            </ig:BoundDataField>
                                                            <ig:TemplateDataField Key="TemplateField_0" Width="60">
                                                                <itemtemplate>
                                                                    <asp:ImageButton ID="btnRewardsRuleEdit" runat="server" ImageUrl="<%# EditIcon() %>"
                                                                        Text="" Visible="true" OnClick="btnRewardsRuleEdit_Click" />
                                                                    <asp:ImageButton ID="btnRewardsRuleCopy" runat="server" ImageUrl="~/Images/icon-copy.png"
                                                                        OnClick="btnRewardsRuleCopy_Click" ToolTip="Copy" />
                                                                    <asp:ImageButton ID="btnRewardsRuleDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png"
                                                                        Text="" Visible='<%# Eval("AllowDelete") %>' OnClick="btnRewardsRuleDelete_Click" />
                                                                </itemtemplate>
                                                                <header text="Command" />
                                                            </ig:TemplateDataField>
                                                        </columns>
                                                        <behaviors>
                                                            <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                            </ig:Selection>
                                                        </behaviors>
                                                    </ig:WebDataGrid>

                                                </asp:Panel>
                                            </div>

                                            <%--<div class="card-body">
                                                <asp:Panel runat="server" ID="pnlExtendedBucketDetails" Visible="false">
                                                    <asp:Panel ID="pnlExtendedBucketTab" runat="server">
                                                        <div>
                                                            <ig:WebDialogWindow ID="wdgConfirmDelete" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                    HeaderCornerRightCssClass="cancel_title" />
                                                                <ContentPane CssClass="dialog_content">
                                                                    <Template>
                                                                        <div>
                                                                            <asp:Label ID="lblEBDeleteMessage" runat="server" Text="" CssClass="message"></asp:Label>
                                                                        </div>
                                                                        <div class="dialog_buttons">
                                                                            <asp:Button ID="btnEBDelete_Cancel" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnEBDeleteCancel_click" />
                                                                            <asp:Button ID="btnEBDelete_Ok" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnEBDeleteOk_click" />
                                                                        </div>
                                                                    </Template>
                                                                </ContentPane>
                                                                <Header CaptionText="Delete Bucket" CaptionTextCssClass="cancel_caption">
                                                                    <CloseBox Visible="false"></CloseBox>
                                                                </Header>
                                                            </ig:WebDialogWindow>
                                                        </div>

                                                        <div>
                                                            <ig:WebDialogWindow ID="wdgConfirmBucketCancel" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                    HeaderCornerRightCssClass="cancel_title" />
                                                                <ContentPane CssClass="dialog_content">
                                                                    <Template>
                                                                        <div>
                                                                            <asp:Label ID="Label6" runat="server" Text="Do you want to continue without saving your changes?" CssClass="message"></asp:Label>
                                                                        </div>
                                                                        <div class="dialog_buttons">
                                                                            <asp:Button ID="btnEBucketCancel_No" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnEBucketCancel_No_Click" />
                                                                            <asp:Button ID="btnEBucketCancel_Yes" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnEBucketCancel_Yes_Click" />
                                                                        </div>
                                                                    </Template>
                                                                </ContentPane>
                                                                <Header CaptionText="Bucket Definition" CaptionTextCssClass="cancel_caption">
                                                                    <CloseBox Visible="false"></CloseBox>
                                                                </Header>
                                                            </ig:WebDialogWindow>
                                                        </div>

                                                        <div>
                                                            <ig:WebDialogWindow ID="WebConfirmConsolidatedSttngChange" runat="server" Top="200px" Height="160px" Modal="true" Width="500px"
                                                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                    HeaderCornerRightCssClass="cancel_title" />
                                                                <ContentPane CssClass="dialog_content">
                                                                    <Template>
                                                                        <div>
                                                                            <asp:Label ID="Label1" runat="server" Text="This change will be reflected in all the other buckets of the bucket view.Do you want to continue?" CssClass="message"></asp:Label>
                                                                        </div>
                                                                        <div class="dialog_buttons">
                                                                            <asp:Button ID="btnCancel_No" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_No_Click" />
                                                                            <asp:Button ID="btnCancel_Yes" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnCancel_Yes_Click" />
                                                                        </div>
                                                                    </Template>
                                                                </ContentPane>
                                                                <Header CaptionText="Bucket Definition" CaptionTextCssClass="cancel_caption">
                                                                    <CloseBox Visible="false"></CloseBox>
                                                                </Header>
                                                            </ig:WebDialogWindow>
                                                        </div>

                                                        <asp:Panel ID="pnlEBucketDefinition" CssClass="form-group" runat="server">
                                                            <div class="card-body">
                                                                <div class="row">
                                                                    <div class="col col-md">
                                                                        <div class="row">
                                                                            <asp:Label ID="lblBcktName" runat="server" CssClass="GoLeft">Bucket Name<span style="color: red;"> *</span></asp:Label>
                                                                        </div>
                                                                        <div class="row">
                                                                            <asp:TextBox ID="txtEBucketName" runat="server" onkeyup="return setTooltip(event)" MaxLength="60" CssClass="form-control form-control-sm" TabIndex="1" onchange="javascript:setPristine()"></asp:TextBox>
                                                                        </div>
                                                                        <div class="row">
                                                                            <asp:Label ID="lblBcktDesc" runat="server">Bucket Description</asp:Label>
                                                                        </div>
                                                                        <div class="row">
                                                                            <asp:TextBox ID="txtEBucketDesc" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Rows="1" MaxLength="1024" Height="82px" onkeypress="checkTextAreaMaxLength(this,event,'1024');" TabIndex="3" onchange="javascript:setPristine()"></asp:TextBox>
                                                                        </div>
                                                                    </div>

                                                                    <div class="col col-md">
                                                                        <asp:Panel ID="pnlMiddle" runat="server" class="pnlMiddle">
                                                                            <div class="row ">
                                                                                <div class="col col-md">
                                                                                    <asp:RadioButtonList runat="server" ID="rblEBucketType" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblEBucketType_SelectedIndexChanged" TabIndex="2" onchange="javascript:setPristine()">
                                                                                        <asp:ListItem Value="1" Selected="True"><span class="rblNumeric">Numeric</span></asp:ListItem>
                                                                                        <asp:ListItem Value="2"><spans class="rbSpace" >Money Value</spans></asp:ListItem>
                                                                                    </asp:RadioButtonList>
                                                                                </div>
                                                                            </div>
                                                                            <div class="row">
                                                                                <div class="col col-md">
                                                                                    <asp:Label ID="lblPrcsion" runat="server">Precision</asp:Label>
                                                                                </div>
                                                                                <div class="col col-md">
                                                                                    <asp:Label ID="lblCrrncy" runat="server">Currency</asp:Label>
                                                                                </div>
                                                                            </div>
                                                                            <div class="row">
                                                                                <div class="col col-md">
                                                                                    <asp:TextBox ID="txtEBucketPrecision" CssClass="form-control form-control-sm" runat="server" TextMode="Number" onkeyup="this.value = minmax(this.value, 0, 4)" step="1" min="0" max="4" TabIndex="5" onchange="javascript:setPristine()"></asp:TextBox>
                                                                                </div>
                                                                                <div class="col col-md">
                                                                                    <asp:DropDownList ID="ddlEBucketCurrency" CssClass="form-control form-control-sm searchable" runat="server" Enabled="false" TabIndex="4" onchange="javascript:setPristine()"></asp:DropDownList>
                                                                                </div>
                                                                            </div>

                                                                            <div class="row">
                                                                                <div class="col col-md">
                                                                                    <asp:Panel ID="pnlRdoBtn" runat="server" TabIndex="6" BorderColor="Gray" CssClass="rbl">
                                                                                        <asp:Label runat="server" Text="Balance Usage" />
                                                                                        <asp:RadioButtonList runat="server" ID="rblCnsumptnLgc" RepeatDirection="Horizontal" TabIndex="2">
                                                                                            <asp:ListItem Value="0" Selected="True"><span class="rblNumeric" title="Current Property First">CPF</span></asp:ListItem>
                                                                                            <asp:ListItem Value="1"><span  class="rbSpace" title="First In First Out">FIFO</span></asp:ListItem>
                                                                                        </asp:RadioButtonList>
                                                                                    </asp:Panel>
                                                                                </div>
                                                                            </div>
                                                                        </asp:Panel>
                                                                    </div>

                                                                    <div>
                                                                        <div class="txtAlignRT">
                                                                            <asp:Label ID="lblEBStatus" runat="server" Text="Not Started" Font-Bold="true"></asp:Label>
                                                                        </div>
                                                                        <div class="row">
                                                                            <div id="dvBcktSttng" runat="server">
                                                                                <fieldset class="fieldset">
                                                                                    <legend class="legend">
                                                                                        <asp:Label ID="lblbktSetting" CssClass="lblbktSetting" runat="server" Text="Bucket Setting" /></legend>
                                                                                    <div class="dvlegend">
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkCompItm" runat="server" Checked="false" OnCheckedChanged="chkCompItm_CheckedChanged" AutoPostBack="true" /><span class="rbSpace">Allow Comp Items</span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkAllwNgtve" runat="server" Checked="false" /><span class="rbSpace">Allow Negative</span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkCnsolidated" runat="server" Checked="false" OnCheckedChanged="chkCnsolidated_CheckedChanged" AutoPostBack="true"/><span class="rbSpace">Consolidated Bucket</span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkPointInTime" runat="server" Checked="false" OnCheckedChanged="chkPointInTime_CheckedChanged" AutoPostBack="true" /><span class="rbSpace"><%= Localize("DiscretionaryComp") %></span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkExclusiveBckt" runat="server" Checked="false" /><span class="rbSpace">Exclusive Bucket</span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkFnctnlAthrztn" runat="server" Checked="false" /><span class="rbSpace">Functional Authorization</span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkRdmableAtEGM" runat="server" Checked="false" OnCheckedChanged="chkRdmableAtEGM_CheckedChanged" AutoPostBack="true" /><span class="rbSpace">Redeemable at EGM</span>
                                                                                        </div>
                                                                                        <div>
                                                                                            <asp:CheckBox ID="chkVsblToPlyrs" runat="server" Checked="false" /><span class="rbSpace">Visible To Players</span>
                                                                                        </div>
                                                                                    </div>
                                                                                </fieldset>
                                                                            </div>
                                                                        </div>

                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div id="basicScheduletime">
                                                                <div class="row">
                                                                    <div class="col col-md">
                                                                        <div class="row">
                                                                            <div class="col">
                                                                                <asp:Panel ID="pnlEarningTimePeriod" runat="server" CssClass="pnlEarningTimePeriod">
                                                                                    <asp:Label ID="lblEarningTmP" CssClass="lblEarningTimePeriod" runat="server" Text="Earning Time Period" />
                                                                                    <asp:RadioButtonList runat="server" ID="rbEarningPeriod" AutoPostBack="true" OnSelectedIndexChanged="rbEarningPeriod_SelectedIndexChanged" RepeatDirection="Horizontal" TabIndex="10" onchange="javascript:setPristine()">
                                                                                        <asp:ListItem Value="1" Selected="True"><span class="rblNumeric">Limited Period</span></asp:ListItem>
                                                                                        <asp:ListItem Value="0"><span class="rbSpace">Ongoing</span></asp:ListItem>
                                                                                    </asp:RadioButtonList>

                                                                                    <asp:Panel ID="pnlErngOnLmtdTimePrd" runat="server">
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <span>Start Date</span>
                                                                                            </div>
                                                                                            <div class="col col-md">
                                                                                                <span>Start Time</span>
                                                                                            </div>
                                                                                        </div>
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtEarningStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" onblur="javascript:StartDateChanged(this.value); " />
                                                                                                        <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtEarningStartTime" CssClass="form-control form-control-sm datetimepicker-input" runat="server" data-target="#startTime"></asp:TextBox>
                                                                                                        <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </asp:Panel>

                                                                                    <asp:Panel ID="pnlErngOnGngTimePrd" runat="server">
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <span>End Date</span>
                                                                                            </div>
                                                                                            <div class="col col-md">
                                                                                                <span>End Time</span>
                                                                                            </div>
                                                                                        </div>
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date datePicker" id="EndDate" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtEarningEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#EndDate" onblur="javascript:EndDateChanged(this.value);" />
                                                                                                        <div class="input-group-append" data-target="#EndDate" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtEarningEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime"></asp:TextBox>
                                                                                                        <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </asp:Panel>
                                                                                </asp:Panel>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                    <div class="col col-md">
                                                                        <div class="row">
                                                                            <div class="col">
                                                                                <asp:Panel ID="pnlRedemptionTimePeriod" runat="server" CssClass="pnlRedemptionTimePeriod">
                                                                                    <asp:Label runat="server" Text="Redemption Time Period" CssClass="lblRedemptionTimePeriod" />
                                                                                    <asp:RadioButtonList runat="server" ID="rbRedemptionPeriod" AutoPostBack="true" OnSelectedIndexChanged="rbRedemptionPeriod_SelectedIndexChanged" RepeatDirection="Horizontal" TabIndex="11" onchange="javascript:setPristine()">
                                                                                        <asp:ListItem Value="1" Selected="True"><span class="rblNumeric">Limited Period</span></asp:ListItem>
                                                                                        <asp:ListItem Value="0"><span class="rbspace">Ongoing</span></asp:ListItem>
                                                                                    </asp:RadioButtonList>

                                                                                    <asp:Panel ID="pnlRdmptnOnLmtdTimePrd" runat="server">
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <span>Start Date</span>
                                                                                            </div>
                                                                                            <div class="col col-md">
                                                                                                <span>Start Time</span>
                                                                                            </div>
                                                                                        </div>
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date datePicker" id="redmtionStartDate" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtRedemptionStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#redmtionStartDate" onblur="javascript:RedstartDateChanged(this.value);javascript:RedSetStartTime(this.value)" />
                                                                                                        <div class="input-group-append" data-target="#redmtionStartDate" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>
                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date timePicker" id="redmtionstartTime" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtRedemptionStartTime" CssClass="form-control form-control-sm datetimepicker-input" runat="server" data-target="#redmtionstartTime"></asp:TextBox>
                                                                                                        <div class="input-group-append" data-target="#redmtionstartTime" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </asp:Panel>

                                                                                    <asp:Panel ID="pnlRdmptnOnGngTimePrd" runat="server">
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <span>End Date </span>
                                                                                            </div>
                                                                                            <div class="col col-md">
                                                                                                <span>End Time</span>
                                                                                            </div>
                                                                                        </div>
                                                                                        <div class="row">
                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date datePicker" id="redmtionendDate" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtRedemptionEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#redmtionendDate" onblur="javascript:RedendDateChanged(this.value);" />
                                                                                                        <div class="input-group-append" data-target="#redmtionendDate" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>

                                                                                            <div class="col col-md">
                                                                                                <div class="form-group">
                                                                                                    <div class="input-group date timePicker" id="redmtionendTime" data-target-input="nearest">
                                                                                                        <asp:TextBox ID="txtRedemptionEndTime" CssClass="form-control form-control-sm datetimepicker-input" runat="server" data-target="#redmtionendTime"></asp:TextBox>
                                                                                                        <div class="input-group-append" data-target="#redmtionendTime" data-toggle="datetimepicker">
                                                                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                                                        </div>
                                                                                                    </div>
                                                                                                </div>
                                                                                            </div>
                                                                                        </div>
                                                                                    </asp:Panel>

                                                                                </asp:Panel>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                            </div>                                                                                                                    
                                                            <div class="row" style="margin-top:25px;">
                                                                <div class="col col-md">
                                                                    <div class="row">
                                                                        <div class="col col-sm-6">
                                                                            <asp:Panel ID="pnlConversionPanel" runat="server" CssClass="pnlConversionPanelCss">
                                                                                <asp:Label ID="lblConversionRatio" runat="server" Text="<%$Resources:ConversionRateGroupHeader %>" ToolTip="<%$Resources:ConversionRateGroupTooltip %>" CssClass="lblConversionRatioCss" />                                                                                
                                                                                <div class="row">
                                                                                    <div class="col col-md">
                                                                                        <asp:TextBox ID="txtFactor" CssClass="form-control form-control-sm" runat="server" MaxLength="11" onkeypress="return isDecimalKey(event)" TabIndex="12"  ToolTip="<%$Resources:AmtToolTip %>"></asp:TextBox>
                                                                                        <asp:RangeValidator runat="server" ID="rvFactor" ControlToValidate="txtFactor" MinimumValue="0.00001" MaximumValue="100000" Type="Double"></asp:RangeValidator>
                                                                                        <asp:Label ID="lblRate" ForeColor="Red" CssClass="text-center" runat="server" Text="<%$Resources:ConversionRateRange %>"></asp:Label>
                                                                                    </div>
                                                                                    <div class="col col-md">
                                                                                        <asp:DropDownList ID="dllFactorCurrency" CssClass="form-control form-control-sm searchable" runat="server" Enabled="true" TabIndex="13" ToolTip="<%$Resources:lblCrrncyText %>"></asp:DropDownList>
                                                                                    </div>
                                                                                </div>
                                                                            </asp:Panel>
                                                                            </div>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                        </asp:Panel>

                                                        <div class="row form-group">
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblEBMessage" runat="server" Text=""></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="row form-group">
                                                            <div class="col col-md">
                                                                <asp:Panel ID="pnlEBCommands" runat="server">
                                                                    <div class="row form-group">
                                                                        <div class="col-3 col-md-3"></div>
                                                                        <div class="col-9 col-md-9 text-right">
                                                                            <asp:Button ID="btnCopyEBucket" runat="server" Text="Copy" CssClass="btn btn-sm btn-warning" Height="35px" abIndex="16"
                                                                                OnClick="btnCopyEBucket_Click" />
                                                                            <asp:Button ID="btnSaveEBucket" runat="server" Text="Save & Continue" CssClass="btn btn-info btn-sm" Height="35px" abIndex="15"
                                                                                OnClick="btnSaveEBucket_Click" />
                                                                            <asp:Button ID="btnCancelEBucket" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" Height="35px" abIndex="14"
                                                                                OnClick="btnCancelEBucket_Click" />
                                                                        </div>
                                                                    </div>
                                                                </asp:Panel>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>

                                                    <asp:Panel ID="pnlExtendedBucketLimitsTab" runat="server" Visible="false">
                                                        <div>
                                                            <ig:WebDialogWindow ID="wdgConfirmPropCancel" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                    HeaderCornerRightCssClass="cancel_title" />
                                                                <ContentPane CssClass="dialog_content">
                                                                    <Template>
                                                                        <div>
                                                                            <asp:Label ID="lblEBPropCancelMessage" runat="server" Text="Do you want to continue without saving your changes?" CssClass="message"></asp:Label>
                                                                        </div>
                                                                        <div class="dialog_buttons">
                                                                            <asp:Button ID="btnEBPropCancel_No" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnEBPropCancel_No_Click" />
                                                                            <asp:Button ID="btnEBPropCancel_Yes" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnEBPropCancel_Yes_Click" />
                                                                        </div>
                                                                    </Template>
                                                                </ContentPane>
                                                                <Header CaptionText="Bucket Limits" CaptionTextCssClass="cancel_caption">
                                                                    <CloseBox Visible="false"></CloseBox>
                                                                </Header>
                                                            </ig:WebDialogWindow>
                                                        </div>
                                                        <div class="card-body">
                                                            <asp:Panel ID="pnlError" runat="server" CssClass="uLimits">
                                                                <asp:Label ID="lblUlimit" runat="server" Text="Universal Limits"> </asp:Label>
                                                            </asp:Panel>
                                                            <asp:Panel ID="pnlUpdateLimits" runat="server">

                                                                <asp:Panel ID="pnlEUniversalLimits" runat="server" CssClass="pnlEUniversalLimits">

                                                                    <div class="row form-group">
                                                                        <div class="col col-md">
                                                                            <asp:Label ID="lblMaxBlnce" runat="server">Max Balance<span style="color: red;"> *</span></asp:Label>
                                                                            <asp:TextBox ID="txtEBMaxBalance" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setLimitsPristine()"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col col-md">
                                                                            <asp:Label ID="lblMaxErnPrDy" runat="server">Max Earn Per Day<span style="color: red;"> *</span></asp:Label>
                                                                            <asp:TextBox ID="txtEBMaxEarnPerDay" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setLimitsPristine()"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col col-md">
                                                                            <asp:Label ID="spnLablMxNgtvBlnce" runat="server">Max Negative Balance</asp:Label>
                                                                            <asp:TextBox ID="txtMaxNegativeBalance" CssClass="form-control form-control-sm" runat="server" Enabled="false" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setLimitsPristine()"></asp:TextBox>
                                                                        </div>
                                                                    </div>
                                                                </asp:Panel>

                                                                <asp:Panel ID="pnlEPropertyLimits" runat="server">
                                                                    <asp:Panel ID="pnlEPropertyLimits1" runat="server" CssClass="pnlEPropertyLimits">

                                                                        <div class="row form-group">
                                                                            <div class="col col-md">
                                                                                <asp:CheckBox ID="chkEBProperyLimit" runat="server" Text="" AutoPostBack="true" OnCheckedChanged="chkEBProperyLimit_CheckedChanged" onchange="javascript:setLimitsPristine()" />
                                                                                <span>By Property</span>

                                                                            </div>
                                                                            <div class="col col-md">
                                                                                <asp:Label ID="lblEBProperty" runat="server" Text="Property Name"></asp:Label><asp:Label ID="lblEBPropertyImp" runat="server" Style="color: red;" Text=" *"></asp:Label>
                                                                                <asp:DropDownList ID="ddlEBProperty" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlEBProperty_SelectedIndexChanged" onchange="javascript:setLimitsPristine()"></asp:DropDownList>
                                                                            </div>
                                                                            <div class="col col-md">
                                                                                <asp:Label ID="lblPropertyMaxEarnPerDay" runat="server" Text="Max Earn Per Day"></asp:Label>
                                                                                <asp:Label ID="lblPropertyMaxEarnPerDayImp" runat="server" Style="color: red;" Text=" *"></asp:Label>
                                                                                <asp:TextBox ID="txtPropertyMaxEarnPerDay" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setLimitsPristine()"></asp:TextBox>
                                                                            </div>
                                                                        </div>
                                                                        <div class="row txtAlignRT">
                                                                            <div class="col-9 col-md-9"></div>
                                                                            <div class="col-3 col-md-3">
                                                                                <asp:Button ID="btnAddPropLimit" runat="server" ToolTip="Add to list" Text="Add / Update" CssClass="btn btn-sm btn-info" Style="height: 35px; font: -webkit-control; margin-left: 5px; color: white;" OnClientClick="addPropertyLimit(event); return false;" OnClick="AddPropLimit_Click"></asp:Button>
                                                                            </div>
                                                                        </div>

                                                                    </asp:Panel>

                                                                    <div class="row">
                                                                        <asp:Panel runat="server" ID="pnlPropertyLimitsTitle" CssClass="uLimits">
                                                                            <asp:Label ID="lblPropertyLimits" Font-Bold="true" runat="server" Text="Property Limits"></asp:Label>
                                                                        </asp:Panel>
                                                                    </div>
                                                                    <asp:Panel runat="server" ID="pnlGrdView" CssClass="uLimits">
                                                                        <div class="row dvGrid">
                                                                            <div id="dvGridPropertyLimits" class="table-responsive p-0" style="height: 200Px; overflow-y: scroll">
                                                                                <asp:GridView ID="gvPropertyLimits" runat="server" AllowSorting="true" GridLines="None" AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap"
                                                                                    OnRowCommand="gvPropertyLimits_RowCommand"
                                                                                    DataKeyNames="PropertyId" SelectedIndex="-1" AllowPaging="true" PageSize="6"
                                                                                    OnPageIndexChanging="gvPropertyLimits_PageIndexChanging" OnRowDataBound="gvPropertyLimits_RowDataBound">
                                                                                    <AlternatingRowStyle />
                                                                                    <HeaderStyle />
                                                                                    <Columns>
                                                                                        <asp:BoundField DataField="PropertyName" HeaderText="Property Name" />
                                                                                        <asp:TemplateField Visible="true">
                                                                                            <HeaderTemplate>
                                                                                                <asp:ImageButton ID="imgSortEPropertyAsc" runat="server" ImageUrl="~/Images/up.png" CommandName="Sorting" CommandArgument="Desc" />
                                                                                                <asp:ImageButton ID="imgSortEPropertyDesc" runat="server" Visible="false" ImageUrl="~/Images/down.png" CommandName="Sorting" CommandArgument="Asc" />
                                                                                            </HeaderTemplate>
                                                                                        </asp:TemplateField>
                                                                                        <asp:BoundField DataField="MaxDailyEarning" HeaderText="Max Earn Per Day" />
                                                                                    </Columns>
                                                                                    <EmptyDataRowStyle />
                                                                                    <AlternatingRowStyle />
                                                                                    <RowStyle />
                                                                                    <SelectedRowStyle />
                                                                                    <PagerSettings Mode="Numeric" Position="Bottom" />
                                                                                    <PagerStyle CssClass="pagination-ys" HorizontalAlign="Left" />
                                                                                </asp:GridView>
                                                                            </div>
                                                                        </div>
                                                                    </asp:Panel>
                                                                </asp:Panel>

                                                                <asp:Panel ID="pnllblEBucketLimitsMsg" runat="server">
                                                                    <div class="row form-group">
                                                                        <div class="col col-md text-center">
                                                                            <asp:Label ID="lblEBucketLimitsMsg" runat="server" Text=""></asp:Label>
                                                                        </div>
                                                                    </div>
                                                                </asp:Panel>

                                                                <asp:Panel ID="pnlEBLimitsCommands" runat="server">
                                                                    <div class="row form-group">
                                                                        <div class="col-3 col-md-3"></div>
                                                                        <div class="col-9 col-md-9 text-right">
                                                                            <asp:Button ID="btnEBLimitsSave" runat="server" Text="Save & Continue" CssClass="btn btn btn-info btn-sm"
                                                                                OnClick="btnEBLimitsSave_Click" />
                                                                            <asp:Button ID="btnEBLimitsCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                                                                                OnClick="btnEBLimitsCancel_Click" />
                                                                        </div>
                                                                    </div>
                                                                </asp:Panel>
                                                            </asp:Panel>
                                                        </div>
                                                    </asp:Panel>

                                                    <asp:Panel ID="pnlExtendedBucketTierTab" runat="server" Visible="false">
                                                        <div>
                                                            <ig:WebDialogWindow ID="wdgConfirmTierCancel" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                    HeaderCornerRightCssClass="cancel_title" />
                                                                <ContentPane CssClass="dialog_content">
                                                                    <Template>
                                                                        <div>
                                                                            <asp:Label ID="lblEBTierCancelMessage" runat="server" Text="Do you want to continue without saving your changes?" CssClass="message"></asp:Label>
                                                                        </div>
                                                                        <div class="dialog_buttons">
                                                                            <asp:Button ID="btnEBTierCancel_No" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnEBTierCancel_No_Click" />
                                                                            <asp:Button ID="btnEBTierCancel_Yes" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnEBTierCancel_Yes_Click" />
                                                                        </div>
                                                                    </Template>
                                                                </ContentPane>
                                                                <Header CaptionText="Tier Limits" CaptionTextCssClass="cancel_caption">
                                                                    <CloseBox Visible="false"></CloseBox>
                                                                </Header>
                                                            </ig:WebDialogWindow>
                                                        </div>
                                                        <asp:Panel ID="pnlUpdteTierDfntn" runat="server">
                                                            <asp:Panel ID="pnlEBucketTierDefinition" runat="server">
                                                                <asp:Panel ID="pnlEBucketTierDefinition1" runat="server" CssClass="pnlEBucketTierDefinition1">
                                                                    <div class="row form-group">
                                                                        <div class="col-4">
                                                                            <span id="lblEBucketTier">Tier</span><span style="color: red;"> *</span>
                                                                            <asp:DropDownList ID="ddlEBucketTier" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlEBucketTier_SelectedIndexChanged" onchange="javascript:setTierPristine()"></asp:DropDownList>
                                                                        </div>
                                                                        <div class="col-4 col-md-4">
                                                                            <span id="lblEBTierEarningLimit">Tier Based Earning Limit</span><span style="color: red;"> *</span>
                                                                            <asp:TextBox ID="txtEBTierEarningLimit" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setTierPristine()"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-4 col-md-4">
                                                                            <span id="lblEBTierMaxEarn">Daily Earning Cap</span><span style="color: red;"> *</span>
                                                                            <asp:TextBox ID="txtEBTierMaxEarn" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setTierPristine()"></asp:TextBox>
                                                                        </div>

                                                                    </div>


                                                                    <div class="row ">

                                                                        <div class="col-4 col-md-4">
                                                                            <span id="lblEBTierMaxBal">Max Balance</span><span style="color: red;"> *</span>
                                                                            <asp:TextBox ID="txtEBTierMaxBal" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event, this.value)" onpaste="return isValidNumber(event)" onchange="javascript:setTierPristine()"></asp:TextBox>
                                                                        </div>
                                                                        <div class="col-5 col-md-5"></div>
                                                                        <div class="col-3 col-md-3 txtAlignRT btnAddTierLimit">
                                                                            <asp:Button ID="btnAddTierLimit" runat="server" ToolTip="Add to list" Text="Add / Update" CssClass="btn btn-sm btn-info"
                                                                                OnClientClick="addTierLimit(event); return false;" OnClick="AddTierLimit_Click"></asp:Button>
                                                                        </div>
                                                                    </div>

                                                                </asp:Panel>

                                                                <asp:Panel ID="Panel1" runat="server" CssClass="uLimits">
                                                                    <asp:Label ID="lblTierLimits" Font-Bold="true" runat="server" Text="Tier Limits"></asp:Label>
                                                                </asp:Panel>
                                                                <asp:Panel ID="Panel2" runat="server" CssClass="uLimits">
                                                                    <div id="Grid " class="dvGrid rowform-group">
                                                                        <div class="table-responsive p-0" style="height: 200Px; overflow-y: scroll">
                                                                            <asp:GridView ID="gvEBTierLimits" runat="server" AllowSorting="true" OnSorting="gvEBTierLimits_Sorting" AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap"
                                                                                OnRowCommand="gvEBTierLimits_RowCommand" GridLines="None"
                                                                                DataKeyNames="TierID" SelectedIndex="-1" AllowPaging="true" PageSize="6" OnPageIndexChanging="gvEBTierLimits_PageIndexChanging">
                                                                                <HeaderStyle />
                                                                                <Columns>
                                                                                    <asp:BoundField DataField="TierName" HeaderText="Tier Name" />
                                                                                    <asp:TemplateField Visible="true">
                                                                                        <HeaderTemplate>
                                                                                            <asp:ImageButton ID="imgSortETierAsc" runat="server" ImageUrl="~/Images/up.png" CommandName="Sorting" CommandArgument="Desc" />
                                                                                            <asp:ImageButton ID="imgSortETierDesc" runat="server" Visible="false" ImageUrl="~/Images/down.png" CommandName="Sorting" CommandArgument="Asc" />
                                                                                        </HeaderTemplate>
                                                                                    </asp:TemplateField>
                                                                                    <asp:BoundField DataField="TierBasedEarningLimit" HeaderText="Tier Based Earning Limit" />
                                                                                    <asp:BoundField DataField="MaxBalance" HeaderText="Max Balance" />
                                                                                    <asp:BoundField DataField="DailyEarningCap" HeaderText="Daily Earning Cap" />                                                                                   
                                                                                </Columns>
                                                                                <EmptyDataRowStyle />
                                                                                <AlternatingRowStyle />
                                                                                <RowStyle />
                                                                                <SelectedRowStyle />
                                                                                <PagerSettings Mode="Numeric" Position="Bottom" />
                                                                                <PagerStyle CssClass="pagination-ys" HorizontalAlign="Left"/>
                                                                            </asp:GridView>
                                                                        </div>
                                                                    </div>
                                                                </asp:Panel>
                                                            </asp:Panel>
                                                        </asp:Panel>
                                                        <div class="row form-group">
                                                            <div class="col col-md text-center">
                                                                <asp:Label ID="lblEBucketTierMessage" runat="server" Text=""></asp:Label>
                                                            </div>
                                                        </div>

                                                        <asp:Panel ID="pnlEBTierCommands" runat="server">

                                                            <div class="row form-group">
                                                                <div class="col-3 col-md-3"></div>
                                                                <div class="col-9  col-md-9 text-right">
                                                                    <asp:Button ID="btnEBTierSave" runat="server" Text="Save & Continue" CssClass="btn btn btn-info btn-sm"
                                                                        OnClick="btnEBTierSave_Click" />
                                                                    <asp:Button ID="btnEBTierCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                                                                        OnClick="btnEBTierCancel_Click" />

                                                                </div>
                                                            </div>

                                                        </asp:Panel>
                                                    </asp:Panel>
                                                </asp:Panel>
                                            </div>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function ShowProgress() {
            var spinneroffer = document.getElementById("spinner-offer");
            if (spinneroffer != null) {
                spinneroffer.style.display = "block";
            }

            var spinner = document.getElementById("spinner-unassignedoffer");
            if (spinner != null) {
                spinner.style.display = "block";
            }
        }
    </script>
    <%--<asp:HiddenField ID="hidBucketID" runat="server" />
    <asp:HiddenField ID="hidBucketPristine" runat="server" Value="true" />
    <asp:HiddenField ID="hidTierPristine" runat="server" Value="true" />
    <asp:HiddenField ID="hidLimitsPristine" runat="server" Value="true" />
    <asp:HiddenField ID="hdnCurrentDate" runat="server" Value="" />
    <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />--%>
    <%--<script type="text/javascript">           
        function StartDateChanged(startdate) {
            var dtarray = startdate.split('/');
            var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
            var parsedstartDate = new Date(dt);
            CompareDatesStartNew(startdate, parsedstartDate);
        }
        function CompareDatesStartNew(startdate, parsedstartDate) {

            if (document.getElementById("<%=txtEarningEndDate.ClientID%>").value.length > 0) {
                var dtarray = document.getElementById("<%=txtEarningEndDate.ClientID%>").value.split('/');
                var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
                var endDate = new Date(dt);
                if (parsedstartDate > endDate) {
                    $('#<%= lblEBMessage.ClientID %>').text("End date cannot be less than Start Date");
                    $('#<%= lblEBMessage.ClientID %>').css("color", "red");
                    document.getElementById("<%=txtEarningEndDate.ClientID%>").value = "";
                }
            }
            SetStartTime(startdate);
        }
        function SetStartTime(startdate) {
          
            if (startdate != undefined) {
                var dtarray = startdate.split('/');               
                var year = dtarray[2],
                    month = dtarray[0],
                    day = dtarray[1];
              
                var todayDate = new Date();
                todayDate.setHours(0, 0, 0, 0);
                var inputDate = new Date(year, month - 1, day);

                if (todayDate.toString() == inputDate.toString()) {
                    var d = new Date();
                    var hours = d.getHours();
                    var minutes = d.getMinutes();
                    var ampm = hours >= 12 ? 'PM' : 'AM';
                    hours = hours % 12;
                    hours = hours ? hours : 12; // the hour '0' should be '12'
                    var currentTime = hours + ':' + minutes + ' ' + ampm;                  
                    document.getElementById("<%=txtEarningStartTime.ClientID%>").defaultValue = currentTime;
                }
                else {
                    document.getElementById("<%=txtEarningStartTime.ClientID%>").defaultValue = "12:00 AM";
                }
            }
            document.getElementById("<%=txtEarningStartTime.ClientID%>").defaultValue = "12:00 AM";
        }

        function EndDateChanged(endDate) {
            var dtarray = endDate.split('/');
            var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
            var parsedEndDate = new Date(dt);
            CompareDatesEnd(parsedEndDate);
        }
        function CompareDatesEnd(parsedEndDate) {

            if (document.getElementById("<%=txtEarningStartDate.ClientID%>").value.length > 0) {
                var dtarray = document.getElementById("<%=txtEarningStartDate.ClientID%>").value.split('/');
                var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
                var statrtDate = new Date(dt);
                if (statrtDate > parsedEndDate) {
                    $('#<%= lblEBMessage.ClientID %>').text("End date cannot be less than Start Date");
                    $('#<%= lblEBMessage.ClientID %>').css("color", "red");
                    document.getElementById("<%=txtEarningEndDate.ClientID%>").value = "";
                }
            }

            document.getElementById("<%=txtEarningEndTime.ClientID%>").defaultValue = "11:59 PM";
        }

        function RedstartDateChanged(redStartdate) {
            var dtarray = redStartdate.split('/');
            var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
            var redParsedDate = new Date(dt);
            RedCompareDatesStartNew(redStartdate, redParsedDate);
        }
        function RedCompareDatesStartNew(redStartdate, redParsedDate) {
            if (document.getElementById("<%=txtRedemptionEndDate.ClientID%>").value.length > 0) {
                var dtarray = document.getElementById("<%=txtRedemptionEndDate.ClientID%>").value.split('/');
                var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
                var endDate = new Date(dt);
                if (redParsedDate > endDate) {
                    $('#<%= lblEBMessage.ClientID %>').text("");
                    $('#<%= lblEBMessage.ClientID %>').text("End date cannot be greater than Start Date");
                    $('#<%= lblEBMessage.ClientID %>').css("color", "red");
                    document.getElementById("<%=txtRedemptionEndDate.ClientID%>").value = "";
                }
            }
            RedSetStartTime(redStartdate);
        }
        function RedSetStartTime(redStartdate) {
            if (redStartdate != undefined) {
                var dtarray = redStartdate.split('/');
                var year = dtarray[2],
                    month = dtarray[0],
                    day = dtarray[1];
                var todayDate = new Date();
                todayDate.setHours(0, 0, 0, 0);
                var inputDate = new Date(year, month - 1, day);
                if (todayDate.toString() == inputDate.toString()) {
                    var d = new Date();
                    var hours = d.getHours();
                    var minutes = d.getMinutes();
                    var ampm = hours >= 12 ? 'PM' : 'AM';
                    hours = hours % 12;
                    hours = hours ? hours : 12; // the hour '0' should be '12'
                    var currentTime = hours + ':' + minutes + ' ' + ampm;
                    document.getElementById("<%=txtRedemptionStartTime.ClientID%>").defaultValue = currentTime;
                }
                else {
                    document.getElementById("<%=txtRedemptionStartTime.ClientID%>").defaultValue = "12:00 AM";
                }
            }
            document.getElementById("<%=txtRedemptionStartTime.ClientID%>").defaultValue = "12:00 AM";
        }

        function RedendDateChanged(redEndDate) {
            var dtarray = redEndDate.split('/');
            var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
            var redParsedEndDate = new Date(dt);
            RedCompareDatesEnd(redParsedEndDate);
        }
        function RedCompareDatesEnd(redParsedEndDate) {
            if (document.getElementById("<%=txtRedemptionStartDate.ClientID%>").value.length > 0) {
                var dtarray = document.getElementById("<%=txtRedemptionStartDate.ClientID%>").value.split('/');
                var dt = dtarray[0] + "-" + dtarray[1] + "-" + dtarray[2];
                var redStatrtDate = new Date(dt);
                if (redStatrtDate > redParsedEndDate) {
                    $('#<%= lblEBMessage.ClientID %>').text("");
                    $('#<%= lblEBMessage.ClientID %>').text("End date cannot be less than Start Date");
                    $('#<%= lblEBMessage.ClientID %>').css("color", "red");
                    document.getElementById("<%=txtRedemptionEndDate.ClientID%>").value = "";
                }
                else {
                    document.getElementById("<%=txtRedemptionEndTime.ClientID%>").defaultValue = "11:59 PM";
                }
            }
            document.getElementById("<%=txtRedemptionEndTime.ClientID%>").defaultValue = "11:59 PM";
        }

    </script>

    <script type="text/javascript">

        function setTooltip(ev) {
            if (document.getElementById("<%=txtEBucketName.ClientID%>") != null)
                document.getElementById("<%=txtEBucketName.ClientID%>").title = document.getElementById("<%=txtEBucketName.ClientID%>").value;
        }

        function addPropertyToGrid() {
            var id = "<%=btnAddPropLimit.ClientID%>";
            $('#' + id).click();
        }

        function requiredPropertyLimitField(Msg) {
            document.getElementById("<%=lblEBucketLimitsMsg.ClientID%>").innerHTML = Msg + " is required";
            document.getElementById("<%=lblEBucketLimitsMsg.ClientID%>").style.color = "red";
        }

        function clearPropertyValidations() {
            document.getElementById("<%=ddlEBProperty.ClientID%>").classList.remove("error-box");
            document.getElementById("<%=txtPropertyMaxEarnPerDay.ClientID%>").classList.remove("error-box");
            document.getElementById("<%=lblEBucketLimitsMsg.ClientID%>").innerHTML = "";
        }

        function addPropertyLimit(event) {
            clearPropertyValidations();
            var prop = document.getElementById("<%=ddlEBProperty.ClientID%>");
            if (document.getElementById("<%=chkEBProperyLimit.ClientID%>").checked == true) {
                if (prop.options[prop.selectedIndex].value === "-1") {
                    requiredPropertyLimitField("Property");
                    document.getElementById("<%=ddlEBProperty.ClientID%>").classList.add("error-box");
                }
                else if (document.getElementById("<%=txtPropertyMaxEarnPerDay.ClientID%>").value === "") {
                    requiredPropertyLimitField("Max Earn Per Day");
                    document.getElementById("<%=txtPropertyMaxEarnPerDay.ClientID%>").classList.add("error-box");
                }
                else {
                    addPropertyToGrid();
                }
            }
        }

        function addTierToGrid() {
            var id = "<%=btnAddTierLimit.ClientID%>";
            $('#' + id).click();
        }

        function requiredTierLimitField(Msg) {
            document.getElementById("<%=lblEBucketTierMessage.ClientID%>").innerHTML = Msg + " is required";
            document.getElementById("<%=lblEBucketTierMessage.ClientID%>").style.color = "red";
        }

        function clearTierValidations() {
            document.getElementById("<%=ddlEBucketTier.ClientID%>").classList.remove("error-box");
            document.getElementById("<%=txtEBTierEarningLimit.ClientID%>").classList.remove("error-box");
            document.getElementById("<%=txtEBTierMaxBal.ClientID%>").classList.remove("error-box");
            document.getElementById("<%=txtEBTierMaxEarn.ClientID%>").classList.remove("error-box");
            document.getElementById("<%=lblEBucketTierMessage.ClientID%>").innerHTML = "";
        }

        function addTierLimit(event) {
            clearTierValidations();
            var tier = document.getElementById("<%=ddlEBucketTier.ClientID%>");
            if (tier.options[tier.selectedIndex].value === "-1") {
                requiredTierLimitField("Tier");
                document.getElementById("<%=ddlEBucketTier.ClientID%>").classList.add("error-box");
            }
            else if (document.getElementById("<%=txtEBTierEarningLimit.ClientID%>").value === "") {
                requiredTierLimitField("Tier Based Earning Limit");
                document.getElementById("<%=txtEBTierEarningLimit.ClientID%>").classList.add("error-box");
            }
            else if (document.getElementById("<%=txtEBTierMaxBal.ClientID%>").value === "") {
                requiredTierLimitField("Max Balance");
                document.getElementById("<%=txtEBTierMaxBal.ClientID%>").classList.add("error-box");
            }
            else if (document.getElementById("<%=txtEBTierMaxEarn.ClientID%>").value === "") {
                requiredTierLimitField("Daily Earning Cap");
                document.getElementById("<%=txtEBTierMaxEarn.ClientID%>").classList.add("error-box");
            }
            else {
                addTierToGrid();
            }
        }

        $(document).ready(function () {
            SearchList();
            setTooltip(null);
            checkTextAreaMaxLength(null, null, null);
        });
    </script>--%>
</asp:Content>
