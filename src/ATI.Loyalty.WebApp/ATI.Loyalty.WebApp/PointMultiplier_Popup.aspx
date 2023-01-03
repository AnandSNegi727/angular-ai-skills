<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PointMultiplier_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.PointMultiplier_Popup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <title></title>
    <script language="javascript" type="text/javascript">
        function CancelPopup() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            parent.Reload();

        }
    </script>
    <style type="text/css">
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight ,.igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:Panel ID="up" runat="server" Height="200px">
                        <table width="98%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td style="height: 10px;"></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td align="right">
                                    <asp:Label ID="lblName" runat="server" Text="Name:" CssClass="WEXFieldRight" Width="80px" Height="30" style="margin-right: 18px"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:TextBox ID="txtName" runat="server" CssClass="WEXFieldRight" Width="350px"></asp:TextBox>
                                </td>
                                <td align="center">
                                    <asp:CheckBox ID="chkActive" Checked="false" runat="server" Text="Active" Width="80px" CssClass="GoLeft"/>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 8px;">
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">
                                    <asp:Label ID="Label4" runat="server" Text="Description:" CssClass="WEXFieldRight" Width="80px" Height="30" style="margin-right: 18px"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:TextBox ID="TextBox1" runat="server" CssClass="WEXFieldRight" Width="350px" Height="150px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">
                                    <asp:Label ID="Label5" runat="server" Text="Basis:" CssClass="WEXFieldRight" Width="80px" style="margin-right: 18px"></asp:Label>
                                </td>
                                <td align="left" colspan="3">
                                    <asp:TextBox ID="TextBox2" runat="server" CssClass="WEXFieldRight" Width="100px" ></asp:TextBox>
 
                                    <asp:Label ID="Label8" runat="server" Text="Factor:" Width="60px" Height="20" style="margin-left: 30px" ></asp:Label>
   
                                    <asp:TextBox ID="TextBox3" runat="server" CssClass="WEXFieldRight" Width="150px" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="height: 10px;"></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td style="height: 10px;"></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td style="height: 10px;"></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                            <tr>
                                <td style="height: 10px;"></td>
                                <td></td>
                                <td></td>
                                <td></td>
                            </tr>
                        </table>
                        <div class="GoRight">
                        <asp:Label ID="lblMessage" runat="server" CssClass="NewLine GoLeft" Style="margin-left: 10px;
                margin-top: 10px; color: Red;"></asp:Label>
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel" 
                        OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save" 
                        OnClick="btnSave_Click" />
                    
                </div>
                    </asp:Panel>
            

 </form>
 </body>
 </html>