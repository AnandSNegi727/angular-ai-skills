<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="OfferTerminalGroupMapping.aspx.cs" Inherits="ATI.Loyalty.WebApp.OfferTerminalGroupMapping" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.LayoutControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/Event Management/ucOfferSearch.ascx" TagPrefix="uc1" TagName="ucOfferSearch" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script language="javascript" type="text/javascript">

        function CancelPopup() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
        function CancelMessagePopup() {
            document.getElementById('messagepopup').style.display = 'None';
            CancelPopup();
            document.getElementById('<%=btnTerminalGroupMapping.ClientID%>').click();
        }
        function AutoClose() {
            setInterval(function () { CancelMessagePopup(); }, 5000);
        }

        function LaunchOfferSearchPopUp(title) {
            $("#divOfferSearch .modal-title").html(title);
            $("#divOfferSearch").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hdnofferid" runat="server" />

    <div id="divOfferSearch" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Offer Search</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlOfferSearchPopup">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                               <uc1:ucOfferSearch runat="server" ID="ucOfferSearch" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Offers - Revenue Center Group Mapping</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row">
                        <div class="col-12 col-md-12">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnViewActiveOffers" runat="server" OnClick="imgBtn_OnClick" CssClass="nav-link" Text="View Active Offers" ToolTip="View Active Offers" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTerminalGroupMapping" runat="server" OnClick="imgBtn_OnClick" CssClass="nav-link active" Text="Revenue Center Group Mapping" ToolTip="Revenue Center Group Mapping" />
                                        </li>
                                    </ul>
                                </div>

                                <div class="card-body">
                                    <div class="row form-group">
                                        <div class="col col-md pl-4">
                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="rblRevenueToOffers" runat="server" Text="Revenue Center Group to Offers" AutoPostBack="true" Checked="true" OnCheckedChanged="rblRevenueToOffers_CheckedChanged" />
                                            </div>
                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="rblOfferToRevenue" runat="server" Text="Offer to Revenue Center Group" AutoPostBack="true" OnCheckedChanged="rblOfferToRevenue_CheckedChanged" />
                                            </div>
                                        </div>
                                    </div>

                                    <div runat="server" id="maincontent">
                                        <asp:Panel ID="pnlRevenueToOffers" runat="server">

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblProp" runat="server" Text="Property :"></asp:Label>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:DropDownList ID="ddlPropertyRevenue" runat="server" Enabled="True" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="ddlPropertyRevenue_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblRevenue" runat="server" Text="Revenue Center Groups:"></asp:Label>
                                                </div>

                                                <div class="col-4 col-md-4">
                                                    <asp:DropDownList ID="ddlRevenueCenterGroup" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="ddlRevenueCenterGroup_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <asp:Panel ID="pnlNew" runat="server" CssClass="row">

                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="Label1" Text="Offer:" runat="server"></asp:Label>
                                                </div>

                                                <div class="col-4 col-md-4">
                                                    <asp:Panel ID="pnlInclude" runat="server" DefaultButton="btnIncludedSearch">
                                                        <asp:Label ID="Label6" Text="Include" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtIncludeOfferSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="press enter to filter"></asp:TextBox>
                                                        <asp:ImageButton ID="btnIncludedSearch" Style="display: none" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnIncludedSearch_Click" />

                                                        <asp:ListBox ID="lstOfferInclude" runat="server" CssClass="form-control form-control-sm border-top-0" DataTextField="OfferName" DataValueField="OfferMasterId" SelectionMode="Multiple" Style="height: 160px;"></asp:ListBox>
                                                    </asp:Panel>
                                                </div>
                                                <div class="col-1 text-center pt-3">
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnAddOfferOne" class="btn h-auto w-auto" OnClick="btnAddOfferOne_Click">
                                                            <i class="fas fa-2x fa-angle-right text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnAddOfferAll" class="btn h-auto w-auto" OnClick="btnAddOfferAll_Click">
                                                            <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnRemoveOfferAll" class="btn h-auto w-auto" OnClick="btnRemoveOfferAll_Click">
                                                            <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnRemoveOfferOne" class="btn h-auto w-auto" OnClick="btnRemoveOfferOne_Click ">
                                                            <i class="fas fa-2x fa-angle-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:Panel ID="pnlExclude" runat="server" DefaultButton="btnNotIncludedSearch">
                                                        <asp:Label ID="Label4" Text="Exclude" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtExcludeOfferSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="press enter to filter"></asp:TextBox>

                                                        <asp:ImageButton ID="btnNotIncludedSearch" Style="display: none;" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludedSearch_Click" />

                                                        <asp:ListBox ID="lstOfferExclude" runat="server" Style="height: 160px;" DataTextField="OfferName" DataValueField="OfferMasterId" SelectionMode="Multiple" CssClass="form-control form-control-sm border-top-0"></asp:ListBox>
                                                    </asp:Panel>
                                                </div>

                                            </asp:Panel>

                                        </asp:Panel>

                                        <asp:Panel ID="pnlOfferToRevenue" runat="server" Visible="false">
                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblProperty" runat="server" Text="Property :"></asp:Label>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:DropDownList ID="ddlProperty" runat="server" Enabled="True" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="lblOfferName" runat="server" Text="Offer:"></asp:Label>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:DropDownList ID="ddlOfferName" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="ddlOfferName_SelectedIndexChanged">
                                                    </asp:DropDownList>
                                                </div>
                                                <div class="col-2 col-md-2">
                                                    <asp:Button ID="btnOfferSearch" runat="server" Text="Search" CssClass="btn btn-sm btn-info" Enabled="false" OnClick="btnOfferSearch_Click" />
                                                </div>
                                            </div>

                                            <asp:Panel ID="Panel1" runat="server" CssClass="row">
                                                <div class="col-2 col-md-2">
                                                    <asp:Label ID="Label3" Text="Revenue Center Groups:" runat="server"></asp:Label>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:Label ID="Label5" Text="Include" runat="server"></asp:Label>
                                                    <asp:Panel ID="pnlIncludeRevenueSearch" runat="server" DefaultButton="btnIncludeRevenueSearch">
                                                        <asp:TextBox ID="txtIncludeRevenueSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" />
                                                        <asp:ImageButton ID="btnIncludeRevenueSearch" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnIncludeRevenueSearch_Click" Style="display: none;" />
                                                        <asp:ListBox ID="lstLocation2" runat="server" Style="height: 160px;" DataTextField="GroupName" DataValueField="TerminalGroupID" SelectionMode="Multiple" CssClass="form-control form-control-sm"></asp:ListBox>
                                                    </asp:Panel>
                                                </div>
                                                <div class="col-1 text-center pt-3">
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnAddOne" class="btn h-auto w-auto" OnClick="btnAddOne_Click">
                                                            <i class="fas fa-2x fa-angle-right text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnAddAll" class="btn h-auto w-auto" OnClick="btnAddAll_Click">
                                                            <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnRemoveAll" class="btn h-auto w-auto" OnClick="btnRemoveAll_Click">
                                                            <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                    <div class="row text-center">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnRemoveOne" class="btn h-auto w-auto" OnClick="btnRemoveOne_Click ">
                                                            <i class="fas fa-2x fa-angle-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="col-4 col-md-4">
                                                    <asp:Panel ID="pnlNotIncludeRevenueSearch" runat="server" DefaultButton="btnNotIncludeRevenueSearch">
                                                        <asp:Label ID="Label2" Text="Exclude" runat="server"></asp:Label>
                                                        <asp:TextBox ID="txtNotIncludeRevenueSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm"></asp:TextBox>
                                                        <asp:ImageButton ID="btnNotIncludeRevenueSearch" runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludeRevenueSearch_Click" Style="display: none;" />
                                                        <asp:ListBox ID="lstLocation1" runat="server" Style="height: 160px;" DataTextField="GroupName" DataValueField="TerminalGroupID" SelectionMode="Multiple" CssClass="form-control form-control-sm"></asp:ListBox>
                                                    </asp:Panel>
                                                </div>


                                            </asp:Panel>

                                        </asp:Panel>

                                        <asp:Panel ID="pnlBaseTerminalDetail" runat="server" CssClass="row">
                                            <div class="col col-md text-center">
                                                <asp:Label ID="lblMessageGroup" runat="server" CssClass="error" Visible="false" Text="Error Message"></asp:Label>
                                            </div>
                                        </asp:Panel>

                                        <asp:HiddenField ID="hidID" runat="server" />
                                        <div id="messagepopup" style="height: 150px!important;">
                                            <ig:WebDialogWindow ID="wdwMessagePopUp" runat="server" Height="200px" InitialLocation="Centered"
                                                Modal="True" Moveable="False" Width="400px" CssClass="dialog_window">
                                                 <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone"
                                                                            BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                            BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone"
                                                                            BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                            HeaderCornerRightCssClass="cancel_title" />
                                                <Header CaptionText="Revenue Center Group Mapping" CaptionTextCssClass="dialog_caption" CssClass="popup-header bg-color">
                                                    <CloseBox Visible="False"></CloseBox>
                                                </Header>
                                                <ContentPane CssClass="dialog_content">
                                                    <Template>
                                                        <%--<div style="text-align: center;" align="left">
                                                            <div class="grid" style="width: 100%; margin-top: 50px;">--%>
                                                        <div>
                                                                <asp:Label ID="lblMessage" runat="server" Style="text-align: center;" Font-Bold="True"
                                                                    Font-Size="Small" ClientIDMode="Static"></asp:Label></div>
                                                                <%--<div align="center" style="margin-top: 20px;">--%>
                                                        <div class="dialog_buttons">
                                                                    <asp:Button runat="server" ID="btnOk" CssClass="btn btn-sm btn-info" Text="OK" OnClick="btnOk_Click" />
                                                                </div>
                                                            <%--</div>
                                                        </div>--%>
                                                    </Template>
                                                </ContentPane>
                                            </ig:WebDialogWindow>
                                        </div>
                                    </div>

                                </div>
                                <asp:Panel ID="pnlCommand" runat="server" CssClass="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
