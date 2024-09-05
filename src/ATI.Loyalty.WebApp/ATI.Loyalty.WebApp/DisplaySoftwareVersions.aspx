<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DisplaySoftwareVersions.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DisplaySoftwareVersions" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
    
<asp:Content ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ID="CdpSWVersion">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Software Versions</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body" style="min-height: 500px;">
                    <div class="row">
                        <div class="form-group col-12 col-md-12">
                            <ig:WebDataGrid ID="wdgSWVersions" runat="server" Width="99.8%" Height="100%" Border="0"
                                CellSpacing="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False">
                                <Columns>
                                    <ig:BoundDataField DataFieldName="Name" Key="Name" Header-Text="Component"
                                        Width="40%">
                                        <Header Text="Component"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="version" Key="version" Header-Text="Version" Width="30%">
                                        <Header Text="Version"></Header>
                                    </ig:BoundDataField>
                                    <ig:BoundDataField DataFieldName="InstallationDate" Key="InstallationDate" Header-Text="Installation Date"
                                        Width="30%">
                                        <Header Text="Installation Date"></Header>
                                    </ig:BoundDataField>
                                </Columns>
                                <Behaviors>
                                    <ig:Activation Enabled="true" />
                                    <ig:Paging PageSize="20" QuickPages="2">
                                    </ig:Paging>
                                </Behaviors>
                            </ig:WebDataGrid>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
