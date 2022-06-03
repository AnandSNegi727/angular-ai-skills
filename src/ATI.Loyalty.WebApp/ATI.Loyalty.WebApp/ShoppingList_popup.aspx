<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ShoppingList_popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ShoppingList_popup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server" id="Head1">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title></title>
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(document).ready(function () { window.print(); });        
    </script>
    <style type="text/css">
        .giftWrapper
        {
            font-size: 16px;
            font-family: Arial, Helvetica, sans-serif;
            color: #000;
        }
        .giftWrapper .textCenter
        {
            text-align: center;
        }
        .giftWrapper
        {
            max-width: 1003px;
            margin: 20px auto;
        }
        .giftWrapper .mt15
        {
            margin-top: 15px;
        }
        .giftWrapper .mt10
        {
            margin-top: 10px;
        }
        .giftWrapper .logoimage
        {
            max-height: 60px;
            width: auto;
        }
        .giftWrapper h4
        {
            font-size: 20px;
        }
        .giftWrapper .pull-left
        {
            float: left;
        }
        .giftWrapper .pull-right
        {
            float: right;
        }
        .clearfix:after
        {
            visibility: hidden;
            display: block;
            font-size: 0;
            content: " ";
            clear: both;
            height: 0;
        }
        * html .clearfix
        {
            zoom: 1;
        }
        /* IE6 */
        *:first-child + html .clearfix
        {
            zoom: 1;
        }
        /* IE7 */
        .giftWrapper table
        {
            text-align: center;
            width: 100%;
        }
        
        .giftWrapper table td div
        {
            border-bottom: 1px solid #000;
        }
        .giftWrapper table td
        {
            padding: 0 10px;
        }
        
        .giftWrapper table tbody td div
        {
            height: 35px;
        }
        .textitalic
        {
            font-style: italic;
        }
        .pointnumber
        {
            margin-top: 35px;
        }
        
        .pd5
        {
            padding: 0 5px;
        }
        .mt5
        {
            margin-top: 5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <!--content section starts here-->
    <div class="giftWrapper">
        <div class="logo textCenter pd5">
            <asp:Image runat="server" class="logoimage" ID="imgLogo" />
        </div>
        <h4 class="textCenter pd5">
            Welcome to <span>
                <asp:Label runat="server" ID="lblEventName"></asp:Label></span>
        </h4>
        <div class="clearfix pd5">
            <div class="pull-left mt5">
                <div>
                    Name:
                    <asp:Label runat="server" ID="lblGuestName"></asp:Label></div>
                <div class="mt10">
                    You have
                    <asp:Label runat="server" ID="lblpoint"></asp:Label>
                    points to redeem!</div>
            </div>
            <div class="pull-right">
                <asp:Image runat="server" Height="70px" ID="imgBarcode" />
            </div>
        </div>
        <div class="mt15">
            <table class="table">
                <thead>
                    <tr>
                        <td>
                            <div>
                                <strong>Item #</strong></div>
                        </td>
                        <td>
                            <div>
                                <strong>Description of Item</strong></div>
                        </td>
                        <td>
                            <div>
                                <strong># Pts</strong></div>
                        </td>
                        <td>
                            <div>
                                <strong>Quantity</strong></div>
                        </td>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                        <td>
                            <div>
                            </div>
                        </td>
                    </tr>                                        
                </tbody>
            </table>
        </div>
        <div class="textitalic pointnumber pd5" style="font-size:8px">
            Number of Points available are as of
            <asp:Label runat="server" ID="lblDate" Font-Italic="true"></asp:Label>.</div>
    </div>
    <!--content section ends here-->
    </form>
</body>
</html>
