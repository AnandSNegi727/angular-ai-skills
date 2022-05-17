<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageFunctionAuthorization.aspx.cs" Inherits="HA.HALo.WebApp.ManageFunctionAuthorization" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagPrefix="uc1" TagName="ucMessage" %>
<asp:Content ID="manageFunctionAuth" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" language="javascript">
        function OnCheckChanged(checkBox) {
            var id = checkBox.children[0].id;
            $('#' + id).closest("tr").find("[id*=lnkActive]")[0].click();
            ShowProgress();
        }

        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=btnSave.ClientID%>").style.display = "none";
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstADGroup.ClientID %>');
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

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function SetActiveMenu(control)
        {
            $('#<%=hdnActiveMenu.ClientID %>').val(control);
        }

        function UpdateActiveMenu() {
            var functionTab = document.getElementById("nav-function-tab");
            var functionDetail = document.getElementById("nav-function");
            var reasonTab = document.getElementById("nav-reasons-tab");
            var reasonDetail = document.getElementById("nav-reasons");
            var id = $('#<%=hdnActiveMenu.ClientID %>').val();
            if (id == "Function")
            {
                functionTab.classList.add("active");
                functionDetail.classList.add("active", "show");
                reasonTab.classList.remove("active");
                reasonDetail.classList.remove("active", "show");                
            }
            else if (id == "Reason")
            {
                functionTab.classList.remove("active");
                functionDetail.classList.remove("active", "show");
                reasonTab.classList.add("active");
                reasonDetail.classList.add("active", "show");
            }
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updPanel" runat="server">        
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("MANAGE_FUNCTION_AUTHORIZATION") %></h3>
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
                                    <asp:ListBox ID="lstADGroup" onchange="ShowProgress()" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstADGroup_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <div class="row form-group">
                                                <nav>
                                                    <div class="nav nav-tabs" id="nav-tab" role="tablist">
                                                        <a class="nav-item nav-link" id="nav-function-tab" data-toggle="tab" href="#nav-function" role="tab" aria-controls="nav-home" onclick="SetActiveMenu('Function');" aria-selected="true"><%= Localize("FUNCTION_DETAIL") %></a>
                                                        <a class="nav-item nav-link" id="nav-reasons-tab" data-toggle="tab" href="#nav-reasons" role="tab" aria-controls="nav-reasons" aria-selected="false" onclick="SetActiveMenu('Reason');"><%= Localize("CONFIGURE_REASON") %></a>
                                                    </div>
                                                </nav>
                                            </div>
                                            <div class="card-body" style="min-height: 480px;">
                                                <div class="tab-content" id="nav-tabContent">
                                                    <div class="tab-pane fade show" id="nav-function" role="tabpanel" aria-labelledby="nav-function-tab">
                                                        <asp:Panel ID="pnlBucketDetail" runat="server">

                                                            <asp:Panel ID="pnlFunctionAuth" runat="server">
                                                                <div class="row">
                                                                    <div class="form-group col-2 col-md-3">
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <span><%= Localize("REQUIRED") %></span>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2">
                                                                        <span><%= Localize("VISIBLE") %></span>
                                                                    </div>
                                                                    <div class="form-group col-3 col-md-3">
                                                                        <asp:Label ID="lblSecUserAuth" runat="server" Visible="false" Text="<%$Resources:SecondaryUserAuthorization %>"></asp:Label>
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-2 col-md-3">
                                                                        <span><%= Localize("PWD") %></span>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                                        <asp:CheckBox ID="chkRequirePassword" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check">
                                                                        <asp:CheckBox ID="chkShowPassword" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check">
                                                                        <asp:CheckBox ID="chkSecUserAuth" runat="server" Visible="false" AutoPostBack="True" OnCheckedChanged="chkSecUserAuth_CheckedChanged" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-2 col-md-3">
                                                                        <span><%= Globalize("Reason") %></span>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                                        <asp:CheckBox ID="chkRequireReason" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check">
                                                                        <asp:CheckBox ID="chkShowReason" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-2 col-md-3">
                                                                        <span><%= Globalize("Reason") %></span>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                                        <asp:CheckBox ID="chkRequireComment" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check">
                                                                        <asp:CheckBox ID="chkShowComment" runat="server" OnCheckedChanged="checkbox_CheckedChanged" AutoPostBack="true" />
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="form-group col-2 col-md-3">
                                                                        <asp:Label ID="lblPlayerPIN" runat="server" Text="Player PIN" Visible="false"></asp:Label>
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check ml-3">
                                                                        <asp:CheckBox ID="chkRequirePlayerPIN" runat="server" Visible="false" />
                                                                    </div>
                                                                    <div class="form-group col-2 col-md-2 form-check">
                                                                        <asp:CheckBox ID="chkShowPlayerPIN" runat="server" Visible="false" />
                                                                    </div>
                                                                </div>
                                                            </asp:Panel>

                                                        </asp:Panel>
                                                    </div>
                                                    <div class="tab-pane fade" id="nav-reasons" role="tabpanel" aria-labelledby="nav-reasons-tab">
                                                        <div class="row p-1">
                                                            <div class="col">
                                                                <asp:Label ID="lblFunctionAuthName" runat="server" Text="Function" Width="100%" />
                                                            </div>
                                                            <div class="col">
                                                                <asp:TextBox ID="txtFunctionAuthName" runat="server" CssClass="form-control form-control-sm" MaxLength="50" Enabled="false" />
                                                            </div>
                                                        </div>

                                                        <div class="row p-1">
                                                            <div class="col">
                                                                <asp:Label ID="lblReason" runat="server" Text="Reason" Width="100%" />
                                                            </div>
                                                            <div class="col">
                                                                <asp:TextBox ID="txtReason" runat="server" CssClass="form-control form-control-sm" MaxLength="255" ToolTip="Max Length Allowed, 255 characters." />
                                                            </div>
                                                        </div>
                                                        <div class="row p-1 justify-content-end">
                                                            <div class="col-4 text-right">
                                                                <asp:Button type="submit" ID="btnAddReasons" runat="server" ToolTip="Add" Text="Add" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnAddReasons_Click" />
                                                            </div>
                                                        </div>
                                                        <div class="row p-1 m-3">
                                                            <div class="col GoLeft">
                                                                <uc1:uc_CustomGridview ID="uc_CustomGridview1" runat="server" OnPageIndexChanging="uc_CustomGridview1_OnPageIndexChanging" OnCheckBoxClick="uc_CustomGridview1_CheckBoxClick"  OnRowDataBound="uc_CustomGridview1_RowDataBound" ActionVisible="false" CheckBoxVisible="true" OnCheckedChanged="chkActive_CheckedChanged" OnSelectedIndexChanged="uc_CustomGridview1_SelectedIndexChanged" />
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row justify-content-center">
                                                        <div class="col-1 align-self-center">
                                                            <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                                <span class="sr-only"></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-12 col-md-12 text-center">
                                                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary m-1" OnClick="btnCancel_Click" />
                                            <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            <%= Globalize("Save") %>
                                        </button>
                                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();ShowLoadButton();" OnClick="btnSave_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
            <asp:HiddenField ID="hidADGroupID" runat="server" />
            <asp:HiddenField ID="hdnActiveMenu" Value="Function" runat="server" />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
