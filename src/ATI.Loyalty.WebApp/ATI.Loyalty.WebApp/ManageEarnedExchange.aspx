<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageEarnedExchange.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageEarnedExchange" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="ManageEarnedExchange" ContentPlaceHolderID="head" runat="server">
    <script language="javascript" type="text/javascript">
        function BucketViewSearchList() {

            var selectionEl = document.getElementById('<%= lstEarningView.ClientID %>');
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

        function isNumberKey(evt, element) {
            var charCode = (evt.which) ? evt.which : event.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && !(charCode == 46 || charCode == 8))
                return false;
            else {
                var len = $(element).val().length;
                var index = $(element).val().indexOf('.');
                if (index > 0 && charCode == 46) {
                    return false;
                }

                if (index > 0) {
                    var CharAfterdot = (len + 1) - index;
                    if (CharAfterdot > 3) {
                        return false;
                    }
                } else {
                    var CharBeforedot = len;
                    if (CharBeforedot > 8 && charCode != 46) {
                        return false;
                    }
                }

            }
            return true;
        }
    </script>

    <style type="text/css">
        .form-check-inline input[type="checkbox"] {
            position: absolute;
            margin-top: .3rem;
            margin-left: -1.25rem;
        }

        .form-check-inline span input[type="checkbox"] {
            position: absolute;
            margin-top: .3rem;
            margin-left: -1.25rem;
        }
    </style>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Earning Exchange Type</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlExtStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlExtStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="BucketViewSearchList()" onsearch="BucketViewSearchList()" runat="server" placeholder="Search" CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstEarningView" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True" Style="min-height: 350px;" OnSelectedIndexChanged="lstEarningView_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Earning Exchange Detail</h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddEarningExchange" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Earning Exchange" OnClick="btnAddEarningExchange_Click">
                                            <i class="fa fa-plus"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 324px;">
                                    <asp:UpdatePanel ID="updPnErndExchnge" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlManageEarningExchangeView" runat="server">
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label ID="lblOverFlowExchange" runat="server" Text="Overflow Earning Exchange Name"></asp:Label>
                                                        <asp:TextBox ID="txtOverflowEarningName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>
                                                    <div class="col-6 col-md-6 pt-3">
                                                        <div class="form-check-inline ml-3">
                                                            <asp:CheckBox ID="chkConfigureByProperty" runat="server" AutoPostBack="true" Text="Configure By Property" OnCheckedChanged="chkConfigureByProperty_CheckedChanged" />
                                                        </div>
                                                        <div class="form-check-inline">
                                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>

                                                    <div class="col-6 col-md-6">
                                                        <asp:Panel ID="pnlProperty" runat="server" CssClass="border-1">
                                                            <span class="legendlabel">Property Name</span>
                                                            <asp:DropDownList ID="ddlPropertyName" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlPropertyName_SelectedIndexChanged"></asp:DropDownList>
                                                        </asp:Panel>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col-1 col-md-1">
                                                        <label>Earning</label>
                                                        <asp:Label ID="lblEarningValue" runat="server" Text="1"></asp:Label>
                                                    </div>

                                                    <div class="col-4 col-md-4">
                                                        <label>Bucket Name</label>
                                                        <asp:UpdatePanel ID="updBucktToChrge" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cmbFromBucketView" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="cmbFromBucketView_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>

                                                    <div class="col-1 col-md-1 pt-4 mt-2 text-center">
                                                        <asp:Label ID="lblArrow" runat="server" Text="="></asp:Label>
                                                    </div>

                                                    <div class="col-2 col-md-2">
                                                        <label class="legendlabel">Earning</label>
                                                        <asp:TextBox ID="txtEarningValue" runat="server" CssClass="form-control form-control-sm" MaxLength="21" onPaste="return false" onkeypress="return isNumberKey(event,this)"></asp:TextBox>
                                                    </div>

                                                    <div class="col-4 col-md-4">
                                                        <label>Bucket Name </label>
                                                        <asp:UpdatePanel ID="updPnlBctVw" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                            <ContentTemplate>
                                                                <asp:DropDownList ID="cmbToBucketView" CssClass="form-control form-control-sm searchable" AutoPostBack="false" runat="server"></asp:DropDownList>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-12 col-md-12 text-center">
                                                        <asp:Label ID="lblMessage" runat="server" Text="success" CssClass="text-center"></asp:Label>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-sm btn-secondary" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
