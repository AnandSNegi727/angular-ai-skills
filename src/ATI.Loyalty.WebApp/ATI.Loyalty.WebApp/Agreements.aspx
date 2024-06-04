<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Agreements.aspx.cs" Inherits="ATI.Loyalty.WebApp.Agreements"
    EnableEventValidation="false" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<html xmlns="http://www.w3.org/1999/xhtml">

<head id="Head1" runat="server">    
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <title></title>
    <style type="text/css">
        .igg_pager
        {
            padding-top:0px!important;
            height:20px!important;
        }
    </style>
    <script type="text/javascript">
        function StopParent() {
            parent.idStopTimer.click();
        }

        function CallPopUp(Title) {
            switch (Title) {
                case 'ADDAGREEMENT':
                    parent.showModelPopup('Add Agreement', 'AddAgreement.aspx?Child=0', '', '', '', '580px');                    
                    break;

                case 'VIEWAGREEMENT':
                    parent.showModelPopup('View Agreement', 'AddAgreement.aspx?Child=1', '', '', '', '580px');                    
                    break;
            }
        }
    </script>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-12 col-md-12">
                                <ig:WebDataGrid ID="agreementGrid" BorderStyle="Solid" runat="server" Width="100%" HeaderCaptionCssClass="text-white"
                                    ShowHeader="true" Height="350px" InitialDataBindDepth="-1" AutoGenerateBands="False"
                                    AutoGenerateColumns="False" Border="0" CellPadding="0" StyleSetName="Default"
                                    OnInitializeRow="carrierGrid_InitializeRow" EnableDataViewState="True" OnPageIndexChanged="agreementGrid_PageIndexChanged" OnColumnSorted="agreementGrid_ColumnSorted"
                                    OnDataFiltered="agreementGrid_DataFiltered">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="AgreementId" Key="ID" Hidden="true" HtmlEncode="false">
                                            <Header Text="AgreementId" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Property" Key="Property" HtmlEncode="false">
                                            <Header Text="Property" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="AgreementName" Key="AgreementName" HtmlEncode="false">
                                            <Header Text="Name" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Carrier" Key="Carrier" HtmlEncode="false">
                                            <Header Text="Carrier" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Operator" Key="Operator" HtmlEncode="false">
                                            <Header Text="Operator" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="DateCreated" Key="DateCreated" HtmlEncode="false">
                                            <Header Text="Date Created" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="User" Key="User" HtmlEncode="false">
                                            <Header Text="User" CssClass="grid-header"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Sorting>
                                        </ig:Sorting>
                                        <ig:Filtering>
                                            <ColumnFilters>
                                            </ColumnFilters>
                                        </ig:Filtering>
                                        <ig:Paging PageSize="10" >
                                        </ig:Paging>
                                        <ig:ColumnResizing Enabled="true">
                                        </ig:ColumnResizing>                                        
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                        </ig:Selection>
                                    </Behaviors>
                                    <EmptyRowsTemplate>
                                        <span>No Data Found</span>
                                    </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
                        </div>
                    </div>

                    <div class="card-footer">
                        <div class="row">
                            <div class="col col-md text-left">
                                <div class="btn-group btn-group-toggle" data-toggle="buttons">
                                    <label id="lblActve" runat="server" class="btn bg-olive active">
                                        <asp:LinkButton ID="lnkActive" runat="server" OnClick="lnkActive_Click">Active</asp:LinkButton>
                                    </label>
                                    <label id="lblInactve" runat="server" class="btn bg-olive">
                                        <asp:LinkButton ID="lnkInactive" runat="server" OnClick="lnkInactive_Click">InActive</asp:LinkButton>
                                    </label>
                                    <label id="lblAll" runat="server" class="btn bg-olive">
                                        <asp:LinkButton ID="lnkAll" runat="server" OnClick="lnkAll_Click">All</asp:LinkButton>
                                    </label>
                                </div>
                            </div>

                            <div class="col col-md text-right">
                                <asp:Button ID="btnView" runat="server" CssClass="btn btn-info btn-sm" Text="View" OnClick="btnView_Click" />
                                <asp:Button ID="btnAddAgreement" runat="server" CssClass="btn btn-sm btn-secondary" Text="Add Agreement" OnClick="btnAddAgreement_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</body>
</html>
