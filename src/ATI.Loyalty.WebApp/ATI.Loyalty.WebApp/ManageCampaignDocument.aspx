<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageCampaignDocument.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCampaignDocument" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
    
    <style type="text/css">
        .required:after {
            color: red;
            content: ' *';
        }
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Campaign Documents </h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlEvent" runat="server" CssClass="GoLeft W200 " DefaultButton="btnApplyFilter">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                    <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                    <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>

                                <asp:TextBox ID="txtFilter" runat="server" CssClass="form-control form-control-sm mt-1" placeholder="Search"></asp:TextBox>
                                <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                                    ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px; display: none;"
                                    OnClick="btnApplyFilter_Click" />

                                <asp:ListBox ID="lstType" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True"
                                    Style="height: 320px;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>

                                <asp:HiddenField ID="hdnActiveFilter" runat="server" />
                                <asp:HiddenField ID="hdnLetterTemplateId" runat="server" />
                            </asp:Panel>
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Campaign Document Details </h3>
                                    <div class="card-tools">
                                        <asp:LinkButton ID="lnkAddPhoto" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Tier Commission" OnClick="btnAddPhoto_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-body">

                                    <asp:Panel ID="pnlEventPhotoseDetail" runat="server" CssClass="GoLeft">
                                        <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    <asp:Label ID="lblName" runat="server" Text="Name:" CssClass="required"></asp:Label>
                                                    <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm" MaxLength="100"></asp:TextBox>
                                                </div>
                                                <div class="col col-md">
                                                    <asp:Label ID="lblDescription" runat="server" Text="Description:"></asp:Label>
                                                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control form-control-sm" Height="70px" TextMode="MultiLine"></asp:TextBox>
                                                </div>
                                                <div class="col-2 col-md-2 mt-3">
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row form-group">
                                                <div class="col col-md">
                                                    <asp:Label ID="lblUploadFile" runat="server" Text="Upload File:" CssClass="required"></asp:Label>
                                                    <asp:FileUpload ID="flUpload" CssClass="form-control form-control-sn" runat="server" onchange="ShowImagePreview(this);" ClientIDMode="Static" />
                                                </div>
                                                <div class="col col-md">
                                                    <asp:Label ID="lblPreview" runat="server" Text="Preview"></asp:Label>
                                                    <asp:Image runat="server" ID="ImagePreview" Height="164px" Width="290px" style="display:block;" />
                                                    File in Use [<asp:Label ID="lblfileName" Text="File Name" runat="server"></asp:Label>]
                                                </div>
                                                <div class="col-2 col-md-2 mt-3 pt-1">
                                                    <asp:Button ID="btnOpenFile" runat="server" OnClick="btnOpenFile_Click" Visible="true" Text="Open File" CssClass="btn btn-block btn-primary " />
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col col-md text-center">
                                                    <asp:Label ID="lblPhotoErrorMsg" runat="server" CssClass="error"></asp:Label>
                                                </div>
                                            </div>
                                            <div>
                                                <ig:WebDialogWindow ID="wdwOpenFile" runat="server" Modal="True" WindowState="Hidden"
                                                    Moveable="False" Height="500px" Width="600px" InitialLocation="Centered">
                                                    <ContentPane>
                                                        <Template>
                                                            <asp:Image ImageAlign="Middle" ID="imgOpenFile" AlternateText="" runat="server" />
                                                        </Template>
                                                    </ContentPane>
                                                    <Header CaptionText="Open File" BackColor="#91191c">
                                                    </Header>
                                                    <AutoPostBackFlags WindowStateChange="On" />
                                                </ig:WebDialogWindow>

                                                <asp:HiddenField runat="server" ID="hdnPhotoId" />
                                                <asp:HiddenField runat="server" ID="hdnFileName" />
                                                <asp:HiddenField runat="server" ID="hdnPhoto" />

                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>

                                </div>
                            </div>

                        </div>
                    </div>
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

    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />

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
            var fileName = $(this).val();
            var ext = fileName.substring(fileName.lastIndexOf('.') + 1);
            if (ext.toUpperCase() == "JPG" || ext.toUpperCase() == "JPEG") {
                $('#<%=ImagePreview.ClientID%>').show();
                    ShowImagePreview(this);
                }
                else if (ext.toUpperCase() == "DOC" || ext.toUpperCase() == "DOCX") {
                    $('#<%=ImagePreview.ClientID%>').prop('src', "Images/FileIcon/word.png")
                        .width(130)
                        .height(130);
                }
                else if (ext.toUpperCase() == "PDF") {
                    $('#<%=ImagePreview.ClientID%>').prop('src', "Images/FileIcon/pdf.jpg")
                        .width(130)
                        .height(130);
                }
                else if (ext.toUpperCase() == "TXT") {
                    $('#<%=ImagePreview.ClientID%>').prop('src', "Images/FileIcon/txt.jpg")
                        .width(130)
                        .height(130);
                }
                else if (ext.toUpperCase() == "CSV" || ext.toUpperCase() == "XLS" || ext.toUpperCase() == "XLSX") {
                    $('#<%=ImagePreview.ClientID%>').prop('src', "Images/FileIcon/excel.png")
                        .width(130)
                        .height(130);
                }
                else {
                    $('#<%=ImagePreview.ClientID%>').hide();
            }
        });



    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
