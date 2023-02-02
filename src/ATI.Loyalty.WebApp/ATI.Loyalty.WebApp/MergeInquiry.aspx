<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MergeInquiry.aspx.cs" Inherits="ATI.Loyalty.WebApp.MergeInquiry" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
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
        .RowstyleSpecial
        {
            background-color: #cccccc;
        }
    </style>

    <script language="javascript" type="text/javascript">
        window.onbeforeunload = winUnload;
        function winUnload() {
            top.document.getElementById('ctl00_hidnTimeOutPeriod').value = document.getElementById('hidnAppTimeOutPeriod').value;
            top.CallTimerForMerge(parseInt(top.document.getElementById('ctl00_hidnTimeOutPeriod').value));
        }

        function doTimer(VarExpireTime) {
            //alert(VarExpireTime);
            //document.getElementById('dvProgress').style.display = "block";
            //document.getElementById('DvProgress2').style.display = "block";

            //alert(parseFloat(document.getElementById('hidnAppTimeOutPeriod').value));
            var minExpTime = parseInt(document.getElementById('hidnAppTimeOutPeriod').value);
            var miliExpTime = minExpTime * 60 * 1000;
            //alert("AppTimeOut:" + miliExpTime);
            var remainderTimer;
            remainderTimer = VarExpireTime * 1000
            
            //alert(parseFloat(remainderTimer));
            clearTimeout(remainderTimer);
            document.getElementById('hdnMergeTimeOut').value = VarExpireTime;
            if (parseFloat(miliExpTime) < parseFloat(remainderTimer)) {
                //alert(parseInt(VarExpireTime)/60);
                top.document.getElementById('ctl00_hidnTimeOutPeriod').value = parseInt(VarExpireTime) / 60;
                top.CallTimerForMerge(parseInt(VarExpireTime) / 60);
                //top.doTimer(top.document.getElementById('ctl00_hidnTimeOutPeriod'));
                //alert(parseFloat(remainderTimer));
                //alert(parseFloat(document.getElementById('hidnAppTimeOutPeriod').value));
                //alert("AppTimeoutChanged");
            }
            //remainderTimer = setTimeout("PumaMessageMergeinquiry('Merge will expire','Merge Time Out')", remainderTimer - 25 * 1000);
            remainderTimer = setTimeout("SaveClick()", remainderTimer);
        }

        function SaveClick() {
            //document.getElementById('dvProgress').style.display = "none";
            //document.getElementById('DvProgress2').style.display = "none";
            //document.getElementById("hdnLnk").click();
        }

        function DisableTimer() {
            //document.getElementById('dvProgress').style.display = "none";
            //document.getElementById('DvProgress2').style.display = "none";

        }
    </script>

    <script language="javascript" type="text/javascript">
        function Cancel() {
            var btnCancel = parent.parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabMergeAccounts_tmpl1_lnkcancelTab');   
            if(btnCancel != null)                    
            btnCancel.click();
        }
        function Next() {
            var nTab = parent.document.getElementById('ctl00_ContentPlaceHolder1_webTabMergeAccounts_tmpl1_lnkTab2');
            if (document.getElementById('hdnMergeStatus').value = "true")
            nTab.click();
            return true;
        }
        
        function PumaMessageMergeinquiry(msg, title) {            

            var dvtitle = window.parent.document.getElementById("dvpopupheader");
            var ele = window.parent.document.getElementById("dvpopup");
            var dvmsg = window.parent.document.getElementById("dvpopupmsg");
            ele.style.display = "block";
            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;
        }
    </script>

</head>
<body style="background-color: #ffffff;">
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="tabs-content">
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
    <ContentTemplate>
    <asp:Timer runat="server" ID="UpdateTimer" Interval="5000" OnTick="UpdateTimer_Tick" />
    </ContentTemplate>
     <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="UpdateTimer" EventName="Tick" />
                    </Triggers>
    </asp:UpdatePanel>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server" class="mrgn-rght10px">
            <ContentTemplate>
                <table width="100%" border="0" cellspacing="0" cellpadding="5" style="margin-left: auto;
                    margin-right: 10px; margin-top: 0;">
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
                            <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                Merge Survivor</strong>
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
                                        <td rowspan="2" align="center" id="tdMergeInquirybadge" runat="server">
                                            <strong>
                                                <asp:Label ID="lblMergeInquirybadgeStatus" runat="server"></asp:Label>
                                            </strong>
                                            <asp:CheckBox ID="chkInquiryOK" runat="server" Visible="false" Text="OK" AutoPostBack="true"
                                                OnCheckedChanged="chkInquiryOK_CheckedChanged" />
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
                                           <%-- <div id="DvProgress2" style="display: none">
                                            <center>
                                            <img src="Images/ajax-loader-black.gif" />
                                        </center>--%>
                                        
 
                                            <asp:Image ID="image1" runat="server" ImageUrl="~/Images/ajax-loader-black.gif" Visible="true"
                                                ImageAlign="Middle" />
                                           <%-- </div>--%>
                                            <asp:UpdatePanel ID="UpdvictimInquiry" runat="server">
                                                <ContentTemplate>
                                                    <asp:GridView ID="GVVictimInquiry" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        Height="154px" ShowHeader="false" GridLines="Horizontal">
                                                        <Columns>
                                                            <asp:BoundField DataField="VictimReasonComment"></asp:BoundField>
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
                                            <%-- <asp:Repeater ID="rptInquiryProperty" runat="server">
                                        <ItemTemplate>
                                            <div>
                                                <%# Eval("PropertyName")%>:
                                            </div>
                                        </ItemTemplate>
                                    </asp:Repeater>--%>
                                        </td>
                                        <td bgcolor="#CCCCCC" align="center" valign="middle" id="div2" height="154px" visible="false">
                                            <%-- <div id="dvProgress" style="display: none" runat="server">
                                        <center>
                                            <img src="Images/ajax-loader-black.gif" />
                                        </center>
                                    </div>--%>
                                   
                                           <asp:Image ID="image2" runat="server" ImageUrl="~/Images/ajax-loader-black.gif" Visible="true"
                                                ImageAlign="Middle" />
                                            <asp:UpdatePanel runat="server" ID="updSurvivorinquiry">
                                                <ContentTemplate>
                                                    <asp:GridView ID="GVSurvivorInquiry" runat="server" AutoGenerateColumns="False" Width="100%"
                                                        Height="154px" ShowHeader="false" GridLines="Horizontal">
                                                        <Columns>
                                                            <asp:BoundField DataField="SurvivorReasonComment"></asp:BoundField>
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
                            <strong>&nbsp;&nbsp; Last Merge Inquiry Performed:
                                <asp:Label ID="lbllastmergeinquirydate" runat="server"></asp:Label>
                                <asp:Label ID="lbllastMergeinquirytime" runat="server"></asp:Label>
                            </strong>
                        </td>
                        <td align="right">
                            <br />
                            <asp:Button ID="imgbtnStop" runat="server" Text="Stop" CssClass="btn small" Visible="true" OnClick="imgbtnStop_Click" />
                            <asp:Button ID="BtnRetry" runat="server" Text="Retry" CssClass="btn small" Visible="false" OnClick="BtnRetry_Click" />
                            <asp:Button ID="BtnTestAgain" runat="server" Text="TestAgain" CssClass="btn small" Visible="false" OnClick="BtnTestAgain_Click" />
                            <asp:Button ID="BtnMerge" runat="server" Text="Merge" CssClass="btn small" Visible="false" OnClick="BtnMerge_Click" />
                            <asp:Button ID="btnMergeInquiryCancel" runat="server" Text="Cancel" CssClass="btn small" OnClick="btnMergeInquiryCancel_Click" OnClientClick="return Cancel();" />
                            <asp:HiddenField ID="hdnduration" runat="server" />
                            <asp:HiddenField ID="hdnMergeStatus" runat="server" />
                            <asp:HiddenField ID="hdnInquiryStarttime" runat="server" />
                            <asp:HiddenField ID = "hidnAppTimeOutPeriod" runat = "server" />
                            <asp:HiddenField ID = "hdnMergeTimeOut" runat = "server" />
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
