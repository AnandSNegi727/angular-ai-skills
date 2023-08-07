<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TourSearch.aspx.cs" Inherits="ATI.Loyalty.WebApp.TourSearch1" EnableEventValidation="false" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <!-- Font Awesome -->
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />

    <!-- Theme style -->
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <!-- Daterange picker -->
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <!-- JQVMap -->
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <!-- summernote -->
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->
      <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <title></title>
</head>
<body>
    <script type="text/javascript">

    $(function () {

        isNumber();

        $("#txtArrivalTime").bind("paste", function (e) {
            return false;
        });
        $("#txtDepartTime").bind("paste", function (e) {
            return false;
        });

        $("#txtStartDate").bind("paste", function (e) {
            return false;
        });
        $("#txtEndDate").bind("paste", function (e) {
            return false;
        });
    });


    $(document).ready(function () {
        
    });

    function SuccessMessage(msg, redirection) {
        var maskHeight = $(document).height();
        var maskWidth = $(window).width();
        $('#mask').css({ 'width': maskWidth, 'height': maskHeight });
        $('#mask').fadeIn(1000);
        $('#mask').fadeTo("slow", 0.5);

        document.getElementById('dvDilog').style.display = 'block';
        document.getElementById('messagearea').innerHTML = msg;
    }

    function validateTime(sTime) {
        var filter = /^([0]?[1-9]|1[0-2]):([0-5]\d)\s?(AM|PM)$/i;
        if (filter.test(sTime)) {
            return true;
        }
        else {
            return false;
        }
    }

    function Close() {
        $("#dvDilog").hide();
        $("#messagearea").text('');
        $("#mask").hide();
    }

    function set_str_date1(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById('txtStartDate').focus();

        document.getElementById('txtStartDate').value = Dt.format("MM/dd/yyyy");
        document.getElementById('CalendarViewmaster').style.display = 'none';
    }

    function set_str_date2(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById('txtEndDate').focus();

        document.getElementById('txtEndDate').value = Dt.format("MM/dd/yyyy");
        document.getElementById('CalendarViewmaster1').style.display = 'none';
    }

    function isNumber() {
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

    function AskConfirmation() {
        if (document.getElementById('CalendarViewmaster').style.display == 'block') {
            document.getElementById('CalendarViewmaster').style.display = 'none';
        }
        else if (document.getElementById('CalendarViewmaster').style.display == 'none') {
            document.getElementById('CalendarViewmaster').style.display = 'block';
        }

    }

    function AskConfirmation1() {
        if (document.getElementById('CalendarViewmaster1').style.display == 'block') {
            document.getElementById('CalendarViewmaster1').style.display = 'none';
        }
        else if (document.getElementById('CalendarViewmaster1').style.display == 'none') {
            document.getElementById('CalendarViewmaster1').style.display = 'block';
        }

    }
        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function CallPopUp(Title) {
            switch (Title) {
                case 'VIEWTOUR':
                    parent.showModelPopup('View Tour', 'ViewTourDetails.aspx?Child=0', '', '', '', '550px');
                    break;
                case 'PROFITABILITY':
                    parent.hideModalPopup('lgCommonModalPopup1');
                    parent.idRefreshProfitability.click();
                    break;
            }
        }


    </script>

    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row" id="dvSearchMainContainer">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    <span>Agreement</span>
                                    <asp:TextBox ID="txtAgreement" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4">
                                    <span>Operator</span>
                                    <asp:TextBox ID="txtOperator" runat="server" CssClass="form-control form-control-sm"> </asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4">
                                    <span>Carrier</span>
                                    <asp:TextBox ID="txtCarrier" runat="server" CssClass="form-control form-control-sm"> </asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    <span>Confirmation</span>
                                    <asp:TextBox ID="txtConfirmation" runat="server" CssClass="form-control form-control-sm numeric"> </asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4">
                                    <span>Start Date</span>
                                    <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                        <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-4 col-md-4">
                                    <span>Arrival Time</span>
                                    <div class="input-group date timePicker" id="arvlStartTime" data-target-input="nearest">
                                        <asp:TextBox ID="txtArrivalTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#arvlStartTime"></asp:TextBox>
                                        <div class="input-group-append" data-target="#arvlStartTime" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-4 col-md-4">
                                    <span>End Date</span>
                                    <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                        <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                                <div class="form-group col-4 col-md-4">
                                    <span>Depart Time</span>
                                    <div class="input-group date timePicker" id="dprtEndTime" data-target-input="nearest">
                                        <asp:TextBox ID="txtDepartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#dprtEndTime"></asp:TextBox>
                                        <div class="input-group-append" data-target="#dprtEndTime" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-2 col-md-2 mt-4">
                                    <asp:Button ID="btnSearchTour" runat="server" CssClass="btn btn-sm btn-info" Text="Search" OnClick="btnSearchTour_Click" />
                                </div>
                                <div class="col-2 col-md-2 mt-4">
                                    <asp:Button ID="txtClear" runat="server" CssClass="btn btn-sm btn-secondary" Text="Clear" OnClick="txtClear_Click" />
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-12 col-md-12">
                                    <ig:WebDataGrid ID="gdSearch" runat="server" Width="100%" Height="200px" border="0"
                                        ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                        DataKeyFields="Combined" key="Combined" autogeneratebands="False" AutoGenerateColumns="False"
                                        EnableDataViewState="True" OnPageIndexChanged="gdSearch_PageIndexChanged" OnDataFiltered="gdSearch_DataFiltered">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="Combined" Key="Combined" Hidden="true">
                                                <Header Text="ID"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="StartDate" Width="60px" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}">
                                                <Header Text="Start Date"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="ArrivalTime" Key="ArrivalTime" DataFormatString="{0:h:mm tt}">
                                                <Header Text="Arrival Time"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" Width="60px" DataFormatString="{0:MM/dd/yyyy}">
                                                <Header Text="End Date"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="DepartTime" Key="DepartTime" DataFormatString="{0:h:mm tt}">
                                                <Header Text="Depart Time"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Confirm" Key="Confirm">
                                                <Header Text="Confirm #"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Carrier" Key="Carrier">
                                                <Header Text="Carrier"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Manifest" Key="Manifest">
                                                <Header Text="Manifest"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Offer" Key="Offer">
                                                <Header Text="Benefits"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Status" Key="Status">
                                                <Header Text="Status"></Header>
                                            </ig:BoundDataField>
                                        </Columns>
                                        <Behaviors>
                                            <ig:Sorting>
                                            </ig:Sorting>
                                            <ig:Activation Enabled="true" />
                                            <ig:Filtering EnableInheritance="True">
                                            </ig:Filtering>
                                            <ig:Paging PageSize="10">
                                            </ig:Paging>
                                            <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            </ig:Selection>
                                            <ig:ColumnResizing Enabled="true">
                                            </ig:ColumnResizing>
                                        </Behaviors>
                                        <EmptyRowsTemplate>
                                            <span>No Data Found</span>
                                        </EmptyRowsTemplate>
                                    </ig:WebDataGrid>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-12 col-md-12 text-center">
                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                </div>
                            </div>

                            <div class="card-footer text-right">
                                <asp:Button ID="btnSelect" runat="server" CssClass="btn btn-sm btn-info" Text="Select" OnClick="btnSelect_Click" />
                                <asp:Button ID="btnCancel" runat="server" data-dismiss="modal" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClientClick="Cancel();"/>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 150px; width: 400px; top: 17%; left: 10%; border: 0"
            class="window">
            <div class="popup-header bg-color" id="dvpopupheader">
                View Tour
            </div>
            <div id="loginmodal" style="margin-top: 10%">
                <div id="messagearea" style="text-align: center;">
                </div>
                <div id="buttonarea" style="margin-top: 8%; padding-right: 2%" class="GoRight">
                    <input type="button" onclick="Close();" class="btn small" value="Ok" />

                </div>
            </div>
        </div>

        <div id="mask">
        </div>
    </form>

     <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
  
    <script type="text/javascript" src="Themes/plugins/overlayScrollbars/js/jquery.overlayScrollbars.min.js"></script>
    <!-- AdminLTE App -->
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>

    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
    <script type="text/javascript" src="Scripts/webapp-master.js"></script>
    <script type="text/javascript" src="js/utility.js"></script>

    <script type="text/javascript">
        $('.datePicker').datetimepicker({
            format: 'MM/DD/yyyy',
            //format: getLocaleDateString($('#ctl00_hdnDateFormat').val()),  //'MM/DD/yyyy',
            useCurrent: false
        });

        $('.timePicker').datetimepicker({
            format: 'LT',
            useCurrent: false
        });


        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});

            $('.datePicker').datetimepicker({
                format: 'MM/DD/yyyy',
                useCurrent: false
            });

            $('.timePicker').datetimepicker({
                format: 'LT',
                useCurrent: false
            });

        }

    </script>
</body>
</html>
