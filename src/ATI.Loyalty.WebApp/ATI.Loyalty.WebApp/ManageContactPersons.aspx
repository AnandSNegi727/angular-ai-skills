<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageContactPersons.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageContactPersons" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc2" %>
<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>


<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
     <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />    
    <script type="text/javascript" src="Themes/plugins/inputmask/jquery.inputmask.min.js"></script>
    <script type="text/javascript">
        
        function OnCheckChanged(checkBox) {
            var id = checkBox.children[0].id;
            $('#' + id).closest("tr").find("[id*=lnkActive]")[0].click();
            ShowProgress();
        }
        function ShowModal(title) {
            $("#AddContactPersonPopUp .modal-title").html(title);
            $("#AddContactPersonPopUp").modal({ backdrop: 'static', keyboard: false });      
            SetInputMask();
        }

        function HideModal() {
            $('#AddContactPersonPopUp').modal('hide');
        }
        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }       

        function SetInputMask() {
            var phones = [{ "mask": "(###) ###-####" }];
            $('#<%=txtPhone.ClientID%>').inputmask({
                mask: phones,
                greedy: false,
                definitions: { '#': { validator: "[0-9]", cardinality: 1 } }
            });
        }        

    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Contact Person</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updContactPersonDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageContactPerson" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-12 col-md-12">
                                                        <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                    </div>
                                                    <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <div class="row">
                                                    <div class="col-11 col-md-11">
                                                        <asp:Label ID="lblContactPerson" Text="<%$Resources:INDIVIDUAL %>" Font-Bold="true" runat="server"></asp:Label>
                                                    </div>
                                                    <div class="col-1 col-md-1" style="margin-top: 5px; position: relative; text-align: right;">
                                                        <asp:LinkButton ID="btnAddContactPerson" runat="server" CssClass="btn bg-info" ToolTip="<%$Resources:ADD_POINT_OF_CONTACT %>" OnClick="btnAddContactPerson_Click">
                                                            <i class="fa fa-plus"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="row p-2">

                                                    <div id="dvGrid" class="table-responsive p-0 gridview">
                                                        <uc2:uc_CustomGridview ID="GroupContactsGrid" runat="server" OnRowDataBound="uc_CustomGridview1_RowDataBound" OnSelectedIndexChanged="uc_CustomGridview1_SelectedIndexChanged" OnlnkDownloadClick="GroupContactsGrid_lnkDownloadClick" OnDeleting="uc_CustomGridview1_Deleting" ActionText="Delete" ActionCss="btn btn-danger" DownloadVisible="true" DownloadFileName="GroupPointOfContact.xls"/>
                                                    </div>

                                                </div>
                                            </div>
                                            <div class="card-footer text-right">
                                            </div>

                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-col-12 col-12-md">
                                        <asp:Label ID="lblErrorMainMessage" runat="server"></asp:Label>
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
    <div class="bootstrap-iso">
        <div class="container-fluid">
            <%--Modal for View Detail button DComp modal-dialog-scrollable--%>

            <div id="AddContactPersonPopUp" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="upAddContactPersonPopUp" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <asp:Panel ID="pnlAddUpdateContact" runat="server" CssClass="pnlEUniversalLimits">
                                        <div class="row">
                                            <div class="col-md-6 col-sm-6 text-left">
                                                <div class="form-group">
                                                    <asp:Label ID="lblOrganisation" runat="server" Text="<%$Resources:INDIVIDUAL %>" Font-Bold="true"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:Label ID="lblContactName" runat="server" Text="<%$Resources:NAME %>"></asp:Label>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:TextBox ID="txtContactName" MaxLength="100"  CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:Label ID="lblEmail" runat="server" Text="<%$Resources:EMAIL %>"></asp:Label>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:TextBox ID="txtEmail"  MaxLength="100" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:Label ID="lblPhone" runat="server" Text="<%$Resources:PHONE_NUMBER %>"></asp:Label>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:TextBox ID="txtPhone" MaxLength="14" CssClass="form-control form-control-sm" runat="server"  ></asp:TextBox>
                                            </div>
                                            <div class="col-md-1 col-sm-1 ml-5">
                                                <asp:Label ID="lblExt" runat="server" Text="<%$Resources:EXT %>"></asp:Label>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:TextBox ID="txExt"  MaxLength="6" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:Label ID="lblContactType" runat="server" Text="<%$Resources:PHONE_TYPE %>"></asp:Label>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <asp:DropDownList ID="ddlContactType"  CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                        </div>

                                        <div class="row p-1">
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-right">
                                                <asp:Button ID="btnCancel" Text="<%$Resources:CANCEL %>" runat="server" OnClick="btnCancel_Click"  CssClass="btn btn-sm btn-secondary" Width="125px"/>
                                            </div>
                                            <div class="col-md-3 col-sm-3">
                                                     <asp:Button ID="btnAddUpdate" Style="margin-left:20px;" OnClick="btnAddUpdate_Click" CssClass="btn btn-sm btn-info" Width="150px" Text="<%$Resources:ADD_UPDATE %>" runat="server"></asp:Button>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlAllContactsAvailable" runat="server" CssClass="pnlEUniversalLimits mt-2">
                                        <div class="row">
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <div class="form-group">
                                                    <asp:Label ID="lblSearchContact" runat="server" Text="<%$Resources:NAME %>"></asp:Label>
                                                    <asp:TextBox ID="txtSearchContact" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <div class="form-group">
                                                    <asp:Label ID="lblSearchEmail" runat="server" Text="<%$Resources:EMAIL %>"></asp:Label>
                                                    <asp:TextBox ID="txtSearchEmail" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <div class="form-group">
                                                    <asp:Label ID="lblSearchPhone" runat="server" Text="<%$Resources:PHONE_NUMBER %>"></asp:Label>
                                                    <asp:TextBox ID="txtSearchPhone" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-md-3 col-sm-3">
                                                <div class="form-group">
                                                    <asp:Label ID="Label2" runat="server" Text=""></asp:Label>
                                                    <asp:Button ID="btnSearch" OnClick="btnSearch_Click" Style="margin-top: 20px;" Width="150px" Text="<%$Resources:SEARCH %>" CssClass="btn btn-sm btn-info m-3" runat="server"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-col-12 text-left">
                                                <div id="dvSearchGrid" class="p-1">
                                                    <uc2:uc_CustomGridview ID="SearchContactGrid" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" PageSize="5" OnlnkDownloadClick="SearchContactGrid_lnkDownloadClick" OnCheckBoxClick="SearchContactGrid_CheckBoxClick" OnSelectedIndexChanged="SearchContactGrid_SelectedIndexChanged" OnRowDataBound="SearchContactGrid_RowDataBound" runat="server" ActionVisible="false" PositiveActionVisible="false" NegativeActionVisible="false" CheckBoxVisible="true" OnPageIndexChanged="SearchContactGrid_PageIndexChanged" OnPageIndexChanging="SearchContactGrid_PageIndexChanging" OnCheckedChanged="chkActive_CheckedChanged" DownloadVisible="true" DownloadFileName="PointOfContact.xls" />
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                            </div>
                                            <div class="col-md-3 col-sm-3 text-left">
                                                <div class="form-group">
                                                    <asp:Label ID="Label5" runat="server" Text=""></asp:Label>
                                                    <asp:Button ID="btnSelect" OnClick="btnSelect_Click" Style="margin-top: 20px;" Width="150px" Text="<%$Resources:SELECT %>" CssClass="btn btn-sm btn-info m-3" runat="server"></asp:Button>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12 col-sm-12">
                                                <asp:Label ID="lblErrorMessage" ForeColor="Red" runat="server" ></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hdnRowIndex" runat="server" />
</asp:Content>

