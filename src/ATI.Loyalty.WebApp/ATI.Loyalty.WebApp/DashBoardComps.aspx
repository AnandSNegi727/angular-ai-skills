<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardComps.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardComps" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link rel="stylesheet" href="CSS/PUMAStyles.css" type="text/css" />
    <link rel="stylesheet" href="CSS/layout.css" type="text/css" />
    <script type="text/javascript" src="JS/jquery.min.js"></script>
    <style type="text/css">
        .numeric
        {
        }
        .igdw_BodyEdgeLeft, .igdw_BodyEdgeRight ,.igdw_BodyCornerBottomLeft, .igdw_BodyEdgeBottom, .igdw_BodyCornerBottomRight {
            display: none;
        }
        .compDetailSpacer
        {
            text-align:right;
            width:120px;
            margin-top:5px;
            display:inline-block;
        }
        .igdw_BodyContent
        {
            height:520px !important;
        }
    </style>
    <%--<link href="CSS/reset.css" rel="stylesheet" type="text/css" />--%>
    <script type="text/javascript">

        $(document).ready(function () {
            $('.SearchPageKeyPress').keypress(function (e) {
                var keyCode = (event.keyCode ? event.keyCode : event.which);
                if (keyCode == 13) {
                    return false;
                }
            });
        });

        function dg_Initialize(grid) {
            var behaviors = grid.get_behaviors();
            var filtering = behaviors.get_filtering();
            var columns = grid.get_columns();
            var FilterCell;
            var cellIndex;

            for (cellIndex = 0; cellIndex < columns.get_length(); cellIndex = cellIndex + 1) {
                FilterCell = filtering._row.get_cell(cellIndex);
                // set the Filter Cell css className for the first Filter to the left
                FilterCell.get_element().className = "customGridHeaderLeft";
            }
        }

        function StopParent() {
            parent.IdStopTimer.click();
        }

        function grdComp_RowSelectionChanged(webDataGrid, evntArgs) {
            var grid = $find("wdgCompDetails");
            var status = '';
            try {
                status = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(6).get_value();
            }
            catch (e)
            {
                status = '';
            }
            var amt = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(8).get_value();
            var compDetailID = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(0).get_value();
            var transactionDate = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(2).get_value();
            var today = new Date();
            document.getElementById("hdnCompDetailId").value = compDetailID;
            document.getElementById("hdnType").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(10).get_value();
            document.getElementById("hdnBucketTypeId").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(12).get_value();
            document.getElementById("hdnTransactionDate").value = transactionDate;
            var today = new Date();
            var issuedDate = new Date(transactionDate);
            var btn = document.getElementById("btnRedeemComp");
            var hdnVal = document.getElementById("hdnPermission").value;
            var hdnIsPlayerVictim = document.getElementById("hdnIsPlayerVictim").value;
            if ((status == 'ISSUE') && hdnVal == "" && hdnIsPlayerVictim != 'TRUE' && issuedDate <= today) {
                btn.removeAttribute("disabled"); //enable button again
                document.getElementById("hdnCompAmount").value = amt;
                document.getElementById("hdnCompDetailId").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(0).get_value();
                document.getElementById("hdnCompItem").value = grid.get_behaviors().get_selection().get_selectedRowsResolved()[0].get_cell(5).get_value();
                document.getElementById("hdnCompStatus").value = status;
                //btn.prop("disabled", false);
                $("#btnRedeemComp").removeClass('InactiveCommandButton');
                $("#btnRedeemComp").addClass('CommandButton');               
            }
            else {
                btn.setAttribute("disabled", "disabled");
                $("#btnRedeemComp").addClass('InactiveCommandButton');
                $("#btnRedeemComp").removeClass('CommandButton');
            }
            $("#btnViewDetails").removeAttr('disabled');
            $("#btnViewDetails").removeClass('InactiveCommandButton');
            $("#btnViewDetails").addClass('CommandButton');
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="tabs-content">
        <div>
            <asp:HiddenField ID="hdnPermission" Value="" runat="server" />
            <asp:HiddenField ID="hdnCompAmount" Value="" runat="server" />
            <asp:HiddenField ID="hdnCompItem" Value="" runat="server" />
            <asp:HiddenField ID="hdnCompDetailId" Value="" runat="server" />
            <asp:HiddenField ID="hdnCompStatus" Value="" runat="server" />
            <asp:HiddenField ID="hdnType" Value="" runat="server" />
            <asp:HiddenField ID="hdnIsPlayerVictim" Value="" runat="server" />
            <asp:HiddenField ID="hdnBucketTypeId" Value="" runat="server" />
            <asp:HiddenField ID="hdnTransactionDate" Value="" runat="server" />
            <asp:Panel ID="updDashComp" runat="server">
                <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                <ig:WebDataGrid ID="wdgCompDetails" runat="server" CssClass="SearchPageKeyPress" Width="700px" Height="505px" InitialDataBindDepth="-1"
                    AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0"
                    DataKeyFields="CompdetailID" key="CompdetailID" StyleSetName="Default"  OnPageIndexChanged="WebDataGrid_PageIndexChanged">
                    <Columns>
                        <ig:BoundDataField DataFieldName="CompdetailID" Key="CompdetailID" Hidden="true">
                            <Header Text="CompDetailID"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="TransactionDate" Width="11%" Key="TransactionDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}">
                            <Header Text="Issue Date/Time"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="TransDate" Key="TransDate" Width="12%" DataFormatString="{0:MM/dd/yyyy}">
                            <Header Text="Transaction Date"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="PropertyDesc"  Width="10%" Key="PropertyDesc">
                            <Header Text="Property"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="OutletDesc"  Width="10%" Key="OutletDesc">
                            <Header Text="Outlet"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CompDesc"  Width="11%" Key="CompDesc">
                            <Header Text="Description"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CompStatus"  Width="9%" Key="CompStatus">
                            <Header Text="Status"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CompCost" Width="9%" Key="CompCost" DataFormatString="<%$ DisplayName:[CompFormat] %>">
                            <Header Text="Comp Value"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CompAmount" Width="0%" Key="CompAmount" Hidden="true" DataFormatString="<%$ DisplayName:[CompFormat] %>">
                            <Header Text="CompAmount"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CostToPlayer" Width="9%" Key="CostToPlayer" DataFormatString="<%$ DisplayName:[CompFormat] %>">
                            <Header Text="Cost to Player"></Header>
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="Type" Width="8%" Key="Type">
                            <Header Text="Type"></Header>
                        </ig:BoundDataField>
                        <ig:TemplateDataField Key="Voidable" Width="11%">
                            <ItemTemplate>
                                <asp:ImageButton ID="btnVoid" runat="server" Visible='<%# ShowVoidable(Convert.ToBoolean(Eval("Voidable")), Convert.ToString(Eval("Type"))) %>'
                                    ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnVoid_Click" />
                                <!--Visible="NotInactive() "-->
                            </ItemTemplate>
                            <Header Text="Voidable"></Header>
                        </ig:TemplateDataField>
                        <ig:BoundDataField DataFieldName="BucketTypeId" Width="0%" Key="BucketTypeId" Hidden="true" >
                            <Header Text="BucketTypeId"></Header>
                        </ig:BoundDataField>
                        <%--                             <ig:BoundDataField DataFieldName="Voidable" Key="Voidable">
                                <Header Text="Voidable"></Header>
                            </ig:BoundDataField>
                        --%>
                    </Columns>
                    <Behaviors>
                        <ig:Filtering EnableInheritance="True">
                            <ColumnFilters>
                            </ColumnFilters>
                        </ig:Filtering>
                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                            <SelectionClientEvents RowSelectionChanged="grdComp_RowSelectionChanged" />
                        </ig:Selection>
                        <ig:ColumnResizing Enabled="true">
                            <ColumnSettings>
                                <ig:ColumnResizeSetting EnableResize="true" />
                            </ColumnSettings>
                        </ig:ColumnResizing>
                        <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" QuickPages="9" PageSize="20"
                            FirstPageText="First" LastPageText="Last">
                        </ig:Paging>
                    </Behaviors>
                </ig:WebDataGrid>
                <br />
                <asp:button runat="server" ID="btnViewDetails" Text="View Comp Detail" CssClass="InactiveCommandButton" OnClick="btnViewDetails_Click" />
                <asp:Button runat="server" ID="btnRedeemComp" Text="Redeem Comp" CssClass="InactiveCommandButton"
                    Enabled="False" OnClick="btnredeemComp_Click" />
            </asp:Panel>
        </div>
    </div>
    <div class="clear">
        <ig:WebDialogWindow ID="wdwVoid" runat="server" Height="400px" Modal="True" Width="500px"
            WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlVoidInfo" runat="server" Width="400" Height="300" Style="margin-top: 60px;
                        margin-left: 50px;">
                        <table>
                            <tr>
                                <td>
                                    Click Void button below to void the following
                                    <asp:Label ID="lblVoidCompTrans" runat="server"></asp:Label>
                                    transaction, or Cancel to close this window and return to your previous screen.
                                </td>
                            </tr>
                            <tr>
                                <td style="padding-top: 30px;">
                                    <asp:Label ID="lblCompDesc" runat="server"></asp:Label><br />
                                    for
                                    <asp:Label ID="lblCompValue" runat="server"></asp:Label><br />
                                    at
                                    <asp:Label ID="lblOutlet" runat="server"></asp:Label><br />
                                    on
                                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="center" style="padding-top: 30px;">
                                    <asp:Button ID="btnVoidOK" CssClass="btn small" runat="server" Width="50" OnClick="btnVoidOK_Click"
                                        OnClientClick="disableVoids(this)" UseSubmitBehavior="False" Text="Void" />
                                    <asp:Button ID="btnVoidCancel" CssClass="btn small" runat="server" Width="50" OnClick="btnVoidCancel_Click"
                                        Text="Cancel" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                    <asp:Panel ID="pnlPopupValidation" runat="server" Width="400" Style="margin-top: 40px;
                        margin-left: 50px;">
                        <div align="center">
                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label></div>
                        <table style="width: 250px; height: 250px; vertical-align: top; margin: 0 auto;"
                            border="0">
                            <asp:Panel ID="pnlPassword" runat="server">
                                <tr>
                                    <td style="vertical-align: top; min-height: 40px;">
                                        <strong>Password:</strong><br />
                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="230px" TextMode="Password"></asp:TextBox>
                                    </td>
                                    <td style="vertical-align: top; min-height: 40px;">
                                        <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                    </td>
                                </tr>
                            </asp:Panel>
                            <asp:Panel ID="pnlReason" runat="server">
                                <tr>
                                    <td style="vertical-align: top; min-height: 40px;">
                                        <strong>Reason:</strong><br />
                                        <asp:DropDownList ID="ddlReason" runat="server" Width="230px" Height="24" DataTextField="Reason"
                                            DataValueField="ID">
                                        </asp:DropDownList>
                                    </td>
                                    <td style="vertical-align: top; min-height: 40px;">
                                        <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                    </td>
                                </tr>
                            </asp:Panel>
                            <asp:Panel ID="pnlComment" runat="server">
                                <tr>
                                    <td style="vertical-align: top;">
                                        <strong>Comment:</strong>
                                        <asp:TextBox ID="TxtAuthComment" runat="server" Width="230px" TextMode="MultiLine"
                                            Height="100px"></asp:TextBox>
                                    </td>
                                    <td style="vertical-align: top;">
                                        <asp:Label ID="CommentRequired" runat="server" ForeColor="Red">*Required</asp:Label>
                                    </td>
                                </tr>
                            </asp:Panel>
                            <tr>
                                <td>
                                    <asp:Button ID="btnValidateCancel" CssClass="btn small GoRight" runat="server" Width="50"
                                        OnClick="btnValidateCancel_Click" Text="Cancel" />
                                    <asp:Button ID="btnValidateOK" CssClass="btn small GoRight" runat="server" Width="50"
                                        Style="margin-right: 20px;" OnClick="btnValidateOK_Click" Text="OK" OnClientClick="disableValidates(this)"
                                        UseSubmitBehavior="False" />
                                </td>
                                <td>
                                </td>
                            </tr>
                        </table>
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
                                OnClick="btnPopupClose_Click" Text="OK" />
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="Validation">
                <CloseBox Visible="false" />
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
    <div class="ig-dialog">
        <ig:WebDialogWindow ID="webRedeemComp" runat="server" Height="350px" Modal="True"
            Width="380px" WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="redeemcomp" runat="server" Width="400" Height="300" Style="margin-top: 60px;
                        margin-left: 50px;">
                        <div>
                            Click Redeem to redeem
                            <asp:Label ID="lblcompitem" runat="server"></asp:Label>
                            for
                            <asp:Label ID="lblplayerid" runat="server"></asp:Label>
                            or Cancel to return to the previous screen.</div>
                        <table class="grid width-auto" style="margin-top: 30px;">
                            <tr>
                                <td style="width: 150px;">
                                    Cost To Player
                                </td>
                                <td>
                                    <asp:TextBox ID="txtComValue" runat="server" Width="180px" Height="35px" Enabled="false"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 150px;">
                                    Amount to Redeem
                                </td>
                                <td>
                                    <asp:TextBox ID="txtAmounttoRedeem" runat="server" Width="180px" CssClass="numericWithDecimal SearchPageKeyPress"
                                        Height="35px" MaxLength="10"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                        <div class="GoRight" style="margin-right: -123px; margin-top: 120px;">
                            <asp:Button ID="btnRedeemCancel" CssClass="btn small" runat="server" Width="100"
                                Text="Cancel" OnClick="btnRedeemCancel_Click" />
                            <asp:Button ID="btnRedeemOK" CssClass="btn small" runat="server" Width="100" UseSubmitBehavior="False"
                                Text="OK" OnClick="btnRedeemOK_OnClick" />
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="Redeem Comp" CssClass="popup-header bg-color">
                <CloseBox Visible="true" />
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
    <div class="ig-dialog">
        <ig:WebDialogWindow ID="wdnotification" runat="server" Height="300px" Modal="True"
            Width="400px" WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="notification" runat="server" Width="400" Height="250px" Style="margin-top: 60px;
                        margin-left: 50px;">
                        
                        <strong>Amount to Redeem needs to meet the following criteria :</strong><br />
                        <br />
                        <br />
                        <asp:Label runat="server" id="lblErrorMsg"></asp:Label><br />
                     <asp:Label runat="server" id="lblErrorMsg2"></asp:Label>
                        <br />
                        <%--<div >2. May use no more than two digits after the decimal point,e.g $0.00</div>--%>
                        <div class="GoRight" style="margin-right: -123px; margin-top: 200px;">
                            <asp:Button ID="btnnotification" CssClass="btn small" runat="server" Width="100"
                                UseSubmitBehavior="False" Text="OK" OnClick="btnHide_Click" />
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="notificationSuccesMsg" runat="server" Width="400" Height="250px" Style="margin-top: 60px;
                        margin-left: 50px;" Visible="false">                        
                        <br /><br />
                        <div style="width:450px; align="center"><asp:Label runat="server" id="lblSuccessMsg"></asp:Label></div> <br />                        
                        <br />
                        <div class="GoRight" style="margin-right: -123px; margin-top: 200px;">
                            <asp:Button ID="btnnotificationSuccesMsg" CssClass="btn small" runat="server" Width="100"
                                UseSubmitBehavior="False" Text="OK" OnClick="btnnotificationSuccesMsg_Click" />
                        </div>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="Notification" CssClass="popup-header bg-color">
                <CloseBox Visible="true" />
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
    <div class="ig-dialog">
        <ig:WebDialogWindow ID="wdCompDetails" runat="server" Modal="true" Width="400" WindowState="Hidden" InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <div style="width:50%; display:inline-block; margin-top:30px;  vertical-align:top;">
                        <div class="compDetailSpacer">Outlet Type: </div><asp:TextBox ID="txtOutletType" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Comp Item: </div><asp:TextBox ID="txtCompItem" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Issued Date: </div><asp:TextBox ID="txtIssuedDate" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Issued Amount: </div><asp:TextBox ID="txtIssuedAmount" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Issued By: </div><asp:TextBox ID="txtIssuedBy" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Property: </div><asp:TextBox ID="txtProperty" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Outlet Name: </div><asp:TextBox ID="txtOutletName" Enabled="false" runat="server"></asp:TextBox>  
                        <div class="compDetailSpacer">Voided By: </div><asp:TextBox ID="txtVoidedBy" Enabled="false" runat="server"></asp:TextBox>
                        <div class="compDetailSpacer">Comp Value: </div><asp:TextBox ID="txtCompValue" Enabled="false" runat="server"></asp:TextBox>
                        <div class="compDetailSpacer">Cost to Player: </div><asp:TextBox ID="txtCostToPlayer" Enabled="false" runat="server"></asp:TextBox>
                        <div class="compDetailSpacer">Reason: </div><asp:TextBox ID="txtReason" Enabled="false" runat="server"></asp:TextBox>
                    </div>
                    <div style="display:inline-block; margin-top:30px; vertical-align:top;">
                        <div class="compDetailSpacer">Status: </div><asp:TextBox ID="txtStatus" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Comp #: </div><asp:TextBox ID="txtCompNumber" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Redeemed Date: </div><asp:TextBox ID="txtRedeemedDate" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Redeemed Amount: </div><asp:TextBox ID="txtRedeemedAmount" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Redeemed By: </div><asp:TextBox ID="txtRedeemedBy" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Comp Remaining: </div><asp:TextBox ID="txtCompRemaining" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Expiration Date: </div><asp:TextBox ID="txtExpirationDate" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer">Voided date: </div><asp:TextBox ID="txtVoidedDate" Enabled="false" runat="server"></asp:TextBox><br />
                        <div class="compDetailSpacer" style="vertical-align:top">Comments: </div><asp:TextBox ID="txtComments" TextMode="MultiLine" Enabled="false" runat="server" Height="75px" Width="140px"></asp:TextBox><br />
                    </div>
                </Template>
            </ContentPane>
            <Header CaptionText="Comp Details" CssClass="popup-header bg-color">
                <CloseBox Visible="true" />
            </Header>
        </ig:WebDialogWindow>
    </div>
    </form>
    <script type="text/javascript">

        function CallPopUp() {
            parent.IdRedeemOfferPopup.click();
        }


        function disableVoids(myButton) {
            //make sure the button is not of type "submit" but "button"
            if (myButton.getAttribute('type') == 'button') {
                // diable the button
                myButton.disabled = true;
                myButton.value = "Please Wait...";
                myButton.style.width = "100px";
            }
            document.getElementById("<%=btnVoidCancel.ClientID %>").disabled = true;
            return true;
        }

        function disableValidates(myButton) {
            //make sure the button is not of type "submit" but "button"
            if (myButton.getAttribute('type') == 'button') {
                // diable the button
                myButton.disabled = true;
                myButton.value = "Please Wait...";
                myButton.style.width = "100px";

            }
            document.getElementById("<%=btnValidateCancel.ClientID %>").disabled = true;
        }
    </script>
</body>
</html>
