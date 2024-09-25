<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BulkBalanceExpiration.aspx.cs" Inherits="ATI.Loyalty.WebApp.BulkBalanceExpiration" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Assembly="AjaxControlToolkit, Version=19.1.0.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="js/IDScan/jquery-1.5.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstBuckets.ClientID %>');
            var tb = document.getElementById('<%= txtBucketFilter.ClientID %>');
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
        function OtltsgrantedSearch() {

            var selectionEl = document.getElementById('<%= lstBucketsExp.ClientID %>');
            var tb = document.getElementById('<%= txtFilter2.ClientID %>');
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
    <style type="text/css">
        .GrdView {
       border:solid;border-color:#e6e6e6; padding-top:10Px;
    }
   </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("Heading") %></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="col-12 col-md-12">
                    <asp:UpdatePanel ID="pnlBalanceExpire" runat="server">
                        <ContentTemplate>
                            <div class="row card-body"></div>
                            <div class="row card-body">
                                <div class="col col-md col-sm form-group">
                                    <asp:Label ID="lblBucketToExpire" Text="<%$Resources:lblBucketToExpireTxt %>" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtBucketFilter" class="form-control form-control-sm" placeholder="Search" runat="server" onkeyup="SearchList()" onsearch="SearchList()" TabIndex="1"></asp:TextBox>
                                    <asp:ListBox ID="lstBuckets" runat="server" Visible="true" Style="height: 200px;" CssClass="form-control form-control-sm"
                                        DataTextField="Name" DataValueField="ID" SelectionMode="Multiple" TabIndex="3"></asp:ListBox>
                                </div>
                                <div style="height: 200px; margin-top: 67Px;">
                                    <div class="form-group">
                                        <div class="row">
                                            <asp:LinkButton runat="server" ID="btnAddOne2" class="btn h-auto w-auto" OnClick="BtnAdd_Click" TabIndex="5">
                                                           <i class="fa fa-2x fa-step-forward text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="row">
                                            <asp:LinkButton runat="server" ID="btnAddAll2" class="btn h-auto w-auto" OnClick="BtnAddall_Click" TabIndex="6">
                                                         <i class="fa fa-2x fa-fast-forward text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="row">
                                            <asp:LinkButton runat="server" ID="btnRemoveAll2" class="btn h-auto w-auto" OnClick="BtnRemoveall_Click" TabIndex="7">
                                                             <i class="fa fa-2x fa-fast-backward text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                        <div class="row">
                                            <asp:LinkButton runat="server" ID="btnRemoveOne2" class="btn h-auto w-auto" OnClick="BtnRemove_Click" TabIndex="8">
                                                           <i class="fa fa-2x fa-step-backward text-info"></i>
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                                <div class="col col-md col-sm form-group">
                                    <asp:Label ID="lblExpireBucket" Style="color: white" Text="blank" runat="server"></asp:Label>
                                    <asp:TextBox ID="txtFilter2" class="form-control form-control-sm" placeholder="Search" runat="server" onkeyup="OtltsgrantedSearch()" onsearch="OtltsgrantedSearch()" TabIndex="2"></asp:TextBox>
                                    <asp:ListBox ID="lstBucketsExp" runat="server" Visible="true" Style="height: 200px;" CssClass="form-control form-control-sm"
                                        DataTextField="Name" DataValueField="ID" SelectionMode="Multiple" TabIndex="4"></asp:ListBox>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-5 col-md-5"></div>
                                <div class="col-7 col-md-7">
                                    <asp:Label ID="lblError" Text="" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="form-group row">
                                <div class="card-body">
                                    <div class="col-12 col-md-12">
                                        <asp:Label ID="Label1" Text="Upload File " runat="server"></asp:Label>
                                        <asp:FileUpload runat="server" ID="btnUploadFile" Text="<%$Resources:btnUploadFileTxt %>" Style="overflow: hidden;white-space:nowrap; width:250Px;"></asp:FileUpload>
                                        <asp:LinkButton ID="lbDownloadSampleXls" runat="server" OnClick="lbDownloadSampleXls_Click" Text="<%$Resources:TmpTelateText %>"></asp:LinkButton>
                                    </div>
                                </div>
                            </div>
                             <div class="row form-group">
                                 <div class="card-body">
                                <div class="col-7 col-md-7 GrdView">
                                    <asp:GridView ID="gvBulkExpiration" runat="server" AutoGenerateColumns="false" ShowHeader="true" ShowHeaderWhenEmpty="true" Width="100%"
                                        CellPadding="3"
                                        GridLines="None" Visible="true"
                                        DataKeyNames="RunID" SelectedIndex="-1"                                       
                                        CssClass="table table-head-fixed text-nowrap scroll-y" onrowdatabound="gvBulkExpiration_RowDataBound"
                                         OnRowCommand="gvBulkExpiration_RowCommand">
                                        <Columns>                                          
                                            <asp:BoundField DataField="ProcessedCount" HeaderText="<%$Resources:GridViewHeader1 %>"  ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />
                                            <asp:BoundField DataField="ErrorCount" HeaderText="<%$Resources:GridViewHeader2 %>" ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />                                            
                                            <asp:TemplateField Visible="true" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="Downloadfile" runat="server" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>' Text="<%$Resources:GrdDownLoadTxt %>" ></asp:LinkButton>
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    Error File
                                                </HeaderTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                     </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-12 col-md-12 text-right">
                                    <asp:Button ID="btnSave" runat="server" Text="<%$Resources:btnSave %>" CssClass="btn btn-info btn-sm" Height="35px" OnClick="btnSave_Click" TabIndex="9" />
                                    <asp:Button ID="btnRemoveExp" runat="server" Text="<%$Resources:btnRemoveExp %>" CssClass="btn btn-sm btn-danger" Height="35px" OnClick="btnRemoveExp_Click" TabIndex="10" />
                                    <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:btnCancel %>" CssClass="btn btn-sm btn-secondary" Height="35px" OnClick="btnCancel_Click" TabIndex="11" />
                                </div>
                            </div>

                        </ContentTemplate>
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSave" />
                            <asp:PostBackTrigger ControlID="btnRemoveExp" />
                            <asp:PostBackTrigger ControlID="lbDownloadSampleXls" />
                             <asp:PostBackTrigger ControlID="gvBulkExpiration" />    
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>
     <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
