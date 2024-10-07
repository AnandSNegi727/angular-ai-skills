<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="DcompBucketConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.DcompBucketConfiguration" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function SearchList() {
            var selection = document.getElementById('<%= lstPitBucket.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            var $el = $(selection);
            if (!$el.data("options")) {
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

        $(document).ready(function () {
            SearchList();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                SearchList();
            }
        });

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%=Localize("PitBucketHeader") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-3">
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="<%$Resources:Global, All %>" Value="All"></asp:ListItem>
                                        <asp:ListItem Text="<%$Resources:Global, Active %>" Value="Active" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="<%$Resources:Global, InActive %>" Value="Inactive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="<%$Resources:Global, Search %>"
                                        CssClass="form-control form-control-sm"></asp:TextBox>
                                    <asp:ListBox ID="lstPitBucket" runat="server" onchange="ShowProgress()" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 492px; border-top: none;" OnSelectedIndexChanged="lstPitBucket_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills ml-auto p-2">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnManageADTRanges" runat="server" CssClass="nav-link" Text="<%$Resources:AdtRangeGroup %>" OnClick="btnManageADTRanges_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnPitConfiguration" runat="server" CssClass="nav-link active" Text="<%$Resources:PitTabName %>" OnClick="btnPitConfiguration_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnMatrix" runat="server" CssClass="nav-link" Text="<%$Resources:ManageMatrix %>" OnClick="btnMatrix_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnConfiguration" runat="server" CssClass="nav-link" Text="<%$Resources:ManageConfiguration %>" OnClick="btnConfiguration_Click" />
                                                </li>
                                            </ul>

                                        </div>

                                        <div class="card-body" style="min-height: 425px;">
                                            <div class="row p-1 justify-content-center">
                                                <div class="col-1 align-self-center">
                                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                        <span class="sr-only">Loading...</span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblAdtRangeGroup" runat="server" Text="<%$Resources:AdtRangeGroup%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:DropDownList ID="ddlAdtRangeGroup" runat="server" CssClass="form-control form-control-sm searchable" Width="100%">
                                                        <asp:ListItem Value="0" Text="<%$Resources:Global, SelectOption%>"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblCalculationBasis" runat="server" Text="<%$Resources:CalculationBasis%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:RadioButtonList runat="server" ID="rblCalculationBasis" CssClass="mb-1">
                                                        <asp:ListItem Text="<%$Resources:Local%>" Value="L"></asp:ListItem>
                                                        <asp:ListItem Text="<%$Resources:Regional%>" Value="R"></asp:ListItem>
                                                        <asp:ListItem Text="<%$Resources:Global%>" Value="G"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblCalculationType" runat="server" Text="<%$Resources:CalculationType%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:RadioButtonList runat="server" ID="rbCalculationType" CssClass="mb-1">
                                                        <asp:ListItem Text="<%$Resources:Standard%>" Value="S"></asp:ListItem>
                                                        <asp:ListItem Text="<%$Resources:Average%>" Value="A"></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>

                                            <div class="row pt-3 justify-content-center">
                                                <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="successmessage">
                                                    <a href="#" class="close text-white" data-dismiss="alert" aria-label="close">&times;</a>
                                                    <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row pt-3 justify-content-center">
                                                <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                    <a href="#" class="close text-white" data-dismiss="alert" aria-label="close">&times;</a>
                                                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClientClick="ShowProgress();" OnClick="btnCancel_Click"/>
                                            <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnSave_Click"/>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
