<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConfigurationTiersSliceOff.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigurationTiersSliceOff" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<asp:Content ID="ConfigTierSliceOff" runat ="server" ContentPlaceHolderID ="ContentPlaceHolder1"  >

    <div class="main-content" >

    <div  align="center">
    <ig:WebDataGrid ID="wdgConfigTierSliceOff" runat="server" Width="98%" Height="90%"  
                        Border="0" CellSpacing="0" CellPadding="0" HeaderCaptionCssClass="grid-header" 
                        AltItemCssClass="alternate-row" StyleSetName="Office2007Silver" 
                            FooterCaptionCssClass="paginator"> 
                            
                        <Columns>
                            <ig:BoundDataField DataFieldName="Name" Key="Component" Header-Text="Name" Width="20%" >
                                <Header Text="Name" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                               <ig:BoundDataField DataFieldName="Threshold" Key="Threshold" Header-Text="Threshold" Width="10%" >
                                <Header Text="Threshold" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            
                             <ig:BoundDataField DataFieldName="Autopromote" Key="Autopromote" Header-Text="Autopromote" Width="11%" >
                                <Header Text="Autopromote" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            
                             <ig:BoundDataField DataFieldName="Autodemote" Key="Autodemote" Header-Text="Autodemote" Width="10%" >
                                <Header Text="Autodemote" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            
                            <ig:BoundDataField DataFieldName="Visible" Key="Visible" Header-Text="Visible" Width="10%" >
                                <Header Text="Visible" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            
                            <ig:BoundDataField DataFieldName="Invitation" Key="Invitation" Header-Text="Invitation" Width="10%" >
                                <Header Text="Invitation" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                             
                             <ig:BoundDataField DataFieldName="StartOrder" Key="StartOrder" Header-Text="Start Order" Width="15%" >
                                <Header Text="Start Order" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            
                            
                             <ig:BoundDataField DataFieldName="Active" Key="Active" Header-Text="Active" Width="15%" >
                                <Header Text="Active" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            
                            
                        </Columns>
                        <Behaviors>
                      <ig:Activation Enabled="true" /> 
                       

                        </Behaviors>
                        </ig:WebDataGrid>
    
    </div> 
    </div> 

</asp:Content>

