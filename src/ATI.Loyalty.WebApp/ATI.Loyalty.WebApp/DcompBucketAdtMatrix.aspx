<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="DcompBucketAdtMatrix.aspx.cs" Inherits="ATI.Loyalty.WebApp.DcompBucketAdtMatrix" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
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

        $(document).on('change', '#<%= chkConfigureByTier.ClientID %>', function () {
            ShowProgress();
        });

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function ShowPopUpProgress() {
            var spinner = document.getElementById("popup-spinner");
            spinner.style.display = "block";
        }

        function ShowCopyMatrixPopUp() {
            $("#dvCopyMatrix .modal-title").html('<%= Localize("CopyMatrix")%>');
            $("#dvCopyMatrix").modal({ backdrop: 'static', keyboard: false });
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
                            <h3 class="card-title"><%=Localize("ManageMatrix") %></h3>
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
                                                    <asp:LinkButton ID="btnPitConfiguration" runat="server" CssClass="nav-link" Text="<%$Resources:PitBucketHeader %>" OnClick="btnPitConfiguration_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnMatrix" runat="server" CssClass="nav-link active" Text="<%$Resources:ManageMatrix %>" OnClick="btnMatrix_Click" />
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
                                                <div class="col text-right">
                                                    <asp:CheckBox ID="chkConfigureByTier" runat="server" Text="<%$Resources: ConfigureByTier%>" Width="100%" OnCheckedChanged="chkConfigureByTier_CheckedChanged" AutoPostBack="true" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:Global, Property%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" ID="ddlProperty" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row p-1" runat="server" id="dvTier">
                                                <div class="col">
                                                    <asp:Label ID="lblTier" runat="server" Text="<%$Resources: Tier%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" ID="ddlTier" OnSelectedIndexChanged="ddlTier_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblAdtRangeName" runat="server" Text="<%$Resources: AdtRange%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" ID="ddlAdtRangeName" OnSelectedIndexChanged="ddlAdtRange_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblSlotActual" runat="server" Text="<%$Resources:SlotActual%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtSlotActual" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblSlotTheo" runat="server" Text="<%$Resources:SlotTheo%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtSlotTheo" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblTableActual" runat="server" Text="<%$Resources:TableActual%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtTableActual" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblTableTheo" runat="server" Text="<%$Resources:TableTheo%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtTableTheo" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblOtherActual" runat="server" Text="<%$Resources:OtherActual%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtOtherActual" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col">
                                                    <asp:Label ID="lblOtherTheo" runat="server" Text="<%$Resources:OtherTheo%>" Width="100%" />
                                                </div>
                                                <div class="col">
                                                    <asp:TextBox ID="txtOtherTheo" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                                </div>
                                            </div>

                                            <div class="row p-1 justify-content-end">
                                                <div class="col-4 text-right">
                                                    <asp:Button type="submit" ID="btnCopyMatrix" runat="server" Text="<%$Resources:CopyMatrix%>" CssClass="btn btn-sm btn-info" OnClientClick="ShowPopUpProgress();ShowCopyMatrixPopUp();" OnClick="btnCopyMatrix_Click" />
                                                    <asp:Button type="submit" ID="btnAddLimits" runat="server" Text="<%$Resources:AddOrUpdate%>" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnAddLimits_Click" />
                                                </div>
                                            </div>

                                            <div class="row p-1">
                                                <div class="col GoLeft">
                                                    <uc1:uc_CustomGridview ID="ucAdtMatrixGrid" runat="server" OnSelectedIndexChanged="ucAdtMatrixGrid_SelectedIndexChanged" OnPageIndexChanging="ucAdtMatrixGrid_PageIndexChanging" OnDeleting="ucAdtMatrixGrid_Deleting" OnRowDataBound="ucAdtMatrixGrid_RowDataBound" ActionCss="btn btn-danger" PageSize="6" ActionText="<%$Resources:ActionText%>" />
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
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClientClick="ShowProgress();" OnClick="btnCancel_Click" />
                                            <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();" OnClick="btnSave_Click" />
                                        </div>
                                    </div>
                                    <asp:HiddenField ID="hdnRowIndex" runat="server" />
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div id="dvCopyMatrix" class="modal fade" role="dialog">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upCopyMatrix" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body p-2">
                            <div class="row p-1 justify-content-center">
                                <div class="col-1 align-self-center">
                                    <div class="spinner-border text-info" style="display: none;" id="popup-spinner" role="status">
                                        <span class="sr-only">Loading...</span>
                                    </div>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col col-md">
                                    <label id="lblSourceBucket"><%= Localize("SourceBucket") %></label><label class="text-danger"><%=Globalize("Asterisk") %></label>
                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm" Width="100%" AutoPostBack="true" ID="ddlSourceBucket" OnSelectedIndexChanged="ddlSourceBucket_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col col-md">
                                    <label id="lblSourceProperty"><%= Localize("SourceProperty") %></label><label class="text-danger"><%=Globalize("Asterisk") %></label>
                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" Width="100%" ID="ddlSourceProperty">
                                    </asp:DropDownList>
                                </div>

                                <div class="col col-md" id="dvSourceTier" runat="server">
                                    <label id="lblSourceTier"><%= Localize("SourceTier") %></label>
                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" Width="100%" ID="ddlSourceTier">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col col-md">
                                    <label id="lblTargetBucket"><%= Localize("TargetBucket") %></label><label class="text-danger"><%=Globalize("Asterisk") %></label>
                                    <asp:DropDownList runat="server" Width="100%" CssClass="form-control form-control-sm" AutoPostBack="true" ID="ddlTargetBucket">
                                    </asp:DropDownList>
                                </div>

                                <div class="col col-md">
                                    <label id="lblTargetProperty"><%= Localize("TargetProperty") %></label><label class="text-danger"><%=Globalize("Asterisk") %></label>
                                    <asp:DropDownList runat="server" Width="100%" CssClass="form-control form-control-sm" AutoPostBack="true" ID="ddlTargetProperty">
                                    </asp:DropDownList>
                                </div>

                                <div class="col col-md" id="dvTargetTier" runat="server">
                                    <label id="lblTargetTier"><%= Localize("TargetTier") %></label>
                                    <asp:DropDownList runat="server" Width="100%" CssClass="form-control form-control-sm" AutoPostBack="true" ID="ddlTargetTier">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row pt-3 justify-content-center">
                                <div class="col-10 alert alert-info alert-dismissible" runat="server" visible="false" id="dvSuccess">
                                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                    <asp:Label ID="lblSuccess" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="row pt-3 justify-content-center">
                                <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="dvError">
                                    <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                    <asp:Label ID="lblError" runat="server"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <asp:Button ID="btnCancelMatrix" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" data-dismiss="modal" />
                            <asp:Button ID="btnUpdateTarget" runat="server" Text="<%$Resources:Copy %>" CssClass="btn btn-sm btn-info" OnClientClick="ShowPopUpProgress();" OnClick="btnUpdateTarget_Click" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" /> 
</asp:Content>
