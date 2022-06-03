<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdministrationTransport.aspx.cs" Inherits="ATI.Loyalty.WebApp.AdministrationTransport" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
   <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        function CallPopUp(Title) {
            switch (Title) {
                case 'ADDCARRIER':
                    parent.idAddCarrier.click();
                    break;
                case 'VIEWCARRIER':
                    parent.idViewCarrier.click();
                    break;
            }
        }
    </script>

    <script type="text/javascript">
        //Called on Click of a Tab

        $(document).ready(function () {
            LoadTabPage(1, 'dvTieredCommission');
        });

        function LoadTabPage(TabIndex, tabId) {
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

       
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="dvProgress" style="position: absolute; top: 50%; left: 50%; width: 127px; height: auto; z-index: 500; display: none;">
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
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
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <asp:UpdatePanel ID="updTransportManagement" runat="server">
                                <ContentTemplate>
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkTierdCmsn" runat="server" CssClass="nav-link active" Text="Tiered Commission" OnClick="lnkTabPage_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkltrTmplts" runat="server" CssClass="nav-link" Text="Letter Templates" OnClick="lnkTabPage_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkTpe" runat="server" CssClass="nav-link" Text="Type" OnClick="lnkTabPage_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="lnkLgo" runat="server" CssClass="nav-link" Text="Logo" OnClick="lnkTabPage_Click" />
                                                </li>
                                            </ul>
                                        </div>

                                        <div class="card-body">
                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <iframe id="ifrContent" scrolling="no" runat="server" frameborder="0" style="height: 600px; width: 100%; border: 0"></iframe>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" ForeColor="Red" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        
        <a id="idStopTimer" style="display: none;" onclick="dvProgressHide();"></a>

        <asp:HiddenField ID="hdnTabOrder" Value="0" runat="server" />
        <asp:HiddenField ID="hdnTabName" Value="0" runat="server" />

        <div id="divAuthorize" class="window">
            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <asp:LinkButton ID="lnkTabPage" Style="display: none;" OnClick="lnkTabPage_Click"
                        runat="server"></asp:LinkButton>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
