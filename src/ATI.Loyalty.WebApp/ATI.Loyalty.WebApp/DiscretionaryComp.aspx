<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="DiscretionaryComp.aspx.cs" Inherits="ATI.Loyalty.WebApp.ADTRange" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagPrefix="uc1" TagName="ucMessage" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function SearchList() {
            var selection = document.getElementById('<%= lstADTLevel.ClientID %>');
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
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" CssClass="WFull">
    <asp:UpdatePanel runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%=Localize("AdtRangeGroup") %></h3>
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
                                    <asp:ListBox ID="lstADTLevel" runat="server" onchange="ShowProgress()" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 492px; border-top: none;" OnSelectedIndexChanged="lstADTLevel_SelectedIndexChanged"></asp:ListBox>
                                </div>
                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <div class="row form-group">
                                                <div class="col-10 col-md-10">
                                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                                        <li class="nav-item">
                                                            <asp:LinkButton ID="btnManageADTRanges" runat="server" CssClass="nav-link active" Text="<%$Resources:AdtRangeGroup %>" OnClick="btnManageADTRanges_Click" />
                                                        </li>
                                                        <li class="nav-item">
                                                            <asp:LinkButton ID="btnPitConfiguration" runat="server" CssClass="nav-link" Text="<%$Resources:PitBucketHeader %>" OnClick="btnPitConfiguration_Click" />
                                                        </li>
                                                        <li class="nav-item">
                                                            <asp:LinkButton ID="btnMatrix" runat="server" CssClass="nav-link" Text="<%$Resources:ManageMatrix %>" OnClick="btnMatrix_Click" />
                                                        </li>
                                                        <li class="nav-item">
                                                            <asp:LinkButton ID="btnConfiguration" runat="server" CssClass="nav-link" Text="<%$Resources:ManageConfiguration %>" OnClick="btnConfiguration_Click" />
                                                        </li>
                                                    </ul>
                                                </div>
                                                <div class="col-2 col-md-2 p-4 text-right">
                                                    <asp:LinkButton ID="btnAddADTLevel" OnClick="btnAddADTLevel_Click" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:AddADTLevel %>">
                                                        <i class="fa fa-plus"></i>     
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="card-body" style="min-height: 425px;">
                                            <div class="row justify-content-center">
                                                <div class="col-1 align-self-center">
                                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                        <span class="sr-only">Loading...</span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblADTRange" runat="server" Text="<%$Resources:AdtRangeGroup%>" Width="100%" />
                                                </div>
                                            </div>
                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:TextBox ID="txtADTRangeGroupName" runat="server" CssClass="form-control form-control-sm" MaxLength="50" />
                                                </div>
                                                <div class="col">
                                                    <div class="icheck-primary">
                                                        <asp:CheckBox ID="chkActive" runat="server" Text=" <%$Resources:Global, Active%>" />
                                                    </div>
                                                </div>
                                            </div>
                                            <hr>
                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblADTRangeName" runat="server" Text="<%$Resources:ADTRangeName%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtADTRangeName" runat="server" CssClass="form-control form-control-sm" MaxLength="50" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblADTRangeDescription" runat="server" Text="<%$Resources:ADTRangeDescription%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtADTRangeDescription" runat="server" CssClass="form-control form-control-sm" MaxLength="255" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblMinimumADT" runat="server" Text="<%$Resources:MinimumADT%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtMinimumADT" runat="server" CssClass="form-control form-control-sm" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblMaximumADT" runat="server" Text="<%$Resources:MaximumADT%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtMaximumADT" runat="server" CssClass="form-control form-control-sm" />
                                                </div>
                                            </div>
                                            <div class="row p-1 justify-content-end">
                                                <div class="col-4 text-right">
                                                    <asp:Button type="submit" ID="btnAddADTRange" runat="server" ToolTip="<%$Resources:AddToList%>" Text="<%$Resources:AddUpdate%>" CssClass="btn btn-sm btn-info" OnClick="btnAddADTRange_Click" OnClientClick="ShowProgress();" />
                                                </div>
                                            </div>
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
                                            <div class="row p-1">
                                                <div class="col GoLeft">
                                                    <uc1:ucMessage runat="server" ID="ucMessage" OnProceed="ucMessage_Proceed" />
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="col GoLeft">
                                                    <uc1:uc_CustomGridview ID="uc_CustomGridview1" runat="server" OnSelectedIndexChanged="uc_CustomGridview1_SelectedIndexChanged" OnPageIndexChanging="uc_CustomGridview1_OnPageIndexChanging" OnDeleting="uc_CustomGridview1_Deleting" OnRowDataBound="uc_CustomGridview1_RowDataBound" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" OnClientClick="ShowProgress();" />
                                        <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" OnClientClick="ShowProgress();" />
                                    </div>

                                    <asp:HiddenField ID="hdnAdtLevelId" runat="server" />
                                    <asp:HiddenField ID="hdnRowIndex" runat="server" />
                                    <asp:HiddenField ID="hdnAdtGroupId" runat="server" />
                                    <asp:HiddenField ID="hdnAdtGroupName" runat="server" />
                                    <asp:HiddenField ID="hidTabName" runat="server" />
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
