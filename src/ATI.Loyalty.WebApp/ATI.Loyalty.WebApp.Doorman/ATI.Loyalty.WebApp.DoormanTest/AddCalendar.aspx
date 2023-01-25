<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AddCalendar.aspx.cs" Inherits="DoormanTest.AddCalendar" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div style="width:100px; height:100px; float:left">Hello</div>

<asp:TextBox ID="txtFixedDate" runat="server" style="float:left"></asp:TextBox>

OK Now I am going to add some more stuffs

        <div style="width:100px; height:100px; float:left">Hello</div>
<asp:TextBox ID="TextBox1" runat="server" style="float:left"></asp:TextBox>

<div class="GoLeft H26 W200">
<asp:TextBox ID="TextBox2" runat="server" style="float:left"></asp:TextBox>
</div>
<div class="GoRight W200">
<asp:TextBox ID="TextBox3" runat="server" style="float:left"></asp:TextBox>
</div>


</asp:Content>
