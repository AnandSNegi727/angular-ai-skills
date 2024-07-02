<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" EnableSessionState="ReadOnly" CodeBehind="VoidBulkUploadAwards.aspx.cs"
    EnableEventValidation="false" Inherits="ATI.Loyalty.WebApp.VoidBulkUploadAwards" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>

<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .modal-dialog {
            max-width: 800px !important;
        }

        .modal-content {
            width: 120% !important;
        }
    </style>
    <script type="text/javascript">

        function ShowWarningModal(title) {
            $("#ViewWarningModal .modal-title").html(title);
            $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        }

        function BatchDetail(sender) {
            $('#<%=batchId.ClientID%>').val(sender.innerText);
        }

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">
                        <asp:Label ID="lblVoidBulkUploadAwards" runat="server" Text="<%$Resources:VOIDBULKUPLOADAWARDS %>"></asp:Label></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <asp:UpdatePanel ID="updPnlBulkUpload" runat="server">
                                    <ContentTemplate>
                                        <div class="card-body" style="min-height: 500px;">

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">

                                                    <asp:GridView runat="server" ID="grdVoidBulkUpload" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                                        CssClass="table table-head-fixed text-nowrap"
                                                        PageSize="10" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="10"
                                                        DataKeyNames="UploadedDate" GridLines="None"
                                                        OnSelectedIndexChanged="grdVoidBulkUpload_SelectedIndexChanged"
                                                        OnPageIndexChanged="grdVoidBulkUpload_PageIndexChanged" OnPageIndexChanging="grdVoidBulkUpload_PageIndexChanging"
                                                        OnRowDataBound="grdVoidBulkUpload_RowDataBound" AllowPaging="true">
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
                                                                            <%= Localize("BATCH_ID") %>
                                                                        </div>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkBtnBatchId" runat="server" OnClientClick="BatchDetail(this);"
                                                                        ToolTip='<%# DataBinder.Eval(Container.DataItem, "BatchID")%>' Text='<%# DataBinder.Eval(Container.DataItem, "BatchID").ToString()%>'>
                                                                    </asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div class="row">
                                                                        <div class="col text-left">
                                                                            <%= Localize("RECORD_COUNT") %>
                                                                        </div>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblRecordCount" runat="server"
                                                                        ToolTip='<%# DataBinder.Eval(Container.DataItem, "RecordCount").ToString()%>'>
                                                                        <%# DataBinder.Eval(Container.DataItem, "RecordCount").ToString()%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div class="row">
                                                                        <div class="col text-left">
                                                                            <%= Localize("INPROGRESS_RECORD_COUNT") %>
                                                                        </div>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblInProgressRecordCount" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "InProgressRecordCount").ToString()%>'>
                                                                         <%# DataBinder.Eval(Container.DataItem, "InProgressRecordCount").ToString()%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div class="row">
                                                                        <div class="col text-left">
                                                                            <%= Localize("PRIVATE") %>
                                                                        </div>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblPrivate" runat="server" Font-Size="Small"
                                                                        ToolTip='<%# Eval("IsPrivate").ToString() == "True" ? Globalize("Y") : Globalize("N") %>'>
                                    <%# Eval("IsPrivate").ToString()  == "True" ? Globalize("Y") : Globalize("N")%>                                                            
                                                                    </asp:Label>
                                                                    <asp:HiddenField ID="hdnIsPrivate" runat="server" Value='<%# Eval("IsPrivate") %>' />
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div class="row">
                                                                        <div class="col text-left">
                                                                            <%= Localize("UPLOADED_BY") %>
                                                                        </div>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <div class="col text-left">
                                                                        <asp:Label ID="lblCreatedBy" runat="server" ToolTip=' <%# DataBinder.Eval(Container.DataItem, "CreatedBy").ToString()%>'>
                                                                            <%# DataBinder.Eval(Container.DataItem, "CreatedBy").ToString().Length > 10 ?  DataBinder.Eval(Container.DataItem, "CreatedBy").ToString().Substring(0,10)+ "..." : DataBinder.Eval(Container.DataItem, "CreatedBy").ToString()%>
                                                                        </asp:Label>
                                                                    </div>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField>
                                                                <HeaderTemplate>
                                                                    <div class="row">
                                                                        <div class="col text-left">
                                                                            <%= Localize("UPLOADED_DATE") %>
                                                                        </div>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label runat="server"
                                                                        ToolTip='<%# FormatGamingDate(DataBinder.Eval(Container.DataItem, "UploadedDate").ToString())%>'>
                                                                         <%# FormatGamingDate(DataBinder.Eval(Container.DataItem, "UploadedDate").ToString())%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>

                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <uc1:ucMessage ID="ucMessage1" runat="server" OnProceed="btnVoidOk_Click" OnCancel="btnVoidCancel_Click" />
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnVoidBatchupload" CssClass="btn btn-sm btn-info" runat="server" OnClick="btnVoidBatchupload_Click" Text="<%$Resources:VOIDBATCHUPLOAD %>" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidDateFormat" runat="server" />
    <asp:HiddenField ID="batchId" runat="server" OnValueChanged="lnkBtnBatchId_OnClick" />
    <uc:Message runat="server" ID="CommonPopup" OnCancel="CommonPopup_Cancel" Visible="false" />

</asp:Content>
