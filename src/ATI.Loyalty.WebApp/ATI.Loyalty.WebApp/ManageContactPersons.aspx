<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest ="false" AutoEventWireup="true" CodeBehind="ManageContactPersons.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageContactPersons" %>

<%@ Register Src="~/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>

<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript">
       
    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Contact Person</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updContactPersonDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageContactPerson" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12s">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-10 col-md-10">
                                                         <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                    </div>
                                                    <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                                        
                                                    </div>
                                                </div> 
                                            </div>
                                            <div class="card-body">
                                                                                            
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary"/>
                                                <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info"/>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:UpdateProgress ID="updateProgress" runat="server">
                            <ProgressTemplate>
                                <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                    <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>    

</asp:Content>
