<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageCampaignEdit.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCampaignEdit" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="UCConfig/AuthorizeExt.ascx" TagName="AuthorizeExt" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/manage-campaign-edit.css" rel="stylesheet" />
    <style>
    .bootstrap-datetimepicker-widget
    {        
        inset: 230px auto auto auto !important;
        position: fixed;
    }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="modal fade" id="dvAuthorizeModalPopup">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title" id="modelTitle1">AUTHORIZATION</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel ID="updAuth" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <uc1:AuthorizeExt ID="AuthorizeExt1" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

     <%-- Authorized pop up --%>
    <div id="divAuthentication" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"><%= Globalize("Authorization") %></h4>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlAuthenticate">
                    <ContentTemplate>
                       <uc1:ucOverride ID="ucOverride1" runat="server" OnOnCancel="ucOverride1_OnCancel"
                        OnOnOK="ucOverride1_OnOK" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


    <asp:UpdatePanel ID="updManageCampaign" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title" id="dvBCCampaignEdit1" runat="server">
                                <div id="dvBCCampaignEdit" runat="server" class="pull-left">
                                    Campaign - New
                                </div>
                            </h3>
                        </div>
                        <div class="card-body">

                            <div class="row form-group">
                                <div class="col col-md">
                                    <label>Campaign Name</label>
                                    <asp:TextBox ID="txtCampaignName" MaxLength="500" class="form-control form-control-sm" runat="server" />
                                </div>
                                <div class="col col-md">
                                    <label>Campaign Code</label>
                                    <asp:TextBox ID="txtCampaignCode" MaxLength="100" class="form-control form-control-sm" runat="server" />
                                </div>
                                <div class="col col-md">
                                    <label>Campaign ID</label>
                                    <asp:TextBox ID="txtCompainID" Enabled="false" class="form-control form-control-sm disableTextBox" runat="server" />
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col col-md">
                                    <label>Program Type</label>
                                    <asp:DropDownList ID="ddlprogramtype" runat="server" class="form-control form-control-sm" AutoPostBack="True"
                                        OnSelectedIndexChanged="ddlprogramtype_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                                <div class="col col-md">
                                    <label>Program Subtype</label>
                                    <asp:DropDownList ID="ddlprogram" runat="server" class="form-control form-control-sm">
                                    </asp:DropDownList>
                                </div>
                                <div class="col col-md">
                                    <label>Status</label>
                                    <asp:DropDownList ID="ddlStatus" runat="server" ClientIDMode="Static" class="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>

                            <div id="basicScheduletime">
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Start Date
                                <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtStartDate" onkeypress="return false;" class="form-control form-control-sm datetimepicker-input date start" runat="server" data-target="#startDate" />
                                    <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                                    </div>
                                    <div class="col col-md">
                                        Start Time
                                <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                    <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#startTime" MaxLength="8"></asp:TextBox>
                                    <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                    </div>
                                </div>
                                    </div>
                                    <div class="col col-md">
                                        Visible Before Days
                                <asp:TextBox ID="txtVisibleBeforeDays" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="3"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group endTime">
                                    <div class="col col-md">
                                        End Date
                                  <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                      <asp:TextBox ID="txtEndDate" onkeypress="return false;" class="form-control form-control-sm datetimepicker-input date end" runat="server" data-target="#endDate" />
                                      <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                          <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                      </div>
                                  </div>
                                    </div>
                                    <div class="col col-md">
                                        End Time
                                <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                    <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#endTime" MaxLength="8"></asp:TextBox>
                                    <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                    </div>
                                </div>
                                    </div>
                                    <div class="col col-md">
                                        Reminder Type
                                <asp:DropDownList ID="ddlreminderType" class="form-control form-control-sm" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col col-md">
                                    Distribution Channel
                            <div class="form-check">
                                <asp:CheckBoxList ID="chkDistributionChannel" runat="server" RepeatDirection="Horizontal" Width="50%">
                                </asp:CheckBoxList>
                            </div>
                                </div>
                            </div>

                            <div id="dvBCOPackages" runat="server">
                                <div class="row form-group">
                                    <div class="col col-md">
                                        BCO Package(s)
                                  <table cellpadding="0" cellspacing="0" width="100%" class="table table-head-fixed text-nowrap">
                                      <thead>
                                          <tr>
                                              <td class="SubHeader RevColor" style="width: 270px">BCO Package Name
                                              </td>
                                              <td class="SubHeader RevColor" style="width: 108px;">Start Date
                                              </td>
                                              <td class="SubHeader RevColor" style="width: 90px;">End Date
                                    
                                              </td>
                                              <td class="SubHeader RevColor" style="width: 75px; text-align: center;">
                                                  <asp:ImageButton ID="btnAddBCOPackage" runat="server" AlternateText="Add"
                                                      ImageUrl="~/Images/AddEvent.png" ToolTip="Add BCO Package" OnClick="btnAddBCOPackage_Click" />
                                              </td>
                                          </tr>
                                      </thead>
                                  </table>
                                        <ig:WebDataGrid ID="wdgBCOPackages" runat="server" Width="100%" Height="150" EnableDataViewState="true" EnableViewState="true"
                                            border="1" CellSpacing="0" cellpadding="0" StyleSetName="Default" ItemCssClass="item-row" DataKeyFields="PackageId,CampaignId" CssClass="table table-head-fixed text-nowrap"
                                            AltItemCssClass="alternate-row" AutoGenerateColumns="false" ShowHeader="false">
                                            <Columns>
                                                <ig:TemplateDataField Width="250" Key="PackageName">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkPackageName" runat="server" Text='<%#Eval("Name")%>'
                                                            CausesValidation="False" CommandArgument='<%#Eval("PackageId")%>'
                                                            OnCommand="lnkPackageName_Command" OnClientClick="return true;"></asp:LinkButton>
                                                    </ItemTemplate>
                                                </ig:TemplateDataField>
                                                <ig:BoundDataField DataFieldName="StartDate" Key="StartDate"
                                                    Width="105">
                                                </ig:BoundDataField>
                                                <ig:BoundDataField DataFieldName="EndDate" Key="EndDate"
                                                    Width="105">
                                                </ig:BoundDataField>

                                                <ig:TemplateDataField Width="30" Key="PackageId">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="btnDeleteBCOPackages" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" Enabled='<%# !Convert.ToBoolean(Eval("IsEnable")) %>' OnClick="btnDeleteBCOPackages_Click" CssClass="hand" />
                                                    </ItemTemplate>
                                                </ig:TemplateDataField>

                                            </Columns>
                                            <Behaviors>
                                                <ig:Activation Enabled="true" />
                                                <ig:ColumnResizing Enabled="false"></ig:ColumnResizing>
                                            </Behaviors>
                                        </ig:WebDataGrid>
                                    </div>
                                </div>
                            </div>

                            <div id="dvFinancials">
                                <div class="row">
                                    <div class="col col-md">
                                        Financials
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Budget Allocated
                                <div class="input-group mb-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text input-group-text-sm">$</span>
                                    </div>
                                    <asp:TextBox ID="txtBudgetAllocated" class="form-control form-control-sm decimal" runat="server"
                                        MaxLength="8" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                </div>
                                    </div>
                                    <div class="col col-md">
                                        Estimated Revenue
                                <div class="input-group mb-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text input-group-text-sm">$</span>
                                    </div>
                                    <asp:TextBox ID="txtEstimatedRevenue" class="form-control form-control-sm decimal" runat="server" MaxLength="8" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                </div>
                                    </div>
                                    <div class="col col-md">
                                        Overhead Per Day
                                <div class="input-group mb-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text input-group-text-sm">$</span>
                                    </div>
                                    <asp:TextBox ID="txtOverhead" class="form-control form-control-sm decimal" runat="server" MaxLength="8" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"></asp:TextBox>
                                </div>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col col-md">
                                        Print Per Piece
                                 <div class="input-group mb-3">
                                     <div class="input-group-prepend">
                                         <span class="input-group-text input-group-text-sm">$</span>
                                     </div>
                                     <asp:TextBox ID="txtPrintPerPiece" class="form-control form-control-sm decimal " runat="server" MaxLength="8" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                 </div>
                                    </div>
                                    <div class="col col-md">
                                        Postage Per Piece
                                 <div class="input-group mb-3">
                                     <div class="input-group-prepend">
                                         <span class="input-group-text input-group-text-sm">$</span>
                                     </div>
                                     <asp:TextBox ID="txtPostagePerPiece" class="form-control form-control-sm decimal " runat="server" MaxLength="8" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                 </div>
                                    </div>
                                    <div class="col col-md">
                                        Gaming Tax Rate
                                 <asp:TextBox ID="txtGamingTaxRate" class="form-control form-control-sm decimal " runat="server" MaxLength="9" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        Miscellaneous Costs
                                  <div class="input-group mb-3">
                                      <div class="input-group-prepend">
                                          <span class="input-group-text input-group-text-sm">$</span>
                                      </div>
                                      <asp:TextBox ID="txtMiscellaneousCosts" class="form-control form-control-sm decimal " runat="server" MaxLength="8" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                  </div>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col col-md">
                                        # of Segments
                            <asp:TextBox ID="txtNoOfSegments" class="form-control form-control-sm disableTextBox" Enabled="false" runat="server" />
                                    </div>
                                    <div class="col col-md mt-3 pt-1">
                                        <asp:Button ID="btnViewCampaign" CssClass="btn btn-sm btn-block btn-info" Text="View Campaign Segments"
                                            runat="server" OnClick="btnViewCampaign_Click" />
                                    </div>
                                    <div class="col col-md">
                                        # of Redemptions / Total
                                <asp:TextBox ID="txtNoOfRedemptions" class="form-control form-control-sm disableTextBox" Enabled="false" runat="server" />
                                    </div>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col col-md">
                                    Notes
                            <asp:TextBox ID="txtNotes" Height="100px" class="form-control form-control-sm" TextMode="MultiLine" runat="server" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col col-md text-center">
                                    <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                                </div>
                            </div>

                        </div>

                        <div class="card-footer text-right">
                            <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancel_Click"></asp:Button>
                            <asp:Button ID="btnCampaignImage" CssClass="btn btn-sm btn-info disableButton" Enabled="false" Text="Campaign Image"
                                runat="server" OnClick="btnCampaignImage_Click"></asp:Button>
                            <asp:Button ID="btnCampaignDocument" CssClass="btn btn-sm btn-info disableButton" Enabled="false" Text="Campaign Document"
                                runat="server" OnClick="btnCampaignDocument_Click"></asp:Button>
                            <asp:Button ID="btnCampaignOffer" CssClass="btn btn-sm btn-info" Text="Offers" runat="server" OnClick="btnCampaignOffer_Click"></asp:Button>
                            <asp:FileUpload ID="FileUploader" runat="server" ClientIDMode="Static" CssClass="hide displayNone" Width="20px" />
                            <asp:FileUpload ID="DocuemntUpload" runat="server" ClientIDMode="Static" CssClass="hide displayNone" Width="20px" />

                            <asp:Button ID="btnSave" CssClass="btn btn-sm btn-info" Text="Save" runat="server" OnClientClick="return GetSelectedTextValue();" OnClick="btnSave_Click"></asp:Button>
                            <asp:Button ID="btnRemovePlayer" CssClass="btn btn-sm btn-danger" Text="Remove Player" runat="server" Enabled="false" OnClick="btnRemovePlayer_Click"></asp:Button>
                            <asp:Button ID="btnEmailNotification" CssClass="btn btn-sm btn-info" Text="Email Notification" runat="server"
                                OnClick="btnEmailNotification_Click"></asp:Button>
                            <asp:Button ID="btnDeploy" CssClass="btn btn-sm btn-primary" Text="Deploy" runat="server" OnClientClick="return ConfirmationForDeploy();" OnClick="btnDeploy_Click" Visible="false"></asp:Button>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 200px; width: 400px; top: 17%; left: 40%; border: 0" class="window">

        <div class="popup-header bg-color" id="dvpopupheader">
            Manage Campaign
        </div>
        <div id="loginmodal" style="margin-top: 13%">

            <div id="messagearea" style="text-align: center;">
            </div>
            <div id="buttonarea" style="margin-top: 15%">

                <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                    <tr>

                        <td width="52%">
                            <asp:Button runat="server" ID="btnClose" CssClass="btn small" Style="margin-right: 20px;" Text="OK" OnClick="btnClose_Click" />
                        </td>
                        <td>
                            <asp:Button runat="server" ID="btnCloseOnly" CssClass="btn small" Text="OK" OnClick="btnCloseOnly_Click" Visible="false" />
                        </td>

                    </tr>
                </table>

            </div>
        </div>
    </div>


    <div class="modal fade" id="dvMessageCommonModalPopup">
        <div class="modal-dialog ">
            <div class="modal-content">
                <div id="dvCommonModalPopupHeader" class="modal-header bg-info">
                    <h4 class="modal-title" id="modelTitle">Manage Campaign</h4>
                    <button type="button" class="close btnClose" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body mt-3">
                    <div class="row form-group">
                        <div class="col col-md text-center mb-3">
                            <asp:Label ID="lblPopupMessage" runat="server" ClientIDMode="Static" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col col-md text-center">
                            <asp:Button runat="server" ID="btnClose1" CssClass="btn btn-sm btn-info"  Text="OK" OnClick="btnClose_Click" />
                            <asp:Button runat="server" ID="btnCloseOnly1" CssClass="btn btn-sm btn-info" Text="OK" OnClick="btnCloseOnly_Click" Visible="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="mask">
    </div>

    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            // for start time validation
            $('#<%= txtStarttime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtStarttime.ClientID %>').val();
                if (validateTime(txtTime) || txtTime.length == 0) {
                    return true;
                }
                else {
                    $('#<%= txtStarttime.ClientID %>').val('');
                    SuccessMessage('Start Time is invalid');
                    return false;
                }
            });


            // for end time validation
            $('#<%= txtEndTime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtEndTime.ClientID %>').val();
                if (validateTime(txtTime) || txtTime.length == 0) {
                    return true;
                }
                else {
                    $('#<%= txtEndTime.ClientID %>').val('');
                    SuccessMessage('End Time is invalid');
                    return false;
                }
            });
        });

        function validateTime(sTime) {
            var filter = /^([0]?[1-9]|1[0-2]):([0-5]\d)\s?(AM|PM)$/i;
            if (filter.test(sTime)) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $('.inner_content_divScroll').slimScroll({
                height: '150px'
            });
        });</script>
    <script type="text/javascript">
        //$('#FilterStartDate').timepicker();

        function SuccessMessage(msg, redirection) {
            $('#lblPopupMessage').html(msg);
            $("#dvMessageCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
        }

       

        function Close() {
            $("#lblPopupMessage").html('');
            $('#dvMessageCommonModalPopup').modal('hide');
            return false;
        }

        function isNumber() {
            // Decimal support.
            $('.decimal').keydown(function (event) {
                // Allow special chars + arrows 

                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13 || event.keyCode == 190 || event.keyCode == 110
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }
                }
            });
            $(".decimal").bind("paste", function (e) {
                return false;
            });
            $(".decimal").bind("drop", function (e) {
                return false;
            });

            // number support.
            $('.numeric').keydown(function (event) {
                // Allow special chars + arrows 

                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }
                }
            });
            $(".numeric").bind("paste", function (e) {
                return false;
            });
            $(".numeric").bind("drop", function (e) {
                return false;
            });
        }

        $(document).ready(function () {
            isNumber();

            $("body").on("click", ".btnClose", function (e) {
                window.location.reload();
            });

        });

        $('#basicScheduletime .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#basicScheduletime .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });

        // initialize datepair
        var basicExampleEl = document.getElementById('basicScheduletime');
        var datepair = new Datepair(basicExampleEl);
    </script>
    <script type="text/javascript">
        // initialize input widgets first
        $('#dateSection .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#dateSection .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });

        // initialize datepair
        var basicExampleEl = document.getElementById('dateSection');
        var datepair = new Datepair(basicExampleEl);
    </script>
    <script type="text/javascript">        var maxHeight = 0;

        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });

        $(".equlaHeight").height(maxHeight);</script>
    <script type="text/javascript">
        $(document).ready(function () {
            var startInputval = $('.startTime .time').val();
            var endInputval = $('.endTime .time').val();

            document.getElementById("endTimedata").innerHTML = endInputval;
            document.getElementById("startTimedata").innerHTML = startInputval;

            var DateIndexval = $("#endTimedata").text().indexOf("PM");
            var DateIndexval1 = $("#startTimedata").text().indexOf("PM");

            if (DateIndexval > -1) {
                $("#endTimedata").parents(".endTime").addClass("darkbg");
            }

            if (DateIndexval1 > -1) {
                $("#startTimedata").parents(".startTime").addClass("darkbg");
            }

            if (DateIndexval <= -1) {
                $("#endTimedata").parents(".endTime").removeClass("darkbg");
            }

            if (DateIndexval1 <= -1) {
                $("#startTimedata").parents(".startTime").removeClass("darkbg");
            }
            $(document).delegate('li', 'click', function (e) {


                var startInputval = $('.startTime .time').val();
                var endInputval = $('.endTime .time').val();

                document.getElementById("endTimedata").innerHTML = endInputval;
                document.getElementById("startTimedata").innerHTML = startInputval;

                var DateIndexval = $("#endTimedata").text().indexOf("PM");
                var DateIndexval1 = $("#startTimedata").text().indexOf("PM");

                if (DateIndexval > -1) {
                    $("#endTimedata").parents(".endTime").addClass("darkbg");
                }

                if (DateIndexval1 > -1) {
                    $("#startTimedata").parents(".startTime").addClass("darkbg");
                }

                if (DateIndexval <= -1) {
                    $("#endTimedata").parents(".endTime").removeClass("darkbg");
                }

                if (DateIndexval1 <= -1) {
                    $("#startTimedata").parents(".startTime").removeClass("darkbg");
                }

                $('#basicScheduletime input').change(function () {
                    var startInputval = $('.startTime .time').val();
                    var endInputval = $('.endTime .time').val();

                    document.getElementById("endTimedata").innerHTML = endInputval;
                    document.getElementById("startTimedata").innerHTML = startInputval;

                    var DateIndexval = $("#endTimedata").text().indexOf("PM")
                    var DateIndexval1 = $("#startTimedata").text().indexOf("PM")

                    if (DateIndexval > -1) {
                        $("#endTimedata").parents(".endTime ").addClass("darkbg");
                    }

                    if (DateIndexval1 > -1) {

                        $("#startTimedata").parents(".startTime").addClass("darkbg");
                    }

                    if (DateIndexval <= -1) {
                        $("#endTimedata").parents(".startTime").removeClass("darkbg");
                    }

                    if (DateIndexval1 <= -1) {
                        $("#startTimedata").parents(".startTime").removeClass("darkbg");
                    }
                })
            });
        });


        //$(document).on('click', '#startDate', function () {
        //    $(this).datepicker().on('changeDate', dateChangedStart);


        //})

        //$(document).on('click', '#endDate', function () {
        //    $(this).datepicker().on('changeDate', dateChangedend);

        //})

        function dateChangedStart(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (month.toString().length == 1) {
                    month = "0" + month;
                }
                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtStartDate.ClientID%>").value = output;
            }
        }

        function dateChangedend(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (month.toString().length == 1) {
                    month = "0" + month;
                }
                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtEndDate.ClientID%>").value = output;
            }
        }


        $(document).ready(function () {
            //$('#startDate').datepicker();
            //$('#endDate').datepicker();
            $('.offerdatepicker').datepicker({ dateFormat: 'mm/dd/yy' });
            $('.offertimepicker').timepicker();
        });

        function selectImage() {
            $('#FileUploader').click();
        }

        function selectDocument() {
            $('#DocuemntUpload').click();
        }

        function GetSelectedTextValue() {
            var selectedText = $.trim($('#ddlStatus option:selected').html()); //  ddl.options[ddl.selectedIndex].innerHTML;
            //var selectedValue = ddl.value;
            if (selectedText == "Suspended") {
                var resultSuspended = confirm("Are you sure you want to suspend this campaign. The campaign cannot be edited once it has been suspended.", "Confirmation");
                if (resultSuspended == true) {
                    return true;
                } else {
                    return false;
                }
            }
            if (selectedText == "Active") {
                var resultActive = confirm("Are you sure you want to activate this campaign. The campaign cannot be edited once it has been activated.", "Confirmation");
                if (resultActive == true) {
                    return true;
                } else {
                    return false;
                }
            }
        }

        function ConfirmationForDeploy() {
            var resultSuspended = confirm("Are you sure you want to deploy this campaign. The campaign cannot be edited once it has been deployed.", "Confirmation");
            if (resultSuspended == true) {
                return true;
            } else {
                return false;
            }
        }

        function ConfirmationForRemovePlayer() {
            var resultSuspended = confirm("Are you sure you want to remove the player from all offers within this campaign?", "Confirmation");
            if (resultSuspended == true) {
                return true;
            } else {
                return false;
            }
        }

        function AuthenticationPopup(title) {
            $("#divAuthentication .modal-title").html();
            $("#divAuthentication").modal({ backdrop: 'static', keyboard: false });
        }

        function showRemovePlayerDialog() {
            // get reference to the Infragistics.Web.UI.WebDialogWindow instance 
            $("#dvRemovePlayer .modal-title").html();
            $("#dvRemovePlayer").modal({ backdrop: 'static', keyboard: false });
        }

        function HidePopUp() {
            $('#dvRemovePlayer').modal('hide');
        }

        function HideAuthurization() {
            $('#divAuthentication').modal('hide');
        }

    </script>
    <div class="ig-dialogUpdate">

        <div class="modal fade" id="dvCampaignOfferPopup">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title" id="modelTitle2">Update Offers</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel ID="updOffer" runat="server">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row form-group">
                                    <div class="col col-md text-center">
                                        <asp:Label ID="lblPopUpErrorMessage" runat="server" CssClass="error"></asp:Label>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <ig:WebHierarchicalDataGrid ID="whdgCampaignOffers" runat="server"
                                            InitialDataBindDepth="1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                            StyleSetName="Default" DataKeyFields="DateRange" Key="DateRange" ViewStateMode="Enabled"
                                            EnableDataViewState="True" Width="100%" Height="315px" CssClass="scroll-y">
                                            <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                                SlideOpenDuration="300" />
                                            <Columns>
                                                <ig:TemplateDataField Key="DateRange">
                                                    <ItemTemplate>
                                                        <div class="row p-1">
                                                            <div class="col col-md">
                                                                <asp:Label ID="lblDateRange" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.DateRange") %>' />
                                                            </div>
                                                        </div>
                                                        
                                                        <div class="row form-group">
                                                            <asp:Label runat="server" CssClass="p-2">From:</asp:Label>
                                                             
                                                            <div class="col-3 col-md-3">
                                                               
                                                                <div class="input-group date datePicker" id="offerStartDate<%# Container.ID%>" data-target-input="nearest" >
                                                                    <asp:TextBox ID="txtOfferStartDate" onkeypress="return false;" class="form-control form-control-sm datetimepicker-input date start" runat="server" data-target='<%#GetDetail(Container.ID, "offerStartDate") %>' Text='<%# DataBinder.Eval(Container, "DataItem.AvailableStartDate", "{0:MM/dd/yyyy}") %>'/>
                                                                    <div class="input-group-append" data-target="#offerStartDate<%# Container.ID%>" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="col col-md">
                                                                <div class="input-group date timePicker" id="offerStartTime<%# Container.ID%>" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtOfferStartTime" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target='<%#GetDetail(Container.ID, "offerStartTime") %>' MaxLength="8" Text='<%# DataBinder.Eval(Container, "DataItem.AvailableStartDate", "{0:HH:mm tt}") %>'></asp:TextBox>
                                                                    <div class="input-group-append" data-target="#offerStartTime<%# Container.ID%>" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <asp:Label runat="server" CssClass="p-2">To:</asp:Label>
                                                            <div class="col-3 col-md-3">                                                            
                                                                
                                                                <div class="input-group date datePicker" id="offerEndDate<%# Container.ID%>" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtOfferEndDate" onkeypress="return false;" class="form-control form-control-sm datetimepicker-input date start" runat="server" data-target='<%#GetDetail(Container.ID, "offerEndDate") %>' Text='<%# DataBinder.Eval(Container, "DataItem.AvailableEndDate", "{0:MM/dd/yyyy}") %>'/>
                                                                    <div class="input-group-append" data-target="#offerEndDate<%# Container.ID%>" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="col col-md">
                                                                <div class="input-group date timePicker" id="offerEndTime<%# Container.ID%>" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtOfferEndTime" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target='<%#GetDetail(Container.ID, "offerEndTime") %>' MaxLength="8" Text='<%# DataBinder.Eval(Container, "DataItem.AvailableEndDate", "{0:HH:mm tt}") %>'></asp:TextBox>
                                                                    <div class="input-group-append" data-target="#offerEndTime<%# Container.ID%>" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>                                                                                                                        
                                                        </div>

                                                        <div class="row form-group">                                                            
                                                            <div class="offset-7 col col-md">
                                                                <asp:Button ID="btnUpdateAll" CssClass="btn btn-sm btn-info" runat="server" Text="Update All" OnClick="btnUpdateAll_Click" />
                                                            </div>
                                                            <div class="col col-md">
                                                                <asp:Button ID="btnUpdateSelected" CssClass="btn btn-sm btn-info" runat="server"
                                                            Text="Update Selected" OnClick="btnUpdateSelected_Click" />
                                                            </div>
                                                        </div>
                                                        <div class="row form-group mt-2">
                                                            <div class="col col-md text-center">
                                                                <asp:Label ID="lblErrorMessage" runat="server" CssClass="error"></asp:Label>
                                                            </div> 
                                                        </div>
                                                    </ItemTemplate>
                                                    <Header Text="Offers (By Date Range)" />
                                                </ig:TemplateDataField>
                                            </Columns>
                                            <Bands>
                                                <ig:Band DataKeyFields="ID" Key="ID" DataMember="Table1" AutoGenerateColumns="false" Width="100%" Height="300px">
                                                    <Columns>
                                                        <ig:TemplateDataField Header-Text="Date/Time" Key="TransactionDate" Width="25px">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="chkOffer" runat="server" />
                                                                <asp:HiddenField ID="hdnOfferId" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.ID") %>' />
                                                            </ItemTemplate>
                                                            <Header Text=""></Header>
                                                        </ig:TemplateDataField>
                                                        <ig:BoundDataField DataFieldName="OfferName" Key="OfferName" Header-Text="Offer Name"
                                                            Width="120px">
                                                            <Header Text="Offer Name"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="OfferCode" Key="OfferCode" Header-Text="Offer Code"
                                                            Width="80px">
                                                            <Header Text="Offer Code"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="Amount" Key="Amount" DataFormatString="{0:c}" Width="80px">
                                                            <Header Text="Value" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="AvailableStartDate" Key="AvailableStartDate" DataFormatString="{0:MM/dd/yyyy hh:mm tt}"
                                                            Width="140px">
                                                            <Header Text="Valid From" />
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="AvailableEndDate" Key="AvailableEndDate" DataFormatString="{0:MM/dd/yyyy hh:mm tt}"
                                                            Width="140px">
                                                            <Header Text="Valid To" />
                                                        </ig:BoundDataField>
                                                    </Columns>
                                                </ig:Band>
                                            </Bands>
                                            <Behaviors>
                                            </Behaviors>
                                        </ig:WebHierarchicalDataGrid>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <div class="modal-footer text-right">
                        <asp:Button ID="btnCloseOfferPopup" CssClass="btn btn-sm btn-secondary" Text="Close" runat="server" OnClick="btnCloseOfferPopup_Click" />
                    </div>
                </div>
            </div>
        </div>

    </div>

    <div class="modal fade" id="dvRemovePlayer">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Remove Player</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row form-group">
                                <div class="col-8 col-md-8">
                                    <span>Player ID</span>
                                    <asp:TextBox ID="txtPlayer" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                </div>

                                <div class="col-4 col-md-4 pt-3 mt-1">
                                    <asp:Button ID="lnkPlayerSearch" CssClass="btn btn-sm btn-info" OnClick="lnkPlayerSearch_Click" Text="Search" runat="server" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col col-md text-center">
                                    <asp:Label ID="lblPlayerName" runat="server" Text="" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col col-md text-center">
                                    <asp:Label ID="lblerrorMessage" runat="server" Text="" CssClass="error" />
                                </div>
                            </div>
                        </div>

                        <div class="modal-footer text-right">
                            <asp:Button ID="btnRemovePlayers" CssClass="btn btn-sm btn-danger" Text="Remove" Enabled="false" runat="server" OnClientClick="return ConfirmationForRemovePlayer();" OnClick="btnRemovePlayers_Click" />
                            <asp:Button ID="btnRemoveAllPlayer" CssClass="btn btn-sm btn-danger" Text="Remove All Players" runat="server" Enabled="false"
                                OnClientClick="return confirm('Are you sure you want to remove all players from all segments within this campaign?');" OnClick="btnRemoveAllPlayer_Click" />
                            <asp:Button ID="btnCancelPlayer" CssClass="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancelPlayer_Click" />
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div class="modal fade" id="dvEmailNotification">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title" id="modelTitle3">Email Notification</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel ID="updEmailNotification" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row form-group">
                                <div class="col-5 col-md-5">
                                    <div class="form-check">
                                        <asp:CheckBox ID="chkEmailNotification" runat="server" Checked="false" OnClick="javascript: CheckNotification(this);" />
                                        <asp:Label ID="lblEmailNotification" runat="server" Text="Send Notification To" />
                                    </div>
                                </div>

                                <div class="col col-md">
                                    <asp:DropDownList ID="ddlEmailNotification" runat="server" CssClass="form-control form-control-sm" Enabled="false">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col col-md">
                                    <asp:Label ID="lblPreApprovalMessage" runat="server" Text="Pre-Approval Message Preview" />
                                </div>
                            </div>
                            <div class="row form-group border rounded">
                                <div id="PreApprovalMessage" class="col col-md scroll-y" style="height: 120px;" runat="server"></div>
                            </div>

                            <div class="row">
                                <div class="col col-md">
                                    <asp:Label ID="lblPostApprovalMessage" runat="server" Text="Post-Approval Message Preview" /></td>
                                </div>
                            </div>
                            <div class="row form-group border rounded">
                                <div id="PostApprovalMessage" class="col col-md scroll-y" style="height: 120px;" runat="server"></div>

                            </div>

                            <div class="row form-group">
                                <div class="col col-md text-center">
                                    <asp:Label ID="lblEmailError" runat="server" Text="" CssClass="error" />
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer text-right">
                            <asp:Button ID="btnCancelEmailNotification" CssClass="btn btn-sm btn-secondary" OnClick="btnCancelEmailNotification_Click" Text="Cancel" runat="server" />

                            <asp:Button ID="btnSaveEmailNotification" OnClick="btnSaveEmailNotification_Click" CssClass="btn btn-sm btn-info" Text="Save" runat="server" />
                        </div>

                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div class="ig-dialogEmailNotification">
        <ig:WebDialogWindow ID="wdgEmailNotification1" runat="server" Modal="True"
            WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                </Template>
            </ContentPane>
            <Header CaptionText="Email Notification" BackColor="#001F5F">
                <CloseBox Visible="false" />
            </Header>
        </ig:WebDialogWindow>
    </div>
    <asp:HiddenField runat="server" ID="hdnPackageId" />
    <div class="ig-dialog noHeight">
        <ig:WebDialogWindow ID="wdwBCOPackages" runat="server" Modal="True"
            Width="600px" WindowState="Hidden" InitialLocation="Centered">
            <%--Height="540px"--%>
            <Header CaptionText="BCO Package" Height="30" BackColor="#001F5F">
            </Header>
            <%--CssClass="popup-header bg-color"--%>
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlBCOPackage" runat="server" Width="100%" CssClass="bgPopUpColor">
                        <div style="width: 80%; padding-left: 30px;" align="center">
                            <table width="100%" class="bgPopUpColor" border="0">
                                <tr>
                                    <td>
                                        <label style="display: block;">
                                            Name:
                                        </label>
                                        <asp:TextBox ID="txtName" class="form-control" runat="server" Width="500px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>

                                        <div id="basicScheduletimeBCO">
                                            <div class=" form-group clearfix row startTime">
                                                <div class="col-md-12">
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td style="width: 50%;">
                                                                <span style="display: block; font-weight: bold;">Start Date:</span>
                                                            </td>
                                                            <td style="width: 50%;">
                                                                <span style="display: block; font-weight: bold;">End Date:</span>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <div class='col-md-6'>
                                                    <div class="form-group">
                                                        <div class='input_groupaddone ' style="width: 200px;">
                                                            <asp:TextBox ID="txtStartDateBCO" class="form-control date start" runat="server" onkeypress="return false;" />
                                                            <span class="calendar-wrapper" id="startDateBCO" runat="server">
                                                                <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class='col-md-6' style="padding-left: 6px;">
                                                    <div class="form-group">
                                                        <div class='input_groupaddone' style="width: 200px;">
                                                            <asp:TextBox ID="txtEndDateBCO" class="form-control date start" runat="server" onkeypress="return false;" />
                                                            <span class="calendar-wrapper" id="endDateBCO" runat="server">
                                                                <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class=" form-group clearfix row endTime">
                                                <div class="col-md-12">
                                                    <table style="width: 100%;">
                                                        <tr>
                                                            <td style="width: 50%;">
                                                                <span style="display: block; font-weight: bold;">Display Start Date:
                                                                </span>
                                                            </td>
                                                            <td style="width: 50%; line-height: 15px; padding-left: -13px;">
                                                                <span style="display: block; font-weight: bold;">Display End Date:
                                                                </span>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                                <div class='col-md-6'>
                                                    <div class="form-group">
                                                        <div class='input_groupaddone' style="width: 200px;">
                                                            <asp:TextBox ID="txtDisplayStartDateBCO" class="form-control date end" runat="server" onkeypress="return false;" />
                                                            <span class="calendar-wrapper" id="displayStartDateBCO" runat="server">
                                                                <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>

                                                        </div>
                                                    </div>
                                                </div>
                                                <div class='col-md-6' style="padding-left: 6px;">
                                                    <div class="form-group">
                                                        <div class='input_groupaddone' style="width: 200px;">
                                                            <asp:TextBox ID="txtDisplayEndDateBCO" class="form-control date end" runat="server" onkeypress="return false;" />
                                                            <span class="calendar-wrapper" id="displayEndDateBCO" runat="server">
                                                                <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <label style="display: block;">
                                            Description:
                                        </label>
                                        <asp:TextBox ID="txtDescription" MaxLength="50" class="form-control" runat="server" TextMode="MultiLine" Width="500px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <label style="display: block;">
                                            Disclaimer:
                                        </label>
                                        <asp:TextBox ID="txtDisclaimer" MaxLength="50" class="form-control" runat="server" TextMode="MultiLine" Width="500px" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <label style="display: block;">
                                            Friendly Date:
                                        </label>
                                        <asp:TextBox ID="txtFriendlyDate" MaxLength="50" class="form-control" runat="server" Width="500px" />


                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblErrorBCO" runat="server" CssClass="error-msg" ForeColor="Red"></asp:Label>
                                        <asp:Button ID="btnPackageSave" CssClass="GoRight btn btnBlack" Text="Save" runat="server"
                                            Style="width: 100px; margin-right: 2px; margin-left: 2px;" OnClick="btnPackageSave_Click" />

                                        <asp:Button ID="btnPackageCancel" CssClass="GoRight btn btnBlack" Text="Cancel" runat="server"
                                            Style="width: 100px; margin-right: 2px; margin-left: 2px;" OnClick="btnPackageCancel_Click"></asp:Button>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
        </ig:WebDialogWindow>
    </div>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <%--For BCO Package--------------- --%>

    <script type="text/javascript">
        $(document).ready(function () {

            $(document).on('click', '#startDateBCO', function () {
                $(this).datepicker().on('changeDate', dateChangedStartBCO);

            })

            $(document).on('click', '#endDateBCO', function () {
                $(this).datepicker().on('changeDate', dateChangedendBCO);
            })

            $(document).on('click', '#displayStartDateBCO', function () {
                $(this).datepicker().on('changeDate', DisplayStartDateBCO);

            })
            $(document).on('click', '#displayEndDateBCO', function () {
                $(this).datepicker().on('changeDate', DisplayEndDateBCO);

            })

            $(document).on('click', '#friendlyDate', function () {
                $(this).datepicker().on('changeDate', FriendlyDate);

            })




            function dateChangedStartBCO(ev) {
                $(this).datepicker('hide');
                if (ev.date != undefined) {
                    var date = ev.date.toString();
                    var year = date.slice(-4),
                        month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                            'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                        day = date.substr(8, 2);

                    if (year == 'ime)') {
                        year = date.substr(11, 4)
                    }
                    var output = month + '/' + day + '/' + year;
                    document.getElementById("<%=txtStartDateBCO.ClientID%>").value = output;

                }
            }

            function dateChangedendBCO(ev) {
                $(this).datepicker('hide');
                if (ev.date != undefined) {
                    var date = ev.date.toString();
                    var year = date.slice(-4),
                        month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                            'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                        day = date.substr(8, 2);

                    if (year == 'ime)') {
                        year = date.substr(11, 4)
                    }
                    var output = month + '/' + day + '/' + year;
                    document.getElementById("<%=txtEndDateBCO.ClientID%>").value = output;

                }
            }



            function DisplayEndDateBCO(ev) {
                $(this).datepicker('hide');
                if (ev.date != undefined) {
                    var date = ev.date.toString();
                    var year = date.slice(-4),
                        month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                            'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                        day = date.substr(8, 2);

                    if (year == 'ime)') {
                        year = date.substr(11, 4)
                    }
                    var output = month + '/' + day + '/' + year;
                    document.getElementById("<%=txtDisplayEndDateBCO.ClientID%>").value = output;

                }
            }

            function DisplayStartDateBCO(ev) {
                $(this).datepicker('hide');
                if (ev.date != undefined) {
                    var date = ev.date.toString();
                    var year = date.slice(-4),
                        month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                            'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                        day = date.substr(8, 2);

                    if (year == 'ime)') {
                        year = date.substr(11, 4)
                    }
                    var output = month + '/' + day + '/' + year;
                    document.getElementById("<%=txtDisplayStartDateBCO.ClientID%>").value = output;

                }
            }

            function FriendlyDate(ev) {
                $(this).datepicker('hide');
                if (ev.date != undefined) {
                    var date = ev.date.toString();
                    var year = date.slice(-4),
                        month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                            'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                        day = date.substr(8, 2);

                    if (year == 'ime)') {
                        year = date.substr(11, 4)
                    }
                    var output = month + '/' + day + '/' + year;
                    document.getElementById("<%=txtFriendlyDate.ClientID%>").value = output;

                }
            }


            $(document).ready(function () {
                $('#startDateBCO').datepicker();
                $('#endDateBCO').datepicker();
                $('#displayStartDateBCO').datepicker();
                $('#displayEndDateBCO').datepicker();
                $('#friendlyDate').datepicker();

            });

            $('#basicScheduletimeBCO .date').datepicker({
                'format': 'm/d/yyyy',
                'autoclose': true
            });



        });

        function showPopup(type) {
            if (type == 'offer') {
                $("#dvCampaignOfferPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (type == 'auth') {
                $("#dvAuthorizeModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            else if (type == 'email') {
                $("#dvEmailNotification").modal({ backdrop: 'static', keyboard: false });

                //wdgEmailNotification
            }
        }

        function hidePopup(type) {
            if (type == 'offer') {
                $("#dvCampaignOfferPopup").modal('hide');
            }
            else if (type == 'auth') {
                $("#dvAuthorizeModalPopup").modal('hide');
            }
            else if (type == 'email') {
                $("#dvEmailNotification").modal('hide');
            }
        }

    </script>
    <script language="javascript" type="text/javascript">
        function CheckNotification(obj) {
            var ddlEmailNotification = document.getElementById('<%=ddlEmailNotification.ClientID %>');
            var lblEmailError = document.getElementById('<%=lblEmailError.ClientID %>');
            lblEmailError.innerHTML = '';
            ddlEmailNotification.selectedIndex = 0;
            ddlEmailNotification.disabled = !obj.checked;
        }
    </script>

     <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
