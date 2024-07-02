<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="AwardEventDetail.aspx.cs" Inherits="ATI.Loyalty.WebApp.AwardEventDetail" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/UserControls/uc_CustomDataList.ascx" TagPrefix="uc" TagName="ucCustom" %>
<%@ Register Src="~/UserControls/uc_GroupSearchView.ascx" TagName="uc_GroupSearchView" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


    <style type="text/css">
        .night {
            background: #000 url(/Images/night.png) no-repeat right !important;
        }

        .downloadLink {
            margin-left: 340px;
        }

        .sameBtnSize {
            width: 90px;
        }

        .setHeight {
            height: 35px !important;
        }

        .input-group-text {
            font-size: .875rem !important;
            z-index: 0 !important;
        }
    </style>

    <script type="text/javascript">

        function pageLoad() {
            var contentID = "ctl00_ContentPlaceHolder1_";
            if ($("#" + contentID + "ddlRedemptionPeriodType").val() == "1" || $("#" + contentID + "ddlRedemptionPeriodType").val() == 'undefined') {
                $("#chkRedemptionWeekDays").hide();
            }
            else {
                $("#chkRedemptionWeekDays").show();
            }
            if ($("#" + contentID + "ddlEarningPeriodType").val() == "1" || $("#" + contentID + "ddlRedemptionPeriodType").val() == 'undefined') {
                $("#chkEarningWeekDays").hide();
            }
            else {
                $("#chkEarningWeekDays").show();
            }
        }

        $(document).ready(function () {

            var earningDdl = document.getElementById('<%= ddlEarningPeriodType.ClientID %>');
            var redemptionDdl = document.getElementById('<%= ddlRedemptionPeriodType.ClientID %>');

            CheckBoxListVisibilityToggler(earningDdl, 'chkEarningWeekDays');
            CheckBoxListVisibilityToggler(redemptionDdl, 'chkRedemptionWeekDays');

            OnPrintCheckChanged();

            var contentID = "ctl00_ContentPlaceHolder1_";
            var lengthChkBoxEarning = $("#chkRedemptionWeekDays > tbody > tr > td").length;
            var chkEarning = "#chkEarningWeekDays_";
            var chkRedemption = "#chkRedemptionWeekDays_";



            if ($("#ctl00_ContentPlaceHolder1_chkSameAsEarningPeriod").is(':checked')) {
                IsDisabled(contentID, true);
                if ($("#" + contentID + "ddlRedemptionPeriodType").val() == "2") {
                    for (var i = 0; i < lengthChkBoxEarning - 1; i++) {
                        $(chkRedemption + i).attr('disabled', true);
                    }
                }
            }

            $("#" + contentID + "ddlEarningPeriodType").change(function () {
                chkChangedTrue();
            });

            $("#chkEarningWeekDays").change(function () {
                chkChangedTrue();
            });

            $("#" + contentID + "txtEarningPeriodFromDate").blur(function () {
                chkChangedTrue();
            });

            $("#" + contentID + "txtEarningPeriodToDate").blur(function () {
                chkChangedTrue();
            });

            $("#" + contentID + "txtEarningPeriodFromTime").change(function () {
                chkChangedTrue();
            });
            $("#" + contentID + "txtEarningPeriodToTime").change(function () {
                chkChangedTrue();
            });


            $("#" + contentID + "chkSameAsEarningPeriod").change(function () {
                if ($(this).is(':checked')) {
                    chkChangedTrue();
                }
                else {
                    IsDisabled(contentID, false);
                    for (var i = 0; i < lengthChkBoxEarning - 1; i++) {
                        $(chkRedemption + i).attr('disabled', false);
                        $(chkRedemption + i).prop('checked', false);
                    }
                    $("#" + contentID + "ddlRedemptionPeriodType").val(1);
                    $("#" + contentID + "txtRedemptionPeriodFromDate").val("");
                    $("#" + contentID + "txtRedemptionPeriodFromTime").val("");
                    $("#" + contentID + "txtRedemptionPeriodToDate").val("");
                    $("#" + contentID + "txtRedemptionPeriodToTime").val("");
                    $("#" + contentID + "txtRedemptionPeriodFromTime").removeClass('night');
                    $("#" + contentID + "txtRedemptionPeriodToTime").removeClass('night');
                    $("#" + contentID + "txtRedemptionPeriodFromTime").addClass('day');
                    $("#" + contentID + "txtRedemptionPeriodToTime").addClass('day');
                    if ($("#" + contentID + "ddlRedemptionPeriodType").val() == "1") {
                        $("#chkRedemptionWeekDays").hide();
                    }
                }

            });

            function chkChangedTrue() {
                if ($("#" + contentID + "chkSameAsEarningPeriod").is(':checked')) {
                    $("#" + contentID + "ddlRedemptionPeriodType").val($("#" + contentID + "ddlEarningPeriodType").val());
                    $("#" + contentID + "txtRedemptionPeriodFromDate").val($("#" + contentID + "txtEarningPeriodFromDate").val());
                    $("#" + contentID + "txtRedemptionPeriodFromTime").val($("#" + contentID + "txtEarningPeriodFromTime").val());
                    $("#" + contentID + "txtRedemptionPeriodToDate").val($("#" + contentID + "txtEarningPeriodToDate").val());
                    $("#" + contentID + "txtRedemptionPeriodToTime").val($("#" + contentID + "txtEarningPeriodToTime").val());


                    IsDisabled(contentID, true);
                    if ($("#" + contentID + "ddlRedemptionPeriodType").val() == "1") {
                        $("#chkRedemptionWeekDays").hide();
                    } else {
                        $("#chkRedemptionWeekDays").show();
                        for (var i = 0; i < lengthChkBoxEarning - 1; i++) {
                            $(chkRedemption + i).attr('disabled', true);
                            if ($(chkEarning + i).is(':checked'))
                                $(chkRedemption + i).prop('checked', true);
                            else
                                $(chkRedemption + i).prop('checked', false);
                        }
                    }
                    var txtfrn = document.getElementById("<%=txtRedemptionPeriodFromTime.ClientID%>");
                    var txtto = document.getElementById("<%=txtRedemptionPeriodToTime.ClientID%>");

                    //DayOrNight(txtfrn);
                    //DayOrNight(txtto);
                }
            }
        });

        function IsDisabled(contentID, isTrue) {
            $("#" + contentID + "ddlRedemptionPeriodType").attr('disabled', isTrue);
            $("#" + contentID + "txtRedemptionPeriodFromDate").attr('disabled', isTrue);
            $("#" + contentID + "txtRedemptionPeriodFromTime").attr('disabled', isTrue);
            $("#" + contentID + "txtRedemptionPeriodToDate").attr('disabled', isTrue);
            $("#" + contentID + "txtRedemptionPeriodToTime").attr('disabled', isTrue);
            $("#" + contentID + "img3").prop('disabled', isTrue);
            $("#" + contentID + "img4").prop('disabled', isTrue);
        }

        function PopDialog(id) {
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH + 90) / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
        }

        function dismissPop() {
            $('#mask').hide();
            $('.window').hide();
        }

        function ResetControls(controlId) {
            $(controlId).find('span').html("");
            $(controlId).find('input[type="text"]').val("");
            $(controlId).find('input[type="radio"]').removeAttr('checked');
            $(controlId).find('input[type="checkbox"]').removeAttr('checked');
        }

        function CheckBoxListVisibilityToggler(ddl, chkBoxLst) {
            var value = $('#' + ddl.id).val();
            var chkList = document.getElementById(chkBoxLst);
            if (chkList) {
                if (value == 1) {
                    $(chkList).hide();
                } else {
                    $(chkList).show();
                }
            }
        }

        function allowOnlyNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 96 || charCode > 105)) {
                return false;
            }
            return true;
        }

        function OnPrintCheckChanged() {

            if ($("#ctl00_ContentPlaceHolder1_chkCriteriaPrintTemplate").is(':checked'))
                $("#ctl00_ContentPlaceHolder1_ddlCriteriaPrintTemplate").attr('disabled', false);
            else
                $("#ctl00_ContentPlaceHolder1_ddlCriteriaPrintTemplate").attr('disabled', true);
        }

        function OnAccessTypeChanged() {
            var list = document.getElementById("<%=radBtnAccessType.ClientID%>");
            var inputs = list.getElementsByTagName("input");
            var selected;
            for (var i = 0; i < inputs.length; i++) {
                if (inputs[i].checked) {
                    selected = inputs[i];
                    break;
                }
            }
            if (selected) {
                if (selected.value == "1") {
                    document.getElementById("<%=divAddRemoveGroups.ClientID%>").style.display = '';
                }
                else {
                    document.getElementById("<%=divAddRemoveGroups.ClientID%>").style.display = 'none';
                }
            }
        }
    </script>

    <%-- ReSharper disable once ConditionIsAlwaysConst --%>
    <script type="text/javascript">


        function ShowAlertPopup(title, isError) {
            $("#alertModalPopup .modal-title").html(title);
            $("#alertModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseSaveMsg() {
            $('#alertModalPopup').modal('hide');
        }


        function AlertModalPopup(title) {
            $("#divAlertModalPopup .modal-title").html(title);
            $("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function LaunchGroupSearchPopup(title) {
            $("#divGroupSearchPopup .modal-title").html(title);
            $("#divGroupSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("EVENT_DETAIL") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:Panel ID="updPnl" runat="server" DefaultButton="btnApplyFilter">
                                <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search and Enter"
                                    CssClass="form-control form-control-sm mt-1">
                                </asp:TextBox>

                                <asp:LinkButton runat="server" ID="btnApplyFilter" CssClass="btn btn-sm btn-info displayNone" OnClick="btnApplyFilter_Click">
                                    <i class="fa fa-search" title="Search"></i>
                                </asp:LinkButton>

                                <div class="scroll-y" style="height: 650px;">
                                    <asp:GridView runat="server" ID="grdEventDetails" AutoGenerateColumns="false" CssClass="form-control form-control-sm"
                                        PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="3"
                                        DataKeyNames="ID" border="0px" BackColor="White" BorderStyle="Solid" BorderWidth="1px"
                                        ForeColor="Black" GridLines="None" AllowPaging="false" Style="min-height: 648px; border-top: none; border-bottom: none;"
                                        Font-Bold="False" PagerStyle-CssClass="pagination-ys"
                                        ShowHeader="false" OnPageIndexChanging="grdEventDetails_OnPageIndexChanging" OnPageIndexChanged="grdEventDetails_PageIndexChanged"
                                        OnSelectedIndexChanged="grdEventDetails_SelectedIndexChanged"
                                        ShowFooter="True" OnRowDataBound="grdEventDetails_RowDataBound">
                                        <RowStyle />
                                        <SelectedRowStyle BackColor="#D3D3D3" Font-Bold="False" ForeColor="Black" />
                                        <PagerStyle BackColor="#999999" Font-Size="Small" ForeColor="Black" HorizontalAlign="Center" Height="10px" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblEventName" runat="server" Font-Size="Small" Style="margin-left: 5px" Text='<%#Eval("Name") %>'></asp:Label>
                                                    <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnID" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>

                                    <asp:GridView runat="server" ID="grdPrizeDetails" AllowPaging="True"
                                        PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="2"
                                        DataKeyNames="ID" border="0px" BackColor="White" BorderStyle="Solid" BorderWidth="1px"
                                        Visible="False" ForeColor="Black" GridLines="None" CssClass="form-control form-control-sm"
                                        Font-Bold="False" PagerStyle-CssClass="pagination-ys" ShowHeader="false" Style="min-height: 648px; border-top: none; border-bottom: none"
                                        OnPageIndexChanging="grdPrizeDetails_OnPageIndexChanging" OnPageIndexChanged="grdPrizeDetails_PageIndexChanged"
                                        AutoGenerateColumns="False" OnSelectedIndexChanged="grdPrizeDetails_SelectedIndexChanged" OnRowDataBound="grdPrizeDetails_RowDataBound"
                                        ShowFooter="True">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <label style="font-size: small; margin-left: 5px"><%#Eval("PrizeName") %></label>
                                                    <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnID" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <RowStyle Height="20px" />
                                        <SelectedRowStyle BackColor="#D3D3D3" Font-Bold="False" ForeColor="Black" />
                                        <PagerStyle BackColor="#999999" Font-Size="Small" ForeColor="Black" HorizontalAlign="Center" Height="10px" />
                                    </asp:GridView>
                                </div>
                            </asp:Panel>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="row form-group">
                                        <div class="col-10 col-md-10">
                                            <ul class="card-title nav nav-pills">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnDefineEvent" runat="server" CssClass="nav-link active" Text="<%$Resources:DEFINITION %>" OnClick="imgBtn_OnClick" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnDefineEventSchedule" runat="server" CssClass="nav-link" Text="<%$Resources:SCHEDULE %>" OnClick="imgBtn_OnClick" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnDefineEventPrizeCriteria" runat="server" CssClass="nav-link" Text="<%$Resources:PRIZE_AND_CRITERIA %>" OnClick="imgBtn_OnClick" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnDefineEventList" runat="server" CssClass="nav-link" Text="<%$Resources:LIST %>" OnClick="imgBtn_OnClick" />
                                                </li>
                                            </ul>
                                        </div>

                                        <div class="col-2 col-md-2 text-right ">
                                            <asp:LinkButton ID="btnAddEventDetail" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Expiration Rule" OnClick="btnAddEventDetail_Click">
                                            <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>
                                            <asp:LinkButton ID="btnDeleteEventDetail" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="<%$Resources:DELETE %>" OnClick="btnDeleteEventDetail_Click">
                                            <i class="fa fa-trash"></i>     
                                            </asp:LinkButton>
                                        </div>

                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 575px;">
                                    <asp:Panel runat="server" ID="pnlDefinition">
                                        <asp:Panel runat="server" ID="pnlDefinitionRight">
                                            <div class="row form-group">
                                                <div class="col-5 col-md-5">
                                                    <asp:Label ID="lblEventName" runat="server" Text="<%$Resources:EVENT_NAME %>"></asp:Label>
                                                    <asp:TextBox ID="txtEventName" runat="server" placeholder="* Enter Up to 255 character" CssClass="form-control form-control-sm" MaxLength="260"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-5 col-md-5">
                                                    <asp:Label ID="lblEventDesc" runat="server" Text="<%$Resources:EVENT_DES %>"></asp:Label>
                                                    <asp:TextBox ID="txtEventDesc" TextMode="MultiLine" placeholder="* Enter Up to 1024 character" Rows="10" Columns="12" runat="server" CssClass="form-control form-control-sm" MaxLength="10230"></asp:TextBox>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnlSchedule" Visible="False">

                                        <div class="row form-group">
                                            <div class="col-5 col-md-5">
                                                <span><%= Localize("EARNING_PERIOD") %> <%= Localize("TYPE") %></span>
                                                <asp:DropDownList ID="ddlEarningPeriodType" onchange="javascript:CheckBoxListVisibilityToggler(this,'chkEarningWeekDays');"
                                                    CssClass="form-control form-control-sm" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-3 col-md-3">
                                                <span>From Date</span>
                                                <div class="input-group date datePicker" id="fromStartDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEarningPeriodFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                        MaxLength="10" AutoPostBack="false" data-target="#fromStartDate" />
                                                    <div class="input-group-append" data-target="#fromStartDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group col-3 col-md-3">
                                                <span>From Time</span>
                                                <div class="input-group date timePicker" id="fromStartTimeUpd" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEarningPeriodFromTime" CssClass="form-control form-control-sm datetimepicker-input timepicker"
                                                        runat="server" data-target="#fromStartTimeUpd"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#fromStartTimeUpd" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group col-3 col-md-3">
                                                <span>End Date</span>
                                                <div class="input-group date datePicker" id="toEndDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEarningPeriodToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input"
                                                        MaxLength="10" AutoPostBack="false" data-target="#toEndDate" />
                                                    <div class="input-group-append" data-target="#toEndDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="form-group col-3 col-md-3">
                                                <span>End Time</span>
                                                <div class="input-group date timePicker" id="toEndTimeupd" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEarningPeriodToTime" CssClass="form-control form-control-sm datetimepicker-input timepicker"
                                                        runat="server" data-target="#toEndTimeupd"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#toEndTimeupd" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-8 col-md-8">
                                                <asp:CheckBoxList ID="chkEarningWeekDays" Width="68%" RepeatDirection="Horizontal" ClientIDMode="Static" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-5 col-md-5 form-check ml-2">
                                                <asp:CheckBox runat="server" ID="chkSameAsEarningPeriod" /><b> <%= Localize("REDEMPTION_EARNING_PERIOD_SAME") %></b>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-5 col-md-5">
                                                <span><%= Localize("REDEMPTION_PERIOD") %> Type</span>
                                                <asp:DropDownList ID="ddlRedemptionPeriodType" onchange="javascript:CheckBoxListVisibilityToggler(this,'chkRedemptionWeekDays');" CssClass="form-control form-control-sm" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-3 col-md-3">
                                                <span>Event Start Date</span>
                                                <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtRedemptionPeriodFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                    <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <span>Event Start Time</span>
                                                <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtRedemptionPeriodFromTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <span>Event End Date</span>
                                                <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtRedemptionPeriodToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                    <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <span>Event End Time</span>
                                                <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtRedemptionPeriodToTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-8 col-md-8">
                                                <asp:CheckBoxList ID="chkRedemptionWeekDays" Width="68%" RepeatDirection="Horizontal" ClientIDMode="Static" runat="server">
                                                </asp:CheckBoxList>
                                            </div>
                                        </div>

                                    </asp:Panel>

                                    <asp:Panel runat="server" Visible="False" ID="pnlPrizeCriteria">
                                        <asp:UpdatePanel ID="updPnlPrizeCriteria" runat="server">
                                            <ContentTemplate>
                                                <asp:Panel runat="server" ID="pnlPrizeCriteriaRight">
                                                    <div class="row form-group">
                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="lblCriteriaEventName" runat="server" Text="<%$Resources:EVENT_NAME %>"></asp:Label>
                                                            <asp:TextBox ID="txtCriteriaEventName" runat="server" CssClass="form-control form-control-sm" ReadOnly="True"></asp:TextBox>
                                                        </div>

                                                        <div class="col-4 col-md-4">
                                                            <asp:Label ID="lblCriteriaPrizeName" runat="server" Text="<%$Resources:PRIZE_NAME %>"></asp:Label>
                                                            <asp:DropDownList ID="ddlCriteriaPrizeName" OnSelectedIndexChanged="ddlCriteriaPrizeName_OnSelectedIndexChanged" OnDataBound="ddlCriteriaPrizeName_DataBound"
                                                                CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="True" />
                                                        </div>

                                                        <div class="col-1 col-md-1 form-check mt-3">
                                                            <asp:CheckBox runat="server" TextAlign="Right" ID="chkCriteriaPrintTemplate" onchange="OnPrintCheckChanged()" Text="Print" />
                                                        </div>
                                                        <div class="col-3 col-md-3">

                                                            <asp:Label Text="<%$Resources:PRINT_TEMPLATE %>" ID="lblCriteriaPrintTemplate" runat="server" />
                                                            <asp:DropDownList ID="ddlCriteriaPrintTemplate" CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="True" />
                                                        </div>

                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-8 col-md-8">
                                                            <asp:Label ID="lblCriteriaPrizeDescription" runat="server" Text="<%$Resources:PRIZE_DESC %>"></asp:Label>
                                                            <asp:TextBox ID="txtCriteriaPrizeDesc" TextMode="MultiLine" ReadOnly="True" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 form-check mt-3">
                                                            <asp:CheckBox runat="server" ID="chkPrintSingleVoucher" Text="<%$Resources:SINGLE_VOUCHER %>" />
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <asp:Panel runat="server" ID="pnlAddCriteria">
                                                    <div class="row form-group">
                                                        <div class="col-4 col-md-4">
                                                            <strong><%= Localize("CONFIGURE_PRIZE_CRITERIA") %> </strong>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                        </div>
                                                        <%-- <div class="col-2 col-md-2 text-right">
                                                             <span><%= Localize("ADD_CRITERIA") %></span>
                                                        </div>--%>
                                                        <div class="col-3 col-md-3 text-right ml-5">
                                                            <asp:LinkButton ID="imgBtnAddCriteria" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Creteria" OnClick="imgBtnAddCriteria_OnClick">
                                                                         <i class="fa fa-plus"></i>     
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-12 col-md-12">
                                                            <asp:GridView runat="server" ID="grdCriteriaDefinition" AllowPaging="False" PageSize="22"
                                                                CssClass="table table-head-fixed text-nowrap" PagerSettings-Visible="False" AutoGenerateColumns="False"
                                                                ShowHeaderWhenEmpty="True" DataKeyNames="ID" ShowHeader="True" ShowFooter="False"
                                                                HeaderStyle-HorizontalAlign="Left" GridLines="None" Width="100%" OnRowDataBound="grdCriteriaDefinition_OnRowDataBound"
                                                                OnRowDeleting="grdCriteriaDefinition_OnRowDeleting">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="<%$Resources:CRITERIA_TYPE %>">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList runat="server" ID="ddlCriteriaType"
                                                                                AutoPostBack="True" OnSelectedIndexChanged="ddlCriteriaType_OnSelectedIndexChanged" CssClass="form-control form-control-sm" />
                                                                            <asp:HiddenField runat="server" ID="hidListQuery" />
                                                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnPrizeCriteriaID" />
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="<%$Resources:FROM %>">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList runat="server" ID="ddlCriteriaTypeFrom" CssClass="form-control form-control-sm" />
                                                                            <asp:TextBox ID="txtCriteriaTypeFrom" Visible="False" onkeydown="return allowOnlyNumber(event);"
                                                                                runat="server" CssClass="form-control form-control-sm" MaxLength="15"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="<%$Resources:TO %>">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList runat="server" ID="ddlCriteriaTypeTo" CssClass="form-control form-control-sm" />
                                                                            <asp:TextBox ID="txtCriteriaTypeTo" Visible="False" onkeydown="return allowOnlyNumber(event);"
                                                                                runat="server" CssClass="form-control-sm form-control" MaxLength="15"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Action">
                                                                        <ItemTemplate>
                                                                            <asp:LinkButton ID="ImageButton1" runat="server" CssClass="btn btn-tool bg-danger mt-1" ToolTip="Delete" CommandName="Delete">
                                                                                        <i class="fa fa-trash"></i>     
                                                                            </asp:LinkButton>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                </Columns>
                                                                <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                                                <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                                                    NextPageText="Next" LastPageText="Last" />
                                                                <EmptyDataTemplate>
                                                                    <label><%= Localize("NO_CRITERIA_EXIST") %></label>
                                                                </EmptyDataTemplate>
                                                            </asp:GridView>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </asp:Panel>

                                    <asp:Panel runat="server" Visible="False" ID="pnlList">
                                        <asp:UpdatePanel ID="updPlayerList" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="modal-body">
                                                    <div class="row">
                                                        <div class="form-group col-6 col-md-6 text-bold">
                                                            <asp:Label ID="lblAssociateListwithPrize" runat="server" Text="<%$Resources:ASSOCIATE_PRIZE_LIST %>"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col-6 col-md-6">
                                                            <span><%= Localize("WHITELIST") %> </span>
                                                            <asp:TextBox ID="txtTotalWhiteListRecords" CssClass="form-control form-control-sm" Text="0" ReadOnly="true" Enabled="false" runat="server"></asp:TextBox>
                                                        </div>

                                                        <div class="col-6 col-md-6">
                                                            <span><%= Localize("BLACKLIST") %></span>
                                                            <asp:TextBox ID="txtTotalBlackListRecords" Text="0" CssClass="form-control form-control-sm" ReadOnly="true" Enabled="false" runat="server"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-6 col-md-6">
                                                            <span>Find Player In Invitation List</span>
                                                            <asp:TextBox runat="server" ID="txtFindPlayerId" CssClass="form-control form-control-sm" Text="" PlaceHolder="Player Id" AutoCompleteType="Disabled" />
                                                        </div>
                                                        <div class="form-group col-3 col-md-3 mt-3 pt-1">
                                                            <asp:Button ID="imgBtnFindPlayers" OnClick="imgBtnFindPlayers_OnClick" Text="Find" runat="server" CssClass="btn btn-sm btn-primary sameBtnSize" />
                                                        </div>
                                                    </div>
                                                    <hr />
                                                    <div class="row form-group align-items-center">
                                                        <div class="col-6 col-md-6">
                                                            <asp:RadioButtonList runat="server" ID="radBtnAccessType" RepeatDirection="Horizontal" onclick="OnAccessTypeChanged();">
                                                                <asp:ListItem Text="<%$ Resources: ADD_AS_WHITELIST %>" class="col col-md" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="<%$ Resources: ADD_AS_BLACKLIST %>" class="col col-md" Value="2"></asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </div>
                                                    </div>
                                                    <div class="row form-group">
                                                        <div class="col col-md">
                                                            <span>Import Players</span>
                                                            <asp:FileUpload runat="server" ID="fuAddAccessList" CssClass="form-control  form-control-sm setHeight" />
                                                        </div>
                                                        <div class="col col-md mt-4">
                                                            <asp:LinkButton ID="lbDownloadSampleXls" runat="server" Font-Underline="true" OnClick="lbDownloadSampleXls_Click" Text="<%$Resources:DOWNLOAD_SAMPLE %>"></asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row">
                                                        <div class="form-group col-6 col-md-6">
                                                            <span>Add Players</span>
                                                            <asp:TextBox runat="server" ID="txtPlayerId" CssClass="form-control form-control-sm" Text="" PlaceHolder="Player Id" AutoCompleteType="Disabled" />
                                                        </div>

                                                        <div class="form-group col-3 col-md-3 mt-3 pt-1">
                                                            <asp:Button ID="imgBtnAddPlayerSave" OnClick="imgBtnAddPlayerSave_OnClick" runat="server"
                                                                Text="Add Player" CssClass="btn btn-sm btn-primary sameBtnSize" />
                                                        </div>
                                                    </div>

                                                    <div class="row form-group align-items-center" id="divAddRemoveGroups" runat="server">
                                                        <div class="form-group col-6 col-md-6">
                                                            <uc:ucCustom runat="server" ID="ucGroups"
                                                                DeleteVisible="true"
                                                                RepeatColumns="5" OnDeleting="ucGroups_Deleting" />
                                                        </div>
                                                        <div class="form-group col-6 col-md-6">
                                                            <asp:Button ID="btnAddRemoveGroups" OnClick="btnAddRemoveGroups_Click" runat="server"
                                                                Text="<%$Resources:Global, ADD_REMOVE_GROUPS %>" CssClass="btn btn-sm btn-primary" Style="white-space: pre-line;" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="lbDownloadSampleXls" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlMessage" runat="server">
                                        <asp:UpdatePanel ID="updMessage" runat="server">
                                            <ContentTemplate>
                                                <div class="row">
                                                    <div class="form-group col-12 col-md-12 text-center">
                                                        <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </asp:Panel>
                                </div>

                                <div id="divGroupSearchPopup" class="modal fade">
                                    <div class="modal-dialog" style="max-width: 65%">
                                        <div class="modal-content">
                                            <div class="modal-header bg-info">
                                                <h4 class="modal-title"><%=Globalize("ADD_REMOVE_GROUPS") %></h4>
                                            </div>
                                            <div class="modal-body">
                                                <div class="row">
                                                    <div class="col-12">
                                                        <uc1:uc_GroupSearchView runat="server" ID="uc_GroupSearchView" CheckBoxVisible="true" PageSize="5" DisableStartDate="true" DisableEndDate="true"
                                                            PositiveActionVisible="false" StatusVisible="true" StatusEnabled="false" StatusDataColumnVisible="false" DownloadVisible="false" IsLandingPage="false" />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-12 text-right">
                                                        <asp:Button ID="btnCancelGroupPopup" OnClick="btnCancelGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-secondary" Font-Size="Small" Text="<%$Resources:CANCEL %>" ToolTip="<%$Resources:CANCEL %>" />
                                                        <asp:Button ID="btnSelectGroupPopup" Class="btn btn-secondary" OnClick="btnSelectGroupPopup_Click" runat="server" CssClass="btn btn-sm btn-info" Font-Size="Small" Text="<%$Resources:SELECT %>" ToolTip="<%$Resources:SELECT %>" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">

                                    <asp:Panel ID="pnlDefinitionCommand" Visible="false" runat="server">
                                        <asp:Panel runat="server" ID="pnlDefinitionLeft">
                                            <asp:Button ID="imgbtnPrintDefinitionPDF" Text="<%$Resources:PRINT_PDF %>" Visible="False" CssClass="btn btn-sm btn-primary" runat="server" OnClientClick="javascript:window.print();return false;" />
                                        </asp:Panel>
                                        <asp:Button ID="btnDefinitionSave" Enabled="False" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:SAVE %>" OnClick="btnDefinitionSave_Click" />
                                        <asp:Button ID="btnDefinitionCancel" Enabled="False" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CANCEL %>" OnClick="btnDefinitionCancel_Click" />
                                    </asp:Panel>

                                    <asp:Panel ID="pnlScheduleCommand" Visible="false" runat="server">
                                        <asp:Panel ID="pnlScheduleForm" runat="server">
                                            <asp:Button ID="imgbtnPrintSchedulePDF" Text="Print PDF" Visible="False" CssClass="btn btn-sm btn-primary"
                                                runat="server" OnClientClick="javascript:window.print();return false;" />
                                        </asp:Panel>
                                        <asp:Button ID="btnScheduleSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:SAVE %>"
                                            OnClick="btnScheduleSave_Click" Enabled="False" />
                                        <asp:Button ID="btnScheduleCancel" Enabled="False" runat="server" CssClass="btn btn-sm btn-secondary"
                                            Text="<%$Resources:CANCEL %>" OnClick="btnScheduleCancel_Click" />
                                    </asp:Panel>

                                    <asp:Panel ID="pnlPrizeCreteriaCmd" Visible="false" runat="server">
                                        <asp:Button ID="imgbtnPrintCriteriaPDF" Text="<%$Resources:PRINT_PDF %>" Visible="False" CssClass="btn btn-sm btn-primary"
                                            runat="server" OnClientClick="javascript:window.print();return false;" />
                                        <asp:Button ID="btnPrizeCriteriaSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:SAVE %>"
                                            Enabled="False" OnClick="btnPrizeCriteriaSave_OnClick" />
                                        <asp:Button ID="btnPrizeCriteriaCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CANCEL %>"
                                            OnClick="btnPrizeCriteriaCancel_OnClick" Enabled="False" />
                                    </asp:Panel>

                                    <asp:Panel runat="server" ID="pnlListCmd" Visible="false">
                                        <asp:Button ID="imgbtnPrintListPDF" Text="Print PDF" Visible="False" CssClass="btn btn-sm btn-primary"
                                            runat="server" OnClientClick="javascript:window.print();return false;" />
                                    </asp:Panel>

                                    <asp:Panel ID="pnlListTab" Visible="false" runat="server">
                                        <asp:UpdatePanel ID="updPnlClr" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Button ID="imgBtnAccessListSave" runat="server" Text="<%$Resources:SAVE %>" CssClass="btn btn-sm btn-info" OnClick="imgBtnAccessListSave_OnClick" />
                                                <asp:Button ID="imgbtnClearList" runat="server" Text="<%$Resources:CLEARPLAYERLIST %>" ToolTip="<%$Resources:CLEARPLAYERLISTTOOlTIP %>" CssClass="btn btn-sm btn-secondary" OnClientClick="AlertModalPopup('CLEAR INVITATION LIST');" />
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:PostBackTrigger ControlID="imgBtnAccessListSave" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </asp:Panel>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Alert model popup --%>
    <div id="divAlertModalPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="UpdatePanel4" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body" id="div1" runat="server">
                            <div class="row">
                                <div class="col-12 text-center">
                                    <span><%=Localize("COFIRM_CLEAR_INVITAION_LIST") %></span>
                                </div>
                            </div>
                            <div class="row pt-2">
                                <div class="col-12 text-center">
                                    <asp:Button ID="imgBtnClearInvitationList" OnClick="imgBtnClearInvitationList_OnClick"
                                        runat="server" CssClass="btn btn-success" Text="<%$Resources:YES %>" />
                                    <asp:Button ID="ImageButton5" runat="server" data-dismiss="modal"
                                        CssClass="GoLeft btn btn-secondary" Text="<%$Resources:NO %>" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidTabName" runat="server" />
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script src="JS/Bootstrap/bootstrap.min.js" type="text/javascript"></script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel="CommonPopup_Cancel" Visible="false" />

</asp:Content>
