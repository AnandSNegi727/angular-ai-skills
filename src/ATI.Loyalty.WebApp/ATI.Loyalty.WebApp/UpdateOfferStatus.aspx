<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="UpdateOfferStatus.aspx.cs" Inherits="ATI.Loyalty.WebApp.UpdateOfferStatus" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%= txtOfferBarcode.ClientID %>').keypress(function (e) {
                if (e.keyCode == 13) {
                    $('#<%= btnManuallyUpdateStatus.ClientID %>').click();
                }
            });
        });
    </script>


    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Update Offer Status by Barcode</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-4 col-md-4">
                            Select Update Status
                              <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm">
                                  <asp:ListItem Value="2" Text="Redeemed" Selected="True"></asp:ListItem>
                                  <asp:ListItem Value="3" Text="Voided"></asp:ListItem>
                              </asp:DropDownList>
                        </div>
                        <div class="col-4 col-md-4">
                            Set Updated Date
                             <div class="input-group date datePicker" id="updatedDate" data-target-input="nearest">
                                 <asp:TextBox ID="txtEndDate" class="form-control form-control-sm datetimepicker-input" runat="server" data-target="#updatedDate">
                                 </asp:TextBox>
                                 <div class="input-group-append" data-target="#updatedDate" data-toggle="datetimepicker">
                                     <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                 </div>
                             </div>



                        </div>
                        <div class="col-1 col-md-1 pt-3">
                            <asp:Button ID="btnstop" runat="server" Text="Start" CssClass="btn btn-sm btn-block btn-info mt-1" OnClick="btnstop_Click" />
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:Button ID="btnTabUpdateBarcodeScan" runat="server" CssClass="btn btn-block btn-info" Text="Update by Barcode Scan" OnClick="btnTab_Click" />
                        </div>
                        <div class="col col-md">
                            <asp:Button ID="btnTabUpdateFileUpload" runat="server" Text="Update by File Upload" CssClass="btn btn-block btn-outline-info" OnClick="btnTab_Click" />
                        </div>
                    </div>

                    <asp:Panel ID="pnlUpdateBarcodeScan" Visible="false" runat="server" DefaultButton="btnManuallyUpdateStatus">
                        <div class="row form-group">
                            <div class="col-4 col-md-4">
                                Scan or Enter Barcode
                                <asp:TextBox ID="txtOfferBarcode" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
                            </div>
                            <div class="col-4 col-md-4 text-center" id="dvUpdateStatus" runat="server">
                                Status:
                                <asp:Label ID="lblUpdateStatus" CssClass="form-control-sm" runat="server"></asp:Label>
                            </div>
                            <div class="col-2 col-md-2" id="dvBatchCount" runat="server">
                                Batch Count:
                                <asp:Label ID="lblBatchCount" runat="server"></asp:Label>
                            </div>
                            <div class="col-1 col-md-1 pt-3">
                                <asp:Button ID="btnUndo" runat="server" Text="Undo" CssClass="btn btn-sm btn-block btn-danger mt-1" OnClick="btnUndo_Click" />
                            </div>
                        </div>
                        <div class="row">
                            <div class="col col-md text-center">
                                <asp:Literal runat="server" ID="ltrMessage"></asp:Literal>
                            </div>
                        </div>

                        <asp:Button ID="btnManuallyUpdateStatus" runat="server" Text="Manually Update Status"
                            CssClass="btn small displayNone" Width="100%" OnClick="btnManuallyUpdateStatus_Click" />
                    </asp:Panel>

                    <asp:Panel ID="pnlUpdateFileUpload" Visible="false" runat="server">
                        <div class="row form-group">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblMessage" ForeColor="Red" runat="server"></asp:Label>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-3 col-md-3">
                                <strong>Browse to CSV</strong>
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                            </div>
                            <div class="col-4 col-md-4" id="dvUploadProcessing" runat="server">
                                <asp:Label ID="lblUploadProcessingStatus" runat="server" Text=""></asp:Label>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-2 col-md-2">
                                <asp:Button ID="btnProcessUpdates" runat="server" Text="Process Updates" CssClass="btn btn-sm btn-info" OnClick="btnProcessUpdates_Click" />
                            </div>
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>

    <div class="ig-dialog" style="height: 100px!important; width: 200px;">
        <ig:WebDialogWindow ID="wdwMessagePopUp" runat="server" Height="150px" InitialLocation="Centered"
            Modal="True" Moveable="False" Width="450px">
            <Header CaptionText="Update Status" CssClass="popup-header bg-color">
            </Header>
            <ContentPane>
                <Template>
                    <asp:HiddenField ID="hdnUploadDivShowingStatus" runat="server" />
                    <div style="margin-left: 25px; overflow: auto scroll; height: 150px;" align="left">
                        <table class="grid" style="width: 100%; margin-top: 5px;">
                            <tr>
                                <td>
                                    <span style="font-size: medium; margin-top: 10px;">Offer status of players are updated:</span><br />
                                    <br />
                                    <asp:Label ID="lbloffermsg" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td></td>
                            </tr>
                            <tr>
                                <td></td>
                            </tr>
                            <tr>
                                <td>
                                    <div align="center">
                                        <asp:Button runat="server" ID="btnOk" CssClass="btn btn-sm btn-info" Text="OK" OnClick="btnOk_Click" />
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </div>
                </Template>
            </ContentPane>
        </ig:WebDialogWindow>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
