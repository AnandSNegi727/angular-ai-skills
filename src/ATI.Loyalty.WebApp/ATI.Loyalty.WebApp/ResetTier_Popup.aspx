<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ResetTier_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ResetTier_Popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <link href="CSS/web_tabExtend.css" rel="stylesheet" type="text/css" />
    <title></title>

    <script language="javascript" type="text/javascript">

        function PopUpCancel() {
            parent.document.getElementById("mask").style.display = "none";
            parent.document.getElementById("dialog1").style.display = "none";
        }

        function Authentication() {
            //document.getElementById('dvProgress').style.display = "none";
            //document.getElementById("IdAdjustTierpoints").click();
            //parent.IdAdjustTierpoints.click();
            parent.IdAdjustTierpoints.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function doTimerDashTierPoint() {
            document.getElementById('dvProgress').style.display = "block";
            var remainderTimer;

            clearTimeout(remainderTimer);

            remainderTimer = setTimeout("TierAdjustClick()", 5000);

        }

        function DisplayStatus(TimeExpired) {
            document.getElementById('tbAdjustTierPoints').style.display = "none";
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }
        function Success() {
            parent.IdPlayerDetails.click();
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }


        function Cancel() {
            document.getElementById('tbstatus').style.display = "none";
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            document.getElementById('dvProgress').style.display = "none";
        }
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function ValidateText(evt) {
            var e = event || evt;
            var charCode = e.which || e.keyCode;
            var dot;
            if (charCode == 45) {
                if ((evt.value) && (evt.value.length >= 0))
                    return false;
                else
                    return true;
            }
            if (charCode == 46) {

                // Allow only 1 decimal point ('.')...
                if ((evt.value) && (evt.value.indexOf('.') >= 0))
                    return false;
                else
                    return true;

            }
            else if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                return false;
            }


        }

    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:Panel ID="pnlInfo" runat="server">

            <div class="row form-group">

                <ig:WebDataGrid ID="wdgStatus" runat="server" Width="100%" Height="75%" EnableDataViewState="true" EnableViewState="true"
                    border="1" CellSpacing="0" cellpadding="0" StyleSetName="Default" ItemCssClass="item-row"
                    AltItemCssClass="alternate-row" AutoGenerateColumns="false" DataSourceID="odsTierResetStatus">
                    <Columns>
                        <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property Name" Width="70">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="StatusName" Key="StatusName" Header-Text="Status Name" Width="70">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="LastTierReset" Key="LastTierReset" Header-Text="Last Tier Reset" Width="70">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="StartTime" Key="StartTime" Header-Text="Start Time" Width="60">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="LastPollTime" Key="LastPollTime" Header-Text="Last Poll Time" Width="60">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="UpdatedBy" Key="UpdatedBy" Header-Text="Updated By" Width="70">
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="UpdatedDate" Key="UpdatedDate" Header-Text="Updated Date" Width="50">
                        </ig:BoundDataField>

                    </Columns>
                    <Behaviors>
                        <ig:Activation Enabled="true" />
                        <ig:ColumnResizing Enabled="false"></ig:ColumnResizing>
                    </Behaviors>

                </ig:WebDataGrid>

                <asp:ObjectDataSource ID="odsTierResetStatus" runat="server"
                    SelectMethod="GetTierResetStatus"
                    TypeName="ATI.Loyalty.WebApp.Business.STTransactionDAL">
                    <SelectParameters>
                        <asp:SessionParameter Name="ADGroupList" SessionField="ADGroupList"
                            Type="String" />
                    </SelectParameters>
                </asp:ObjectDataSource>
            </div>

            <div class="row form-group">
                     <strong>Property:</strong>
                    <asp:DropDownList ID="ddlProperty" runat="server"></asp:DropDownList>
                    <asp:Button ID="btnAdjust" runat="server" CssClass="btn small" Text="Next" OnClick="btnAdjust_Click" />
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlAuthorize" runat="server">
            <div class="row">
                <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                </div>
            <div class="row">
                    <strong>Password:</strong>
                </div>
            <div class="row">
                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="230px" TextMode="Password"></asp:TextBox><br />
                </div>
            <div class="row">

                    <strong>Comment:</strong>
                </div>
            <div class="row">
                        <asp:TextBox ID="TxtAuthComment" runat="server" Width="230px" TextMode="MultiLine" Height="113px"></asp:TextBox>
                </div>
            <div class="row">
                        <asp:Button ID="btnPopupSubmit" runat="server" CssClass="btn small" Text="Submit" OnClick="btnPopupSubmit_Click" />
				        <asp:Button ID="btnpopupCancel" runat="server" CssClass="btn small" Text="Cancel" OnClick="btnpopupCancel_Click" />
            </div>

        </asp:Panel>

        <asp:Panel ID="pnlClose" runat="server">
            <div class="row form-group">

                <ul style="width: 400px; height: 250px; margin: 0 auto;">
                    Tiers are being now reset in the casino management system.                
                <br />
                    <li>You may leave this pop-up window open to track this process to completion.</li>
                    <li>You may close, or log out of the Oasis Loyalty, and this progress window will remain active.</li>
                    <li>If this window is closed, the Tier Reset process will continue, but you will be NOT be able to restart this pop-up window.</li>
                    <br />
                    <br />
                    <asp:Button ID="ImageButton2" runat="server" CssClass="btn small" Text="OK" OnClick="btnpopupCancel_Click" />
                </ul>
            </div>
        </asp:Panel>
    </form>
</body>
</html>
