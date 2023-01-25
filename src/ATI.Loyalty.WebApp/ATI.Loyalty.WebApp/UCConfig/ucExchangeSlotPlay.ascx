<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucExchangeSlotPlay.ascx.cs" Inherits="ATI.Loyalty.WebApp.ucExchangeSlotPlay" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.LayoutControls" tagprefix="ig" %>
<link href="CSS/doorman.css" rel="stylesheet" type="text/css" />

<%--    <asp:UpdatePanel ID="UpdatePanel1" UpdateMode="Conditional" runat="server">
        <Triggers><asp:PostBackTrigger ControlID="wdwOnIcon$tmpl$btnUploadImage" /></Triggers>
    <ContentTemplate>--%>

<asp:Panel ID="pnlObject" runat="server" CssClass="WFull">
<asp:Panel ID="pnlObjectList" runat="server" CssClass="GoLeft W200 ">
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Exchange Definitions</span>
    <asp:ImageButton ID="btnAddObject" runat="server" AlternateText="Add" 
        CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" 
        onclick="btnAddObject_Click" />
</div>
<asp:ListBox ID="lstObject" runat="server" CssClass="W200" AutoPostBack="True" style="height:250px; border-top: none;" 
        onselectedindexchanged="lstObject_SelectedIndexChanged"></asp:ListBox> 
</asp:Panel>
<asp:Panel ID="pnlObjectDetail" runat="server" CssClass="GoLeft W500">
<div class="SubHeader RevColor H26">
    <span class="GoLeft">Exchange Definition</span>
</div>

    <div class="W400 GoLeft P4">
        <asp:Label ID="Label30" Text="Exchange Description" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:TextBox ID="txtName" runat="server" CssClass="WEXFieldMiddle"></asp:TextBox>
        <div class="NewLine H5"></div>
        <asp:Label ID="lblEXFrom" Text="From" runat="server" CssClass="GoLeft TextRight W150" style=""></asp:Label>
        <asp:TextBox ID="txtEXFromDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
        <asp:Label ID="lblEXFromAt" Text="at" runat="server" CssClass="GoLeft TextRight W150" style="width:20px;"></asp:Label>
        <asp:TextBox ID="txtEXFromTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
        <div class="NewLine H5"></div>
        <asp:Label ID="lblEXTo" Text="To" runat="server" CssClass="GoLeft TextRight W150" style=""></asp:Label>
        <asp:TextBox ID="txtEXToDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
        <asp:Label ID="lblEXToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
        <asp:TextBox ID="txtEXToTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
        <div class="NewLine H5"></div>
        <asp:Label ID="Label1" Text="External Code" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:TextBox ID="txtCode" runat="server" CssClass="WEXFieldMiddle"></asp:TextBox>
        <div class="NewLine H5"></div>
        <asp:Label ID="Label2" Text="<%$ DisplayName:Exchange [ChoiceCreditName]%>" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:TextBox ID="txtChoiceCredit" runat="server" CssClass="WEXFieldMiddle"></asp:TextBox>
        <div class="NewLine H5"></div>
        <asp:Label ID="Label3" Text="For Free Slot Play" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:TextBox ID="txtExchange" runat="server" CssClass="WEXFieldMiddle"></asp:TextBox>
        <div class="NewLine H5"></div>
        <asp:Label ID="Label4" Text="Expire" runat="server" CssClass="GoLeft TextRight W150" ></asp:Label>
        <asp:TextBox ID="txtExpire" runat="server" CssClass="W100"></asp:TextBox>
        <asp:DropDownList ID="ddlExpire" runat="server" CssClass="H24 W100"></asp:DropDownList>
    </div>
    <div class="W100 GoLeft">
        <br />
        <strong>"ON" Icon</strong>
        <div style="position:relative; width:80; height:60; padding:0;">
            <asp:ImageButton ID="imgbtnOn" runat="server" style="position:relative; width:100; height:60; bottom:0; right:0;" width="100" Height="60"
                onclick="imgbtnOn_Click"  />
            <asp:ImageButton ID="btnOnClear" runat="server" style="position:absolute; bottom:0; right:0;" 
                ImageUrl="~/Images/buttonDeleteGrid.png" onclick="btnOnClear_Click" />
        </div>
        <br />
        <strong>"Off" Icon</strong>
        <div style="position:relative; width:80; height:60; padding:0;">
            <asp:ImageButton ID="imgbtnOff" runat="server" style="position:relative; width:100; height:60; bottom:0; right:0;" width="100" Height="60" 
                onclick="imgbtnOff_Click"  />
            <asp:ImageButton ID="btnOffClear" runat="server" style="position:absolute; bottom:0; right:0;" 
                ImageUrl="~/Images/buttonDeleteGrid.png" onclick="btnOffClear_Click" />
        </div>
    </div>
<asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine">
<div>
    <div class="NewLine"></div>
    <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft H22" style="padding-left:20px;"></asp:Label>
    <div class="NewLine"></div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel" style="padding-right:10px;" 
        CssClass="GoRight btn small LeftMargin" ImageUrl="~/Images/buttonCancel.png" 
        onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save"  style="padding-right:10px;" 
        CssClass="GoRight btn small LeftMargin" onclick="btnSave_Click" 
         />
    <asp:Button ID="btnDelete" runat="server" Text="Delete"  style="padding-right:10px;" 
        CssClass="GoRight btn small LeftMargin" onclick="btnDelete_Click" 
         />
</div>
</asp:Panel>
</asp:Panel>
</asp:Panel>
<asp:HiddenField ID="hidID" runat="server" />
<asp:HiddenField ID="hidIcon" runat="server" />
<ig:WebDialogWindow ID="wdwOnIcon" runat="server" Height="200px" 
    Width="300px" InitialLocation="Centered" WindowState="Hidden">
    <ContentPane>
        <Template>
            <div class="TextCenter">
                <br /><br />Select an image file and click Save
                <br /><br /><asp:FileUpload ID="FileUpload1" runat="server" />
                <br /><br /><asp:ImageButton ID="btnUploadImage" runat="server" 
                    ImageUrl="~/Images/buttonSave_ON_blue.png" onclick="btnUploadImage_Click" />
            </div>
        </Template>
    </ContentPane>
</ig:WebDialogWindow>

<%--    </ContentTemplate>
    </asp:UpdatePanel>--%>