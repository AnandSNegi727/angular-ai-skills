<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeBehind="DiscountsRevenueCenterGroupMapping_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DiscountsRevenueCenterGroupMapping_Popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/Event Management/ucOfferSearch.ascx" TagPrefix="uc1" TagName="ucOfferSearch" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

     <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <script type="text/javascript">

        function CancelPopup() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
        function CancelMessagePopup() {
            document.getElementById('messagepopup').style.display = 'None';
            CancelPopup();
        }
        function AutoClose() {
            setInterval(function () { CancelMessagePopup(); }, 5000);
        }

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function IncludeDiscountSearchList() {

            var selectionEl = document.getElementById('<%= lstIncludeDiscount.ClientID %>');
            var tb = document.getElementById('<%= txtIncludeDiscountSearch.ClientID %>');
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

        function ExcludeDiscountSearchList() {

            var selectionEl = document.getElementById('<%= lstExcludeDiscount.ClientID %>');
            var tb = document.getElementById('<%= txtExcludeDiscountSearch.ClientID %>');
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

        function IncludeRevenueSearchList() {

            var selectionEl = document.getElementById('<%= lstIncludeRevenueGroup.ClientID %>');
            var tb = document.getElementById('<%= txtIncludeRevenueSearch.ClientID %>');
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

        function NotIncludeRevenueSearchList() {

            var selectionEl = document.getElementById('<%= lstExcludedRevenueGroup.ClientID %>');
            var tb = document.getElementById('<%= txtNotIncludeRevenueSearch.ClientID %>');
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
</head>
<body>
    <form id="DiscountRevenueGroupMapping" runat="server">
        <asp:ScriptManager ID="scriptmanager1" runat="server" />
        <asp:HiddenField ID="hdnDiscountid" runat="server" />
        <div id="dvProgress" style="position: absolute; top: 40%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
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

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">

                    <div id="maincontent" runat="server" class="card-body" style="min-height: 600px;">

                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <asp:Label ID="lblHeader" runat="server">Revenue Center Group Mapping</asp:Label>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:RadioButton ID="rblRevenueToDiscounts" runat="server" Text="Revenue Center Group to Discounts"
                                    AutoPostBack="true" Checked="true" OnCheckedChanged="rblRevenueToDiscounts_CheckedChanged" />
                            </div>

                            <div class="col col-md">
                                <asp:RadioButton ID="rblDiscountToRevenue" runat="server" Text="Discount to Revenue Center Group"
                                    AutoPostBack="true" OnCheckedChanged="rblDiscountToRevenue_CheckedChanged" />
                            </div>


                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <asp:Label ID="lblProp" runat="server" Text="Property"></asp:Label>
                                <asp:DropDownList ID="ddlProperty" runat="server" Enabled="True" CssClass="form-control form-control-sm"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col col-md">
                                <asp:Label ID="lblRevenue" runat="server" Text="Revenue Center Groups:"></asp:Label>
                                <asp:DropDownList ID="ddlRevenueCenterGroup" runat="server" CssClass="form-control form-control-sm"
                                    AutoPostBack="True" OnSelectedIndexChanged="ddlRevenueCenterGroup_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                        </div>

                        <asp:UpdatePanel ID="updTransportManagement" runat="server">
                            <ContentTemplate>
                                <asp:Panel ID="pnlRevenueToDiscounts" runat="server" CssClass="row">
                                    <div class="col-5 col-md-5">
                                        <span class="text-bold">Include</span>
                                        <asp:TextBox ID="txtIncludeDiscountSearch" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="IncludeDiscountSearchList()" onsearch="IncludeDiscountSearchList()"
                                            MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                        <asp:ListBox ID="lstIncludeDiscount" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="DiscountName" DataValueField="DiscountId" SelectionMode="Multiple"></asp:ListBox>
                                    </div>

                                    <div class="col-2 col-md-2 pt-3">
                                        <div class="form-group text-center">
                                            <asp:LinkButton ID="btnAddDiscountOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddDiscountOne_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                        </div>
                                        <div class="form-group text-center">
                                            <asp:LinkButton ID="btnAddDiscountAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddDiscountAll_Click" OnClientClick="doTimerSync();">
		                                                             <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                            </asp:LinkButton>
                                        </div>
                                        <div class="form-group text-center">
                                            <asp:LinkButton ID="btnRemoveDiscountAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveDiscountAll_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="form-group text-center">
                                            <asp:LinkButton ID="btnRemoveDiscountOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveDiscountOne_Click" OnClientClick="doTimerSync();">
		                                                            <i class="fa fa-2x fa-angle-left text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>

                                    <div class="col-5 col-md-5">
                                        <span class="text-bold">Exclude</span>
                                        <asp:TextBox ID="txtExcludeDiscountSearch" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="ExcludeDiscountSearchList()" onsearch="ExcludeDiscountSearchList()" MaxLength="80"
                                            runat="server" placeholder="Search"></asp:TextBox>
                                        <asp:ListBox ID="lstExcludeDiscount" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="DiscountName" DataValueField="DiscountId"></asp:ListBox>
                                    </div>
                                </asp:Panel>

                                <asp:Panel ID="pnlDiscountToRevenue" runat="server" Visible="false">

                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <asp:Label ID="lblDiscountName" CssClass="lblStyle" runat="server" Text="Discount:"></asp:Label>
                                            <asp:DropDownList ID="ddlActiveDiscount" runat="server" CssClass="form-control form-control-sm"
                                                AutoPostBack="True" OnSelectedIndexChanged="ddlActiveDiscount_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <asp:Label ID="lblRevCenterGroup" Text="Revenue Center Groups" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <asp:Panel ID="pnlChild" runat="server" CssClass="row">
                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Include</span>
                                            <asp:TextBox ID="txtIncludeRevenueSearch" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="IncludeRevenueSearchList()" onsearch="IncludeRevenueSearchList()"
                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstIncludeRevenueGroup" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="GroupName" DataValueField="TerminalGroupID" SelectionMode="Multiple"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2 pt-3">
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddOne_Click">
		                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddAll_Click">
		                                                             <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAll_Click">
		                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOne_Click">
		                                                            <i class="fa fa-2x fa-angle-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Exclude</span>
                                            <asp:TextBox ID="txtNotIncludeRevenueSearch" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="NotIncludeRevenueSearchList()" onsearch="NotIncludeRevenueSearchList()" MaxLength="80"
                                                runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstExcludedRevenueGroup" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="GroupName" DataValueField="TerminalGroupID"></asp:ListBox>
                                        </div>
                                    </asp:Panel>
                                </asp:Panel>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                     
                        <div id="messagepopup" class="row form-group">
                            <div class="col-12 col-md-12">
                                <ig:WebDialogWindow ID="wdwMessagePopUp" runat="server" Height="200px" InitialLocation="Centered"
                                    Modal="True" Moveable="False" Width="400px">
                                    <Header CaptionText="Revenue Center Group Mapping" CssClass="popup-header bg-color">
                                        <CloseBox Visible="False"></CloseBox>
                                    </Header>
                                    <ContentPane>
                                        <Template>
                                            <div style="text-align: center;" align="left">
                                                <div class="grid" style="width: 100%; margin-top: 50px;">
                                                    <asp:Label ID="lblMessage" runat="server" Style="text-align: center;" Font-Bold="True"
                                                        Font-Size="Small" ClientIDMode="Static"></asp:Label>
                                                    <div align="center" style="margin-top: 20px;">
                                                        <asp:Button runat="server" ID="btnOk" CssClass="btn small okbtn" Text="OK" />
                                                    </div>
                                                </div>
                                            </div>
                                        </Template>
                                    </ContentPane>
                                </ig:WebDialogWindow>
                            </div>
                        </div>

                        <div class="row">
                            <div id="pnlBaseTerminalDetail" class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblMessageGroup" ForeColor="Red" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div id="pnlCommand" class="card-footer text-right">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField ID="hidID" runat="server" />
    </form>
</body>
</html>
