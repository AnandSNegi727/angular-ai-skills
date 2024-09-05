<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManagePlayerInterests_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ManagePlayerInterests" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.EditorControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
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

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->

    <script language="javascript" type="text/javascript">

        function UnselectedSearchList() {

            var selectionEl = document.getElementById('<%= lstNonSelectedInterest.ClientID %>');
            var tb = document.getElementById('<%= txtUnslctFltrIntrst.ClientID %>');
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

        function SelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstSelectedInterest.ClientID %>');
            var tb = document.getElementById('<%= txtSlctdFltrIntrst.ClientID %>');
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

        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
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

        function DisplayStatus() {
            document.getElementById('syncTable').style.display = "none";
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
        }
        function RefreshDashBoard() {

            parent.IdPlayerDetails.click();
        }

        $(document).ready(function () {

            //Put in the DIV id you want to display
            //		launchWindow('#dialog1');

            //if Close button is clicked
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            //if mask is clicked
            //		$('#mask').click(function () {
            //			$(this).hide();
            //			$('.window').hide();
            //		});


        });

        function LogoutToMain() {
            Cancel();
            parent.RedirectToLogin();
        }

        function DisablelnkButtons() {
            if ($("#lnkAddPreference").attr('disabled') == "disabled")
                $("#lnkAddPreference").addClass('disabled');
            else
                $("#lnkAddPreference").removeClass('disabled');

            if ($("#lnkEditPreference").attr('disabled') == "disabled")
                $("#lnkEditPreference").addClass('disabled');
            else
                $("#lnkEditPreference").removeClass('disabled');
            if ($("#lnkDeletePreference").attr('disabled') == "disabled")
                $("#lnkDeletePreference").addClass('disabled');
            else
                $("#lnkDeletePreference").removeClass('disabled');
            if ($("#lnkReply").attr('disabled') == "disabled")
                $("#lnkReply").addClass('disabled');
            else
                $("#lnkReply").removeClass('disabled');
        }

        function AskConfirmation1() {
            if (document.getElementById('CalendarViewmaster').style.display == 'block') {
                document.getElementById('CalendarViewmaster').style.display = 'none';
            }
            else if (document.getElementById('hdnIsDateTimeEnable').value == 'true') {
                document.getElementById('CalendarViewmaster').style.display = 'block';
            }

        }

        function SetIsReply(replyflag) {
            document.getElementById("hdnIsReply").value = replyflag;
        }

        function ConfirmPopup(btn) {
            if ($(btn).attr('disabled') == "disabled") {
                return false;
            }
            var currentUser = document.getElementById("hdnCurrentUser").value;
            var originalPreferenceBy = document.getElementById("hdnOriginalPreferenceBy").value;

            var result = document.getElementById("hdnIsReply").value;
            if (result == '0') {
                if (!confirm('Are you sure you want to save this Preference?'))
                    return false;
            }
            else if (result == '1') {
                if (!confirm('Are you sure you want to save this reply?'))
                    return false;
            }
            else if (result == '3') {
                if (document.getElementById("hdnIsReply").value == "0") {
                    if (currentUser != originalPreferenceBy) {
                        alert('You cannot delete another user\'s Preferences!');
                        return false;
                    }
                }
                if (!confirm('Are you sure you want to delete this reply?'))
                    return false;
            }
        };

        function ConfirmPopup1() {
            var result = document.getElementById("txtAddPreference").value;
            var isedit = document.getElementById("hdnIsReply").value;
            if (result.trim() != '' && isedit != 2) {
                if (!confirm('Are you sure you want to discard your Preference?'))
                    return false;
            }
        }

        function AskConfirmation2() {
            if (document.getElementById('CalendarViewmaster1').style.display == 'block') {
                document.getElementById('CalendarViewmaster1').style.display = 'none';
            }

            else if (document.getElementById('hdnIsDateTimeEnable').value == 'true') {
                document.getElementById('CalendarViewmaster1').style.display = 'block';
            }
        }
        function setMessageDivScroll() {
            //            var bigDivMessage = document.getElementById("MessageDiv");
            //            bigDivMessage.scrollTop = 0;
        }

    </script>

    <style type="text/css">
        .nav-link {
            padding-top: .15rem;
            padding-bottom: .15rem;
            padding-left: .35rem;
            padding-right: .35rem;
        }

        .table td, .table th {
            padding: .35rem !important;            
        }

        p {
            margin-top: 0;
            margin-bottom: 0;
            font: inherit !important;
        }

    </style>

</head>
<body>
    <form id="frmLogin" runat="server">
        <div style="vertical-align: top;" align="center" class="popup-content">
            <div id="dvProgress" style="position: absolute; top: 50%; left: 40%; width: 127px; height: auto; z-index: 500; display: none;">
                <%-- <asp:UpdateProgress ID="updProgress" runat="server">                                           
                <ProgressTemplate>--%>
                <center>
                    <table style="height: 53px; width: 36px;">
                        <tr>
                            <td>
                                <img src="Images/ajax-loader-black.gif" alt="" />
                            </td>
                        </tr>
                    </table>
                </center>
                <%--     
                </ProgressTemplate>
            </asp:UpdateProgress>--%>
            </div>
            <div class="m-1">
                <div class="card">
                    <div class="card-header">
                        <ul class="card-title nav nav-pills">
                            <li class="nav-item">
                                <asp:LinkButton ID="btnTabInterest" runat="server" CssClass="nav-link active" Text="Interests" OnClick="btnTabInterest_Click" />
                            </li>
                            <li class="nav-item">
                                <asp:LinkButton ID="btnTabPreference" runat="server" CssClass="nav-link" Text="Preferences" OnClick="btnTabPreference_Click" />
                            </li>
                        </ul>
                    </div>

                    <asp:Panel runat="server" ID="pnlInterest" Visible="false">
                        <div class="card-body" style="min-height: 375px!important;">
                            <asp:Panel ID="pnlFltrInterest" runat="server" CssClass="row">
                                <div class="col-5 col-md-5">
                                    <asp:TextBox ID="txtUnslctFltrIntrst" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnselectedSearchList()" onsearch="UnselectedSearchList()"
                                        MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                    <asp:ListBox ID="lstNonSelectedInterest" runat="server" CssClass="form-control form-control-sm border-top-0 mpi-height" DataTextField="Name" DataValueField="GameCodeID" SelectionMode="Multiple"></asp:ListBox>
                                </div>

                                <div class="col-2 col-md-2 pt-3">
                                    <div class="form-group text-center">
                                        <asp:LinkButton ID="btnAddInterest" runat="server" CssClass="btn btn-sm" OnClick="btnAddInterest_Click">
                                                            <i class="fas fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                    </div>
                                    <div class="form-group text-center">
                                        <asp:LinkButton ID="btnAddAllInterest" runat="server" CssClass="btn btn-sm" OnClick="btnAddAllInterest_Click">
                                                            <i class="fas fa-2x fa-angle-double-right text-info"></i>        
                                        </asp:LinkButton>
                                    </div>
                                    <div class="form-group text-center">
                                        <asp:LinkButton ID="btnRemoveAllInterest" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAllInterest_Click">
                                                             <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                        </asp:LinkButton>
                                    </div>
                                    <div class="form-group text-center">
                                        <asp:LinkButton ID="btnRemoveInterest" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveInterest_Click">
                                                            <i class="fas fa-2x fa-angle-left text-info"></i>
                                        </asp:LinkButton>
                                    </div>

                                </div>

                                <div class="col-5 col-md-5">
                                    <asp:TextBox ID="txtSlctdFltrIntrst" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedSearchList()" onsearch="SelectedSearchList()" MaxLength="80"
                                        runat="server" placeholder="Search"></asp:TextBox>
                                    <asp:ListBox ID="lstSelectedInterest" runat="server" CssClass="form-control form-control-sm border-top-0 mpi-height" SelectionMode="Multiple" DataTextField="Name" DataValueField="GameCodeID"></asp:ListBox>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="card-footer text-right">
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSave_Click" />
                        </div>
                    </asp:Panel>

                    <asp:Panel runat="server" ID="pnlPrefrence" Visible="false">
                        <asp:ScriptManager ID="ScriptManager1" runat="server">
                        </asp:ScriptManager>
                        <asp:UpdatePanel ID="updviewPreference" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hdnIsReply" Value="0" runat="server" />
                                <asp:HiddenField ID="hdndeleteotherall" Value="0" runat="server" />
                                <asp:HiddenField ID="hdnPreferenceID" runat="server" />
                                <asp:HiddenField ID="hdnPreferenceEntryID" runat="server" />
                                <asp:HiddenField ID="hdnIsDateTimeEnable" Value="false" runat="server" />
                                <asp:HiddenField ID="hdnIsDueDateEnable" Value="false" runat="server" />
                                <asp:HiddenField ID="hdnScrollPosinfo" runat="server" />
                                <asp:HiddenField ID="hdnScrollPosmessage" runat="server" />
                                <asp:HiddenField ID="hdnCurrentUser" runat="server" />
                                <asp:HiddenField ID="hdnOriginalPreferenceBy" runat="server" />
                                <asp:Panel runat="server" ID="pnlMessage" Visible="false" CssClass="row">
                                    <div class="col col-md text-center">
                                        Your security group does not have a department assigned, please contact your IT department for assignment. Thank you.
                                    </div>
                                </asp:Panel>
                                <asp:Panel runat="server" ID="pnlContent">
                                    <div class="card-body text-left" style="min-height: 375px!important;">

                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <span>Property</span>
                                                <asp:DropDownList runat="server" ID="ddlProperty" AutoPostBack="True" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlProperty_OnSelectedIndexChanged" />
                                            </div>
                                            <div class="col-6 col-md-6">
                                                <span>Category</span>
                                                <asp:DropDownList runat="server" ID="ddlCategory" AutoPostBack="True" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlCategory_OnSelectedIndexChanged" />
                                            </div>
                                        </div>

                                        <div class="row form-group pl-1" style="height:280px!important;">
                                            <div class="col-3 col-md-3 border rounded scroll-y pt-1">
                                                <asp:GridView runat="server" ID="grdAllPreferences" AutoGenerateColumns="False" DataKeyNames="ID"
                                                    ShowHeader="False" ShowFooter="True" OnRowCommand="grdAllPreferences_OnRowCommand"
                                                    GridLines="None" CssClass="table table-head-fixed text-nowrap">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <%#Eval("Preview") %>
                                                                <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnID" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                    <%-- <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>--%>
                                                </asp:GridView>
                                            </div>

                                            <div class="col-9 col-md-9 border rounded pt-1">
                                                <asp:GridView runat="server" ID="grdSelectedPreferenceThread" AutoGenerateColumns="False"
                                                    DataKeyNames="ID" ShowHeader="False" OnRowCommand="grdSelectedPreferenceThread_OnRowCommand"
                                                    GridLines="None" CssClass="table table-head-fixed text-nowrap">
                                                    <Columns>
                                                        <asp:TemplateField>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblUserName" runat="server" Text='<%# (Eval("UpdatedDate") != null && Eval("UpdatedDate") is DateTime)?"<strong>Edited By </strong>"+Eval("User"):(Eval("IsOriginalPreference").ToString())=="True"?"<strong>Added By </strong>"+Eval("User"):"<strong>Reply By </strong>"+Eval("User") %>'></asp:Label>
                                                                On
                                                                <asp:Label ID="lblCreatedDate" runat="server" Font-Bold="true" Text='<%#Eval("PreferenceEntryDate") %>'></asp:Label>
                                                                <br />
                                                                <asp:Label ID="lblPreference" Text='<%#Eval("Preference") %>' runat="server"></asp:Label>
                                                                <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnPreferenceEntryID" />
                                                                <asp:HiddenField runat="server" Value='<%#Eval("UserID")%>' ID="hdnOrignator" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>

                                                <div id="dvPreferenceHistory" runat="server" visible="false">
                                                    <div class="row form-group ">
                                                        <div class="col col-md">
                                                            <asp:Label ID="lblAddedBy" runat="server"></asp:Label>
                                                            <asp:Label ID="lblEditedBy" runat="server"></asp:Label>
                                                            <asp:TextBox ID="txtAddPreference" TextMode="MultiLine" Visible="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col col-md text-center">
                                                <asp:Label ID="lblErrorMessage" CssClass="error" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="card-footer text-right">
                                        <div id="ulViewPreference" runat="server" class="col col-md text-right">
                                            <asp:LinkButton ID="lnkAddPreference" runat="server" Enabled="False" CssClass="btn btn-sm btn-info"
                                                OnClick="lnkAddPreference_OnClick" Text="Add" OnClientClick="Javascript:SetIsReply('0');"></asp:LinkButton>
                                            <asp:LinkButton ID="lnkEditPreference" Enabled="false" CssClass="btn btn-sm btn-primary" runat="server" OnClientClick="Javascript:SetIsReply('2');" Text="Edit" OnClick="lnkEditPreference_OnClick"></asp:LinkButton>
                                            <asp:LinkButton ID="lnkDeletePreference" Enabled="false" CssClass="btn btn-sm btn-danger" runat="server" OnClientClick="Javascript:SetIsReply('3');return ConfirmPopup(this);" Text="Delete"
                                                OnClick="lnkDeletePreference_OnClick"></asp:LinkButton>
                                            <asp:LinkButton ID="lnkReply" runat="server" Enabled="false" CssClass="btn btn-sm btn-secondary"
                                                Text="Reply" OnClick="lnkReply_OnClick" OnClientClick="Javascript:SetIsReply('1');"></asp:LinkButton>
                                            <asp:LinkButton ID="lnkCloseAll" runat="server" CssClass="btn btn-sm btn-secondary" Text="Close All" OnClientClick='Javascript:Cancel();'></asp:LinkButton>
                                        </div>

                                        <div id="ulAddPreference" runat="server" visible="false">
                                            <asp:LinkButton ID="lnkSavePreference" runat="server" OnClick="lnkSavePreference_OnClick" CssClass="btn btn-sm btn-info" Text="Save" OnClientClick="Javascript:return ConfirmPopup(this);"></asp:LinkButton>
                                            <asp:LinkButton ID="lnkCancel" runat="server" Text="Cancel" OnClick="lnkCancel_OnClick" CssClass="btn btn-sm btn-secondary" OnClientClick="Javascript:return ConfirmPopup1();"></asp:LinkButton>
                                        </div>
                                    </div>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </asp:Panel>
                </div>

            </div>
        </div>
        <asp:HiddenField ID="hdnTopPreferenceThread" runat="server" />
        <asp:HiddenField ID="hdnDefaultInterestID" runat="server" />
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>
</body>
</html>
