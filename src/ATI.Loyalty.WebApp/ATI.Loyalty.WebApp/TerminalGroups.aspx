<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="TerminalGroups.aspx.cs" Inherits="ATI.Loyalty.WebApp.TerminalGroups" %>

<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner-terminal-group");
            spinner.style.display = "block";
        }
        function CancelMessagePopup() {
            $('#dvSuccessCommonModalPopup').modal('hide');
        }

        function ShowAlertModalPopup(type, title, msg) {
            $("#dvSuccessCommonModalPopup .modal-title").html(title);
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function AutoClose() {
            setInterval(function () { CancelMessagePopup(); }, 5000);
        }

        $(document).ready(function () {
            $("body").on("click", ".btnClose", function (e) {
                window.location.reload();
            });
        });


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("ScreenHeader") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col col-md">
                            <ul class="nav nav-pills pb-2">
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnTerminals" runat="server" CssClass="nav-link" Text="<%$Resources:RevenueCenterButtonText %>" ToolTip="<%$Resources:RevenueCenterButtonText %>" OnClick="imgBtn_OnClick" />
                                </li>
                                <li class="nav-item">
                                    <asp:LinkButton ID="btnTerminalGroups" runat="server" CssClass="nav-link active" Text="<%$Resources:RevenueCenterGroupButtonText %>" ToolTip="<%$Resources:RevenueCenterGroupButtonText %>" OnClick="imgBtn_OnClick" />
                                </li>
                            </ul>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col col-md">
                            <div class="card">
                                <div class="card-body">
                                    <div class="row">
                                        <div class=" col-3 col-md-3">
                                            <asp:Panel ID="pnlTerminalGroupList" runat="server" DefaultButton="btnApplyFilter">

                                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm mb-2" placeholder="Search"></asp:TextBox>
                                                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="<%$Resources:ApplyFilterText %>"
                                                    ToolTip="<%$Resources:ApplyFilterText %>" OnClick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png"
                                                    Style="margin-left: 5px; display: none;" />

                                                <asp:DropDownList runat="server" ID="ddlStatus" AutoPostBack="true" CssClass="form-control form-control-sm mb-2" onchange="ShowProgress();" OnSelectedIndexChanged="DdlStatus_SelectedIndexChanged">
                                                    <asp:ListItem Text="<%$Resources:AllSelection %>" Value="All" />
                                                    <asp:ListItem Text="<%$Resources:ActiveSelection %>" Value="Active" />
                                                    <asp:ListItem Text="<%$Resources:InactiveSelection %>" Value="Inactive" />
                                                </asp:DropDownList>

                                                <asp:Label ID="Label4" runat="server" Text="<%$Resources:PropertyText %>"></asp:Label>
                                                <asp:DropDownList ID="ddlPropertyFilter" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" onchange="ShowProgress();" OnSelectedIndexChanged="ddlPropertyFilter_SelectedIndexChanged">
                                                </asp:DropDownList>

                                                <asp:ListBox ID="lstBaseTerminalGroup" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True" Style="height: 250px;" onchange="ShowProgress();" OnSelectedIndexChanged="lstBaseTerminalGroup_SelectedIndexChanged"></asp:ListBox>

                                            </asp:Panel>

                                        </div>
                                        <div class=" col-9 col-md-9">
                                            <div class="card">
                                                <div class="card-header">
                                                    <h3 class="card-title"><%= Localize("CardTitle") %></h3>
                                                    <div class="card-tools">
                                                        <asp:LinkButton ID="btnAddTerminalGroup" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:AddGroupText %>" OnClientClick="ShowProgress();" OnClick="btnAddTerminalGroup_Click">
                                <i class="fa fa-plus"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="card-body">
                                                    <asp:Panel ID="pnlBaseTerminalDetail" runat="server">
                                                        <asp:Panel ID="pnlConfiguration" runat="server">
                                                            <div class="row p-1 justify-content-center">
                                                                <div class="col-1 align-self-center">
                                                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner-terminal-group" role="status">
                                                                        <span class="sr-only"></span>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="row p-1 justify-content-center">
                                                                <div class="col-1 align-self-center">
                                                                </div>
                                                            </div>
                                                            <div class="row form-group">
                                                                <div class="col-4 col-md-4">
                                                                    <asp:Label ID="lblGroupName" runat="server" Text="<%$Resources:GroupNameLabelText %>"></asp:Label>
                                                                    <asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>

                                                                </div>
                                                                <div class="col-1 col-md-1">
                                                                </div>
                                                                <div class="col-4 col-md-4">
                                                                    <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PropertyLabelText %>"></asp:Label>
                                                                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="True" onchange="ShowProgress();" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                                                    </asp:DropDownList>

                                                                </div>
                                                                <div class="col col-md mt-3">
                                                                    <div class="form-check">
                                                                        <asp:CheckBox ID="chkActive" Text="<%$Resources:ActiveSelection %>" runat="server" />
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="row form-group">
                                                                <div class="col-4 col-md-4">
                                                                    <asp:Label ID="Label2" Text="<%$Resources:NotIncludedLabel %>" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtNotIncludedSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search"></asp:TextBox>
                                                                    <asp:ImageButton ID="btnNotIncludedSearch" Style="display: none" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludedSearch_Click" />

                                                                    <asp:ListBox ID="lstLocation1" runat="server" Style="height: 160px;" CssClass="form-control form-control-sm border-top-0" DataTextField="LoyaltyID" DataValueField="TerminalID" SelectionMode="Multiple"></asp:ListBox>

                                                                </div>
                                                                <div class="col-1 col-md-1 text-center pt-4">
                                                                    <div class="row">
                                                                        <div class="col">
                                                                            <asp:LinkButton runat="server" ID="btnAddOne1" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnAddOne_Click">
                                                                                <i class="fas fa-2x fa-angle-right text-info"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>

                                                                    <div class="row">
                                                                        <div class="col">
                                                                            <asp:LinkButton runat="server" ID="btnAddAll1" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnAddAll_Click">
                                                                                <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>

                                                                    <div class="row">
                                                                        <div class="col">
                                                                            <asp:LinkButton runat="server" ID="btnRemoveAll1" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnRemoveAll_Click">
                                                                                <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>

                                                                    <div class="row">
                                                                        <div class="col">
                                                                            <asp:LinkButton runat="server" ID="btnRemoveOne1" class="btn h-auto w-auto" OnClientClick="ShowProgress();" OnClick="btnRemoveOne_Click">
                                                                                <i class="fas fa-2x fa-angle-left text-info"></i>
                                                                            </asp:LinkButton>
                                                                        </div>
                                                                    </div>
                                                                </div>
                                                                <div class="col-4 col-md-4">
                                                                    <asp:Label ID="Label5" Text="<%$Resources:IncludedLabel %>" runat="server"></asp:Label>
                                                                    <asp:TextBox ID="txtIncludeRoleSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search"></asp:TextBox>
                                                                    <asp:ImageButton ID="btnIncludedSearch" Style="display: none;" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnIncludedSearch_Click" />

                                                                    <asp:ListBox ID="lstLocation2" runat="server" Style="height: 160px;" CssClass="form-control form-control-sm border-top-0" DataTextField="LoyaltyID" DataValueField="TerminalID" SelectionMode="Multiple"></asp:ListBox>
                                                                </div>
                                                            </div>


                                                        </asp:Panel>

                                                        <div class="row pt-3 justify-content-center">
                                                            <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="successmessage">
                                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                                <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </div>

                                                        <div class="row pt-3 justify-content-center">
                                                            <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </asp:Panel>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CancelButtonText %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="<%$Resources:SaveButtonText %>" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnSave_Click" />
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <uc1:ucMessage ID="ucAlert" runat="server" />

    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hidGroupName" runat="server" />
    <asp:HiddenField ID="hidbtnAdd" runat="server" />
    <uc:Message runat="server" ID="CommonPopup" OnCancel="CommonPopup_Cancel" Visible="false" />

</asp:Content>
