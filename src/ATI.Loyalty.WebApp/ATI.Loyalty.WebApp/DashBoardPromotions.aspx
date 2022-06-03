<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardPromotions.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardPromotions" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<%@ Register assembly="Infragistics35.Web.v11.2" namespace="Infragistics.Web.UI.GridControls" tagprefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
    <script type="text/javascript" src="js/utility.js"></script>
    <script type="text/javascript" src="js/utility.js"></script>
    <script src="js/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function StopParent() {
            parent.IdStopTimer.click();
        }
        function NewAuthentication(overridetypeid, showpassword, showreason, showcomment, requirepassword, requirereason, requirecomment) {
            alert(1);
            parent.NewAuthentication(overridetypeid, showpassword, showreason, showcomment, requirepassword, requirereason, requirecomment);
            alert(2);
        }

        function wdgAchieverPromoEventPrize_RowSelectionChanged(webDataGrid, evntArgs) {
            __doPostBack('<%= pnlAchieverPromoEventPrize.ClientID %>', '');
        }
        function doTimerAdjustentries() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;
            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("AdjustentriesClick()", 100);

        }

        function PumaMessage(msg, title) {
            var message = $("#hdnmessage").val();
            if (message != "") 
            {
                msg = message;
            }
            var id = parent.document.getElementById("dialog2");
            //Get the screen height and width
            var maskHeight = $(parent.document).height();
            var maskWidth = $(parent.window).width();

            //Set heigth and width to mask to fill up the whole screen
            parent.$('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect
            parent.$('#mask').fadeIn(500);
            parent.$('#mask').fadeTo("slow", 0.5);


            //Get the window height and width
            var winH = $(parent.window).height();
            var winW = $(parent.window).width();

            //Set the popup window to center
            $(id).css('top', winH / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);

            var dvtitle = parent.document.getElementById("popupheader2");

            var dvmsg = parent.document.getElementById("dvpopupmsg1");

            var hdmsg = parent.document.getElementById("ctl00_msg1");

            var hdtitle = parent.document.getElementById("ctl00_title1");

            hdmsg.value = msg;

            hdtitle.value = title;

            var dvtitle = parent.document.getElementById("popupheader2");

            var dvmsg = parent.document.getElementById("dvpopupmsg1");

            dvmsg.innerHTML = msg;
            dvmsg.setAttribute("align", "left");
            dvtitle.innerHTML = title;

            parent.$('.window #close').click(function () {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

            parent.$('.window #button').click(function () {
                parent.$('#mask').hide();
                parent.$('.window').hide();
            });

        }

        function DisableConfirm() {
            $("#wdgConfiramationPopup_tmpl_btnConfirm").prop("disabled", "disabled");
            document.getElementById('<%= btnConfirm.ClientID %>').style.cursor = "default";
            document.getElementById('<%= btnConfirmClick.ClientID %>').click();
        }

        $(document).ready(function () {
            $(".numeric").limitkeypress();
            $('.ig-dialog .ig_Header').addClass('bg-color');
            document.getElementById('<%= btnConfirmClick.ClientID %>').style.display = "none";

            $("#btnAdjustAwarded").click(function () {
                $("#lblMessage").html("");
                if ($("#txtAdjustAwarded").val() != "") {
                    return true;
                }
                else {
                    $("#lblMessage").html("Adjust awarded entries cannot be blank.");
                    return false;
                }
            });

            $("#btnAdjustActivated").click(function () {
                $("#lblMessage").html("");
                if ($("#txtAdjustActivated").val() != "") {
                    return true;
                }
                else {
                    $("#lblMessage").html("Adjust activated entries cannot be blank.");
                    return false;
                }
            });

        });

        function DisablebtnRedeemTotal() {
            document.getElementById('<%= btnRedeemTotal.ClientID%>').style.display = 'none';
        }

        function DisablebtnSplitRedeem() {
            document.getElementById('<%= btnSplitRedeem.ClientID%>').style.display = 'none';
        }

         function EbablebtnSplitRedeem() {
            document.getElementById('<%= btnSplitRedeem.ClientID%>').style.display = 'block';
        }
    </script>
    <%--<link rel="stylesheet" href="CSS/reset.css" type="text/css" />--%>
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <style type="text/css">
         .disableTextBox
        {
            background-color: #ccc !important;
        }
        .nextEvent{ font-weight: bold;}
        
        .openpopup.ig-dialog .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }

        .CommandButton {
            height: 30px;
        }


        .ig-dialog.openpopup .igdw_BodyContent, .ig-dialog .igdw_Control {
            height: 420px !important;
        }
        .window1 {
            height: 240px !important;
        }
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight ,.igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }
        .igdw_BodyContent {
            border: solid 1px #999999;
        }
        .ig-dialog .grid ul li span.errortxt {
            color: red !important;
        }
        .displaynone {
            display:none;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField runat="server" ID="hdnDefaultTab" Value="0" />
    <asp:HiddenField ID="hdnmessage" runat="server" ClientIDMode="Static" />
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div id="dvProgress" style="position: absolute; top: 50%; left: 40%; width: 127px;
        height: auto; z-index: 500; display: none;">
        <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </center>
    </div>
    <div class="tabs-content" style="height: 491px; padding: 0;">
        <div style="height: 25px; background-color: #424343; color: White; padding-top: 15px;
            font-weight: bold">
            <asp:Label ID="lblPlayerName" Width="300" runat="server" Text="ABC" Style="margin-left: 5px;"></asp:Label>
            <asp:Label ID="lblUniversalPlayerID" Width="300" runat="server" Text="111"></asp:Label>
        </div>
        <asp:Panel ID="pnlPlayerPromotions" Width="98%" Height="491" runat="server" Style="padding: 5px;">
            <div class="GoLeft">
                <strong>View Active Promotions Assigned to Player</strong></div>
            <asp:Panel ID="pnlAddButton" runat="server" CssClass="GoRight">
                <strong>Add Active Promotions</strong>
                <asp:ImageButton ID="btnAdd" runat="server" ImageUrl="~/Images/addNewIcon.png" OnClick="btnAdd_Click" />
            </asp:Panel>
            <div style="clear: both;">
            </div>
            <ig:WebDataGrid ID="wdgPlayerPromotions" runat="server" Width="100%" Height="360px"
                Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PromotionID,PromoTypeID, PrintOrVirtual"
                key="PromotionID" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                <Columns>
                    <ig:BoundDataField DataFieldName="PromoName" Key="PromoName" Width="20%">
                        <Header Text="Promotions"></Header>
                    </ig:BoundDataField>
                    <%--                    <ig:BoundDataField DataFieldName="PromoTypeID" Key="PromoTypeID" Width="14%">
                        <Header Text="Promo Type"></Header>
                    </ig:BoundDataField>--%>
                    <ig:TemplateDataField Key="PromoTypeID" Width="14%">
                        <Header Text="Promo Type"></Header>
                        <ItemTemplate>
                            <asp:Label runat="server" Text='<%# (int)DataBinder.Eval(Container, "DataItem.PromoTypeID")==1?"PickX":"Achiever" %>'></asp:Label>
                        </ItemTemplate>
                    </ig:TemplateDataField>
                    <ig:BoundDataField DataFieldName="FromDate" Key="FromDate" Width="23%">
                        <Header Text="From"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="ToDate" Key="ToDate" DataFormatString="{0:MM/dd/yyyy}"
                        Width="20%">
                        <Header Text="To"></Header>
                    </ig:BoundDataField>
                </Columns>
                <Behaviors>
                    <ig:Activation Enabled="true" />
                    <ig:Filtering EnableInheritance="True">
                    </ig:Filtering>
                    <ig:Selection CellClickAction="Row" RowSelectType="Single">
                    </ig:Selection>
                </Behaviors>
            </ig:WebDataGrid>
            <div style="clear: both; height: 10px;">
            </div>
            <asp:Button ID="btnViewPlayerPromotions" CssClass="btn small GoRight" runat="server"
                OnClick="btnViewPlayerPromotions_Click" Text="Browse Player Promotions" Width="150px" />
        </asp:Panel>
        <asp:Panel ID="pnlAchieverPromo" Width="700" Height="441" runat="server" Style="padding: 5px;">
            <div class="GoLeft">
                <asp:LinkButton ID="btnAcvBacktoPromotion" runat="server" OnClick="btnAcvBacktoPromotion_Click">Promotion Name</asp:LinkButton>
                <asp:PlaceHolder ID="pnlLinkEvent" runat="server">&nbsp;&gt;&nbsp;
                    <asp:LinkButton ID="btnAcvBacktoPromoEvent" runat="server" OnClick="btnAcvBacktoPromoEvent_Click">Event Name</asp:LinkButton>
                </asp:PlaceHolder>
                <asp:PlaceHolder ID="pnlLinkEventPrize" runat="server">&nbsp;&gt;&nbsp;
                    <asp:LinkButton ID="btnAcvBacktoPromoEventPrize" runat="server" OnClick="btnAcvBacktoPromoEventPrize_Click">Event Prize Name</asp:LinkButton>
                </asp:PlaceHolder>
            </div>
            <asp:Panel ID="pnlAchieverPromoEvent" runat="server">
                <ig:WebDataGrid ID="wdgAchieverPromoEvent" runat="server" Width="100%" Height="360px"
                    Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PromoEventID"
                    key="PromoEventID" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                    <Columns>
                        <ig:BoundDataField DataFieldName="EventName" Key="EventName" Width="20%">
                            <Header Text="Event"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="EventType" Key="EventType" Width="14%">
                            <Header Text="Event Type"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="FromDate" Key="FromDate" Width="23%">
                            <Header Text="From"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="ToDate" Key="ToDate" DataFormatString="{0:MM/dd/yyyy}"
                            Width="20%">
                            <Header Text="To"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Selection CellClickAction="Row" RowSelectType="Single">
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
                <div style="clear: both; height: 10px;">
                </div>
                <asp:Button ID="btnViewAcvPromoEvent" CssClass="btn small GoRight" runat="server"
                    OnClick="btnViewAcvPromoEvent_Click" Text="Browse Player Event" Width="150px" />
            </asp:Panel>
            <asp:Panel ID="pnlAchieverPromoEventPrize" runat="server">
                <ig:WebDataGrid ID="wdgAchieverPromoEventPrize" runat="server" Width="100%" Height="360px"
                        Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PromoEventPrizeID,QualifiedPrizeID" OnRowSelectionChanged="wdgAchieverPromoEventPrize_RowSelectionChanged"
                        key="PromoEventPrizeID,QualifiedPrizeID" EnableAjax="false" AutoGenerateBands="False" AutoGenerateColumns="False"
                    EnableDataViewState="True">
                    <Columns>
                        <ig:BoundDataField DataFieldName="PrizeName" Key="PrizeName" Width="20%">
                            <Header Text="Prize"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="PrizeTypeName" Key="PrizeTypeName" Width="14%">
                            <Header Text="Prize Type"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="Qualified" Key="Qualified" Width="23%">
                            <Header Text="Player Qualified to Redeem?"></Header>
                        </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="Redeemed" Key="Redeemed" Width="23%">
                                <Header Text="Redeemed"></Header>
                            </ig:BoundDataField>
                             <ig:BoundDataField DataFieldName="QualifiedPrizeID" Key="QualifiedPrizeID" CssClass="displaynone" Width="0%">
                                <Header Text="QualifiedPrizeID"></Header>
                            </ig:BoundDataField>
                             <ig:BoundDataField DataFieldName="Status" Key="Status" CssClass="displaynone" Width="0%">
                                <Header Text="Status"></Header>
                            </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                            <ig:Selection CellClickAction="Row" RowSelectType="Single" Enabled="True">
                                <SelectionClientEvents RowSelectionChanged="wdgAchieverPromoEventPrize_RowSelectionChanged" />
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
                <div style="clear: both; height: 10px;">
                </div>
                    <div align="left">
                        <asp:Label ID="lblprizeError" runat="server" CssClass="error"></asp:Label>
                    </div>
                <asp:Button ID="btnViewAcvPromoEventPrize" CssClass="btn small GoRight" runat="server"
                    OnClick="btnViewAcvPromoEventPrize_Click" Width="180px" Text="Browse Player Event Prize" />
                    <asp:Button ID="btnRedeem" CssClass="btn small GoRight" runat="server" Enabled="false"
                        OnClick="btnRedeem_Click" Width="140px" Text="Redeem" />
            </asp:Panel>
            <asp:Panel ID="pnlPrizeCriteria" runat="server">
                <ig:WebDataGrid ID="wdgPrizeCriteria" runat="server" Width="100%" Height="360px"
                    Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PrizeCriteriaXrefID"
                    key="PrizeCriteriaXrefID" AutoGenerateBands="False" AutoGenerateColumns="False"
                    EnableDataViewState="True">
                    <Columns>
                        <ig:BoundDataField DataFieldName="CriteriaName" Key="CriteriaName" Width="20%">
                            <Header Text="Promotion Event Prize Criteria"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CriteriaValue" Key="CriteriaValue" Width="14%">
                            <Header Text="Required"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="Qualified" Key="Qualified" Width="23%">
                            <Header Text="Qualified?"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="Earned" Key="Earned" Width="23%">
                            <Header Text="Earned"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="Remaining" Key="Remaining" Width="23%">
                            <Header Text="Remaining"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Selection CellClickAction="Row" RowSelectType="Single">
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
                <div style="clear: both; height: 10px;">
                </div>
                <asp:Button ID="btnQualifyPlayer" CssClass="btn small GoRight" runat="server" OnClick="btnQualifyPlayer_Click"
                    Width="150px" Text="Qualify Player for Award" />
            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlPickXPromo" Width="98%" Height="441" runat="server" Style="padding: 5px;">
            <div class="GoLeft" style="padding-bottom: 5px;">
                <asp:LinkButton ID="btnPrBacktoPromotion" runat="server" OnClick="btnPrBacktoPromotion_Click"
                    CssClass="BreadCrumb">Promotion Name</asp:LinkButton>
                <asp:PlaceHolder ID="pnlPrLinkEvent" runat="server">&nbsp;&gt;&nbsp;
                    <asp:LinkButton ID="btnPrBacktoPromoEvent" runat="server" OnClick="btnPrBacktoPromoEvent_Click"
                        CssClass="BreadCrumb">Event Name</asp:LinkButton>
                </asp:PlaceHolder>
            </div>
            <div style="clear: both;">
            </div>
            <asp:Panel ID="pnlPickXPromoEvent" runat="server">
                <ig:WebDataGrid ID="wdgPickXPromoEvent" runat="server" Width="100%" Height="360px"
                    Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PEID, IsNextEvent"
                    key="PEID" AutoGenerateBands="False" EnableAjax="False" OnInitializeRow="wdgPickXPromoEvent_InitializeRow" AutoGenerateColumns="False" EnableDataViewState="True">
                    <Columns>
                        <ig:BoundDataField DataFieldName="EventName" Key="EventName" Width="20%">
                            <Header Text="Event"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="EventType" Key="EventType" Width="14%">
                            <Header Text="Event Type"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="FromDate" Key="FromDate" Width="23%">
                            <Header Text="From"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="ToDate" Key="ToDate" DataFormatString="{0:MM/dd/yyyy}"
                            Width="20%">
                            <Header Text="To"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Selection CellClickAction="Row" RowSelectType="Single">
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
                <div style="clear: both; height: 10px;">
                </div>
                <asp:Button ID="btnViewPrPromoEvent" CssClass="btn small GoRight" runat="server"
                    OnClick="btnViewPrPromoEvent_Click" Text="Browse Player Event" Width="150px" />
            </asp:Panel>
            <asp:Panel ID="pnlPickXEntries" runat="server">
                <table border="0" cellpadding="5" cellspacing="5" width="700px" style="margin: 5px;">
                    <tr height="50">
                        <td colspan="2">
                            <asp:Label ID="lblPromotionsDetail" Text="ENTRIES DETAIL" Font-Bold="true" runat="server"></asp:Label>
                        </td>
                        <td colspan="2">
                            <asp:Label ID="Label1" Text="ADJUST ENTRIES" Font-Bold="true" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="120">
                            <asp:Label ID="lblPromotionsName" Text="Entries Earned" runat="server"></asp:Label>
                        </td>
                        <td width="170">
                            <input type="text" value="<% =Promotions[0] %>" readonly="readonly" size="8" disabled="disabled" class="disableTextBox"/>
                        </td>
                        <td width="150">
                            <asp:Label ID="lblExpiration" Text="Adjust Awarded Entries" runat="server"></asp:Label>
                        </td>
                        <td width="250">
                            <asp:TextBox ID="txtAdjustAwarded" runat="server" Text="0" size="6" CssClass="numeric" />
                            <asp:Button ID="btnAdjustAwarded" CssClass="btn small" runat="server" Width="150"
                                OnClick="btnConfirm_OnClick" Text="Adjust Awarded Entries" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGamingDate" Text="Entries Awarded" runat="server"></asp:Label>
                        </td>
                        <td>
                            <input type="text" value="<% =Promotions[1] %>" readonly="readonly" size="8" disabled="disabled" class="disableTextBox" />
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" Text="Adjust Activated Entries" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAdjustActivated" runat="server" Text="0" size="6" CssClass="numeric" />
                            <asp:Button ID="btnAdjustActivated" CssClass="btn small" runat="server" Width="150"
                                OnClick="btnConfirm_OnClick" Text="Adjust Activated Entries" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblTransactionDate" Text="Total Entries" runat="server"></asp:Label>
                        </td>
                        <td>
                            <input type="text" value="<% =Promotions[2] %>" readonly="readonly" size="8" disabled="disabled" class="disableTextBox" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblQuantity" Text="Entries Activated" runat="server"></asp:Label>
                        </td>
                        <td>
                            <input type="text" value="<% =Promotions[3] %>" readonly="readonly" size="8" disabled="disabled" class="disableTextBox" />
                            <asp:HiddenField ID="hdnAcivatedEntries" Value="" runat="server"/>
                        </td>
                    </tr>
                    <tr height="50">
                        <td colspan="4">
                            <asp:Label ID="Label3" Text="ACTIVATED ENTRIES" Font-Bold="true" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAmount" Text="Entries Remaining" runat="server"></asp:Label>
                        </td>
                        <td colspan="3">
                            <input type="text" value="<% =Promotions[4] %>" readonly="readonly" size="8" disabled="disabled" class="disableTextBox" />
                            <asp:HiddenField ID="hdnRemainingEnries" Value="" runat="server"/>
                            <asp:Button ID="btnActivateRemaining" CssClass="btn small" runat="server" Width="150"
                                OnClick="btnConfirm_OnClick" Text="Activate Remaining Entries" />
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblMessage" CssClass="error" runat="server" Text=""></asp:Label>
            </asp:Panel>
        </asp:Panel>
        <asp:Panel ID="pnlPromotions" runat="server" Width="700" Height="650" runat="server"
            Style="padding: 5px;">
            <asp:Panel ID="pnlListedBasedPromotions" runat="server">
                <div>
                    <strong>View List-Based Active Promotions Not Assigned to Player</strong></div>
                <ig:WebDataGrid ID="wdgListBasedPromotions" runat="server" Width="100%" Height="360px"
                    Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PromoMasterID,PromotionTypeID"
                    key="PromotionID" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                    <Columns>
                        <ig:BoundDataField DataFieldName="PromotionName" Key="PromotionName" Width="20%">
                            <Header Text="Promotions"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="PromotionTypeName" Key="PromotionTypeName" Width="14%">
                            <Header Text="Promo Type"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="FromDate" Key="FromDate" Width="23%">
                            <Header Text="From"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="ToDate" Key="ToDate" DataFormatString="{0:MM/dd/yyyy}"
                            Width="20%">
                            <Header Text="To"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Selection CellClickAction="Row" RowSelectType="Single">
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
                <div style="clear: both; height: 10px;">
                </div>
                <asp:Button ID="btnCancel" CssClass="btn small GoRight" runat="server" Width="220px"
                    OnClick="btnCancel_Click" Text="Cancel and Return to Player Promotions" />
                <asp:Button ID="btnViewListPromoEvents" CssClass="btn small GoRight" runat="server"
                    Style="margin-right: 20px;" OnClick="btnViewListPromoEvents_Click" Text="Browse Player Promotion"
                    Width="150px" />
                <asp:Button ID="btnAddPlayerToPromotion" CssClass="btn small GoRight" runat="server"
                    Style="margin-right: 20px;" OnClick="btnAddPlayerToPromotion_Click" Text="Add Player to Active Promotion"
                    Width="165px" />
            </asp:Panel>
            <asp:Panel ID="pnlListedBasedPromoEvents" runat="server" Width="700" Height="650"
                runat="server" Style="padding: 5px;">
                <div class="GoLeft">
                    <asp:LinkButton ID="btnListBacktoPromotion" runat="server" OnClick="btnListBacktoPromotion_Click">Promotion Name</asp:LinkButton>
                </div>
                <div style="clear: both;">
                </div>
                <ig:WebDataGrid ID="wdgListBasedPromoEvents" runat="server" Width="100%" Height="360px"
                    Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="PromoEventID"
                    key="PromoEventID" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True">
                    <Columns>
                        <ig:BoundDataField DataFieldName="PromoEventName" Key="PromoEventName" Width="20%">
                            <Header Text="Event"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="FromDate" Key="FromDate" Width="23%">
                            <Header Text="From"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="ToDate" Key="ToDate" DataFormatString="{0:MM/dd/yyyy}"
                            Width="20%">
                            <Header Text="To"></Header>
                        </ig:BoundDataField>
                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:Filtering EnableInheritance="True">
                        </ig:Filtering>
                        <ig:Selection CellClickAction="Row" RowSelectType="Single">
                        </ig:Selection>
                    </Behaviors>
                </ig:WebDataGrid>
                <div style="clear: both; height: 10px;">
                </div>
                <asp:Button ID="btnAddPlayerToPromoEvent" CssClass="btn  GoRight" runat="server"
                    OnClick="btnAddPlayerToPromoEvent_Click" Text="Add Player to Event" Width="150px" />
            </asp:Panel>
        </asp:Panel>
         <ig:WebDialogWindow ID="wdgConfiramationPopup" runat="server" Height="245px" Modal="True" Moveable="False"
                Width="425px" WindowState="Hidden" InitialLocation="Centered" CssClass="">
                <ContentPane>
                    <Template>
                        <div style="clear: both; height: 70px;">
                        </div>
                        <div style="clear: both; text-align: center; height: 65px;">
                            <asp:Label runat="server" ID="lblconfirmText" Font-Bold="True" Text="Are you sure you want to make changes?"></asp:Label>
                        </div>
                        <div style="float: right">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button CssClass="GoRight btn small" ID="btnConfirm" Text="OK" runat="server" OnClientClick="DisableConfirm(); return false;" />
                                        <asp:Button CssClass="GoRight btn small" ID="btnNo" Text="Cancel" runat="server"
                                            OnClick="btnNo_OnClick" />
                                        <asp:Button CssClass="GoRight btn small" ID="btnConfirmClick" Text="OK" runat="server" 
                                            OnClick="btnAdjust_OnClick" />
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="Confirmation" CssClass="popup-header bg-color backgr">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
    </div>
    <div class="clear">
        &nbsp;</div>
    <div class="ig-dialog openpopup">
        <ig:WebDialogWindow ID="wdwAddPromotions" Class="openpopheight" runat="server" Height="400px" Modal="True"
            Width="500px" WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlPopupPlayerInfo" runat="server" Width="400" Height="300" Style="margin-top: 30px;
                        margin-left: 50px;">
                        <table>
                            <tr>
                                <td>
                                    Player ID
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPlayerID" runat="server" Width="230px" ReadOnly="true"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Prize Code
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPrizeCode" runat="server" Width="230px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Hurdle Type
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlHurdleType" runat="server">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Hurdle Value
                                </td>
                                <td>
                                    <asp:TextBox ID="txtHurdleValue" runat="server" Width="230px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Barcode Value
                                </td>
                                <td>
                                    <asp:TextBox ID="txtBarcodeValue" runat="server" Width="230px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Add Player to
                                </td>
                                <td>
                                    <asp:RadioButtonList ID="rbWhiteList" runat="server">
                                        <asp:ListItem Text="Included List" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Excluded List" Value="1"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </td>
                            </tr>
                        </table>
                        <asp:Button ID="btnAddPlayerCancel" CssClass="btn small GoRight" runat="server" Width="50"
                            OnClick="btnAddPlayerCancel_Click" Text="Cancel" />
                        <asp:Button ID="btnAddPlayerOK" CssClass="btn small GoRight" runat="server" Width="50"
                            Style="margin-right: 20px;" OnClick="btnAddPlayerOK_Click" Text="OK" />
                    </asp:Panel>
                    <asp:Panel ID="pnlPopupValidation" runat="server" CssClass="grid" Width="400" >
                        <div align="center">
                            <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label></div>
                        <ul style="width: 250px; height: 250px; margin: 0 auto;">
                            <asp:Panel runat="server" ID="ValidatePasswordPanel">
                                <li><strong>Password:</strong>
                                    <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red" CssClass="errortxt">*Required</asp:Label></li>
                                <li>
                                    <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="230px" TextMode="Password"></asp:TextBox><br />
                                </li>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="ValidateReasonPanel">
                                <li><strong>Reason:</strong>
                                    <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red" CssClass="errortxt">*Required</asp:Label></li>
                                <li>
                                    <asp:DropDownList ID="ddlReason" runat="server" Width="230px" Height="24" DataTextField="Reason"
                                        DataValueField="ID">
                                    </asp:DropDownList>
                                    <br />
                                </li>
                            </asp:Panel>
                            <asp:Panel runat="server" ID="ValidateCommentPanel">
                                <li><strong>Comment:</strong>
                                    <asp:Label ID="CommentRequired" runat="server" ForeColor="Red" CssClass="errortxt">*Required</asp:Label></li>
                                <li>
                                    <asp:TextBox ID="TxtAuthComment" runat="server" Width="230px" TextMode="MultiLine"
                                        Height="100px"></asp:TextBox>
                                </li>
                            </asp:Panel>
                            <li style="width: 80%">
                                <br />
                                <asp:Button ID="btnPopupCancel" CssClass="btn small GoRight" runat="server" Width="50"
                                    OnClick="btnPopupCancel_Click" Text="Cancel" />
                                <asp:Button ID="btnPopupOK" CssClass="btn small GoRight" runat="server" Width="50"
                                    Style="margin-right: 20px;" OnClick="btnPopupOK_Click" Text="OK" />
                        </ul>
                    </asp:Panel>
                    <asp:Panel ID="pnlPopupMessage" runat="server" CssClass="grid" Width="400" Style="margin-top: 40px;
                        margin-left: 50px;">
                        <div align="center">
                            <br />
                            <br />
                            <br />
                            <asp:Label ID="lblPopupMessage" runat="server"></asp:Label>
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <br />
                            <asp:Button ID="btnPopupClose" CssClass="btn small" runat="server" Width="50" Style="margin-right: 20px;"
                                OnClick="btnPopupCancel_Click" Text="OK" />
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="Validation">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
        <div class="ig-dialog openpopup" style="overflow: auto">
            <ig:WebDialogWindow ID="wdwRedeemPromotion" runat="server" Modal="True"
                Width="350px" WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight">
                <ContentPane>
                    <Template>
                        <table border="0" cellpadding="3" cellspacing="3" width="300" style="margin: 9px; height: 260px; width: 300px; margin: 0 auto;">
                            <tr align="center">
                                <td colspan="3">
                                    <asp:Label ID="Label2" Text="Redeem Promotions for:" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr align="center">
                                <td>Total</td>
                                <td>OR</td>
                                <td>Split</td>
                            </tr>
                            <tr>
                                <td style="padding: 68px;">
                                    <asp:Label ID="lblTotal" runat="server" Font-Size="Large"></asp:Label></td>
                                <td align="center" style="padding: 0px;">
                                    <span style="display: inline-block; height: 100%; width: 1px; background-color: #333;"></span>

                                </td>
                                <td>Enter the whole dollar amount, separated by commas, to split the total. The total may be split up to
                                    <asp:TextBox ID="txtsplitTimes" Width="40px" runat="server" Enabled="false"></asp:TextBox>
                                    &nbsp;&nbsp;times<br>
                                    <asp:TextBox ID="txtSplitValues" runat="server" onkeydown="return allowOnlyNumber(event);"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnRedeemTotal" CssClass="btn small GoLeft" runat="server" Width="150"
                                        OnClick="btnRedeemTotal_Click" OnClientClick = "DisablebtnRedeemTotal();" Text="Redeem Total" /></td>
                                <td></td>
                                <td>
                                    <asp:Button ID="btnSplitRedeem" CssClass="btn small GoLeft" runat="server" Width="150" 
                                        OnClick="btnSplitRedeem_Click" OnClientClick = "DisablebtnSplitRedeem();" Text="Split & Redeem" /></td>
                            </tr>

                        </table>
                        <div align="left">
                            <asp:Label ID="lblredeemError" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="">
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
            </ig:WebDialogWindow>
        </div>
    <ig:WebDialogWindow ID="wdgOverride" runat="server" Height="450px" Modal="True" Width="520px"
            WindowState="Hidden" InitialLocation="Centered">
        <ContentPane>
            <Template>
                <div style="clear: both;">
                    <uc1:ucOverride ID="ucOverride1" runat="server" OnOnOK="ucOverride1_OnOK" OnOnCancel="ucOverride1_OnCancel" />
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Validation">
            <CloseBox Visible="False"></CloseBox>
        </Header>
        <AutoPostBackFlags WindowStateChange="On" />
        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
    </ig:WebDialogWindow>
        <asp:HiddenField ID="hidPrintOrVirtual" runat="server" />
        <asp:HiddenField ID="hidPromotionID" runat="server" />
    <asp:HiddenField ID="hidPromoTypeID" runat="server" />
    <asp:HiddenField ID="hidListPromotionID" runat="server" />
    <asp:HiddenField ID="hidListPromoTypeID" runat="server" />
    <asp:HiddenField ID="hidListPromoEventID" runat="server" />
    <asp:HiddenField ID="hidAcvPromoEventID" runat="server" />
    <asp:HiddenField ID="hidAcvPromoEventPrizeID" runat="server" />
    <asp:HiddenField ID="hidPrPromoEventID" runat="server" />
    <asp:HiddenField ID="hidListPromoName" runat="server" />
    <asp:HiddenField ID="hidPlayerName" runat="server" />
    <asp:HiddenField ID="hidBtnValues" runat="server" />
    <asp:HiddenField ID="hdnQualifiedPrizeID" runat="server" />
        <asp:HiddenField ID="hdnStatus" runat="server" />
    </form>
</body>
</html>
<script language="javascript">
    var prm = Sys.WebForms.PageRequestManager.getInstance();
    if (prm != null) {
        prm.add_endRequest(function (sender, e) {
            if (sender._postBackSettings.panelsToUpdate != null) {
                $('.ig-dialog .ig_Header').addClass('bg-color');
            }
        });
    };
    function allowOnlyNumber(evt) {
        evt = (evt) ? evt : window.event;
        var charCode = (evt.which) ? evt.which : evt.keyCode;
        if (charCode == 188)
            return true;
        if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 96 || charCode > 105)) {
            return false;
        }
        return true;
    }
</script>
