<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewConfigurableExclusion_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewConfigurableExclusion_Popup" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Oasis Loyalty Web App</title>
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <style type="text/css">
        .dateStyle {
            margin-left: -2% !important;
        }

        textarea {
            resize: none !important;
        }

        .padding-half {
            padding: 0.5rem 0.5rem !important;
        }

        .margin-alert {
            margin-bottom: 0rem !important;
            margin-left: .50rem !important;
            max-width: 98% !important;
        }

        .multiselect-selected-text, .form-check-label {
            font-size: .875rem !important;
        }

        .table td, .table th {
            padding: 0.60rem 0.40rem !important;
            font-size: 0.85rem !important;
        }

        .cal {
            background-color: #e9ecef;
            border: 1px solid #ced4da;
            border-radius: .25rem;
            margin-left: -28px !important;
            z-index: 100;
        }

        .text-left {
            text-align: left !important;
        }
        .icon-padding{
            padding: 0 .25rem .75rem 0 !important
        }
        .dialog-width{
            max-width:700px !important; 
            margin: 1.25rem auto !important;
        }
        .fa-2x {
            font-size: 1.5em !important;
        }
        .padding-top-2 {
            padding-top: 2px !important;
        }

    </style>



    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script type="text/javascript" src="JS/jquery.min.js"></script>
    <script src="JS/Bootstrap/bootstrap.bundle.min.js"></script>
    <script src="JS/Bootstrap/Popper.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/Bootstrap/bootstrap.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <asp:UpdatePanel runat="server" ID="upExclusionGrid" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div id="dvContent" class="card-body" style="overflow-y:auto; overflow-x:hidden;height:500px;">
                            <div class="row form-group" style="height: 480px">
                                <div class="col-12 col-md-12" style="height: 440px">
                                    <asp:GridView runat="server" ID="configuredExclusionGrid" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                        PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric"
                                        DataKeyNames="ExclusionPlanId" Height="100px" Width="100%" GridLines="None" CssClass="table text-nowrap"
                                        Font-Bold="False" HeaderStyle-Height="10%" PagerStyle-CssClass="pagination-ys" AllowPaging="True"
                                        OnPageIndexChanging="ConfiguredExclusionGrid_PageIndexChanging">
                                        <EmptyDataTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <label class="text-danger font-weight-bold"><%= Localize("NoExclusionPlanMessage") %></label>
                                                </div>
                                            </div>
                                        </EmptyDataTemplate>
                                        <Columns>
                                            <asp:TemplateField HeaderStyle-Width="19.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExclusionTransactionDateHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime") %>' runat="server">
                                                <%# DataBinder.Eval(Container.DataItem, "TransactionDateTime") %>
                                                    </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="19.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExclusionTypeHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "ExclusionPlanName") %>' runat="server">
                                                <%# DataBinder.Eval(Container.DataItem, "ExclusionPlanName").ToString().Length > 20 ? DataBinder.Eval(Container.DataItem, "ExclusionPlanName").ToString().Substring(0,20) + "..." : DataBinder.Eval(Container.DataItem, "ExclusionPlanName") %>
                                                    </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="19.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExclusionNameHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "ExclusionPlanNameString") %>' runat="server">
                                                <%# DataBinder.Eval(Container.DataItem, "ExclusionPlanNameString").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "ExclusionPlanNameString").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "ExclusionPlanNameString") %>
                                                    </asp:Label>
                                                    <asp:HiddenField ID="hdnExclusionPlanNameId" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "ExclusionPlanNameId") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="18.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExclusionPropertyHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "Property") %>' runat="server">
                                                    <%# DataBinder.Eval(Container.DataItem, "Property").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Property").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Property") %>
                                                    </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="18.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExcludedPropertyNameHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "ExcludedPropertyNames") %>' runat="server">
                                                    <%# DataBinder.Eval(Container.DataItem, "ExcludedPropertyNames").ToString().Length > 23 ? DataBinder.Eval(Container.DataItem, "ExcludedPropertyNames").ToString().Substring(0,20) + "..." : DataBinder.Eval(Container.DataItem, "ExcludedPropertyNames") %>
                                                    </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="16.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExclusionStartDateHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "StartDate") %>' runat="server">
                                                    <%# DataBinder.Eval(Container.DataItem, "StartDate") %>
                                                    </asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="16.6%">
                                                <HeaderTemplate>
                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <%= Localize("ExclusionEndDateHeader") %>
                                                        </div>
                                                    </div>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "EndDate") %>' runat="server" Visible='<%# DataBinder.Eval(Container.DataItem, "EndDate").ToString()== string.Empty ? false : true %>'>
                                                    <%# DataBinder.Eval(Container.DataItem, "EndDate") %>
                                                    </asp:Label>

                                                    <div runat="server" visible='<%# DataBinder.Eval(Container.DataItem, "EndDate").ToString()== string.Empty ? true : false %>'>
                                                        <div class="col-5 align-items-center padding-top-2">
                                                            <i class="fa fa-2x fa-times text-danger"></i>
                                                        </div>
                                                    </div>
                                                    <asp:HiddenField ID="hdnExclusionID" runat="server" Value='<%# Eval("ExclusionPlanId")%>' />
                                                    <asp:HiddenField ID="hdnExclusionType" runat="server" Value='<%# Eval("ExclusionPlanName")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="4.5%">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="btnRemove" class="btn icon-padding" ToolTip="<%$Resources:RemoveConfigurableExclusion %>" Visible='<%# DataBinder.Eval(Container.DataItem, "IsRemovable") %>' OnClick="btnRemove_Click">
                                                <i class="fa fa-trash text-danger"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton runat="server" ID="lnkView" class="btn icon-padding" ToolTip="<%$Resources:ViewConfigurableExclusion %>" OnClick="lnkView_Click" Visible="false">
                                                <i class="fa fa-eye"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderStyle-Width="4.5%">
                                                <ItemTemplate>
                                                    <asp:LinkButton runat="server" ID="btnEdit" class="btn icon-padding" ToolTip="<%$Resources:EditConfigurableExclusion %>" OnClick="btnEdit_Click">
                                                    <i class="fas fa-pencil-alt text-info"></i>
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>

                                    </asp:GridView>
                                </div>

                                <div class="col-12">
                                    <div class="row" runat="server" id="gridSuccessMessage" visible="false">
                                        <div class="col-12 alert alert-success alert-dismissible margin-alert">
                                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                            <asp:Label ID="lblGridSuccessMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="row" runat="server" id="gridWarningMessage" visible="false">
                                        <div class="col-12 alert alert-warning alert-dismissible margin-alert">
                                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                            <asp:Label ID="lblGridWarningMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="row" runat="server" id="gridErrorMessage" visible="false">
                                        <div class="col-12 alert alert-danger alert-dismissible margin-alert">
                                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                            <asp:Label ID="lblGridErrorMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="col-12 text-right"  style="position:fixed; padding-right:30px;margin-top:3px;">                            
                                <asp:Button ID="btnAddExclusion" runat="server" Text="<%$Resources:AddExclusion %>" CssClass="btn btn-sm btn-info" OnClick="btnAddExclusion_Click" />
                            </div>
                        </div>
                        <uc:Message ID="ucMessage" runat="server" OnCancel="ucMessage_Cancel" OnProceed="ucMessage_Yes" />
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div class="bootstrap-iso">
                    <div id="ExclusionModal" class="modal border-success" role="dialog">
                        <div class="modal-dialog modal-dialog-centered modal-lg dialog-width">

                            <!-- Modal content-->
                            <div class="modal-content">
                                <div class="modal-header bg-info padding-half">
                                    <h6 class="modal-title text-white"></h6>
                                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upExclusionModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div class="row align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="lblExclusionPlanName" runat="server" Text="<%$Resources:ExclusionPlanType %>"></asp:Label>
                                                    <asp:HiddenField ID="hdnTimePeriod" runat="server" />
                                                    <asp:HiddenField ID="hdnTimeValue" runat="server" />
                                                    <asp:HiddenField ID="hdnDateEditPermission" runat="server" Value="1" />
                                                </div>
                                                <div class="col-8">
                                                    <asp:DropDownList runat="server" ID="ddlExclusionPlans" OnSelectedIndexChanged="ddlExclusionPlans_SelectedIndexChanged" CssClass="form-control  form-control-sm" Width="100%" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="lblExclusionPlanNames" runat="server" Text="<%$Resources:ExclusionPlanName %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:ListBox runat="server" ID="lstExclusionPlanNames" SelectionMode="Multiple" Height="100%" CssClass="border-0" Width="100%" Visible="false"></asp:ListBox>
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtExclusionPlanNameValue" ReadOnly="true" TextMode="MultiLine" Width="100%" runat="server"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:ExcludeProperty %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtProperties" ReadOnly="true" TextMode="MultiLine" Width="100%" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row pt-3 align-items-center" id="dvDescription" runat="server" visible="false">
                                                <div class="col-4">
                                                    <asp:Label ID="lblDescription" runat="server" Text="<%$Resources:ExclusionDescriptionHeader %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox class="form-control  form-control-sm" ID="txtDescription" ReadOnly="true" TextMode="MultiLine" Width="100%" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row pt-3 align-items-center" id="dvComment" runat="server">
                                                <div class="col-4">
                                                    <asp:Label ID="lblComment" runat="server" Text="<%$Resources:ExclusionReasonHeader %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtComment" TextMode="MultiLine" Width="100%" runat="server"></asp:TextBox>
                                                </div>
                                            </div>                                            
                                            <div class="row pt-3 align-items-center" id="divTransactionDate" runat="server">
                                                <div class="col-4">
                                                    <asp:Label ID="lblTransactionDate" runat="server" Text="<%$Resources:ExclusionTransactionDateHeader %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:TextBox class="form-control form-control-sm" ID="txtTransactionDate" ReadOnly="true" Width="100%" runat="server"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="row pt-3 align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="lblStartDate" runat="server" Text="<%$Resources:StartDate %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <div class="input-group date datepicker ml-1" id="startDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtStartDate" AutoPostBack="true" placeholder="<%$Resources:ExclusionStartDateHeader %>" OnTextChanged="txtStartDate_OnTextChanged"></asp:TextBox>
                                                        <span class="input-group-addon cal" id="spanStartDate" runat="server">
                                                            <i class="fa fa-calendar p-2"></i>
                                                        </span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="lblEndDate" runat="server" Text="<%$Resources:EndDate %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <div class="input-group date datepicker ml-1" id="endDate">
                                                        <asp:TextBox CssClass="form-control form-control-sm dateStyle" runat="server" ID="txtEndDate" AutoPostBack="false" placeholder="<%$Resources:ExclusionEndDateHeader %>"></asp:TextBox>
                                                        <span class="input-group-addon cal" id="spanEndDate" runat="server">
                                                            <i class="fa fa-calendar p-2"></i>
                                                        </span>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row pt-3 align-items-center">
                                                <div class="col-4">
                                                    <asp:Label ID="lblNoEndDate" runat="server" Text="<%$Resources:NoEndDate %>"></asp:Label>
                                                </div>
                                                <div class="col-8">
                                                    <asp:CheckBox CssClass="checkbox" ID="chkNoEndDate" runat="server"></asp:CheckBox>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row pt-3 justify-content-center" runat="server" id="warningMessage" visible="false">
                                            <div class="col-11 alert alert-warning alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblWarningMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row pt-3 justify-content-center" runat="server" id="errorMessage" visible="false">
                                            <div class="col-11 alert alert-danger alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="modal-footer justify-content-end">
                                            <asp:Button runat="server" CssClass="btn btn-secondary h-auto w-auto btn-sm" Text="<%$Resources:Global, Cancel %>" UseSubmitBehavior="false" ID="btnCloseSuccessModal" data-dismiss="modal" />
                                            <asp:Button CssClass="btn btn-info h-auto w-auto btn-sm" UseSubmitBehavior="false" runat="server" Text="<%$Resources:Global, Save %>" ID="btnSuccessProceed" OnClick="btnSuccessProceed_Click" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap-multiselect/bootstrap-multiselect.js"></script>


    <script type="text/javascript">

        function ShowExclusionModal(title) {
            $("#ExclusionModal .modal-title").html(title);
            $("#ExclusionModal").modal({ backdrop: 'static', keyboard: false });
            $('#endDate').datepicker({
                startDate: new Date(Date.now()),
                format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.ToLower() %>',
                todayHighlight: false,
                autoclose: true
            });
            $('#startDate').datepicker({
                endDate: "dateToday",
                format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.ToLower() %>',
                todayHighlight: false,
                autoclose: true
            });
        }

        function HideExclusionModal() {
            $('#ExclusionModal').modal('hide');
        }

        function DisableEndDate() {
            $('#chkNoEndDate').change(function () {
                if (this.checked) {
                    $("#txtEndDate").attr("disabled", "disabled");
                    $('#endDate').datepicker('remove');
                    $("#txtEndDate").val("");
                } else {
                    $("#txtEndDate").removeAttr("disabled");
                    RenderDatePicker();
                }
            });
        }

        function ShowPopUp(title) {
            $("#ExclusionModal .modal-title").html(title);
            $("#ExclusionModal").modal({ backdrop: 'static', keyboard: false });
            $('.fa-calendar').hide();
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

            var IsDateEditPermission = $('#hdnDateEditPermission').val();
            if (IsDateEditPermission == 1) {
                $("#endDate").datepicker({
                    format: '<%= ATI.Loyalty.Common.Shared.GlobalConstants.MM_DD_YYYY_DateFormat.ToLower() %>',
                    startDate: new Date(Date.now()),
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

        function RenderPlanNamesMultiSelectDropDown() {
            $('#<%=lstExclusionPlanNames.ClientID%>').multiselect({
                buttonClass: 'form-control  form-control-sm text-left',
                buttonWidth: '100%',
                includeSelectAllOption: true,
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Globalize("AllSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>',
                enableFiltering: true,
                enableCaseInsensitiveFiltering: true,
                maxHeight: 400,
                includeFilterClearBtn: true
            });
        }

        $(document).ready(function () {
            DisableEndDate();
            Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
            function EndRequestHandler(sender, args) {
                DisableEndDate();
                RenderDatePicker();
                RenderPlanNamesMultiSelectDropDown();
                if ($("#chkNoEndDate").prop('checked') == true) {
                    $("#chkNoEndDate").trigger("change");
                }
            }
        });

    </script>
</body>
</html>
