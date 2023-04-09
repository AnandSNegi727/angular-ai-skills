<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroupPatrons.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroupPatrons" %>

<%@ Register Src="~/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript">

</script>
    <link href="CSS/manage-group.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row grp-ptrn">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Group Patrons</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updGroupPatronsDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageGroupPatrons" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row">
                                    <div class="col-12 col-md-12s">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-10 col-md-10">
                                                        <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                    </div>
                                                    <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <div class="row form-group">
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label ID="lblGroupName" runat="server" Text='Group Name'></asp:Label>
                                                        <asp:TextBox ID="txtGroupName" CssClass="form-control form-control-sm disabled" runat="server" Enabled="false" />
                                                    </div>
                                                    <div class="col-6 col-md-6">
                                                        <asp:Label ID="lblGroupType" runat="server" Text='Group Type'></asp:Label>
                                                        <asp:TextBox ID="txtGroupType" CssClass="form-control form-control-sm" runat="server" Enabled="false" />
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col-8 col-md-8">
                                                        <div class="card">
                                                            <div class="card-body" style="height: 250px">
                                                                <div class="row form-group ">
                                                                    <div class="col col-md">
                                                                        <span class="font-weight-bold">Add Players</span>
                                                                    </div>
                                                                </div>

                                                                <div class="row">
                                                                    <div class="col-9 col-md-9">
                                                                        <asp:RadioButtonList runat="server" ID="rblActionType" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rblActionType_SelectedIndexChanged">
                                                                            <asp:ListItem Value="1" Selected="True"><span class="mr-3">Add/Append to List</span></asp:ListItem>
                                                                            <asp:ListItem Value="2"><spans class="mr-3">Add Player</spans></asp:ListItem>
                                                                            <asp:ListItem Value="3"><spans class="mr-3">Remove Player</spans></asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                    <div class="col col-md">
                                                                    </div>
                                                                </div>

                                                                <div class="row form-group" id="divUploadList" runat="server">

                                                                    <div class="col-10 col-md-10 ml-2">
                                                                        <asp:FileUpload runat="server" CssClass="custom-file-input" ID="uploadPatronFile" accept=".xls,.xlsx,.csv" onchange='BrowseFile();' onchange="ValidateFileExtension(this.value);" accept=".xls,.xlsx,.csv" />
                                                                        <label class="custom-file-label" for="uploadPatronFile" data-browse="Browse">Choose file</label>
                                                                    </div>
                                                                    <div class="col-1 col-md-1">
                                                                        <asp:LinkButton runat="server" ID="lbDownloadSampleXls" class="btn h-auto w-auto pull-right pt-1" ToolTip="Download Sample List" OnClick="LbDownloadSampleXls_Click">
                                                                            <i class="fa fa-2x fa-download text-primary"></i>
                                                                        </asp:LinkButton>
                                                                    </div>

                                                                </div>

                                                                <div class="row form-group mt-2" id="divAddAndRemovePlayer" runat="server">
                                                                    <div class="col-3 col-md-3">
                                                                        <span>Add/Remove player</span>
                                                                    </div>
                                                                    <div class="col-4 col-md-4 ">
                                                                        <asp:TextBox ID="txtPlayer" CssClass="form-control form-control-sm" runat="server" placeholder="Player ID" />
                                                                    </div>
                                                                    <div class="col col-md">
                                                                        <asp:CheckBox runat="server" ID="chkRedeemer" Text="Redeemer" CssClass="mr-2" />
                                                                        <asp:CheckBox runat="server" ID="chkEarner" Text="Earner" CssClass="mr-2" />
                                                                    </div>
                                                                </div>

                                                                <div class="row form-group">
                                                                    <div class="col-3 col-md-3">
                                                                        <span>Total Players</span>
                                                                    </div>
                                                                    <div class="col-4 col-md-4">
                                                                        <asp:TextBox ID="txtTotalPatrons" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-4 col-md-4" id="divEarnerRedemerDetails" runat="server">
                                                        <div class="card">
                                                            <div class="card-body" style="height: 250px">
                                                                <div class="row from-group form-group" id="divSetAllPlayer" runat="server">
                                                                    <div class="col-4 col-md-4">
                                                                        <span class="font-weight-bold">Set All Player as</span>
                                                                    </div>
                                                                    <div class="col col-md">
                                                                        <asp:DropDownList ID="ddlPlayerAction" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlPlayerAction_SelectedIndexChanged">
                                                                            <asp:ListItem Text="Select" Value="0" />
                                                                            <asp:ListItem Text="Earner" Value="1" />
                                                                            <asp:ListItem Text="Redeemer" Value="2" />
                                                                            <asp:ListItem Text="Earner & Redeemer" Value="3" />
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                </div>


                                                                <div class="form-group row">
                                                                    <div class="col-4 col-md-4">
                                                                        <span>Total Earners</span>
                                                                    </div>
                                                                    <div class="col col-md">
                                                                        <asp:TextBox ID="txtTotalEarners" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                    </div>
                                                                </div>

                                                                <div class="form-group row">
                                                                    <div class="col-4 col-md-4">
                                                                        <span>Total Redeemers</span>
                                                                    </div>
                                                                    <div class="col col-md">
                                                                        <asp:TextBox ID="txtTotalRedeemers" CssClass="form-control form-control-sm" runat="server" Enabled="false" Text="0" />
                                                                    </div>
                                                                </div>

                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col col-md text-center">
                                                        <asp:Label ID="lblErrorMsg" runat="server" />
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:LinkButton ID="LnkDownloadErros" runat="server" CssClass="btn btn-sm btn-danger" OnClick="LnkDownloadErros_Click" Text="Download Error Records"></asp:LinkButton>
                                                <asp:Button ID="btnClearList" runat="server" Text="Clear List" CssClass="btn btn-sm btn-danger" OnClick="btnClearList_Click" />
                                                <asp:Button ID="btnViewList" runat="server" Text="View/Update List" CssClass="btn btn-sm btn-primary" OnClick="btnViewList_Click" />
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" />
                                                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                            </div>
                                        </div>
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
                    <Triggers>
                        <asp:PostBackTrigger ControlID="lbDownloadSampleXls" />
                    </Triggers>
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


    </script>


</asp:Content>
