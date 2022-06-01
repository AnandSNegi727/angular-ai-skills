<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="EVTManageEventsPhoto.aspx.cs" Inherits="ATI.Loyalty.WebApp.EVTManageEventsPhoto" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>
<%@ Register Src="~/Event Management/ucViewEventScheduleSeries.ascx" TagPrefix="uc1"
    TagName="ucViewEventScheduleSeries" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <style type="text/css">
         #divEventPhotoPopup .modal-dialog {
            max-width: 800px;
        }
    </style>
    <script type="text/javascript">
        function LaunchEventPhotoPopUp(title) {
            $("#divEventPhotoPopup .modal-title").html(title);
            $("#divEventPhotoPopup").modal({ backdrop: 'static', keyboard: false });
        }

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

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Event Photos</h3>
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
                            <asp:ListBox ID="lstType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-3">
                                        <asp:LinkButton ID="btnAddPhoto" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add" OnClick="btnAddPhoto_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                        <div class="row">
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label ID="lblName" runat="server" Text="Name" CssClass="required"></asp:Label>
                                                <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label>
                                                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-4 col-md-4 form-check mt-3 pt-1">
                                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label ID="lblUploadFile" runat="server" Text="Upload File" CssClass="required"></asp:Label>
                                                <asp:FileUpload ID="flUpload" runat="server" CssClass="form-control form-control-sm"  onchange="ShowImagePreview(this);" ClientIDMode="Static" />

                                            </div>

                                            <div class="form-group col-4 col-md-4 mt-3 pt-1">
                                                File in Use [<asp:Label ID="lblfileName" Text="File Name" runat="server"></asp:Label>]
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-8 col-md-8">
                                                <asp:Label ID="lblPreview" runat="server" Text="Preview"></asp:Label>
                                                <asp:Image runat="server" ID="ImagePreview" CssClass="form-control form-control-sm" />
                                            </div>

                                            <div class="form-group col-3 col-md-3 mt-3 pt-2">
                                                <asp:Button ID="btnOpenFile" runat="server" OnClick="btnOpenFile_Click" Visible="true"
                                                    Text="Open File" CssClass="btn btn-sm btn-info " />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-12 col-md-12 text-center">
                                                <asp:Label ID="lblPhotoErrorMsg" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnPhotoCancel" runat="server" Text="Cancel" OnClick="btnPhotoCancel_Click"
                                        CssClass="btn btn-sm btn-secondary " />
                                    <asp:Button ID="btnPhotoSave" runat="server" Visible="true" Text="Save" OnClick="btnPhotoSave_Click"
                                        CssClass="btn btn-sm btn-info" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divEventPhotoPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title"></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="updPnlEventPhotoPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <asp:Image ImageAlign="Middle" ID="imgOpenFile" AlternateText="" runat="server" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
    <asp:HiddenField runat="server" ID="hdnPhotoId" />
    <asp:HiddenField runat="server" ID="hdnFileName" />
    <asp:HiddenField runat="server" ID="hdnPhoto" />
    <asp:HiddenField ID="hdnLetterTemplateId" runat="server" />

    <script type="text/javascript">

        function SuccessMessage(msg, redirection) {
            $("#dvDilog").removeClass("displayNone");
            $("#dvDilog").css("z-index", "1000000");
            $("#lblSucessNotification").html(msg);
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
            return false;
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#dvDilog").css("z-index", "0");
            $("#lblSucessNotification").text('');
            return false;
        }

        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }

        function ShowImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=ImagePreview.ClientID%>').prop('src', e.target.result)
                            .width(210)
                            .height(140);
                };
                reader.readAsDataURL(input.files[0]);
            }
        }

        $('#flUpload').change(function () {
            // alert($(this).val());
            ShowImagePreview(this);
        });



    </script>

</asp:Content>
