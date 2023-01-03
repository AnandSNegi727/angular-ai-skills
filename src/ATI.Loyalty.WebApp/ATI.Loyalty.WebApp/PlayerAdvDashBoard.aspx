<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlayerAdvDashBoard.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PlayerAdvDashBoard" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
    <%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">

</asp:Content>
<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
<ig:WebTab ID="webTabPlayerDashBoard" runat="server" Height="230px" Width="50%"
                                AutoPostBackFlags-SelectedIndexChanged="On" 
        EnableOverlappingTabs="false" StyleSetName="Default">
                                <Tabs>
                                <ig:ContentTabItem   Text = "Player Info"  >
                                <Template>
                                            <div class="grid" style="font: 12px Arial, Helvetica, sans-serif;">
                                                <table>
                                                <tr>
                                                <td style ="width:200px;">
                                                <asp:Button id = "printCard" Text = "Print Card" runat = "server" />
                                                </td>
                                                 <td>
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
</asp:Content>
