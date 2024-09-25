<%@ Page Language="C#" EnableEventValidation="false" EnableViewStateMac="false" AutoEventWireup="true" CodeBehind="AwardEventPrizeRedemptionHistory.aspx.cs" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    Inherits="ATI.Loyalty.WebApp.AwardEventPrizeRedemptionHistoryPopup" %>

<%@ Register Src="~/UserControls/uc_CustomGridview.ascx" TagName="uc_CustomGridview" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="ContentHolder" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:UpdatePanel ID="updDashComp" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("PRIZE_REDEMPTION_HISTORY_HEADING") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                </button>
                            </div>
                        </div>

                        <div class="card-body">
                            <asp:Panel ID="pnlSerach" runat="server" DefaultButton="btnGetResult">
                                <div class="row form-group">
                                    <div class="col-2 col-md-2">
                                            <asp:DropDownList ID="ddlEvent" runat="server" CssClass="form-control form-control-sm searchable"/>
                                    </div>

                                    <div class="col-2 col-md-2">
                                        <asp:DropDownList ID="ddlStatus" runat="server" Width="100%" CssClass="form-control form-control-sm searchable" />
                                    </div>

                                    <div class="col-2 col-md-2">
                                        <asp:DropDownList ID="ddlDateRange" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlDateRange_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                    </div>

                                    <div class="col-2 col-md-2" id="dvFromDate" runat="server" visible="false">
                                        <div class="form-group">
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" placeholder="From Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-2 col-md-2" id="dvToDate" runat="server" visible="false">
                                        <div class="form-group">
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" placeholder="To Date" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="col-1 col-md-1">
                                        <asp:Button ID="btnGetResult" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:SEARCH %>" OnClick="btnGetResult_Click"></asp:Button>
                                    </div>

                                    <div class="col0 col-md0">
                                        <asp:Button ID="btnClearFilter" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CLEAR_FILTER %>" OnClick="btnClearFilter_Click"></asp:Button>
                                    </div>
                                </div>
                            </asp:Panel>
                            <div class="row">
                                <div class="col form-group text-center">
                                    <asp:Label ID="lblSearchStatus" runat="server" ForeColor="Red" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">

                <div id="dvGrid" class="table-responsive p-0 gridview">
                    <uc1:uc_CustomGridview ID="uc_CustomGridview1" runat="server" OnRowDataBound="uc_CustomGridview1_RowDataBound" OnPageIndexChanged="uc_CustomGridview1_PageIndexChanged"  OnSelectedIndexChanged="uc_CustomGridview1_SelectedIndexChanged" OnDeleting="uc_CustomGridview1_Deleting" ActionText="Return" ActionCss="btn btn-sm btn-default" /> 
                    
                </div>

            </div>
            <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">       

        function StopParent() {
            parent.IdStopTimer.click();
        }
        $(document).ready(function () {

            $("#ctl00_ContentPlaceHolder1_ddlDateRange").change(function () {
                $('#ctl00_ContentPlaceHolder1_txtStartDate').val('');
                $('#ctl00_ContentPlaceHolder1_txtEndDate').val('');
                $('#ctl00_ContentPlaceHolder1_dvFromDate').hide();
                $('#ctl00_ContentPlaceHolder1_dvToDate').hide();
                var selectedText = $.trim($("#ctl00_ContentPlaceHolder1_ddlDateRange option:selected").text());
                var selectedVal = $.trim($("#ctl00_ContentPlaceHolder1_ddlDateRange option:selected").val());
                if (selectedVal != "0" && selectedText == 'Custom') {
                    $('#ctl00_ContentPlaceHolder1_dvFromDate').show();
                    $('#ctl00_ContentPlaceHolder1_dvToDate').show();
                }
            });

            var parameter = Sys.WebForms.PageRequestManager.getInstance();

            parameter.add_endRequest(function () {
                $("#ctl00_ContentPlaceHolder1_ddlDateRange").change(function () {
                    $('#ctl00_ContentPlaceHolder1_txtStartDate').val('');
                    $('#ctl00_ContentPlaceHolder1_txtEndDate').val('');
                    $('#ctl00_ContentPlaceHolder1_dvFromDate').hide();
                    $('#ctl00_ContentPlaceHolder1_dvToDate').hide();
                    var selectedText = $.trim($("#ctl00_ContentPlaceHolder1_ddlDateRange option:selected").text());
                    var selectedVal = $.trim($("#ctl00_ContentPlaceHolder1_ddlDateRange option:selected").val());
                    if (selectedVal != "0" && selectedText == 'Custom') {
                        $('#ctl00_ContentPlaceHolder1_dvFromDate').show();
                        $('#ctl00_ContentPlaceHolder1_dvToDate').show();
                    }
                });
            });
        });
        function RenderDatePicker() {
            $("#ctl00_ContentPlaceHolder1_txtStartDate").datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#endDate').datepicker('setStartDate', null);
            });

            $("#endDate").datepicker({
                format: 'dd-mm-yyyy',
                autoclose: true
            }).on('clearDate', function (selected) {
                $('#ctl00_ContentPlaceHolder1_txtStartDate').datepicker('setEndDate', null);
            });

            var startDate = $("#ctl00_ContentPlaceHolder1_txtStartDate").val();
            if (startDate != undefined && startDate != '') {
                var selectedStartDate = startDate.split('-').reverse().join('/');
                var newDate = new Date(selectedStartDate);
                newDate.setDate(newDate.getDate() + 1)
            }

            var endDate = $("#txtEndDate").val();
            if (endDate != undefined && endDate != '') {
                var selectedEndDate = endDate.split('-').reverse().join('/');
                var newDate = new Date(selectedEndDate);
                newDate.setDate(newDate.getDate() - 1)
            }
        }


    </script>
</asp:Content>
