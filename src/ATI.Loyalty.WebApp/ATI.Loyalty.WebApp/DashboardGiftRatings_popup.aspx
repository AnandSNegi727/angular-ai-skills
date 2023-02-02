<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashboardGiftRatings_popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashboardGiftRatings_popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register TagPrefix="a" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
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
    <link rel="stylesheet" href="CSS/ig_res/Default/ig_dataGrid.css" type="text/css" />
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/scroll.js"></script>
    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>
    <script src="scripts/script.js" language="javascript" type="text/javascript"></script>
    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        $(function(){
            $('#DivScroll').slimScroll({
                alwaysVisible: true,
                height: '230px',
            }); 
             $('#DivScrollMemo').slimScroll({
                alwaysVisible: true,
                height: '230px',
            });       
        });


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
    <div style="vertical-align: top;" align="center" class="popup-content">
        <ig:WebDataGrid ID="wdgTierPointDetails" runat="server" Width="98%" Height="100px"
            border="1" CellSpacing="0" cellpadding="0" DataKeyFields="TransactionDate" Key="TransactionDate"
            StyleSetName="Default" ItemCssClass="item-row" AltItemCssClass="alternate-row"
            AutoGenerateColumns="false" OnInitializeRow="wdgTierPointDetails_InitializeRow">
            <Columns>
                <ig:BoundDataField DataFieldName="RatingID" Key="RatingID" Hidden="true">
                    <Header Text="RatingID"></Header>
                </ig:BoundDataField>
                <ig:TemplateDataField Header-Text = "Date/Time" Key = "TransactionDate">
                    <ItemTemplate>
                    <asp:Label  ID="lblDate" runat="server" Text='<%# Eval("TransactionDate")%>'></asp:Label>
                    </ItemTemplate>                            
                </ig:TemplateDataField>
                <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                    <Header Text="Property" />
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="TransactionTypeDesc" Key="TransactionTypeDesc"
                    Header-Text="Transaction Type">
                    <Header Text="Transaction Type" />
                </ig:BoundDataField>
                <ig:BoundDataField DataFieldName="GiftPoint" Key="GiftPoint" DataFormatString="<%$ DisplayName:[TierPointFormat] %>">
                    <Header Text="<%$ DisplayName:[GiftName] %>" />
                </ig:BoundDataField>
            </Columns>
        </ig:WebDataGrid>
        <div style="width: 98%; margin-top: 5px;">
            <div class="GoLeft DetailView" style="width: 44%; border: 1px solid #000">
                <div id="DivScroll" style="width: 100%; height: 200px;">
                    <asp:DetailsView ID="wdgRatings" runat="server" BorderStyle="None">
                    </asp:DetailsView>
                </div>
            </div>
            <div class="GoRight MemoView TextLeft" style="width: 50%; border: 1px solid #000">
                <div id="DivScrollMemo" style="width: 100%; height: 200px;" align="left">                   
                    &nbsp;<asp:Literal ID="litRetail" runat="server"></asp:Literal>
                </div>
            </div>
        </div>
        <div class="popup-button" id="btnPopUp">
            <br />
            <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel" OnClientClick="Cancel();" />
        </div>
    </div>
    </form>
</body>
</html>
