<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerTab.aspx.cs" Inherits="ATI.Loyalty.WebApp.PlayerTab" %>
    <%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title></title>
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <div>
    <ig:WebTab ID="webTabPlayerDashBoard" runat="server" Height="200px" Width="34%"
                                AutoPostBackFlags-SelectedIndexChanged="On" 
        EnableOverlappingTabs="false" StyleSetName="Default">
                                <Tabs>
                                <ig:ContentTabItem    Text = "Player Info"  >
                                <Template>
                                            <div class="grid"  style="font: 12px Arial, Helvetica, sans-serif;height:100%">
                                                <table style ="height:100%;width:100%;border-width:0;">
                                                <tr>
                                                <td style="width:28%;">
                                                <table style ="height:100%;width:100%;border-width:0;">
                                                <tr>
                                                <td valign = "bottom" align = "center" style = "border-width:0">
                                                <asp:ImageButton ID="imgTier" ImageUrl = "~/Images/Club Hollywood.jpg" runat="server" Height = "70px" Width = "130px" AlternateText="Next" />
                                                </td>
                                                </tr>
                                                <tr>
                                                <td valign = "bottom" align = "center" style = "border-width:0">
                                                <asp:Button ID="BtnPrintCard" runat="server" Height = "40px" Text = "Print Card" 
                                                        Width = "130px" BorderStyle="None"/>
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                                <td>
                                                <table style ="height:100%;width:100%;border-width:0;">
                                                <tr>
                                                <td valign = "top" align = "left" style = "border-width:0">
                                                <asp:Label ID = "lblPlayerName" Text = "Mr. Jonathan Q. Smithwick III" runat = "server" />
                                                </td>
                                                </tr>
                                                <tr>
                                                <td valign = "top" align = "left" style = "border-width:0">
                                                <asp:Label ID = "lblPlayerId" Text = "IN000472817" runat = "server" />
                                                </td>
                                                </tr>
                                                 <tr>
                                                <td valign = "top" align = "left" style = "border-width:0">
                                                <asp:Label ID = "lblPlayerTier" Text = "PRODUCER" runat = "server" />
                                                </td>
                                                </tr>
                                                 <tr>
                                                <td valign = "top" align = "left" style = "border-width:0">
                                                <asp:Label ID = "lblDoj" Text="Member Since: 10/12/1995" runat = "server" />
                                                </td>
                                                </tr>
                                                 <tr>
                                                <td valign = "bottom" align = "justify" style = "border-width:0">
                                                <asp:Button ID="btnDap" runat="server" Height = "40px" 
                                                        Text = "DAP Account - Shortcut to Details" Width = "245px" BorderStyle="None"/>
                                                </td>
                                                </tr>
                                                </table>
                                                </td>
                                                </tr>
                                                </table>
                                            </div>
                                        </Template>
                                </ig:ContentTabItem>
                                <ig:ContentTabItem   Text = "Contact Info" ></ig:ContentTabItem>
                                <ig:ContentTabItem   Text = "Club Info" ></ig:ContentTabItem>
                                <ig:ContentTabItem   Text = "Player Images" ></ig:ContentTabItem>
                                </Tabs>
                                <AutoPostBackFlags SelectedIndexChanged="On"></AutoPostBackFlags>
                            </ig:WebTab>
    </div>
    </form>
</body>
</html>
