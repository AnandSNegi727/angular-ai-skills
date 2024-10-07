<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManagePropertyNetworkRange.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManagePropertyNetworkRange" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        /*To remove extra space in grid*/
        .ighg_ExpansionColumnHeader {
            width: 0px !important;
        }
    </style>

    <script type="text/javascript">
        function isNumber() {
            $('.numeric').keydown(function (event) {
                // Allow special chars + arrows 
                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    // If it's not a number stop the keypress
                    if (event.shiftKey || event.keyCode == 190 || event.keyCode == 110 || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }

                }
            });
            $(".numeric").bind("paste", function (e) {
                return false;
            });
            $(".numeric").bind("drop", function (e) {
                return false;
            });
        }

        $(document).ready(function () {
            isNumber();
        });

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstPropertylst.ClientID %>');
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

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Property Network Range</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstPropertylst" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" DataValueField="GroupId" DataTextField="PropertyName" OnSelectedIndexChanged="lstPropertylst_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <asp:UpdatePanel ID="updNetworkRange" runat="server">
                                    <ContentTemplate>
                                        <div class="card-header">
                                            <div class="card-tools p-3">
                                                <asp:LinkButton ID="btnAddRange" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Group" OnClick="btnAddRange_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="card-body" style="min-height: 500px;">

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <asp:Label ID="lblFromNtAdd" runat="server" Text="From Network Address"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-3 col-md-3">
                                                    <asp:TextBox ID="txtfromOctet1" class="form-control form-control-sm numeric" runat="server" MaxLength="10"></asp:TextBox>
                                                </div>
                                                <div class="col0 col-md0 mt-2">
                                                    <span class="text-bold">*</span>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:TextBox ID="txtfromOctet2" class="form-control form-control-sm numeric" runat="server" MaxLength="10"></asp:TextBox>

                                                </div>
                                                <div class="col0 col-md0 mt-2">
                                                    <span class="text-bold">*</span>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:TextBox ID="txtfromOctet3" class="form-control form-control-sm numeric" runat="server" MaxLength="10"></asp:TextBox>

                                                </div>
                                                <div class="col0 col-md0 mt-2">
                                                    <span class="text-bold">*</span>
                                                </div>
                                                <div class="col-2 col-md-2 mt-1">
                                                    <asp:Label ID="lblXXX" runat="server" Text="XXX"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <asp:Label ID="lblToNtAdd" runat="server" Text="To Network Address"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-3 col-md-3">
                                                    <asp:TextBox ID="txtToOctet1" class="form-control form-control-sm numeric" runat="server" MaxLength="10"></asp:TextBox>
                                                </div>
                                                <div class="col0 col-md0 mt-2">
                                                    <span class="text-bold">*</span>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:TextBox ID="txtToOctet2" class="form-control form-control-sm numeric" runat="server" MaxLength="10"></asp:TextBox>
                                                </div>
                                                <div class="col0 col-md0 mt-2">
                                                    <span class="text-bold">*</span>
                                                </div>
                                                <div class="col-3 col-md-3">
                                                    <asp:TextBox ID="txtToOctet3" class="form-control form-control-sm numeric" runat="server" MaxLength="10"></asp:TextBox>
                                                </div>
                                                <div class="col0 col-md0 mt-2">
                                                    <span class="text-bold">*</span>
                                                </div>
                                                <div class="col-2 col-md-2 mt-1">
                                                    <asp:Label ID="lblXXX2" runat="server" Text="XXX"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12">
                                                    <ig:WebHierarchicalDataGrid ID="whdgViewIPRangeGrid" runat="server" Width="100%"
                                                        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False" EnableAjax="false"
                                                        DataKeyFields="ID" Key="ID" ShowHeader="true">
                                                        <Columns>
                                                            <ig:BoundDataField DataFieldName="ID" Hidden="true" Key="ID" Header-Text="ID" Width="0px">
                                                                <Header Text="ID"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="PropertyID" Hidden="true" Key="PropertyID" Header-Text="PropertyID" Width="0px">
                                                                <Header Text="PropertyID"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="FromNetworkAddress" Key="FromNetworkAddress" CssClass="linkcolor">
                                                                <Header Text="From Network Address"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="ToNetworkAddress" DataFieldName="ToNetworkAddress" Hidden="false">
                                                                <Header Text="To Network Address" />
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField Key="CreatedDate" DataFieldName="CreatedDate" Hidden="false">
                                                                <Header Text="Created Date" />
                                                            </ig:BoundDataField>
                                                            <ig:TemplateDataField Key="EditChild" Header-Text="Deleted">
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="imgbtnDelete" runat="server" Visible='<%# Eval("FieldVisibility") %>' AlternateText="Delete"
                                                                        OnCommand="imgbtnDelete_Command" CssClass="btn btn-tool bg-danger" ToolTip="Delete"
                                                                        CommandArgument='<%# Eval("ID") %>' OnClientClick="return confirm('Are you sure, you want to delete?');">
                                                                        <i class="fa fa-trash"></i>     
                                                                    </asp:LinkButton>
                                                                    <asp:HiddenField ID="hdnEventScheduleID" runat="server" Value='<%# Eval("ID")%>' />
                                                                </ItemTemplate>
                                                            </ig:TemplateDataField>

                                                        </Columns>
                                                        <Behaviors>
                                                            <ig:EditingCore Enabled="false" EnableInheritance="false" AutoCRUD="false">
                                                                <Behaviors>
                                                                    <ig:RowDeleting EnableInheritance="true" />
                                                                    <ig:RowAdding EnableInheritance="false">
                                                                    </ig:RowAdding>
                                                                </Behaviors>
                                                            </ig:EditingCore>
                                                            <ig:Selection RowSelectType="Single" CellClickAction="Cell" Enabled="true">
                                                                <AutoPostBackFlags CellSelectionChanged="True" />
                                                            </ig:Selection>
                                                            <ig:Paging PageSize="7">
                                                            </ig:Paging>
                                                            <ig:Sorting>
                                                            </ig:Sorting>
                                                            <ig:Filtering>
                                                                <ColumnFilters>
                                                                </ColumnFilters>
                                                            </ig:Filtering>
                                                        </Behaviors>
                                                        <EmptyRowsTemplate>
                                                            <span>No Data Found</span>
                                                        </EmptyRowsTemplate>
                                                    </ig:WebHierarchicalDataGrid>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info" Text="Save" />
                                            <asp:Button ID="btnCancel" runat="server" OnClick="btnCancel_Click" CssClass="btn btn-sm btn-secondary" Text="Cancel" />
                                        </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>

                        </div>
                    </div>
                </div>
        </div>
    </div>
    <asp:HiddenField ID="hdnPropertyId" runat="server" Visible="false" />
            <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
