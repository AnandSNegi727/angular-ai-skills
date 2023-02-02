<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="PurgeException.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManagePurgeException" %>
    <%@ Register src="UCConfig/AuthorizeExt.ascx" tagname="AuthorizeExt" tagprefix="uc1" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/scroll.js"></script>
    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>
    <style type="text/css">
        @media print
        {
            .slimScrollDiv, #DivScroll
            {
                overflow: visible !important;
            }
        
            .pgbreak
            {
                page-break-after: always;
            }
        }
    </style>
    <script type="text/javascript">
        $(function(){
            $('#DivScroll').slimScroll({
                alwaysVisible: true,
                height: '250px',
            });        
        });
  
        $(document).ready(function () {
            $('.ig-dialog .ig_Header').addClass('bg-color');
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="SubHeader RevColor H26">
        <span class="GoLeft"> <%=ATI.Loyalty.WebApp.Global.DisplayName.DisplayNameComps %> Purge Exceptions </span>
    </div>
    <div class="RevColor" style="padding: 5px;">
    </div>
    <div class="NewLine H5">
    </div>
    <asp:UpdatePanel ID="updPnlPurgeException" runat="server">
        <ContentTemplate>
            <ig:WebDataGrid ID="wdgPurgeException" runat="server" Width="100%" Height="380px"
                Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="UniversalPlayerId"
                key="UniversalPlayerId"  AutoGenerateBands="False" AutoGenerateColumns="False">
                <Columns>
                    <ig:BoundDataField DataFieldName="UniversalPlayerId" Key="UniversalPlayerId" Width="100px">
                        <Header Text="Universal ID"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="PlayerName" Key="PlayerName" Width="100px">
                        <Header Text="Player Name"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="DOMProperty" Key="DOMProperty" Width="100px">
                        <Header Text="Dom Property"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="TierName" Key="TierName" Width="100px">
                        <Header Text="Tier"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="HADollarBalance" Key="HADollarBalance" Width="100px" DataFormatString="<%$ DisplayName:[CompFormat] %>">
                        <Header Text="<%$ DisplayName:[CompName]%>"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="PurgedBy" Key="PurgedBy" Width="100px">
                        <Header Text="Login"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="PurgedOn" Key="PurgedOn" Width="100px">
                        <Header Text="Added Date/Time"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="Comment" Key="Comment" Width="100px">
                        <Header Text="Comment"></Header>
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <ig:Activation/>
                    <ig:Filtering EnableInheritance="True">
                                <ColumnFilters>
                                </ColumnFilters>
                            </ig:Filtering>
                    <ig:Selection CellClickAction="Row" RowSelectType="Single">
                    </ig:Selection>
                </Behaviors>
            </ig:WebDataGrid>
        </ContentTemplate>
    </asp:UpdatePanel> <br />
    <asp:Button ID="btnAddPurgeException" runat="server" CssClass="btn small" Text="Add"
        OnClick="btnAdd_OnClick" />
    <asp:Button ID="btnDeletePurgeException" runat="server" CssClass="btn small" Text="Delete"
        OnClick="btnDelete_OnClick" />
    <br />
    <asp:Label ID="lblError1" runat="server" CssClass="error"></asp:Label>
    <div class="NewLine H10">
    </div>
    <div class="NewLine H10">
    </div>
    <asp:HiddenField ID="hidID" runat="server" />
    <div class="ig-dialog">
        <ig:WebDialogWindow ID="wdwPopup" runat="server" Height="300px" Modal="True" Width="400px"
            WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel runat="server" ID="pnlAddPlayer" >
                        <div style="margin-top: 100px;" align="center" >
                        <asp:Label ID="lblError2" runat="server" Text="&nbsp;" Height="14px"></asp:Label>
                        </div>
                         <div style="margin-top:50px;" align="center">
                        <table width="300px">                           
                            <tr id="trAddUniversalPlayerInfo" runat="server">
                                <td style="text-align:right;">
                                    <asp:Label ID="lblheading1" runat="server" Text="Universal Player Id: "></asp:Label>
                                </td>
                                <td style="text-align: center;margin-left:50px;">
                                    <asp:TextBox ID="txtUniversalPlayerId"
                                        runat="server"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                                <td style="text-align: center;margin-left:50px;">
                                    <asp:Button ID="btnSearchUniversalPlayerId" runat="server" Text="Save" CssClass="btn small"
                                        OnClick="btnSearchUniversalPlayerId_OnClick" />
                                    <asp:Button ID="BtnCancel" runat="server" Text="Cancel" CssClass="btn small" OnClick="BtnCancel_OnClick" />
                                </td>
                            </tr>
                        </table>
                         </div>
                    </asp:Panel>
                    <asp:Panel ID="pnlAuthorize" runat="server" Visible="False">
                           <uc1:AuthorizeExt ID="AuthorizeExt1" runat="server" />
                    </asp:Panel>              
                </Template>
            </ContentPane>
            <Header CaptionText="Purge Exception">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
    <script language="javascript">
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.ig-dialog .ig_Header').addClass('bg-color');
                }
            });
        };
    </script>
</asp:Content>
