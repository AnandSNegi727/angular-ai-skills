<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewBucketBalances_Popup.aspx.cs" Async="true"
    Inherits="ATI.Loyalty.WebApp.ViewBucketBalances_Popup" Title="" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="AjaxControlToolkit, Version=19.1.0.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />

    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />

    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script language="javascript" type="text/javascript">

        function Cancel() {
            parent.FramePopUp1.src = "about:blank";
            parent.dialog1.style.display = 'None';
            parent.mask.style.display = 'None';
        }
        function ShowNonCompModal(title) {
            $("#ViewDetailModalNonComp .modal-title").html(title);
            $("#ViewDetailModalNonComp").modal({ backdrop: 'static', keyboard: false });
        }
        function HideNonCompModal() {
            $('#ViewDetailModalNonComp').modal('hide');
        }

        $(document).ready(function () {

            //Put in the DIV id you want to display
            //		launchWindow('#dialog1');

            //if Close button is clicked
            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });
        });
    </script>


    <!--Model window script-->
    <style type="text/css">
        
        .close-link {
            background: url(../images/imgWhiteX.png) no-repeat right center;
            display: block;
            text-decoration: none;
            width: 65px;
            color: #fff;
            font-weight: bold;
            font-size: 13px;
            float: right;
            height: 25px;
            line-height: 25px;
            margin-top: -3px;
        }

        .hdpad10 {
            padding-left: 10px !important;
        }

        #dvPropertyBucketBalances .table th {
            text-align: left;
        }

        #dvPropertyBucketBalances .table td {
            text-align: left;
        }

        .input-group > .custom-select:not(:first-child), .input-group > .form-control:not(:first-child) {
            border-top-left-radius: .25rem;
            border-bottom-left-radius: .25rem;
        }

        .input-group-append {
            cursor: pointer;
        }
        
    </style>
</head>
<body>
    <form id="frmLogin" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="updbucketbalance" runat="server">
            <ContentTemplate>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-4 col-md-4">
                            <asp:RadioButtonList ID="rboselection" runat="server" AutoPostBack="True" RepeatDirection="Vertical"
                                OnSelectedIndexChanged="rboselection_SelectedIndexChanged">
                                <asp:ListItem Selected="True">Group By Bucket   </asp:ListItem>
                                <asp:ListItem>Group By Property</asp:ListItem>
                            </asp:RadioButtonList>
                        </div>
                        <div class="col-4 col-md-4">
                            <asp:DropDownList ID="ddlSortcriteria" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnTextChanged="ddlSortcriteria_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                        <div class="col-4 col-md-4">
                            <asp:Panel ID="pnlSearch" DefaultButton="BtnSearch" runat="server">
                                <div id="dvSearch" runat="server" visible="true" class="input-group">
                                    <asp:Button ID="BtnSearch" runat="server" CssClass="btn btn-default btnSearch float-right displayNone" OnClick="BtnSearch_Click"  />
                                    <asp:TextBox ID="TxtSearch" runat="server" AutoCompleteType="Search" MaxLength="50" Placeholder="Search" CssClass="form-control form-control-sm">
                                    </asp:TextBox>
                                    <div class="input-group-append" onclick="searchBucketBalance()">
                                        <span class="input-group-text"><i class="fas fa-search"></i></span>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col gridview">
                            <asp:GridView runat="server" ID="gvBucketBalances" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                DataKeyNames="Id" SelectedIndex="-1" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnPageIndexChanging="gvBucketBalances_PageIndexChanging" AllowPaging="True" OnRowCommand="gvBucketBalances_RowCommand">
                                <EmptyDataTemplate>
                                    <div class="row">
                                        <div class="col text-center">
                                            <label class="text-danger">No records found.</label>
                                        </div>
                                    </div>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="10%" ItemStyle-Width="10%" ItemStyle-CssClass="hdpad10">
                                        <ItemTemplate>
                                            <asp:Image ID="imgBucketIcon" runat="server" ImageUrl="/" Height="20px" Width="20px" />
                                            <asp:Image ID="imgFrozenBucketIcon" runat="server" ImageUrl="/" Height="20px" Width="20px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Bucket" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="60%" ItemStyle-Width="30%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left">
                                        <ItemTemplate>
                                            <asp:Label ID="lblBucketName" runat="server" Text='<%# Eval("Name") %>' Visible="false"></asp:Label>
                                            <asp:LinkButton ID="lnkViewBucketDetails" ToolTip="View bucket balance" runat="server" Text='<%# Eval("Name") %>' CommandName="view" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField DataField="Balance" HeaderText="Balance" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="60%" ItemStyle-Width="30%" HeaderStyle-CssClass="text-left" ItemStyle-CssClass="text-left" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col gridview scroll-x" id="dvPropertyBucketBalances">
                            <asp:GridView runat="server" ID="gvPropertyBucketBalances" AllowSorting="False" ShowHeaderWhenEmpty="true" AutoGenerateColumns="True" PageSize="6" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" SelectedIndex="-1" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" OnPageIndexChanging="gvPropertyBucketBalances_PageIndexChanging" AllowPaging="True">
                                <EmptyDataTemplate>
                                    <div class="row">
                                        <div class="col text-center">
                                            <label class="text-danger">No records found.</label>
                                        </div>
                                    </div>
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="modal-footer displayNone">
                    <asp:Button ID="button" Text="Cancel" CssClass="btn btn-sm btn-secondary" runat="server" OnClientClick="Cancel();" />
                </div>
                <div id="ViewDetailModalNonComp" class="modal fade" role="dialog">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upNonCompModal" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col-12">
                                                <asp:GridView runat="server" ID="gvBucketDetailBalances" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" DataKeyNames="Id" SelectedIndex="-1" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" >
                                                    <EmptyDataTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <label class="font-weight-bold">No records found.</label>
                                                            </div>
                                                        </div>
                                                    </EmptyDataTemplate>
                                                    <Columns>

                                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="12%" ItemStyle-Width="12%" HeaderStyle-CssClass="hdpad10" ItemStyle-CssClass="hdpad10">
                                                            <ItemTemplate>
                                                                <asp:Image ID="imgBucketIcon" runat="server" ImageUrl="/" Height="20px" Width="20px" />
                                                                <asp:Image ID="imgFrozenBucketIcon" runat="server" ImageUrl="/" Height="20px" Width="20px" />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Bucket" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="60%" ItemStyle-Width="60%" HeaderStyle-CssClass="hdpad10" ItemStyle-CssClass="hdpad10">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblBucketName" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField DataField="Balance" HeaderText="Balance" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="40%" ItemStyle-Width="40%" />
                                                    </Columns>
                                                </asp:GridView>
                                            </div>
                                        </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

    </form>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>

    <script type="text/javascript" src="Scripts/webapp-master.js"></script>

    <script type="text/javascript">

        function searchBucketBalance() {
            $('#BtnSearch').click();
        }

        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});
        }
        
        $(document).ready(function () {
            $(function () {
                $('.searchable').select2({});
            });

        });
    </script>
</body>
</html>
