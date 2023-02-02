<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MergeAccountsIDVerification.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.MergeAccountsIDVerification" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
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
    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <!--[if IE 7]>
<link rel="stylesheet" href="styles/layout-ie7.css" type="text/css">
<![endif]-->
    <!--javascript-->

    <script language="javascript" type="text/javascript">
        function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabMergeAccounts_tmpl1_lnkcancelTab');
            btnCancel.click();
        }
        function Next() {
            var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabMergeAccounts_tmpl1_lnkTab2');
            nTab.click();
            return true;
        }
    </script>

    <script language="javascript" type="text/javascript">

        function PumaMessage(msg, title) {            

            var dvtitle = window.parent.document.getElementById("dvpopupheader");
            var ele = window.parent.document.getElementById("dvpopup");
            var dvmsg = window.parent.document.getElementById("dvpopupmsg");
            ele.style.display = "block";
            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;
        }    
    </script>

</head>
<body style="background-color: White">
    <form id="frmMergeAccountIDVerification" runat="server" style="background-color: White;
    border-color: #999999">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="UpdERTest" runat="server">
        <ContentTemplate>
            <div id="divMergeAccount" style="border-color: #999999" class="tabs-content">
                <table width="100%" border="0" cellspacing="0" cellpadding="5" style="margin: 10px;
                    border-color: #999999">
                 
                    <tr style="height: 100%">
                        <td width="50%" align="left">
                            <strong>Merge Victim</strong>
                        </td>
                        <td width="50%" align="left">
                            <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Merge Survivor</strong>
                        </td>
                    </tr>
                 
                </table>
                <div style="width:100%; height:245px; overflow: auto;border:0px;overflow-x:hidden">
                <table border="1" cellpadding="0" cellspacing="0" width="700" style="height: 220px;
                    margin: 10px 0 10px 0;  border-color: #999999; border-style: solid; width: 100%;">
                    <tr>
                        <td class="alternate-rowColorLess alterHeight">
                            <asp:Label ID="lblVictimId" runat="server"></asp:Label>
                        </td>
                        <td align="center">
                            <strong>
                                <label>
                                    Player IDs Verified
                                    <br />
                                    <asp:CheckBox ID="chkPlayerIdVerified" runat="server" AutoPostBack="true" OnCheckedChanged="chkPlayerIdVerified_CheckedChanged1" />
                                </label>
                            </strong>
                        </td>
                        <td class="alternate-rowColorLess alterHeight">
                            <asp:Label ID="lblSurvivorId" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="alternate-row">
                            <asp:Label ID="lblVictimName" runat="server"></asp:Label>
                        </td>
                        <td style="border-top: none">
                            &nbsp;
                        </td>
                        <td class="alternate-row">
                            <asp:Label ID="lblSurvivorName" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="alternate-rowColorLess">
                            <asp:ListView ID="lstMergeVictim" runat="server">
                                <LayoutTemplate>
                                    <table id="itemPlaceholder" runat="server" border="1" cellpadding="0" visible="false">
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <div class="alternate-rowColorLess">
                                        <strong>Tier: </strong><asp:Label ID="lblTierDescription" runat="server" Text='<%# Eval("TierDescription") %>' />
                                        <br />
                                        <strong>Primary Address:</strong><br></br>
                                        <asp:Label ID="lblPrimaryAddress" runat="server" Text='<%# Eval("Address1") %>' /><br />
                                        <asp:Label ID="lblAddress2" runat="server" Text='<%# Eval("Address2") %>' /><br />
                                        <asp:Label ID="lblCity" runat="server" Text='<%# Eval("City") %>' />
                                        ,<asp:Label ID="lblState" runat="server" Text='<%# Eval("StateCodeID") %>' />
                                        ,<asp:Label ID="lblZip" runat="server" Text='<%# Eval("ZipCode") %>' /><br />
                                        <asp:Label ID="lblCountry" runat="server" Text='<%# Eval("CountryCodeID") %>' />
                                    </div>
                                </ItemTemplate>
                            </asp:ListView>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:ListView ID="lstMergeSurvivor" runat="server">
                                <LayoutTemplate>
                                    <table id="itemPlaceholder" runat="server" border="0" cellpadding="0" visible="false">
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <div class="alternate-rowColorLess">
                                        <strong>Tier: </strong><asp:Label ID="lblTierDescription" runat="server" Text='<%# Eval("TierDescription") %>' />
                                        <br />
                                        <strong>Primary Address:</strong><br></br>
                                        <asp:Label ID="lblPrimaryAddress" runat="server" Text='<%# Eval("Address1") %>' /><br />
                                        <asp:Label ID="lblAddress2" runat="server" Text='<%# Eval("Address2") %>' /><br />
                                        <asp:Label ID="lblCity" runat="server" Text='<%# Eval("City") %>' />
                                        ,<asp:Label ID="lblState" runat="server" Text='<%# Eval("StateCodeID") %>' />
                                        ,<asp:Label ID="lblZip" runat="server" Text='<%# Eval("ZipCode") %>' /><br />
                                        <asp:Label ID="lblCountry" runat="server" Text='<%# Eval("CountryCodeID") %>' />
                                    </div>
                                </ItemTemplate>
                            </asp:ListView>
                        </td>
                    </tr>
                </table>
                </div>
                <table width="100%" border="0" style="border-color: #999999">
                    <tr>
                        <td align="right" colspan="0">
                            <asp:Button ID="BtnNext" runat="server" Text="Next" CssClass="btn small"
                                OnClick="btnNext_Click"  Visible="false" />
                            &nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn small"
                                OnClientClick="return Cancel();"  style="margin-left: 0px;"/>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    </form>
</body>
</html>
