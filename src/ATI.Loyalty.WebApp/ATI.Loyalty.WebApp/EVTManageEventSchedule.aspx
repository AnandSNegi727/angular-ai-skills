<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    CodeBehind="EVTManageEventSchedule.aspx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTManageEventSchedule" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Src="~/Event Management/ucViewEventScheduleSeries.ascx" TagPrefix="uc1" TagName="ucViewEventScheduleSeries" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>
<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
    
<style type="text/css">
    #ctl00_ContentPlaceHolder1_ucViewEventScheduleSeries_wdwEventBlock
    {
        width: 760px !important;
        height: 456px !important;
    }
    #ctl00_ContentPlaceHolder1_ucViewEventScheduleSeries_wdwOfferSearch
    {
        width: 650px !important;
        height: 550px !important;  
    }
    #ctl00_ContentPlaceHolder1_ucViewEventScheduleSeries_wdwOfferSearch .igdw_BodyContent
    {
        height: 100% !important;
    }
</style>
    
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <div class="main-contentcc" style="height: auto;">
        <table cellpadding="0" cellspacing="0" border="0" width="100%" style="background-color: #ffffff;">
            <tr>
                <td valign="top" style="padding-left: 5px; padding-right: 2px; padding-top: 6px;"
                    width="100%" height="80%">
                    <table width="100%">
                        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
                    </table>
                </td>
            </tr>
        </table>
    </div>
    <div class="clear"></div>
    <uc1:ucViewEventScheduleSeries runat="server" ID="ucViewEventScheduleSeries" />  
      <div class="ig-dialog">
        <ig:WebDialogWindow ID="wdwOfferSearch" runat="server" Modal="True" WindowState="Hidden"
           InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <uc1:ucEventOfferSearch runat="server" ID="ucEventOfferSearch" />
                </Template>
            </ContentPane>
            <Header CaptionText="Offer Search" BackColor="#001F5F">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
   <script src="../JS/jquery.min.js" type="text/javascript"></script>
<script src="../JS/jquery.timepicker.js" type="text/javascript"></script>
<script src="../JS/bootstrap-datepicker.js" type="text/javascript"></script>
<script src="../JS/datepairModified.js" type="text/javascript"></script> 
<script src="../JS/Bootstrap/Popper.js"  type="text/javascript" ></script>
<script src="../JS/Bootstrap/bootstrap.js" type="text/javascript" ></script>
</asp:Content>
