<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OptIn_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.OptIn_Popup" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head runat="server">
    <title>Untitled Page</title>
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <script language ="javascript" type ="text/javascript" >
            
        function Cancel() 
        {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            window.parent.document.getElementById('mask').style.display = 'None';
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div style="margin-top:30px; margin-left:100px;">
        <div style="height:200px; overflow:auto;">
        <asp:ListView ID="ListView1" runat="server" DataSourceID="odsOptIn" 
            EnableModelValidation="True">
            <EmptyDataTemplate>
                <table runat="server" style="">
                    <tr>
                        <td>
                            No data was returned.</td>
                    </tr>
                </table>
            </EmptyDataTemplate>
            <ItemTemplate>
                <tr style="">
                    <td width="40">
                        <asp:CheckBox ID="chkActive" runat="server" 
                            Checked='<%# Eval("Active") %>' Enabled="true" />
                    </td>
                    <td width="200">
                        <asp:Label ID="OptInTypeDescLabel" runat="server" 
                            Text='<%# Eval("OptInTypeDesc") %>' />
                            <asp:HiddenField ID="hidOptInTypeID" runat="server" 
                            Value='<%# Eval("OptInTypeID") %>' />
                    </td>
                </tr>
            </ItemTemplate>
            <LayoutTemplate>
                <table runat="server">
                    <tr runat="server">
                        <td runat="server">
                            <table ID="itemPlaceholderContainer" runat="server" border="0" style="">
<%--                                <tr runat="server" style="">
                                    <th runat="server">
                                        OptInTypeID</th>
                                    <th runat="server">
                                        OptInTypeDesc</th>
                                    <th runat="server">
                                        Active</th>
                                </tr>--%>
                                <tr ID="itemPlaceholder" runat="server">
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr runat="server">
                        <td runat="server" style="">
                        </td>
                    </tr>
                </table>
            </LayoutTemplate>
        </asp:ListView>
        </div>
        <asp:Label ID="lblMessage" runat="server" Text="" Height="25" style="margin-left:150px;"></asp:Label>
        <div style="clear:both;"></div>
        <asp:LinkButton ID="btnPopupCancel" CssClass="CommandButton GoRight" runat="server" width="100" style="margin-right:120px;"  OnClientClick="Cancel();">Cancel</asp:LinkButton>
        <asp:LinkButton ID="btnPopupSave" CssClass="CommandButton GoRight" 
            runat="server" Width="100" style="margin-right:20px;" 
            onclick="btnPopupSave_Click" >Save</asp:LinkButton>
    </div>

        <asp:ObjectDataSource ID="odsOptIn" runat="server" 
            SelectMethod="GetCurrentOptin" TypeName="BUSINESS.DAL.OptInDAL">
            <SelectParameters>
                <asp:SessionParameter DefaultValue="0" Name="playerID" SessionField="playerid" 
                    Type="Int64" />
            </SelectParameters>
        </asp:ObjectDataSource>
    

    </form>
</body>
</html>
