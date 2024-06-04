<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageLinkInventory.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageLinkInventory" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>

    <style type="text/css">
        #ctl00_ContentPlaceHolder1_ChkMaxCount {
            margin-top: 5px;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });
        });

        function CheckBoxChanged(checkbox) {
            if (checkbox.checked == true) {
                document.getElementById('<%= txtMaxCount.ClientID %>').disabled = false;
            }
            else {
                document.getElementById('<%= txtMaxCount.ClientID %>').disabled = true;
                document.getElementById('<%= txtMaxCount.ClientID %>').value = '';
            }
        }

        function ManageLinkSearchList() {

            var selectionEl = document.getElementById('<%= lstLinkInvntry.ClientID %>');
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

        function BucketTypeNotSharedSearchList() {

            var selectionEl = document.getElementById('<%= lstBucketTypeNotShared.ClientID %>');
            var tb = document.getElementById('<%= txtFilterBucketTypeNotShared.ClientID %>');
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

        function BucketTypeSharedSearchList() {

            var selectionEl = document.getElementById('<%= lstBucketTypeShared.ClientID %>');
            var tb = document.getElementById('<%= txtFilterBucketTypeShared.ClientID %>');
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

        function DefaultValue(object, e) {
            if (object.value == "" || object.value < 1) {
                object.value = "0";
                return true;
            }
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">

                <div class="card-header">
                    <h3 class="card-title">Manage Link Inventory</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updlnkInvntry" runat="server">
                    <ContentTemplate>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-3">
                                    <asp:Panel ID="pnlLinkDetailList" runat="server">
                                        <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" CssClass="form-control form-control-sm">
                                            <asp:ListItem Text="<%$ Resources: Status1 %>" Value="All" Selected="true"></asp:ListItem>
                                            <asp:ListItem Text="<%$ Resources: Status2 %>" Value="Active"></asp:ListItem>
                                            <asp:ListItem Text="<%$ Resources: Status3 %>" Value="Inactive"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="ManageLinkSearchList()" onsearch="ManageLinkSearchList()" MaxLength="80" runat="server" placeholder="<%$ Resources: SearchText %>" CssClass="form-control form-control-sm mt-1" />
                                        <asp:ListBox ID="lstLinkInvntry" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" Style="height: 545px; border-top: none;" OnSelectedIndexChanged="lstLinkInvntry_SelectedIndexChanged"></asp:ListBox>
                                    </asp:Panel>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkManageLinkType" runat="server" CssClass="nav-link active" Text="<%$ Resources: ManageLinkType %>" OnClick="LnkBtn_OnClick" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkManageLinkTypeMax" runat="server" CssClass="nav-link" Text="<%$ Resources: ManageLinkMax %>" OnClick="LnkBtn_OnClick" />
                                                </li>
                                            </ul>

                                            <div class="card-tools">
                                                <asp:LinkButton ID="btnAddLink1" runat="server" CssClass="btn btn-tool bg-info mt-0" ToolTip="<%$ Resources: LinkTypeToolTip %>" OnClick="btnAddLink_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <!-- /.card-header -->
                                        <div class="card-body" style="min-height: 530px;">
                                            <div class="tab-content">
                                                <asp:Panel ID="pnlLinkTypeDetail" runat="server" CssClass="tab-pane active">
                                                    <asp:Panel runat="server" ID="pnlDefinition">
                                                        <div class="form-group row">
                                                            <div class="col-6 col-md-6">
                                                                <asp:Label ID="lblLinkTypeName" runat="server"><%=Localize("LinkTypeName") %><span class="error"> *</span>
                                                                </asp:Label>
                                                                <asp:TextBox ID="txtLinkTypeName" runat="server" AutoCompleteType="Disabled" MaxLength="50" CssClass="form-control form-control-sm" placeholder='<%#Localize("LinkTypeName") %>' />
                                                            </div>
                                                            <div class="col-6 col-md-6 form-check mt-3">
                                                                <asp:CheckBox ID="chkActive" Checked="true" runat="server" Enabled="false" />
                                                                <span><%=Localize("Active") %></span>
                                                            </div>

                                                        </div>
                                                        <div class="form-group row">
                                                            <div class="col-6 col-md-6">
                                                                <asp:Label ID="lblLinkTypeDescription" runat="server"><%=Localize("LinkTypeDesc") %></asp:Label>
                                                                <asp:TextBox ID="txtLinkTypeDescription" runat="server" CssClass="form-control form-control-sm" AutoCompleteType="Disabled" MaxLength="1024" />
                                                            </div>
                                                            <div class="col-6 col-md-6">
                                                                <div class="row">
                                                                    <div class="col-6 col-md-6">
                                                                        <asp:CheckBox runat="server" ID="ChkMaxCount" AutoPostBack="true" OnCheckedChanged="ChkMaxCount_CheckedChanged" />
                                                                        <span><%=Localize("MaxCount") %></span>
                                                                        <asp:TextBox ID="txtMaxCount" type="number" min="1" max="255" Enabled="false" Text="" runat="server" CssClass="numeric form-control form-control-sm"></asp:TextBox>
                                                                    </div>

                                                                    <div class="col-3 col-md-3">
                                                                    </div>
                                                                </div>

                                                            </div>
                                                        </div>
                                                        <div class="form-group row">
                                                            <div class="col-12 col-md-12">
                                                                <span><%=Localize("BusinessRuleText") %></span>
                                                            </div>
                                                        </div>
                                                        <div class="form-group row">
                                                            <div class="col-6 col-md-6">
                                                                <div>
                                                                    <asp:CheckBox runat="server" ID="chkShareHighestTier" />
                                                                    <span><%=Localize("ShareHighTier") %> </span>
                                                                </div>
                                                                <div>
                                                                    <asp:CheckBox runat="server" ID="chkShareBuckets" AutoPostBack="True" OnCheckedChanged="chkShareBuckets_OnCheckedChanged" />
                                                                    <span><%=Localize("ShareBuckets") %> </span>
                                                                </div>
                                                            </div>
                                                            <div class="col-6 col-md-6">
                                                                <div>
                                                                    <asp:CheckBox runat="server" ID="chkShareBucketAward" />
                                                                    <%=Localize("ShareBucketAward") %>
                                                                </div>
                                                                <div>
                                                                    <asp:CheckBox runat="server" ID="chkSharePromoOffer" Enabled="false" />
                                                                    <span><%=Localize("SharePromoOffer") %> <i class="fa fa-info-circle" runat="server" id="iSharePromo" title="<%$Resources: SHARE_PROMO_AWARDS_INFO %>"></i></span>
                                                                </div>
                                                            </div>
                                                        </div>

                                                        <div id="dvShareBuckets" class="form-group row" runat="server">
                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtFilterBucketTypeNotShared" TextMode="Search" onkeyup="BucketTypeNotSharedSearchList()" onsearch="BucketTypeNotSharedSearchList()" MaxLength="80" runat="server" placeholder="<%$ Resources: SearchText %>" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                <asp:ListBox ID="lstBucketTypeNotShared" runat="server" SelectionMode="Multiple" Style="height: 200px;" CssClass="form-control form-control-sm"></asp:ListBox>
                                                            </div>

                                                            <div class="col-2 col-md-2 pt-4">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAssignBucketType" runat="server" CssClass="btn btn-sm" OnClick="btnAssignBucketType_Click">
                                                                <i class="fa fa-2x fa-angle-right text-info"></i>     
                                                                    </asp:LinkButton>
                                                                </div>

                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAssignAllBucketType" runat="server" CssClass="btn btn-sm" OnClick="btnAssignAllBucketType_Click">
                                                                <i class="fa fa-2x fa-angle-double-right text-info"></i>     
                                                                    </asp:LinkButton>
                                                                </div>

                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnDeAssignAllBucketType" runat="server" CssClass="btn btn-sm"
                                                                        OnClick="btnDeAssignAllBucketType_Click">
                                                                <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>

                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnDeAssignBucketType" runat="server" CssClass="btn btn-sm"
                                                                        OnClick="btnDeAssignBucketType_Click">
                                                                <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>

                                                            <div class="col-5 col-md-5">
                                                                <asp:TextBox ID="txtFilterBucketTypeShared" TextMode="Search" onkeyup="BucketTypeSharedSearchList()" onsearch="BucketTypeSharedSearchList()" MaxLength="80"
                                                                    runat="server" placeholder="<%$ Resources: SearchText %>" CssClass="form-control form-control-sm"></asp:TextBox>

                                                                <asp:ListBox ID="lstBucketTypeShared" runat="server" SelectionMode="Multiple" Style="height: 200px;" CssClass="form-control form-control-sm"></asp:ListBox>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblMessage" runat="server" />
                                                            </div>
                                                        </div>     
                                                    </asp:Panel>
                                                </asp:Panel>
                                                <asp:Panel ID="pnlLinkTypeMax" runat="server" CssClass="tab-pane" Visible="False">
                                                    <div class="SubHeader RevColor H32 displayNone">
                                                        <span style="margin-left: 10px" class="GoLeft"><%=Localize("ManageLinkMaxHeader") %></span>
                                                    </div>

                                                    <div id="dvBusinessRule" runat="server">
                                                        <div class="form-group row">
                                                            <div class="col-6 col-md-6 text-bold">
                                                                <span><%=Localize("BusinessRuleText") %></span>
                                                            </div>
                                                            <div class="col-6 col-md-6 text-bold">
                                                                <span><%=Localize("ManageLinkTabHeader") %></span>
                                                            </div>
                                                        </div>
                                                        <div class="form-group row" id="dvShareHighestTierCount" runat="server">
                                                            <div class="col-6 col-md-6">
                                                                <%=Localize("ShareHighTier") %>
                                                            </div>
                                                            <div class="col-6 col-md-6" runat="server">
                                                                <asp:TextBox ID="txtShareHighestTierCount" min="0" max="0" type="number" runat="server" onfocusout="return DefaultValue(this,event);" CssClass="numeric form-control form-control-sm" AutoCompleteType="Disabled" MaxLength="3"></asp:TextBox>
                                                               <%-- <asp:RangeValidator runat="server" ID="rngTierMaxVlue" Style="padding: 5px;" ControlToValidate="txtShareHighestTierCount" MinimumValue="0" Type="Integer"></asp:RangeValidator>--%>
                                                            </div>
                                                        </div>
                                                        <div class="form-group row" id="dvShareBucketAwardCount" runat="server">
                                                            <div class="col-6 col-md-6">
                                                                <%=Localize("ShareBucketAward") %>
                                                            </div>
                                                            <div class="col-6 col-md-6">
                                                                <asp:TextBox ID="txtShareBucketAwardCount" type="number" min="0" max="0" runat="server" onfocusout="return DefaultValue(this,event);" CssClass="numeric form-control form-control-sm" AutoCompleteType="Disabled" MaxLength="3"></asp:TextBox>
                                                                <%--<asp:RangeValidator runat="server" ID="rngBucketAwardMaxValue" Style="padding: 5px;" ControlToValidate="txtShareBucketAwardCount" MinimumValue="0" Type="Integer"></asp:RangeValidator>--%>
                                                            </div>
                                                        </div>
                                                        <div class="form-group row" id="dvSharePromoOfferCount" runat="server">
                                                            <div class="col-6 col-md-6">
                                                                <%=Localize("SharePromoOffer") %>
                                                            </div>
                                                            <div class="col-6 col-md-6">
                                                                <asp:TextBox ID="txtSharePromoOfferCount" type="number" min="0" max="0" runat="server" onfocusout="return DefaultValue(this,event);" CssClass="numeric form-control form-control-sm" AutoCompleteType="Disabled" MaxLength="3"></asp:TextBox>
                                                                <%--<asp:RangeValidator runat="server" ID="rngPromoOfferMaxValue" Style="padding: 5px;" ControlToValidate="txtSharePromoOfferCount" MinimumValue="0" Type="Integer"></asp:RangeValidator>--%>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div id="dvRuleBucket" runat="server" class="form-group scroll-y" style="height: 330px;">
                                                        <asp:GridView runat="server" ID="grdBusinessRuleBucket" AutoGenerateColumns="False" Width="100%" GridLines="None" CssClass="table table-head-fixed text-nowrap" PagerStyle-CssClass="pagination-ys">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="<%$ Resources: GridRow1Header %>">
                                                                    <ItemTemplate>
                                                                        <%#Eval("BucketViewName") %>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$ Resources: GridRow2Header %>">
                                                                    <ItemTemplate>
                                                                        <asp:HiddenField ID="hdnId" runat="server" Value='<%#Eval("BucketViewID") %>' />
                                                                        <asp:TextBox ID="txtBucketTypeCount" runat="server" Text='<%#Eval("Count") %>' type="number" min="0" max='<%#Eval("MaxCount") %>' onfocusout="return DefaultValue(this,event);" AutoCompleteType="Disabled" CssClass="numeric form-control form-control-sm" MaxLength="3"></asp:TextBox>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                    <div class="form-group text-center">
                                                        <div class="col-12 col-md-12">
                                                            <asp:Label ID="lblUpdateMessage" runat="server"></asp:Label>
                                                        </div>
                                                    </div>

                                                </asp:Panel>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Panel ID="pnlCommand" runat="server">
                                                <asp:Button ID="btnCancel" runat="server" Text="<%$ Resources: CancelText %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnSave" runat="server" Text="<%$ Resources: SaveText %>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                            </asp:Panel>

                                            <asp:Panel ID="pnlCommand1" runat="server" Visible="false">
                                                <asp:Button ID="btnCancelMaximum" runat="server" Text="<%$ Resources: CancelText %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnUpdatePlayerLinkMaximum" runat="server" Text="<%$ Resources: SaveText %>" CssClass="btn btn-sm btn-info" OnClick="btnUpdatePlayerLinkMaximum_Click" />
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>


                            </div>
                        </div>
                        <asp:HiddenField ID="hidID" runat="server" />
                        <asp:HiddenField ID="hidSelectedListName" runat="server" />
                        <asp:HiddenField ID="hidMenuID" runat="server" />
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


    <div id="dvMaxCount" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("WarningHeader") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideMaxCountPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="updMaxCount" runat="server">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row col text-center">
                                        <asp:Label ID="lblCancelMessage" runat="server" Text="<%$ Resources: MaxCountWarningMsg %>" Font-Size="15px"></asp:Label>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row">
                                        <div class="col text-right">
                                            <div class="form-group text-right">
                                                  <asp:Button ID="btnCancelYes" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnCancelYes_Click" />
                                                  <asp:Button ID="btnCancelNo" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnCancelNo_Click" />                                              
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

    <div id="dvConfirmShareBckts" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("WarningHeader") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="ShowConfirmShareBckts();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="updConfirmShareBckts" runat="server">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row col text-center">
                                         <asp:Label ID="lblCnclMessage" runat="server" Text="<%$ Resources: ShareBucketWarning %>" Font-Size="15px"></asp:Label>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row">
                                        <div class="col text-right">
                                            <div class="form-group text-right">
                                                  <asp:Button ID="btnDlgCanclYs" runat="server" Text="YES" CssClass="btn btn-sm btn-info" OnClick="btnDlgCanclYs_Click" />
                                                                            <asp:Button ID="btnDlgCanclNo" runat="server" Text="NO" CssClass="btn btn-sm btn-secondary" OnClick="btnDlgCanclNo_Click" />
                                                                        </div>
                                        </div>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>

    <script>
		function ShowMaxCountPopup() {		
			$("#dvMaxCount").modal({ backdrop: 'static', keyboard: false });
		}

		function HideMaxCountPopup() {
			$('#dvMaxCount').modal('hide');
			closeModalPopup();
        }

		function ShowConfirmShareBckts() {
			$("#dvConfirmShareBckts").modal({ backdrop: 'static', keyboard: false });
		}

		function HideConfirmShareBckts() {
			$('#dvConfirmShareBckts').modal('hide');
			closeModalPopup();
		}

		function closeModalPopup() {
			$('body').removeClass('modal-open');
			$('.modal-backdrop').remove();
		}
	</script>

     <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
   
</asp:Content>
