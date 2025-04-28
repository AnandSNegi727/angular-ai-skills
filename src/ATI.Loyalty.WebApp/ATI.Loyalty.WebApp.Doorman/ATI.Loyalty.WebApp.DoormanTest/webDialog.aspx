<%--<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="webDialog.aspx.cs" Inherits="DoormanTest.webDialog" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.LayoutControls" tagprefix="ig" %>
<%@ Register src="ucAVCriteria.ascx" tagname="ucAVCriteria" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />
                <asp:Button ID="Button3" runat="server" Text="Show Dialog" 
                    onclick="Button3_Click" />
                <asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
    <ig:WebDialogWindow ID="wdwAVCriteria" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px">
        <ContentPane>
            <Template>
                <uc1:ucAVCriteria ID="ucAVCriteria1" runat="server" OnCriteriaEvent="ucAC_OnCriteria" />
            </Template>
        </ContentPane>
        <Header CaptionText="Add/Edit Achiever Criteria">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
</asp:Content>--%>
