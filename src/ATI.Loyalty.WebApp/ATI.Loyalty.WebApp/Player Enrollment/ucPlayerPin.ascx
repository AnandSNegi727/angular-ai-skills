<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucPlayerPin.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment.ucPlayerPin" %>
<style type="text/css">
    input[type=password]::-ms-reveal,
    input[type=password]::-ms-clear {
        display: none;
    }
</style>

<asp:Panel ID="pnlPIN" runat="server">
    <asp:HiddenField runat="server" ID="hdnPin" Value="" />
    <div class="row">
        <div class="col-4">
            <div class="form-group">
              <%--  <label>Enter PIN</label>--%>
                <asp:TextBox ID="txtEnterPIN" readonly="true" style="background-color:white !important;" onfocus="this.removeAttribute('readonly');" runat="server" MaxLength="4" AutoCompleteType="Disabled" CssClass="form-control form-control-sm" TextMode="Password" placeholder="Enter PIN"></asp:TextBox>
               
                </div>
        </div>
         <asp:HiddenField runat="server" ID="hdnPinAgain" Value="" />
        <div class="col-4">
            <div class="form-group">
               <%-- <label>Enter PIN Again</label>--%>
                <asp:TextBox ID="txtEnterPINAgain" runat="server" MaxLength="4" readonly="true" style="background-color:white !important;" onfocus="this.removeAttribute('readonly');" AutoCompleteType="Disabled" CssClass="form-control form-control-sm" TextMode="Password" placeholder="Enter PIN Again"></asp:TextBox>
            </div>
        </div>

        <div class="col-4">
            <asp:Button runat="server" ID="btnClearPIN" Text="Clear PIN" OnClientClick="ClearPin();return false;" CssClass="btn btn-sm btn-info" />
            <asp:Label ID="lblErrorMsg" runat="server" CssClass="error"></asp:Label>
            <asp:Label ID="lblRequired" runat="server" CssClass="error" Text="Required"></asp:Label>
        </div>

    </div>
</asp:Panel>

<script type="text/javascript" data-tag='EnrollmentScript'>
    $(document).ready(function () {
        $('#<%= txtEnterPINAgain.ClientID %>').focusout(function (e) {
            var string1 = document.getElementById('<%=txtEnterPIN.ClientID%>').value;
            var string2 = document.getElementById('<%=txtEnterPINAgain.ClientID%>').value;

            document.getElementById('<%=hdnPin.ClientID%>').value = $('#<%= txtEnterPIN.ClientID %>').val();
            document.getElementById('<%=hdnPinAgain.ClientID%>').value = $('#<%= txtEnterPINAgain.ClientID %>').val();

            if (string1 != string2) {
                document.getElementById('<%=lblErrorMsg.ClientID%>').innerText = "Pins Do Not Match";
            }
            else {
                document.getElementById('<%=lblErrorMsg.ClientID%>').innerText = "";
         }
        });
        $('#<%= txtEnterPIN.ClientID %>').focusout(function (e) {
            var PINText = $('#<%=txtEnterPIN.ClientID%>').val();
            if ($.trim(PINText).length < 4) {
                document.getElementById('<%=lblErrorMsg.ClientID%>').innerText = "The Pin must be 4 digit number.";
            }
            else if ($.trim(PINText).length == 0) {
                document.getElementById('<%=lblErrorMsg.ClientID%>').innerText = "";
            }
            else {
                document.getElementById('<%=lblErrorMsg.ClientID%>').innerText = "";
            }

            document.getElementById('<%=hdnPin.ClientID%>').value = $('#<%= txtEnterPIN.ClientID %>').val();
        });

        $('#<%= txtEnterPIN.ClientID %>').keyup(function (e) {
            var PINText = $('#<%=txtEnterPIN.ClientID%>').val();
            if ($.trim(PINText).length == 4) {
                $('#<%= txtEnterPINAgain.ClientID %>').focus();
            }
        });

        $("form :input").attr("autocomplete", "off");
    });

    function ClearPin() {
        document.getElementById('<%=txtEnterPIN.ClientID%>').value = '';
        document.getElementById('<%=txtEnterPINAgain.ClientID%>').value = '';
        document.getElementById('<%=hdnPin.ClientID%>').value = $('#<%= txtEnterPIN.ClientID %>').val();
        document.getElementById('<%=hdnPinAgain.ClientID%>').value = $('#<%= txtEnterPINAgain.ClientID %>').val();
    }
</script>
