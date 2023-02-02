<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdministrationEarningRulesProperties.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AdministrationEarningRulesProperties"  %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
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
    <script src="scripts/script.js" language="javascript" type="text/javascript"></script>
</head>
<body style="background-color:White;" >
    <form id="frmEarnProp" runat="server" >
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

     
    
        <style type="text/css">
        .calendar
    {
display:none;
position:absolute;
    }
    </style>
    
  <script language="javascript" type="text/javascript">
      function AskConfirmation()
       {
          if (document.getElementById('<%= CalendarView.ClientID%>').style.display == 'block')
           {
           
              document.getElementById('<%= CalendarView.ClientID%>').style.display = 'none';
          }
          else 
          {
              document.getElementById('<%= CalendarView.ClientID%>').style.display = 'block';
          }

      }
      function set_str_date(sender, args)
       {
          var vardate = new String(args.get_dates()[0]);
          var Dt = args.get_dates()[0];
          document.getElementById('<%=txtFromDayMSK.ClientID %>').focus();
          document.getElementById('<%=txtFromDayMSK.ClientID %>').value = Dt.format("MM/dd/yyyy");
          document.getElementById('<%= CalendarView.ClientID%>').style.display = 'none';
      }
      function AskConfirmation1() {
          if (document.getElementById('<%= CalendarTwo.ClientID%>').style.display == 'block') {

              document.getElementById('<%= CalendarTwo.ClientID%>').style.display = 'none';
          }
          else {
              document.getElementById('<%= CalendarTwo.ClientID%>').style.display = 'block';
          }
      }
      function set_str_date2(sender, args) {
          var vardate = new String(args.get_dates()[0]);
          var Dt = args.get_dates()[0];
          document.getElementById('<%=txtToDayMSK.ClientID %>').focus();
          document.getElementById('<%=txtToDayMSK.ClientID %>').value = Dt.format("MM/dd/yyyy");
          document.getElementById('<%= CalendarTwo.ClientID%>').style.display = 'none';
      }
      function cancelEvent() {

          var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabEarningRules_tmpl3_lnkEarningCancel');
          btnCancel.click();

      }

      function ValidateRules() {
          var Msg = ''; ;

          var lstActive = document.getElementById("ListActiveTo");
          var txtFromDay = document.getElementById("txtFromDayMSK");
          var txtToDay = document.getElementById("txtToDayMSK");

          if (txtFromDay.value != '') {
              if (txtToDay.value == '') {
                  Msg = "Select Rule active to date";
              }

          }

          if (txtToDay.value != '') {
              if (txtFromDay.value == '') {
                  Msg = "Select Rule active From date";
              }

          }
          
//          if (lstActive.options.length == 0) {
//              if (Msg != '')
//                  Msg = Msg + "<br/>" + "Selected property not found";
//              else
//                  Msg = "Selected property not found";
//              
//          }
          
          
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

      }

     function setEarningRuleProgress() {
         var hdnCtrl = parent.document.getElementById('ctl00_hdnEarningRuleProgress');
         if (hdnCtrl !=null) {
             hdnCtrl.value = "1";
         }
      }
      



   </script>
    <div class="main-content" style="background-color:White;">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate >
       
<%--        <div class="right-panel" >
--%>      
        
        	<div class="tabs-content grid">
							<table width="99%" border="0" cellspacing="0" cellpadding="0" style="border:0px; border-collapse:inherit;">
							<tr>
									<td style="font-size:12;"><b>Rule Active From:</b></td><td> &nbsp;</td><td style="font-size:12"><b>Rule Active To:</b>  </td><td></td>
</tr>
<tr>
 <td>
<%--  <ig:WebMaskEditor ID="txtFromDayMSK" runat="server" InputMask="##/##/####" 
                                        Width="150px" CssClass="inputDate" NullText="">
                                    </ig:WebMaskEditor>--%>
                                    <asp:TextBox ID="txtFromDayMSK" runat="server" Width="150" CssClass="inputDate" ></asp:TextBox> <img id="img1" runat="server" onclick="javascript:AskConfirmation();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="width: 20px;
                                                                                    height: 20px; vertical-align:middle; " /></strong></td><td> &nbsp;</td><td>  
<%--    <ig:WebMaskEditor ID="txtToDayMSK" runat="server" InputMask="##/##/####"  CssClass="inputDate" NullText="" 
                                        Width="150px">
                                    </ig:WebMaskEditor>--%>
                                     <asp:TextBox ID="txtToDayMSK" runat="server" Width="150" CssClass="inputDate" ></asp:TextBox> <img id="img2" runat="server" onclick="javascript:AskConfirmation1();" 
                                        src="~/Images/calendar_icon.png" 
                                        style="width: 20px;
                                                                                    height: 20px;vertical-align:middle;" /></strong></td><td>&nbsp;</td>
                               </tr><tr> <td>
                                    <ig:WebMonthCalendar ID="CalendarView" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default">
                                        <clientevents selectionchanged="set_str_date" />
                                    <clientevents selectionchanged="set_str_date" /></ig:WebMonthCalendar>
                                    
                                 
                                </td>
                                <td>
                                    <%--	<input type="text" value="dd/mm/yyyy hh:mm" />--%>
                                   </td>
                                <td>
                                    <ig:WebMonthCalendar ID="CalendarTwo" runat="server" 
                                        ChangeMonthToDateClicked="true" CssClass="calendar" EnableMonthDropDown="True" 
                                        EnableWeekNumbers="true" EnableYearDropDown="True" 
                                        StyleSetName="Default">
                                        <clientevents selectionchanged="set_str_date2" />
                                    <clientevents selectionchanged="set_str_date2" /></ig:WebMonthCalendar>
                                </td>
                                </tr>
								<tr>
									<td width="45%" valign="top">
									<table width="100%" border="0" cellspacing="0" cellpadding="0">
											<tr>
												<td class="alternate-row" align="center" style="font-size:smaller;">Unselected Properties</td>
											</tr>
											<tr>
												<td><%--<select multiple="multiple" style="height:175px; width:240px;">
													<option value="1">Hollywood Casino at Kansas Speedway</option>
													<option value="2">Hollywood Casino Lawrenceburg</option>
													<option value="3">Hollywood Casino Perryville</option>
													<option value="4">Black Gold Casino</option>
													<option value="5">Hollywood Casino Toledo</option>
												</select>--%>
												 <asp:ListBox ID="ListActiveFrom" runat="server" style="height:175px; width:240px;" 
                                                SelectionMode="Multiple" Width="100%"></asp:ListBox>
												</td>
											</tr>
										</table></td>
									<td width="10%" align="center"><%--<input name="" type="button" value="&gt;"  style="width:50px; margin-bottom:5px;" />--%>
									  <%--<asp:Button ID="BtnAdd" runat="server" Style="width: 50px; margin-bottom: 5px;" 
                                    Text="&gt;" onclick="BtnAdd_Click" />--%>
                                    
                                    
                                    <asp:ImageButton ID="BtnAdd" runat ="server" ImageUrl="~/Images/shift-right.jpg" CssClass="mrgn-btm5px"
                                            onclick="BtnAdd_Click1" />
										<br />
										<%--<input name="" type="button" value="&lt;"  style="width:50px; margin-bottom:5px;"/>--%>
										  <%--<asp:Button ID="Btnremove" runat="server" 
                                    Style="width: 50px; margin-bottom: 5px;" Text="&lt;" onclick="Btnremove_Click" />--%>
                                     <asp:ImageButton ID="Btnremove" runat="server" ImageUrl="~/Images/shift-left.jpg" 
                                            onclick="Btnremove_Click1" />
                                    
										</td>
									<td width="45%" valign="top" align="right">
									<table width="100%" border="0" cellspacing="0" cellpadding="0">
											<tr>
												<td class="alternate-row" align="center" style="font-size:smaller;">Selected Properties</td>
											</tr>
											<tr>
												<td><%--<select multiple="multiple" style="height:175px; width:240px;">
													<option value="0">None</option>
												</select>--%>
												 <asp:ListBox ID="ListActiveTo" runat="server"  style="height:175px; width:230px;"
                                                SelectionMode="Multiple" Width="100%"></asp:ListBox>
												</td>
											</tr>
										</table>
										
										</td>
								</tr>
							</table>
							<dl>
								<dt style="width:567px;text-align:right;">
									<%--<input name="Next" type="button" value="Next" />--%>
									<%--<asp:Button ID="BtnNext" runat="server" Text="Next" Width="75" 
                                        onclick="BtnNext_Click" />--%>
                                        <asp:Button ID="BtnNext" runat="server" Text="Next" CssClass="btn small"  onclick="BtnNext_Click"   />
									
								<%--	<input name="Cancel" type="button" value="Cancel" />--%>
							<%--	<asp:Button ID="BtnfnCancel" runat="server" Text="Cancel" Width="75" 
                                        onclick="BtnfnCancel_Click"  />--%>
                                         <asp:Button ID="BtnfnCancel" runat="server" Text="Cancel" CssClass="btn small" OnClientClick="cancelEvent()" />
								</dt>
							</dl>
							<div class="clear"></div>
						</div>
						
        
<%--				</div>
--%>			
			</ContentTemplate>
			 </asp:UpdatePanel>
			</div>


</form>
</body>
</html>
