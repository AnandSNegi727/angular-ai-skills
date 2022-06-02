<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="EditCorporateReward_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.EditCorporateReward_Popup" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!--Model window script-->
    <script language="javascript" type="text/javascript">
        var foo;
        var height;
        var top;
        var width;
        var dialogWidth;
        //Called on Click of a Tab
     <%--   function LoadTabPage(TabIndex, tabId) {
            document.getElementById('<%=hdnTabOrder.ClientID%>').value = TabIndex;
            document.getElementById('<%=hdnTabName.ClientID%>').value = tabId;
            document.getElementById('<%=lnkTabPage.ClientID%>').click();
        }--%>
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

        //Add Operator Pop Up Opens
        function LaunchAddOperator() {
            launchDialogBox('#dialogBox', 'AddOperator.aspx?Child=0', 'Add Operator', 1);
        }

        function LaunchPlayerSearch() {
            launchDialogBox('#dialogBox', 'CorporateRewardPlayerSearch.aspx?Child=0', 'Player Search', 1);
            $("#dialogBox").css("width", "717px");
        }

        function LaunchPlayerAssign() {
            launchDialogBox('#dialogBox', 'PlayerAssignmentPopUp.aspx?Child=0', 'Player Assignment', 1);
            height = $("#dialogBox").height();
            width = $("#dialogFooter").height();
            dialogWidth = $("#dialogBox").width();

            $("#dialogBox").css("height", "234px");
            $("#dialogBox").css("top", "0px");
            $("#dialogFooter").css("height", "200px");
            $("#dialogBox").css("width", "550px");
            foo = true;
        }


        function LaunchBrowseFile() {
            $("#dialog1").css("width", "32%");
            $("#dialog1").css("height", "20%");
            $(".popup-content-page").css("width", "98%");
            $(".popup-content-page").css("height", "73%");
            launchWindow('#dialog1', 'BrowseFile.aspx?Child=0&Parent=CorporateReward', 'Browse File', 1);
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
                $("#dialogBox").css("width", dialogWidth);
                $("#dialogFooter").css("height", width);
                $("#dialogBox").css('top', (winH + 180) / 2 - height);
                foo = false;
            }

        }

        function CloseBrowse() {
            CloseDialog1();
            dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
            LoadTabPage(2, 'ctl00_ContentPlaceHolder1_dvPlayerAssignment')
        }

        function HideDialog1() {
            CloseDialog1();
            dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function corporateRewardLandingPage() {
            document.getElementById('ctl00_ContentPlaceHolder1_Headertag').click();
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

    <div id="progressBar" style="display: none; background-color: gray; top: 142px; z-index: 500; opacity: 0.9; text-align: center; position: absolute;">
        <table style="width: 100%; margin-top: 45%">
            <tr>
                <td id="progressText"></td>
            </tr>
        </table>
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <a id="Headertag" runat="server" class="card-title">Edit Reward</a>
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
                                            <asp:LinkButton ID="lnkCompanyInfo" runat="server" CssClass="nav-link active" Text="Company Info" OnClick="lnkTabPage_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="lnkPlayerAssignment" runat="server" CssClass="nav-link" Text="Player Assignment" OnClick="lnkTabPage_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="lnkBalanceRundown" runat="server" CssClass="nav-link" Text="Balance Rundown" OnClick="lnkTabPage_Click" />
                                        </li>
                                         <li class="nav-item">
                                            <asp:LinkButton ID="lnkRewardMatrix" runat="server" CssClass="nav-link" Text="Reward Matrix" OnClick="lnkTabPage_Click" />
                                        </li>
                                    </ul>
                                </div>
                                
                                <div class="card-body" style="min-height: 500px;">

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <asp:UpdatePanel ID="updTransportManagement" runat="server">
                                                <ContentTemplate>
                                                    <iframe id="ifrContent" scrolling="no" runat="server" frameborder="0" style="height: 700px; width: 100%; border: 0"></iframe>
                                                </ContentTemplate>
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

    <div>
        <a id="idProgressShow" style="display: none;" onclick="doTimerSync();"></a>
        <a id="idStopTimer" style="display: none;" onclick="dvProgressHide();"></a>
        <a id="idRefreshAgreement" cssclass="displayNone" onclick="LoadTabPage(1,'ctl00_ContentPlaceHolder1_dvCompanyInfo');"></a>
        <a id="idPlayerAssignment" cssclass="displayNone" onclick="LoadTabPage(2,'ctl00_ContentPlaceHolder1_dvPlayerAssignment');"></a>
        <a id="idRundownBalances" cssclass="displayNone" onclick="LoadTabPage(3,'ctl00_ContentPlaceHolder1_dvBalanceRundown');"></a>
        <a id="idRewardMatrix" cssclass="displayNone" onclick="LoadTabPage(4,'ctl00_ContentPlaceHolder1_dvRewardMatrix');"></a>
        <a id="idHideDialogBox" cssclass="displayNone" onclick="HideDialogBox();"></a>
        <a id="idBrowseFile" cssclass="displayNone" onclick="LaunchBrowseFile();"></a>
        <a id="idHideDialog1" cssclass="displayNone" onclick="HideDialog1();"></a>
        <a id="idAddFile" cssclass="displayNone" onclick="LaunchPlayerSearch();"></a>
        <a id="idRefreshCorporateRewards" cssclass="displayNone" onclick="corporateRewardLandingPage();"></a>
        <a id="idSearchPlayer" cssclass="displayNone" onclick="LaunchPlayerAssign();"></a>
        <a id="idViewPlayer" cssclass="displayNone" onclick="LaunchPlayerAssign();"></a>
        <asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
        <asp:HiddenField ID="hdnTabName" Value="0" runat="server" />
        <asp:HiddenField ID="hdnOperatorId" Value="0" runat="server" />
    </div>
</asp:Content>
