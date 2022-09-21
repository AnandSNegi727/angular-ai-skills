<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ConfigurationOffers.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ConfigurationOffers" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>

<asp:Content ID="ConfigTiersSlice" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <asp:HiddenField ID="hdnPrivateDelete" runat="server" />
    <asp:HiddenField ID="hdnNonPrivateDelPermission" runat="server" />       
     <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            //$('.ig-dialog .ig_Header').addClass('bg-color');
        })

        function LaunchAuthenticatoinPopUp(title) {
            $("#divAuthenticationPopup .modal-title").html(title);
            $("#divAuthenticationPopup").modal({ backdrop: 'static', keyboard: false });
        }

        
        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        

        function reloadConfigOffer() {
            window.location.reload();
        }

        function wdgOffer_RowSelectionChanged(webDataGrid, evntArgs) {
            
            var column = evntArgs.getSelectedRows().getItem(0).get_cell(5).get_element().innerText;
            var objPermission = $('#<%=hdnPrivateDelete.ClientID %>').val(); 
            var objNonPrivatePermission = $('#<%=hdnNonPrivateDelPermission.ClientID %>').val();

            if (column.toUpperCase() == "Y" && objPermission.toUpperCase() == "N") {
                $('#<%=btnVoidOffer.ClientID%>').prop('disabled', true);
            }
            else if (column.toUpperCase() == "N" && objNonPrivatePermission.toUpperCase() == "N")
            {
                $('#<%=btnVoidOffer.ClientID%>').prop('disabled', true);
            }
            else { $('#<%=btnVoidOffer.ClientID%>').prop('disabled', false); }
        }


    </script>

    <style type="text/css">
        .dialog_window {
            border: none;
        }

        .dialog_title {
            text-transform: uppercase;
            height: 58px;
            background-color: white;
        }

        .cancel_title {
            text-transform: uppercase;
            height: 30px;
            background-color: #17a2b8 !important;
        }

        .dialog_caption {
            font-size: 16px;
            font-weight: bold;
            color: black;
            margin-left: 8px;
        }

        .cancel_caption {
            font-size: 16px;
            font-weight: bold;
            color: white;
            margin-left: 8px;
        }

        .dialog_content {
            border: none;
            padding: 18px;
            text-align: center !important;
        }

        .message {
            font-size: 15px;
        }

        .dialog_buttons {
            margin-top: 32px;
            position: absolute;
            text-align: center;
            float: left;
            margin-left: 150px;
        }

        .dialog_button {
            float: right;
            background: none;
            border: none;
            font-weight: bold;
        }
        
        .dialog_button:hover {
                color: skyblue;
                border: none;
        }
    </style>

    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("MANAGE_OFFERS") %> </h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row col col-md">
                        <ul class="nav nav-pills p-2">
                            <li class="nav-item">
                                <asp:LinkButton ID="btnViewActiveOffers" runat="server" OnClick="imgBtn_OnClick" CssClass="nav-link active" Text="View Active Offers" ToolTip="View Active Offers" />
                            </li>
                            <li class="nav-item">
                                <asp:LinkButton ID="btnTerminalGroupMapping" runat="server" OnClick="imgBtn_OnClick" CssClass="nav-link" Text="Revenue Center Group Mapping" ToolTip="Revenue Center Group Mapping" />
                            </li>
                        </ul>
                    </div>
                    <div class="row">
                        <div class="main-content">
                            <asp:Panel ID="pnlOffer" runat="server" Height="560" CssClass="p-1">
                                <%-- <div class="GoLeft">
                                    <strong>View Active Offers</strong>
                                </div>--%>
                                <ig:WebDataGrid ID="wdgOffer" runat="server" Width="100%" Height="548px" Border="0"
                                    CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="OfferId" OnDataFiltering="wdgOffer_DataFiltering"
                                    key="offerid" AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True" EnableAjax="false">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="OfferName" Key="OfferName" Width="26%">
                                            <Header Text="<%$Resources:OFFER_HEADER %>"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferCode" Key="OfferCode" Width="14%">
                                            <Header Text="<%$Resources:OFFERCODE_HEADER %>"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="OfferTypeName" Key="OfferTypeName" Width="20%">
                                            <Header Text="<%$Resources:OFFERTYPE_HEADER %>"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="AvailableStartDate" Key="AvailableStartDate" DataFormatString="{0:MM/dd/yyyy}" Width="20%">
                                            <Header Text="<%$Resources:FROM_HEADER %>"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="AvailableEndDate" Key="AvailableEndDate" DataFormatString="{0:MM/dd/yyyy}"
                                            Width="20%">
                                            <Header Text="<%$Resources:TO_HEADER %>"></Header>
                                        </ig:BoundDataField>
                                         <ig:TemplateDataField Key="IsPrivate" Width="10%">
                                            <Header Text="<%$Resources:PRIVATE_COLUMN_HEADER %>"></Header>
                                            <ItemTemplate>   
                                                <asp:Label runat="server" ID="lblPrivate" Text='<%#Eval("IsPrivate").ToString()=="True" ? "Y" : "N"%>'></asp:Label>                                                                                        
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Paging PageSize="15" QuickPages="2">
                                        </ig:Paging>
                                        <ig:Filtering EnableInheritance="True">
                                        </ig:Filtering>
                                        <ig:Selection CellClickAction="Row" RowSelectType="Single" Enabled="True">
                                            <SelectionClientEvents RowSelectionChanged="wdgOffer_RowSelectionChanged" />
                                        </ig:Selection>
                                    </Behaviors>
                                </ig:WebDataGrid>
                            </asp:Panel>

                            <div>
                                <ig:WebDialogWindow ID="wdwOfferRestrition" runat="server" Height="300px" Modal="True"
                                    Width="400px" WindowState="Hidden" InitialLocation="Centered">
                                    <ContentPane CssClass="dialog_content">
                                        <Template>
                                            <div style="width: 380px">
                                                <div id="leftColumn" style="float: left; width: 175px;">
                                                    <div style="clear: both; width: 100%; text-align: center; font-weight: bold">
                                                        <%= Localize("RESTRICTIONS") %>
                                                    </div>
                                                    <div style="clear: both; height: 20px">
                                                    </div>
                                                    <div style="clear: both; width: 100%">
                                                        <asp:Label ID="lblDetail" runat="server"></asp:Label>
                                                    </div>
                                                </div>
                                                <div id="rightColumn" style="float: right; width: 150px;">
                                                    <div style="clear: both; width: 100%; text-align: center; font-weight: bold">
                                                        <%= Localize("DESCRIPTIONS") %>
                                                    </div>
                                                    <div style="clear: both; height: 20px">
                                                    </div>
                                                    <div style="clear: both; width: 100%">
                                                        <asp:Label ID="lblDescription" runat="server" Text="My Description"></asp:Label>
                                                    </div>
                                                </div>
                                                <div style="clear: both">
                                                </div>
                                                <!-- Catches the shorter column up -->
                                            </div>
                                        </Template>
                                    </ContentPane>
                                    <Header CaptionText="Restriction">
                                    </Header>
                                    <AutoPostBackFlags WindowStateChange="On" />
                                </ig:WebDialogWindow>
                                <div class="ig-dialog">
                                    <ig:WebDialogWindow ID="wdwOfferDetail" runat="server" Height="380px" Modal="True"
                                        Width="600px" WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                         <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone"
                                                                            BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                            BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone"
                                                                            BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                            HeaderCornerRightCssClass="cancel_title" />
             
                                        <ContentPane>
                                            <Template>
                                                <table border="0" cellpadding="5" cellspacing="5" width="560px" style="margin: 5px;">
                                                    <tr>
                                                        <td colspan="4">
                                                            <asp:Label ID="lblOfferDetail" Text="Offer Details" Style="font-weight: bold" runat="server"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td width="20%">
                                                            <asp:Label ID="lblOfferName" Text="Offer Name" runat="server"></asp:Label>
                                                        </td>
                                                        <td width="30%">
                                                            <input type="text" value="<% =Offer[0] %>" readonly="readonly" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="Label14" Text="Status" runat="server"></asp:Label>
                                                        </td>
                                                        <td width="30%">
                                                            <input type="text" value="<% =Offer[9] %>" readonly="readonly" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblstartDate" Text="Offer Start Date" runat="server"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <input type="text" value="<% =Offer[3] %>" readonly="readonly" />
                                                        </td>
                                                        <td width="20%">
                                                            <asp:Label ID="lblExpiration" Text="Expiration" runat="server"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <input type="text" value="<% =Offer[7] %>" readonly="readonly" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <%-- <td>
                                            <asp:Label ID="lblissueamount" Text="Issued Amount" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtIssuedAmoutnew" ReadOnly="true" runat="server"></asp:TextBox>
                                        </td>--%>
                                                        <td>
                                                            <asp:Label ID="lblAvailableAmount" Text="Available Amount" runat="server"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtAvailableAmountnew" ReadOnly="true" runat="server"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblUserID" Text="User ID" runat="server"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <input type="text" value="<% =Offer[10] %>" readonly="readonly" />
                                                        </td>
                                                    </tr>

                                                    <tr runat="server" id="trPrivate">
                                                        <td>
                                                            <asp:Label  ID="lblPrivate" Text="Private" runat="server"></asp:Label>
                                                        </td>
                                                        <td>                                                            
                                                            <asp:TextBox ID="txtPrivate" ReadOnly="true" runat="server"></asp:TextBox>
                                                        </td>
                                                        
                                                    </tr>

                                                    <%--<tr>
                                      <td>
                                            <asp:Label ID="lblQuantity" Text="Quantity" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <input type="text" value="<% =Offer[4] %>" readonly="readonly" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblRedeemedDate" Text="Redeemed Date" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <input type="text" value="<% =Offer[11] %>" readonly="readonly" />
                                        </td>
                                    </tr>--%>
                                                    <%--<tr>
                                        <td>
                                            <asp:Label ID="lblredeemedAmount" Text=" Redeemed Amount" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtRedeemedAmoutnew" ReadOnly="true" runat="server"></asp:TextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblVoidedDate" Text="Voided Date" runat="server"></asp:Label>
                                        </td>
                                        <td>
                                            <input type="text" value="<% =Offer[12] %>" readonly="readonly" />
                                        </td>
                                    </tr>--%>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="Label2" Text="Property" runat="server"></asp:Label>
                                                        </td>
                                                        <td colspan="3">
                                                            <textarea cols="51" rows="5" style="width: 420px;" readonly="readonly"><% =Offer[18] %></textarea>
                                                        </td>
                                                    </tr>
                                                    <%-- <tr>
                                    <td>
                                        <asp:Label ID="lblProperty" Text="Property" runat="server"></asp:Label>
                                    </td>
                                    <td colspan="3">
                                        <asp:ListBox ID="lstProperty" Width="320px" runat="server"></asp:ListBox>
                                    </td>
                                </tr>--%>

                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblMemo" Text="Memo" runat="server"></asp:Label>
                                                        </td>
                                                        <td colspan="3">
                                                            <textarea cols="51" rows="5" style="width: 420px;" readonly="readonly"><% =Offer[13] %></textarea>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </Template>
                                        </ContentPane>
                                        <Header CaptionText="Offer Detail" CaptionTextCssClass="dialog_caption">
                                        </Header>
                                        <AutoPostBackFlags WindowStateChange="On" />
                                    </ig:WebDialogWindow>
                                </div>
                                <div id="divAuthenticationPopup" class="modal fade">
                                    <div class="modal-dialog">
                                        <div class="modal-content">
                                            <div class="modal-header bg-info">
                                                <h4 class="modal-title"><%= Localize("AUTHORIZATION") %></h4>
                                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                    <span aria-hidden="true">&times;</span>
                                                </button>
                                            </div>
                                            <asp:UpdatePanel runat="server" ID="updPnl">
                                                <ContentTemplate>
                                                    <div class="modal-body">
                                                        <asp:Panel ID="pnlPopupValidation" runat="server" CssClass="grid">
                                                            <asp:Panel runat="server" ID="ValidatePasswordPanel">
                                                                <div class="row form-group">
                                                                    <div class="col-6 col-md-6">
                                                                        <span>Password</span><asp:Label ID="PasswordRequired" runat="server" ForeColor="Red">*</asp:Label>
                                                                        <asp:TextBox ID="TxtAuthorisationPwd" runat="server" CssClass="form-control form-control-sm" TextMode="Password"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </asp:Panel>

                                                            <asp:Panel runat="server" ID="ValidateReasonPanel">
                                                                <div class="row form-group">
                                                                    <div class="col-6 col-md-6">
                                                                        <span>Reason</span><asp:Label ID="ReasonRequired" runat="server" ForeColor="Red">*</asp:Label>
                                                                        <asp:DropDownList ID="ddlReason" runat="server" CssClass="form-control form-control-sm" DataTextField="Reason"
                                                                            DataValueField="ID">
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                            </asp:Panel>

                                                            <asp:Panel runat="server" ID="ValidateCommentPanel">
                                                                <div class="row form-group">
                                                                    <div class="col-6 col-md-6">
                                                                        <span>Comment</span><asp:Label ID="CommentRequired" runat="server" ForeColor="Red">*</asp:Label>
                                                                        <asp:TextBox ID="TxtAuthComment" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                            </asp:Panel>

                                                            <div class="row form-group">
                                                                <div class="col-12 col-md-12 text-center">
                                                                    <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                                                </div>
                                                            </div>
                                                        </asp:Panel>

                                                        <asp:Panel ID="pnlPopupMessage" runat="server" CssClass="row">
                                                            <div class="form-group col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblPopupMessage" runat="server"></asp:Label>
                                                            </div>
                                                        </asp:Panel>
                                                    </div>

                                                    <div class="modal-footer">
                                                        <div class="row pt-2">
                                                            <div class="col-12">
                                                                <asp:Button ID="btnPopupCancel" CssClass="btn btn-sm btn-secondary" runat="server" OnClientClick = "reloadConfigOffer();" Text="Cancel" />
                                                                <asp:Button ID="btnPopupOK" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnPopupOK_Click" Text="Submit" />
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <asp:UpdateProgress ID="updateProgress" runat="server">
                                                        <ProgressTemplate>
                                                            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                                                <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                                            </div>
                                                        </ProgressTemplate>
                                                    </asp:UpdateProgress>

                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <asp:HiddenField runat="server" ID="hdnAction" Value="0" />
                        </div>
                    </div>
                </div>

                <div class="card-footer text-right">
                    <asp:Button ID="btnViewOfferDetail" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnViewOfferDetail_Click" Text="View Offer Details" />
                    <asp:Button ID="btnVoidOffer" CssClass="btn btn-sm btn-danger" runat="server" OnClick="btnVoidOffer_Click" Text="Delete Offer" />

                </div>
            </div>
        </div>
    </div>



</asp:Content>
