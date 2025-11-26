<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucViewEventSchedule.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucViewEventSchedule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>

 <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Event Schedule- View Event</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <asp:UpdatePanel runat="server" ID="pnlEventScheduleModalPopup" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="card">
                                        <div class="card-body" style="min-height: 500px;">
                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Master Event Name</span>
                                                    <asp:TextBox ID="txtMasterEventName" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Master Event Code</span>
                                                    <asp:TextBox ID="txtMasterEventCode" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Event Name<span style="color: red;">*</span></span>
                                                    <asp:TextBox ID="txtEventName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3 mt-3 form-check">
                                                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Event Type<span style="color: red;">*</span></span>
                                                    <asp:DropDownList ID="ddlEventType" runat="server" CssClass="form-control form-control-sm">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Host</span>
                                                    <asp:TextBox ID="txtHost" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>

                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Property<span style="color: red;">*</span></span>
                                                    <asp:DropDownList ID="ddlProperty" CssClass="form-control form-control-sm" runat="server">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="form-group col-2 col-md-2">
                                                    <span>Offer</span>
                                                    <asp:TextBox ID="txtOffer" runat="server" CssClass="form-control form-control-sm" Enabled="false"></asp:TextBox>
                                                    <asp:HiddenField ID="hdnOffer" runat="server" Visible="false" />
                                                    <asp:HiddenField ID="hdnScheduleId" runat="server" Visible="false" />
                                                    <asp:HiddenField ID="hdnOfferLevelID" runat="server" Visible="false" />
                                                </div>
                                                <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                                    <asp:Button ID="btnAddChange" runat="server" Text="Add/Change" OnClick="btnAddChange_Click" class="btn btn-sm btn-success" />
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-6 col-md-6">
                                                    <span>Description</span>
                                                    <asp:TextBox ID="txtDescription" CssClass="form-control form-control-sm" runat="server" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <span># of Nights</span>
                                                    <asp:TextBox ID="txtNoOfNight" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <span>Start Date<span style="color: red;">*</span></span>
                                                    <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                        <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="form-group col-3 col-md-3">
                                                    <span>Start Time<span style="color: red;">*</span></span>
                                                    <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                        <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="form-group col-3 col-md-3">
                                                    <span>End Date<span style="color: red;">*</span></span>
                                                    <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                        <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="form-group col-3 col-md-3">
                                                    <span>End Time</span>
                                                    <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                                        <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime"></asp:TextBox>
                                                        <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    <span>Total Block Count</span>
                                                    <asp:TextBox ID="txtTotalBlockCount" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <span>Available</span>
                                                    <asp:TextBox ID="txtAvailable" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <span>RSVP</span>
                                                    <asp:TextBox ID="txtRSVP" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <span>Picked Up</span>
                                                    <asp:TextBox ID="txtPickedUp" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <span>No Show</span>
                                                    <asp:TextBox ID="txtNoShow" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <span>Cancelled</span>
                                                    <asp:TextBox ID="txtCancelled" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <span>Wait Listed</span>
                                                    <asp:TextBox ID="txtWaitListed" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
                                                </div>
                                                <div class="col-1 col-md-1  mt-3 pt-1">
                                                    <asp:LinkButton ID="btnAddEvent" runat="server" Text="Add Event" CssClass="btn btn-sm bg-info" OnClick="btnAddEvent_Click">
                                                    </asp:LinkButton>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12">
                                                    <div id="GridData" runat="server" style="width: 100%">
                                                        <ig:WebHierarchicalDataGrid ID="whdgViewEventScheduleGrid" runat="server" Width="100%"
                                                            InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False" EnableAjax="false"
                                                            DataKeyFields="EventScheduleBlockID" Key="EventScheduleBlockID" ShowHeader="true" OnCellSelectionChanged="whdgViewEventScheduleGrid_CellSelectionChanged">
                                                            <Columns>
                                                                <ig:BoundDataField DataFieldName="EventScheduleBlockID" Hidden="true" Key="EventScheduleBlockID" Header-Text="Block ID " Width="1%">
                                                                    <Header Text="BlockID" CssClass="temp"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField DataFieldName="BlockName" Key="BlockName" Width="10%" CssClass="linkcolor">
                                                                    <Header Text="Block Name"></Header>
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="BlockCount" DataFieldName="BlockCount" Hidden="false" Width="10%">
                                                                    <Header Text="Block Count" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="Available" DataFieldName="Available" Hidden="false" Width="10%">
                                                                    <Header Text="Available" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="RSVP" DataFieldName="RSVP" Hidden="false" Width="10%">
                                                                    <Header Text="RSVP" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="PickedUp" DataFieldName="PickedUp" Hidden="false" Width="12%">
                                                                    <Header Text="Picked Up" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="NoShow" DataFieldName="NoShow" Hidden="false" Width="10%">
                                                                    <Header Text="No Show" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="Cancelled" DataFieldName="Cancelled" Hidden="false" Width="12%">
                                                                    <Header Text="Cancelled" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="WaitList" DataFieldName="WaitList" Hidden="false" Width="12%">
                                                                    <Header Text="WaitList" />
                                                                </ig:BoundDataField>
                                                                <ig:TemplateDataField Key="EditChild" Width="12%">
                                                                    <ItemTemplate>
                                                                        <%--<asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("BlockID") %>' />--%>
                                                                        <asp:ImageButton ID="imgbtnDelete" runat="server" Visible='<%# Eval("FieldVisibility") %>' AlternateText="Delete"  CommandArgument='<%# Eval("EventScheduleBlockID") %>' OnClick="imgbtnDelete_Click"
                                                                         ImageUrl="~/Images/icon-clear.png" CssClass="buttonStyles" />
                                                         
                                                                         <asp:HiddenField ID="hdnEventScheduleID" runat="server" Value='<%# Eval("EventScheduleBlockID")%>' />
                                                                       <asp:HiddenField ID="hdnPickedUpCount" runat="server" Value='<%# Eval("PickedUp")%>' />
                                                                    </ItemTemplate>
                                                                </ig:TemplateDataField>

                                                            </Columns>
                                                            <Behaviors>
                                                                <ig:EditingCore Enabled="false" EnableInheritance="false" AutoCRUD="false">
                                                                    <Behaviors>
                                                                        <ig:RowDeleting EnableInheritance="true" />
                                                                        <ig:RowAdding EnableInheritance="false">
                                                                        </ig:RowAdding>
                                                                    </Behaviors>
                                                                </ig:EditingCore>
                                                                <ig:Selection RowSelectType="Single" CellClickAction="Cell" Enabled="true">
                                                                    <AutoPostBackFlags CellSelectionChanged="True" />
                                                                </ig:Selection>
                                                                <ig:Paging PageSize="20">
                                                                </ig:Paging>
                                                                <ig:Sorting>
                                                                </ig:Sorting>
                                                                <ig:Filtering>
                                                                    <ColumnFilters>
                                                                    </ColumnFilters>
                                                                </ig:Filtering>
                                                            </Behaviors>
                                                            <EmptyRowsTemplate>
                                                                <span>No Data Found</span>
                                                            </EmptyRowsTemplate>
                                                        </ig:WebHierarchicalDataGrid>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" CssClass="btn-sm btn btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                            <asp:Button ID="btnSave" runat="server" CssClass="btn-sm btn btn-info" Text="Save" OnClick="btnSave_Click" />
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
<div class="ig-dialog displayNone ig_dialog2" style="height: 200px!important; background: #fff; z-index: 1000000"
    id="dvDilog">
    <div id="dvHeader">
        Event Schedule View
    </div>
    <div style="text-align: center;" align="left">
        <div class="grid" style="width: 100%; margin-top: 50px;">
            <asp:Label ID="lblSucessNotification" runat="server" Style="text-align: center;"
                Font-Bold="True" Font-Size="Small" ClientIDMode="Static"></asp:Label>
            <div align="center" style="margin-top: 20px;">
                <asp:Button runat="server" ID="btnClose" CssClass="btn small" Text="OK" OnClick="btnClose_Click" />
                <%-- <asp:Button runat="server" ID="btnCloseOnly" CssClass="btn small" Text="OK" OnClick="btnCloseOnly_Click" Visible="false" />--%>
            </div>
        </div>
    </div>
</div>

<asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />

                    <div id="dvConfirmPopup" class="modal fade" role="dialog">
                    <div class="modal-dialog ">
                        <div class="modal-content">
                            <div class="modal-header alert-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true" class="h2">&times;</span>
                                </button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upAlertPopup" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row align-content-center">
                                            <asp:Label ID="lblConfirmMessage1"  Text="Confirm from aspx" runat="server" />
                                        </div>
                                        <div class="row pt-2" style="padding-left: 40px;">
                                            <div class="col text-danger">
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            <div class="modal-footer justify-content-center">
                                <asp:Button ID="Button1" CssClass="btn btn-secondary" runat="server"
                                    Text="Cancel" data-dismiss="modal" OnClick="btnCancel_Click" />
                                <asp:Button ID="btnOK" CssClass="btn btn-success" Width="70px" runat="server" OnClick="btnOK_Click" UseSubmitBehavior="False" Text="OK" />

                            </div>

                        </div>
                    </div>
                </div>

  <%-- warn modal popup --%>
  <%-- <div class="modal fade" id="warn-modal-default">
    <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
            <div class="modal-header bg-warning">
                <h4 class="modal-title" id="modelTitle3">Alert</h4>
                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div class="modal-body">
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
            </div>
        </div>
    </div>
</div>--%>
<script type="text/javascript">

    function Cancel() {
        parent.idHideDialogBox.click();
    }

    function ViewEvent_set_str_date1(sender, args) {

        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById("<%=txtStartDate.ClientID %>").focus();

        ViewEventCheckDate();
    }
    function ViewEvent_set_str_date2(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById("<%=txtEndDate.ClientID %>").focus();

        document.getElementById("<%=txtEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
        ViewEventCheckDate();
    }

    function ViewEventCheckDate() {

        var objFromDate = document.getElementById("<%=txtStartDate.ClientID %>").value;
        var objToDate = document.getElementById("<%=txtEndDate.ClientID %>").value;

        if (objFromDate.trim() != "" && objToDate.trim() != "") {

            var date1 = new Date(objFromDate);
            var date2 = new Date(objToDate);


            if (date1 > date2) {
                alert("Start date should be less than End Date");
                document.getElementById("<%=txtEndDate.ClientID%>").value = "";
                                return false;
                            }
                            else {
                                        <%--var NoOfNights = objToDate - objFromDate;
                                        document.getElementById("<%=txtNoOfNight.ClientID %>").value = NoOfNights;--%>
                                var startDate = Date.parse(document.getElementById("<%=txtStartDate.ClientID %>").value);
                                var endDate = Date.parse(document.getElementById("<%=txtEndDate.ClientID %>").value);
                                var timeDiff = endDate - startDate;
                                daysDiff = Math.floor(timeDiff / (1000 * 60 * 60 * 24));
                                document.getElementById("<%=txtNoOfNight.ClientID %>").value = daysDiff;
            }
        }
    }

</script>

<script type="text/javascript">

    function SuccessMessage(msg, redirection) {
        $("#dvDilog").removeClass("displayNone");
        $("#lblSucessNotification").html(msg);
        document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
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
    $(document).ready(function () {

    });
    function ShowConfirmPopup(title) {
        $("#dvConfirmPopup .modal-title").html(title);
        $("#dvConfirmPopup").modal({ backdrop: 'static', keyboard: false });
    }
    function CloseConfirmPopup() {
        $('#ConfirmationPopUp').modal('hide');
        $('body').removeClass('modal-open');
        $('.modal-backdrop').remove();
    }
</script>

