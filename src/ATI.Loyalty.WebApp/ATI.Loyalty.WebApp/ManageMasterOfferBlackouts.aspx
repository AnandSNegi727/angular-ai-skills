<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageMasterOfferBlackouts.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageMasterOfferBlackouts" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
        Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

    <style type="text/css">
        .endTime .input-group-text {
            padding: .375rem .55rem !important;
        }
        .darkbg {
            background-color: #0c0c0c !important;
            color: #ffff;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="MidContentSection">
        <div class="row">
            <div class="col-12 col-md-12">
                <div class="card card-outline card-info">
                    <div class="card-header">
                        <h3 class="card-title" id="dvBCofferBlacout" runat="server"></h3>
                        <div class="card-tools">
                            <asp:LinkButton ID="lnkAddNewBlackout" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Segment" OnClick="lnkAddNewBlackout_Click">
                           <i class="fa fa-plus"></i>     
                            </asp:LinkButton>
                        </div>
                    </div>

                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-3 col-md-3">
                                <asp:Panel ID="pnlSearch" runat="server" DefaultButton="linkbtnSearch">
                                    <div class="card equlaHeight">
                                        <div class="card-body">
                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    <asp:LinkButton ID="linkButtonFilters" Text="Clear Filters" class="clearFilter" runat="server"
                                                        OnClick="linkButtonFilters_Click" CssClass="btn btn-block btn-sm btn-secondary"></asp:LinkButton>
                                                </div>
                                                <div class="col col-md">
                                                    <asp:LinkButton ID="linkbtnSearch" Text="Search" class="clearFilter" runat="server"
                                                        OnClick="linkbtnSearch_Click" CssClass="btn btn-block btn-sm btn-info" Visible="true"></asp:LinkButton>
                                                </div>
                                            </div>

                                            <div id="dateSection">
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        Exists within Start Date
                                                        <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input date start" data-target="#startDate" />
                                                            <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        Exists within End Date
                                                        <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input date end" data-target="#endDate" />
                                                            <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    Status
                                                    <ig:WebDropDown CssClass="form-control form-control-sm" ID="wddStatus" runat="server" EnablePaging="false" ValueField="ID" TextField="Name" class="form-control" DropDownContainerHeight="60px" DropDownContainerWidth="132px" EnableAutoCompleteFirstMatch="false" EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true" EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true">
                                                        <ClientEvents SelectionChanged="WebDropDown1_SelectionChanged" />
                                                    </ig:WebDropDown>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                            <div class="col-3 col-md-3">

                                <div class="card equlaHeight">
                                    <div class="card-header">
                                        <h3 class="card-title">Excluded Time Periods</h3>
                                    </div>

                                    <div class="card-body">
                                        <div class="row form-group">
                                            <div class="col col-md">
                                                Select a Excluded Time Period
                                                <div class="inner_content_divScroll">
                                                    <asp:RadioButtonList ID="rblistBlackouts" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblistBlackouts_SelectedIndexChanged">
                                                    </asp:RadioButtonList>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                            </div>
                            <div class="col-6 col-md-6">
                                <asp:Panel ID="pnlOfferBlackout" runat="server">
                                    <div class="card equlaHeight">
                                        <div class="card-header">
                                            <h3 class="card-title">Excluded Time Period Detail</h3>
                                        </div>
                                        <div class="card-body">
                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    Excluded Time Period Type
                                                <asp:DropDownList ID="ddlScheduleType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlScheduleType_SelectedIndexChanged">
                                                    <asp:ListItem Text="Fixed" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="Repeating" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                                </div>
                                                <div class="col col-md">
                                                    Excluded Time Period Name
                                                <asp:TextBox ID="txtBlackOutName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                            </div>

                                            <asp:Panel ID="pnlDateTime" runat="server">
                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        Start Date/time
                                                    <div class="input-group date datePicker" id="startDate1" data-target-input="nearest">
                                                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input date start" data-target="#startDate1" />
                                                        <div class="input-group-append" data-target="#startDate1" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                    </div>
                                                    <div class="col col-md mt-3 pt-1">
                                                        <div class="input-group date timePicker" id="startTime1" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#startTime1"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#startTime1" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col col-md">
                                                        End Date/time
                                                     <div class="input-group date datePicker" id="endDate1" data-target-input="nearest">
                                                         <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input date start" data-target="#endDate1" />
                                                         <div class="input-group-append" data-target="#endDate1" data-toggle="datetimepicker">
                                                             <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                         </div>
                                                     </div>
                                                    </div>
                                                    <div class="col col-md mt-3 pt-1">
                                                        <div class="input-group date timePicker" id="endTime1" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#endTime1"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#endTime1" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlDays" runat="server">
                                                <div class="row">
                                                    <div class="col-3 col-md-3"></div>
                                                    <div class="col col-md">
                                                        <label>Start Time</label>
                                                    </div>

                                                    <div class='col col-md'>
                                                        <label>End Time</label>
                                                    </div>

                                                    <div class='col col-md'>
                                                        <label>All Day</label>
                                                    </div>
                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col-3 col-md-3">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk1" runat="server" onclick="return dayCheckedChange1();" Text="Monday" />
                                                        </div>
                                                    </div>

                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime1" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime1" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime1" ClientIDMode="Static"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#dStartTime1" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime1" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime1" CssClass="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime1" ClientIDMode="Static"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#dEndTime1" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkMondayAllDay" onclick="return CheckedChange1();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk2" runat="server" onclick="return dayCheckedChange2();" Text="Tuesday" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime2" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime2" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime2" ClientIDMode="Static"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#dStartTime2" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime2" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime2" CssClass="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime2" ClientIDMode="Static"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#dEndTime2" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkTuesdayAllDay" onclick="return CheckedChange2();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk3" runat="server" onclick="return dayCheckedChange3();" Text="Wednesday" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime3" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime3" class="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime3" />
                                                            <div class="input-group-append" data-target="#dStartTime3" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime3" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime3" class="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime3" />
                                                            <div class="input-group-append" data-target="#dEndTime3" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkWednesdayAllDay" onclick="return CheckedChange3();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk4" runat="server" onclick="return dayCheckedChange4();" Text="Thursday" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime4" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime4" class="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime4" />
                                                            <div class="input-group-append" data-target="#dStartTime4" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime4" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime4" class="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime4" />
                                                            <div class="input-group-append" data-target="#dEndTime4" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkThursdayAllDay" onclick="return CheckedChange4();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk5" runat="server" onclick="return dayCheckedChange5();" Text="Friday" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime5" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime5" class="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime5" />
                                                            <div class="input-group-append" data-target="#dStartTime5" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime5" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime5" class="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime5" />
                                                            <div class="input-group-append" data-target="#dEndTime5" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkFridayAllDay" onclick="return CheckedChange5();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk6" runat="server" onclick="return dayCheckedChange6();" Text="Saturday" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime6" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime6" class="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime6" />
                                                            <div class="input-group-append" data-target="#dStartTime6" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime6" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime6" class="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime6" />
                                                            <div class="input-group-append" data-target="#dEndTime6" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkSaturdayAllDay" onclick="return CheckedChange6();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row form-group endTime inlineLabel">
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chk7" runat="server" onclick="return dayCheckedChange7();" Text="Sunday" />
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dStartTime7" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime7" class="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#dStartTime7" />
                                                            <div class="input-group-append" data-target="#dStartTime7" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>

                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="input-group date timePicker" id="dEndTime7" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime7" class="form-control form-control-sm datetimepicker-input time end" runat="server" data-target="#dEndTime7" />
                                                            <div class="input-group-append" data-target="#dEndTime7" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col col-md">
                                                        <div class="form-check">
                                                            <asp:CheckBox ID="chkSundayAllDay" onclick="return CheckedChange7();" runat="server"
                                                                Text="" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <div class="row form-group">
                                                <div class="col-6 col-md-6">
                                                    Status
                                                <asp:DropDownList ID="ddlStatus" runat="server" class="form-control form-control-sm">
                                                    <asp:ListItem Value="1">Active</asp:ListItem>
                                                    <asp:ListItem Value="0">Inactive</asp:ListItem>
                                                </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col col-md text-center">
                                                    <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" class="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancel_Click"></asp:Button>
                                            <asp:Button ID="btnSave" class="btn btn-sm btn-info" Text="Save" runat="server" OnClick="btnSave_Click"></asp:Button>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

       
        <asp:HiddenField ID="hdnOfferMasterID" runat="server" />
        <asp:HiddenField ID="hdnBlackOutOfferID" runat="server" />
        <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
    </div>

    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $(".time.start").each(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).removeClass("darkbg");
                }
            });

            $(".time.start").change(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).removeClass("darkbg");
                }
            });

            $(".time.end").each(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).removeClass("darkbg");
                }
            });

            $(".time.end").change(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).removeClass("darkbg");
                }
            });

        });

    </script>
    <script type="text/javascript">        
        $(function () {
            $('.inner_content_divScroll').slimScroll({
                height: '600px'
            });
        });

        function check() {
            document.getElementById("myCheck").checked = true;
        }

        //$('#FilterStartDate').timepicker();
        function SuccessMessage(msg) {
            ShowAlertModalPopup('', 'Manage Offer Excluded Time Period', msg);
            AutoClose();
        }

        function Close() {
            parent.hideModalPopup("dvSuccessCommonModalPopup");
            $('#dvSuccessCommonModalPopup').modal('hide');

        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }

        function ShowAlertModalPopup(type, title, msg) {
            $('#dvCommonModalPopupHeader').removeClass('bg-warning');
            if (type == 'warn') {
                $('#dvCommonModalPopupHeader').addClass('bg-warning');
                $('#dvCommonModalPopupHeader').removeClass('bg-info');
            }

            $("#dvSuccessCommonModalPopup .modal-title").html(title);
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function WebDropDown1_SelectionChanged(sender, eventArgs) {
            clearSelection();
            var selectedStatus = "";
            var items1 = eventArgs.getNewSelection();
            var count = items1.length;
            var items2 = $find("<%= wddStatus.ClientID %>").get_items();
            for (var i = 0; i < count; i++) {
                var value = eventArgs.getNewSelection()[i].get_value();
                selectedStatus = value + ',' + selectedStatus;
            }
            $('#hdnStatus').val(selectedStatus);
        }

        function disableTexboxes() {

            if (document.getElementById("<%= chkMondayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkMondayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);
                }
            }
            if (document.getElementById("<%= chkTuesdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkWednesdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkThursdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkFridayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkFridayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkSaturdayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);

                }
            }
            if (document.getElementById("<%= chkSundayAllDay.ClientID %>") != null) {
                var val = document.getElementById("<%= chkSundayAllDay.ClientID %>").checked;
                if (val == true) {
                    document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                    document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);

                }
            }

        }
        function clearSelection() {

            var MyDropdown = $find("<%=wddStatus.ClientID%>");
            var item = MyDropdown.get_selectedItem();
            if (item != null) {
                item.unselect();
                item.inactivate();
            }
        }

        function dayCheckedChange1() {
            var val = document.getElementById("<%= chk1.ClientID %>").checked;
            var st1 = document.getElementById("<%= txtStartTime1.ClientID %>");
            var et1 = document.getElementById("<%= txtEndTime1.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkMondayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("readonly");
                $(st1).removeClass("darkbg");
                $(et1).removeClass("darkbg");
            }
        }
        function dayCheckedChange2() {
            var val = document.getElementById("<%= chk2.ClientID %>").checked;
            var st2 = document.getElementById("<%= txtStartTime2.ClientID %>");
            var et2 = document.getElementById("<%= txtEndTime2.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("readonly");
                $(st2).removeClass("darkbg");
                $(et2).removeClass("darkbg");
            }
        }

        function dayCheckedChange3() {
            var val = document.getElementById("<%= chk3.ClientID %>").checked;
            var st3 = document.getElementById("<%= txtStartTime3.ClientID %>");
            var et3 = document.getElementById("<%= txtEndTime3.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("readonly");
                $(st3).removeClass("darkbg");
                $(et3).removeClass("darkbg");
            }
        }

        function dayCheckedChange4() {
            var val = document.getElementById("<%= chk4.ClientID %>").checked;
            var st4 = document.getElementById("<%= txtStartTime4.ClientID %>");
            var et4 = document.getElementById("<%= txtEndTime4.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("readonly");
                $(st4).removeClass("darkbg");
                $(et4).removeClass("darkbg");
            }
        }

        function dayCheckedChange5() {
            var val = document.getElementById("<%= chk5.ClientID %>").checked;
            var st5 = document.getElementById("<%= txtStartTime5.ClientID %>");
            var et5 = document.getElementById("<%= txtEndTime5.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkFridayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("readonly");
                $(st5).removeClass("darkbg");
                $(et5).removeClass("darkbg");
            }
        }

        function dayCheckedChange6() {
            var val = document.getElementById("<%= chk6.ClientID %>").checked;
            var st6 = document.getElementById("<%= txtStartTime6.ClientID %>");
            var et6 = document.getElementById("<%= txtEndTime6.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("readonly");
                $(st6).removeClass("darkbg");
                $(et6).removeClass("darkbg");
            }
        }

        function dayCheckedChange7() {
            var val = document.getElementById("<%= chk7.ClientID %>").checked;
            var st7 = document.getElementById("<%= txtStartTime7.ClientID %>");
            var et7 = document.getElementById("<%= txtEndTime7.ClientID %>");
            if (!val) {
                document.getElementById("<%= chkSundayAllDay.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("readonly");
                $(st7).removeClass("darkbg");
                $(et7).removeClass("darkbg");
            }
        }

        function CheckedChange1() {
            var val = document.getElementById("<%= chkMondayAllDay.ClientID %>").checked;
            var et1 = document.getElementById("<%= txtEndTime1.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk1.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "11:59 PM";
                //$(et1).parent('div').addClass("darkbg");
                $(et1).addClass("darkbg");
                document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);


            }
            else {
                document.getElementById("<%= chk1.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("readonly");
                $(et1).removeClass("darkbg");
            }
        }

        function CheckedChange2() {
            var val = document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked;
            var et2 = document.getElementById("<%= txtEndTime2.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk2.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "11:59 PM";
                $(et2).addClass("darkbg");
                document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk2.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("readonly");
                $(et2).removeClass("darkbg");
            }
        }

        function CheckedChange3() {
            var val = document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked;
            var et3 = document.getElementById("<%= txtEndTime3.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk3.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "11:59 PM";
                $(et3).addClass("darkbg");
                document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk3.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("readonly");
                $(et3).removeClass("darkbg");
            }
        }
        function CheckedChange4() {
            var val = document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked;
            var et4 = document.getElementById("<%= txtEndTime4.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk4.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "11:59 PM";
                $(et4).addClass("darkbg");
                document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk4.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("readonly");
                $(et4).removeClass("darkbg");
            }
        }
        function CheckedChange5() {
            var val = document.getElementById("<%= chkFridayAllDay.ClientID %>").checked;

            var et5 = document.getElementById("<%= txtEndTime5.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk5.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "11:59 PM";
                $(et5).addClass("darkbg");
                document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk5.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("readonly");
                $(et5).removeClass("darkbg");

            }
        }
        function CheckedChange6() {
            var val = document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked;
            var et6 = document.getElementById("<%= txtEndTime6.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk6.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "11:59 PM";
                $(et6).addClass("darkbg");
                document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk6.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("readonly");
                $(et6).removeClass("darkbg");
            }
        }
        function CheckedChange7() {
            var val = document.getElementById("<%= chkSundayAllDay.ClientID %>").checked;
            var et7 = document.getElementById("<%= txtEndTime7.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk7.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "11:59 PM";
                $(et7).addClass("darkbg");
                document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk7.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("readonly");
                $(et7).removeClass("darkbg");
            }
        }

        $(document).ready(function () {
            $('#hdnStatus').val();
            function WebDropDown1_SelectionChanged(sender, eventArgs) {
                clearSelection();
                var selectedStatus = "";
                var items1 = eventArgs.getNewSelection();
                var count = items1.length;
                var items2 = $find("<%= wddStatus.ClientID %>").get_items();
                for (var i = 0; i < count; i++) {
                    items2._control.selectItemByIndex(items1[i].get_index(), false, true);
                }
            }
        });

        $(document).on('click', '#startDate', function () {
            // $(this).datepicker().on('changeDate', dateChangedStartDate);


        })

        $(document).on('click', '#endDate', function () {
            //$(this).datepicker().on('changeDate', dateChangedendDate);

        })

        function dateChangedStartDate(ev) {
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
                document.getElementById("<%=txtStartDate.ClientID%>").value = output;
                CompareDatesStartNew();
            }
        }

        function dateChangedendDate(ev) {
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
                document.getElementById("<%=txtEndDate.ClientID%>").value = output;
                CompareDatesEnd();
            }
        }

        function CompareDatesEnd() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                SuccessMessage('End date cannot be less than Start Date');
                document.getElementById("<%=txtEndDate.ClientID%>").value = "";
            }
        }

        function CompareDatesStartNew() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtEndDate.ClientID%>").value = dateStart;
            }
        }

        $(document).on('click', '#existStartDate', function () {
            //$(this).datepicker().on('changeDate', dateChangedStart);


        })

        $(document).on('click', '#existEndDate', function () {
            //$(this).datepicker().on('changeDate', dateChangedend);

        })

        function dateChangedStart(ev) {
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
                document.getElementById("<%=txtStartDateFilter.ClientID%>").value = output;
                CompareDatesStart();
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

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = output;
                CompareDates();
            }
        }

        function CompareDates() {
            var dateStart = document.getElementById("<%=txtStartDateFilter.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDateFilter.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                SuccessMessage('End date cannot be less than Start Date');
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = "";
            }
        }

        function CompareDatesStart() {
            var dateStart = document.getElementById("<%=txtStartDateFilter.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDateFilter.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = dateStart;
            }
        }
        $(document).ready(function () {
            //$('#startDate').datepicker();
            //$('#endDate').datepicker();
            //$('#existStartDate').datepicker();
            //$('#existEndDate').datepicker();
        });

        // initialize input widgets first
        //$('#basicScheduletime .time').timepicker({
        //    'showDuration': true,
        //    'timeFormat': 'g:ia'
        //});

        //$('#basicScheduletime .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        // initialize datepair
        var basicExampleEl = document.getElementById('basicScheduletime');
        // var datepair = new Datepair(basicExampleEl);

        // initialize input widgets first
        //$('#dateSection .time').timepicker({
        //    'showDuration': true,
        //    'timeFormat': 'g:ia'
        //});

        //$('#dateSection .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        // initialize datepair
        var basicExampleEl = document.getElementById('dateSection');
        //var datepair = new Datepair(basicExampleEl);

        var maxHeight = 0;

        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });

        $(".equlaHeight").height(maxHeight);</script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
