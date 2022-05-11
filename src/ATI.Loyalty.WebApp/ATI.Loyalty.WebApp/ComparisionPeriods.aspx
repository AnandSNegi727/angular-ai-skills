<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ComparisionPeriods.aspx.cs" Inherits="ATI.Loyalty.WebApp.ComparisionPeriods" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Oasis Loyalty Web</title>
    <meta http-equiv="content-type" content="text/html; charset=ISO-8859-1" />
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <style type="text/css">
        .WrapTextClass {
            word-break: break-all;
        }

        .text-nowrap {
            white-space: normal !important;
        }
    </style>

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->
    <script src="Scripts/webapp.issue-comp.js" type="text/javascript"></script>
      <script language="javascript" type="text/javascript">


          $(document).ready(function () {
              $("body").on("click", ".close", function (e) {
                  Success();
              });
          });

          $(document).ready(function () {
              $(".numeric").limitkeypress({ rexp: /^\d*$/ });
          });
        
          function DisplayStatus(VarMsg) {
              document.getElementById('mask').style.display = "none";
              document.getElementById('dvPin').style.display = "none";
              $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
              document.getElementById('tbstatus').style.display = "block";
              parent.FramePopUp1.src = "about:blank";
              var remainderTimer;
              clearTimeout(remainderTimer);
              var miliExpTime = 5 * 1000;
              document.getElementById("<%=lblstatusOverlay.ClientID%>").innerText = VarMsg;
              remainderTimer = setTimeout("Success()", miliExpTime);
          }

          function Success() {
              var PlayerDashBoardUrl = parent.document.URL;
              self.parent.location = PlayerDashBoardUrl;
          }

          function Cancel() {
              $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:297px!important')
              parent.hideModalPopup('lgCommonModalPopup1');
              var PlayerDashBoardUrl = parent.document.URL;
              self.parent.location = PlayerDashBoardUrl;
          }
      </script>
</head>
<body>
    <form id="form1" runat="server">
         <div id="mask">
        </div>
       
        <div class="" id="tbstatus" style="display: none;">
            <div class="row form-group mt-4">
                <div class="col col-md text-center">
                    <asp:Label ID="lblstatusOverlay" Font-Bold="true" runat="server"></asp:Label>
                </div>
            </div>

            <div class="row form-group p-3">
                <div class="col col-md text-center">
                    <asp:Button ID="btnStatusOk"  OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" Width="60px"/>
                </div>
            </div>
        </div>
          <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
          <div id="dvContent" class="modal-body text-sm scroll-y">
            <asp:UpdatePanel ID="updComparisionPeriods" runat="server" UpdateMode="Conditional">
                <ContentTemplate>                   
                                    <div class="modal-body">
                                    <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                            Period 1
                                        </div>
                                        <div class="col-4 col-md-4">                                           
                                           <asp:DropDownList ID="ddlPeriod1" Enabled="false"  runat="server" CssClass="form-control form-control-sm" />

                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                           Period 2
                                        </div>
                                        <div class="col-4 col-md-4">

                                                <asp:DropDownList ID="ddlPeriod2" Enabled="false"  runat="server" CssClass="form-control form-control-sm" />
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:TextBox ID="txtPeriod2" runat="server" Height="30px" Text="1" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                        <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                           Period 3
                                        </div>
                                        <div class="col-4 col-md-4">

                                                <asp:DropDownList ID="ddlPeriod3" Enabled="false"  runat="server" CssClass="form-control form-control-sm" />
                                        </div>
                                            <div class="col-4 col-md-4">
                                            <asp:TextBox ID="txtPeriod3" runat="server" Height="30px" Text="30" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                     <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                           Period 4
                                        </div>
                                        <div class="col-4 col-md-4">
                                                <asp:DropDownList ID="ddlPeriod4" Enabled="false"   runat="server" CssClass="form-control form-control-sm" />
                                        </div>
                                         <div class="col-4 col-md-4">
                                            <asp:TextBox ID="txtPeriod4" runat="server" Height="30px" Text="12" Enabled="false"></asp:TextBox>
                                        </div>
                                    </div>
                                     <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                           Period 5
                                        </div>
                                        <div class="col-4 col-md-4">
                                                <asp:DropDownList ID="ddlPeriod5" Enabled="false" runat="server" CssClass="form-control form-control-sm" />
                                        </div>
                                         <div class="col-3 col-md-3">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEarningStartDate" Text="01/01/2021" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                                    <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                         <div class="col-3 col-md-3">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate" runat="server" Text="03/01/2021" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                                    <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                    </div>
                                     <div class="row form-group">
                                        <div class="col-2 col-md-2">
                                           Period 6
                                        </div>
                                        <div class="col-4 col-md-4">

                                                <asp:DropDownList ID="ddlPeriod6" Enabled="false" runat="server" CssClass="form-control form-control-sm" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    </div>
                                    <div class="modal-footer text-right" id="divCommand">
                                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info"  Text="Save" OnClick="btnSave_Click" />
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />                                                                         
                                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <%-- For Searching by Comp Item Modal --%>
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
</body>
</html>
