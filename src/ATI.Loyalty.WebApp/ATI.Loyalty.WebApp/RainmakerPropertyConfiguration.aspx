<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="RainmakerPropertyConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.RainmakerPropertyConfiguration" %>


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

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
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
            LoadTabPage(2, 'ctl00_ContentPlaceHolder1_dvRainmakerPropertyGroup')
        }

        function HideDialog1() {
            CloseDialog1();
            dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

    </script>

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
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="lnkRainMakr" runat="server" CssClass="nav-link active" Text="Rainmaker Properties" OnClick="lnkTabPage_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="lnkPrprtyGrp" runat="server" CssClass="nav-link" Text="Rainmaker Property Groups" OnClick="lnkTabPage_Click" />
                                        </li>
                                    </ul>
                                    <div class="card-tools p-3">
                                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                            <i class="fas fa-expand"></i>
                                        </button>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <contenttemplate>
                                                    <iframe id="ifrContent" scrolling="no" runat="server" frameborder="0" style="height: 585px; width: 100%; border: 0;"></iframe>
                                                </contenttemplate>
                                            </asp:UpdatePanel>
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
    <a id="idDiscount" class="displayNone" onclick="LoadTabPage(1,'ctl00_ContentPlaceHolder1_dvRainmakerPropertyInfo');"></a>
    <a id="idRevenueCenter" class="displayNone" onclick="LoadTabPage(2,'ctl00_ContentPlaceHolder1_dvRainmakerPropertyGroup');"></a>
    <a id="idHideDialogBox" class="displayNone" onclick="HideDialogBox();"></a>
    <a id="idHideDialog1" class="displayNone" onclick="HideDialog1();"></a>
    <a id="idAddFile" class="displayNone" onclick="LaunchPlayerSearch();"></a>
    <a id="idViewPlayer" class="displayNone" onclick="LaunchPlayerAssign();"></a>


    <asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
    <asp:HiddenField ID="hdnTabName" Value="0" runat="server" />
    <asp:HiddenField ID="hdnOperatorId" Value="0" runat="server" />
    <uc:message runat="server" id="CommonPopup" oncancel="CommonPopup_Cancel" visible="false" />

</asp:Content>
