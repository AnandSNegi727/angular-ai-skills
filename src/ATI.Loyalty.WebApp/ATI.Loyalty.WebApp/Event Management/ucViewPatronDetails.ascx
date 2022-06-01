<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucViewPatronDetails.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucViewPatronDetails" %>


<asp:Panel ID="pnlAddedGuest" runat="server">

    <div class="row">
        <div class="form-group col-3 col-md-3">
             <asp:TextBox ID="txtUniversalid" OnTextChanged="txtUniversalid_OnTextChanged" AutoPostBack="True" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
        </div>
        <div class="form-group col-3 col-md-3">
            <asp:TextBox ID="txtPlayerName" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
              <asp:TextBox ID="txtPlayerId" Visible="False" Style="width: 0px; margin-left: 0px;" runat="server"></asp:TextBox>
        </div>
        <div class="form-group col-1 col-md-1 mt-3">
            <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-tool bg-danger" ToolTip="Delete" OnClick="btnDelete_Click">
                                            <i class="fa fa-trash"></i>     
            </asp:LinkButton>
        </div>
        <div class="form-group col-5 col-md-5 text-center">
                <asp:Label runat="server" ID="lblerror" ForeColor="Red"></asp:Label>
        </div>
    </div>
    <asp:PlaceHolder ID="phAddGuests" runat="server">
        <asp:Table ID="tblAddGuests" runat="server" CssClass="table table-head-fixed text-nowrap">
        </asp:Table>
    </asp:PlaceHolder>
</asp:Panel>

