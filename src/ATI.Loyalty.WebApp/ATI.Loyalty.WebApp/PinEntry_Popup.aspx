<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PinEntry_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.PinEntry" %>   
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml"> 
<head runat="server">
    <title></title>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <script src="js/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">


        $(document).ready(function () {
            $("body").on("click", ".close", function (e) {
                Success();
            });
        });

        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^\d*$/ });
        });
        var _NewPin, _txtConfirmPin, _txtPin;
        var Reset = 0;
        function OldPinEntry() {
            try {
                Reset = 1;
                document.getElementById('DvUpdatePin').style.display = "block";
                _NewPin = document.getElementById('<%=txtNewPin.ClientID %>');
                _txtPin = document.getElementById('<%=txtPin.ClientID %>');
                _txtConfirmPin = document.getElementById('<%=txtConfirmPin.ClientID %>');
                document.getElementById('<%=txtNewPin.ClientID %>').disabled = true
                document.getElementById('<%=txtConfirmPin.ClientID %>').disabled = true
                document.getElementById('<%=txtPin.ClientID %>').focus();
            }
            catch (e) {
            }
        }

        function NewPinEntry() {
            try {
                document.getElementById('DvUpdatePin').style.display = "none";
                _NewPin = document.getElementById('<%=txtNewPin.ClientID %>');
                //_txtPin = document.getElementById('<%=txtPin.ClientID %>');
                _txtConfirmPin = document.getElementById('<%=txtConfirmPin.ClientID %>');
                //document.getElementById('<%=txtNewPin.ClientID %>').disabled = true
                document.getElementById('<%=txtConfirmPin.ClientID %>').disabled = true
                document.getElementById('<%=txtNewPin.ClientID %>').focus();
            }
            catch (e) {
            }
        }

        function OldPinEntryInPostback() {
            Reset = 1;
            // document.getElementById('DvUpdatePin').style.display = "block";
            _NewPin = document.getElementById('txtNewPin');
            //_txtPin = document.getElementById('txtPin');
            _txtConfirmPin = document.getElementById('txtConfirmPin');

        }

        function DisplayStatus(VarMsg) {
            document.getElementById('mask').style.display = "none";
            document.getElementById('dvPin').style.display = "none";
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:150px!important')
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = 5 * 1000;
            document.getElementById("<%=lblstatusOverlay.ClientID%>").innerText = VarMsg;
            remainderTimer = setTimeout("Success()", miliExpTime);
        }

        function Success() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        function Cancel() {
            $("#ctl00_ifModalContent", window.parent.document).attr('style', 'min-height:150px!important;height:297px!important')
            parent.hideModalPopup('lgCommonModalPopup1');
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        function checkIt(ctrl) {
            if (Reset == 1)
                _txtPin = document.getElementById('<%=txtPin.ClientID %>');

            _NewPin = document.getElementById('<%=txtNewPin.ClientID %>');
            _txtConfirmPin = document.getElementById('<%=txtConfirmPin.ClientID %>');


            if (document.getElementById(ctrl.id).value.length > 0 && document.getElementById(ctrl.id).value.length == 4) {
                if (Reset == 1 && ctrl.id.indexOf("txtPin") !== -1) {
                    if (document.getElementById('<%=txtNewPin.ClientID %>').value.length < 4) {
                        document.getElementById('<%=txtNewPin.ClientID %>').disabled = false;
                        document.getElementById('<%=txtNewPin.ClientID %>').focus();
                    }
                }
                else if (ctrl.id.indexOf("txtNewPin") !== -1) {
                    if (document.getElementById('<%=txtConfirmPin.ClientID %>').value.length < 4) {
                        document.getElementById('<%=txtConfirmPin.ClientID %>').disabled = false;
                        document.getElementById('<%=txtConfirmPin.ClientID %>').focus();
                    }
                }
                else if (ctrl.id.indexOf("txtConfirmPin") !== -1) {
                    document.getElementById('<%=Btnchangepwd.ClientID %>').disabled = false;
                    document.getElementById('<%=Btnchangepwd.ClientID %>').focus();
                }

            }
            if (Reset == 1) {
                if (_NewPin.value.length < 4 || _txtConfirmPin.value.length < 4 || _txtPin.value.length < 4) {
                    document.getElementById('<%=Btnchangepwd.ClientID %>').disabled = true;
                }
                else {
                    document.getElementById('<%=Btnchangepwd.ClientID %>').disabled = false;
                    document.getElementById('<%=Btnchangepwd.ClientID %>').focus();
                }
            }
            else if (_NewPin.value.length < 4 || _txtConfirmPin.value.length < 4) {
                document.getElementById('<%=Btnchangepwd.ClientID %>').disabled = true;
            }
            else {
                document.getElementById('<%=Btnchangepwd.ClientID %>').disabled = false;
                document.getElementById('<%=Btnchangepwd.ClientID %>').focus();
            }



        }
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <div id="mask">
        </div>
       
        <div class="" id="tbstatus" style="display: none;">
            <div class="row form-group mt-4">
                <div class="col col-md text-center">
                    <asp:Label ID="lblstatusOverlay" Font-Bold="true" runat="server"></asp:Label>
                </div>
            </div>

            <div class="row form-group p-3">
                <div class="col col-md text-center">
                    <asp:Button ID="btnStatusOk"  OnClientClick="Cancel();" runat="server" Text="OK" CssClass="btn btn-sm btn-info" Width="60px"/>
                </div>
            </div>
        </div>
       
        <div id="dvPin">
            <div class="modal-body">
                <div class="row form-group" id="DvUpdatePin" style="display: none">
                    <div class="col col-md">
                        <span>Old PIN</span>
                        <asp:TextBox TextMode="Password" runat="server" CssClass="numeric form-control form-control-sm" onKeyUp="checkIt(this)" ID="txtPin" />
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                        <span>New PIN</span>
                        <asp:TextBox runat="server" TextMode="Password" ID="txtNewPin" CssClass="numeric form-control form-control-sm" onKeyUp="checkIt(this)" />
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                       <span> Verify PIN</span>
                        <asp:TextBox ID="txtConfirmPin" TextMode="Password" runat="server" CssClass="numeric form-control form-control-sm" onKeyUp="checkIt(this)" />
                    </div>
                </div>

                <div class="row" id="loginerror">
                    <div class="col col-md text-center">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="modal-footer text-right">
                <asp:Button ID="BtnCancel" runat="server" Text="Cancel" OnClientClick="Cancel();"
                    CssClass="btn btn-sm btn-secondary" />
                <asp:Button ID="Btnchangepwd" runat="server" Text="Submit" Enabled="false" CssClass="btn btn-sm btn-info"
                    OnClick="Btnchangepwd_Click" />
            </div>
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>
</body>
</html>
