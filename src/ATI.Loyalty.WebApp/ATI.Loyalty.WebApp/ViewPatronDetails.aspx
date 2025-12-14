<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewPatronDetails.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewPatronDetails" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="uc1" TagName="ucOverride" Src="~/ucOverride.ascx" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">

<head id="Head1" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=11" />
    <title>OASIS LOYALTY</title>
    <!--meta tags-->
    <meta name="keywords" content="Oasis Loyalty" />
    <meta name="keywords" content="Oasis Loyalty" />
    <meta name="description" content="Oasis Loyalty Web App" />
    <!--stylesheets--> 
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/ionicons.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/overlayScrollbars/css/OverlayScrollbars.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/summernote/summernote-bs4.min.css" rel="stylesheet" />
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

    <script type="text/javascript">

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }
    </script>

    <style type="text/css">
        .table td, .table th {
            padding: .35rem !important;
        }
        .select2-container {
            width: 117.469px !important;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="smSearchEvent" runat="server">
        </asp:ScriptManager>
        <script type="text/javascript">
            function Success() {
                parent.IdPlayerDetails.click();
                parent.FramePopUp1.src = "about:blank";
                parent.dialog1.style.display = 'None';
                parent.mask.style.display = 'None';
            }

            function Cancel() {
                parent.hideModalPopup('lgCommonModalPopup1');
            }

            function Success1() {
                parent.FramePopUp1.src = "about:blank";
                parent.dialog1.style.display = 'None';
                parent.mask.style.display = 'None';
                parent.document.getElementById('lnkRefreshGrid').click();
            }

            function AuthenticationPopup(title) {
                $("#divAuthentication .modal-title").html(title);
                $("#divAuthentication").modal({ backdrop: 'static', keyboard: false });
            }
            function HideModelPopUp(divId) {              
                $('#' + divId).modal('hide');
            }

            function AlertModalPopup(title) {
                $("#divAlertModalPopup .modal-title").html(title);
                $("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
            }
            function SuccessModalPopup(title) {
                $("#divSuccessModalPopup .modal-title").html(title);
                $("#divSuccessModalPopup").modal({ backdrop: 'static', keyboard: false });
            }

        </script>

        
        <div class="modal-body pt-1">

            <div class="row">
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblEventName" Text="<%$ Resources: lblEventNameTxt %>" runat="server"></asp:Label>
                    <asp:TextBox ID="txtEventName" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblEventCode" Text="<%$ Resources: lblEventCodeTxt %>" runat="server"></asp:Label>
                    <asp:TextBox ID="TextEventCode" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblEventType" runat="server" Text="<%$ Resources: lblEventTypeTxt %>"></asp:Label>
                    <asp:TextBox ID="txtEventType" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblProperty" runat="server" Text="<%$ Resources: lblPropertyTxt %>"></asp:Label>
                    <asp:TextBox ID="txtProperty" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>

            <div class="row">
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblAddEventStart" runat="server" Text="<%$ Resources: lblAddEventStartTxt %>"></asp:Label>
                    <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                        <asp:TextBox ID="txtAddEventStart" Enabled="false" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                        <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>
                <div class="form-group col-3 col-md-3">
                    <span>Event Start Time</span>
                    <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                        <asp:TextBox ID="txtAddStartTime" Enabled="false" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                        <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                        </div>
                    </div>
                </div>
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblAddEventEnd" runat="server" Text="<%$ Resources: lblAddEventEndTxt %>"></asp:Label>
                    <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                        <asp:TextBox ID="txtAddEventEnd" Enabled="false" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" onblur="javascript:SetEndTime(this.value)" />
                        <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>
                <div class="form-group col-3 col-md-3">
                    <span>Event End Time</span>
                    <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                        <asp:TextBox ID="txtAddEventEndTime" Enabled="false" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                        <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                        </div>
                    </div>
                </div>
            </div>


            <div class="row">
                <div class="form-group col-12 col-md-12" style="height:150px; overflow-y:scroll;">
                    <asp:GridView ID="gridPatronDetailsgrid" runat="server" AutoGenerateColumns="false" GridLines="None" AllowPaging="true" CssClass="table table-head-fixed text-nowrap"
                        OnPageIndexChanging="gridPatronDetailsgrid_PageIndexChanging" Width="100%" OnRowDataBound="gridPatronDetailsgrid_RowDataBound">
                        <Columns>
                            <asp:BoundField HeaderText="Block Name" DataField="BlockName" />
                            <asp:BoundField HeaderText="Block Code" DataField="BlockCode" />
                            <asp:TemplateField HeaderText="Quantity" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="Small">
                                <ItemTemplate>
                                    <div>
                                        <asp:TextBox ID="txtAllocationCount" CssClass="form-control form-control-sm" runat="server" Text='<%# Eval("AllocationCount") %>' />
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Size="Small">
                                <ItemTemplate>
                                    <div>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>' Visible="False" />
                                        <asp:DropDownList ID="ddlstatus" runat="server" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>
                                    </div>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Quantity" DataField="AllocationCount" Visible="false" />
                            <asp:BoundField HeaderText="Status" DataField="Status" Visible="False" />
                            <asp:TemplateField ControlStyle-Width="0%">
                                <HeaderStyle Width="0%" CssClass="hiddencolm" />
                                <ItemStyle Width="0%" CssClass="hiddencolm" />
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnEventScheduleBlockID" runat="server" Value='<%# Eval("EventScheduleBlockID") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField HeaderText="Max # Allowed" DataField="MaxAllowedPerPlayer" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <div class="row">
                <div class="form-group col-12 col-md-12">
                    <asp:Panel ID="pnlAddedGuestmain" runat="server" CssClass="scroll-y" Style="height: 175px; overflow-x:hidden;">
                        <table class="table table-head-fixed text-nowrap">
                            <tr>
                                <th>
                                    <asp:Label ID="lblUniversalID" Text="<%$ Resources: lblUniversalIDTxt %>" runat="server"></asp:Label>
                                </th>
                                <th>
                                    <asp:Label ID="lblPlayerName" Text="<%$ Resources: lblPlayerNameTxt %>" runat="server">
                                    </asp:Label>
                                </th>
                                <th>
                                    <asp:Label ID="Label3" Text="Action" runat="server">
                                    </asp:Label>
                                </th>
                                <th>
                                    <asp:Label ID="Label4" Text="Guest Add Status" runat="server">
                                    </asp:Label>
                                </th>
                            </tr>

                        </table>
                        <asp:Panel ID="pnlAddedGuest" runat="server"></asp:Panel>
                        <asp:PlaceHolder ID="phAddGuests" runat="server">
                            <asp:Table ID="tblAddGuests" runat="server">
                            </asp:Table>
                        </asp:PlaceHolder>
                    </asp:Panel>

                    <asp:Panel ID="pnlRepeater" Visible="False" runat="server" ScrollBars="Vertical">
                        <table>
                            <tr>
                                <td>
                                    <asp:Label ID="Label1" Text="<%$ Resources: Label1Txt %>" runat="server"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="Label2" Text="<%$ Resources: Label2Txt %>" runat="server">
                                    </asp:Label>
                                </td>
                            </tr>
                        </table>
                        <asp:Repeater ID="rptRepeater" ViewStateMode="Enabled" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="TextBox2" Enabled="false" Text='<%#Eval("UniversalPlayerID") %>'
                                            CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="TextBox3" Enabled="false" Text='<%#Eval("PlayerName") %>' CssClass="form-control form-control-sm"
                                            runat="server"></asp:TextBox>
                                    </td>

                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </asp:Panel>
                </div>
            </div>

            <div class="row">
                <div class="col-12 col-md-12 text-center">
                    <asp:Label ID="lblerror" runat="server" ForeColor="Red"></asp:Label>
                </div>
            </div>

        </div>

        <div class="modal-footer text-right">
            <asp:Button ID="btnSave" runat="server" Text="<%$Resources:btnSaveTxt %>" CssClass="btn btn-sm  btn-info" OnClick="Save_OnClick" />
            <asp:Button ID="btnGuest" runat="server" Text="<%$Resources:btnGuestTxt %>" CssClass="btn-sm btn btn-success" OnClick="btnAddGuests_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:btnCancel %>" data-dismiss="modal" CssClass="btn-sm btn btn-secondary" OnClientClick="Cancel()" />
        </div>

        <%-- Authorized pop up --%>
        <div id="divAuthentication" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Event Block - New</h4>
                    </div>
                    <asp:UpdatePanel runat="server" ID="updPnlAuthenticate" UpdateMode="Conditional">
                        <ContentTemplate>
                            <div class="modal-body">
                                <div class="row">
                                    <uc1:ucOverride ID="ucOverride1" runat="server" OnOnCancel="ucOverride1_OnCancel"
                                        OnOnOK="ucOverride1_OnOK" />
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-12 text-center">
                                <span><%=Localize("TxtOverRideTxt") %></span>
                            </div>
                        </div>
                        <div class="row pt-2">
                            <div class="col-12 text-center">
                                <asp:Button CssClass="btn btn-sm btn-info" ID="btnProceed" Text="<%$Resources:btnProceedTxt %>" runat="server"
                                    OnClick="btnProceed_OnClick" />
                                <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnProceedCancel" Text="<%$Resources:btnCancel %>" runat="server"
                                    OnClick="btnProceedCancel_OnClick" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <%-- Alert model popup --%>
        <div id="divSuccessModalPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title"></h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <div class="row">
                            <div class="col-12 text-center">
                                <span><%=Localize("TxtSaveSuccessTxt") %></span>
                            </div>
                        </div>
                        <div class="row pt-2">
                            <div class="col-12 text-center">
                                <asp:Button CssClass="btn btn-sm btn-success" ID="btnSuccesOk" Text="<%$Resources:btnProceedTxt %>" runat="server"
                                    OnClick="btnSuccesOk_OnClick" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:HiddenField ID="hidDateFormat" runat="server" />
        <asp:HiddenField ID="hdnAllocationStatus" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnTranId" runat="server" />
        <asp:HiddenField ID="HiddenField1" runat="server" />
        <asp:Button ID="btnRebindGrid" runat="server" Style="display:none" OnClick="btnRebindGrid_Click" />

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

        $(document).ready(function () {
            Sys.Application.add_load(function () {
                $('.select2').select2();
            });

        });

        $(document).ready(function () {
            $('.select2').select2();
        });

        function showProgressModal() {
            $("#progress-modal").modal({ backdrop: 'static', keyboard: false });
        }

        function hideProgressModal() {
            $("#progress-modal").modal('hide');
        }

        function showModelPopup(title, url, type, msg, popupModalSize, popupHeight) {
            //showProgressModal();
            if (type == '') {
                if (popupModalSize == 'lg') {
                    $('#lgCommonModalPopup1 div').first().addClass("modal-lg");
                }
                else {
                    $('#lgCommonModalPopup1 div').first().removeClass("modal-lg");
                }
                loadPopupbody(url, title, popupHeight);
            }
            else if (type == 'warn') {
                //$("#warn-modal-default .modal-title").html(title);
                $("#warn-modal-default .modal-body").html(msg);
                $("#warn-modal-default").modal({ backdrop: 'static', keyboard: false });
            }
            //hideProgressModal();
        }
        function ShowbalanceExpModalPopup() {
            $("#divbalanceExpModalPopup .modal-title").html();
            $("#divbalanceExpModalPopup").modal({ backdrop: 'static', keyboard: false });
            $("#divRemoveException").modal('hide');
        }


        function RemoveExceptionConfirmation() {
            $("#divRemoveException .modal-title").html();
            $("#divRemoveException").modal({ backdrop: 'static', keyboard: false });
        }
        function showAuthorizationPopup(overrideTypeId) {
            parent.hideModalPopup('lgCommonModalPopup1');

            url = "Authorization_Popup.aspx?oTypeId=" + overrideTypeId;
            document.getElementById('hdnOverrideTypeID').value = overrideTypeId;

            //showProgressModal();

            $('#ctl00_ifAuthModalContent')[0].src = url;
            $("#authorizationModalPopup").modal({ backdrop: 'static', keyboard: false });

            //hideProgressModal();
        }

        function hideAuthorizationPopup() {
            $("#authorizationModalPopup").modal('hide');
        }

        function ShowAlertModalPopup(type, title, msg) {
            $("#dvSuccessCommonModalPopup .modal-title").html(title);
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function redirectToHome() {
            window.location.href = "home.aspx";
        }

        $('#txtMenuSearch').keyup(function () {
            var textValue = $.trim($(this).val().toLowerCase());
            $('#sideMenus > li').each(function () {
                if (textValue != '') {
                    $(this).find('.nav-treeview').css('display', 'block');
                    $(this).find('.nav-treeview').parent('li').addClass("menu-open")
                }
                else {
                    $(this).find('.nav-treeview').css('display', 'none');
                    $(this).find('.nav-treeview').parent('li').removeClass("menu-open")
                }
            });

            $('#sideMenus .nav-item > a').each(function () {
                var atext = $(this).prop('title').toLowerCase();
                $(this).css('background-color', '');
                $(this).css('display', 'block');
                if (textValue != '' && atext != '') {
                    if ($(this).prop('title').toLowerCase().indexOf(textValue) < 0) {
                        if ($(this).attr('menuType') == undefined || $(this).attr('menuType') == '') {
                            $(this).css('display', 'none');
                        }
                    }
                    else {
                        $(this).css('background-color', 'rgb(23 162 184)');
                        //if ($(this).attr('menuType') != '') {
                        //}
                    }
                }
            });
        });

        //todo :need to review below code
        function loadTabs(url) {
            $("#divContent").load(url, function (responseTxt, statusTxt, xhr) {
                if (statusTxt == "success") {
                    $('.aspNetHidden', this).remove();
                    //alert("External content loaded successfully!");
                }
                if (statusTxt == "error") {
                    alert("Error: " + xhr.status + ": " + xhr.statusText);
                }
            });
        }

        function loadPopupbody(url, title, popupHeight) {
            $('#ctl00_ifModalContent')[0].src = url;
            $("#lgCommonModalPopup1 .modal-title").html(title);
            $("#lgCommonModalPopup1").modal({ backdrop: 'static', keyboard: false });
            var iframe = document.getElementById("ctl00_ifModalContent");
            // iframe.style.height = iframe.contentWindow.document.body.scrollHeight + 'px';
            iframe.style.height = popupHeight;

            //todo:
            //refreshPopupIframe();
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

        $(function () {
            $('.searchable').select2({});
        });

        $('.modal-dialog').draggable({
            handle: ".modal-header"
        });



        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});
            $(".select2-container:not(:first)").remove();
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
