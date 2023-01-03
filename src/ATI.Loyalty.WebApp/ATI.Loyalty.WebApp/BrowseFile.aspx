<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BrowseFile.aspx.cs" Inherits="ATI.Loyalty.WebApp.BrowseFile" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <title>Browse File</title>
    <script type="text/javascript">

        function CallPopUp(Title) {
            switch (Title) {
                case 'TOUR':
                    parent.showModelPopup('View Schedule', 'ViewTourDetails.aspx?Child=0', '', '', '', '550px');
                    break;
                case 'CORPORATEREWARD':
                    parent.CloseBrowse();
                    break;
            }
        }

        //Set visibility of progress bar to Block
        function doBrowseTimerSync() {
            document.getElementById('dvBrowseProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvBrowseProgressHide() {
            document.getElementById('dvBrowseProgress').style.display = "none";
        }
        function HidePopUp() {
            parent.hideModalPopup('lgCommonModalPopup1');

        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

    <div id="dvBrowseProgress" style="position: absolute; top: 50%; left: 50%; width: 127px;
        height: auto; z-index: 500; display: none;">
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

    <div id="browseprogressBar" style="display: none; background-color: gray; top: 142px;
        z-index: 500; opacity: 0.9; text-align: center; position: absolute;">
        <table style="width: 100%; margin-top: 45%">
            <tr>
                <td id="progressText">
                </td>
            </tr>
        </table>
    </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <asp:FileUpload ID="FileuploadPlayer" Style="width: 95%; margin-left: 10px; margin-top: 5px;" runat="server"></asp:FileUpload>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center">
                                <a id="idBrowseProgressShow" style="display: none;" onclick="doBrowseTimerSync();"></a><a id="idBrowseStopTimer" style="display: none;" onclick="dvBrowseProgressHide();"></a>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center">
                                <asp:Label ID="lblError" ForeColor="Red" runat="server"></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="card-footer text-right">
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"
                            OnClick="btnCancel_Click" />
                        <asp:Button ID="btnOK" runat="server" Text="OK" OnClientClick="doBrowseTimerSync();"
                            CssClass="btn btn-sm btn-info GoRight" OnClick="btnOK_Click1" />
                    </div>
                </div>
            </div>
        </div>

    </form>
</body>
</html>
