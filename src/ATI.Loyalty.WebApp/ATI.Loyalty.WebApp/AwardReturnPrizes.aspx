<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="AwardReturnPrizes.aspx.cs" Inherits="ATI.Loyalty.WebApp.AwardReturnPrizes" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="JS/CODE39.js" type="text/javascript"></script>
    <script src="JS/JsBarcode.js" type="text/javascript"></script>
    <script type="text/javascript" src="JS/jquery.slimscroll.js"></script>
    <script type="text/javascript">       

        function ResetControls(controlId) {
            $(controlId).find('span[id*="Message"]').html("");
            $(controlId).find('input[type="text"]').val("");
            $(controlId).find('input[type="radio"]').removeAttr('checked');
            $(controlId).find('input[type="checkbox"]').removeAttr('checked');
        }

        function GetPlayerFromCard(e) {
            __doPostBack("ctl00$ContentPlaceHolder1$imgSearchPlayerEvents", "");
        }

        function PrintPopUp() {
            window.print();
            return false;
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

        function ShowPrizePreview(prizeId, eventId, eventPrizeDetailId, prizeRedemptionId) {

            $('#ifrmPreviewPrize').attr('src', 'AwardDefinition_Popup.aspx?prizeID=' + prizeId + '&eventID=' + eventId + '&eventPrizeDetailId=' + eventPrizeDetailId + '&PrizeRedemptionID=' + prizeRedemptionId);
            $("#dvPrizePreview").modal({ backdrop: 'static', keyboard: false });
        }

        function ClosePrizePreview() {
            $('#ifrmPreviewPrize').attr('src', '#');
            $('#dvPrizePreview').modal('hide');
            closeModalPopup();
        }

        function ShowAlertPopup(title) {
            $("#dvAlertMessage .modal-title").html(title);
            $("#dvAlertMessage").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseAlertPopup() {
            $('#dvAlertMessage').modal('hide');
            closeModalPopup();
        }

        function ShowAuthorizationPopup() {
            $("#dvAuthorizationPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseAuthorizationPopup() {
            $('#dvAuthorizationPopup').modal('hide');
            closeModalPopup();
        }

        function ShowReturnPrizeListPopup() {
            $("#dvPrintPrize").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseReturnPrizeListPopup() {
            $('#dvPrintPrize').modal('hide');
            closeModalPopup();
        }

        function closeModalPopup() {
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function printDiv() {
            var divToPrint = document.getElementById('printSection');
            var win = window.open('', 'Print-Window');
            var head = '<head>';
            head += '<link type="text/css" rel="stylesheet" href="Themes/plugins/fontawesome-free/css/all.min.css" />';
            head += '<link type="text/css" rel="stylesheet" href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" />';
            head += '<link type="text/css" rel="stylesheet" href="ugins/summernote/summernote-bs4.min.css" />';
            head += '<link type="text/css" rel="stylesheet" href="Themes/dist/css/adminlte.min.css" />';
            head += '</head>';
            win.document.write('<!DOCTYPE html> <html>' + head + '<body>' + divToPrint.innerHTML + '</body></html>');
            win.document.close();
            win.print();
            win.close();
            setTimeout(function () { win.close(); }, 10);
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

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }
    </script>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updReturPrizes" runat="server">
        <ContentTemplate>
            <div class="row">

                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("MANAGE_REDEEMED_PRIZES") %> </h3>
                        </div>

                        <div class="card-body">
                            <div class="row">
                                <div class="col-3">
                                    <asp:Panel ID="pnlReturnPrizesList" runat="server">

                                        <div class="input-group" data-widget="sidebar-search">
                                            <asp:TextBox runat="server" ID="txtPlayerId" OnChange="Javascript: GetPlayerFromCard(event);" onfocus="tokenWorksCardSwipe()" onblur="removeTokeWorksCardSwipe()" CssClass="form-control form-control-sidebar" placeholder="<%$Resources:SWIPE_ENTER_PLAYER_ID %>"></asp:TextBox>
                                            <asp:HiddenField ID="ServiceURL" Value="" runat="server" />
                                            <asp:LinkButton ID="imgSearchPlayerEvents" runat="server" CssClass="btn btn-sidebar" OnClick="imgSearchPlayerEvents_OnClick">
                                            <i class=" fa-1x fas fa-search fa-fw" style="font-size:20px" title="Find Player"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="input-group" data-widget="sidebar-search">
                                            <asp:TextBox ID="txtFilter" runat="server" placeholder="Search" onkeyup="EventSearchList()" onsearch="EventSearchList()" TextMode="Search" autocomplete="off" CssClass="form-control form-control-sidebar"></asp:TextBox>

                                        </div>
                                        <asp:ListBox ID="lstEvents" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true"
                                            Style="height: 520px; border-top: none;" OnSelectedIndexChanged="lstEvents_SelectedIndexChanged1"></asp:ListBox>
                                    </asp:Panel>
                                </div>
                                <div class="col-9">
                                    <div class="card card-outline card-info">
                                        <div class="card-header" style="min-height: 30px">
                                            <asp:Panel ID="pnlPlayerDetailHeader" runat="server" Visible="false">
                                                <div class="row">
                                                    <div class="col-5 col-md-5">
                                                        <div class="form-group">
                                                            <span><strong><%= Localize("PLAYER_NAME_COLON") %></strong></span>
                                                            <asp:Label ID="lblPlayerName" runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <div class="form-group ">
                                                            <span><strong><%= Localize("TIER_COLON") %></strong></span>
                                                            <asp:Label ID="lblPlayerTier" runat="server"></asp:Label>
                                                        </div>

                                                    </div>
                                                    <div class="col-3 col-md-3 text-right" id="aShowBucketBalance" runat="server" visible="false">
                                                        <a href="javascript:void(0);" style="color: white" onclick="showModelPopup('Bucket Balances Popup', 'ViewBucketBalances_Popup.aspx?Child=179&PlayerId=<%:PlayerId %>','','','','460px')" class="btn btn-info">
                                                            <%= Localize("VIEW_PLAYER_BAL") %>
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
                                            <div class="row p-1 justify-content-center">
                                                <div class="col-1 align-self-center">
                                                    <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                        <span class="sr-only"><%= Localize("LOADING") %></span>
                                                    </div>
                                                </div>
                                            </div>
                                            <asp:Panel runat="server" ID="pnlReturnDetail" CssClass="GoLeft" Visible="False">
                                                <div class="row col form-group text-right ">
                                                    <asp:Button CssClass="GoRight btn small" ID="imgbtnPrintReturnDetailPDF" Text="<%$Resources:PRINT_PDF %>" Visible="False"
                                                        runat="server" OnClientClick="PrintPopUp()" />
                                                </div>
                                                <div class="row col">
                                                    <div class="table-responsive p-0 gridview" style="height: 330px">
                                                        <asp:GridView runat="server" ID="grdReturnDetail" AutoGenerateColumns="False" CssClass="table table-head-fixed text-nowrap" OnRowDataBound="grdReturnDetail_OnRowDataBound"
                                                            DataKeyNames="PrizeRedemptionDetailsIDS,CanReturn" CellSpacing="1"
                                                            ShowHeader="true" GridLines="None" Width="100%">
                                                            <Columns>
                                                                <asp:BoundField DataField="PrizeRedemptionDetailsIDS" Visible="False" />
                                                                <asp:BoundField DataField="PrizeRedemptionID" Visible="false" />
                                                                <asp:TemplateField>
                                                                    <ItemTemplate>
                                                                        <asp:CheckBox ID="chkPrize" runat="server" AutoPostBack="true" OnCheckedChanged="chkPrize_OnCheckedChanged" />
                                                                    </ItemTemplate>
                                                                    <ItemStyle Width="10"></ItemStyle>
                                                                </asp:TemplateField>

                                                                <asp:TemplateField HeaderText="<%$Resources:PRIZE %>">
                                                                    <ItemTemplate>
                                                                        <asp:HyperLink runat="server" Style="display: none;" ID="hypPrizeName" Text='<%#Eval("PrizeName") %>'></asp:HyperLink>
                                                                        <asp:LinkButton runat="server" ID="lnkBtnPrizeName"
                                                                            OnClientClick='<%# string.Format("ShowPrizePreview({0},{1},{2},{3});return false;",HttpUtility.UrlEncode(Eval("PrizeId").ToString()), HttpUtility.UrlEncode(Eval("EventId").ToString()), HttpUtility.UrlEncode(Eval("EventDefinitionPrizeID").ToString()), HttpUtility.UrlEncode(Eval("PrizeRedemptionID").ToString()) ) %>'><%#Eval("PrizeName") %></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                    <ItemStyle CssClass="borderView" Width="150"></ItemStyle>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$Resources:FILFILLMENT_TYPE %>">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFullfillmentType" runat="server" Text='<%#Eval("IsDropShipable")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle CssClass="borderView" Width="67"></ItemStyle>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$Resources:FULFILLMENT_STATUS %>">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblFulfillmentStatus" runat="server" Text='<%#Eval("IsFullfilled")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle CssClass="borderView" Width="70"></ItemStyle>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$Resources:QUANTITY %>">
                                                                    <ItemTemplate>
                                                                        <%# Eval("Qty") %>
                                                                        <asp:HiddenField ID="hdnprizeRedemptionDetailID" runat="server" Value="0" />
                                                                        <asp:HiddenField ID="hdnPinRequired" runat="server" Value='<%#Eval("PinValidate")%>' />
                                                                        <asp:HiddenField ID="hdnPrizeRedemptionID" runat="server" Value='<%#Eval("PrizeRedemptionID")%>' />
                                                                        <asp:HiddenField ID="hdnPrizeId" runat="server" Value='<%#Eval("PrizeID")%>' />
                                                                    </ItemTemplate>
                                                                    <ItemStyle CssClass="borderView" Width="40"></ItemStyle>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$Resources:COST %>">
                                                                    <ItemTemplate>
                                                                        <%# Eval("RedemptionAmount","{0:F2}") %>
                                                                        <asp:HiddenField ID="hidCost" runat="server" Value='<%#Eval("RedemptionAmount") %>' />
                                                                    </ItemTemplate>
                                                                    <ItemStyle CssClass="borderView" Width="50"></ItemStyle>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="<%$Resources:BUCKET_VIEW_NAME %>">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblBucketViewName" runat="server"></asp:Label>
                                                                        <asp:HiddenField ID="hdnBucketViewId" runat="server" Value='<%#Eval("BucketViewID") %>' />
                                                                    </ItemTemplate>
                                                                    <ItemStyle CssClass="borderView" Width="50"></ItemStyle>
                                                                </asp:TemplateField>

                                                                 <asp:TemplateField HeaderText="<%$Resources:CAN_RETURN %>">
                                                                     <ItemTemplate>
                                                                         <asp:Label ID="return" runat="server" Text='<%# Convert.ToBoolean(Eval("CanReturn")) ? "Yes" : "No" %>'>></asp:Label>
                                                                     </ItemTemplate>
                                                                     <ItemStyle CssClass="borderView" Width="67"></ItemStyle>
                                                                 </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>

                                                    </div>
                                                    <div>
                                                    </div>

                                                </div>
                                                <asp:Panel ID="pnlReturnDetailCommand" runat="server" CssClass="NewLine">
                                                    <asp:Label ID="lblReturnDetailMessage" runat="server" CssClass="error" Text=""></asp:Label>
                                                </asp:Panel>
                                            </asp:Panel>

                                        </div>
                                        <div class="modal-footer">
                                            <asp:Panel ID="pnlButtons" runat="server" Width="100%" Visible="false">
                                                <div class="row col ">
                                                    <div class="btn btn-group-sm text-right">
                                                        <asp:Button ID="btnUpdateDropShip" class="InactiveCommandButton RemoveButtonhover" CssClass="btn btn-secondary"
                                                            Text="<%$Resources:UPDATE_DROP_SHIP %>" runat="server" OnClick="btnUpdateDropShip_Click"></asp:Button>
                                                        <asp:Button ID="btnUpdatePickUp" class="InactiveCommandButton RemoveButtonhover" CssClass="btn btn-secondary"
                                                            Text="<%$Resources:UPDATE_PICKUP %>" runat="server" OnClick="btnUpdatePickUp_Click"></asp:Button>
                                                        <asp:Button ID="btnUpdateFulFilled" class="InactiveCommandButton RemoveButtonhover" CssClass="btn btn-secondary"
                                                            Text="<%$Resources:UPDATE_FULFILLED %>" runat="server" OnClick="btnUpdateFulFilled_Click"></asp:Button>
                                                        <asp:Button ID="btnUpdateNotFulFilled" class="InactiveCommandButton RemoveButtonhover" CssClass="btn btn-secondary"
                                                            Text="<%$Resources:UPDATE_UNFULFILLED %>" runat="server" OnClick="btnUpdateNotFulFilled_Click"></asp:Button>

                                                    </div>
                                                </div>
                                                <div class="row col text-right">
                                                    <div class="btn btn-group-sm text-right">
                                                        <asp:Button ID="btnReturn" CssClass="btn btn-sm btn-info"
                                                            Text="<%$Resources:RETURN_SELECTED_ITEMS %>" runat="server" OnClick="btnReturn_Click"></asp:Button>
                                                        <asp:Button ID="btnPrintEvent" CssClass="btn btn-sm btn-info"
                                                            Text="<%$Resources:PRINT_EVENT_PRIZE_LIST %>" runat="server" OnClick="btnPrintEvent_Click"></asp:Button>
                                                    </div>
                                                </div>

                                            </asp:Panel>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <asp:HiddenField ID="hidID" runat="server" />
                    <asp:HiddenField ID="hidTabName" runat="server" />
                    <asp:HiddenField ID="hidActiveFilter" runat="server" />

                    <div id="dvAuthorizationPopup" class="modal fade">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header alert-info">
                                    <h4 class="modal-title"><%= Globalize("Authorization") %> </h4>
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
                                                <div class="col form-group">
                                                    <strong><%= Localize("PASSWORD") %></strong>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:TextBox ID="TxtAuthorisationPwd" runat="server" TextMode="Password" CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:Label ID="PasswordRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row" id="dvReason" runat="server" style="height: 45px">
                                                <div class="col form-group">
                                                    <strong><%= Localize("REASON") %></strong>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:DropDownList ID="ddlReason" runat="server" Height="40" DataTextField="Reason" CssClass="form-control"
                                                        DataValueField="ID">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:Label ID="ReasonRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row" id="dvComment" runat="server">
                                                <div class="col form-group">
                                                    <strong><%= Localize("COMMENT") %></strong>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:TextBox ID="TxtAuthComment" runat="server" TextMode="MultiLine"
                                                        CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:Label ID="CommentRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row" id="dvPlayerPin" runat="server" style="height: 45px">
                                                <div class="col form-group">
                                                    <strong><%= Localize("Player_PIN") %></strong>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:TextBox ID="txtPin" runat="server" TextMode="Password"
                                                        CssClass="form-control"></asp:TextBox>
                                                </div>
                                                <div class="col form-group">
                                                    <asp:Label ID="PinRequired" runat="server" ForeColor="Red"><%= Localize("REQUIRED") %></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>

                                </asp:UpdatePanel>

                                <div class="modal-footer">
                                    <div class="row">
                                        <div class="col text-right">
                                            <div class="form-group">
                                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClientClick="CloseAuthorizationPopup();" />
                                                <asp:Button ID="btnValidateOK" CssClass="btn btn-sm btn-info" runat="server" Width="100"
                                                    OnClick="btnValidateOK_Click" Text="OK"
                                                    UseSubmitBehavior="false" OnClientClick="this.disabled='true';" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <ig:WebDialogWindow ID="wdgOverride" runat="server" Height="500px" Modal="True" Width="520px" Visible="false"
                        WindowState="Normal" InitialLocation="Centered">
                        <ContentPane>
                            <Template>
                                <div style="clear: both;">
                                </div>
                            </Template>
                        </ContentPane>
                        <Header CaptionText="Validation">
                            <CloseBox Visible="False"></CloseBox>
                        </Header>
                        <AutoPostBackFlags WindowStateChange="On" />
                        <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
                    </ig:WebDialogWindow>

                    <div id="dvPrintPrize" class="modal fade">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header alert-info">
                                    <h4 class="modal-title"><%= Localize("PRINT_REDEEMED_PRIZES") %></h4>
                                    <button id="btnPrintClose" type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="CloseAuthorizationPopup();">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel ID="updPrintPrize" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body" id="printSection">
                                            <div class="row col">
                                                <div class="form-group-lg">
                                                    <span><b><%= Localize("PLAYER_NAME") %> :</b></span>
                                                    <asp:Label runat="server" ID="lblPrintPlayerName" Text=""></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row col">
                                                <div class="form-group-lg">
                                                    <span><b><%= Localize("UNIVERSAL_ID") %> :</b></span>
                                                    <asp:Label runat="server" ID="lblUniversalPlayerID" Text=""></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row col">
                                                <div class="form-group-lg">
                                                    <span><b><%= Localize("EVENT_NAME") %> :</b></span>
                                                    <asp:Label runat="server" ID="lblPrintEventName" Text=""></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <div class="table-responsive p-0 gridview">

                                                    <asp:GridView runat="server" ID="grdReturnDetailPrint" AutoGenerateColumns="False" CssClass="table table-head-fixed text-nowrap" OnRowDataBound="grdReturnDetailPrint_RowDataBound"
                                                        DataKeyNames="PrizeRedemptionID" CellSpacing="1"
                                                        ShowHeader="true" GridLines="None" Width="100%">
                                                        <Columns>
                                                            <asp:BoundField DataField="PrizeRedemptionID" Visible="false" />
                                                            <asp:TemplateField HeaderText="<%$Resources:PRIZE %>">
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server" ID="hypPrizeName" Text='<%#Eval("PrizeName") %>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="borderView" Width="150"></ItemStyle>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="<%$Resources:FILFILLMENT_TYPE %>">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFullfillmentType" runat="server" Text='<%#Eval("IsDropShipable")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="<%$Resources:FILFILLMENT_TYPE %>">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblFulfillmentStatus" runat="server" Text='<%#Eval("IsFullfilled")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="<%$Resources:QUANTITY %>">
                                                                <ItemTemplate>
                                                                    <%# Eval("Qty") %>
                                                                    <asp:HiddenField ID="hdnprizeRedemptionDetailID" runat="server" Value="0" />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="<%$Resources:COST %>">
                                                                <ItemTemplate>
                                                                    <%# Eval("RedemptionAmount","{0:F2}") %>
                                                                    <asp:HiddenField ID="hidCost" runat="server" Value='<%#Eval("RedemptionAmount") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="<%$Resources:BUCKET_VIEW_NAME %>">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblBucketViewName" runat="server"></asp:Label>
                                                                    <asp:HiddenField ID="hdnBucketViewId" runat="server" Value='<%#Eval("BucketViewID") %>' />
                                                                </ItemTemplate>
                                                                <ItemStyle CssClass="borderView" Width="50"></ItemStyle>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="modal-footer">
                                            <div class="row col">
                                                <div class="form-group text-right">
                                                    <button id="btnPrintPrizes" type="button" class="btn btn-default" onclick="printDiv()"><%= Localize("PRINT_PDF") %></button>

                                                    <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnClosePopUp" Text="<%$Resources:CLOSE %>"
                                                        runat="server" OnClick="btnClosePopUp_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <asp:Panel runat="server" ID="pnlDialogs" Visible="false">
                        <div id="dialogReturnConfirmation" class="window" style="width: 440px; height: 350px;">
                            <div id="popupheader1" class="popup-header bg-color">
                            </div>
                            <div class="popup-content-page">
                                <table cellspacing="2" cellpadding="2" class="RedeemgridView" width="400px">
                                    <tr>
                                        <td colspan="2">
                                            <b>Return Confirmation</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="180">Date/Time:
                                        </td>
                                        <td>
                                            <asp:Label Text="" ID="lblReturnDatetime" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Current Point Total:
                                        </td>
                                        <td>
                                            <asp:Label Text="" ID="lblTotalPoint" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp;&nbsp;
                                        </td>
                                        <td>&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <b>Items Returned</b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>Item Name</b>
                                        </td>
                                        <td>
                                            <b>Return Value </b>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label Text="" ID="lblItemName" runat="server" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblItemValue" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp;&nbsp;
                                        </td>
                                        <td>&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>Total Return Value:</b>
                                        </td>
                                        <td>
                                            <asp:Label Text="" ID="lblTotalReturnValue" runat="server" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <b>Points Total After Return: </b>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblTotalPointsAfterReturn" Text="" runat="server" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <div id="dialogPrintPopup" class="window" style="width: 800px; height: 560px;">
                            <div id="popupheader2153" class="popup-header bg-color">
                            </div>
                            <div class="popup-content-page">
                                <iframe id="Iframe1" frameborder="0" scrolling="no" style="width: 100%; min-height: 520px;"></iframe>
                            </div>
                        </div>
                    </asp:Panel>
                    <div id="dvAlertMessage" class="modal fade">
                        <div class="modal-dialog modal-dialog-centered">
                            <div class="modal-content">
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
                                            <input type="submit" name="BtnCancel" value='<%= Localize("CANCEL") %>' onclick="CloseAlertPopup();" id="BtnCancel" class="btn btn-sm btn-secondary">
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
                                    <h4 class="modal-title">Award Event Prize Details</h4>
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
                                            <a onclick="ClosePrizePreview();" class="btn btn-sm btn-secondary">Cancel</a>
                                        </div>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <uc:Message runat="server" ID="CommonPopup" OnCancel="CommonPopup_Cancel" Visible="false" />

</asp:Content>
