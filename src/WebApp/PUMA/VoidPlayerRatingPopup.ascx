<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VoidPlayerRatingPopup.ascx.cs" Inherits="HA.HALo.WebApp.VoidPlayerRatingPopup" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>  
<style type="text/css">
    
    .VoidPlayerRatingPopup 
    {
        height:534px !important;
    }
     
         .disableTextBox {
            background-color: #ccc !important;
        }

        .nextEvent {
            font-weight: bold;
        }

        /*.openpopup.ig-dialog .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }*/

        .CommandButton {
            height: 30px;
        }
        .ig_Control .igdw_Control
        {
            top:22% !important;
            
        }
         
        .bg-color
        {
            background-color:#001F5F !important;
        }
        .PopupConfirmation
        {
           height:200px !important;
        }
        .OverridePopup
        {
           height:600px !important;
             
        }
        .igdw_HeaderCornerLeft,.igdw_HeaderContent,.igdw_HeaderCornerRight
        {
             background-color:#001F5F !important;
        }
        .voidbutton
        {
            width:72px;
            height:26px;
            margin:14px 0 0;
            line-height:21px;
            padding:0px;
            background-color:#001F5F;


        }
        .OverridePopup
        {
            height:640px !important;
        }

        /* The Modal (background) */
.modal {
    display: none; /* Hidden by default */
    position: fixed; /* Stay in place */
    z-index: 1; /* Sit on top */
    left: 0;
    top: 0;
    width: 100%; /* Full width */
    height: 100%; /* Full height */
    overflow: auto; /* Enable scroll if needed */
    background-color: rgb(0,0,0); /* Fallback color */
    background-color: rgba(0,0,0,0.4); /* Black w/ opacity */
}

/* Modal Content/Box */
.modal-content {
    background-color: #fefefe;
    margin: 15% auto; /* 15% from the top and centered */
    padding: 20px;
    border: 1px solid #888;
    width: 80%; /* Could be more or less, depending on screen size */
}

/* The Close Button */
.close {
    color: #aaa;
    float: right;
    font-size: 28px;
    font-weight: bold;
}

.close:hover,
.close:focus {
    color: black;
    text-decoration: none;
    cursor: pointer;
}


    </style>
  <script language="javascript" type="text/javascript">
          function SuccessMessage(msg, redirection) {
            $("#dvDilog").removeClass("displayNone");
            $("#lblSucessNotification").html(msg);
          
            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#lblSucessNotification").text('');
            return false;
        }
        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }
        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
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

        });

      
        function VoidRating() {
            var r = confirm("Are you sure you want to Void Player Rating?");
            if (r == true) {
                <%--document.getElementById('<%=lnkVoidRating.ClientID%>').click();--%>
            }
            return false;
        }
        function PumaMessage(msg, title) {
            
          

            var id = '#dialog1';
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(500);
            $('#mask').fadeTo("slow", 0.5);

            // call the popup inside the iframe

            //$('#FramePopUp1').Src=url;
            // $('FramePopUp1').attr("src",); 



            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH / 2 - $(id).height()));
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
            itr1 = 0;
            var dvtitle = document.getElementById("popupheader2");

            var dvmsg = document.getElementById("dvpopupmsg1");

            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;

            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });


        }
        
     
        function PopUpCancel() {
      
            $("#dialog2").css('display','none');
        }

        function CloseVoidPopup()
        {
           
            $("[id$='wdgVoidPlayerRatingPopup']").css('visibility', 'hidden');
        }

        function hideMask()
        {
            $('.igdw_ModalBackground').css('visibility', 'hidden');
        }

    </script>
 
<%if(PlayerRatingRow!=null) { %>
<!-- The Modal -->
<div id="myModal" class="modal">

  <!-- Modal content -->
  <div class="modal-content">
    <span class="close">&times;</span>
   <table cellpadding="0" cellspacing="5" width="98%" >

                        <tr>
                            <td width="50%">
                                <asp:Label ID="lblRatingId" Text="Rating ID" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPlayer" Text="Player ID" runat="server"></asp:Label>
                            </td>
                      
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[0] %>" disabled="disabled" />
                            </td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[1] %>" disabled="disabled" /></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblPropertyName" Text="Property Name" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRatingTypeName" Text="Rating Type" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[2] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[3] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblGameDate" Text="Game Date" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblLocationID" Text="Location ID" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =string.Format("{0:MM/dd/yyyy}",PlayerRatingRow[4]) %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[5] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblGameID" Text="Game ID" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDeptID" Text="Dept ID" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[6] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[7] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAreaID" Text="Area ID" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTimePlayed" Text="Time Played" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[8] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[9] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMarkerBuyIn" Text="Marker BuyIn" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCpvBuyIn" Text="Cpv BuyIn" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% = PlayerRatingRow[10]%>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[11] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOtherBuyIn" Text="Other BuyIn" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTotalBuyIn" Text="Total BuyIn" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[12] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[13] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCashBuyIn" Text="Cash BuyIn" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblMoneyBuyIn" Text="Money BuyIn" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[14] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[15] %>" disabled="disabled" />

                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblChipIn" Text="Chip In" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblChipOut" Text="Chip Out" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[16] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[17] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRedeemCash" Text="Redeem Cash" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRedeemChip" Text="Redeem Chip" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[18] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[19] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRatedBy" Text="RatedBy" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCalcTheoPct" Text="CalcTheoPct" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[20] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[21] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTableAveBet" Text="Table AveBet" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTableActualwin" Text="Table Actual win" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[22] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[23] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTableTheoWin" Text="Table Theo Win" runat="server"></asp:Label>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[24] %>" disabled="disabled" />

                            </td>

                        </tr>
                    </table>
  </div>

</div>

     <%--   <asp:UpdatePanel runat="server" ID="VoidPlayerRatingPanel" >
            <ContentTemplate>
                
                
                    <div id="grid" runat="server">
                     
                    <div style="float:left; width:400px">
                    <table cellpadding="0" cellspacing="5" width="98%" >

                        <tr>
                            <td width="50%">
                                <asp:Label ID="lblRatingId" Text="Rating ID" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblPlayer" Text="Player ID" runat="server"></asp:Label>
                            </td>
                      
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[0] %>" disabled="disabled" />
                            </td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[1] %>" disabled="disabled" /></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblPropertyName" Text="Property Name" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRatingTypeName" Text="Rating Type" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[2] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[3] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblGameDate" Text="Game Date" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblLocationID" Text="Location ID" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =string.Format("{0:MM/dd/yyyy}",PlayerRatingRow[4]) %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[5] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblGameID" Text="Game ID" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblDeptID" Text="Dept ID" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[6] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[7] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblAreaID" Text="Area ID" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTimePlayed" Text="Time Played" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[8] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[9] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMarkerBuyIn" Text="Marker BuyIn" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCpvBuyIn" Text="Cpv BuyIn" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% = PlayerRatingRow[10]%>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[11] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOtherBuyIn" Text="Other BuyIn" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTotalBuyIn" Text="Total BuyIn" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[12] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[13] %>" disabled="disabled" /></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCashBuyIn" Text="Cash BuyIn" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblMoneyBuyIn" Text="Money BuyIn" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[14] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[15] %>" disabled="disabled" />

                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblChipIn" Text="Chip In" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblChipOut" Text="Chip Out" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[16] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[17] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRedeemCash" Text="Redeem Cash" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblRedeemChip" Text="Redeem Chip" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[18] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[19] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRatedBy" Text="RatedBy" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblCalcTheoPct" Text="CalcTheoPct" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[20] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[21] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTableAveBet" Text="Table AveBet" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTableActualwin" Text="Table Actual win" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[22] %>" disabled="disabled" /></td>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[23] %>" disabled="disabled" />

                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTableTheoWin" Text="Table Theo Win" runat="server"></asp:Label>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <input type="text" value="<% =PlayerRatingRow[24] %>" disabled="disabled" />

                            </td>

                        </tr>
                    </table>
                    </div>

                    <div style="float:left; margin-top:18px">
<asp:Button ID="btnVoidRating" runat="server"  CssClass="btn btnmodify btnTM" Text="Void Rating" OnClick="btnVoidRating_Click" />
                    </div>
                    
                </div>
                             
          </ContentTemplate>
               
        </asp:UpdatePanel>--%>
<asp:UpdatePanel runat="server" ID="VoidPlayerRatingPanelPopup">
                     <ContentTemplate> 
            <ig:WebDialogWindow ID="wdgConfiramationPopup"   runat="server" Height="100px" Modal="True" Moveable="False" CssClass="PopupConfirmation" Width="500px" WindowState="Hidden" >
                        <ContentPane>
                            <Template>
                                <div style="clear: both; height: 40px;">
                                </div>
                                <div style="clear: both; text-align: center; height: 65px;">
                                    <asp:Label runat="server" ID="lblconfirmText" Text=""></asp:Label>
                                </div>
                                <div align="center">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Button CssClass="GoLeft btn small" ID="btnOk" Text="OK" runat="server"
                                                    OnClick="btnOk_Click" />
                                            </td>
                                             <td>
                                                <asp:Button CssClass="GoLeft btn small" ID="Button1" Text="Cancel" runat="server"
                                                    OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="CONFIRMATION" CssClass="bg-color">
                            <CloseBox Visible="False"></CloseBox>
                        </Header>
                        <AutoPostBackFlags WindowStateChange="On" />
                        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
                    </ig:WebDialogWindow>
            <ig:WebDialogWindow ID="wdgSuccessPopup"  runat="server" Height="200px" Modal="True" Moveable="False" Width="500px" WindowState="Hidden" InitialLocation="Centered"
                        CssClass="">
                        <ContentPane>
                            <Template>
                                <div style="clear: both; height: 40px;">
                                </div>
                                <div style="clear: both; text-align: center; height: 65px;">
                                    <asp:Label runat="server" ID="lblsuccessText" Text=""></asp:Label>
                                </div>
                                <div align="center">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Button CssClass="GoLeft btn small" ID="Button2" Text="OK" runat="server"
                                                    OnClick="btnConfirm_Click" />
                                            </td>
                                            
                                        </tr>
                                    </table>
                                </div>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="Rating Exceptions" CssClass="bg-color">
                            <CloseBox Visible="False"></CloseBox>
                        </Header>
                        <AutoPostBackFlags WindowStateChange="On" />
                        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
                    </ig:WebDialogWindow>
            <div id="dialog2" class="window1" style="width: 300px; height: 220px; border: 1px solid black">
		<div id="popupheader2" class="popup-header bg-color">
		</div>
		<div class="popup-content">
			<div class="popup-img">
				<img src="images/icon_exclamation.png" />
			</div>
			<div class="popup-text" id="dvpopupmsg1">
			</div>
			<div class="clear">
			</div>
			<div class="popup-button" style="margin-right: 100px;">
				<input type="button" style="width: 80px;" value="OK" onclick="PopUpCancel();" />
			</div>
		</div>
	</div>
            <ig:WebDialogWindow ID="wdgOverride" runat="server"   Modal="True" Width="500px" CssClass="OverridePopup"
        WindowState="Hidden"  >
        <ContentPane>
            <Template>
                <div style="clear: both;">
                    <uc1:ucOverride ID="ucOverride" runat="server" OnOnOK="ucOverride_OnOK" OnOnCancel="ucOverride_OnCancel" />
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Validation">
            <CloseBox Visible="False"></CloseBox>
        </Header>
        <AutoPostBackFlags WindowStateChange="On" />
        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
    </ig:WebDialogWindow>
                  
               </ContentTemplate>
              </asp:UpdatePanel>
 <%}%>