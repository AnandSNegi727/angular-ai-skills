<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageMobileDevice.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageMobileDevice" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">   


    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Mobile Devices</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                         <div class="col-3">    
                             <div>
                                 <asp:DropDownList ID="ddlStts" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStts_SelectedIndexChanged" AutoPostBack="true">
                                     <asp:ListItem Text="All" Value="ALL" Selected="true"></asp:ListItem>
                                     <asp:ListItem Text="Active" Value="A"></asp:ListItem>
                                     <asp:ListItem Text="Inactive" Value="I"></asp:ListItem>
                                     <asp:ListItem Text="Pending" Value="P"></asp:ListItem>
                                 </asp:DropDownList>

                                 <div class="input-group input-group-sm mt-1">
                                      <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                         CssClass="form-control"></asp:TextBox>
                                     <span class="input-group-append">
                                         <asp:LinkButton runat="server" ID="btnApplyFilter" CssClass="btn btn-info btn-flat" OnClick="btnApplyFilter_Click">
                                                <i class="fa fa-search mt-1" title="Search"></i>
                                         </asp:LinkButton>
                                     </span>
                                 </div>
                                 
                                 <asp:GridView runat="server" ID="grdMobileDevice" AllowPaging="false" PageSize="22" BackColor="white"
                                     OnPageIndexChanging="grdMobileDevice_OnPageIndexChanging" AutoGenerateColumns="False"
                                     DataKeyNames="DeviceID" ShowHeader="False" ShowFooter="True" OnRowCommand="grdMobileDevice_OnRowCommand"
                                     GridLines="None" Width="100%" Height="455px">
                                     <Columns>
                                         <asp:TemplateField>
                                             <ItemTemplate>
                                                 <%#Eval("DeviceName") %>
                                                 <asp:HiddenField runat="server" Value='<%#Eval("DeviceID")%>' ID="hdnID" />
                                             </ItemTemplate>
                                         </asp:TemplateField>
                                     </Columns>
                                     <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                     <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                     <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                         NextPageText="Next" LastPageText="Last" />
                                 </asp:GridView>
                                 
                             </div>
                         </div>
                        <div class="col-9">
                            <div class="card">
                                <div class="card-body">
                                    <asp:Panel runat="server" ID="pnlDefinition">
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <span>Device ID</span>
                                                <asp:Label runat="server" ID="lblUDID"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <span class="required">Device Name</span>
                                                <asp:TextBox runat="server" ID="txtDeviceName" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <span>Device Ownership</span>
                                                <asp:DropDownList runat="server" ID="ddlDeviceOwnership" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <span>Device Type</span>
                                                <asp:DropDownList runat="server" ID="ddlDeviceType" CssClass="form-control form-control-sm"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <span>Status</span>
                                                <asp:DropDownList runat="server" ID="ddlStatus" CssClass="form-control form-control-sm"></asp:DropDownList>
                                                <asp:Label runat="server" ID="lblDateActivated"></asp:Label>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <span>Description</span>
                                                <asp:TextBox runat="server" ID="txtDescription" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4">
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-12 col-md-12">
                                                <ig:WebDataGrid ID="wdgDeviceActionLogs" runat="server" Width="100%"
                                                    Height="200px" InitialDataBindDepth="-1" EnableDataViewState="True"
                                                    AutoGenerateBands="False" AutoGenerateColumns="False" Border="0"
                                                    CellPadding="0" DataKeyFields="ActionLogId" key="ActionLogId"
                                                    StyleSetName="Default">
                                                    <Columns>
                                                        <ig:BoundDataField DataFieldName="ActionLogId" Key="ActionLogId" Hidden="true"></ig:BoundDataField>
                                                        <ig:BoundDataField Width="80" DataFieldName="LogUser" Key="LogUser">
                                                            <Header Text="User ID"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="LogMessage" Key="LogMessage">
                                                            <Header Text="Function"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Width="80" DataFieldName="LogDate" Key="LogDate" DataFormatString="{0:MM/dd/yyyy HH:mm}">
                                                            <Header Text="Date/Time"></Header>
                                                        </ig:BoundDataField>
                                                    </Columns>
                                                    <Behaviors>
                                                        <ig:Filtering EnableInheritance="True"></ig:Filtering>
                                                        <ig:ColumnResizing Enabled="true">
                                                            <ColumnSettings>
                                                                <ig:ColumnResizeSetting EnableResize="true" />
                                                            </ColumnSettings>
                                                        </ig:ColumnResizing>
                                                    </Behaviors>
                                                </ig:WebDataGrid>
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
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
</asp:Content>
