<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigurePromoExpiration.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigurePromoExpiration" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .form-control {
            display: inline-block;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Configure Promo Expiration</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row">
                        <div class="col col-md text-left">
                            <span><b>Expiration Method</b></span>
                        </div>
                    </div>

                    <asp:Panel ID="pnlPBTExpiration" runat="server" CssClass="GoLeft WFull">

                        <div class="NewLine H10"></div>
                        <asp:Panel ID="pnlPromoExpiration" runat="server" CssClass="P4 M2" EnableViewState="true">
                        </asp:Panel>

                        <div class="row">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblMessage" runat="server" CssClass="error" Text=""></asp:Label>
                            </div>
                        </div>

                    </asp:Panel>
                </div>

                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                </asp:Panel>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
