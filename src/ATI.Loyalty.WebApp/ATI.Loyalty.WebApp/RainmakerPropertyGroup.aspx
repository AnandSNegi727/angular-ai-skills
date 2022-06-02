<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RainmakerPropertyGroup.aspx.cs" Inherits="ATI.Loyalty.WebApp.RainmakerPropertyGroup" %>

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

        function StopParent() {

        }

        function Refresh() {
            parent.idDiscount.click();
        }

        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }
    </script>
    
</head>
<body>
    <form id="DiscountDetails" runat="server">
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
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlPropertyList" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlPropertyList_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mt-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstRainmaker" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 85%; border-top: none;" OnSelectedIndexChanged="lstRainmaker_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title text-left">Rainmaker Property Group Configuration</h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAddRainmakerPropertyGroup" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Rainmaker Property Group" OnClick="btnAddRainmakerPropertyGroup_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 300px;">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <asp:Label ID="lblDiscountName" Text="Rainmaker Property Group Name" runat="server"></asp:Label>
                                            <asp:TextBox CssClass="form-control form-control-sm" ID="txtRainPropGroup" runat="server" MaxLength="500"></asp:TextBox>
                                        </div>
                                        <div class="col col-md form-check mt-3">
                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                        </div>
                                    </div>

                                    <asp:Panel ID="pnlRatingType" runat="server" CssClass="row">
                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">NOT Included</span>
                                            <asp:TextBox ID="txtExcludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="ExcludedFilterSearch()" onsearch="ExcludedFilterSearch()"
                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstRainmakerExcluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2 pt-5">
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddOne_Click">
		                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddAll_Click">
		                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAll_Click">
		                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOne_Click">
		                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-5 col-md-5">
                                            <span class="text-bold">Included</span>
                                            <asp:TextBox ID="txtIncludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="IncludedFilterSearch()" onsearch="IncludedFilterSearch()" MaxLength="80"
                                                runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstRainmakerIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                        </div>
                                    </asp:Panel>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblError" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnSave" runat="server" OnClientClick="doTimerSync();" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" Text="Save" />
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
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

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstRainmaker.ClientID %>');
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

        function ExcludedFilterSearch() {

            var selectionEl = document.getElementById('<%= lstRainmakerExcluded.ClientID %>');
            var tb = document.getElementById('<%= txtExcludedFilter.ClientID %>');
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

        function IncludedFilterSearch() {

            var selectionEl = document.getElementById('<%= lstRainmakerIncluded.ClientID %>');
            var tb = document.getElementById('<%= txtIncludedFilter.ClientID %>');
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

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        $('.datePicker').datetimepicker({
            format: 'MM/DD/yyyy',
            //format: getLocaleDateString($('#ctl00_hdnDateFormat').val()),  //'MM/DD/yyyy',
            useCurrent: false
        });

        $('.timePicker').datetimepicker({
            format: 'LT',
            useCurrent: false
        });


        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});

            $('.datePicker').datetimepicker({
                format: 'MM/DD/yyyy',
                useCurrent: false
            });

            $('.timePicker').datetimepicker({
                format: 'LT',
                useCurrent: false
            });

        }

    </script>

</body>
</html>
