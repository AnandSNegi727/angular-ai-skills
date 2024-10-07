<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" EnableEventValidation="false" ValidateRequest="false" CodeBehind="CampaignEmailNotification.aspx.cs" Inherits="ATI.Loyalty.WebApp.CampaignEmailNotification" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.WebUI.WebHtmlEditor.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.WebUI.WebHtmlEditor" TagPrefix="ighedit" %>
<%@ Register Assembly="Infragistics35.WebUI.WebHtmlEditor.v11.2" Namespace="Infragistics.WebUI.WebHtmlEditor" TagPrefix="ighedit" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style type="text/css">
        .token-drop-down {
            position: relative;
            min-height: 22px;
            display: inline-block;
            float: right;
        }

        .token-dropdown {
            position: absolute;
            width: 100%;
            left: 0;
            bottom: auto;
            top: 100%;
            background-color: #f0f0f0;
            height: 150px;
            min-height: 100%;
            display: none;
            border: 1px solid #999;
            padding: 5px;
            box-sizing: border-box;
            overflow: auto;
        }

        .show-dropdown {
            display: block !important;
        }

        .scanPopup {
            position: fixed;
            top: 50%;
            margin-top: -220px;
            left: 50%;
            margin-left: -300px;
        }

        .CrLtMsg {
            margin-left: 55px;
            font-weight: bold;
            color: red;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Campaign Email Notification</h3>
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
                            <asp:ListBox ID="lstDisplayName" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 87%; border-top: none;" DataValueField="GroupId" DataTextField="Name" OnSelectedIndexChanged="lstDisplayName_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnEmailAddress" runat="server" CssClass="nav-link" Text="Email Addresses" OnClick="btnEmailAddress_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnPreApproval" runat="server" CssClass="nav-link" Text="Pre-Approval" OnClick="btnPreApproval_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnPostApproval" runat="server" CssClass="nav-link" Text="Post-Approval" OnClick="btnPostApproval_Click" />
                                        </li>
                                    </ul>

                                    <div class="card-tools">
                                        <asp:LinkButton ID="btnAdd" runat="server" CssClass="btn btn-tool bg-info mt-0" ToolTip="Add Campaign Email Notification" OnClick="btnAdd_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel ID="pnlEmailAddress" runat="server">
                                        <div class="row form-group">
                                            <div class="col-5 col-md-5">
                                                <asp:Label ID="lblName" runat="server" Text="Display Name"></asp:Label>
                                                <asp:TextBox ID="txtDisplayName" runat="server" CssClass="form-control form-control-sm" MaxLength="255"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3 form-check mt-3">
                                                <asp:CheckBox ID="chkActive" Checked="true" runat="server" Text="Active" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-5 col-md-5">
                                                <asp:Label ID="Label1" runat="server" Text="Email Address"></asp:Label>
                                                <asp:TextBox ID="txtEmailAddress" runat="server" CssClass="form-control form-control-sm" MaxLength="255"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-center">
                                                <asp:Label ID="lblErrorMsg" ForeColor="Red" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                                            <asp:Button ID="btnSaveEmail" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClick="btnSaveEmail_Click" Enabled="false" />
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlPrePostApproval" runat="server" Visible="false">
                                        <div class="row form-group">
                                            <div class="col-12 col-md-12 text-center">
                                                <asp:Label ID="lblMsgHeader" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-12 col-md-12">
                                                <div class="row">
                                                    <div class="col-12 col-md-12 text-center">
                                                        <div class="token-drop-down">
                                                            <input type="button" style="width:250px;" name="btnToken" value="Tokens" id="ctl00_ContentPlaceHolder1_btnToken" class="btn btn-primary token-dropdown-btn" />
                                                            <div class="token-dropdown">
                                                                <table>
                                                                    <asp:Literal ID="litTokensHTML" runat="server"></asp:Literal>
                                                                </table>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <ighedit:WebHtmlEditor UseLineBreak="true" UploadedFilesDirectory="~/ChartImages/WebHtmlEditor" ImageDirectory="~/Images/WebHtmlEditorImages/"
                                                    Height="430px" Width="100%"
                                                    ID="txtTemplateHtml" runat="server">
                                                    <ClientSideEvents KeyDown="txtTemplateHtml_KeyDown"></ClientSideEvents>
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

                                                        <ighedit:ToolbarImage runat="server" Type="RowSeparator" />
                                                        <ighedit:ToolbarImage runat="server" Type="DoubleSeparator" />
                                                        <ighedit:ToolbarDropDown runat="server" Type="FontName">
                                                        </ighedit:ToolbarDropDown>
                                                        <ighedit:ToolbarDropDown runat="server" Type="FontSize">
                                                        </ighedit:ToolbarDropDown>
                                                        <ighedit:ToolbarDropDown runat="server" Type="FontFormatting">
                                                        </ighedit:ToolbarDropDown>
                                                    </Toolbar>
                                                    <TextWindow Style="height: 430px; overflow: auto;" />
                                                </ighedit:WebHtmlEditor>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-center">
                                                <asp:Label ID="lblPrePostMsg" runat="server" ForeColor="Red"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnPreview" runat="server" Text="Preview" CssClass="btn btn-sm btn-primary" Enabled="false" OnClick="btnPreview_Click" OnClientClick="PrePostContent();" />
                                            <asp:Button ID="btnSavePrePostApproval" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSavePrePostApproval_Click" OnClientClick="PrePostContent();" />
                                            <asp:Button ID="btnCancelPrePostApproval" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancelPrePostApproval_Click" />
                                        </div>

                                    </asp:Panel>

                                    <asp:Panel ID="pnlPostApproval" runat="server" Visible="false">
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
  
    <div class="ig-dialog openpopup" id="divScanData" runat="server" style="overflow: auto;">
        <ig:WebDialogWindow ID="wdgPrePostPreview" runat="server" ClientIDMode="Static" Modal="True" Width="600px"
            WindowState="Hidden" InitialLocation="Centered" CssClass="customHeight scanPopup ">
            <Header CaptionAlignment="Left" CssClass="bg-color">
            </Header>
            <ContentPane>
                <Template>
                    <asp:Panel ID="PanelScan" runat="server" ClientIDMode="Static">

                        <asp:Label ID="lblPreview" runat="server"></asp:Label>
                    </asp:Panel>
                </Template>
            </ContentPane>
        </ig:WebDialogWindow>
    </div>

    <asp:HiddenField ID="hdnPrePostApproval" runat="server" />
    <asp:HiddenField ID="hdnEmailAddID" runat="server" Value="0" />
    <asp:HiddenField ID="hdnActiveStatus" runat="server" Value="true" />
    <asp:HiddenField ID="hdnTemplateID" runat="server" Value="0" />
     <asp:HiddenField ID="hdnPreviewStatus" runat="server" />
    <asp:HiddenField ID="hndPrePostContent" runat="server" />

    <script type="text/javascript">
        $(document).ready(function () {

            $('.token-dropdown-btn').click(function () {
                $(this).next('.token-dropdown').toggleClass('show-dropdown');
            })
            $('#ctl00_ContentPlaceHolder1_txtTemplateHtml_ts').remove();  // for Removing design and html tab from the HTML Edition

        });



        function txtTemplateHtml_KeyDown(oEditor, keyCode, oEvent) {
            var edit = iged_getById('<%= txtTemplateHtml.ClientID %>');
            var UnwantedKeyCode = Array(8, 9, 16, 17, 18, 20, 91);
            var TemplateTextValue = stripHTML(edit.getText());
            var data = TemplateTextValue.replace(/(?:&nbsp;|<br>)/g, '')
            if ((data.trim().length == 0 && (contains(UnwantedKeyCode, keyCode))) || (data.trim().length == 1 && (keyCode == 8 || keyCode == 46))) {
                document.getElementById('<%=btnPreview.ClientID %>').disabled = true;
                document.getElementById('<%=hdnPreviewStatus.ClientID %>').value = "false";

            }
            else {
                document.getElementById('<%=btnPreview.ClientID %>').disabled = false;
                document.getElementById('<%=hdnPreviewStatus.ClientID %>').value = "true";
            }
        }

         function stripHTML(my_string) {
            charArr = my_string.split('');
            resultArr = [];
            htmlZone = 0;
            quoteZone = 0;
            for (x = 0; x < charArr.length; x++) {
                switch (charArr[x] + htmlZone + quoteZone) {
                    case "<00": htmlZone = 1; break;
                    case ">10": htmlZone = 0; resultArr.push(' '); break;
                    case '"10': quoteZone = 1; break;
                    case "'10": quoteZone = 2; break;
                    case '"11':
                    case "'12": quoteZone = 0; break;
                    default: if (!htmlZone) { resultArr.push(charArr[x]) }
                }
            }
            return resultArr.join('')
        }

        function contains(arr, findValue) {
            var i = arr.length;

            while (i--) {
                if (arr[i] === findValue) return true;
            }
            return false;
        }

        function insertObject(token) {
            // Get a reference to the editor.
            if (navigator.appVersion.indexOf("Trident/6.0") !== -1) {
                var _editor = iged_getById("ctl00_ContentPlaceHolder1_txtTemplateHtml");
                var tokenText = token.replace("<", "&lt");
                tokenText = tokenText.replace(">", "&gt");
                _editor.insertAtCaret(tokenText);
            }
            else {
                var _editor = iged_getById("ctl00_ContentPlaceHolder1_txtTemplateHtml");
                _editor.insertAtCaret(token);
            }
            document.getElementById('<%=btnPreview.ClientID %>').disabled = false;
            document.getElementById('<%=hdnPreviewStatus.ClientID %>').value = "true";
           
        }
      
        function PrePostContent() {
            var edit = iged_getById('<%= txtTemplateHtml.ClientID %>');
              document.getElementById('<%=hndPrePostContent.ClientID %>').value = edit.getText();
          }

      
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
