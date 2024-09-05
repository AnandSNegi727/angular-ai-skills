<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    CodeBehind="EVTManageEvents.aspx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTManageEvents" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="ManageMasterEvent" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server"  ClientIDMode="Static">

    

    <!-- Grid Section Starts -->
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Press CTRL + E to Pick Tickets</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-1">
                            <div class="form-check">
                                <asp:CheckBox ID="chkNew" runat="server" Text="New" AutoPostBack="true" Checked="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" AutoPostBack="true" Checked="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkInactive" runat="server" Text="Inactive" AutoPostBack="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                            <div class="form-check">
                                <asp:CheckBox ID="chkExpired" runat="server" Text="Expired" AutoPostBack="true" OnCheckedChanged="chkNew_CheckedChanged" />
                            </div>
                        </div>

                        <div class="col-11">
                            <div class="card">
                                <div class="card-header">
                                    <div>
                                        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row">
                                        <div class="form-group col-12 col-md-12">
                                            <ig:WebDataGrid ID="gridMasterEvent" runat="server" Width="100%" Height="500px" border="0"
                                                CssClass="wordbreak" ShowHeader="true" cellpadding="0" StyleSetName="Default"
                                                initialdatabinddepth="-1" DataKeyFields="EventMasterID" key="EventMasterID" autogeneratebands="False"
                                                AutoGenerateColumns="False" EnableDataViewState="True">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="EventMasterID" Key="EventMasterID" Hidden="true">
                                                        <Header Text="ID"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MasterEventName" Key="MasterEventName">
                                                        <Header Text="Name"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MasterEventCode" Key="MasterEventCode">
                                                        <Header Text="Code"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}">
                                                        <Header Text="Start Date"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy}">
                                                        <Header Text="End Date"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="EventStatus" Key="EventStatus">
                                                        <Header Text="Status"></Header>
                                                    </ig:BoundDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Sorting>
                                                    </ig:Sorting>
                                                    <ig:Activation Enabled="true" />
                                                    <ig:Filtering EnableInheritance="True">
                                                    </ig:Filtering>
                                                    <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="17" FirstPageText="First" EnableInheritance="true"
                                                        LastPageText="Last">
                                                    </ig:Paging>
                                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                    </ig:Selection>
                                                    <ig:ColumnResizing Enabled="true">
                                                    </ig:ColumnResizing>
                                                </Behaviors>
                                                <EmptyRowsTemplate>
                                                    <span>No Data Found</span>
                                                </EmptyRowsTemplate>
                                            </ig:WebDataGrid>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
								 </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnSearchEvent" runat="server" Text="Search" CssClass="btn btn-sm btn-primary" OnClick="btnSearch_Click" />
                                    <asp:Button ID="btnView" runat="server" Text="View" CssClass="btn btn-sm btn-success" OnClick="btnView_OnClick" />
                                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-sm btn-info" OnClick="btnAdd_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <!-- Grid Section Ends -->            
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
