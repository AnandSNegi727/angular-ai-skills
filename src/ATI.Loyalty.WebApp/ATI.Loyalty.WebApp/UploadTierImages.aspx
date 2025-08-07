<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="UploadTierImages.aspx.cs" Inherits="ATI.Loyalty.WebApp.UploadTierImages" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/UploadPreview.css" rel="stylesheet" type="text/css" />

    <script src="JS/ajaxupload.js" type="text/javascript"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/blueimp-file-upload/10.32.0/js/vendor/jquery.ui.widget.min.js"></script>
<script src="https://cdnjs.cloudflare.com/ajax/libs/blueimp-file-upload/10.32.0/js/jquery.fileupload.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Upload Tier And Card Art Images</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <asp:Panel ID="pnlfltrBox" runat="server" CssClass="col-3">
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder='<%$ Resources:SearchTier %>'
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstTier" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstTier_SelectedIndexChanged"></asp:ListBox>
                        </asp:Panel>
                        <div id="dvTab" runat="server" class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnTierImg" runat="server" CssClass="nav-link active" Text="Tier Image" OnClick="btnTab_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnCardArt" runat="server" CssClass="nav-link" Text="Card Art" OnClick="btnTab_Click" />
                                        </li>
                                    </ul>
                                </div>
                                <div class="card-body">
                                    <asp:Panel ID="pnlTierImage" runat="server">
                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Image ID="imgTier" Height="100%" Width="80%" runat="server" CssClass="form-control form-control-sm" />
                                            </div>
                                        </div>
                                        <input id="fileupload" type="file" name="files[]" accept=".jpg,.jpeg,.png,.gif" style="display:none;" />
                                        <div class="row form-group">
                                            <div class="col-12 col-md-12">
                                                <button type="button" id="btnUploadImage" class="btn btn-sm btn-primary"><%= Localize("Upload") %></button>
                                            </div>
                                        </div>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlCardArtImage" runat="server" Visible="false">
                                        <div class="row form-group">
                                            <div class="custom-file col-5 col-md-5">
                                                <asp:FileUpload ID="fleupldCardArt" CssClass="form-control" runat="server" accept=".png,.jpg,.jpeg" AllowMultiple="false" />
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <asp:Button ID="btnSaveCardArt" runat="server" CssClass="btn btn-info" Text="Upload" OnClick="btnSaveCardArt_Click" />
                                                <asp:LinkButton ID="btnDeleteCardArt" runat="server" Text="Remove" CssClass="btn btn-danger" OnClick="btnDeleteCardArt_Click"></asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-6 col-md-6">
                                                <asp:Image runat="server" ID="imgCardArt" Height="60%" Width="50%" />
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-12 col-md-12 text-center">
                            <asp:Label ID="lblMessage" ForeColor="Red" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="card-footer text-right">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-info btn-sm" OnClick="btnSave_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidTierID" runat="server" />
    <script type="text/javascript">

        $(function () {

            $('#btnUploadImage').on('click', function () {
                $('#fileupload').click();
            });

            $('#fileupload').fileupload({
                url: 'Handlers/PreviewImage.ashx', 
                dataType: 'text',                   
                autoUpload: false,                  
                add: function (e, data) {
                    const file = data.files[0];
                    const ext = file.name.split('.').pop().toLowerCase();

                    if (!/^(jpg|jpeg|png|gif)$/.test(ext)) {
                        alert('<%=Localize("InvalidFileFormat") %>');
                        return;
                    }

                    const img = new Image();
                    const url = URL.createObjectURL(file);

                    img.onload = function () {
                        if (img.width < 120 || img.height < 85) {
                            alert('<%=Localize("ImageSizeValidation") %>');
                            URL.revokeObjectURL(url);
                            return;
                        }

                        URL.revokeObjectURL(url);
                        data.submit();
                    };
                    img.src = url;
                },
                done: function (e, data) {
                const fileName = data.result || data.response().responseText;
                $('#<%= imgTier.ClientID %>').attr('src', 'TempHostImages/' + fileName);
                }
            });
        });

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstTier.ClientID %>');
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
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
