<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PushPlayerEnrollment_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DeliveryPlayerEnrollment_Popup" Title="PUMA" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Oasis Loyalty Web</title>
    <meta http-equiv="content-type" content="text/html; charset=ISO-8859-1" />
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link href="Themes/google-font.css" rel="stylesheet" />
    <%--<link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />--%>
    <link href="CSS/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->
    <script type="text/javascript">
        function StartProgressBar() {
            document.getElementById('dvProgress').style.display = "block";
            document.getElementById('mask').style.display = "block";
        }

        function HideProgressBar() {
            document.getElementById('dvProgress').style.display = "none";
            document.getElementById('mask').style.display = "none";
        }

        function Success() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important');
        }


        function Cancel() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:250px!important');
            parent.hideModalPopup('lgCommonModalPopup1');
            parent.location.reload();
        }

        $(document).ready(function () {
            setInterval(function EnlargeWindowPopup() {
            try {
                if ($(".dropdown-menu button").length > 5 && $(".dropdown-toggle").attr('aria-expanded')) {
                    $("#ctl00_ifModalContent", window.parent.document).attr('style', 'height:450px!important');
                    $(".multiselect-container").width(234);
                }
            }
            catch {
            }
        }, 1000);
        });

    </script>

</head>
<body style="background-color: #e6e6e6">
    <form id="form1" runat="server">
         <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="dvProgressPush" style="position: absolute; top: 40%; left: 40%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </center>
        </div>

        <div id="dvenroll">
            <div class="card-body">
                <asp:HiddenField runat="server" ID="hdnEnroll" Value="0" />
                 <asp:HiddenField ID="hdnSelectedProperties" runat="server" Value="" />
                <div id="divDeliveryErollment" runat="server">
                    <div class="row form-group">
                        <div class="col col-md">
                            
                        </div>
                        <div class="col-5 col-md-5 mt-4">
                            Delivery Enrollment to Property
                            <asp:Label runat="server" Text="Status" Visible="false" />                            
                            <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="80%" CssClass="border-0 form-control form-control-sm" Width="80%" />
                        </div>
                        <div class="col col-md">
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="form-group mt-2 col col-md text-center">
                        <asp:Label ID="lblStatus" Font-Bold="true" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="row" runat="server" id="dvConfirmOk" visible="false">
                    <div class="col col-md text-center">
                        <button class="btn btn-sm btn-info" onclick="Cancel();"> OK </button>
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                    </div>
                    <div class="col-5 col-md-5 text-center">
                        <asp:Button ID="BtnEnroll" runat="server" Text="Next" CssClass="btn btn-sm btn-info displayNone" OnClick="BtnEnroll_Click" />
                    </div>
                    <div class="col col-md">
                    </div>
                </div>
            </div>
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

        <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
        <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
        <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
        <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
        <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
        <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
        <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
        <script type="text/javascript" src="Themes/plugins/bootstrap-multiselect/bootstrap-multiselect.js"></script>


        <script type="text/javascript">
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

                if ($('#hdnSelectedProperties').val() != '') {
                    var selectedBuckets = $('#hdnSelectedProperties').val().split(',');
                    console.log(selectedBuckets);
                    if (selectedBuckets != '') {
                        $("#ddlProperty").val(selectedBuckets).trigger('change');
                    }
                }
                else {
                    $("#ddlProperty").val('').trigger('change');
                }

                    //$('.searchable').select2({});
                    RenderMultiSelectDropDown();
                    $("#<%=ddlProperty.ClientID%>").multiselect('deselectAll', true);
                    $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');


                if (typeof (Sys) !== 'undefined') {

                    var prm = Sys.WebForms.PageRequestManager.getInstance();
                    prm.add_endRequest(function () {
                        RenderMultiSelectDropDown();
                    });
                }

            });

            $(function () {  
                $("#ddlProperty").change(function () {
                    $('#hdnSelectedProperties').val($(this).val())
                    if($('#hdnSelectedProperties').val()=="") {
                            $('#BtnEnroll').hide();
                    }
                    else {
                        $('#BtnEnroll').show();
                    }

                });
            });

            function RenderMultiSelectDropDown() {
                $('#<%=ddlProperty.ClientID%>').multiselect({
                     buttonClass: 'form-control form-control-sm text-left',
                     buttonWidth: '100%',
                     maxHeight: 300,
                     numberDisplayed: 1,
                     includeSelectAllOption: true,
                     nonSelectedText: '-- Select Property --',
                     nSelectedText: 'selected',
                     allSelectedText: 'All selected',
                     selectAllText: 'Select all'
                 });
             }

        </script>
    </form>
</body>
</html>
