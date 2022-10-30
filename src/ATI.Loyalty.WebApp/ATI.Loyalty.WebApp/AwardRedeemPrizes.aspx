<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="AwardRedeemPrizes.aspx.cs" Inherits="ATI.Loyalty.WebApp.AwardRedeemPrizes" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="JS/CODE39.js" type="text/javascript"></script>
    <script src="JS/JsBarcode.js" type="text/javascript"></script>

    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />

    <style type="text/css">
        .RedeemgridView tr td input[type='text'] {
            background: none !important;
        }

        .borderView {
            background: none !important;
        }

       .modal.fade #dvVPrint {
            height: 580px !important;  
        }     
    </style>
    <script type="text/javascript">
        var popupNames = new Array();
        var popupMessages = new Array();
        var nextIndex = 0, backIndex = 0;
        function PopDialog(id, prizeId, eventId, eventPrizeDetailId) {           
            if (prizeId != '0' && id != '#dialogPrintVoucher') {
                ShowPrizePreview( prizeId, eventId, eventPrizeDetailId);
            }
            else if (id == '#dialogSplitPopUp') {
                ShowSplitValuePopup();
            }           
            else if (id == '#dialogDropShipAddress') {               
                EnableDisableShipForm();
                ShowShippingAddressPopup();
            }
            else if (id == '#dialogPrintVoucher') {   
                _defSet = 240;
                $('#ifrmVoucherPrint').attr('src', 'AwardVoucherPrint.aspx?voucherId=' + prizeId + '&prizeRedemptionDetailId=' + eventId);
                ShowVoucherPopup();
            }           
        }

        function dismissPop() {
            $('#mask').hide();
            $('.window').hide();
            $('#ifrmPreviewPrize').attr('src', '');
        }

        function GetPlayerFromCard() {
            __doPostBack("ctl00$ContentPlaceHolder1$imgSearchPlayerEvents", "");
        }

        function CalculateTotalRedeemPoints() {
            var qty = 0, cost = 0, totalPointsToRedeem = 0, qtyfactor = 1;
            $("#ctl00_ContentPlaceHolder1_grdRedeemDetail tr").each(function () {
                $(this).find("tr").each(function () {
                    var controlInTwo = $(this).find("td:eq(2)").find("input[type='text']"); // qty textbox
                    var textControlInThree = $(this).find("td:eq(3)").find("input[type='text']"); // cost textbox
                    var hfControlInSix = $(this).find("td:eq(2)").find("input[type='hidden']"); // hid qty
                    var txtFulfillmentCode = $(this).find("td:eq(1)").find("input[type='hidden']"); // fulfillmentcode hidden
                    var hfCost = $(this).find("td:eq(3)").find("input[type='hidden']"); // hid cost
                    var hffactor = $(this).find("td:eq(4)").find("input[id*='hdnFactor']"); // hif factor == 1
                    if (controlInTwo.val() != "" && hfControlInSix.val() != "" && !isNaN(parseFloat(controlInTwo.val()))
                        && hfCost.val() != "" && !isNaN(parseFloat(hfCost.val()))
                        && !isNaN(parseFloat(textControlInThree.val())) && !isNaN(parseFloat(hfControlInSix.val()))) {
                        if (hfControlInSix.val() == "0") {
                            qty = parseFloat(controlInTwo.val());
                            qtyfactor = parseFloat(hffactor.val());

                            if (txtFulfillmentCode.val() != "O") {
                                cost = parseFloat(hfCost.val());
                                if (controlInTwo.val() == "0") {
                                    textControlInThree.val(parseFloat(hfCost.val()).toFixed(2));
                                } else {
                                    textControlInThree.val((qty * cost).toFixed(2));
                                }
                                totalPointsToRedeem += (qty * cost);
                            }
                            else {
                                cost = parseFloat(textControlInThree.val());
                                if (cost > 0) {
                                    controlInTwo.val(qtyfactor);
                                } else {
                                    controlInTwo.val("0");
                                }

                                totalPointsToRedeem += (cost);
                            }
                        }
                    }
                });
            });

            $("#<%=txtTotalPointsRedeemed.ClientID %>").val(totalPointsToRedeem.toFixed(2));
            $("#<%=hidTotalPointsToRedeem.ClientID %>").val(totalPointsToRedeem.toFixed(2));
        }

        function ResetControls(controlId) {
            $(controlId).find('span[id*="Message"]').html("");
            $(controlId).find('input[type="text"]').val("");
            $(controlId).find('input[type="radio"]').removeAttr('checked');
            $(controlId).find('input[type="checkbox"]').removeAttr('checked');
        }

        function EnableDisableShipForm() {
            if ($("#ctl00_ContentPlaceHolder1_chkDropShipThisPrize").is(':checked')) {
                $('#dialogDropShipAddressForm').find('input, a, button').prop('disabled', false);
            } else {
                $('#dialogDropShipAddressForm').find('input, a, button').prop('disabled', true);
            }
        }

        function allowOnlyNumber(evt) {
            evt = (evt) ? evt : window.event;
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 96 || charCode > 105) && charCode != 188 && charCode != 32) {
                return false;
            }
            return true;
        }

        $(document).ready(function () {
            $('#<%= txtPlayerId.ClientID %>').keypress(function (e) {
                if (e.keyCode == 13) {
                    ShowProgress();
                    GetPlayerFromCard(this);
                    return false;
                }
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            var valPlayer = document.getElementById('<%=txtPlayerId.ClientID %>').value;
            if (valPlayer.trim() != '') {
                $("#<%=imgBarcode.ClientID %>").JsBarcode(valPlayer, { format: "CODE39", displayValue: true, fontSize: 12 });
                $("#<%=hidBarCode.ClientID %>").val($("#<%=imgBarcode.ClientID %>").attr('src'));
                $("#<%=imgBarcode.ClientID %>").hide();
            }
        });       

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function tokenWorksCardSwipe() {
            var serviceUrl = document.getElementById("<%= ServiceURL.ClientID %>").value;
            getCardSwipeCall = true;
            $.ajax({
                type: "GET",
                url: serviceUrl + "/GetCardSwipe",
                cache: false,
                async: true,
                crossDomain: true,
                success: function (data) {
                    var txtPlayerId = document.getElementById('<%=txtPlayerId.ClientID %>');
                    if (data != undefined && data.childNodes != undefined && data.childNodes.length > 0 && data.childNodes[0].childNodes != undefined && data.childNodes[0].childNodes.length > 0 && data.childNodes[0].childNodes[0].data != undefined) {
                        txtPlayerId.value = data.childNodes[0].childNodes[0].data;
                        removeTokeWorksCardSwipe();
                        __doPostBack("ctl00$ContentPlaceHolder1$imgSearchPlayerEvents", "");
                    }
                    else {
                        setTimeout(function () {
                            if (getCardSwipeCall) {
                                tokenWorksCardSwipe();
                            }
                        }, 1000)
                    }
                },
                error: function (data) {
                    setTimeout(function () {
                        tokenWorksCardSwipe();
                    }, 1000)
                }
            });
        }

        function removeTokeWorksCardSwipe() {
            var serviceUrl = document.getElementById("<%= ServiceURL.ClientID %>").value;
            getCardSwipeCall = false;
            $.ajax({
                type: "GET",
                cache: false,
                async: true,
                crossDomain: true,
                url: serviceUrl + "/RemoveCardSwipe",
                success: function (data) {
                },
                error: function () {
                }
            });
        }

        function EventSearchList() {

            var selectionEl = document.getElementById('<%= lstEvents.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updRedeemPrize" runat="server">
        <ContentTemplate>

            <div class="row">

                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("REDEEMABLE_EVENTS") %> </h3>
                        </div>

                        <div class="card-body">
                            <div class="row">
                                <div class="col-3">
                                    <asp:Panel ID="pnlRedeemPrizesList" runat="server">
                                        <div class="input-group" data-widget="sidebar-search">
                                            <asp:TextBox runat="server" ID="txtPlayerId" OnChange="Javascript:GetPlayerFromCard();" onfocus="tokenWorksCardSwipe()" onblur="removeTokeWorksCardSwipe()" placeholder="<%$Resources:SWIPE_ENTER_PLAYER_ID %>" CssClass="form-control form-control-sidebar"></asp:TextBox>
                                            <asp:HiddenField ID="ServiceURL" Value="" runat="server" />
                                            <asp:LinkButton ID="imgSearchPlayerEvents" runat="server" OnClick="imgSearchPlayerEvents_Click" CssClass="btn btn-sidebar">
                                            <i class=" fa-1x fas fa-search fa-fw" style="font-size:20px" title="Find Player"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="input-group" data-widget="sidebar-search">
                                            <asp:TextBox ID="txtFilter" runat="server" placeholder="<%$Resources:SEARCH %>" onkeyup="EventSearchList()" onsearch="EventSearchList()" TextMode="Search" autocomplete="off" CssClass="form-control form-control-sidebar"></asp:TextBox>
                                            <div class="input-group-append">
                                                <asp:LinkButton ID="btnApplyFilter" runat="server" OnClick="btnApplyFilter_Click" Visible="false" CssClass="btn btn-sidebar" Style="border: 1px solid #8080806b">
                                                    <i class=" fa-1x fas fa-search fa-fw" style="font-size:20px"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <asp:ListBox ID="lstEvents" runat="server" onchange="ShowProgress()" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 465px; border-top: none;" OnSelectedIndexChanged="lstEvents_SelectedIndexChanged"></asp:ListBox>
                                    </asp:Panel>
                                </div>
                                <div class="col-9">

                                    <div class="card card-outline card-info">
                                        <div class="card-header" style="min-height: 30px">
                                            <asp:Panel ID="pnlPlayerDetailHeader" runat="server" Visible="false">
                                                <div class="row">
                                                    <div class="col-5 col-md-5">
                                                        <div class="form-group">
                                                            <span><strong><%=Localize("PLAYER_NAME_COLON") %></strong></span>
                                                            <asp:Label ID="lblPlayerName" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <div class="form-group ">
                                                            <span><strong><%=Localize("TIER_COLON") %></strong></span>
                                                            <asp:Label ID="lblPlayerTier" runat="server"></asp:Label>
                                                        </div>

                                                    </div>
                                                    <div class="col-3 col-md-3 text-right" id="aShowBucketBalance" runat="server" visible="false">
                                                         <a href="javascript:void(0);" style="color: white" onclick="showModelPopup('Bucket Balances Popup', 'ViewBucketBalances_Popup.aspx?Child=179&PlayerId=<%:PlayerId %>','','','','460px')"  class="btn btn-info">
															<%= Localize("VIEW_PLAYER_BALANCE") %>
														</a>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                        <div class="card-body" style="min-height: 406px">
                                            <div class="row p-1 justify-content-center">
                                                <div class="col-1 align-self-center">
                                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                        <span class="sr-only"><%= Localize("LOADING") %></span>
                                                    </div>
                                                </div>
                                            </div>
                                           
                                            <asp:Panel runat="server" ID="pnlRedeemDetail" Visible="false">
                                                        <div class="row">
                                                            <div class="col text-right">
                                                                <div class="form-group">
                                                                    <asp:Image ID="imgBarcode" runat="server" />
                                                                    <asp:HiddenField ID="hidBarCode" runat="server" />
                                                                    <asp:Button ID="imgbtnPrintRedeemDetailPDF" Text="<%$Resources:PRINT_PDF %>" Visible="False" CssClass="btn btn-sm btn-secondary"
                                                                        runat="server" OnClientClick="javascript:window.print();return false;" />
                                                                    <asp:Button ID="btnPrintShopping" Text="<%$Resources:PRINT_SHOPPING_LIST %>" Visible="true"
                                                                        CssClass="btn btn-sm btn-secondary" runat="server" OnClick="btnPrintShopping_OnClick" />
                                                                </div>
                                                            </div>
                                                        </div>



                                                        <asp:Panel runat="server" ID="pnlRedeemDetailRight">

                                                            <div class="row">
                                                                <div class="col-12 col-md-12">
                                                                    <div id="EventDiv" class="table-responsive p-0 gridview">
                                                                        <asp:GridView runat="server" ID="grdRedeemDetail" CssClass="table table-head-fixed text-nowrap" AutoGenerateColumns="False"
                                                                            OnRowDataBound="grdRedeemDetail_OnRowDataBound" ShowHeader="True" GridLines="None"
                                                                            DataKeyNames="EventDefinitionPrizeID,PrizeInventoryID,BucketViewID,PrizeValue,SplitCount,CanSplit,FullfillmentCode"
                                                                            CellSpacing="1">
                                                                            <Columns>
                                                                                <asp:TemplateField>
                                                                                    <ItemTemplate>
                                                                                        <div class="row">
                                                                                            <div class="col-4">
                                                                                                <div class="form-group">
                                                                                                    <asp:Label ID="txtPrizeName" Wrap="True" ReadOnly="True" runat="server" Text='<%# Bind("PrizeName") %>'></asp:Label>
                                                                                                    <asp:HiddenField runat="server" ID="hdnPrizeName" Value='<%# Bind("PrizeName") %>' />
                                                                                                </div>

                                                                                            </div>
                                                                                            <div class="col-2">
                                                                                                <div class="form-group">
                                                                                                    <asp:Label ID="txtFulfillmentCode" ReadOnly="True" runat="server" Text='<%# Bind("FullfillmentCode") %>'></asp:Label>
                                                                                                    <asp:HiddenField runat="server" ID="hdnFulfillmentCode" Value='<%# Bind("FullfillmentCode") %>' />
                                                                                                </div>

                                                                                            </div>
                                                                                            <div class="col-1">
                                                                                                <div class="form-group">
                                                                                                    <asp:TextBox ID="txtQuantity" CssClass="form-control" Text="0" AutoPostBack="true" OnTextChanged="txtQuantity_TextChanged" onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : (event.charCode == 45 || (event.charCode >= 48 && event.charCode <= 57))"
                                                                                                        runat="server"></asp:TextBox>
                                                                                                    <asp:HiddenField runat="server" ID="hidNoCharge" Value="0" />
                                                                                                </div>
                                                                                            </div>
                                                                                            <div class="col-2">
                                                                                                <div class="form-group">
                                                                                                    <asp:TextBox ID="txtCost" runat="server" ReadOnly="true" Text='<%# Bind("RequiredCost", "{0:F2}") %>'
                                                                                                        CssClass="form-control"></asp:TextBox>
                                                                                                    <asp:HiddenField runat="server" ID="hidCost" Value='<%# Bind("RequiredCost") %>' />
                                                                                                </div>
                                                                                            </div>
                                                                                            <div class="col-3">
                                                                                                <asp:DropDownList ID="ddlBucketView" Enabled="False" runat="server" CssClass="form-control">
                                                                                                </asp:DropDownList>
                                                                                                <asp:HiddenField runat="server" ID="hdnFactor" Value="1" />
                                                                                                <asp:HiddenField runat="server" ID="hdnBukctViewID" Value='<%# Bind("BucketViewID") %>' />
                                                                                                <asp:HiddenField runat="server" ID="hdnPinValidate" Value='<%# Bind("PinValidate") %>' />
                                                                                            </div>
                                                                                        </div>
                                                                                        <div>
                                                                                            <div class="row">
                                                                                                <div class=" col form-group text-right">
                                                                                                    <asp:Button ID="imgBtnShippingCost" runat="server" OnClick="imgBtn_OnClick" OnLoad="imgBtn_OnLoad"
                                                                                                        OnClientClick="ResetControls('#dialogDropShipAddress')" CssClass="btn btn-sm btn-secondary"
                                                                                                        Text="<%$Resources:ENTER_SHIP_ADDRESS %>" />
                                                                                                    <asp:Button ID="imgBtnSplitBox" runat="server" OnLoad="imgBtn_OnLoad" OnClick="imgBtn_OnClick"
                                                                                                        OnClientClick="ResetControls('#dialogSplitPopUp');" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:SPLIT %>" />
                                                                                                    <asp:Button ID="imgBtnNoCharge" runat="server" OnLoad="imgBtn_OnLoad" CssClass="btn btn-sm btn-secondary"
                                                                                                        Text="Charge" OnClick="imgBtn_OnClick" />
                                                                                                    <asp:Button ID="imgPopPrizeDefinition" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:VIEW %>"
                                                                                                        OnClientClick='<%# string.Format("ShowPrizePreview({0},{1},{2});return false;",HttpUtility.UrlEncode(Eval("PrizeInventoryID").ToString()),HttpUtility.UrlEncode(Eval("EventID").ToString()),HttpUtility.UrlEncode(Eval("EventDefinitionPrizeID").ToString())) %>' />

                                                                                                </div>
                                                                                            </div>
                                                                                        </div>

                                                                                    </ItemTemplate>
                                                                                    <HeaderTemplate>
                                                                                        <div class="row">
                                                                                            <div class="col-4">
                                                                                                <asp:Label ID="txtPrizeName1" Wrap="True" ReadOnly="True" runat="server" Text='Prize'></asp:Label>
                                                                                            </div>
                                                                                            <div class="col-2"><%= Localize("GRD_STATUS") %></div>
                                                                                            <div class="col-1"><%= Localize("GRD_QTY") %></div>
                                                                                            <div class="col-2"><%= Localize("GRD_COST") %></div>
                                                                                            <div class="col-3"><%= Localize("GRD_REDEEM_USING") %></div>
                                                                                        </div>


                                                                                    </HeaderTemplate>
                                                                                </asp:TemplateField>
                                                                            </Columns>
                                                                        </asp:GridView>

                                                                    </div>
                                                                </div>
                                                            </div>

                                                        </asp:Panel>

                                                    </asp:Panel>
                                        </div>
                                        <div class="card-footer">
                                            <asp:Panel ID="pnlRedeemBtn" runat="server" Visible="false">
                                                <div class="row">
                                                    <div class="col-7 text-right">
                                                        <div class="form-group">
                                                            <asp:Label ID="Label1" Text="<%$Resources:TOTAL_POINTS_TO_REDEEM %>" runat="server" Font-Bold="true" />

                                                        </div>
                                                    </div>
                                                    <div class="col-2 text-right">
                                                        <div class="form-group">
                                                            <asp:TextBox runat="server" ID="txtTotalPointsRedeemed" ReadOnly="True" Font-Bold="true" CssClass="form-control" Text="" />
                                                            <asp:HiddenField runat="server" ID="hidTotalPointsToRedeem" />
                                                            <asp:HiddenField ID="hidSearchPlayerId" runat="server" />
                                                        </div>
                                                    </div>
                                                    <div class="col-3 text-right">
                                                        <div class="form-group">
                                                            <asp:Button ID="btnRedeemDetailCancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClientClick="ShowProgress();"
                                                                OnClick="btnCancel_Click" />
                                                            <asp:Button ID="btnRedeemDetailSave" OnClientClick="this.disabled='true';" UseSubmitBehavior="false" runat="server" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info"
                                                                Text="<%$Resources:REDEEM %>" />

                                                        </div>
                                                    </div>

                                                </div>
                                            </asp:Panel>
                                        </div>                                        
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <div id="dvPanelRedeemmPrizesList" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%=Localize("REDEEM_PRIZES_LIST") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="ClosrRedeemedPrizesListPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>

                        <asp:UpdatePanel ID="updRedeemPrizesList" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col form-group">
                                            <asp:Label ID="lblSuccessMsg" runat="server" CssClass="text-success" Text=""></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col">
                                            <div class="table-responsive p-0 gridview">
                                                <asp:GridView runat="server" ID="grdRedeemedPrizes" CssClass="table table-head-fixed text-nowrap" AutoGenerateColumns="False"
                                                    GridLines="None" CellSpacing="1" Width="100%">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="<%$Resources:PRIZE_NAME %>">
                                                            <ItemTemplate>
                                                                <%#Eval("PrizeName") %>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="PrintTemplateID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                        <asp:BoundField DataField="PrizeRedemptionDetailID" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                        <asp:BoundField DataField="TemplateType" HeaderStyle-CssClass="hideGridColumn" ItemStyle-CssClass="hideGridColumn" />
                                                        <asp:TemplateField>
                                                            <ItemTemplate>                                                            
                                                                <asp:LinkButton ID="lnkPrint" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:PRINT_TEXT %>" runat="server" OnClick="btnPrint_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row">
                                        <div class="col form-group text-right text-white">
                                            <a onclick="ClosrRedeemedPrizesListPopup()" class="btn btn-sm btn-secondary">
                                                <%=Localize("Ok") %>
                                            </a>
                                        </div>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>

                </div>
            </div>



            <asp:HiddenField ID="hidID" runat="server" />
            <asp:HiddenField ID="hidTabName" runat="server" />
            <asp:HiddenField ID="hidActiveFilter" runat="server" />
            <asp:HiddenField ID="hidEventName" runat="server" />
            <asp:HiddenField runat="server" ID="hidkey" />

            <%--Start Modal Popups--%>

            <div id="dvSplitPrize" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("SPLI_VALUE_POPUP") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseSplitValuePopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel runat="server" ID="updPnlPopups" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col text-right">
                                            <span class="btn btn-primary"><%= Localize("SPLIT_COUNT") %>
                                                <asp:Label ID="lblSplitCount" runat="server" CssClass="badge badge-light"></asp:Label>
                                            </span>


                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblPrizeValue" runat="server" Text="<%$Resources:PRIZE_VALUE %>"></asp:Label>
                                                <asp:TextBox ID="txtPrizeValue" ReadOnly="True" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblPrizeSplitValue" runat="server" Text="<%$Resources:SPLIT_VALUES %>" CssClass="GoLeft"
                                                    Style="width: 330px;"></asp:Label>
                                                <asp:TextBox ID="txtPrizeSplitValue" runat="server" onkeydown="return allowOnlyNumber(event)"
                                                    CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                </div>

                                <div class="modal-footer">

                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional" style="width: 100%">
                                        <ContentTemplate>

                                            <div class="row">
                                                <div class="col-7 text-left">
                                                    <div class="form-group">
                                                        <asp:Label Text="" ID="lblSplitMessage" ForeColor="Red" runat="server" />
                                                    </div>
                                                </div>
                                                <div class="col-5 text-right">
                                                    <div class="form-group">
                                                        <asp:Button ID="btnSplitValueCancel" runat="server" AlternateText="<%$Resources:CANCEL %>" Text="<%$Resources:CANCEL %>" Width="70px"
                                                            CssClass="btn btn-sm btn-secondary" OnClientClick="SplitValuePopup();" />

                                                        <asp:Button ID="btnSplitValueSave" runat="server" Text="<%$Resources:SAVE %>" OnCommand="btnSplitValueSave_OnCommand" Width="70px"
                                                            CssClass="btn btn-sm btn-info" OnClientClick="this.disabled='true';" UseSubmitBehavior="false"/>

                                                    </div>
                                                </div>
                                            </div>

                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                </div>



                            </ContentTemplate>
                        </asp:UpdatePanel>


                    </div>
                </div>
            </div>

            <div id="dvVoucherPrint" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div id="dvVPrint" class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("PRIZE_VOUCHER_PRINT") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="close" onclick="ClosrVoucherPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <iframe id="ifrmVoucherPrint" frameborder="0" scrolling="no" style="width:100%;height:100%; border:0;"></iframe>
                        </div>
                        <div class="modal-footer">
                            <div class="row col form-group text-right">
                                <a onclick="ClosrVoucherPopup();"><%= Localize("CANCEL") %></a>
                            </div>
                        </div>
                    </div>
                </div>

            </div>

            <div id="dvAuthorizationPopup" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"> <%= Globalize("Authorization")%> </h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseAuthorizationPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                         <asp:UpdatePanel ID="updAuthorizationPopup" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                  <div class="modal-body">
                            <div class="row">
                                <div class="col text-center">
                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="dvPassword" runat="server" style="height: 45px">
                                <div class="col">
                                    <strong><%= Localize("PASSWORD") %></strong>
                                </div>
                                <div class="col">
                                    <asp:TextBox ID="TxtAuthorisationPwd" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col">
                                    <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="dvReason" runat="server" style="height: 45px">
                                <div class="col">
                                    <strong><%= Localize("REASON") %></strong>
                                </div>
                                <div class="col">
                                    <asp:DropDownList ID="ddlReason" runat="server" Height="40" DataTextField="Reason" CssClass="form-control"
                                        DataValueField="ID">
                                    </asp:DropDownList>
                                </div>
                                <div class="col">
                                    <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                </div>
                            </div>
                            <div class="row" id="dvComment" runat="server">
                                <div class="col">
                                    <strong><%= Localize("COMMENT") %></strong>
                                </div>
                                <div class="col">
                                    <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine"
                                        CssClass="form-control"></asp:TextBox>
                                </div>
                                <div class="col">
                                    <asp:Label ID="CommentRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                </div>
                            </div>
                        </div>
                            </ContentTemplate>
                                
                         </asp:UpdatePanel>
                      
                        <div class="modal-footer">
                            <div class="row">
                                <div class="col text-right">
                                    <div class="form-group">
                                        <asp:Button ID="btnValidateCancel" runat="server" Text="<%$Resources:CANCEL %>" Width="100" CssClass="btn btn-sm btn-secondary"
                                            OnClick="btnValidateCancel_OnClick" OnClientClick="CloseAuthorizationPopup();" />
                                        <asp:Button ID="btnValidateOK" CssClass="btn btn-sm btn-info" runat="server" Width="100"
                                            OnClick="btnValidateOK_OnClick" Text="<%$Resources:OK %>"
                                            UseSubmitBehavior="false" OnClientClick="this.disabled='true';" />
                                    </div>

                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div id="dvAlertMessage" class="modal fade">
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content ">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseAlertPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="updAlertMessage" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="form-group text-center">
                                            <asp:Label ID="lblAlertMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="modal-footer">
                            <div class="row">
                                <div class=" text-right">
                                    <input type="submit" name="BtnCancel" value=<%= Localize("CANCEL") %> onclick="CloseAlertPopup();" id="BtnCancel" class="btn btn-sm btn-secondary">
                                </div>
                            </div>
                        </div>

                    </div>
                </div>

            </div>

            <div id="dvPinValidatePopup" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="ClosePinPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="updPinValidate" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">

                                    <div class="row">
                                        <div class="col-3 h4 text-right"><span><%= Localize("ENTER_PIN") %></span></div>
                                        <div class="col-4">
                                            <div class="form-group">
                                                <asp:TextBox runat="server" ID="txtPin" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                                <asp:RequiredFieldValidator runat="server" ID="rqrdPin" ControlToValidate="txtPin"
                                                    Display="Dynamic" ValidationGroup="PinGroup" Text="<%$Resources:ENTER_PLAYER_PIN %>" CssClass="error"></asp:RequiredFieldValidator>
                                            </div>

                                        </div>
                                        <div class="col-5">
                                            <div class="form-group text-left">
                                                <asp:Label runat="server" ID="lblPinValidation" CssClass="error"></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>


                                <div class="modal-footer">
                                    <div class="col text-right">
                                        <div class="form-group">
                                            <asp:Button runat="server" ID="btnPinValidate" Text="<%$Resources:OK %>" CssClass="btn btn-sm btn-info" ValidationGroup="PinGroup"
                                                OnClick="btnPinValidate_OnClick" OnClientClick="this.disabled='true';" UseSubmitBehavior="false" />
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                    </div>
                </div>
            </div>

            <div id="dvExceptionMessage" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("EXC_MESSAGE") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseExceptionPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblPrizeName" runat="server" Text="<%$Resources:PRIZE_NAME %>" CssClass="GoLeft"></asp:Label>
                                                <asp:TextBox ID="txtPrizeName" runat="server" ReadOnly="True" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col form-group">
                                            <asp:Label ID="lblPrizeMsg" runat="server" Text="<%$Resources:MESSAGE %>"></asp:Label>
                                            <asp:TextBox ID="txtPrizeMsg" runat="server" ReadOnly="True" TextMode="MultiLine"
                                                CssClass="form-control" Rows="5" Columns="10"></asp:TextBox>
                                        </div>
                                    </div>                                    
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="modal-footer">
                            <div class="row">
                                <div class="form-group text-right">
                                    <a onclick="CloseExceptionPopup();" class="btn btn-sm btn-secondary"><%= Localize("CANCEL") %> </a>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>

            </div>

            <div id="dvPrizePreview" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("AWARD_EVENT_PRIZE_DETAILS") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="close" onclick="ClosePrizePreview();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">
                                    <div class="row">
                                        <iframe id="ifrmPreviewPrize" frameborder="0" scrolling="no" style="width: 100%; min-height: 520px;"></iframe>
                                    </div>
                                </div>

                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="modal-footer">
                            <div class="row">
                                <div class="form-group text-right">
                                    <a onclick="ClosePrizePreview();" class="btn btn-sm btn-secondary"><%= Localize("CANCEL") %> </a>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <div id="dvdialogDropShipAddress" class="modal fade">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header alert-info">
                            <h4 class="modal-title"><%= Localize("ENTER_SHIP_ADDRESS") %></h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseShippingAddressPopup();">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="modal-body">

                                    <div class="row">
                                        <div class="col-8">
                                            <div class="form-group">
                                                <asp:CheckBox runat="server" Text="<%$Resources:DROP_SHIP_THIS_PRIZE %>" Font-Bold="True" ID="chkDropShipThisPrize"
                                                    onclick="javascript:EnableDisableShipForm();" CssClass="form-control" />
                                            </div>

                                        </div>
                                        <div class="col-4">
                                            <div class="form-group">
                                                <asp:Button ID="imgbtnPrintShippingAddressPDF" Text="<%$Resources:PRINT_PDF %>" Visible="False" CssClass="btn btn-sm btn-secondary"
                                                    runat="server" OnClientClick="javascript:window.print();return false;" />
                                            </div>

                                        </div>
                                    </div>
                                    <div id="dialogDropShipAddressForm">
                                        <div class="row">
                                            <div class="col">
                                                <asp:Label ID="lblDropShipAddress" runat="server" Text="<%$Resources:DROP_SHIP_ADDRESS %>"></asp:Label>
                                                <asp:TextBox ID="txtDropShipAddress" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>

                                        </div>

                                        <div class="row">
                                            <div class="col-3">
                                                <div class="form-group">
                                                    <asp:Label ID="lblCity" runat="server" Text="<%$Resources:LBL_CITY %>"></asp:Label>
                                                    <asp:TextBox ID="txtCity" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-3">
                                                <div class="form-group">
                                                    <asp:Label ID="lblState" runat="server" Text="<%$Resources:LBL_STATE %>"></asp:Label>
                                                    <asp:TextBox ID="txtState" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-3">
                                                <div class="form-group">
                                                    <asp:Label ID="lblZipCode" runat="server" Text="<%$Resources:LBL_ZIPCODE %>"></asp:Label>
                                                    <asp:TextBox ID="txtZipCode" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-3">
                                                <div class="form-group">
                                                    <asp:Label ID="lblCountry" runat="server" Text="<%$Resources:COUNTRY %>"></asp:Label>
                                                    <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-4">
                                                <div class="form-group">
                                                    <asp:Label ID="lblPhoneNumber" runat="server" Text="<%$Resources:PHONE_NUMBER %>"></asp:Label>
                                                    <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-8">
                                                <div class="form-group">
                                                    <asp:Label ID="lblEmailAddress" runat="server" Text="<%$Resources:EMAIL %>"></asp:Label>
                                                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="col text-right">
                                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>

                                                <div class="col-12 text-left">
                                                    <asp:Label Text="" ID="lblAddShippingMessage" ForeColor="Red" runat="server" />
                                                </div>
                                                <div class="col-12">
                                                    <div class="form-group text-right">
                                                        <asp:Button ID="btnShippingAddressCancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" Width="70px"
                                                            OnClientClick="CloseShippingAddressPopup();" />
                                                        <asp:Button ID="btnShippingAddress" runat="server" Text="<%$Resources:SAVE %>" OnCommand="btnShippingAddress_OnCommand" Width="70px"
                                                            CssClass="btn btn-sm btn-info" OnClientClick="this.disabled='true';" UseSubmitBehavior="false"/>
                                                    </div>

                                                </div>


                                            </ContentTemplate>
                                        </asp:UpdatePanel>

                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>


                    </div>
                </div>
            </div>

            <%--End Modal Popups--%>
        </ContentTemplate>
    </asp:UpdatePanel>   
    <script type="text/javascript">        
        $('.close').on('click', function () {
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        });

        $(function () {
            $('#EventDiv').slimScroll({
                alwaysVisible: true,
                height: '325px',
            });
        });
        $(function () {
            $('.innerScroll').slimScroll({
                height: '390px',
                width: '550px'
            });
        });

        function ShowAuthorizationPopup() {           
            $("#dvAuthorizationPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseAuthorizationPopup() {
            $('#dvAuthorizationPopup').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowAlertPopup(title) {
            $("#dvAlertMessage .modal-title").html(title);
            $("#dvAlertMessage").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseAlertPopup() {
            $('#dvAlertMessage').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowPinPopup(title) {
            $("#dvPinValidatePopup .modal-title").html(title);
            $("#dvPinValidatePopup").modal({ backdrop: 'static', keyboard: false });
        }

        function ClosePinPopup() {
            $('#dvPinValidatePopup').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowSplitValuePopup(title) {
            $("#dvSplitPrize .modal-title").html(title);
            $("#dvSplitPrize").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseSplitValuePopup() {
            $('#dvSplitPrize').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowExceptionPopup(){           
            $("#dvExceptionMessage").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseExceptionPopup() {
            $('#dvExceptionMessage').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowPrizePreview(prizeId, eventId, eventPrizeDetailId) {
            $('#ifrmPreviewPrize').attr('src', 'AwardDefinition_Popup.aspx?prizeID=' + prizeId + '&eventID=' + eventId + '&eventPrizeDetailId=' + eventPrizeDetailId);            
            $("#dvPrizePreview").modal({ backdrop: 'static', keyboard: false });
        }

        function ClosePrizePreview() {
            $('#ifrmPreviewPrize').attr('src', '#');
            $('#dvPrizePreview').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowShippingAddressPopup() {
            $("#dvdialogDropShipAddress .modal-title").html();
            $("#dvdialogDropShipAddress").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseShippingAddressPopup() {
            $('#dvdialogDropShipAddress').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowSplitValuePopup() {
            $("#dvSplitPrize").modal({ backdrop: 'static', keyboard: false });
        }

        function SplitValuePopup() {
            $('#dvSplitPrize').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowRedeemedPrizesListPopup() {
            $("#dvPanelRedeemmPrizesList").modal({ backdrop: 'static', keyboard: false });
        }

        function ClosrRedeemedPrizesListPopup() {
            $('#dvPanelRedeemmPrizesList').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowVoucherPopup() {
            $("#dvVoucherPrint").modal({ backdrop: 'static', keyboard: false });
        }

        function ClosrVoucherPopup() {
            $('#dvVoucherPrint').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }
       
    </script>
</asp:Content>
