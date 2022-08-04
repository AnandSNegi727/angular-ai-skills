<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="crFlagPopUp.aspx.cs" Inherits="ATI.Loyalty.WebApp.crFlagPopUp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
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
    <style>
        .IncompleteBox {
            height: 60px;
            width: 70px;
            padding: 10px;
            background-color: #7B1FA2;
            font-size: 24px;
            color: White;
            text-align: center;
        }
    </style>
    <script type="text/javascript">
        function RedirectParent() {
            parent.RedirectToAddEditEnrollment();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card-body">
                    <div id="IncompleteProfile" visible="true" runat="server" style="height: 325px;">
                        
                        <div class="row form-group">
                                    <div class="col-2 col-md-2">
                                        <div class="IncompleteBox">
                                            Cr
                                        </div>
                                    </div>
                          </div>

                        <div class="row" style="padding-top:10px; width: 100%;padding-left: 25px;padding-right: 25px;">
                            <div class="col col-md" style="height: 236px; overflow-x:auto; width:auto">
                                <asp:GridView runat="server" ID="grdProperties" AutoGenerateColumns="False" CellSpacing="3"
                                    ShowHeader="true" GridLines="None" Width="100%" CssClass="table table-head-fixed text-nowrap" class="table table-head-fixed text-nowrap"
                                    AllowPaging="False" PageSize="10" PagerSettings-Visible="False" ShowHeaderWhenEmpty="True" 
                                    ShowFooter="False" HeaderStyle-HorizontalAlign="Center" HeaderStyle-CssClass="rowHeaderPadding" RowStyle-CssClass="bdrClrTransparent rowPadding">
                                    <Columns>
                                        <asp:TemplateField>
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                               <span><%=Globalize("PropertyText") %></span>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ID="Label1" runat="server" 
                                                ToolTip='<%# Eval("PropertyName") %>'
                                                Text='<%# Eval("PropertyName") %>'>
                                            </asp:Label>
                                        </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-12 col-md-12 text-center" style="overflow-wrap: break-word;">
                                <asp:Label ID="lblMessage" runat="server" ></asp:Label>
                            </div>
                        </div>
                    </div>

                    <div class="card-footer text-right">
                        <asp:Button ID="BtnEditCr" runat="server" Text="Edit" CssClass="btn btn-sm btn-info" OnClick="Edit_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
