<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CorporateRewardMatrix.aspx.cs" Inherits="ATI.Loyalty.WebApp.CorporateRewardMatrix" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="UCConfig/AuthorizeExt.ascx" TagName="AuthorizeExt" TagPrefix="uc1" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.DisplayControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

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

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>

    <script type="text/javascript">

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

        function StopParent() {
            parent.idStopTimer.click();
        }

        function isNumberKey(evt) {

            var regex = new RegExp("^[0-9]+$");
            var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
            if (!regex.test(str)) {
                return false;
            }
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstRatingMatrix.ClientID %>');
             var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selectionEl);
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
    
</head>
<body>
    <form id="RewardMatrix" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
            <table style="height: 53px; width: 36px;">
                <tr>
                    <td>
                        <img src="Images/ajax-loader-black.gif" />
                    </td>
                </tr>
            </table>
        </center>
        </div>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-header">
                        <h3 class="card-title">Rating Matrix</h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                <i class="fas fa-expand"></i>
                            </button>
                        </div>
                    </div>

                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-3">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                    <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                    CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                <asp:ListBox ID="lstRatingMatrix" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                    Style="height: 87%; border-top: none;" OnSelectedIndexChanged="lstRatingMatrix_SelectedIndexChanged"></asp:ListBox>
                            </div>

                            <div class="col-9">
                                <div class="card">
                                    <div class="card-header">
                                        <div class="card-tools p-2">
                                            <asp:LinkButton ID="btnAddRewardMatrix" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Rainmaker Property Group" OnClick="btnAddRewardMatrix_Click">
                                            <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>
                                        </div>
                                    </div>

                                    <div class="card-body" style="min-height: 500px;">

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="Label2" Text="Reward Matrix Name" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtRewardMatrixName" CssClass="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblRatingType" Text="Rating Type" runat="server"></asp:Label>
                                                <asp:DropDownList  ID="ddlRatingType" AutoPostBack="True" CssClass="form-control form-control-sm searchable"
                                                    OnSelectedIndexChanged="ddlRatingType_SelectedIndexChanged" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-4 col-md-4 form-check mt-3">
                                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" Checked="true"></asp:CheckBox>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblEarningSource" runat="server" Text="Earning Source"></asp:Label>
                                                <asp:DropDownList ID="ddlEarningSource" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblFactor" Text="Factor" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtFactor" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="8"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblBasis" Text="Basis" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtBasis" runat="server" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="8"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-12 col-md-12 text-center">
                                                <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                            </div>
                                        </div>

                                    </div>

                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" OnClientClick="doTimerSync();" ValidationGroup="Save" OnClick="btnSave_Click" Text="Save" Enabled="false" />
                                        <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" Enabled="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
