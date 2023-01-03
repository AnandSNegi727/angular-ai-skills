<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BUSAdminLogo.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.BUSAdminLogo" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>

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

    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>
    <link href="CSS/UploadPreview.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="JS/ajaxupload.js" type="text/javascript"></script>

    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        $(document).ready(function () {
            new AjaxUpload('btnUploadImage', {
                action: 'Handlers/PreviewImage.ashx',
                onComplete: function (file, response) {
                    $('#<%=imgLogo.ClientID %>').attr('src', 'TempHostImages\\' + file);
                    $('#<%=lblFileinuse.ClientID %>').text(file);
                },
                onSubmit: function (file, ext) {

                    var imgWidth = $('#<%=imgLogo.ClientID %>').width();
                    var imgHeight = $('#<%=imgLogo.ClientID %>').height();

                    if ((imgWidth < 20 || imgHeight < 20)) {
                        alert('Images must be 20x20 or larger.');
                        return false;
                    }
                    if (!(ext && /^(jpg|png|jpeg|gif)$/.test(ext))) {
                        alert('Invalid File Format.');
                        return false;
                    }
                }
            });
        });

    </script>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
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
                            <asp:ListBox ID="lstType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-2">
                                        <asp:LinkButton ID="btnAddType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Letter Template" OnClick="btnAddType_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body">

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblName" runat="server" Text="Name"></asp:Label>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="30"></asp:TextBox>

                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblDesc" runat="server" Text="Description"></asp:Label>
                                            <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="30" TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4 form-check mt-3">
                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" Enabled="false" />
                                        </div>
                                    </div>

                                    <div class="row">
                                    </div>

                                    <div class="row">
                                        <div class="col col-md">
                                            <asp:Label ID="lblUpload" runat="server" Text="Upload Logo"></asp:Label>
                                        </div>
                                        <div class="col col-md">
                                            <button type="button" id="btnUploadImage" class="btn btn-sm btn-primary">Upload</button>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col col-md">
                                            <span>File in Use</span>
                                            <asp:Label ID="lblFileinuse" runat="server" Text=""></asp:Label>
                                        </div>
                                        <div class="col col-md">
                                            <asp:Label ID="Label1" runat="server" Text="Preview:"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Image ID="imgLogo" runat="server" Width="200" Height="100" Enabled="false" />
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
                                            CssClass="btn btn-sm btn-secondary" />
                                        <asp:Button ID="btnSave" runat="server" Visible="true" Text="Save" OnClick="btnSave_Click"
                                            CssClass=" btn btn-sm btn-info" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:HiddenField ID="hidActiveFilter" runat="server" />
        <asp:HiddenField ID="hdnLogoId" runat="server" />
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

            var selectionEl = document.getElementById('<%= lstType.ClientID %>');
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
