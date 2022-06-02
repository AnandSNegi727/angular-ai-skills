<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VoidBulkUploadAward_Popup.aspx.cs" Inherits="ATI.Loyalty.WebApp.VoidBulkUploadAward_Popup" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Upload Award</title>

    <!--meta tags-->
    <meta name="keywords" content="Oasis Loyalty" />
    <meta name="keywords" content="Oasis Loyalty" />
    <meta name="description" content="Oasis Loyalty Web App" />
    <!--stylesheets-->
    <link href="Themes/bootstrap-multiselect.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/ionicons.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/overlayScrollbars/css/OverlayScrollbars.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/summernote/summernote-bs4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }
    </script>

    <style type="text/css">
        .modal-dialog {
            max-width: 830px !important;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div style="vertical-align: top;" align="center" class="popup-content">
            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
            <div class="card-body">
                <div class="row form-group">
                    <div class="col-12 col-md-12 scroll-y" style="height:500px;">
                        <asp:GridView runat="server" ID="gdvAwardDetails" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" DataKeyNames="BucketAwardID"
                            PageSize="15" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="10"
                            GridLines="None" AllowPaging="true" CssClass="table table-head-fixed text-nowrap"
                            OnPageIndexChanged="gdvAwardDetails_PageIndexChanged" OnPageIndexChanging="gdvAwardDetails_PageIndexChanging">
                            <EmptyDataTemplate>
                                <div class="row">
                                    <div class="col text-center">
                                        <label class="text-danger font-weight-bold"><%= Localize("NO_BULK_BATCHES_AVAILABLE") %></label>
                                    </div>
                                </div>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField Visible="true">
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("BUCKETAWARDID") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="ID" runat="server"
                                            ToolTip='<%# Eval("BucketAwardID")%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "BucketAwardID").ToString()%>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField Visible="true">
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("UNIVERSALPLAYERID") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblUniversalPlayerId" runat="server"
                                            ToolTip='<%# Eval("UniversalPlayerId")%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "UniversalPlayerId").ToString()%>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("NAME") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "AwardName").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "AwardName").ToString().Length > 20 
                                            ? DataBinder.Eval(Container.DataItem, "AwardName").ToString().Substring(0,20)+ "..." 
                                            : DataBinder.Eval(Container.DataItem, "AwardName").ToString()%>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("STARTDATE") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:Label ID="lblStartDate" runat="server"
                                            ToolTip='<%# DataBinder.Eval(Container.DataItem, "StartDate").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "StartDate").ToString()%>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("ENDDATE") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <div class="col text-left">
                                            <asp:Label ID="lblEndDate" runat="server" Font-Size="Small" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "EndDate").ToString()%>'>
                                    <%# DataBinder.Eval(Container.DataItem, "EndDate").ToString()%>
                                            </asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("STATUS") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <div class="col text-center">
                                            <asp:Label ID="lblStatus" runat="server" Font-Size="Small" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "Status").ToString()%>'>
                                                    <%# DataBinder.Eval(Container.DataItem, "Status").ToString().Length > 10 
                                                            ? DataBinder.Eval(Container.DataItem, "Status").ToString().Substring(0,10)+ "..." 
                                                            : DataBinder.Eval(Container.DataItem, "Status").ToString()%>
                                            </asp:Label>
                                        </div>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <div class="row">
                                            <div class="col text-left">
                                                <%= Localize("AMOUNT") %>
                                            </div>
                                        </div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:HiddenField runat="server" ID="hdnCurrencySymbol"
                                            Value='<%# DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString(): string.Empty %>'></asp:HiddenField>

                                        <asp:HiddenField runat="server" ID="hdnAmount"
                                            Value='<%# DataBinder.Eval(Container.DataItem, "Amount").ToString() != null ? DataBinder.Eval(Container.DataItem, "Amount").ToString(): "0" %>'></asp:HiddenField>

                                        <asp:HiddenField runat="server" ID="hdnDataPrecision"
                                            Value='<%# DataBinder.Eval(Container.DataItem, "DataPrecision").ToString() != null ? DataBinder.Eval(Container.DataItem, "DataPrecision").ToString(): "0" %>'></asp:HiddenField>

                                        <asp:Label runat="server" ID="lblAmount" Font-Size="Small" ToolTip='<%# (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) +  DataBinder.Eval(Container.DataItem, "Amount").ToString() %>'>
                                    <%# (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() : string.Empty) + (DataBinder.Eval(Container.DataItem, "Amount").ToString().Length > 10 ? DataBinder.Eval(Container.DataItem, "Amount").ToString().Substring(0,10) + "..." : DataBinder.Eval(Container.DataItem, "Amount").ToString())%>
                                        </asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
