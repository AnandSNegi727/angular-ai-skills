<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroupPatrons.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroupPatrons" %>

<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <link href="CSS/manage-group.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row grp-ptrn">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("MANAGE_GROUP_PATRONS") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <em class="fas fa-expand"></em>
                        </button>
                    </div>
                </div>

                <asp:Panel ID="pnlManageGroupPatrons" runat="server">
                    <div class="card-body" id="expandCard">
                        <div class="row">
                            <div class="col-12 col-md-12s">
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
                                    <div class="card-body m-1">
                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblGroupName" runat="server" Text='<%$Resources:GROUP_NAME %>'></asp:Label>
                                                <asp:TextBox ID="txtGroupName" CssClass="form-control form-control-sm disabled" runat="server" Enabled="false" />
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <asp:Label ID="lblGroupType" runat="server" Text='<%$Resources:GROUP_TYPE %>'></asp:Label>
                                                <asp:TextBox ID="txtGroupType" CssClass="form-control form-control-sm" runat="server" Enabled="false" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <div class="card">
                                                    <div class="card-body" style="height: 300px">
                                                        <div class="row form-group ">
                                                            <div class="col col-md">
                                                                <span class="font-weight-bold"><%= Localize("ADD_PLAYERS") %></span>
                                                            </div>
                                                        </div>

                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <asp:RadioButtonList runat="server" ID="rblActionType" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblActionType_SelectedIndexChanged">
                                                                    <asp:ListItem Value="1" Selected="True" class="mr-3"><span class="mr-3">Add/Append to List</span></asp:ListItem>
                                                                    <asp:ListItem Value="2"><spans class="mr-3">Add Player</spans></asp:ListItem>
                                                                    <asp:ListItem Value="3"><spans class="mr-3">Remove Player</spans></asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </div>                                                            
                                                        </div>

                                                        <div class="row form-group" id="divUploadList" runat="server">

                                                            <div class="col-9 col-md-9 ml-1">
                                                                <asp:FileUpload runat="server" CssClass="custom-file-input" ID="uploadPatronFile" accept=".xls,.xlsx,.csv" onchange="ValidateFileExtension(this.value);" />
                                                                <label class="custom-file-label" for="uploadPatronFile" data-browse="Browse">Choose file</label>
                                                            </div>
                                                            <div class="col-2 col-md-2 text-right">
                                                                <asp:LinkButton runat="server" ID="lbDownloadSampleXls" class="btn h-auto w-auto pull-right pt-1" ToolTip='<%$Resources:DOWNLOAD_SAMPLE_LIST %>' OnClick="LbDownloadSampleXls_Click">
                                                                            <em class="fa fa-2x fa-download text-primary"></em>
                                                                </asp:LinkButton>
                                                            </div>

                                                        </div>
                                                        
                                                        <asp:UpdatePanel ID="updTotalPatron" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="row form-group mt-2" id="divAddAndRemovePlayer" runat="server">
                                                                    <div class="col-6 col-md-6">
                                                                        <span><%= Localize("ADD_REMOVE_PLAYER") %></span>
                                                                    </div>
                                                                    <div class="col-6 col-md-6 ">
                                                                        <asp:TextBox ID="txtPlayer" CssClass="form-control form-control-sm" runat="server" placeholder="<%$Resources:Global, PlayerID %>" />
                                                                    </div>
                                                                    
                                                                </div>
                                                                <div class="row form-group">
                                                                    <div class="offset-6 col-6 col-md-6">
                                                                        <asp:CheckBox runat="server" ID="chkRedeemer" Text='<%$Resources:REDEEMER %>' CssClass="mr-2" />
                                                                        <asp:CheckBox runat="server" ID="chkEarner" Text='<%$Resources:EARNER %>' CssClass="mr-2" />
                                                                    </div>
                                                                </div>
                                                                <div class="row form-group">
                                                                    <div class="col-6 col-md-6">
                                                                        <span><%= Localize("TOTAL_PLAYERS") %></span>
                                                                    </div>
                                                                    <div class="col-6 col-md-6">
                                                                        <asp:TextBox ID="txtTotalPatrons" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                    </div>
                                                                </div>
                                                                 <div class="row form-group">
                                                                    <div class="col-6 col-md-6">
                                                                        <span>Active Players</span>
                                                                    </div>
                                                                    <div class="col-6 col-md-6">
                                                                        <asp:TextBox ID="txtActivePatrons" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>

                                                        <div class="row form-group">
                                                            <div class="col ml-2 text-right">
                                                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                                <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>

                                            <asp:UpdatePanel ID="updEarnerRedeemer" runat="server" UpdateMode="Conditional" class="col-6 col-md-6">
                                                <ContentTemplate>
                                                    <div class="card">
                                                        <div class="card-body" style="height: 300px">
                                                            <div class="row from-group form-group" id="divSetAllPlayer" runat="server">
                                                                <div class="col-6 col-md-6">
                                                                    <span class="font-weight-bold"><%=Localize("SET_ALL_PLAYER_AS") %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <asp:DropDownList ID="ddlPlayerAction" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlPlayerAction_SelectedIndexChanged">
                                                                        <asp:ListItem Text="Select" Value="0" />
                                                                        <asp:ListItem Text="Earner" Value="1" />
                                                                        <asp:ListItem Text="Redeemer" Value="2" />
                                                                        <asp:ListItem Text="Earner & Redeemer" Value="3" />
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>


                                                            <div class="form-group row">
                                                                <div class="col-6 col-md-6">
                                                                    <span><%=Localize("TOTAL_EARNERS") %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <asp:TextBox ID="txtTotalEarners" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                </div>
                                                            </div>

                                                            <div class="form-group row">
                                                                <div class="col-6 col-md-6">
                                                                    <span><%= Localize("TOTAL_REDEEMERS") %></span>
                                                                </div>
                                                                <div class="col-6 col-md-6">
                                                                    <asp:TextBox ID="txtTotalRedeemers" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                                <Triggers>
                                                </Triggers>
                                            </asp:UpdatePanel>
                                        </div>


                                        <asp:UpdatePanel ID="updMessage" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="col col-md text-center">
                                                        <asp:Label ID="lblErrorMsg" runat="server" />
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>


                                    </div>


                                    <div class="card-footer text-right">
                                        <asp:LinkButton ID="LnkDownloadErros" runat="server" CssClass="btn btn-sm btn-danger" OnClick="LnkDownloadErros_Click" Text='<%$Resources:DOWNLOAD_ERROR_RECORDS%>'></asp:LinkButton>
                                        <asp:Button ID="btnClearList" runat="server" Text='<%$Resources:CLEAR_LIST%>' CssClass="btn btn-sm btn-danger" OnClick="btnClearList_Click" />
                                        <asp:Button ID="btnViewList" runat="server" Text='<%$Resources:VIEW_LIST%>' CssClass="btn btn-sm btn-primary" OnClick="btnViewList_Click" />                                                                                
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

            </div>
        </div>
    </div>


    <div id="PatronViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title"><%= Localize("LBL_MANAGE_GROUP") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%= Localize("MSG_WARNING") %> </span>
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClientClick="return HideWarningModalPatron();" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="<%$Resources:Global, OK %>" CssClass="btn btn-sm btn-info" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>

    <script type="text/javascript">

        function BrowseFile() {
            $('#<%=uploadPatronFile.ClientID%>').on('change', function () {
                var fileName = $(this).val();
                var fileTitle = fileName;
                if (fileName != '' && fileName.length > 100) {
                    fileTitle = fileName.substring(0, 100) + "...";
                }
                $(this).next('.custom-file-label').html(fileTitle).attr("title", fileName);
            });
        }

        $(document).ready(function () {
            BrowseFile();

            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                BrowseFile();
            }
        });

        function ValidateFileExtension(filePath) {
            var validFileName = filePath.split('\\').pop();
            var validExtension = validFileName.split('.').pop();
            if (validExtension.toUpperCase() != "XLSX" && validExtension.toUpperCase() != "XLS" && validExtension.toUpperCase() != "CSV") {
                $('#<%=lblErrorMsg.ClientID%>').html('Please select a valid .xlsx, .xls or .csv file.');
            }
        }

        function ShowWarningModalPatron() {
            $("#PatronViewWarningModal").modal({ backdrop: 'static', keyboard: false });
            return false;
        };

        function HideWarningModalPatron() {
            $('#PatronViewWarningModal').modal('hide');
            $('.modal-backdrop').hide();
        };

    </script>


</asp:Content>
