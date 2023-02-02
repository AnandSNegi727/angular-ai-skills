<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="ViewChoiceCreditSpendHistory_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewChoiceCreditSpendHistory_Popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="">
    <meta name="description" content="">
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css">
    <link rel="stylesheet" href="CSS/layout.css" type="text/css">
    <!--[if IE 7]>
<link rel="stylesheet" href="styles/layout-ie7.css" type="text/css">
<![endif]-->
    <!--javascript-->

    <script language="javascript" language="javascript">
        function Cancel(type) {

            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            if (type == 'No DAP') {
                parent.PumaMessage('Player is not associated with any DAP plan', '');
            }
        }

        //        $(document).ready(function() {

        //            //Put in the DIV id you want to display
        //            //		launchWindow('#dialog1');

        //            //if Close button is clicked
        //            $('.window #close').click(function() {
        //                $('#mask').hide();
        //                $('.window').hide();
        //            });

        //            $('.window #button').click(function() {
        //                $('#mask').hide();
        //                $('.window').hide();
        //            });
        //        });
             
    </script>

</head>
<body>
    <form id="form1" runat="server">   
    <div id="dvPopupContainer" class="popup-content">
    <ig:WebDataGrid ID="wdgList" runat="server" Height="390px" Width="100%" 
            AutoGenerateColumns="False">
        <Columns>
            <ig:BoundDataField DataFieldName="RedeemDate" Key="RedeemDate" Width="140px" 
                DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}">
                <Header Text="Date/Time" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="SpendType" Key="SpendType" Width="140px">
                <Header Text="Type" />
            </ig:BoundDataField>
            <ig:BoundDataField DataFieldName="SpendInfo" Key="SpendInfo">
                <Header Text="Description" />
            </ig:BoundDataField>
             <ig:BoundDataField DataFieldName="RedeemAmount" Key="RedeemAmount" Width="80px" 
                DataFormatString="{0:C}">
                <Header Text="Amount" />
            </ig:BoundDataField>
           <%-- <ig:BoundDataField DataFieldName="RedeemAmount" Key="RedeemAmount" Width="80px" 
                DataFormatString="<%$ DisplayName:[ChoiceCreditFormat] %>">
                <Header Text="Amount" />
            </ig:BoundDataField>--%>
        </Columns>
        <Behaviors>
            <ig:Filtering>
            </ig:Filtering>
        </Behaviors>
    </ig:WebDataGrid>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    </form>
</body>
</html>
