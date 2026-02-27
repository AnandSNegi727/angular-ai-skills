<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucDuplicateAccount_Popup.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucDuplicateAccount_Popup" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%--<link href="CSS/layout.css" rel="stylesheet" type="text/css" />--%>
<script src="JS/jquery.min.js" type="text/javascript"></script>
<script type="text/javascript" data-tag='EnrollmentScript'>
    var isSubmitted = false;
    function preventMultipleClicks() {
        if (!isSubmitted) {
            isSubmitted = true;
            return true;
        }
        else {
            return false;
        }
    }
</script>
<style type="text/css">
    
    .dapcolor {
        color: #BA0202;
    }        

    @keyframes blink {
        to {
            visibility: hidden;
        }
    }

    .txtblink {
        animation: blink 1s steps(2, start) infinite;
    }     

    .header {
        text-transform:capitalize !important;
    }
</style>

<div>
    <div style="vertical-align: top;height:385px;" align="center" class="popup-content-page mt-1" >
        <asp:Panel ID="pnlDuplicateAccount" runat="server">
            <%--<div style="width:550px;overflow:auto;">--%>
            <ig:WebDataGrid ID="wdgDuplicateAccount" runat="server" Height="320" Width="100%"  EnableDataViewState="true" EnableViewState="true"
                border="1" CellSpacing="0" cellpadding="0" StyleSetName="Default" ItemCssClass="item-row" DataKeyFields="PlayerID,UniversalPlayerID"
                AltItemCssClass="alternate-row" AutoGenerateColumns="false" OnInitializeRow="wdgDuplicateAccount_InitializeRow" OnPageIndexChanged="wdgDuplicateAccount_PageIndexChanged">                 
                <Columns>
                    <ig:TemplateDataField Key="UniversalPlayerID" Width="90">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkUniversalId" runat="server" Text='<%#Eval("UniversalPlayerID")%>'
                                CausesValidation="False" ToolTip='<%#Eval("UniversalPlayerID")%>' CommandArgument='<%#Eval("PlayerID")%>'
                                OnCommand="lnkUniversalId_Command" OnClientClick="return true;"></asp:LinkButton>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, Account %>" CssClass="grid-header header"  ></Header>
                    </ig:TemplateDataField>
                    <ig:TemplateDataField Key="PlayerName" Width="100">
                        <ItemTemplate>
                            <asp:Label ID="lblPlayerName" runat="server" Text='<%#Eval("PlayerName")%>' ToolTip='<%#Eval("PlayerName")%>'></asp:Label>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, Name %>" CssClass="grid-header header"></Header>
                    </ig:TemplateDataField>
                    <ig:BoundDataField DataFieldName="BirthDate" Key="BirthDate" Header-Text="BirthDate"
                        Width="80">
                        <Header Text="<%$Resources:Global, DOB %>" CssClass="grid-header header"></Header>
                    </ig:BoundDataField>  
                    <ig:TemplateDataField Key="AccountStatus" Width="80">
                        <ItemTemplate>
                            <asp:Label ID="lblAccountStatus" runat="server" Text='<%#Eval("AccountStatus")%>' ToolTip='<%#Eval("AccountStatus")%>'></asp:Label>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, AccountStatus %>" CssClass="grid-header header"></Header>
                    </ig:TemplateDataField>  
                    <ig:BoundDataField DataFieldName="Gender" Key="Gender" Header-Text="Gender" Width="60">
                        <Header Text="<%$Resources:Global, Gender %>" CssClass="grid-header header"></Header>
                    </ig:BoundDataField>
                    <ig:TemplateDataField Key="City" Width="80">
                        <ItemTemplate>
                            <asp:Label ID="lblCity" runat="server" Text='<%#Eval("City")%>' ToolTip='<%#Eval("City")%>'></asp:Label>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, City %>" CssClass="grid-header header"></Header>
                    </ig:TemplateDataField>
                    <ig:TemplateDataField Key="StateCode" Width="50">
                        <ItemTemplate>
                            <asp:Label ID="lblStateCode" runat="server" Text='<%#Eval("StateCode")%>' ToolTip='<%#Eval("StateCode")%>'></asp:Label>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, State %>" CssClass="grid-header header"></Header>
                    </ig:TemplateDataField>
                    <ig:TemplateDataField Key="TierName" Width="60">
                        <ItemTemplate>
                            <asp:Label ID="lblTierName" runat="server" Text='<%#Eval("TierName")%>' ToolTip='<%#Eval("TierName")%>'></asp:Label>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, TierName %>" CssClass="grid-header header"></Header>
                    </ig:TemplateDataField>
                    <ig:TemplateDataField Key="IDNumber" Width="120">
                        <ItemTemplate>
                            <asp:Label ID="lblIDNumber" runat="server" Text='<%#Eval("IDNumber")%>' ToolTip='<%#Eval("IDNumber")%>'></asp:Label>
                        </ItemTemplate>
                        <Header Text="<%$Resources:Global, PlayerIdentity %>" CssClass="grid-header header"></Header>
                    </ig:TemplateDataField>
                    <ig:BoundDataField DataFieldName="HasDapPlan" Key="HasDapPlan" Hidden="true" HtmlEncode="false">                                          
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Match" Key="Match" Header-Text="Match" Width="80" Hidden="true">
                        <Header Text="<%$Resources:Global, MatchPercent %>" CssClass="grid-header header"></Header>
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <ig:Activation Enabled="true" />
                    <ig:Selection CellClickAction="Row" CellSelectType="Single" ColumnSelectType="Single" RowSelectType="Single" Enabled="true" ></ig:Selection>
                    <ig:Paging PageSize="10" PagerCssClass="paginator" QuickPages="2">
                    </ig:Paging>
                </Behaviors>
            </ig:WebDataGrid>
                <%--</div>--%>
            <br />
            <div class="popup-button" id="btnPopUp" >
                <asp:Button ID="btnIgnore" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:Global, Ignore %>" runat="server" OnClientClick="return preventMultipleClicks();" OnClick="btnIgnore_Click" />
                <asp:Button ID="btnOpen" CssClass="btn btn-sm btn-info" Text="<%$Resources:Global, CancelAndOpen %>" runat="server" OnClick="btnOpen_Click"  />
            </div>
        </asp:Panel>
    </div>
</div>
