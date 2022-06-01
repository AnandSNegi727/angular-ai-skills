<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewPropertyDisassosciatedPersons_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.ViewPropertyDisassosciatedPersons_Popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>WebApp</title>
    <!--meta tags-->
    <meta name="keywords" content="">
    <meta name="description" content="">
    <!--stylesheets-->
    <link rel="stylesheet" href="CSS/reset.css" type="text/css">
    <link rel="stylesheet" href="CSS/layout.css" type="text/css">
    <style>
        #wdwAdd_tmpl_ctl00 {
            position: absolute;
        }

            #wdwAdd_tmpl_ctl00 .igmc_Control {
                width: 174px !important;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div align="right" id="dvPopupContainer" class="popup-content">
            <ig:WebDataGrid ID="wdgDAP" runat="server" Width="100%" Height="448px" border="0"
                InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                EnableViewState="true" CellSpacing="0" CellPadding="0" EnableDataViewState="true"
                StyleSetName="Default" ShowFooter="false" AltItemCssClass="alternate-row" ItemCssClass="item-row"
                OnPageIndexChanged="wdgDAP_PageIndexChanged">
                <Columns>
                    <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Width="30%">
                        <Header Text="Property" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Description" Key="Description" Width="30%">
                        <Header Text="DAP Plan" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="EffectiveDate" Key="EffectiveDate" Width="20%" DataType="System.DateTime"
                        DataFormatString="{0:MM/dd/yyyy}">
                        <Header Text="Effective Date" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="ExpirationDate" Key="ExpirationDate" Width="20%" DataFormatString="{0:MM/dd/yyyy}">
                        <Header Text="Expiration Date" CssClass="grid-header"></Header>
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <ig:Filtering Enabled="False">
                    </ig:Filtering>
                    <ig:Paging PageSize="5" PagerCssClass="paginator" QuickPages="2">
                    </ig:Paging>
                </Behaviors>
            </ig:WebDataGrid>
        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
    </form>
</body>
</html>
