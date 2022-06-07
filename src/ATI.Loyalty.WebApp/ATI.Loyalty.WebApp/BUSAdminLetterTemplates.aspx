<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BUSAdminLetterTemplates.aspx.cs" Inherits="ATI.Loyalty.WebApp.BUSAdminLetterTemplates" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%--<%@ Register Src="~/UCConfig/ucHtmlEditor.ascx" TagPrefix="ighedit" TagName="ucHtmlEditor" %>--%>
<%@ Register Assembly="Infragistics35.WebUI.WebHtmlEditor.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebHtmlEditor" TagPrefix="ighedit" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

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


    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>

    <style type="text/css">
        .modal-dialog {
            max-width: 300px !important;
        }
    </style>
    <script type="text/javascript">
        var mywindow;
        $(document).ready(function () {
            $('.ig-dialog .ig_Header').addClass('bg-color');
            if (mywindow) {
                mywindow.focus();
            }
        });

        function insertObject(token) {
            // Get a reference to the editor.
            if (navigator.appVersion.indexOf("Trident/6.0") !== -1) {
                var _editor = iged_getById("txtTemplateHtml");
                var tokenText = token.replace("<", "&lt");
                tokenText = tokenText.replace(">", "&gt")
                _editor.insertAtCaret(tokenText);
            } else {
                var _editor = iged_getById("txtTemplateHtml");
                _editor.insertAtCaret(token);
            }
        }

        function insertLogo() {
            var e = document.getElementById("ddlLogo");
            var strLogo = '<Logo_"' + e.options[e.selectedIndex].value + '">';
            insertObject(strLogo);
        }

        function hideToken() {
            var e = document.getElementById("popupToken");
            e.style.display = 'none';
        }

        function showToken() {
            $("#popupToken .modal-title").html('Tokens');
            $("#popupToken").modal({ backdrop: 'static', keyboard: false });
        }

        function Popup(data) {
            mywindow = window.open("", "preview", "height=400,width=600,scrollbars=1");
            mywindow.document.write(data);
            mywindow.focus();
        }

        function PopupPrint(data) {        
            mywindow = window.open("", "print", "height=400,width=600,scrollbars=1");
            mywindow.document.write(data);
            mywindow.document.close();
            mywindow.focus();
            mywindow.print();
            mywindow.close();
        }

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
                                            <asp:Label ID="Label1" runat="server" Text="Property"></asp:Label>
                                            <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-4 col-md-4 form-check mt-3">
                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" Enabled="false" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12">
                                            <ighedit:WebHtmlEditor UseLineBreak="true" UploadedFilesDirectory="~/ChartImages/WebHtmlEditor" ImageDirectory="~/Images/WebHtmlEditorImages/"
                                                Height="250px" Width="100%"
                                                ID="txtTemplateHtml" runat="server">
                                                <RightClickMenu>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Cut">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Copy">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Paste">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="PasteHtml">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="CellProperties">
                                                        <Dialog InternalDialogType="CellProperties" />
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="TableProperties">
                                                        <Dialog InternalDialogType="ModifyTable" />
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="InsertImage">
                                                    </ighedit:HtmlBoxMenuItem>
                                                </RightClickMenu>
                                                <Toolbar>
                                                    <ighedit:ToolbarImage runat="server" Type="DoubleSeparator" />
                                                    <ighedit:ToolbarButton runat="server" Type="Bold" />
                                                    <ighedit:ToolbarButton runat="server" Type="Italic" />
                                                    <ighedit:ToolbarButton runat="server" Type="Underline" />
                                                    <ighedit:ToolbarButton runat="server" Type="Strikethrough" />
                                                    <%--                                            <ighedit:ToolbarImage runat="server" Type="Separator" />
                                            <ighedit:ToolbarButton runat="server" Type="Subscript" />
                                            <ighedit:ToolbarButton runat="server" Type="Superscript" />--%>
                                                    <ighedit:ToolbarImage runat="server" Type="Separator" />
                                                    <ighedit:ToolbarButton runat="server" Type="Cut" />
                                                    <ighedit:ToolbarButton runat="server" Type="Copy" />
                                                    <ighedit:ToolbarButton runat="server" Type="Paste" />
                                                    <ighedit:ToolbarImage runat="server" Type="Separator" />
                                                    <ighedit:ToolbarButton runat="server" Type="Undo" />
                                                    <ighedit:ToolbarButton runat="server" Type="Redo" />
                                                    <ighedit:ToolbarImage runat="server" Type="Separator" />
                                                    <ighedit:ToolbarButton runat="server" Type="JustifyLeft" />
                                                    <ighedit:ToolbarButton runat="server" Type="JustifyCenter" />
                                                    <ighedit:ToolbarButton runat="server" Type="JustifyRight" />
                                                    <ighedit:ToolbarButton runat="server" Type="JustifyFull" />
                                                    <ighedit:ToolbarImage runat="server" Type="Separator" />
                                                    <ighedit:ToolbarButton runat="server" Type="Indent" />
                                                    <ighedit:ToolbarButton runat="server" Type="Outdent" />
                                                    <ighedit:ToolbarImage runat="server" Type="Separator" />
                                                    <ighedit:ToolbarButton runat="server" Type="UnorderedList" />
                                                    <ighedit:ToolbarButton runat="server" Type="OrderedList" />
                                                    <ighedit:ToolbarImage runat="server" Type="Separator" />
                                                    <ighedit:ToolbarDialogButton runat="server" Type="InsertRule">
                                                        <Dialog InternalDialogType="InsertRule" />
                                                    </ighedit:ToolbarDialogButton>
                                                    <ighedit:ToolbarImage runat="server" Type="RowSeparator" />
                                                    <ighedit:ToolbarImage runat="server" Type="DoubleSeparator" />
                                                    <ighedit:ToolbarDialogButton runat="server" Type="FontColor">
                                                    </ighedit:ToolbarDialogButton>
                                                    <ighedit:ToolbarDialogButton runat="server" Type="FontHighlight">
                                                    </ighedit:ToolbarDialogButton>
                                                    <ighedit:ToolbarDialogButton runat="server" Type="SpecialCharacter">
                                                        <Dialog InternalDialogType="SpecialCharacterPicker" Type="InternalWindow" />
                                                    </ighedit:ToolbarDialogButton>
                                                    <ighedit:ToolbarMenuButton runat="server" Type="InsertTable">
                                                        <Menu>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="TableProperties">
                                                                <Dialog InternalDialogType="InsertTable" />
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="InsertColumnRight">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="InsertColumnLeft">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="InsertRowAbove">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="InsertRowBelow">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="DeleteRow">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="DeleteColumn">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="IncreaseColspan">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="DecreaseColspan">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="IncreaseRowspan">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="DecreaseRowspan">
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="CellProperties">
                                                                <Dialog InternalDialogType="CellProperties" />
                                                            </ighedit:HtmlBoxMenuItem>
                                                            <ighedit:HtmlBoxMenuItem runat="server" Act="TableProperties">
                                                                <Dialog InternalDialogType="ModifyTable" />
                                                            </ighedit:HtmlBoxMenuItem>
                                                        </Menu>
                                                    </ighedit:ToolbarMenuButton>
                                                    <ighedit:ToolbarButton runat="server" Type="ToggleBorders" />
                                                    <%--                                            <ighedit:ToolbarImage runat="server" Type="Separator" />
                                            <ighedit:ToolbarButton runat="server" Type="InsertLink" />
                                            <ighedit:ToolbarButton runat="server" Type="RemoveLink" />
                                            <ighedit:ToolbarImage runat="server" Type="Separator" />
                                            <ighedit:ToolbarButton runat="server" RaisePostback="True" Type="Save" />
                                            <ighedit:ToolbarUploadButton runat="server" Type="Open">
                                                <Upload UploadEnabled="false" Filter="*.htm,*.html,*.asp,*.aspx" Height="350px" Mode="File"
                                                    Width="500px" />
                                            </ighedit:ToolbarUploadButton>
                                            <ighedit:ToolbarButton runat="server" Type="Preview" />
                                            <ighedit:ToolbarImage runat="server" Type="Separator" />
                                            <ighedit:ToolbarDialogButton runat="server" Type="FindReplace">
                                                <Dialog InternalDialogType="FindReplace" />
                                            </ighedit:ToolbarDialogButton>
                                            <ighedit:ToolbarDialogButton runat="server" Type="InsertBookmark">
                                                <Dialog InternalDialogType="InsertBookmark" />
                                            </ighedit:ToolbarDialogButton>
                                            <ighedit:ToolbarUploadButton runat="server" Type="InsertImage">
                                                <Upload UploadEnabled="false" Height="420px" Width="500px" />
                                            </ighedit:ToolbarUploadButton>
                                            <ighedit:ToolbarUploadButton runat="server" Type="InsertFlash">
                                                <Upload UploadEnabled="false" Filter="*.swf" Height="440px" Mode="Flash" Width="500px" />
                                            </ighedit:ToolbarUploadButton>
                                            <ighedit:ToolbarUploadButton runat="server" Type="InsertWindowsMedia">
                                                <Upload UploadEnabled="false" Filter="*.asf,*.wma,*.wmv,*.wm,*.avi,*.mpg,*.mpeg,*.m1v,*.mp2,*.mp3,*.mpa,*.mpe,*.mpv2,*.m3u,*.mid,*.midi,*.rmi,*.aif,*.aifc,*.aiff,*.au,*.snd,*.wav,*.cda,*.ivf"
                                                    Height="400px" Mode="WindowsMedia" Width="500px" />
                                            </ighedit:ToolbarUploadButton>
                                            <ighedit:ToolbarDialogButton runat="server" Type="Help">
                                                <Dialog InternalDialogType="Text" />
                                            </ighedit:ToolbarDialogButton>
                                            <ighedit:ToolbarButton runat="server" Type="CleanWord" />
                                            <ighedit:ToolbarButton runat="server" Type="WordCount" />
                                            <ighedit:ToolbarButton runat="server" Type="PasteHtml" />
                                            <ighedit:ToolbarMenuButton runat="server" Type="Zoom">
                                                <Menu>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom25">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom50">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom75">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom100">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom200">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom300">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom400">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom500">
                                                    </ighedit:HtmlBoxMenuItem>
                                                    <ighedit:HtmlBoxMenuItem runat="server" Act="Zoom600">
                                                    </ighedit:HtmlBoxMenuItem>
                                                </Menu>
                                            </ighedit:ToolbarMenuButton>
                                            <ighedit:ToolbarButton runat="server" Type="TogglePositioning" />
                                            <ighedit:ToolbarButton runat="server" Type="BringForward" />
                                            <ighedit:ToolbarButton runat="server" Type="SendBackward" />--%>
                                                    <ighedit:ToolbarImage runat="server" Type="RowSeparator" />
                                                    <ighedit:ToolbarImage runat="server" Type="DoubleSeparator" />
                                                    <ighedit:ToolbarDropDown runat="server" Type="FontName">
                                                    </ighedit:ToolbarDropDown>
                                                    <ighedit:ToolbarDropDown runat="server" Type="FontSize">
                                                    </ighedit:ToolbarDropDown>
                                                    <ighedit:ToolbarDropDown runat="server" Type="FontFormatting">
                                                    </ighedit:ToolbarDropDown>
                                                    <%--                                            <ighedit:ToolbarDropDown runat="server" Type="FontStyle">
                                            </ighedit:ToolbarDropDown>
                                            <ighedit:ToolbarDropDown runat="server" Type="Insert">
                                                <Items>
                                                    <ighedit:ToolbarDropDownItem runat="server" Act="Greeting" />
                                                    <ighedit:ToolbarDropDownItem runat="server" Act="Signature" />
                                                </Items>
                                            </ighedit:ToolbarDropDown>--%>
                                                </Toolbar>

                                                <TextWindow Style="height: 150px; overflow: auto;" />

                                            </ighedit:WebHtmlEditor>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col col-md text-right">
                                            <input type="button" onclick="showToken();" class="btn btn-sm btn-warning" value="Insert Token" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnPreview" runat="server" Visible="true" Text="Preview"
                                            CssClass="btn btn-sm btn-primary" OnClick="btnPreview_Click" />
                                        <asp:Button ID="btnPrint" runat="server" Visible="true" Text="Print"
                                            CssClass=" btn btn-sm btn-success" OnClick="btnPrint_Click" />

                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
                                            CssClass="btn btn-sm btn-secondary " />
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
        <asp:HiddenField ID="hdnLetterTemplateId" runat="server" />
        <asp:HiddenField ID="hidActiveFilter" runat="server" />
    </form>

    <div id="popupToken" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Tokens</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body scroll-y" style="height:300px;">
                    <table>
                        <tr>
                            <td>Logo</td>
                            <td>
                                <select id="ddlLogo" style="width: 100px">
                                    <asp:Literal ID="litLogoHTML" runat="server"></asp:Literal>
                                </select>
                            </td>
                            <td>
                                <input type="button" class="btn btn-sm btn-success" onclick="insertLogo();" value="Insert" />
                            </td>
                        </tr>
                        <asp:Literal ID="litTokensHTML" runat="server"></asp:Literal>
                    </table>
                </div>
            </div>
        </div>
    </div>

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