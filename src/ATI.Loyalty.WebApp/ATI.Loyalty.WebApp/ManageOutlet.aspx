<%@ Page Title="Outlet Types" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageOutlet.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageOutlet" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>
<asp:Content ID="ManageOutletType" ContentPlaceHolderID="head" runat="server">
    <%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />


       <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            setTooltip(null);
            checkTextAreaMaxLength(null, null, null);
        });

        function enableAddPrinter(val) {
            if (val != null && val != "") {
                document.getElementById('<%=btnPrinterAdd.ClientID %>').disabled = false;
            }
            else {
                document.getElementById('<%=btnPrinterAdd.ClientID %>').disabled = true;
            }
        }

        function setPristine() {
            document.getElementById('<%=hidPristine.ClientID %>').value = 'false';
        }

        function setTooltip(ev) {
            if (document.getElementById("<%=txtOutlet.ClientID%>") != null)
                document.getElementById("<%=txtOutlet.ClientID%>").title = document.getElementById("<%=txtOutlet.ClientID%>").value;
        }

        function checkTextAreaMaxLength(textBox, e, length) {
            if (textBox != null) {
                var mLen = textBox["MaxLength"];
                if (null == mLen)
                    mLen = length;
                var maxLength = parseInt(mLen);
                if (textBox.value.length > maxLength - 1) {
                    if (window.event)//IE
                        e.preventDefault();
                }
            }
        }

        function SearchList() {

            var selection = document.getElementById('<%= lstMain.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selection);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();
                text = text.toLowerCase();
                return text.match(str);
            });
            $el.empty().append(newOptions);
        };

    </script>
</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Outlets</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:ListBox ID="lstMain" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 426px; border-top: none;" OnSelectedIndexChanged="lstMain_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOutletTypes" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutletTypes %>" OnClick="btnOutletTypes_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnOutlets" runat="server" CssClass="nav-link active" Text="<%$Resources:Global, ManageOutlet %>" OnClick="btnOutlets_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnPosMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, PaymentMapping %>" OnClick="btnPosMapping_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCompItems" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageCompItems %>" OnClick="btnCompItems_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTerminalGroupMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, RevenueCenterGroupMapping %>" OnClick="btnTerminalGroupMapping_Click" />
                                        </li>
                                    </ul>

                                    <div class="card-tools" style="margin: 28px;">
                                        <asp:LinkButton ID="btnAddOutlets" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Outlets" OnClick="btnAddOutlets_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" EnableViewState="true">
                                    <ContentTemplate>
                                        <div class="card-body" style="min-height: 275px;">
                                            <div class="row form-group">
                                                <div class="col-4 col-md-4">
                                                    <span id="lblOutlet">Outlet Name</span><span style="color: red;"> *</span>
                                                    <asp:TextBox ID="txtOutlet" CssClass="form-control form-control-sm" runat="server" onkeyup="return setTooltip(event)" MaxLength="255" onchange="javascript:setPristine()"></asp:TextBox>
                                                </div>

                                                <div class="col-4 col-md-4">
                                                    <span id="lblOutletDesc">Outlet Description</span>
                                                    <asp:TextBox ID="txtOutletDesc" runat="server" TextMode="MultiLine" Rows="1" MaxLength="1024" CssClass="form-control form-control-sm" onkeypress="checkTextAreaMaxLength(this,event,'1024');" Style="resize: none;" onchange="javascript:setPristine()"></asp:TextBox>
                                                </div>

                                                <div class="col-2 col-md-2">
                                                    <span id="lblPOSID">POS ID</span>
                                                    <asp:TextBox ID="txtPOSID" runat="server" CssClass="form-control form-control-sm" onchange="javascript:setPristine()"></asp:TextBox>
                                                </div>

                                                <div class="col-2 col-md-2 mt-4">
                                                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" onchange="javascript:setPristine()" />
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-4 col-md-4">
                                                    <span id="lblForm">Form</span><span style="color: red;"> *</span>
                                                    <asp:DropDownList ID="ddlForm" runat="server" CssClass="form-control form-control-sm searchable" onchange="javascript:setPristine()"></asp:DropDownList>
                                                </div>

                                                <div class="col-4 col-md-4">
                                                    <span id="lblProperty">Property</span><span style="color: red;"> *</span>
                                                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged" onchange="javascript:setPristine()"></asp:DropDownList>
                                                </div>
                                                <div class="col-4 col-md-4 mt-4">
                                                    <asp:CheckBox ID="chkAutoSettle" runat="server" Text="Auto Settle Comps" onchange="javascript:setPristine()" />
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-6 col-md-6">
                                                    <asp:Label ID="lblPrinter" runat="server" Text="Printer"></asp:Label>
                                                    <button id="btnPrinter" class="btn btn-sm btn-info" onclick="ShowPrinterPopup()">
                                                        <i class="fa fa-print"></i>
                                                    </button>
                                                    <asp:DropDownList ID="ddlPrinter" CssClass="form-control form-control-sm searchable" runat="server" onchange="javascript:setPristine()"></asp:DropDownList>
                                                </div>
                                                <div class="col-6 col-md-6">
                                                    <div class="form-group">
                                                        <span id="lblOutletType">Outlet Type</span><span style="color: red;"> *</span>(Charged to customer on redemption)
                                                <asp:DropDownList ID="ddlOutletType" runat="server" CssClass="form-control form-control-sm searchable" onchange="javascript:setPristine()"></asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                            <div class="row">
                                                <uc1:ucMessage ID="ucAlert" runat="server" />
                                            </div>

                                            <%--<div>
                                <ig:WebDialogWindow ID="wdgConfirmCancel" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                    BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                    HeaderCornerRightCssClass="cancel_title" />
                                <ContentPane CssClass="dialog_content">
                                    <Template>
                                        <div>
                                            <asp:Label ID="lblCancelMessage" runat="server" Text="Do you want to continue without saving your changes?" CssClass="message"></asp:Label>
                                        </div>
                                        <div class="dialog_buttons">
                                            <asp:Button ID="btnCancel_Yes" runat="server" Text="YES" CssClass="dialog_button" OnClick="btnCancel_Yes_Click" />
                                            <asp:Button ID="btnCancel_No" runat="server" Text="NO" CssClass="dialog_button" OnClick="btnCancel_No_Click" />
                                        </div>
                                    </Template>
                                </ContentPane>
                                <Header CaptionText="Outlet" CaptionTextCssClass="cancel_caption">
                                    <CloseBox Visible="false"></CloseBox>
                                </Header>
                                </ig:WebDialogWindow>
                                </div>--%>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%-- Model for Outlet --%>
    <div id="ManageOutletModalPopup" class="modal fade" role="dialog">
        <div class="modal-dialog ">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Add Printer</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <div class="modal-body">
                    <asp:UpdatePanel ID="pnlAdd" runat="server" EnableViewState="true">
                        <ContentTemplate>
                            <div class="row">
                                <div class="col-12 col-md-12">
                                    <div class="form-group">
                                        <asp:Label ID="lblPrinters" runat="server" Text="Printer Path"></asp:Label>
                                        <asp:TextBox runat="server" ID="tbPrinterPath" CssClass="form-control form-control-sm" onkeyup="javascript:enableAddPrinter(this.value)" MaxLength="255"></asp:TextBox>
                                        <i style="color: red; opacity: .5"><small>Example: \\path1\name1</i>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>


                <div class="modal-footer">
                    <asp:Button ID="btnPrinterCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" data-dismiss="modal" />
                    <asp:Button ID="btnPrinterAdd" CssClass="btn btn-sm btn-info" Enabled="false" runat="server" Text="Add" OnClick="btnPrinterAdd_Click" />
                </div>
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
     <div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Manage Outlet</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("ContinueText") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn small btn-secondary" OnClick="btnDialogCancel_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="btn small btn-primary" OnClick="btnDialogOK_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidOutletID" runat="server" />
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hidPristine" Value="true" runat="server" />
    <asp:HiddenField ID="hidOutletStatus" runat="server" />  
    <asp:HiddenField ID="hidPropertyId" runat="server" />
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script> 
    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript">
        function ShowPrinterPopup() {
            $("#ManageOutletModalPopup .modal-title").html('Add Printer');
            $("#ManageOutletModalPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        };
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>




