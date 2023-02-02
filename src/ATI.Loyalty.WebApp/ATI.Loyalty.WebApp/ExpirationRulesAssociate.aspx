<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ExpirationRulesAssociate.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ExpirationRulesAssociate" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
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

    <script src="scripts/script.js" language="javascript" type="text/javascript"></script>

    <script src="JS/jquery.min.js" type="text/javascript"></script>
  <script language ="javascript" type="text/javascript">
    function ValidateRules()
     {
          var Msg = ''; 

          var lstAssosciatedTrans = document.getElementById("lstAssosciatedTrans");
          
          
          if (lstAssosciatedTrans.options.length == 0)
           {
              if (Msg != '')
                  Msg = Msg + "<br/>" + "Select at least one Transaction Type";
              else
                  Msg = "Select at least one Transaction Type";
              
          }
          
          
          if (Msg != '') {
              PumaMessage(Msg, "Define Rule");
              return false;
          }
          else 
          {          
              var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabExpirationRules_tmpl1_lnkTab2');
              nTab.click();
              return true;
          }

      }
      
    function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabExpirationRules_tmpl3_lnkExpirationAssociate');
            btnCancel.click();
        }
        function PumaMessage(msg, title) {
            var id = parent.document.getElementById("dialog2");
            //Get the screen height and width
            var maskHeight = $(parent.document).height();
            var maskWidth = $(parent.window).width();

            //Set heigth and width to mask to fill up the whole screen
            parent.$('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect
            parent.$('#mask').fadeIn(500);
            parent.$('#mask').fadeTo("slow", 0.5);

            // call the popup inside the iframe

            //$('#FramePopUp1').Src=url;
            // $('FramePopUp1').attr("src",); 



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
            dvtitle.innerHTML = title;

            parent.$('.window #close').click(function() {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

            parent.$('.window #button').click(function() {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });
            //if mask is clicked
            //            $('#mask').click(function() {
            //                $(this).hide();
            //                $('.window').hide();
            //            });


        }

    </script>

</head>


 
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div style="background-color:White; height:600px;">
        	<div class="tabs-content grid">
        	 <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>  
				<table width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td width="45%" valign="top">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td class="alternate-row" align="center">
                                Unassociated Transactions
                            </td>
                        </tr>
                        <tr>
                            <td>
                            <asp:ListBox ID="lstUnAssosciatedTrans" runat="server" style="height:225px; width:240px;" 
                                                SelectionMode="Multiple" Width="100%"></asp:ListBox>
                                
                            </td>
                        </tr>
                    </table>
                </td>
                <td width="10%" align="center">
                     <asp:ImageButton ID="btnAdd" runat ="server" ImageUrl ="~/Images/shift-right.jpg" 
                                            onclick="btnAdd_Click" />
                    <br />
                    <br />
                    <asp:ImageButton ID="btnRemove" runat="server" ImageUrl="~/Images/shift-left.jpg" 
                                            onclick="btnRemove_Click" />
                </td>
                <td width="45%" valign="top" align="right">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td class="alternate-row" align="center">
                                Associated Transactions
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstAssosciatedTrans" runat="server" style="height:225px; width:240px;" 
                                                SelectionMode="Multiple" Width="100%"></asp:ListBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <dl>
            <dt style="width: 570px; text-align:right;">
                <asp:ImageButton ID="BtnNext" runat="server" AlternateText="Next" 
                                                        ImageUrl="~/Images/next-btn.png"  onclick="BtnNext_Click"   />
                &nbsp;
                <asp:ImageButton ID="BtnfnCancel" runat="server" AlternateText="Cancel"  
                                                        ImageUrl="~/Images/cancel-btn.png"  OnClientClick="Cancel()" />
            </dt>
        </dl>
        <div class="clear">
        </div>
        </ContentTemplate>
			 </asp:UpdatePanel>
    </div>			
			
	</div>
    </form>
</body>
</html>
