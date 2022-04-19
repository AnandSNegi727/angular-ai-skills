<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TripData.aspx.cs" Inherits="ATI.Loyalty.WebApp.TripData" %>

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

          function SearchMechanism(sender) {
              debugger;
              var selectionEl;
              var tb;
              
            if (sender == 'TripViewsIncluded') {
                selectionEl = document.getElementById('<%= lstDisplay.ClientID %>');
                tb = document.getElementById('<%= txtDisplay.ClientID %>');
            }
            else if (sender == 'TripViewsNotIncluded') {
                selectionEl = document.getElementById('<%= lstDoNotDisplay.ClientID %>');
                tb = document.getElementById('<%= txtDoNotDisplay.ClientID %>');
            }
              var str = tb.value;
              str = str.toLowerCase();
              // cache the jQuery object of the <select> element
              var $el = $(selectionEl);
              if (!$el.data("options")) {
                  // cache all the options inside the <select> element for easy recover
                  $el.data("options", $el.find("option").clone());
              }
              var newOptions = $el.data("options").filter(function () {
                  var text = $(this).text();
                  text = text.toLowerCase();
                  return text.match(str);
              });
              $el.empty().append(newOptions);
          };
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
            <asp:UpdatePanel ID="updTripData" runat="server" UpdateMode="Conditional">
                <ContentTemplate>                   
                                    <div class="modal-body">
                                    <div class="row form-group" style="font-weight:bold;">
                                        <div class="col-7 col-md-7">
                                            Do Not Display
                                        </div>
                                        <div class="col-5 col-md-5">                                           
                                           Display
                                        </div>
                                    </div>
                                  
                                     <div class="row">
                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtDoNotDisplay" TextMode="Search" CssClass="form-control form-control-sm"
                                                                MaxLength="80" runat="server" onsearch="SearchMechanism('TripViewsNotIncluded')" onkeyup="SearchMechanism('TripViewsNotIncluded')" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstDoNotDisplay" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>
                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddOneDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnAddAllDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveAllDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnRemoveOneDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>
                                                        <div class="col-4 col-md-4">
                                                            <asp:TextBox ID="txtDisplay" onsearch="SearchMechanism('TripViewsIncluded')" onkeyup="SearchMechanism('TripViewsIncluded')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstDisplay" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                        <div class="col-2 col-md-2">
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="btnExtUp"  CssClass="btn btn-sm" OnClick="btnExtUp_Click">
                                                        <i class="fa fa-2x fa-chevron-circle-up text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
                                                                                <div class="row text-center">
                                                                                    <asp:LinkButton runat="server" ID="btnExtDown"  CssClass="btn btn-sm" OnClick="btnExtDown_Click">
                                                            <i class="fa fa-che fa-2x fa-chevron-circle-down text-info"></i>
                                                                                    </asp:LinkButton>
                                                                                </div>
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
