<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_MasterOptions.ascx.cs"  Inherits="ATI.Loyalty.WebApp.UserControls.uc_MasterOptions" %>
<link href="../CSS/bootstrap-datepicker.css" rel="stylesheet" />
<link href="../CSS/bootstrap-multiselect.css" rel="stylesheet" />
<link href="../CSS/font-awesome.min.css" rel="stylesheet" />
<link href="../Themes/google-font.css" rel="stylesheet" />
<link href="../Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
<link href="../Themes/dist/css/adminlte.min.css" rel="stylesheet" />
<link href="../Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
<link href="../Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
<link href="../Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
<link href="../Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
<link href="../Themes/custom.css" rel="stylesheet" />

<%--Style sheets--%>
<style type="text/css">
    .header {
        padding: 10px 16px !important;
        background: #555;
        color: #f1f1f1;
    }

    textarea {
        resize: none !important;
    }

    .bootstrap-iso .text-left {
        text-align: left !important;
    }


    .text-left {
        text-align: left !important;
    }
</style>

<div class="row">
    <div class="col-12 col-md-12">
        <asp:UpdatePanel ID="pnlUpdteGroupMgmtLst" runat="server">
            <ContentTemplate>
                <div class="row justify-content-center">
                    <div class="col-1 align-self-center">
                        <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                            <span class="sr-only"></span>
                        </div>
                    </div>
                </div>
                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Panel ID="pnlGroupSearch" Width="100%" runat="server">
                            <div class="row align-items-center">
                            </div>
                            <div class="col-12">
                                <div class="card">
                                    <div class="card-header" style="margin-top: 2">
                                        <div class="row">
                                            <div class="col-3 col-md-3 col-sm-3">
                                                <asp:RadioButton ID="rbBenefits" OnCheckedChanged="radioButton_CheckedChanged" AutoPostBack="true" runat="server" AccessKey="O" Text="<%$Resources:MASTER_OPTIONS %>" />
                                            </div>
                                            <div class="col-3 col-md-3 col-sm-3">
                                                <asp:RadioButton ID="rbOptions" OnCheckedChanged="radioButton_CheckedChanged" AutoPostBack="true" runat="server" AccessKey="C" Text="<%$Resources:MASTER_OPTION_CONFIGURATION %>" />
                                            </div>
                                            <div class="col-3 col-md-3 col-sm-3">
                                                <asp:RadioButton ID="rbGroupType" OnCheckedChanged="radioButton_CheckedChanged" AutoPostBack="true" runat="server" AccessKey="G" Text="<%$Resources:GROUP_TYPE %>" />
                                            </div>
                                            <div class="col-3 col-md-3 col-sm-3 text-align-right">
                                                <asp:LinkButton ID="btnAddData" runat="server" CssClass="btn btn-tool bg-info" OnClick="btnAddData_Click">
                                                      <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card-body">
                                        <asp:Panel ID="pnlOption" runat="server">
                                            <div class="card-body" style="min-height: 450px;">
                                                <div class="row">
                                                    <div class="col-3">
                                                        <asp:DropDownList ID="ddlOption" OnSelectedIndexChanged="ddlOption_SelectedIndexChanged" AutoPostBack="true" Visible="false" Style="margin-bottom: 5px;" runat="server" CssClass="form-control form-control-sm"></asp:DropDownList>
                                                        <asp:DropDownList ID="ddlStatus" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true" runat="server" CssClass="form-control form-control-sm">
                                                            <asp:ListItem Text="<%$Resources:ALL %>" Value="All"></asp:ListItem>
                                                            <asp:ListItem Text="<%$Resources:ACTIVE %>" Value="Active" Selected="true"></asp:ListItem>
                                                            <asp:ListItem Text="<%$Resources:INACTIVE %>" Value="Inactive"></asp:ListItem>
                                                        </asp:DropDownList>
                                                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchMechanism()" onsearch="SearchMechanism()" runat="server" placeholder="Search"
                                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                                        <asp:ListBox ID="lstData" OnSelectedIndexChanged="lstData_SelectedIndexChanged"  runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                                            Style="height: 430px; border-top: none;"></asp:ListBox>
                                                    </div>
                                                    <div class="col-9">
                                                        <div class="row">
                                                            <div class="form-group col-6 col-md-6">
                                                                <asp:Label ID="lblName" runat="server" Text="<%$Resources:NAME %>"></asp:Label>
                                                                <span class="error">*</span>
                                                                <asp:TextBox ID="txtName" MaxLength="50" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-6 col-md-6 mt-4">
                                                                <asp:CheckBox ID="chkActive" runat="server" Text="<%$Resources:ACTIVE %>" />
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-6 col-md-6">
                                                                <asp:Label ID="lblDescription" runat="server" Text="<%$Resources:DESCRIPTION %>"></asp:Label>
                                                                <asp:TextBox ID="txtDescription" MaxLength="50" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-12 col-md-12 mt-3 text-center">
                                                                <asp:Label ID="lblErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                            </div>
                                        </asp:Panel>
                                    </div>
                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-sm btn-secondary" />
                                        <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" ValidationGroup="Save" CssClass="btn btn-sm btn-info" />
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                    </div>
                </div>
             
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
</div>

<!-- jQuery -->
<script type="text/javascript" src="../Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->
<script type="text/javascript" src="../Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

<script language="javascript" type="text/javascript">

    function StopParent() {
    }
    function ShowProgress() {
        var spinner = document.getElementById("page-spinner");
        spinner.style.display = "block";
    }
    function SearchMechanism() {
        var selectionEl = document.getElementById('<%= lstData.ClientID %>');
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
            $(this).attr('title', text);
            text = text.toLowerCase();
            var matchedData = text.indexOf(str) >= 0 ? text : null;
            return matchedData;
        });
        $el.empty().append(newOptions);
    };
</script>
