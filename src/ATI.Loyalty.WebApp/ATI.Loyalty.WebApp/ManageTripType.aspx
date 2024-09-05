<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageTripType.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageTripType" %>

<%@ Register Src="~/UserControls/uc_ManageTripTabs.ascx" TagPrefix="uc1" TagName="uc_ManageTripTabs" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<asp:Content ID="Content2" ContentPlaceHolderID="cpScripts" runat="server">
    <script type="text/javascript">
        function SearchMechanism(sender) {
            var selectionEl;
            var tb;
            if (sender == 'TripTypeSearch') {
                selectionEl = document.getElementById('<%= lstTripTypeSearch.ClientID %>');
                tb = document.getElementById('<%= txtTripTypeSearch.ClientID %>');
            }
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
                var matchedData = text.indexOf(str) >= 0 ? text : null;
                return matchedData;
            });
            $el.empty().append(newOptions);
        };

        function setTooltip(ev, obj) {
            var text = $(obj).val();
            obj.title = text;
            }        

    </script>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%=Localize("MANAGE_TRIP_DEFINITIONS")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updTrpDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageTrip" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">

                                    <div class="col-3" runat="server" id="divTripTypeSearch">
                                        <asp:TextBox ID="txtTripTypeSearch" onkeyup="SearchMechanism('TripTypeSearch')" onsearch="SearchMechanism('TripTypeSearch')" TextMode="Search" runat="server" placeholder="<%$Resources:SEARCH %>"
                                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                        <asp:ListBox ID="lstTripTypeSearch" OnSelectedIndexChanged="lstTripTypeSearch_SelectedIndexChanged" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 92%; border-top: none;"></asp:ListBox>
                                    </div>

                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-10 col-md-10">
                                                         <uc1:uc_ManageTripTabs runat="server" ID="uc_ManageTripTabs" />
                                                    </div>
                                                    <div class="col-2 col-md-2" style="margin-top: 10PX; position: relative; text-align: right;">
                                                        <asp:LinkButton ID="btnAddTripType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:ADD %>" OnClick="btnAddTripType_Click">
                                                      <i class="fa fa-plus"></i>     
                                                        </asp:LinkButton>
                                                    </div>
                                                </div> 
                                            </div>
                                            <div class="card-body">
                                               <asp:Panel ID="pnlTripType" runat="server">
                                                    <div class="card-body" style="min-height: 120px;">
                                                        <div class="row">
                                                            <div class="form-group col-4 col-md-4">
                                                                <asp:Label ID="lblTripTypeMain" runat="server" CssClass="GoLeft"> <%= Localize("TRIP_TYPE") %> <span style="color: red;"> *</span></asp:Label>
                                                               <asp:TextBox ID="txtTripTypeMain" CssClass="form-control form-control-sm" MaxLength="50" onkeyup="return setTooltip(event, this)"  runat="server" ></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-4 col-md-4">
                                                                <asp:Label ID="lblTripTypeDescriptionMain" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>
                                                                <asp:TextBox ID="txtTripTypeDescriptionMain" CssClass="form-control form-control-sm" MaxLength="50" onkeyup="return setTooltip(event, this)" runat="server" ></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="row" >
                                                            <div class="col-12 col-md-12 text-center">
                                                                <asp:Label ID="lblTripTypeErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>                                                
                                            </div>
                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click"/>
                                                <asp:Button ID="btnSave" runat="server" Text="<%$Resources:SAVE %>" ValidationGroup="Save" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info"/>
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
     <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>


