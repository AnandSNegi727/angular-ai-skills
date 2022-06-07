<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardPlayPlus.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashboardPlayPlus" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<%@ Register assembly="Infragistics35.Web.v11.2" namespace="Infragistics.Web.UI.GridControls" tagprefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
    <script type="text/javascript" src="js/utility.js"></script>
    <script type="text/javascript" src="js/utility.js"></script>
    <script src="js/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function StopParent() {
            parent.IdStopTimer.click();
        }

        function doTimerAdjustentries() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;
            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("AdjustentriesClick()", 100);

        }

        function PumaMessage(msg, title) {
            var message = $("#hdnmessage").val();
            if (message != "") {
                msg = message;
            }
            var id = parent.document.getElementById("dialog2");
            //Get the screen height and width
            var maskHeight = $(parent.document).height();
            var maskWidth = $(parent.window).width();

            //Set heigth and width to mask to fill up the whole screen
            parent.$('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect
            parent.$('#mask').fadeIn(500);
            parent.$('#mask').fadeTo("slow", 0.5);


            //Get the window height and width
            var winH = $(parent.window).height();
            var winW = $(parent.window).width();

            //Set the popup window to center
            $(id).css('top', winH / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);

            var dvtitle = parent.document.getElementById("popupheader2");

            var dvmsg = parent.document.getElementById("dvpopupmsg1");

            var hdmsg = parent.document.getElementById("ctl00_msg1");

            var hdtitle = parent.document.getElementById("ctl00_title1");

            hdmsg.value = msg;

            hdtitle.value = title;

            var dvtitle = parent.document.getElementById("popupheader2");

            var dvmsg = parent.document.getElementById("dvpopupmsg1");

            dvmsg.innerHTML = msg;
            dvmsg.setAttribute("align", "left");
            dvtitle.innerHTML = title;

            parent.$('.window #close').click(function () {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

            parent.$('.window #button').click(function () {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

        }
    </script>
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
         .disableTextBox
        {
            background-color: #ccc !important;
        }
        .nextEvent{ font-weight: bold;}
        
        .openpopup.ig-dialog .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }

        .CommandButton {
            height: 30px;
        }


        .ig-dialog.openpopup .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }
        .window1 {
            height: 240px !important;
        }
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight ,.igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }
        .igdw_BodyContent {
            border: solid 1px #999999;
        }
        .ig-dialog .grid ul li span.errortxt {
            color: red !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField runat="server" ID="hdnDefaultTab" Value="0" />
    <asp:HiddenField ID="hdnmessage" runat="server" ClientIDMode="Static" />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div id="dvProgress" style="position: absolute; top: 50%; left: 40%; width: 127px;
        height: auto; z-index: 500; display: none;">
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
    <div class="tabs-content" style="height: 491px; padding: 0;">
        <div style="height: 20px;
            font-weight: bold">
            
        </div>
        <asp:Panel ID="pnlPlayerPromotions" Width="98%" Height="491" runat="server" Style="padding: 5px;">
            <div class="GoLeft">
                <strong></strong></div>
            
            <div style="clear: both;">
            </div>
            <ig:WebDataGrid ID="wdgPlayerPlayPlus" runat="server" Width="100%" Height="360px"
                Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PlayPlusID"
                key="PlayPlusID" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                <Columns>                   
                    <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDateTime" Width="23%" DataFormatString="{0:MM/dd/yyyy h:mm tt}">
                        <Header Text="Transaction Date"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Property" Key="Property" Width="20%">
                        <Header Text="Property"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="TransactionLocation" Key="TransactionLocation" Width="20%">
                        <Header Text="Transaction Location"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="TransactionType" Key="TransactionType" Width="20%">
                        <Header Text="Transaction Type"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Amount" Key="Amount" Width="20%">
                        <Header Text="Transaction Amount"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="PlayBalance" Key="PlayBalance" Width="20%">
                        <Header Text="Play+ Balance"></Header>
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <ig:Activation Enabled="true" />
                    <ig:Filtering EnableInheritance="True">
                    </ig:Filtering>
                </Behaviors>
            </ig:WebDataGrid>
            <div style="clear: both; height: 10px;">
            </div>
        </asp:Panel>
    </div>
    <div class="clear">
        &nbsp;</div>
    </form>
</body>
</html>
<script language="javascript">
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    if (prm != null) {
        prm.add_endRequest(function (sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('.ig-dialog .ig_Header').addClass('bg-color');
            }
        });
    };
</script>
