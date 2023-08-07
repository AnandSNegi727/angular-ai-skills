<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TempAccount_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.TempAccount_Popup" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>  
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/layout1.css" type="text/css" />
    <%--<script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.6.2/jquery.min.js"></script>
    --%>
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/scroll.js"></script>
    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>   
    <!--Model window script-->
    <script language="javascript" type="text/javascript">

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

        function CancelPopup() {
            Cancel();
        }

        function RedirectParent() {
            parent.RedirectToAddEditEnrollment();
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
        .grid table tr
        {
            background: none !important;
            border: 0px !important;
        }
        .grid table td
        {
            padding: 2px;
        }
        .grid table
        {
            border: 0px !important;
        }
        .style2
        {
            height: 4px;
        }
       .popup-right
        {
            width: 585px;
        }
        .style1
        {
            width: 29%;
        }
        .disabled
        {
            color: #333 !important;
        }
        .grid li {
            width: auto; 
            float: none;
        }
        .MessageBox-lg {
            width: 96.8%;
            min-height: 230px;
        }
        .contenttext {
            color:black;
            font-weight:bold;

        }
    </style>
</head>
<body>
    <form id="form1" runat="server">                    
            <table style="width: 72%;  align-content:center; margin-top: 60px; margin-left: 160px;" id="tblcheckidexpire">                
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                
                <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                <tr style="padding-top: 20px;">
                    <td colspan="2" style="text-align: left" class="contenttext">Patron account is in a temporary status.
                    </td>
                </tr>
                <tr style="padding-top: 20px;">
                    <td colspan="2" style="text-align: left" class="contenttext">Click Edit to update the patron's information, 
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align: left" class="contenttext"> or click ignore to close the window.
                        </td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
               
                <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                 <tr>
                    <td>&nbsp;
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <asp:Button Style="float: right; margin-right: 45px;"
                            ID="btnIgnore" runat="server" Text="Ignore" CssClass="btn small" OnClick="btnIgnore_Click" />
                        <asp:Button Style="float: right;" ID="btnEdit"
                            runat="server" Text="Edit" CssClass="btn small" ValidationGroup="btnEdit" OnClick="Edit_Click" />   
                    </td>
                    <td>
                                            
                    </td>
                </tr>
            </table>       
    </form>
</body>
</html>
