<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewComment_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ViewComment_Popup" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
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

    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script type="text/javascript" src="JS/scroll.js"></script>
    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>

    <!--Model window script-->
    <script language="javascript" type="text/javascript">
        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }
        function RefreshDashBoard() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        $(document).ready(function () {
           
        });

        function setMessageDivScroll() {
            var bigDivMessage = document.getElementById("MessageDiv");
            bigDivMessage.scrollTop = 0;
        }
        function SetCalander() {

            //document.getElementById('CalendarViewmaster').style.display = 'none';
            //document.getElementById('CalendarViewmaster1').style.display = 'none';
            var hdnScrollinfo = document.getElementById("hdnScrollPosinfo");
            var bigDivinfo = document.getElementById("info");

            bigDivinfo.onscroll = function () {
                hdnScrollinfo.value = bigDivinfo.scrollTop;
            };
            bigDivinfo.scrollTop = hdnScrollinfo.value;

            var hdnScrollmessage = document.getElementById("hdnScrollPosmessage");
            var bigDivmessage = document.getElementById("MessageDiv");

            bigDivmessage.onscroll = function () {
                hdnScrollmessage.value = bigDivmessage.scrollTop;
            };
            bigDivmessage.scrollTop = hdnScrollmessage.value;

            if ($("#lnkAddComment").attr('disabled') == "disabled")
                $("#lnkAddComment").addClass('disabled');
            else
                $("#lnkAddComment").removeClass('disabled');
            if ($("#lnkEditComment").attr('disabled') == "disabled")
                $("#lnkEditComment").addClass('disabled');
            else
                $("#lnkEditComment").removeClass('disabled');
            if ($("#lnkDeleteComment").attr('disabled') == "disabled")
                $("#lnkDeleteComment").addClass('disabled');
            else
                $("#lnkDeleteComment").removeClass('disabled');
            if ($("#lnkReply").attr('disabled') == "disabled")
                $("#lnkReply").addClass('disabled');
            else
                $("#lnkReply").removeClass('disabled');
            //            $(function () {
            //                $('#MessageDiv').slimScroll({
            //                    alwaysVisible: true,
            //                    height: '289px'
            //                });
            //                $('#info').slimScroll({
            //                    alwaysVisible: true,
            //                    height: '370px'
            //                });
            //            });
        }

        function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('txtExpirationDate').focus();
            if (document.getElementById('hdnIsDateTimeEnable').value == 'true')
                document.getElementById('txtExpirationDate').value = Dt.format("MM/dd/yyyy");
            //document.getElementById('CalendarViewmaster').style.display = 'none';
        }
        //function AskConfirmation1() {
        //    if (document.getElementById('CalendarViewmaster').style.display == 'block') {
        //        document.getElementById('CalendarViewmaster').style.display = 'none';
        //    }
        //    else if (document.getElementById('hdnIsDateTimeEnable').value == 'true') {
        //        document.getElementById('CalendarViewmaster').style.display = 'block';
        //    }

        //}

        function SetIsReply(replyflag) {
            document.getElementById("hdnIsReply").value = replyflag;
        }

        function ConfirmPopup(btn) {
            if ($(btn).attr('disabled') == "disabled") {
                return false;
            }
            var currentUser = document.getElementById("hdnCurrentUser").value;
            var originalCommentBy = document.getElementById("hdnOriginalCommentBy").value;
            var result = document.getElementById("hdnIsReply").value;
            if (result == '0') {
                if (!confirm('Are you sure you want to save this comment?'))
                    return false;
            }
            else if (result == '1') {
                if (!confirm('Are you sure you want to save this reply?'))
                    return false;
            }
            else if (result == '3') {
                if (currentUser != originalCommentBy) {
                    alert('You cannot delete another user\'s comments!');
                    return false;
                }
                if (!confirm('Are you sure you want to delete this reply?'))
                    return false;
            }
        };

        function ConfirmPopup1() {
            var result = document.getElementById("txtAddComment").value;
            var isedit = document.getElementById("hdnIsReply").value;
            if (result.trim() != '' && isedit != 2) {
                if (!confirm('Are you sure you want to discard your comment?'))
                    return false;
            }
        }



        //function set_str_date2(sender, args) {

        //    var vardate = new String(args.get_dates()[0]);
        //    var Dt = args.get_dates()[0];
        //    document.getElementById('txtDueDate').focus();
        //    if (document.getElementById('hdnIsDueDateEnable').value == 'true')
        //        document.getElementById('txtDueDate').value = Dt.format("MM/dd/yyyy");
        //    //document.getElementById('CalendarViewmaster1').style.display = 'none';
        //}

        //function AskConfirmation2() {
        //    if (document.getElementById('CalendarViewmaster1').style.display == 'block') {
        //        document.getElementById('CalendarViewmaster1').style.display = 'none';
        //    }

        //    else if (document.getElementById('hdnIsDateTimeEnable').value == 'true') {

        //        document.getElementById('CalendarViewmaster1').style.display = 'block';
        //    }

        //}
    </script>
    <!--Model window script-->
    <style type="text/css">
        .style1 {
            width: 29%;
        }

        .disabled {
            color: #333 !important;
        }

        .input-group-text {
            padding: .275rem .5rem
        }

    </style>
</head>
<body>
    <form id="frmLogin" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="updviewcomment" runat="server">
            <ContentTemplate>
                <asp:HiddenField ID="hdnCommentID" runat="server" />
                <asp:HiddenField ID="hdnCommentEntryID" runat="server" />
                <asp:HiddenField ID="hdnIsReply" Value="0" runat="server" />
                <asp:HiddenField ID="hdnIsDateTimeEnable" Value="false" runat="server" />
                <asp:HiddenField ID="hdnIsDueDateEnable" Value="false" runat="server" />
                <asp:HiddenField ID="hdnScrollPosinfo" runat="server" />
                <asp:HiddenField ID="hdnScrollPosmessage" runat="server" />
                <asp:HiddenField ID="hdnCurrentUser" runat="server" />
                <asp:HiddenField ID="hdnOriginalCommentBy" runat="server" />
                <asp:Panel runat="server" ID="pnlMessage" Visible="false">
                    <div style="margin-top: 200px; text-align: center;">
                        Your security group does not have a department assigned, please contact your IT
                    department for assignment. Thank you.
                    </div>
                </asp:Panel>
                <asp:Panel runat="server" ID="pnlContent">
                    <div class="modal-body" style="height: 450px; overflow-y: scroll;">

                        <div class="row">
                            <!--Left Col-->
                            <div class="col-4 col-md-4">
                                <div id="info" style="overflow: scroll; height: 385px; overflow-x: hidden;">
                                    <asp:GridView runat="server" ID="grdAllComments" AutoGenerateColumns="False" DataKeyNames="ID"
                                        ShowHeader="False" OnRowCommand="grdAllComments_OnRowCommand" ShowFooter="True"
                                        GridLines="None" Width="100%">
                                        <Columns>
                                            <asp:TemplateField>
                                                <ItemTemplate>
                                                    <%#Eval("Preview") %>
                                                    <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnID" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                        <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                    </asp:GridView>
                                </div>
                            </div>
                            <!--Left Col Ends-->
                            <!--Message Display-->
                            <div class="col-8 col-md-8">
                                <div id="MessageDiv" style="overflow: scroll; height: 200px; overflow-x: hidden;">
                                    <div class="MessageBox-lg">

                                        <asp:GridView runat="server" ID="grdSelectedCommentThread" AutoGenerateColumns="False"
                                            DataKeyNames="ID" ShowHeader="False" OnRowCommand="grdSelectedCommentThread_OnRowCommand"
                                            GridLines="None" Width="100%">
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblUserName" runat="server" Text='<%# (Eval("UpdatedDate") != null && Eval("UpdatedDate") is DateTime)?"<strong>Edited By </strong>"+Eval("User"):(Eval("IsOriginalComment").ToString())=="True"?"<strong>Added By </strong>"+Eval("User"):"<strong>Reply By </strong>"+Eval("User") %>'></asp:Label>
                                                        On
                                                            <asp:Label ID="lblCreatedDate" runat="server" Font-Bold="true" Text='<%#Eval("CommentEntryDate") %>'></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblComment" Text='<%#Eval("Comment") %>' runat="server"></asp:Label><br />
                                                        <br />
                                                        <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnCommentEntryID" />
                                                        <asp:HiddenField runat="server" Value='<%#Eval("User")%>' ID="hdnOrignator" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                            <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                        </asp:GridView>
                                        <div id="dvCommentHistory" class="border rounded border-bottom-0" style="background-color: Silver; width: 100%; height: 25px;"
                                            runat="server" visible="false">
                                            <asp:Label ID="lblAddedBy" runat="server" CssClass="m-1" Style="padding-top: 5px"></asp:Label><br />
                                            <br />
                                            <asp:Label ID="lblEditedBy" runat="server"></asp:Label>
                                        </div>
                                        <div>
                                            <asp:TextBox ID="txtAddComment" TextMode="MultiLine" Visible="false" Height="125px"
                                                Width="100%" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>

                                        <div class="form-group">
                                            <asp:Label ID="lblErrorMessage" runat="server" ForeColor="Red" Text=""></asp:Label>
                                        </div>
                                    </div>
                                </div>
                                <!--Message Form-->
                                <div class="MessageForm-lg MessageForm-lg-bg" style="height: 139px !important;">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Priority
                                             <asp:DropDownList ID="ddlPriority" runat="server" Enabled="false" CssClass="form-control form-control-sm">
                                             </asp:DropDownList>
                                        </div>
                                        <div class="col col-md">
                                            Expiration Date
                                            <div class="input-group date datePicker" id="expirationDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtExpirationDate" Enabled="false" runat="server" CssClass="form-control form-control-sm datetimepicker-input" data-target="#expirationDate"></asp:TextBox>
                                                <div class="input-group-append" data-target="#expirationDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Limit to Department
                                              <asp:DropDownList ID="ddlDepartments" runat="server" Enabled="false" CssClass="form-control form-control-sm">
                                              </asp:DropDownList>
                                        </div>
                                        <div class="col col-md">
                                            Limit to Location
                                              <asp:DropDownList ID="ddlLocations" runat="server" Enabled="false" CssClass="form-control form-control-sm">
                                              </asp:DropDownList>
                                        </div>

                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Comment Type
                                            <asp:DropDownList ID="ddlCommentType" runat="server" Enabled="false" CssClass="form-control form-control-sm"
                                                OnSelectedIndexChanged="ddlCommentType_SelectedIndexChanged" AutoPostBack="True">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col col-md" id="divDueDate" runat="server" style="display: none;">
                                         
                                            <asp:Label ID="lblDueDateText" Text="Due Date" runat="server"></asp:Label>
                                            <div class="input-group date datePicker" id="dueDate" data-target-input="nearest">
                                            <asp:TextBox ID="txtDueDate" Enabled="false" runat="server" Width="100" CssClass="form-control form-control-sm datetimepicker-input" data-target="#dueDate"></asp:TextBox>
                                                <div class="input-group-append" data-target="#dueDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>

                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="lblResponsiblePartyText" Text="Responsible Party" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtResponsibleParty" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>
                                <!--Message Form Ends-->
                            </div>
                            <!--Message Display Ends-->
                        </div>

                    </div>
                    <div class="modal-footer">
                        <div class="row" style="width: 100%">
                            <div class="col col-md text-left">
                                <asp:LinkButton ID="lnkViewAll" runat="server" OnClick="lnkViewAll_Click" Text="View all" CssClass="btn btn-sm btn-primary"></asp:LinkButton>
                                <asp:LinkButton ID="lnkTopPriority" runat="server" OnClick="lnkTopPriority_Click" Text="View Top Priority" CssClass="btn btn-sm btn-info"></asp:LinkButton>
                            </div>
                            <div class="col col-md text-right" id="ulViewComment" runat="server">

                                <asp:LinkButton ID="lnkAddComment" runat="server" OnClick="addComment_Click" OnClientClick="Javascript:SetIsReply('0');"
                                    Text="Add" CssClass="btn btn-sm btn-info"></asp:LinkButton>

                                <asp:LinkButton ID="lnkEditComment" Enabled="false" runat="server" OnClientClick="Javascript:SetIsReply('2');"
                                    OnClick="lnkEditComment_Click" Text="Edit" CssClass="btn btn-sm btn-info"></asp:LinkButton>

                                <asp:LinkButton ID="lnkDeleteComment" Enabled="false" runat="server" OnClientClick="Javascript:SetIsReply('3');return ConfirmPopup(this);"
                                    OnClick="lnkDeleteComment_Click" Text="Delete" CssClass="btn btn-sm btn-danger"></asp:LinkButton>

                                <asp:LinkButton ID="lnkReply" runat="server" OnClientClick="Javascript:SetIsReply('1');"
                                    Enabled="false" OnClick="lnkReply_Click" Text="Reply" CssClass="btn btn-sm btn-primary"></asp:LinkButton>

                                <asp:LinkButton ID="lnkCloseAll" runat="server" Text="Close All" OnClick="lnkClose_Click"
                                    OnClientClick='Javascript:Cancel();' CssClass="btn btn-sm btn-secondary"></asp:LinkButton>
                            </div>

                            <div class="col col-md text-right" id="ulAddComment" runat="server" visible="false">
                                <asp:LinkButton ID="lnkCancel" runat="server" OnClientClick="Javascript:return ConfirmPopup1();"
                                    OnClick="lnkCancel_Click" Text="Cancel" CssClass="btn btn-sm btn-secondary"></asp:LinkButton>

                                <asp:LinkButton ID="lnkSaveComment" runat="server" OnClick="lnkSaveComment_Click"
                                    OnClientClick="Javascript:return ConfirmPopup(this);" CssClass="btn btn-sm btn-info" Text="Save"></asp:LinkButton>
                            </div>
                        </div>

                    </div>
                </asp:Panel>
                <script type="text/javascript">
                //                $(function () {
                //                    $('#MessageDiv').slimScroll({
                //                        alwaysVisible: true,
                //                        height: '289px'
                //                    });
                //                    $('#info').slimScroll({
                //                        alwaysVisible: true,
                //                        height: '370px'
                //                    });
                //                });
                </script>
            </ContentTemplate>
        </asp:UpdatePanel>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>

    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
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

        $(function () {
            $('.searchable').select2({});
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
