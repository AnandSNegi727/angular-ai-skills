<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CorporateRewardPlayerSearch.aspx.cs" Inherits="ATI.Loyalty.WebApp.CorporateRewardPlayerSearch" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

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

        function closePopUp() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function PlayerAssign() {
            //parent.idHideDialogBox.click();
            //parent.idSearchPlayer.click();
            parent.showModelPopup('Player Assignment', 'PlayerAssignmentPopUp.aspx?Child=0', '', '', '', '400px');
        }


        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }


        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="dvSearchMainContainer">
            <div id="dvUpperContainer">
                <div class="row">
                    <asp:UpdatePanel ID="updPanl" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="col-12 col-md-12 col-sm-12">
                                <div class="card-body" style="height: 400px;">

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblPlayerID" Text="Player ID" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtPlayerID" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblFirstName" Text="First Name" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblLastName" Text="Last Name" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <span>Birthday</span>
                                            <div class="input-group date datePicker" id="dobDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtDOB" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#dobDate" />
                                                <div class="input-group-append" data-target="#dobDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-4 col-md-4 mt-4">
                                            <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-sm btn-primary" Text="Search" OnClick="btnSearchClick" OnClientClick="doTimerSync();" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <ig:WebDataGrid ID="gdSearch" runat="server" Width="100%" Height="230px" border="0"
                                                ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                                                DataKeyFields="UniversalPlayerID" key="UniversalPlayerID" autogeneratebands="False" AutoGenerateColumns="False"
                                                EnableDataViewState="True" OnPageIndexChanged="gdSearch_OnPageIndexChanged" OnColumnSorted="gdSearch_ColumnSorted" OnDataFiltered="gdSearch_DataFiltered" OnRowSelectionChanged="gridSearch_RowSelectionChanged">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                                                        <Header Text="Player ID"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="LastName" Key="LastName">
                                                        <Header Text="Last Name"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="FirstName" Key="FirstName">
                                                        <Header Text="First Name"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MiddleInitial" Key="MiddleInitial">
                                                        <Header Text="Middle Initial"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="City" Key="City">
                                                        <Header Text="City"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="StateCode" Key="StateCode">
                                                        <Header Text="State"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="BirthDate" Key="BirthDate" DataFormatString="{0:MM/dd/yyyy}">
                                                        <Header Text="Date of Birth"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="Property" Key="Property">
                                                        <Header Text="Property"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="TierName" Key="Tier">
                                                        <Header Text="Tier"></Header>
                                                    </ig:BoundDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Sorting>
                                                    </ig:Sorting>
                                                    <ig:Activation Enabled="true" />
                                                    <ig:Filtering EnableInheritance="True">
                                                    </ig:Filtering>
                                                    <ig:Paging PageSize="8">
                                                    </ig:Paging>
                                                    <ig:Selection CellClickAction="Row" SelectedCellCssClass="cellClass" Enabled="True"
                                                        RowSelectType="Single" CellSelectType="None">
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
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" Text="Cancel" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </form>
</body>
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

</html>
