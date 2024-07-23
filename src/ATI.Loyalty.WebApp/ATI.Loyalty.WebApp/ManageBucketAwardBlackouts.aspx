<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="ManageBucketAwardBlackouts.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageBucketAwardBlackouts" %>
<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%@ register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
        namespace="Infragistics.Web.UI.ListControls" tagprefix="ig" %>
    <style type="text/css">
        .maxWidth{
            max-width:177px!important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <uc1:ucMessage ID="ucMessage1" runat="server" OnProceed="ucMessage1_Proceed" />
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Bucket Award Excluded Time Period</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="card col-3">
                            <div class="row">
                                <div class="col-sm-12 col-12">
                                    <label><%=Localize("BucketAwardName")%></label>
                                    <div class="input-group input-group-sm mt-1">
                                        <asp:TextBox ID="txtBucketFilter" TextMode="Search" runat="server" placeholder="Search"
                                            CssClass="form-control form-control-sm"></asp:TextBox>
                                        <span class="input-group-append">
                                            <asp:LinkButton runat="server" ID="linkbtnSearch" CssClass="btn btn-info btn-flat" OnClick="linkbtnSearch_Click">
				                                 <i class="fa fa-search mt-1" title="Search"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton runat="server" ID="linkButtonFilters" CssClass="btn btn-info btn-flat" OnClick="linkButtonFilters_Click">
				                                 <i class="fas fa-sync-alt mt-1" title="Search"></i>
                                            </asp:LinkButton>
                                        </span>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12 col-12">
                                    <label><%=Localize("ExistsWithinStartDate")%></label>
                                    <div class="input-group date datePicker" id="startDateFltr" data-target-input="nearest">
                                        <asp:TextBox ID="txtStartDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false"
                                            data-target="#startDateFltr" />
                                        <div class="input-group-append" data-target="#startDateFltr" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12 col-12">
                                    <label><%=Localize("ExistsWithingEndDate")%></label>
                                    <div class="input-group date datePicker" id="endDateFltr" data-target-input="nearest">
                                        <asp:TextBox ID="txtEndDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false"
                                            data-target="#endDateFltr" />
                                        <div class="input-group-append" data-target="#endDateFltr" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12 col-12">
                                    <asp:GridView runat="server" ID="lstBucketAwards" AutoGenerateColumns="false"
                                        PageSize="15" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                        DataKeyNames="ID" border="0px" Width="298px" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px"
                                        ForeColor="Black" GridLines="None"
                                        Font-Bold="False" PagerStyle-CssClass="pagination-ys"
                                        ShowHeader="false" OnSelectedIndexChanged="lstBucketAwards_SelectedIndexChanged" OnPageIndexChanged="lstBucketAwards_PageIndexChanged"
                                        OnPageIndexChanging="lstBucketAwards_PageIndexChanging" OnRowDataBound="lstBucketAwards_RowDataBound" AllowPaging="true">
                                        <RowStyle Height="20px" />
                                        <SelectedRowStyle BackColor="#D3D3D3" Font-Bold="False" ForeColor="Black" />
                                        <PagerStyle BackColor="#999999" Font-Size="Small" ForeColor="Black" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBucketAwardsId" runat="server" Text='<% #Eval("ID")%>' Visible="false" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBucketAwardsName" runat="server" Text='<% #Eval("Name")%>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>

                        <div class="card col-3">
                            <strong><%=Localize("Blackouts")%></strong>
                            <label>
                                <strong><%=Localize("SelectABLackout")%></strong></label>
                            <div class="scroll-y" style="height: 500px;">
                                <asp:RadioButtonList ID="rblistBlackouts" runat="server" AutoPostBack="true" OnSelectedIndexChanged="rblistBlackouts_SelectedIndexChanged">
                                </asp:RadioButtonList>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-title">
                                        <span><%=Localize("BlackoutDetail")%></span>
                                    </div>
                                    <div class="card-tools p-2">
                                        <asp:LinkButton ID="lnkAddNewBlackout" runat="server" CssClass="btn btn-tool bg-info" OnClick="lnkAddNewBlackout_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <span><%=Localize("BlackoutType")%></span>
                                            <asp:DropDownList ID="ddlScheduleType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlScheduleType_SelectedIndexChanged">
                                                <asp:ListItem Text="Fixed" Value="1"></asp:ListItem>
                                                <asp:ListItem Text="Repeating" Value="2"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col col-md">
                                            <span><%=Localize("BlackoutName")%></span>
                                            <asp:TextBox ID="txtBlackOutName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <span><%=Localize("Status")%></span>
                                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm">
                                                <asp:ListItem Value="1" Text="<%$Resources:Active %>"></asp:ListItem>
                                                <asp:ListItem Value="0" Text="<%$Resources:InActive %>"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    
                                    <asp:Panel id="pnlDateTime" runat="server" class="row form-group">
                                        <div class="col-3 col-md-3">
                                            <span>Start Date</span>
                                            <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span>Start Time</span>
                                            <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span>End Date</span>
                                            <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-3 col-md-3">
                                            <span>End Time</span>
                                            <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <div id="pnlDays" runat="server" visible="false">
                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <span>Week Days</span>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                 <span> <%=Localize("StartTime")%></span>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <span><%=Localize("EndTime")%></span>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                 <span><%=Localize("AllDay")%></span>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                 <asp:CheckBox ID="chk1" runat="server" onclick="return dayCheckedChange1();" Text="<%$Resources:Monday%>" />
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="startTime1" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime1" CssClass="form-control form-control-sm datetimepicker-input timepicker" ClientIDMode="Static"
                                                        runat="server" data-target="#startTime1"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#startTime1" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="endTime1" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime1" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime1"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#endTime1" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                 <asp:CheckBox ID="chkMondayAllDay" onclick="return CheckedChange1();" runat="server" Text="" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chk2" runat="server" onclick="return dayCheckedChange2();" Text="<%$Resources:Tuesday%>" />
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="startTime2" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime2" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime2"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#startTime2" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="endTime2" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime2" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime2"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#endTime2" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                 <asp:CheckBox ID="chkTuesdayAllDay" onclick="return CheckedChange2();" runat="server" Text="" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chk3" runat="server" onclick="return dayCheckedChange3();" Text="<%$Resources:Wednesday%>" />
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="StartTime3" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime3" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#StartTime3"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#StartTime3" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="tEndTime3" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime3" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#tEndTime3"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#tEndTime3" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chkWednesdayAllDay" onclick="return CheckedChange3();" runat="server" Text="" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chk4" runat="server" onclick="return dayCheckedChange4();" Text="<%$Resources:Thursday%>" />
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="StartTime4" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime4" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#StartTime4"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#StartTime4" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="EndTime4" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime4" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#EndTime4"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#EndTime4" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chkThursdayAllDay" onclick="return CheckedChange4();" runat="server" Text="" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chk5" runat="server" onclick="return dayCheckedChange5();" Text="<%$Resources:Friday%>" />
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="StartTime5" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime5" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#StartTime5"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#StartTime5" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="EndTime5" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime5" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#EndTime5"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#EndTime5" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chkFridayAllDay" onclick="return CheckedChange5();" runat="server" Text="" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chk6" runat="server" onclick="return dayCheckedChange6();" Text="<%$Resources:Saturday%>" />
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="StartTime6" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime6" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#StartTime6"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#StartTime6" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="EndTime6" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime6" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#EndTime6"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#EndTime6" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chkSaturdayAllDay" onclick="return CheckedChange6();" runat="server" Text="" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chk7" runat="server" onclick="return dayCheckedChange7();" Text="<%$Resources:Sunday%>" />
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="StartTime7" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartTime7" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#StartTime7"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#StartTime7" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-3 col-md-3">
                                                <div class="input-group date timePicker" id="EndTime7" data-target-input="nearest">
                                                    <asp:TextBox ID="txtEndTime7" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#EndTime7"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#EndTime7" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:CheckBox ID="chkSundayAllDay" onclick="return CheckedChange7();" runat="server" Text="" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="dvBABlackout" runat="server" class="pull-left">
    </div>

    <asp:HiddenField ID="hdnBucketAwardTypeID" runat="server" />
    <asp:HiddenField ID="hdnBlackoutID" runat="server" />
    <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />

    <script type="text/javascript" >
        $(document).ready(function () {
            $(".time.start").each(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

            $(".time.start").change(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

            $(".time.end").each(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

            $(".time.end").change(function () {
                if ($(this).val().indexOf("PM") > -1) {
                    $(this).parent('div').addClass("darkbg");
                }
                if ($(this).val().indexOf("AM") > -1) {
                    $(this).parent('div').removeClass("darkbg");
                }
            });

        });
    </script>
    <script type="text/javascript">
            function ShowWarningModal(title) {
                $("#ViewWarningModal .modal-title").html(title);
            $("#ViewWarningModal").modal({backdrop: 'static', keyboard: false });
        }

        function HideWarningModal() {
                $('#ViewWarningModal').modal('hide');
        }
  
    </script>
    <script type="text/javascript">        
        
        var maxHeight = 0;
        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
            if ($(this).height() > 600) { maxHeight = 600 }
        });

        $(".equlaHeight").height(maxHeight);
    </script>
    <script type="text/javascript">
        function check() {
            document.getElementById("myCheck").checked = true;
        }

        function SuccessMessage(msg) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").text(msg);
            AutoClose();
            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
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
                $(st1).parent('div').removeClass("darkbg");
                $(et1).parent('div').removeClass("darkbg");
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
                $(st2).parent('div').removeClass("darkbg");
                $(et2).parent('div').removeClass("darkbg");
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
                $(st3).parent('div').removeClass("darkbg");
                $(et3).parent('div').removeClass("darkbg");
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
                $(st4).parent('div').removeClass("darkbg");
                $(et4).parent('div').removeClass("darkbg");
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
                $(st5).parent('div').removeClass("darkbg");
                $(et5).parent('div').removeClass("darkbg");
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
                $(st6).parent('div').removeClass("darkbg");
                $(et6).parent('div').removeClass("darkbg");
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
                $(st7).parent('div').removeClass("darkbg");
                $(et7).parent('div').removeClass("darkbg");
            }
        }

        function CheckedChange1() {
            var val = document.getElementById("<%= chkMondayAllDay.ClientID %>").checked;
            var et1 = document.getElementById("<%= txtEndTime1.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk1.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "11:59 PM";
                $(et1).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime1.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime1.ClientID %>").setAttribute("readonly", true);


            }
            else {
                document.getElementById("<%= chk1.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime1.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime1.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime1.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime1.ClientID %>").removeAttribute("readonly");
                $(et1).parent('div').removeClass("darkbg");
            }
        }

        function CheckedChange2() {
            var val = document.getElementById("<%= chkTuesdayAllDay.ClientID %>").checked;
            var et2 = document.getElementById("<%= txtEndTime2.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk2.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "11:59 PM";
                $(et2).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime2.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime2.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk2.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime2.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime2.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime2.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime2.ClientID %>").removeAttribute("readonly");
                $(et2).parent('div').removeClass("darkbg");
            }
        }

        function CheckedChange3() {
            var val = document.getElementById("<%= chkWednesdayAllDay.ClientID %>").checked;
            var et3 = document.getElementById("<%= txtEndTime3.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk3.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "11:59 PM";
                $(et3).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime3.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime3.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk3.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime3.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime3.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime3.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime3.ClientID %>").removeAttribute("readonly");
                $(et3).parent('div').removeClass("darkbg");
            }
        }
        function CheckedChange4() {
            var val = document.getElementById("<%= chkThursdayAllDay.ClientID %>").checked;
            var et4 = document.getElementById("<%= txtEndTime4.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk4.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "11:59 PM";
                $(et4).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime4.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime4.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk4.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime4.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime4.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime4.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime4.ClientID %>").removeAttribute("readonly");
                $(et4).parent('div').removeClass("darkbg");
            }
        }
        function CheckedChange5() {
            var val = document.getElementById("<%= chkFridayAllDay.ClientID %>").checked;

            var et5 = document.getElementById("<%= txtEndTime5.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk5.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "11:59 PM";
                $(et5).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime5.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime5.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk5.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime5.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime5.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime5.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime5.ClientID %>").removeAttribute("readonly");
                $(et5).parent('div').removeClass("darkbg");

            }
        }
        function CheckedChange6() {
            var val = document.getElementById("<%= chkSaturdayAllDay.ClientID %>").checked;
            var et6 = document.getElementById("<%= txtEndTime6.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk6.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "11:59 PM";
                $(et6).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime6.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime6.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk6.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime6.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime6.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime6.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime6.ClientID %>").removeAttribute("readonly");
                $(et6).parent('div').removeClass("darkbg");
            }
        }
        function CheckedChange7() {
            var val = document.getElementById("<%= chkSundayAllDay.ClientID %>").checked;
            var et7 = document.getElementById("<%= txtEndTime7.ClientID %>");
            if (val == true) {
                document.getElementById("<%= chk7.ClientID %>").checked = true;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "12:00 AM";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "11:59 PM";
                $(et7).parent('div').addClass("darkbg");
                document.getElementById("<%= txtStartTime7.ClientID %>").setAttribute("readonly", true);
                document.getElementById("<%= txtEndTime7.ClientID %>").setAttribute("readonly", true);

            }
            else {
                document.getElementById("<%= chk7.ClientID %>").checked = false;
                document.getElementById("<%= txtStartTime7.ClientID %>").value = "";
                document.getElementById("<%= txtEndTime7.ClientID %>").value = "";
                document.getElementById("<%= txtStartTime7.ClientID %>").removeAttribute("readonly");
                document.getElementById("<%= txtEndTime7.ClientID %>").removeAttribute("readonly");
                $(et7).parent('div').removeClass("darkbg");
            }
        }
<%--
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
--%>
        $(document).on('click', '#startDate', function () {
            $(this).datepicker().on('changeDate', dateChangedStartDate);


        })

        $(document).on('click', '#endDate', function () {
            $(this).datepicker().on('changeDate', dateChangedendDate);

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
            $(this).datepicker().on('changeDate', dateChangedStart);


        })

        $(document).on('click', '#existEndDate', function () {
            $(this).datepicker().on('changeDate', dateChangedend);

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
    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
