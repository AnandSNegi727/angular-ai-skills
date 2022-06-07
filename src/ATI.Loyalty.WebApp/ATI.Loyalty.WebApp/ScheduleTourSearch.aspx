<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ScheduleTourSearch.aspx.cs" Inherits="ATI.Loyalty.WebApp.ScheduleTourSearch" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    
   
    <script type="text/javascript">

        function CallPopUp() {
            parent.showModelPopup('View Schedule', 'ViewTourDetails.aspx?Child=0', '', '', '', '550px');
        }

        function showProgressBar() {
            document.getElementById('dvProgress').style.display = "block";
        }

        function hideProgressBar() {
            document.getElementById('dvProgress').style.display = "none";
        }

        $(document).ready(
             function () {
                 //                 $("#txtDOB").datepicker({
                 //                     showOn: "button",
                 //                     dateFormat: 'mm-dd-yy',
                 //                     buttonImage: "Images/calendar_icon.png",
                 //                     buttonImageOnly: true,
                 //                     buttonText: "Start date"
                 //                 });

                 //                 $("#txtDOB").bind("paste", function (e) {
                 //                     return false;
                 //                 });

             });

        function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtDOB').focus();

            document.getElementById('txtDOB').value = Dt.format("MM/dd/yyyy");
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div id="dvContent" class="card-body scroll-y" style="height: 450px;">

                        <div class="row form-group">
                            <div class="col-4 col-md-4">
                                <span>Universal ID</span>
                                <asp:TextBox ID="txtUniversalId" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-4 col-md-4">
                                <span>First Name</span>
                                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-4 col-md-4">
                                <span>Last Name</span>
                                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-4 col-md-4">
                                <span>DOB</span>
                                <div class="input-group date datePicker" id="dobDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#dobDate" />
                                    <div class="input-group-append" data-target="#dobDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-4 col-md-4">
                                <span>Address</span>
                                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-4 col-md-4">
                                <span>City</span>
                                <asp:TextBox ID="txtCity" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-4 col-md-4">
                                <span>State</span>
                                <asp:TextBox ID="txtState" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-4 col-md-4">
                                <span>Tier</span>
                                <asp:DropDownList ID="ddlTier" runat="server" CssClass="form-control form-control-sm searchable">
                                </asp:DropDownList>
                            </div>
                            <div class="col col-md mt-4">
                                <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-sm btn-success" Text="Search"
                                    OnClientClick="showProgressBar();" OnClick="btnSearch_Click" />

                            </div>
                            <div class="col col-md mt-4">
                                <asp:Button ID="btnClear" runat="server" CssClass="btn btn-sm btn-warning" Text="Clear"
                                    OnClick="btnClear_Click" />
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12">
                                <ig:WebDataGrid ID="gridSearch" BorderStyle="Solid" runat="server" Width="100%"
                                    Height="200px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    Border="0" CellPadding="0" StyleSetName="Default" EnableDataViewState="true"
                                    DataKeyFields="UniversalPlayerID" key="UniversalPlayerID" OnRowSelectionChanged="gridSearch_RowSelectionChanged"
                                    OnPageIndexChanged="grdSearch_OnPageIndexChanged">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID"
                                            HtmlEncode="false">
                                            <Header Text="Universal ID" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="FirstName" Key="FirstName" HtmlEncode="false">
                                            <Header Text="First Name" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="LastName" Key="LastName" HtmlEncode="false">
                                            <Header Text="Last Name" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="BirthDate" Key="BirthDate" HtmlEncode="false">
                                            <Header Text="DOB" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Address" Key="Address" HtmlEncode="false">
                                            <Header Text="Address" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="City" Key="City" HtmlEncode="false">
                                            <Header Text="City" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="State" Key="State" HtmlEncode="false">
                                            <Header Text="State" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="TierName" Key="TierName" HtmlEncode="false">
                                            <Header Text="Tier" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Sorting>
                                        </ig:Sorting>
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

                    </div>

                    <div class="card-footer text-right">
                        <asp:Button ID="btnSelect" runat="server" CssClass="btn btn-sm btn-info" Text="Select" OnClick="btnSelect_Click" />
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>

    <script type="text/javascript" src="Scripts/webapp-master.js"></script>

    <script type="text/javascript">

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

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
