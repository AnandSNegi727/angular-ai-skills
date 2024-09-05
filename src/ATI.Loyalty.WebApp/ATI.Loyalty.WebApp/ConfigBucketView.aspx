<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" Async="true" EnableEventValidation="false"
    CodeBehind="ConfigBucketView.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigBucketView" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style type="text/css">
        .btn:disabled:hover {
            background-color: silver !important;
        }
    </style>

    <style type="text/css">
        .pnlExtSelectBuckt {
            border-color: #e6e6e6;
            border-width: 1px;
            border-style: Solid;
            border-radius: 5px;
            padding: 15px 5px 5px 5px;
            position: relative;
        }

            .pnlExtSelectBuckt span {
                position: absolute;
                top: -14px;
                left: 7px;
                background: #ffff;
            }


        #pnlExtTier table tr td, th {
            width: 20% !important;
        }

        .dialog_window {
            border: none;
        }

        .dialog_title {
            text-transform: uppercase;
            height: 38px;
            background-color: white;
        }

        .cancel_title {
            text-transform: uppercase;
            height: 30px;
            background-color: yellowgreen;
        }

        .dialog_caption {
            font-size: 16px;
            font-weight: bold;
            color: black;
            margin-left: 8px;
        }

        .cancel_caption {
            font-size: 16px;
            font-weight: bold;
            color: white;
            margin-left: 8px;
        }

        .dialog_content {
            border: none;
            padding: 18px;
        }

        .message {
            font-size: 15px;
        }

        .dialog_buttons {
            margin-top: 32px;
        }

        .dialog_button {
            float: right;
            background: none;
            border: none;
            font-weight: bold;
        }

            .dialog_button:hover {
                color: skyblue;
                border: none;
            }

        .R4 {
            margin-right: 4px;
        }

        .R20 {
            margin-right: 19px;
        }

        .B10 {
            margin-bottom: 10px;
        }

        .L10 {
            margin-left: 10px;
        }

        .T3 {
            margin-top: 3px;
        }

        .T8 {
            margin-top: 8px;
        }

        .C2 {
            column-count: 2;
            display: inline;
        }

        .desc {
            margin-bottom: 0px;
            vertical-align: middle;
        }

        .rowHeight {
            line-height: 22px;
        }

        .title {
            font-size: 12px !important;
        }

        .scroller {
            overflow: auto;
            border: solid lightgray;
            border-width: 1px;
        }

        .Bullet {
            margin-top: -10px;
            font-size: 30px;
        }

        .divdisabled {
            pointer-events: none;
            /* for "disabled" effect */
            opacity: 0.5;
            cursor: default;
        }

        .TextBoxBucketName {
            margin-right: 5px;
        }

        fieldset {
            margin: 8px;
            /*border: 1px solid silver;
            padding: 8px;
            border-radius: 4px;*/
        }

        select[disabled] {
            color: #666;
            pointer-events: none;
            /* for "disabled" effect */
            opacity: 0.5;
            cursor: default;
        }

        input[type=checkbox][disabled] + label {
            color: #999999;
        }

        input[type="checkbox"] {
            margin-right: 6px;
        }

        .error-box {
            border: 1px solid red;
        }

        .gridpager, .gridpager td {
            background-color: black;
            color: yellow !important;
            font-weight: bold;
            text-decoration: none;
        }

            .gridpager a {
                color: white;
                font-weight: normal;
            }

        .highlight {
            border: 1px solid red;
        }

        #ctl00_ContentPlaceHolder1_LVTier_itemPlaceholderContainer {
            width: 555px;
            height: 442px;
        }

        /* mouse over link */
        a:hover {
            color: cadetblue;
        }

        #ctl00_ContentPlaceHolder1_grdSecondry tr th {
            /*padding-left: 10px !important;*/
        }

        #ctl00_ContentPlaceHolder1_grdSecondry tr td {
            /*padding-left: 10px !important;*/
        }
    </style>
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstExtFrstBuckt.ClientID %>');
            var tb = document.getElementById('<%= txtExtBcktFltr.ClientID %>');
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

        function BucketViewSearchList() {

            var selectionEl = document.getElementById('<%= lstBucketView.ClientID %>');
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

        function SearchListSlctd() {

            var selectionEl = document.getElementById('<%= lstExtScndBuckt.ClientID %>');
            var tb = document.getElementById('<%= txtExtSlctdBcktFilter.ClientID %>');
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
    <script type="text/javascript">

        function allowOnlyNumber(object, e) {
            var regex = new RegExp("^[0-9]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            if (object.text == "") {
                object.text = "0";
                return true;
            }
            e.preventDefault();
            return false;
        }

        function DefaultValue(object, e) {
            if (object.value == "" || object.value < 1) {
                object.value = "0";
                return true;
            }
        }

        function DefaultValueMultiplier(object, e) {
            if (object.value == "" || object.value == "." || object.value <= 0) {
                object.value = "1.0";
                return true;
            }
            if (object.value > 999.99) {
                object.value = "999.99";
                return true;
            }
            if (object.value.match(/\./g).length > 1) {
                object.value = "1.0";
                return true;
            }
            object.value = parseFloat(object.value).toFixed(4);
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

        function allowAlphaNumeric(object, e) {
            var regex = new RegExp("^[a-zA-Z0-9\\_\\s]+$");
            var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
            if (regex.test(str)) {
                return true;
            }
            e.preventDefault();
            return false;
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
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

    </script>

    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("CONFIGURE_BUCKET_VIEW") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-3">
                            <%--Common Bucket view list Panel--%>
                            <asp:UpdatePanel ID="pnlUpdteBcktVwLst" runat="server">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlBucketViewList" runat="server">
                                        <asp:DropDownList ID="ddlExtStatus" runat="server" CssClass="form-control form-control-sm mb-1" AutoPostBack="true" OnSelectedIndexChanged="ddlExtStatus_SelectedIndexChanged">
                                            <asp:ListItem Text="<%$Resources:ALL %>" Value="All"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:ACTIVE %>" Value="Active" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:INACTIVE %>" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="ddlFilterType" runat="server" CssClass="form-control form-control-sm mb-1" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterType_SelectedIndexChanged">
                                            <asp:ListItem Text="<%$Resources:NAME %>" Value="Name" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:DISPLAY_NAME %>" Value="DisplayName"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:XML_RETURN_NAME %>" Value="XmlName"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:DOWNLOADABLE %>" Value="Downloadable"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:CASHABLE %>" Value="Cashable"></asp:ListItem>
                                            <asp:ListItem Text="<%$Resources:COMP_ON_OASIS %>" Value="CompOnOasis"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="BucketViewSearchList()" onsearch="BucketViewSearchList()" runat="server" placeholder="<%$Resources:SEARCH %>" CssClass="form-control form-control-sm"></asp:TextBox>
                                        <asp:ListBox ID="lstBucketView" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 492px; border-top: none;" OnSelectedIndexChanged="lstBucketView_SelectedIndexChanged"></asp:ListBox>
                                    </asp:Panel>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                        <div class="col-9">
                            <asp:UpdatePanel ID="fullyUpdate" runat="server">
                                <ContentTemplate>
                                    <div class="card">
                                        <div class="card-header">
                                            <h3 class="card-title"><%= Localize("BUCKET_VIEW_DETAIL") %></h3>
                                            <div class="card-tools">
                                                <asp:LinkButton ID="btnAddBucketView" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:ADD_BUCKET_VIEW %>" OnClick="btnAddBucketView_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>

                                                <asp:LinkButton ID="btnExtDeleteBucketView" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="<%$Resources:DELETE_BUCKET_VIEW %>" OnClick="btnExtDeleteBucketView_Click">
                                            <i class="fas fa-trash"></i>     
                                                </asp:LinkButton>
                                            </div>
                                            <span runat="server" id="spnExtEBStatus" class="badge bg-success" visible="false">Active</span>
                                        </div>

                                        <!-- /.card-header -->
                                        <div class="card-body">
                                            <%--Extended Bucket View Details--%>
                                            <div id="dvExtendedBucketView" runat="server" visible="false">
                                                <asp:Panel ID="pnlExtBucketView" runat="server">
                                                    <asp:UpdatePanel ID="pnlUpdateBktView" runat="server">
                                                        <ContentTemplate>
                                                            <asp:Panel ID="pnlExtBucketViewDetail" runat="server">

                                                                <asp:Panel ID="pnlExtInnerBucketView" runat="server" Visible="true">
                                                                    <div class="row">
                                                                        <div class="col-12 col-md-12 text-right">
                                                                            <asp:Label ID="lblExtEBStatus" runat="server" Text="<%$Resources:INACTIVE %>" Visible="false" CssClass="badge badge-danger"></asp:Label>
                                                                            <asp:Label ID="imgExtEBStatus" runat="server" Text="&#8226;" ForeColor="Red" Visible="false" CssClass="" Style="display: none;"></asp:Label>
                                                                            <asp:Label ID="lblIsPrimary" runat="server" Text="<%$Resources:PRIMARY %>" Visible="false" CssClass="badge badge-info" Font-Bold="true"></asp:Label>
                                                                            <asp:Label ID="imgIsPrimary" runat="server" Text="&#8226;" Visible="false" ForeColor="#ED2B33FF" Style="font-size: 25px; margin-top: -7px; padding-right: 3px; display: none;" CssClass="GoRight R4 Bullet"></asp:Label>
                                                                        </div>
                                                                    </div>
                                                                    <div class="row">

                                                                        <div class="col-12 col-md-12 text-right">
                                                                            <asp:LinkButton ID="lnkBcktVw" runat="server" Visible="false" ForeColor="blueviolet" Text="<%$Resources:VIEW_RELATED_BUCKETVIEW %>" AutoPostBack="True" OnClick="lnkBcktVw_Click" />
                                                                            <asp:LinkButton ID="lnkScdryBcktVw" runat="server" Visible="false" ForeColor="blueviolet" Text="<%$Resources:GO_TO_PRIMARY %>" AutoPostBack="True" OnClick="lnkScdryBcktVw_Click" />

                                                                        </div>
                                                                    </div>
                                                                    <div class="row">
                                                                        <div class="col-12 col-md-12">
                                                                            <div class="row">
                                                                                <div class="col-3 col-md-3">
                                                                                    <div class="form-group">
                                                                                        <asp:Label ID="lblExtName" runat="server"><%= Localize("NAME") %><span class="error"> *</span></asp:Label>
                                                                                        <asp:TextBox ID="txtExtName" AutoCompleteType="Disabled" MaxLength="60" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                                    </div>
                                                                                </div>
                                                                                <div class="col-3 col-md-3">
                                                                                    <div class="form-group">
                                                                                        <asp:Label ID="lblExtDisplayName" runat="server"><%= Localize("DISPLAY_NAME") %><span class="error"> *</span></asp:Label>
                                                                                        <asp:TextBox ID="txtExtDisplayViewName" AutoCompleteType="Disabled" MaxLength="60" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                                    </div>
                                                                                </div>
                                                                                <div class="cl-3 col-md-3">
                                                                                    <div class="form-group">
                                                                                        <asp:Label ID="lblExtXmlRtrnName" runat="server"><%= Localize("XML_RETURN_NAME") %><span class="error"> *</span></asp:Label>
                                                                                        <asp:TextBox ID="txtExtXmlRtrnName" runat="server" AutoCompleteType="Disabled" MaxLength="255" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                                    </div>
                                                                                </div>
                                                                                <div class="cl-3 col-md-3">
                                                                                    <div class="form-group">
                                                                                        <span class="GoLeft"><%= Localize("PRIMARY_BUCKET") %></span>
                                                                                        <asp:DropDownList ID="ddlExtBucketType" runat="server" AutoPostBack="false" CssClass="form-control form-control-sm select2 searchable " />
                                                                                    </div>
                                                                                </div>

                                                                            </div>


                                                                        </div>

                                                                        <div class="row" style="padding: 0px 0px 0px 15px">
                                                                            <div class="col-3 col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkExtCmbndBcktVw" OnCheckedChanged="chkExtCmbndBcktVw_CheckedChanged" runat="server" Text="<%$Resources:COMBINED_BUCKET_VIEW %>" AutoPostBack="True" />
                                                                            </div>
                                                                            <div class="col-3 col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkExtAllowExceptionView" runat="server" Text="<%$Resources:ALLOW_EXCEPTION_VIEWS %>" Checked="false" AutoPostBack="True" OnCheckedChanged="chkExtAllowExceptionView_CheckedChanged" />
                                                                            </div>
                                                                            <div class="col-3 col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkExtAllowAward" runat="server" Text="<%$Resources:ALLOW_AWARDS %>" Checked="false" />
                                                                            </div>

                                                                            <div class="col-3  col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkDownloadable" runat="server" Text="<%$Resources:DOWNLOADABLE %>" Checked="false" OnCheckedChanged="chkDownloadable_CheckedChanged" AutoPostBack="true" />
                                                                            </div>
                                                                            <div class="col-3 col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkCashable" runat="server" Text="<%$Resources:CASHABLE %>" Checked="false" OnCheckedChanged="chkCashable_CheckedChanged" AutoPostBack="true" />
                                                                            </div>
                                                                            <div class="col-3 col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkComps" runat="server" Text="<%$Resources:COMP_ON_OASIS %>" Checked="false" />
                                                                            </div>
                             
                                                                            <div class="col-3 col-md-3 form-check">
                                                                                <asp:CheckBox ID="chkAllowGroupReward" Visible="true" runat="server" Text="<%$Resources:ALLOW_GROUP_REWARDS %>" Checked="false" OnCheckedChanged="chkAllowGroupRewards_CheckedChanged" AutoPostBack="true"/>
                                                                            </div>
                                                                        </div>

                                                                    </div>



                                                                    </div>

                                                                    <asp:Panel ID="pnlExtSelectBuckt" runat="server" CssClass="pnlExtSelectBuckt" Style="margin-top: 25px">
                                                                        <asp:Label runat="server" Text="<%$Resources:SELECT_BUCKETS %>" />
                                                                        <div class="row">
                                                                            <div class="col-5 col-md-5">
                                                                                <asp:TextBox ID="txtExtBcktFltr" AutoCompleteType="Disabled" MaxLength="30" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="<%$Resources:SEARCH %>" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                                <asp:ListBox ID="lstExtFrstBuckt" Height="200px" SelectionMode="Single" runat="server" AutoPostBack="false" CssClass="form-control form-control-sm" Style="border-top: none"></asp:ListBox>
                                                                            </div>
                                                                            <div class="col-1 col-md-1 text-center mt-4">
                                                                                <div>
                                                                                    <asp:LinkButton runat="server" ID="btExtRght" class="btn h-auto w-auto" OnClick="btnExtRght_Click">
                                                    <i class="fas fa-2x fa-angle-right text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                                <div>
                                                                                    <asp:LinkButton runat="server" ID="btnExtLeft" class="btn h-auto w-auto" OnClick="btnExtLeft_Click">
                                                    <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>

                                                                            </div>
                                                                            <div class="col-5 col-md-5">
                                                                                <asp:TextBox ID="txtExtSlctdBcktFilter" AutoCompleteType="Disabled" MaxLength="30" TextMode="Search" onkeyup="SearchListSlctd()" onsearch="SearchListSlctd()" runat="server" placeholder="<%$Resources:SEARCH %>" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                                <asp:ListBox ID="lstExtScndBuckt" Height="200px" CssClass="form-control form-control-sm" SelectionMode="Single" AutoPostBack="false" runat="server" Style="border-top: none"></asp:ListBox>
                                                                            </div>
                                                                            <div class="col-1 col-md-1">
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="btnExtUp" ToolTip="<%$Resources:MOVE_UP %>" CssClass="btn btn-sm" OnClick="btnExtUp_Click">
                                            <i class="fa fa-2x fa-chevron-circle-up text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="btnExtDown" ToolTip="<%$Resources:MOVE_DOWN %>" CssClass="btn btn-sm" OnClick="btnExtDown_Click">
                                            <i class="fa fa-che fa-2x fa-chevron-circle-down text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                            </div>
                                                                        </div>
                                                                    </asp:Panel>
                                                                    <div class="form-group text-center">
                                                                        <asp:Label ID="lblExtMessage" runat="server"></asp:Label>
                                                                    </div>

                                                                </asp:Panel>
                                                                <asp:Panel ID="pnlExtTier" runat="server" Visible="false">
                                                                    <asp:HiddenField ID="isChangedOnNext" runat="server" ClientIDMode="Static" />
                                                                    <div class="row">
                                                                        <asp:ListView ID="LVExtTier" runat="server">
                                                                            <EmptyDataTemplate>
                                                                                <div class="row text-center">
                                                                                    <asp:Label ID="lblEmptyMsg" runat="server" Text="<%$Resources:NO_DATA_RETURNED %>"></asp:Label>

                                                                                </div>
                                                                            </EmptyDataTemplate>
                                                                            <LayoutTemplate>
                                                                                <table class="table table-head-fixed">
                                                                                    <tr>
                                                                                        <th class="displayNone">
                                                                                            <asp:Label ID="lblThId" runat="server" Text="<%$Resources:ID %>"></asp:Label></th>
                                                                                        <th>
                                                                                            <asp:Label ID="lblThTier" runat="server" Text="<%$Resources:TIER %>"></asp:Label></th>
                                                                                        <th id="thValueMultiplier">
                                                                                            <asp:Label ID="Label1" runat="server" Text="<%$Resources:VIEW_VALUE_MULTIPLIER %>"></asp:Label></th>
                                                                                        <th id="thRedemptionTranValue">
                                                                                            <asp:Label ID="Label2" runat="server" Text="<%$Resources:MIN_REDEMPTION_TRAN_VAL %>"></asp:Label></th>
                                                                                        <th id="thMaxRedemptionTranVal">
                                                                                            <asp:Label ID="Label3" runat="server" Text="<%$Resources:MAX_REDEMPTION_TRAN_VAL %>"></asp:Label></th>
                                                                                        <th id="thMaxDailyRedeemVal">
                                                                                            <asp:Label ID="Label4" runat="server" Text="<%$Resources:MAX_DAILY_REDEMPTION_VALUE %>"></asp:Label></th>
                                                                                    </tr>
                                                                                    <div id="itemPlaceholder" runat="server"></div>
                                                                                </table>
                                                                            </LayoutTemplate>
                                                                            <ItemTemplate>
                                                                                <tr>
                                                                                    <td class="displayNone">
                                                                                        <asp:Label ID="lblExtID" runat="server" Text='<%# Eval("ID") %>' />
                                                                                        <asp:Label ID="lblExtTierID" runat="server" Text='<%# Eval("TierID") %>' />

                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:Label ID="lblExtTierName" Style="font-weight: bold;" runat="server" Text='<%# EvalTierName(Eval("TierID").ToString()) %>' />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtExtBasis" MaxLength="7" onfocusout="return DefaultValueMultiplier(this,event);" onpaste="return isValidDecimal(event);" onkeypress="return allowOnlyDecimal(this,event);" runat="server" Text='<%# Eval("Basis") %>' CssClass="form-control form-control-sm lvTier" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtExtMinRedemptionTransValue" runat="server" onfocusout="return DefaultValue(this,event);" onpaste="return isValidDecimal(event);" onkeypress="return allowOnlyDecimal(this,event);" Text='<%# Eval("MinRedemptionTransValue") %>' CssClass="form-control form-control-sm lvTier" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtExtMaxRedemptionTransValue" runat="server" onfocusout="return DefaultValue(this,event);" onpaste="return isValidDecimal(event);" onkeypress="return allowOnlyDecimal(this,event);" Text='<%# Eval("MaxRedemptionTransValue") %>' CssClass="form-control form-control-sm lvTier" />
                                                                                    </td>
                                                                                    <td>
                                                                                        <asp:TextBox ID="txtExtMaxDailyRedemptionValue" runat="server" onfocusout="return DefaultValue(this,event);" onpaste="return isValidDecimal(event);" onkeypress="return allowOnlyDecimal(this,event);" Text='<%# Eval("MaxDailyRedemptionValue") %>' CssClass="form-control form-control-sm lvTier" />
                                                                                    </td>
                                                                                </tr>

                                                                            </ItemTemplate>

                                                                        </asp:ListView>
                                                                    </div>
                                                                    <div class="row form-group">
                                                                        <div class="col-12 md-12 text-center">
                                                                            <asp:Label ID="lblExtMessage2" runat="server"></asp:Label>
                                                                        </div>
                                                                    </div>
                                                                </asp:Panel>
                                                                <div>
                                                                    <ig:WebDialogWindow ID="wdgConfirmDelete" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                                                        WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                                        <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone"
                                                                            BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                            BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone"
                                                                            BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                            HeaderCornerRightCssClass="cancel_title" />
                                                                        <ContentPane CssClass="dialog_content">
                                                                            <Template>
                                                                                <div>
                                                                                    <asp:Label ID="lblEBDeleteMessage" runat="server" Text="" CssClass="message"></asp:Label>
                                                                                </div>
                                                                                <div class="dialog_buttons">
                                                                                    <asp:Button ID="btnEBDelete_Cancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="dialog_button" OnClick="btnEBDeleteCancel_click" />
                                                                                    <asp:Button ID="btnEBDelete_Ok" runat="server" Text="<%$Resources:YES %>" CssClass="dialog_button" OnClick="btnEBDeleteOk_click" />
                                                                                </div>
                                                                            </Template>
                                                                        </ContentPane>
                                                                        <Header CaptionText="<%$Resources:DEL_BUCKET_VIEW %>" CaptionTextCssClass="dialog_caption">
                                                                            <CloseBox Visible="false"></CloseBox>
                                                                        </Header>
                                                                    </ig:WebDialogWindow>
                                                                </div>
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
                                                                                    <asp:Button ID="btnEBTierCancel_Yes" runat="server" Text="<%$Resources:YES %>" CssClass="dialog_button" OnClick="btnEBTierCancel_Yes_Click" />
                                                                                    <asp:Button ID="btnEBTierCancel_No" runat="server" Text="<%$Resources:NO %>" CssClass="dialog_button" OnClick="btnEBTierCancel_No_Click" />
                                                                                </div>
                                                                            </Template>
                                                                        </ContentPane>
                                                                        <Header CaptionText="<%$Resources:BUCKET_VIEW %>" CaptionTextCssClass="cancel_caption">
                                                                            <CloseBox Visible="false"></CloseBox>
                                                                        </Header>
                                                                    </ig:WebDialogWindow>
                                                                </div>
                                                            </asp:Panel>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </asp:Panel>
                                            </div>

                                            <asp:UpdateProgress ID="updateProgress" runat="server">
                                                <ProgressTemplate>
                                                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="<%$Resources: LOADING %>" ToolTip="<%$Resources: LOADING %>" Style="padding: 10px; position: fixed; top: 40%; left: 60%;" />
                                                    </div>
                                                </ProgressTemplate>
                                            </asp:UpdateProgress>
                                        </div>
                                        <div class="card-footer text-right">
                                            <asp:UpdatePanel ID="pnlUpdateBtnCmnd" runat="server">
                                                <ContentTemplate>
                                                    <asp:Panel ID="pnlExtCommand" runat="server" CssClass="NewLine WFull">
                                                        <asp:Button ID="btnExtNxtBck" runat="server" Text="<%$Resources:NEXT %>" Visible="false" CssClass="btn btn-sm btn-primary" OnClick="btnExtNxtBck_Click" />
                                                        <asp:Button ID="btnCopy" runat="server" Text="Copy" Visible="false" CssClass="btn btn-sm btn-warning" OnClick="btnCopy_Click" />
                                                        <asp:Button ID="btnExtException" runat="server" Visible="false" Text="<%$Resources:GO_TO_BV_EXCEPTIONS %>" CssClass="btn btn-sm btn-danger" OnClick="btnExtException_Click" />
                                                        <asp:Button ID="btnExtSave" runat="server" Text="<%$Resources:SAVE %>" CssClass="btn btn-sm btn-info" OnClick="btnExtSave_Click" />
                                                        <asp:Button ID="btnExtCancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClick="btnExtCancel_Click" />
                                                    </asp:Panel>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <asp:HiddenField ID="hidBucketViewID" runat="server" />


    <div id="manageSecondaryModalPopup" class="modal fade" role="dialog">
        <div class="modal-dialog ">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h6 class="modal-title font-weight-bold"><%= Localize("SEC_BUCKET_VIEWS") %><br />
                        <span style="width: 100%; font-weight: 300; font-family: serif;"><%= Localize("CHANGING_BV_RESULT") %></span>
                    </h6>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlmanageSecondaryModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <asp:Panel ID="Panel1" runat="server" Width="100%">
                                    <asp:GridView ID="grdSecondry" runat="server" DataKeyNames="BucketViewId" BorderWidth="0" AutoGenerateColumns="False" ShowHeaderWhenEmpty="True" EmptyDataText="" CssClass="table table-head-fixed text-nowrap" GridLines="None">
                                        <EmptyDataTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <label class="text-danger font-weight-bold">
                                                        <%= Localize("NO_DATA_EXISTS") %>
                                                    </label>
                                                </div>
                                            </div>
                                        </EmptyDataTemplate>

                                        <Columns>
                                            <asp:TemplateField HeaderText="<%$Resources:BUCKET_VIEW_NAME %>">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkBcktVwNme" runat="server" Text='<%# Eval("BucketViewName") %>' OnClick="lnkBcktVwNme_Click" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="<%$Resources:SEL_PRIMARY_BUCKET %>">
                                                <ItemTemplate>
                                                    <asp:RadioButton ID="rbtPrimary" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="card-footer text-right">
                            <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="<%$Resources:CANCEL %>" data-dismiss="modal" />
                            <asp:Button ID="btnOk" Enabled="false" CssClass="btn btn-sm btn-info" OnClick="btnOk_Click" runat="server" Text="<%$Resources:OK %>" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div id="manageSecondaryModalPopup1" class="modal fade border-success modal-lg:modal-dialog-centered" role="dialog">
        <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
            <div class="modal-content" style="margin-left: 230px; width: 670px; min-height: 350px;">
                <div class="modal-header alert-success" style="font-size: small">
                    <h6 style="width: 100%;" class="modal-title font-weight-bold text-dark"><%= Localize("SEC_BUCKET_VIEWS") %>
                        <br />
                        <span style="width: 100%; font-weight: 300; font-family: serif;"><%= Localize("CHANGING_BV_RESULT") %></span>
                    </h6>
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                </div>

            </div>
        </div>
    </div>

    <%-- <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/Bootstrap/Popper.js"></script>--%>
    <%--<script type="text/javascript" src="JS/Bootstrap/bootstrap.js"></script>--%>

    <script type="text/javascript">
        function ShowCompModalPopup() {
            //$("#manageSecondaryModalPopup .modal-title").html();
            $("#manageSecondaryModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CheckOtherIsCheckedByGVID(spanChk) {
            var CurrentRdbID = spanChk.id;
            Parent = document.getElementById("<%=grdSecondry.ClientID%>");
            var items = Parent.getElementsByTagName('input');
            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                    }
                }
            }
        }
        $(document).ready(function () {
            Sys.Application.add_load(function () {
                $('.select2').select2();
            });
            setInterval(OnChangeDOMEvent, 1000);
        });



        function OnChangeDOMEvent() {
            $('.lvTier').on('change', function () {
                $("#isChangedOnNext").val("changed");
                console.log($("#isChangedOnNext").val());
            });
        }

        $(document).ready(function () {
            $('.select2').select2();
        });
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
