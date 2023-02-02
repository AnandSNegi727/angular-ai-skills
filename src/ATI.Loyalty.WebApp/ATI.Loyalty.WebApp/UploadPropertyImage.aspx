<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="UploadPropertyImage.aspx.cs" Inherits="ATI.Loyalty.WebApp.UploadPropertyImage" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="CSS/UploadPreview.css" rel="stylesheet" type="text/css" />
    <script src="JS/ajaxupload.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlProperty" runat="server" CssClass="WFull WFull2">
        <asp:Panel ID="pnlPropertyList" runat="server" CssClass="GoLeft W200 ">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">Property List</span>
            </div>
            <div class="RevColor" style="padding: 5px;">
                <asp:TextBox ID="txtFilter" runat="server" CssClass="W200" Style="width: 160px;"></asp:TextBox>
                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                    ToolTip="Apply Filter" OnClick="btnApplyFilter_Click" ImageUrl="~/Images/icon-filter.png"
                    Style="margin-left: 5px;" />
            </div>
            <asp:ListBox ID="lstProperty" runat="server" CssClass="W200" AutoPostBack="True"
                Style="height: 250px; border-top: none;" OnSelectedIndexChanged="lstProperty_SelectedIndexChanged">
            </asp:ListBox>
        </asp:Panel>
        <asp:Panel ID="pnlPropertyDetail" runat="server" CssClass="GoLeft W500 W5002">
            <div class="SubHeader RevColor H26">
                <span class="GoLeft">Property Images</span>
            </div>
            <asp:Panel ID="pnlInnerProperty" runat="server" CssClass="P4 M2">
                <div class="NewLine H10">
                    <div style="clear: both; display: block;">
                        <button type="button" id="btnUploadImage" class="GoRight btn small" style="width: 80px;
                            margin-right: 175px; height: 30px; margin-top: 0;">
                            Upload</button>
                    </div>
                    <div style="width: 200px; height: 128px; background: #fff; margin-top: 40px; margin-left: 40px;">
                        <p>
                            <span class="GoLeft ">
                                <asp:Image src="" ID="imgProperty" AlternateText="No Image" runat="server" Height="128px"
                                    Width="200px" /></span>
                        </p>
                    </div>
                </div>
                <asp:Label ID="lblMessage" runat="server" CssClass="GoLeft" Style="padding-left: 80px;
                    margin-top: 10px; color: Red;" Text="Error Message" Width="229px"></asp:Label>
            </asp:Panel>
        </asp:Panel>
    </asp:Panel>
    <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine WFull WFull2">
        <div>
        </div>
        <div style="clear: both; display: block;">
        </div>
        <div>
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="GoRight btn small"
                OnClick="btnCancel_Click" />
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="GoRight btn small"
                OnClick="btnSave_Click" />
        </div>
    </asp:Panel>
    <asp:HiddenField ID="hidPropertyID" runat="server" />
    <script type="text/javascript">

        function DisableUploadButton() {
            $("#btnUploadImage").prop("disabled", true);
        }

        new AjaxUpload('#btnUploadImage', {
            action: 'Handlers/PreviewImage.ashx',
            onComplete: function (file, response) {                
                $('#<%=imgProperty.ClientID %>').attr('src', 'TempHostImages/' + file);
            },
            onSubmit: function (file, ext) {

                var imgWidth = $('#<%=imgProperty.ClientID %>').width();
                var imgHeight = $('#<%=imgProperty.ClientID %>').height();

                if ((imgWidth < 120 && imgHeight < 85)) {
                    alert('Images must be 120x85 or larger.');
                    return false;
                }
                if (!(ext && /^(jpg|png|jpeg|gif)$/.test(ext))) {
                    alert('Invalid File Format.');
                    return false;
                }
            }
        });
    </script>
</asp:Content>
