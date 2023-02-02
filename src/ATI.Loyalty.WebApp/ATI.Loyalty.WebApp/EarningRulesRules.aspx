<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EarningRulesRules.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.EarningRulesRules" Title="" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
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
      <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script language="javascript">
        var itr1 = 0;
        function PumaMessage(msg, title) {
            //            document.getElementById("hdntittle").value = msg;
            //            document.getElementById("hdnmsg").value = title;
            ////            alert(document.getElementById("hdntittle").value);
            //            alert(document.getElementById("hdnmsg").value);
            if (itr1 == 0) {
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
            }
        }
        
     function ValidateRules() {
     var Msg = '';
         var lstRType = document.getElementById("lstSeRatingType");
         var lstGType = document.getElementById("lstSeGameTypes");  
         var txtBValue = document.getElementById("txtBasisValue");
         var txtERate = document.getElementById("txtEarningRate");
         
         if (txtBValue.value == '')
         Msg = "Basis Value not found";
         
         if (txtERate.value == '')
         {
           if(Msg != '')
               Msg = Msg + "<br/>" + "Earning Rate not found";
           else
           Msg =  "Earning Rate not found";
         }
         
//         if (lstRType.options.length == 0)
//         {
//           if(Msg != '')
//               Msg = Msg + "<br/>" + "Rating Type not found";
//           else
//           Msg =  "Rating Type not found";
//         }
//           if(lstGType.options.length == 0)
//           {
//           if(Msg != '')
//               Msg = Msg + "<br/>" + "Game Type not found";
//           else
//               Msg = "Game Type not found";
//          // alert(Msg);
//   }
         if (Msg != '') {
       PumaMessage(Msg, "Define Rule");
       return false;
   }
   else {
       var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabEarningRules_tmpl1_lnkTab2');
       nTab.click();
       return true;
   }
       
}


//function PumaMessage(msg, title) {

//    var dvtitle = window.parent.document.getElementById("dvpopupheader");
//    var ele = window.parent.document.getElementById("dvpopup");
//    var dvmsg = window.parent.document.getElementById("dvpopupmsg");
//    ele.style.display = "block";
//    dvmsg.innerHTML = msg;
//    dvtitle.innerHTML = title;
//}     


     function Cancel() {
         var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabEarningRules_tmpl3_lnkEarningCancel');
         btnCancel.click();
     }

    </script>
    
    <script src="scripts/script.js" language="javascript" type="text/javascript"></script>

    <!--Model window script-->
    <!--Model window script-->
</head>
<body  style="background-color:#ffffff">
    <form id="frmLogin" runat="server">
  <%--  <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>--%>
    <div class="tabs-content grid">
        <table width="98%" border="0"  cellspacing="0" cellpadding="0" style="border: 0px;
            border-collapse: inherit;font:12px Arial, Helvetica, sans-serif;">
              <tr>
						<td style = "height:10px;padding-left:10px;">
						</td>
						</tr>
						<tr>
						<td style = "height:10px;padding-left:10px;">
						</td>
						</tr>
            <tr>
                <td colspan="3" style = "font-size:11;padding-left:20px;">
                    <b>Earning Basis:</b>&nbsp;
                    <asp:DropDownList ID="ddlEBasis" runat="server" AutoPostBack="True" CssClass="ddlstyle"
                        Height="26px" Width="80px">
                    </asp:DropDownList>
                    &nbsp;&nbsp;<b>Basis Value:</b>&nbsp;
                    <asp:TextBox ID="txtBasisValue" Width="80px" Text="" runat="server"></asp:TextBox>
                    &nbsp;&nbsp;<b>Earning Rate:</b>&nbsp;
                    <asp:TextBox ID="txtEarningRate" Width="80px" Text="" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td width="30%" valign="top" style = "padding-left:20px;">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" style = "font:12px Arial, Helvetica, sans-serif;">
                        <tr>
                            <td style = "height:20px;" class="alternate-row" align="center">
                                Rating Types
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstRatingType" runat="server" Height="70px" AutoPostBack="false"
                                    SelectionMode="Multiple" Width="100%"></asp:ListBox>
                            </td>
                        </tr>
                    </table>
                </td>
                <td width="3%" align="center" >
                 <asp:ImageButton ID="BtnAdd" runat ="server" ImageUrl ="~/Images/shift-right.jpg" 
                                            onclick="BtnAdd_Click" CssClass="mrgn-btm10px" />
                    <%--<asp:Button ID="BtnAdd" runat="server" Text="&gt;" 
                        Style="width: 50px; margin-bottom:1px;" onclick="BtnAdd_Click" />--%>
                    <asp:ImageButton ID="Btnremove" runat="server" ImageUrl="~/Images/shift-left.jpg" 
                                            onclick="Btnremove_Click" />
                    <%--<asp:Button ID="Btnremove" runat="server" Text="&lt;" 
                        Style="width: 50px; margin-bottom: 3px;" onclick="Btnremove_Click" />--%>
                </td>
                <td width="30%" valign="top" align="right">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" style = "font:12px Arial, Helvetica, sans-serif;">
                        <tr>
                            <td style = "height:20px;" class="alternate-row" align="center">
                                Selected Rating Types
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstSeRatingType" runat="server" SelectionMode="Multiple" Width="100%"
                                    Height="70px"  AutoPostBack="false"></asp:ListBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="30%" valign="top" style = "padding-left:20px;">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" style = "font:12px Arial, Helvetica, sans-serif;">
                        <tr>
                            <td style = "height:20px;" class="alternate-row" align="center">
                                Game Types
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstGameType" runat="server" SelectionMode="Multiple" Width="100%"
                                    Height="70px"></asp:ListBox>
                            </td>
                        </tr>
                    </table>
                </td>
                <td width="3%" align="center">
                <asp:ImageButton ID="BtnAddGType" runat ="server" ImageUrl ="~/Images/shift-right.jpg" 
                                            onclick="BtnAddGType_Click" CssClass="mrgn-btm10px" />
                    <%--<asp:Button ID="BtnAddGType" runat="server" Text="&gt;" 
                        Style="width: 50px; margin-bottom:1px;" onclick="BtnAddGType_Click" />--%>
                    <asp:ImageButton ID="BtnRemoveGType" runat="server" ImageUrl="~/Images/shift-left.jpg" 
                                            onclick="BtnRemoveGType_Click" />
                    <%--<asp:Button ID="BtnRemoveGType" runat="server" Text="&lt;" 
                        Style="width: 50px; margin-bottom: 3px;" onclick="BtnRemoveGType_Click" />--%>
                </td>
                <td width="30%" valign="top" align="right">
                    <table width="100%" border="0" cellspacing="0" cellpadding="0" style = "font:12px Arial, Helvetica, sans-serif;">
                        <tr>
                            <td style = "height:20px;" class="alternate-row" align="center">
                                Selected Game Types
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstSeGameTypes" runat="server" SelectionMode="Multiple" Width="100%"
                                    Height="70px"></asp:ListBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            
        </table>

      <%-- <tr>
                                                <td colspan = "2">
                                                    &nbsp;
                                                </td>
                                                <td style="text-align: left; padding-right: 25px;">
                                                    <asp:ImageButton ID="btnEdit" runat="server" AlternateText="Edit" ImageUrl="~/Images/edit-btn.png"
                                                        OnClick="btnEdit_Click" />&nbsp;&nbsp;&nbsp;
                                                    <asp:ImageButton ID="ImageButton1" runat="server" AlternateText="Add" 
                                                        ImageUrl="~/Images/add-btn.png" onclick="btnAdd_Click" />&nbsp;&nbsp;&nbsp;
                                                    <asp:ImageButton ID="ImageButton2" runat="server" AlternateText="Next" 
                                                        ImageUrl="~/Images/next-btn.png" onclick="btnNext_Click"/>&nbsp;&nbsp;&nbsp;
                                                    <asp:ImageButton ID="ImageButton3" runat="server" AlternateText="Cancel" 
                                                        ImageUrl="~/Images/cancel-btn.png" onclick="btnCancel_Click" />
                                                </td>--%>

        <dl>
            <dt  style="width:97%; text-align: right;">
            <asp:Button ID="BtnNext" runat="server" Text="Next" CssClass="btn small" onclick="BtnNext_Click"/>
              <%--  <asp:Button ID="BtnNext" runat="server" Text="Next" onclick="BtnNext_Click" />--%>
                 <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn small"
                    OnClientClick = "Cancel();" />
                <%--<asp:Button ID="btnCancel" OnClientClick = "Cancel();" runat="server" Text="Cancel" />--%>
            </dt>
        </dl>
        <div class="clear">
        </div>
    </div>
    </form>
</body>
</html>
