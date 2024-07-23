<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="TransportationManagement.aspx.cs" Inherits="ATI.Loyalty.WebApp.TransportationManagement" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .dlgTransport {
            position: fixed;
            margin-top: 50px;
            height: 550px;
            display: none;
            z-index: 9999;
            padding: 0px;
            border: 1px solid #e6e6e6;
            color: #000000;
            background-color: #e6e6e6;
            width: 600px;
        }

            .dlgTransport .popup-header {
                padding: 8px 5px;
                font-weight: bold;
            }

            .dlgTransport .popup-button {
                clear: both;
                text-align: right;
                margin-left: auto;
                margin-right: auto;
                margin-top: 20px;
                margin-bottom: 10px;
            }

            .dlgTransport .close-link {
                background: url(../images/imgWhiteX.png) no-repeat right center;
                display: block;
                text-decoration: none;
                width: 65px;
                color: #fff;
                font-weight: bold;
                font-size: 13px;
                float: right;
                height: 25px;
                line-height: 25px;
                margin-top: -3px;
            }

                .dlgTransport .close-link:hover {
                    text-decoration: underline;
                }

        .TabButton {
            width: 50px !important;
        }

        .windowdisassociated {
            height: 340px !important;
        }

        .popup-content-page-disassociated {
            height: 300px !important;
        }
    </style>
    <script language="javascript" type="text/javascript">
        //Called on Click of a Tab
        function LoadTabPageLocal(TabIndex, tabId) {
            document.getElementById('<%=hdnTabOrder.ClientID%>').value = TabIndex;
            document.getElementById('<%=hdnTabName.ClientID%>').value = tabId;
            document.getElementById('<%=lnkTabPage.ClientID%>').click();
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

        function LaunchSearchPlayer() {
            launchDialogBox('#dialogBox', 'ScheduleTourSearch.aspx?Child=0', 'Search', 1);
        }


        function LaunchBrowseFile() {

            $("#dialog1").css("width", "32%");
            $("#dialog1").css("height", "20%");
            $(".popup-content-page").css("width", "98%");
            $(".popup-content-page").css("height", "73%");
            launchWindow('#dialog1', 'BrowseFile.aspx?Child=0', 'Browse File', 1);
        }

        //Add Operator Pop Up Opens
        //function LaunchViewCarrier() {
        //    launchDialogBox('#dialogBox', 'AddCarrier.aspx?Child=0', 'View Carrier', 1);
        //}


        //View Schedule Pop Up Opens
        function LaunchViewSchedule() {
            launchDialogBox('#dialogBox', 'TourSearch.aspx?Child=0', 'Search Schedule', 1);
        }

        //Launch Tour Search
        function LaunchTourSearch() {
            launchDialogBox('#dialogBox', 'TourSearch.aspx?Child=0', 'Tour Search', 1);

        }

        function HideDialogBox() {
            CloseDialogBox();
            dialogBox.style.display = 'None';
            parent.mask.style.display = 'None';
        }

        function HideDialog1() {
            CloseDialog1();
            dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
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

    <asp:UpdatePanel ID="updTransportManagement" runat="server">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12 col-sm-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title">Transportation Management</h3>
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
                                        <div class="card-header" style="margin-top: 0">
                                            <div class="row form-group">
                                                <div class="col-10 col-md-10">
                                                    <ul class="nav nav-pills ml-auto p-2">
                                                        <li class="nav-item">
                                                            <asp:LinkButton ID="lnkSchedule" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link active" Text="Schedules" ToolTip="Schedules" />
                                                        </li>
                                                        <li class="nav-item">
                                                            <asp:LinkButton ID="lnkAgreement" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link" Text="Agreements" ToolTip="Agreements" />
                                                            <li class="nav-item">                                                                
                                                                <asp:LinkButton ID="lnkOperator" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link" Text="Operators" ToolTip="Operators" />
                                                            </li>
                                                            <li class="nav-item">                                                                
                                                                <asp:LinkButton ID="lnkCarrier" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link" Text="Carrier" ToolTip="Carrier" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="lnkReport" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link" Text="Reports" ToolTip="Reports" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="lnkProfitability" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link" Text="Profitability" ToolTip="Profitability" />
                                                            </li>
                                                            <li class="nav-item">
                                                                <asp:LinkButton ID="lnkAdministration" runat="server" OnClick="lnkTabPage_Click" CssClass="nav-link" Text="Administration" ToolTip="Administration" />
                                                            </li>
                                                    </ul>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="card-body">
                                            <iframe id="ifrContent" scrolling="no" runat="server" frameborder="0" style="height: 650px; width: 100%; border: 0"></iframe>
                                        </div>
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <a id="idProgressShow" style="display: none;" onclick="doTimerSync();"></a>
    <a id="idTourSearch" cssclass="displayNone" onclick="LaunchTourSearch();"></a>
    <a id="idStopTimer" style="display: none;" onclick="dvProgressHide();"></a>    
    <a id="idViewCarrier" cssclass="displayNone" onclick="LaunchViewCarrier();"></a>    
    <a id="idViewSchedule" cssclass="displayNone" onclick="LaunchViewSchedule();"></a>    
    <a id="idRefreshSchedule" cssclass="displayNone" onclick="LoadTabPageLocal(1,'ctl00_ContentPlaceHolder1_lnkSchedule');"></a>
    <a id="idRefreshOperator" cssclass="displayNone" onclick="LoadTabPageLocal(3,'ctl00_ContentPlaceHolder1_lnkOperator');"></a>
    <a id="idRefreshCarrier" cssclass="displayNone" onclick="LoadTabPageLocal(4,'ctl00_ContentPlaceHolder1_lnkCarrier');"></a>
    <a id="idRefreshAgreement" cssclass="displayNone" onclick="LoadTabPageLocal(2,'ctl00_ContentPlaceHolder1_lnkAgreement');"></a>
    <a id="idHideDialogBox" cssclass="displayNone" onclick="HideDialogBox();"></a>
    <a id="idHideDialog1" cssclass="displayNone" onclick="HideDialog1();"></a>
    <a id="idBrowseFile" cssclass="displayNone" onclick="LaunchBrowseFile();"></a>
    <a id="idAddFile" cssclass="displayNone" onclick="LaunchSearchPlayer();"></a>
    <a id="idRefreshProfitability" cssclass="displayNone" onclick="LoadTabPageLocal(6,'ctl00_ContentPlaceHolder1_lnkProfitability');"></a>

    <asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
    <asp:HiddenField ID="hdnTabName" Value="0" runat="server" />
    <asp:HiddenField ID="hdnOperatorId" Value="0" runat="server" />
    <div id="divAuthorize" class="window">
        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>
                <asp:LinkButton ID="lnkTabPage" Style="display: none;" OnClick="lnkTabPage_Click"
                    runat="server"></asp:LinkButton>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
