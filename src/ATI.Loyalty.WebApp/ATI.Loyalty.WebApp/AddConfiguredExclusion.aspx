<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="AddConfiguredExclusion.aspx.cs" Inherits="ATI.Loyalty.WebApp.AddConfiguredExclusion" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />

    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <style type="text/css">
        textarea {
            resize: none !important;
        }

        .day {
            background-image: none !important;
        }

        .dateStyle {
            margin-left: -1% !important;
        }

        .bootstrap-iso .text-left {
            text-align: left !important;
        }

        .multiselect-selected-text {
            font-size: .875rem !important;
        }
        .cal {
            background-color: #e9ecef;
            border: 1px solid #ced4da;
            border-radius: .25rem;
            margin-left : -28px !important;
            z-index : 100;
        }
        .text-left {
            text-align: left !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">
                        <asp:Label ID="lblConfigurableExclusion" runat="server" Text="<%$Resources:AddConfigurableExclusion %>"></asp:Label></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div id="dvContent" class="card-body">
                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <div class="card">
                                <asp:UpdatePanel runat="server" ID="upAddExclusion" UpdateMode="Conditional">
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnSuccessProceed" />
                                        <asp:PostBackTrigger ControlID="btnError" />
                                    </Triggers>
                                    <ContentTemplate>
                                        <div class="p-2">
                                            <div class="row align-items-center pt-3">
                                                <div class="col-6">
                                                    <asp:Label ID="lblExclusionPlanName" runat="server" Text="<%$Resources:ExclusionPlanType %>"></asp:Label>
                                                    <asp:HiddenField ID="hdnTimePeriod" runat="server" />
                                                    <asp:HiddenField ID="hdnTimeValue" runat="server" />
                                                    <asp:HiddenField ID="hdnDateEditPermission" runat="server" Value="1" />
                                                </div>
                                                <div class="col-6">
                                                    <asp:DropDownList runat="server" ID="ddlExclusionPlans" OnSelectedIndexChanged="ddlExclusionPlans_SelectedIndexChanged" CssClass="form-control form-control-sm" Width="100%" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col">
                                                    <asp:Label ID="lblExclusionPlanNames" runat="server" Text="<%$Resources:ExclusionPlanName %>"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:ListBox runat="server" ID="lstExclusionPlanNames" SelectionMode="Multiple" Height="100%" CssClass="border-0" Width="100%"></asp:ListBox>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-6">
                                                    <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:Global, Property %>"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtProperties" ReadOnly="true" TextMode="MultiLine" Width="100%" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-6">
                                                    <asp:Label ID="lblStartDate" runat="server" Text="<%$Resources:StartDate %>"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <div class="input-group date datepicker" id="startDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" AutoPostBack="true" placeholder="<%$Resources:ExclusionStartDateHeader %>" OnTextChanged="txtStartDate_OnTextChanged"></asp:TextBox>
                                                        <span class="input-group-addon cal">
                                                            <i class="fa fa-calendar p-2"></i>
                                                        </span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-6">
                                                    <asp:Label ID="lblEndDate" runat="server" Text="<%$Resources:EndDate %>"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <div class="input-group date datepicker" id="endDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle w-auto h-auto" runat="server" ID="txtEndDate" AutoPostBack="false" placeholder="<%$Resources:ExclusionEndDateHeader %>"></asp:TextBox>
                                                        <span class="input-group-addon cal">
                                                            <i class="fa fa-calendar p-2"></i>
                                                        </span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-6">
                                                    <asp:Label ID="lblNoEndDate" runat="server" Text="<%$Resources:NoEndDate %>"></asp:Label>
                                                </div>
                                                <div class="col-6">
                                                    <asp:CheckBox CssClass="checkbox" ID="chkNoEndDate" runat="server"></asp:CheckBox>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <div class="row p-2 pt-3">
                                    <div class="col-10">
                                        <div class="custom-file">
                                            <asp:FileUpload runat="server" CssClass="custom-file-input" onchange="ValidateFileExtension(this.value);" ID="uploadPatronFile" accept=".xls,.xlsx,.csv" />
                                            <label class="custom-file-label" for="uploadPatronFile" data-browse="Browse Player Accounts"><%= Localize("FileFormatMessage") %></label>
                                        </div>
                                    </div>
                                    <div class="col-2">
                                        <asp:LinkButton runat="server" ID="downloadSample" class="btn h-auto w-auto pull-right" ToolTip="<%$Resources:DownloadSample %>" OnClick="downloadSample_Click">
                                          <i class="fa fa-2x fa-download text-primary"></i>
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <asp:UpdatePanel runat="server" ID="upAssignExclusion" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="card-footer text-right">
                                            <div class="col-12">
                                                <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                                    <span class="spinner-border spinner-border-sm"></span>
                                                    <%= Localize("ProcessingButton") %>
                                                </button>
                                                <asp:Button CssClass="btn bg-info h-auto w-auto pull-right" runat="server" OnClientClick="ShowLoadButton();" Text="<%$Resources:Global, Upload %>" ID="btnSuccessProceed" OnClick="btnSuccessProceed_Click" />

                                                <div class="row">
                                                    <div class="col-12">
                                                        <asp:Button runat="server" CssClass="btn btn-secondary h-auto w-auto pull-right" Text="<%$Resources:Global, Cancel %>" ID="btnCloseSuccessModal" OnClick="btnCloseSuccessModal_Click" />
                                                        <asp:LinkButton runat="server" ID="btnError" class="btn text-danger h-auto w-auto pull-left" ToolTip="<%$Resources:ExportErrorButton %>" OnClick="btnError_Click" Visible="false">
                                                         <%= Localize("ExportErrorButton") %>&nbsp;<i class="fa fa-exclamation text-danger"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row p-2 justify-content-center" runat="server" id="successMessage" visible="false">
                                            <div class="col alert alert-success alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row p-2 justify-content-center" runat="server" id="warningMessage" visible="false">
                                            <div class="col alert alert-warning alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblWarningMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row p-2 justify-content-center" runat="server" id="errorMessage" visible="false">
                                            <div class="col alert alert-danger alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
                <div id="authorization" class="modal fade" role="dialog">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content">
                            <asp:UpdatePanel ID="upAuthorization" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-header bg-info">
                                        <h4 class="modal-title"><%= Globalize("Authorization") %></h4>
                                        <asp:Button runat="server" ID="CloseAuthorization" CssClass="close" OnClick="CloseAuthorization_Click" data-dismiss="modal" BorderStyle="None" BackColor="Transparent" Text="&times;"></asp:Button>
                                    </div>
                                    <uc1:ucOverride ID="ucOverride" runat="server" OnOnOK="ucOverride_OnOK" OnOnCancel="ucOverride_OnCancel" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div>
        <uc:Message ID="ucMessage" runat="server" OnCancel="ucMessage_Cancel" />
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
        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=btnSuccessProceed.ClientID%>").style.display = "none";
        }

        function ValidateFileExtension(filePath) {
            var validFileName = filePath.split('\\').pop();
            var validExtension = validFileName.split('.').pop();
            if (validExtension.toUpperCase() != "XLSX" && validExtension.toUpperCase() != "XLS" && validExtension.toUpperCase() != "CSV") {
                $('#<%=lblErrorMessage.ClientID%>').html('<%= Localize("InvalidFileErrorMessage") %>');
            }
        }

        function OpenAuthorizationPopUp() {
            $('#authorization').modal({
                backdrop: 'static',
                keyboard: false
            });
        }

        function CloseAuthorizationPopUp() {
            $('#authorization').modal('hide');
        }

        function RenderDatePicker() {
            $("#startDate").datepicker({
                format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.ToLower() %>',
                endDate: "dateToday",
                todayHighlight: false,
                autoclose: true
            }).on('clearDate', function (selected) {
                $(this).data('stickyStartDate', 'clear');
                $('#endDate').datepicker('setStartDate', null);
            }).on('show', function (e) {
                if (e.date) {
                    $(this).data('stickyStartDate', e.date);
                }
                else {
                    $(this).data('stickyStartDate', null);
                }
            }).on('hide', function (e) {
                var stickyDate = $(this).data('stickyStartDate');
                if (!e.date && stickyDate && stickyDate != 'clear') {
                    $(this).datepicker('setDate', stickyDate);
                    $(this).data('stickyStartDate', null);
                }
            });

            var IsDateEditPermission = $('#<%= hdnDateEditPermission.ClientID %>').val();
            if (IsDateEditPermission == 1) {
                $("#endDate").datepicker({
                    format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.ToLower() %>',
                    startDate: new Date(Date.now() + 86400000),
                    todayHighlight: false,
                    autoclose: true
                }).on('clearDate', function (selected) {
                    $(this).data('stickyEndDate', 'clear');
                    $('#startDate').datepicker('setEndDate', null);
                }).on('show', function (e) {
                    if (e.date) {
                        $(this).data('stickyEndDate', e.date);
                    }
                    else {
                        $(this).data('stickyEndDate', null);
                    }
                }).on('hide', function (e) {
                    var stickyDate = $(this).data('stickyEndDate');
                    if (!e.date && stickyDate && stickyDate != 'clear') {
                        $(this).datepicker('setDate', stickyDate);
                        $(this).data('stickyEndDate', null);
                    }
                });
            }
            else {
                $('#endDate').datepicker('remove');
            }
        }

        function DisableEndDate() {
            $('#<%=chkNoEndDate.ClientID%>').change(function () {
                if (this.checked) {
                    $('#<%=txtEndDate.ClientID%>').attr("disabled", "disabled");
                    $('#endDate').datepicker('remove');
                    $('#<%=txtEndDate.ClientID%>').val("");
                } else {
                    $('#<%=txtEndDate.ClientID%>').removeAttr("disabled");
                    RenderDatePicker();
                }
            });
        }

        function BrowseFile() {
            $('#<%=uploadPatronFile.ClientID%>').on('change',
                function () {
                    var fileName = $(this).val();
                    $(this).next('.custom-file-label').html(fileName);
                });
        }

        function RenderPlanNamesMultiSelectDropDown() {
            $('#<%=lstExclusionPlanNames.ClientID%>').multiselect({
                buttonClass: 'form-control text-left',
                buttonWidth: '100%',
                includeSelectAllOption: true,
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Globalize("AllSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>',
                enableFiltering: true,
                enableCaseInsensitiveFiltering: true,
                maxHeight: 500,
                includeFilterClearBtn: true
            });
        };

        $(document).ready(function () {
            BrowseFile();
            DisableEndDate();
            RenderDatePicker();
            RenderPlanNamesMultiSelectDropDown();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                DisableEndDate();
                RenderDatePicker();
                RenderPlanNamesMultiSelectDropDown();
            }
        });
    </script>
</asp:Content>

