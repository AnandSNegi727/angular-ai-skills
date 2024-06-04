<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="Discounts.aspx.cs" Inherits="ATI.Loyalty.WebApp.Discount" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!--Model window script-->
    <script language="javascript" type="text/javascript">
        var foo;
        var height;
        var top;
        var width;
        //Called on Click of a Tab
        function LoadTabPage(TabIndex, tabId) {
            doTimerSync();
            document.getElementById('<%=hdnTabOrder.ClientID%>').value = TabIndex;
            document.getElementById('<%=hdnTabName.ClientID%>').value = tabId;
        }
        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        //Changing Tab Color on Click.
        function ChangeColor(tabId) {
            document.getElementById(tabId).className += ' ' + 'bg-color';
        }


        function HideDialogBox() {
            CloseDialogBox();
            dialogBox.style.display = 'None';
            parent.mask.style.display = 'None';
            if (foo) {
                var winH = $(window).height();
                var winW = $(window).width();

                //Set the popup window to center
                $("#dialogBox").css("height", height);
                $("#dialogFooter").css("height", width);
                $(id).css('top', (winH + 180) / 2 - height);
                foo = false;
            }

        }

        function CloseBrowse() {
            CloseDialog1();
            dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            LoadTabPage(2, 'ctl00_ContentPlaceHolder1_dvRevenueCentreGroupMapping')
        }

        function HideDialog1() {
            CloseDialog1();
            dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

    </script>

    <style type="text/css">
        .btnStyle {
            margin-top: 1% !important;
            margin-right: 1%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div id="dvProgress" style="position: absolute; top: 50%; left: 50%; width: 127px; height: auto; z-index: 500; display: none;">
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
                <div class="card-header">
                    <h3 class="card-title">Discounts</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnDiscount" runat="server" CssClass="nav-link" Text="Discounts" OnClick="lnkTabPage_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnRevenueCntr" runat="server" CssClass="nav-link" Text="Revenue Center Group Mapping" OnClick="lnkTabPage_Click" />
                                        </li>
                                    </ul>
                                </div>

                                <div class="card-body" style="min-height: 600px;">
                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <iframe id="ifrContent" scrolling="no" runat="server" frameborder="0" style="height: 700px; width: 100%; border: 0;"></iframe>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <a id="idProgressShow" style="display: none;" onclick="doTimerSync();"></a>
    <a id="idStopTimer" style="display: none;" onclick="dvProgressHide();"></a>
    <a id="idDiscount" class="displayNone" onclick="LoadTabPage(1,'ctl00_ContentPlaceHolder1_dvDiscountInfo');"></a>
    <a id="idRevenueCenter" class="displayNone" onclick="LoadTabPage(2,'ctl00_ContentPlaceHolder1_dvRevenueCentreGroupMapping');"></a>
    <a id="idHideDialogBox" class="displayNone" onclick="HideDialogBox();"></a>
    <a id="idHideDialog1" class="displayNone" onclick="HideDialog1();"></a>
    <a id="idAddFile" class="displayNone" onclick="LaunchPlayerSearch();"></a>
    <a id="idViewPlayer" class="displayNone" onclick="LaunchPlayerAssign();"></a>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

    <asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
    <asp:HiddenField ID="hdnTabName" Value="0" runat="server" />
    <asp:HiddenField ID="hdnOperatorId" Value="0" runat="server" />
</asp:Content>
