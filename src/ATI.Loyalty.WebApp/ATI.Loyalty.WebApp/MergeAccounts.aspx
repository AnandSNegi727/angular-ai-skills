<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MergeAccounts.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.MergeAccounts" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->

    <script type="text/javascript" src="js/utility.js"></script>

    <link rel="stylesheet" href="CSS/reset.css" type="text/css" />
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
        .style1
        {
            height: 202px;
        }
    </style>
    

    
    <script language="javascript" type="text/javascript">
        window.onbeforeunload = winUnload;
        function winUnload() {
            top.document.getElementById('ctl00_hidnTimeOutPeriod').value = document.getElementById('hidnAppTimeOutPeriod').value;
            top.CallTimerForMerge(parseInt(top.document.getElementById('ctl00_hidnTimeOutPeriod').value));
        }
        
        function Cancel() {
            var btnCancel = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabMergeAccounts_tmpl1_lnkTab2');
            if (btnCancel != null)   
            btnCancel.click();
        }
        function Close() {
            parent.IdMAClose.click();
        }
        function PumaMessageMergeError(msg, title) {

            var dvtitle = window.parent.document.getElementById("dvpopupheader");
            var ele = window.parent.document.getElementById("dvpopup");
            var dvmsg = window.parent.document.getElementById("dvpopupmsg");
            ele.style.display = "block";
            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;
        }

        function doTimer(VarExpireTime) {
//            alert(VarExpireTime);
            //document.getElementById('dvProgress').style.display = "block";
            //document.getElementById('DvProgress2').style.display = "block";

            //alert(parseFloat(document.getElementById('hidnAppTimeOutPeriod').value));
            var minExpTime = parseInt(document.getElementById('hidnAppTimeOutPeriod').value);
            var miliExpTime = minExpTime * 60 * 1000;
//            alert("AppTimeOut:" + miliExpTime);
            var remainderTimer;
            remainderTimer = VarExpireTime * 1000
//            alert("MergeTimeOut:" + remainderTimer);
            //alert(parseFloat(remainderTimer));
            clearTimeout(remainderTimer);
            document.getElementById('hdnMergeTimeOut').value = VarExpireTime;
            if (parseFloat(miliExpTime) < parseFloat(remainderTimer)) {
//                alert(parseInt(VarExpireTime)/60);
                top.document.getElementById('ctl00_hidnTimeOutPeriod').value = parseInt(VarExpireTime)/60;
                top.CallTimerForMerge(parseInt(VarExpireTime)/60);
//                alert(parseFloat(remainderTimer));
//                alert(parseFloat(document.getElementById('hidnAppTimeOutPeriod').value));
            }
            remainderTimer = setTimeout("SaveClick()", remainderTimer);

        }
        function SaveClick() {
            //document.getElementById('dvProgress').style.display = "none";
            //document.getElementById('DvProgress2').style.display = "none";
            //document.getElementById("hdnLnk").click();
        }
        
    </script>

</head>
<body style="background-color: #ffffff;">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="tabs-content">
        <asp:UpdatePanel ID="UpdPanel" runat="server" class="mrgn-rght10px">
            <ContentTemplate>
                <asp:Timer runat="server" ID="UpdateTimer1" Interval="5000" OnTick="UpdateTimer1_Tick" />
                <table width="100%" border="0" cellspacing="0" cellpadding="5" style="margin-left: auto;
                    margin-right: auto; margin-top: 0;">
                    <tr>
                        <td colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td width="50%" align="left">
                            <strong>&nbsp;&nbsp; Merge Victim</strong>
                        </td>
                        <td width="50%" align="left">
                            <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Merge Survivor</strong>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" align="center">
                            <div class="grid">
                                <table width="100%" border="1" cellspacing="0" cellpadding="5">
                                    <tr>
                                        <td width="40%" align="left">
                                            <asp:Label ID="LblMergeVictimID" runat="server"></asp:Label>
                                        </td>
                                        <td rowspan="2" align="center" id="tdAccountbadge" runat="server">
                                            <strong>
                                                <asp:Label ID="lblMergeAccountbadgeStatus" runat="server"></asp:Label>
                                            </strong>
                                        </td>
                                        <td width="40%" align="left">
                                            <asp:Label ID="lblMergeSurvivorID" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="left" class="alternate-row">
                                            <asp:Label ID="lblMergeVictimName" runat="server"></asp:Label>
                                        </td>
                                        <td align="left" class="alternate-row">
                                            <asp:Label ID="LblMergeSurvivorName" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td bgcolor="#CCCCCC" align="center" valign="middle" id="div1" height="154px">
                                          <%--  <div id="DvProgress2" style="display: none">
                                                <center>
                                                    <img src="Images/ajax-loader-black.gif" />
                                                </center>
                                            </div>--%>
                                              
                                            <asp:Image id="Imgajaxtimer1" runat="server" ImageUrl="~/Images/ajax-loader-black.gif" Visible="false" ImageAlign="Middle"/>

                                            <asp:UpdatePanel ID="updVictimMerge" runat="server">
                                                <ContentTemplate>
                                                    <asp:GridView ID="GVVictim" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        Height="154px" ShowHeader="false" GridLines="Horizontal">
                                                        <Columns>
                                                            <asp:BoundField DataField="VictimReasonComment" SortExpression="VictimReasonComment">
                                                            </asp:BoundField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                        <td bgcolor="#CCCCCC">
                                            <asp:GridView ID="GVInquiryProperty" runat="server" AutoGenerateColumns="False" Width="100%"
                                                Height="154px" ShowHeader="false" GridLines="Horizontal">
                                                <RowStyle BackColor="#CCCCCC" BorderWidth="1px" BorderColor="#CCCCCC" />
                                                <Columns>
                                                    <asp:BoundField DataField="PropertyName" SortExpression="PropertyName"></asp:BoundField>
                                                </Columns>
                                            </asp:GridView>
                                        </td>
                                        <td bgcolor="#CCCCCC" align="center" valign="middle" id="div2" height="154px" visible="false">
                                           <%-- <div id="dvProgress" style="display: none">
                                                <center>
                                                    <img src="Images/ajax-loader-black.gif" />
                                                </center>
                                            </div>--%>
                                            <asp:Image id="Imgajaxtimer2" runat="server" ImageUrl="~/Images/ajax-loader-black.gif" Visible="false" ImageAlign="Middle"/>
                                            <asp:UpdatePanel ID="UpdGVSurvivor" runat="server">
                                                <ContentTemplate>
                                                    <asp:GridView ID="GVSurvivor" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        Height="154px" ShowHeader="false" GridLines="Horizontal">
                                                        <Columns>
                                                            <asp:BoundField DataField="SurvivorReasonComment" SortExpression="SurvivorReasonComment">
                                                            </asp:BoundField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td align="left">
                        </td>
                        <td align="right">
                            <br />
                            <asp:Button ID="imgbtnStop" runat="server" Text="Stop" CssClass="btn small"
                                Visible="true" OnClick="imgbtnStop_Click" />
                            <asp:Button ID="BtnRetry" runat="server" Text="Retry" CssClass="btn small"
                                Visible="false" OnClick="BtnRetry_Click" />
                                <asp:HiddenField ID = "hidnAppTimeOutPeriod" runat = "server" />
                            <asp:Button ID="imgMergeinUniverse" runat="server" 
                                Text="Merge in Universe" CssClass="btn large-btn"
                                Visible="false" onclick="imgMergeinUniverse_Click" />
                            <asp:Button ID="btnMergeAccountCancel" runat="server" Text="Cancel"
                                CssClass="btn small" onclick="btnMergeAccountCancel_Click" />
                                <asp:HiddenField ID = "hdnMergeTimeOut" runat = "server" />
                            <asp:Button ID="btnMergeAccountClose" runat="server" Text="Stop" CssClass="btn small"
                                Visible="false" OnClick="btnMergeAccountClose_Click" /> <%--special case for universal merge complete--%>  
                      </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <div class="clear">
        &nbsp;</div>
    <div class="clear">
    </div>
    </form>
</body>
</html>
