<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucMessage.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.MessageControls.ucMessage" %>

<script>
    function ShowModalWindow(key, title, body) {
        var hash = "#";
        var modalId = hash.concat(key);

        $(modalId + " .modal-title").html(title);
        $(modalId + " .modal-body").html(body);
        $(modalId).modal({ backdrop: 'static', keyboard: false });
    };

    function CallWarningCancelEvent() {
        document.getElementById("<%=btnCloseWarningModal.ClientID %>").click();
    };

    function CallSuccessCancelEvent() {
        document.getElementById("<%=btnCloseSuccessModal.ClientID %>").click();
    };

    function CallErrorCancelEvent() {
        document.getElementById("<%=btnCloseErrorModal.ClientID %>").click();
    };
</script>


<div class="bootstrap-iso">
    <!-- Warning Modal -->
    <div id="Warning" class="modal fade border-warning" role="dialog">
        <div class="modal-dialog modal-dialog-centered">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header alert-warning">
                    <h4 class="modal-title font-weight-bold"></h4>
                    <button type="button" class="close" data-dismiss="modal" onclick="CallWarningCancelEvent();">&times;</button>
                </div>

                <div class="modal-body">
                    <mark>Warning!</mark>
                </div>
                <div class="modal-footer justify-content-center">
                    <asp:Button CssClass="btn btn-warning h-auto" data-dismiss="modal" runat="server" UseSubmitBehavior="false" Text="Proceed" ID="btnWarningProceed" OnClick="btnWarningProceed_Click" />
                    <asp:Button runat="server" CssClass="btn btn-secondary h-auto" Text="Close" UseSubmitBehavior="false" ID="btnCloseWarningModal" data-dismiss="modal" OnClick="btnWarningCancel_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- Success Modal Popup -->

    <!-- Success Modal -->
    <div id="Success" class="modal fade border-info" role="dialog">
        <div class="modal-dialog modal-dialog-centered">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header alert-info">
                    <h4 class="modal-title font-weight-bold"></h4>
                    <button type="button" class="close" data-dismiss="modal" onclick="CallSuccessCancelEvent();">&times;</button>
                </div>

                <div class="modal-body">
                    <mark>Success!</mark>
                </div>
                <div class="modal-footer justify-content-center">
                    <asp:Button CssClass="btn btn-sm btn-info h-auto" data-dismiss="modal" UseSubmitBehavior="false" runat="server" Text="Proceed" ID="btnSuccessProceed" OnClick="btnSuccessProceed_Click" />
                    <asp:Button runat="server" CssClass="btn btn-sm btn-secondary h-auto" Text="Close" UseSubmitBehavior="false" ID="btnCloseSuccessModal" data-dismiss="modal" OnClick="btnSuccessCancel_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- Success Modal Popup -->

    <!-- Error Modal -->
    <div id="Error" class="modal fade border-danger" role="dialog">
        <div class="modal-dialog modal-dialog-centered">

            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header alert-danger">
                    <h4 class="modal-title font-weight-bold"></h4>
                    <button type="button" runat="server" id="btnCloseIcon" class="close" data-dismiss="modal" onclick="CallErrorCancelEvent();">&times;</button>
                </div>

                <div class="modal-body">
                    <mark>Success!</mark>
                </div>
                <div class="modal-footer justify-content-center">
                    <asp:Button CssClass="btn btn-danger h-auto" data-dismiss="modal" UseSubmitBehavior="false" runat="server" Text="Proceed" ID="btnErrorProceed" OnClick="btnErrorProceed_Click" />
                    <asp:Button runat="server" CssClass="btn btn-secondary h-auto" Text="Close" UseSubmitBehavior="false" ID="btnCloseErrorModal" data-dismiss="modal" OnClick="btnErrorCancel_Click" />
                </div>
            </div>
        </div>
    </div>
    <!-- Error Modal Popup -->
</div>


<div class="modal fade" id="dvSuccessCommonModalPopup">
    <div class="modal-dialog ">
        <div class="modal-content">
            <div id="dvCommonModalPopupHeader" class="modal-header bg-info">
                <h4 class="modal-title" id="modelTitle"></h4>
                <button type="button" class="close btnClose" data-dismiss="modal" aria-label="Close">
                    <span aria-hidden="true">&times;</span>
                </button>
            </div>
            <div id="dvModalContent" class="modalcontent"></div>
            <div class="modal-body text-center">
            </div>
            <div class="modal-footer">
                <button type="button" class="btnClose btn btn-secondary" data-dismiss="modal">Close</button>
            </div>
        </div>
    </div>
</div>
<script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>