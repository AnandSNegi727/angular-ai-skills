<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardAchiever_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashBoardAchiever_Popup" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />

<%--<script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.6.2/jquery.min.js"></script>
--%>

    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="scripts/script.js" language="javascript" type="text/javascript"></script>

    <!--Model window script-->
     <script language ="javascript" type="text/javascript">

         function Cancel() {
             parent.FramePopUp1.src = "about:blank";
             parent.dialog1.style.display = 'None';
             parent.mask.style.display = 'None';
         }


         $(document).ready(function() {

             //Put in the DIV id you want to display
             //		launchWindow('#dialog1');

             //if Close button is clicked
             $('.window #close').click(function() {
                 $('#mask').hide();
                 $('.window').hide();
             });

             $('.window #button').click(function() {
                 $('#mask').hide();
                 $('.window').hide();
             });

             //if mask is clicked
             //		$('#mask').click(function () {
             //			$(this).hide();
             //			$('.window').hide();
             //		});
         });
        </script>
    

    <!--Model window script DataFormatString="{0:MM/dd/yyyy HH:mm}"-->
</head>
<body>
    <form id="frmLogin" runat="server">
     <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
        <div style ="vertical-align:top;" align="center" class ="popup-content">

        <asp:Panel ID="pnlAchiever" runat="server" style="width:410px; height:200px; border: 1px solid #333333;">
            <div class="SubHeader RevColor H26">
                <span class="TextCenter W100 GoLeft">ACHIEVER</span>
                <asp:Label CssClass="TextLeft W200 GoLeft" ID="lblEventName" runat="server"></asp:Label>
            </div>
            <div class="GoLeft W100" style="height:180px; ">
                <asp:Label CssClass="TextCenter" ID="lblIndex" runat="server" style="padding-top:10px;"></asp:Label>
                <asp:Label CssClass="TextCenter" runat="server" ID="lblRedeem" style="padding-top:60px;"></asp:Label>
            </div>
            <asp:ListBox ID="lstPrize" runat="server" CssClass="GoLeft W300" style="height:172px; width:305px;"></asp:ListBox>
        </asp:Panel>
        <asp:HiddenField ID="hidEventIndex" runat="server" />

            <br />
            <div class="popup-button" id="btnPopUp">
    <asp:ImageButton ID="btnNext" runat="server" AlternateText="Save"  style="padding-right:10px;" 
        CssClass="GoRight" ImageUrl="~/Images/buttonNext.png" onclick="btnNext_Click" 
         />
    <asp:ImageButton ID="btnBack" runat="server" AlternateText="Cancel" style="padding-right:10px;" 
        CssClass="GoRight" ImageUrl="~/Images/buttonBack.png" onclick="btnBack_Click" 
         />
        </div>
        </div>
         
    </form>
</body>
</html>
