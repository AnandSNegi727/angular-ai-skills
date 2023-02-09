<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Token.aspx.cs" Inherits="ATI.Loyalty.WebApp.Token" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Loyalty WEB</title>
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <!--javascript-->
    <script src="JS/jquery.min.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
    <div id="MainDiv" runat="server" style="width: 100%">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px;
            height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                        </td>
                    </tr>
                </table>
            </center>
        </div>
        <div id="dvContent" style="background-color: White; left: 5%;">
            <asp:UpdatePanel ID="TokenTest" runat="server">
                <ContentTemplate>
                    <table border="0" cellpadding="3" cellspacing="7" width="70px" style="margin: 9px;">
                        <tr>
                            <td>
                                <asp:Label ID="lblLogoName" Text="Logo" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="dropDownList" Style="width: 160px;" ToolTip="Type" runat="server">
                                </asp:DropDownList>
                                <%--<asp:Label ID="labelLogo" runat="server" Text="Logo_Name"></asp:Label>--%>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert" Text="Insert" CssClass="btn small" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td>
                                <asp:Label ID="labelLogo" runat="server" Text="Logo_Name"></asp:Label>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCurrentDate" Text="" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelCurrentDate" runat="server" Text="Current_Date"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert1" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCurrentTime" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelCurrentTime" runat="server" Text="Current_Time"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert2" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOperatorName" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelOperatorName" runat="server" Text="Operator_Name"></asp:Label>
                                <%--<a href="Token.aspx">Token.aspx</a>--%>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert3" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCarrierName" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelCarrierName" runat="server" Text="Carrier_Name"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert4" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTourStartdate" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelTourStartDate" runat="server" Text="Tour_StartDate"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert5" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTourArrivalTime" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelTourArrivalTime" runat="server" Text="Tour_ArrivalTime"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert6" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTourEndDate" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelTourEndDate" runat="server" Text="Tour_EndDate"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert7" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTourDepartTime" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelTourDepartTime" runat="server" Text="Tour_DepartTime"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert8" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblManifestCount" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelManifestCount" runat="server" Text="Manifest_Count"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert9" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCommissionStrategy" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelCommissionStrategy" runat="server" Text="Commission_Strategy"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert10" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblConfirmation" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelConfirmation" runat="server" Text="Confirmation#"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert11" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOperatorAddress" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelOperatorAddress" runat="server" Text="Operator_Address"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert12" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCarrierAddress" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelCarrierAddress" runat="server" Text="Carrier_Address"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert13" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOperatorContact" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelOperatorContact" runat="server" Text="Operator_Contact"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert17" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCarrierContact" runat="server" Text=""></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="labelCarrierContact" runat="server" Text="Carrier_Contact"></asp:Label>
                            </td>
                            <td>
                                <asp:Button ID="btnInsert18" runat="server" CssClass="btn small" Text="Insert" />
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
            <div>
                <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
                    <div class="GoRight">
                        <asp:Button ID="btnCancel" runat="server" CssClass="btn large" Text="Cancel" />
                    </div>
                </asp:Panel>
            </div>
        </div>
    </div>
    </form>
</body>
</html>
