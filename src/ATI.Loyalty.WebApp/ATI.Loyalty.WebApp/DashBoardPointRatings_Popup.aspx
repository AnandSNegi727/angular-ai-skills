<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardPointRatings_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.DashBoardPointRatings_Popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register TagPrefix="a" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title></title>
    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        $(function () {
            $('#DivScroll').slimScroll({
                alwaysVisible: true,
                height: '230px',
            });
            $('#DivScrollMemo').slimScroll({
                alwaysVisible: true,
                height: '230px',
            });
        });

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        $(document).ready(function () {

            //Put in the DIV id you want to display
            //		launchWindow('#dialog1');

            //if Close button is clicked
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            //if mask is clicked
            //		$('#mask').click(function () {
            //			$(this).hide();
            //			$('.window').hide();
            //		});
        });
    </script>
    <!--Model window script DataFormatString="{0:MM/dd/yyyy HH:mm}"-->
</head>
<body>
    <form id="frmLogin" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div id="dvContent" class="card-body scroll-y" style="height: 500px;">

                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <ig:WebDataGrid ID="wdgTierPointDetails" runat="server" Width="98%" Height="100px"
                                    border="1" CellSpacing="0" cellpadding="0" DataKeyFields="TransactionDate" Key="TransactionDate"
                                    StyleSetName="Default" ItemCssClass="item-row" AltItemCssClass="alternate-row"
                                    AutoGenerateColumns="false">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="RatingID" Key="RatingID" Hidden="true">
                                            <Header Text="RatingID"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="TransactionDate" Key="TransactionDate" Header-Text="Date/Time">
                                            <Header Text="Date/Time" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="PropertyName" Key="PropertyName" Header-Text="Property">
                                            <Header Text="Property" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="TransactionTypeDesc" Key="TransactionTypeDesc"
                                            Header-Text="Transaction Type">
                                            <Header Text="Transaction Type" />
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Earned" Key="Earned" DataFormatString="<%$ DisplayName:[TierPointFormat] %>">
                                            <Header Text="<%$ DisplayName:[CashbackPointName] %>" />
                                        </ig:BoundDataField>
                                    </Columns>
                                </ig:WebDataGrid>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12">
                                <div id="DivScrollMemo" class="scroll-y" style="height: 200px;">
                                    <asp:Literal ID="litRetail" runat="server"></asp:Literal>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-12 col-md-12">
                                <div id="DivScroll" class="scroll-y" style="height: 200px;">
                                    <asp:DetailsView ID="wdgRatingView" runat="server" BorderStyle="None">
                                    </asp:DetailsView>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                            </div>
                        </div>

                    </div>

                    <div id="btnPopUp" class="card-footer text-right">
                        <asp:Button ID="button" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="Cancel();" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
