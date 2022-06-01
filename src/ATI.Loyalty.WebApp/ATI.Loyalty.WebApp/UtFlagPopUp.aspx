<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UtFlagPopUp.aspx.cs" Inherits="ATI.Loyalty.WebApp.UtFlagPopUp" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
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
    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;

            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("SyncClick()", 5000);

        }
        function SyncClick() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function CancelPopup() {
            Cancel();
        }

        $(document).ready(function () {
            //if Close button is clicked
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

        });


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body" style="height: 280px;">
                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <label id="lblName">Name :</label>
                            <asp:Label ID="lblText" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <ig:WebDataGrid ID="reservationGrid" ItemCssClass="gridItemCss" BorderStyle="Solid"
                                runat="server" Width="100%" ShowHeader="true" InitialDataBindDepth="-1" AutoGenerateBands="False"
                                AutoGenerateColumns="False" Border="1" CellPadding="0" StyleSetName="" EnableDataViewState="True"
                                OnPageIndexChanged="reservationGrid_PageIndexChanged">
                                <Columns>
                                    <ig:BoundDataField DataFieldName="ReservationID" Key="ID" Hidden="false" HtmlEncode="false">
                                        <Header Text="Reservation ID" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Arrival" Key="Arrival" HtmlEncode="false">
                                        <Header Text="Arrival Date" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="Departure" Key="Departure" HtmlEncode="false">
                                        <Header Text="Departure Date" CssClass="grid-header"></Header>
                                    </ig:BoundDataField>
                                </Columns>
                                <Behaviors>
                                    <ig:Sorting>
                                    </ig:Sorting>
                                    <ig:Paging PagerAppearance="Bottom" PageSize="10" />
                                    <ig:ColumnResizing Enabled="true">
                                    </ig:ColumnResizing>
                                </Behaviors>
                                <EmptyRowsTemplate>
                                    <span>No Reservation Detail Found</span>
                                </EmptyRowsTemplate>
                            </ig:WebDataGrid>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
