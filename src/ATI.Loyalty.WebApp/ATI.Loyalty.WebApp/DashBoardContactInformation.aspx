<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DashBoardContactInformation.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.DashBoardContactInformation" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>
<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">

    <script type="text/javascript">
        function StopParent() {
            //parent.IdStopTimer.click();
        }

        function ShowUpdateAddressContactPopup(id) {
            showModelPopupWithSize('Update Contact Information - Address', 'UpdateContactInformationMail_PopUp.aspx?Child=0&id=' + id + '&Tag=ContactInfo', '', '440px', '900px');
        }
        function ShowUpdateEmailContactPopup(id) {
            showModelPopupWithSize('Update Contact Information - Email', 'UpdateContactInformationEMail_PopUp.aspx?Child=0&id=' + id + '&Tag=ContactInfo', '', '300px', '900px');
        }
        function ShowUpdateTelephoneContactPopup(id) {
            showModelPopup('Update Contact Information - Phone', 'UpdateTelephoneContactInfo_popup.aspx?Child=0&id=' + id + '&Tag=ContactInfo', '', '', '', '255px');
        }

        function ShowUpdateSMSContactPopup(id) {
            showModelPopup('Update Contact Information - SMS', 'UpdateContactInformationSMS_PopUp.aspx?Child=0&id=' + id + '&Tag=ContactInfo', '', '', '', '255px');
        }
        function ShowUpdateSocialContactPopup(id) {
            showModelPopup('Update Contact Information - Social', 'UpdateContactInformation_PopUP.aspx?Child=0&id=' + id + '&Tag=ContactInfo', '', '', '', '255px');
        }

        function AddressPerferredChange(self) {
            var wdg = $find("<%=wdgPhysicalAddress.ClientID%>");

            for (i = 0; i < wdg.get_rows().get_length(); i++) {
                //Get the cell. Notethat the cell index should be modified with 
                //respect to your radio button column
                var cell = wdg.get_rows().get_row(i).get_cell(8);
                var cellEl = cell.get_element();

                // Get the radio button element itself
                var radio = $(cellEl).find("input[type='radio']");
                radio.prop('checked', false);
            }
            self.checked = true;
        }

        function EmailPerferredChange(self) {
            var wdg = $find("<%=WdgEmailAddress.ClientID%>");

            for (i = 0; i < wdg.get_rows().get_length(); i++) {
                //Get the cell. Notethat the cell index should be modified with 
                //respect to your radio button column
                var cell = wdg.get_rows().get_row(i).get_cell(3);
                var cellEl = cell.get_element();

                // Get the radio button element itself
                var radio = $(cellEl).find("input[type='radio']");
                radio.prop('checked', false);
            }
            self.checked = true;
        }

        function PhonePerferredChange(self) {

            var wdg = $find("<%=wdgPhone.ClientID%>");

            for (i = 0; i < wdg.get_rows().get_length(); i++) {
                //Get the cell. Notethat the cell index should be modified with 
                //respect to your radio button column
                var cell = wdg.get_rows().get_row(i).get_cell(3);
                var cellEl = cell.get_element();

                // Get the radio button element itself
                var radio = $(cellEl).find("input[type='radio']");
                radio.prop('checked', false);
            }
            self.checked = true;
        }

        function SocialPerferredChange(self) {
            var wdg = $find("<%=wdgSocial.ClientID%>");

            for (i = 0; i < wdg.get_rows().get_length(); i++) {
                //Get the cell. Notethat the cell index should be modified with 
                //respect to your radio button column
                var cell = wdg.get_rows().get_row(i).get_cell(3);
                var cellEl = cell.get_element();

                // Get the radio button element itself
                var radio = $(cellEl).find("input[type='radio']");
                radio.prop('checked', false);
            }
            self.checked = true;
        }


        function SMSPerferredChange(self) {
            var wdg = $find("<%=wdgSMS.ClientID%>");

            for (i = 0; i < wdg.get_rows().get_length(); i++) {
                //Get the cell. Notethat the cell index should be modified with 
                //respect to your radio button column
                var cell = wdg.get_rows().get_row(i).get_cell(3);
                var cellEl = cell.get_element();

                // Get the radio button element itself
                var radio = $(cellEl).find("input[type='radio']");
                radio.prop('checked', false);
            }
            self.checked = true;
        }

        function LoadPlayerDashBoard() {
            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        function wdgPhysicalAddress_RowSelectionChanged(webDataGrid, evntArgs) {
            Validate();
        }

        function WdgEmailAddress_RowSelectionChanged(webDataGrid, evntArgs) {
            DeleteValidate();
        }

        function wdgPhone_RowSelectionChanged(webDataGrid, evntArgs) {
            DeleteValidate();

        }

        function wdgSocial_RowSelectionChanged(webDataGrid, evntArgs) {
            Validate();
        }
        function wdgSMS_RowSelectionChanged(webDataGrid, evntArgs) {
            Validate();
        }

        function DeleteValidate() {
            var objPermission = $('#<%=hdnEditContactPermission.ClientID %>').val();
            if (objPermission.toUpperCase() == "FALSE") {
                $('#<%=btnEdit.ClientID%>').prop('disabled', true);
                $('#<%= btnDelete.ClientID%>').hide();
                $('#<%= btnDelete.ClientID%>').prop('disabled', true);
            } else {
                $('#<%= btnEdit.ClientID%>').prop('disabled', false);
                $('#<%= btnDelete.ClientID%>').show();
                $('#<%= btnDelete.ClientID%>').prop('disabled', false);
            }
            var objEditCrPermission = $('#<%=hdnEditInfoPermission.ClientID %>').val();
            var objIsCredit = $('#<%=hdnIsCredit.ClientID %>').val();
            if (objIsCredit.toUpperCase() == "TRUE" && objEditCrPermission.toUpperCase() == "FALSE")
            {
                $('#<%= btnEdit.ClientID%>').prop('disabled', true);
                $('#<%= btnDelete.ClientID%>').prop('disabled', true);
            }
            var objIsContactRequired = $('#<%=hdnIsContactRequired.ClientID %>').val();
            if (objIsContactRequired.toUpperCase() == "TRUE") {
                $('#<%= btnDelete.ClientID%>').prop('disabled', true);
            }
        }

        function Validate() {
            var objPermission = $('#<%=hdnEditContactPermission.ClientID %>').val();
            var objEditCrPermission = $('#<%=hdnEditInfoPermission.ClientID %>').val();
            var objIsCredit = $('#<%=hdnIsCredit.ClientID %>').val();
            if (objPermission.toUpperCase() == "FALSE") {
                $('#<%=btnEdit.ClientID%>').prop('disabled', true);
                $('#<%=btnDelete.ClientID%>').prop('disabled', true);
            } else if (objIsCredit.toUpperCase() == "TRUE" && objEditCrPermission.toUpperCase() == "FALSE") {
                $('#<%= btnEdit.ClientID%>').prop('disabled', true);
                $('#<%=btnDelete.ClientID%>').prop('disabled', true);
            } else
                $('#<%= btnEdit.ClientID%>').prop('disabled', false);
                $('#<%=btnDelete.ClientID%>').prop('disabled', false);

            var objIsContactRequired = $('#<%=hdnIsContactRequired.ClientID %>').val();
            if (objIsContactRequired.toUpperCase() == "TRUE") {
                $('#<%= btnDelete.ClientID%>').prop('disabled', true);
            }
        }

        function DeleteConfirmation() {
            var isPnlPhoneVisible = $('#<%= pnlPhone.ClientID%>').is(":visible");
            var isPnlEmailVisible = $('#<%= pnlEmailAddress.ClientID%>').is(":visible");
            if (isPnlPhoneVisible || isPnlEmailVisible) {
                return true;
            }
            if (!confirm('Are you sure you want to delete?'))
                return false;
        }

        function RefreshPage() {
            location.reload();
        }

        function ValidateGridEditPermissions() {
            var objPermission = $('#<%=hdnEditContactPermission.ClientID %>').val();
            var isDisabled = objPermission.toUpperCase() == "FALSE" ? true : false;
            $('#<%=wdgPhysicalAddress.ClientID %>').find("input:checkbox,input:radio").each(function () {
                $(this).attr("disabled", isDisabled);
            });
            $('#<%=WdgEmailAddress.ClientID %>').find("input:checkbox,input:radio").each(function () {
                $(this).attr("disabled", isDisabled);
            });
            $('#<%=wdgPhone.ClientID %>').find("input:checkbox,input:radio").each(function () {
                $(this).attr("disabled", isDisabled);
            });
            $('#<%=wdgSocial.ClientID %>').find("input:checkbox,input:radio").each(function () {
                $(this).attr("disabled", isDisabled);
            });
            $('#<%=wdgSMS.ClientID %>').find("input:checkbox,input:radio").each(function () {
                $(this).attr("disabled", isDisabled);
            });
        }

        $(document).ready(function () {
            $("body").on("click", ".close", function (e) {
                LoadPlayerDashBoard();
            });
            ValidateGridEditPermissions();
        });


    </script>

    <style type="text/css">
        .CrLtMsg {
            font-weight: bold;
            color: red;
        }
        .temporaryAddress {
            color:green;
        }
    </style>
</asp:Content>
<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <asp:HiddenField ID="hdnEditContactPermission" runat="server" />
    <asp:HiddenField ID="hdnEditInfoPermission" runat="server" />
    <asp:HiddenField ID="hdnIsCredit" runat="server" />
    <asp:HiddenField ID="hdnIsContactRequired" runat="server" />
     <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Global Contact Preference</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <asp:Panel ID="pnlTabSection" Width="100%" runat="server" Visible="False" CssClass="border rounded p-1">
                        <asp:Panel ID="pnlAllGrid" Width="100%" runat="server" CssClass="row form-group">
                            <div class="col col-md">
                                <asp:Button ID="btnPhysicalAddress" runat="server" Text="Physical Address" CssClass="btn btn-sm btn-block btn-info"
                                    OnClick="btnCommon_Click" />
                            </div>
                            <div class="col col-md">
                                <asp:Button ID="btnEmailAddress" runat="server" Text="Email Address" CssClass="btn btn-sm btn-block btn-outline-info"
                                    OnClick="btnCommon_Click" />
                            </div>
                            <div class="col col-md">
                                <asp:Button ID="btnPhone" runat="server" Text="Phone" CssClass="btn btn-sm btn-block btn-outline-info" OnClick="btnCommon_Click" />

                            </div>
                            <div class="col col-md">
                                <asp:Button ID="btnSocial" runat="server" Text="Social" CssClass="btn btn-sm btn-block btn-outline-info" OnClick="btnCommon_Click" />

                            </div>
                            <div class="col col-md">
                                <asp:Button ID="btnSMS" runat="server" Text="SMS" CssClass="btn btn-sm btn-block btn-outline-info" OnClick="btnCommon_Click" />
                            </div>

                        </asp:Panel>
                        <asp:Panel ID="pnlPhysical" Width="100%" Visible="True" runat="server" CssClass="row form-group">
                            <div class="col col-md">
                                <ig:WebDataGrid ID="wdgPhysicalAddress" runat="server" Width="100%" Border="0" CellPadding="0"
                                    StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True" DataKeyFields="ID" Height="200px" OnRowSelectionChanged="wdgPhysicalAddress_RowSelectionChanged" OnInitializeRow="wdgPhysicalAddress_InitializeRow">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="AddressType" Key="AddressType" Width="7%">
                                            <Header Text="Type"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Address1" Key="Address1" Width="13%">
                                            <Header Text="Address Line1"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="Address2" Key="Address2" Width="13%">
                                            <Header Text="Address Line2"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="City" Key="City" Width="8%">
                                            <Header Text="City"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="StateCode" Key="StateCode"
                                            Width="8%">
                                            <Header Text="State"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="ZipCode"
                                            Width="12%">
                                            <Header Text="Zip Code"></Header>
                                            <ItemTemplate>
                                                <%# String.IsNullOrEmpty(Eval("ZipPlusFour").ToString()) ? Eval("ZipCode") : String.Format("{0}-{1}", Eval("ZipCode"), Eval("ZipPlusFour"))%>
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:BoundDataField DataFieldName="CountryCode" Key="CountryCode"
                                            Width="8%">
                                            <Header Text="Country"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="OptIn" Width="8%">
                                            <Header Text="Opt In"></Header>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkOpt" runat="server" Checked='<%# Eval("OptIn") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="Preferred" Width="10%">
                                            <Header Text="Preferred"></Header>
                                            <ItemTemplate>
                                                <asp:HiddenField runat="server" Value='<%#Eval("IsTempAddress")%>' ID="hdnIsTempAddress" />
                                                <asp:RadioButton runat="server" Checked='<%#Eval("Preferred")%>' ID="rdbPreferred" onclick="AddressPerferredChange(this)" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="Bad" Width="6%">
                                            <Header Text="Bad"></Header>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkBad" runat="server" Checked='<%# Eval("Bad") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="ContactVerificationStatusId"
                                            Width="8%">
                                            <Header Text="Verified"></Header>
                                            <ItemTemplate>
                                                <asp:ImageButton id="ContactStatusButton" runat="server" ImageAlign="left" Enabled="false" Width="14px" Height="14px" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True"></ig:Filtering>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            <SelectionClientEvents RowSelectionChanged="wdgPhysicalAddress_RowSelectionChanged" />
                                        </ig:Selection>

                                    </Behaviors>
                                    <EmptyRowsTemplate><span>No Data Found</span> </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlEmailAddress" Width="100%" Visible="False" runat="server" CssClass="row form-group">
                            <div class="col col-md">
                                <ig:WebDataGrid ID="WdgEmailAddress" runat="server" Width="100%" Border="0" CellPadding="0" Height="200px"
                                    StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True" DataKeyFields="ID" OnRowSelectionChanged="WdgEmailAddress_RowSelectionChanged" OnInitializeRow="WdgEmailAddress_InitializeRow">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="EmailTypeDesc" Key="EmailTypeDesc" Width="10%">
                                            <Header Text="Type"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="EmailAddress" Key="EmailAddress" Width="24%">
                                            <Header Text="Email Address"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="OptIn" Width="14%">
                                            <Header Text="Opt In"></Header>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkOpt" runat="server" Checked='<%# Eval("OptIn") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="Preferred" Width="14%">
                                            <Header Text="Preferred"></Header>
                                            <ItemTemplate>
                                                <asp:RadioButton runat="server" Checked='<%#Eval("Preferred")%>' ID="rdbPreferred" onclick="EmailPerferredChange(this)" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:BoundDataField Key="ContactStatusDesc" DataFieldName="ContactStatusDesc" Width="14%">
                                            <Header Text="Contact Status"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="ContactVerificationStatusId"
                                            Width="8%">
                                            <Header Text="Verified"></Header>
                                            <ItemTemplate>
                                                 <asp:ImageButton id="ContactStatusButton" runat="server" ImageAlign="left" Enabled="false" Width="14px" Height="14px" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True"></ig:Filtering>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            <SelectionClientEvents RowSelectionChanged="WdgEmailAddress_RowSelectionChanged" />
                                        </ig:Selection>
                                    </Behaviors>
                                    <EmptyRowsTemplate><span>No Data Found</span> </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlPhone" Width="100%" Visible="False" runat="server" CssClass="row form-group">
                            <div class="col col-md">
                                <ig:WebDataGrid ID="wdgPhone" runat="server" Width="100%" Border="0" CellPadding="0" Height="200px"
                                    StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True" DataKeyFields="ID" OnRowSelectionChanged="wdgPhone_RowSelectionChanged">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="PhoneTypeDesc" Key="PhoneTypeDesc" Width="10%">
                                            <Header Text="Type"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="FormattedPhoneNumber" Key="FormattedPhoneNumber" Width="24%">
                                            <Header Text="Phone Number"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="OptIn" Width="14%">
                                            <Header Text="Opt In"></Header>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkOpt" runat="server" Checked='<%# Eval("OptIn") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="Preferred" Width="14%">
                                            <Header Text="Preferred"></Header>
                                            <ItemTemplate>
                                                <asp:RadioButton runat="server" Checked='<%#Eval("Preferred")%>' ID="rdbPreferred" onclick="PhonePerferredChange(this)" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:BoundDataField Key="ContactStatusDesc" DataFieldName="ContactStatusDesc" Width="14%">
                                            <Header Text="Contact Status"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True"></ig:Filtering>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            <SelectionClientEvents RowSelectionChanged="wdgPhone_RowSelectionChanged" />
                                        </ig:Selection>
                                    </Behaviors>
                                    <EmptyRowsTemplate><span>No Data Found</span> </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlSocial" Width="100%" Visible="False" runat="server" CssClass="row form-group">
                            <div class="col col-md">
                                <ig:WebDataGrid ID="wdgSocial" runat="server" Width="100%" Border="0" CellPadding="0" Height="200px"
                                    StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True" DataKeyFields="PlayerSocialID" OnRowSelectionChanged="wdgSocial_RowSelectionChanged">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="Type" Key="Type" Width="10%">
                                            <Header Text="Type"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="AccountIdentifier" Key="AccountIdentifier" Width="24%">
                                            <Header Text="Social Network Account"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="OptIn" Width="14%">
                                            <Header Text="Opt In"></Header>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkOpt" runat="server" Checked='<%# Eval("OptIn") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="Preferred" Width="14%">
                                            <Header Text="Preferred"></Header>
                                            <ItemTemplate>
                                                <asp:RadioButton runat="server" Checked='<%#Eval("Preferred")%>' ID="rdbPreferred" onclick="SocialPerferredChange(this)" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:BoundDataField Key="ContactStatusDesc" DataFieldName="ContactStatusDesc" Width="14%">
                                            <Header Text="Contact Status"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True"></ig:Filtering>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            <SelectionClientEvents RowSelectionChanged="wdgSocial_RowSelectionChanged" />
                                        </ig:Selection>
                                    </Behaviors>
                                    <EmptyRowsTemplate><span>No Data Found</span> </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
                        </asp:Panel>
                        <asp:Panel ID="pnlSMS" Width="100%" Visible="False" runat="server" CssClass="row form-group">
                            <div class="col col-md">
                                <ig:WebDataGrid ID="wdgSMS" runat="server" Width="100%" Border="0" CellPadding="0" Height="200px"
                                    StyleSetName="Default" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                    EnableDataViewState="True" DataKeyFields="PlayerSMSID" OnRowSelectionChanged="wdgSMS_RowSelectionChanged">
                                    <Columns>
                                        <ig:BoundDataField DataFieldName="Type" Key="Type" Width="10%">
                                            <Header Text="Type"></Header>
                                        </ig:BoundDataField>
                                        <ig:BoundDataField DataFieldName="FormattedPhoneNumber" Key="FormattedPhoneNumber" Width="24%">
                                            <Header Text="SMS Account"></Header>
                                        </ig:BoundDataField>
                                        <ig:TemplateDataField Key="OptIn" Width="14%">
                                            <Header Text="Opt In"></Header>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkOpt" runat="server" Checked='<%# Eval("OptIn") %>' />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:TemplateDataField Key="Preferred" Width="14%">
                                            <Header Text="Preferred"></Header>
                                            <ItemTemplate>
                                                <asp:RadioButton runat="server" Checked='<%#Eval("Preferred")%>' ID="rdbPreferred" onclick="SMSPerferredChange(this)" />
                                            </ItemTemplate>
                                        </ig:TemplateDataField>
                                        <ig:BoundDataField Key="ContactStatusDesc" DataFieldName="ContactStatusDesc" Width="14%">
                                            <Header Text="Contact Status"></Header>
                                        </ig:BoundDataField>
                                    </Columns>
                                    <Behaviors>
                                        <ig:Activation Enabled="true" />
                                        <ig:Filtering EnableInheritance="True"></ig:Filtering>
                                        <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            <SelectionClientEvents RowSelectionChanged="wdgSMS_RowSelectionChanged" />
                                        </ig:Selection>

                                    </Behaviors>
                                    <EmptyRowsTemplate><span>No Data Found</span> </EmptyRowsTemplate>
                                </ig:WebDataGrid>
                            </div>
                        </asp:Panel>
                        <div class="row form-group">
                            <div class="col col-md text-center">
                                <asp:Label ID="lblCrLtMsg" runat="server" Text="" Visible="false" CssClass="CrLtMsg"></asp:Label>
                            </div>
                        </div>
                        <asp:Panel ID="pnlActionButtons" runat="server" CssClass="row form-group">
                            <div class="col col-md text-right">
                                <asp:UpdatePanel ID="updButtons" runat="server">
                                    <ContentTemplate>
                                        <asp:Button ID="btnAdd" runat="server" Text="ADD" OnClientClick="ShowUpdateAddressContactPopup(0)"
                                            CssClass="btn btn-sm btn-info" />
                                        <asp:Button ID="btnEdit" runat="server" Text="EDIT" CssClass="btn btn-sm btn-primary" OnClick="btnEdit_Click" />
                                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-sm btn-danger" Visible="false" OnClientClick="return DeleteConfirmation();"
                                            OnClick="btnDelete_Click" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>

                            </div>
                        </asp:Panel>
                    </asp:Panel>
                    <div class="row mt-1"></div>
                    <asp:Panel ID="pnlContactInformation" Width="100%" runat="server" CssClass="border rounded p-1">
                        <div class="SubHeader RevColor">
                            <span style="width: 300px; margin-left: 5px; display: inline-block;">Global Contact Preference </span>
                        </div>


                        <div class="row form-group error">
                            <div class="col col-md text-center" id="dvError" runat="server" visible="false">
                            </div>
                        </div>
                        <div id="dvContactInformation" runat="server">
                            <div class="row form-group">
                                <div class="col col-md">
                                    <table cellpadding="3" cellspacing="0" width="100%" style="border-color: #dcdcdc; border-style: solid; border-collapse: collapse;">
                                        <thead>
                                            <tr>
                                                <th class="SubHeader RevColor" width="125">Contact Preference Type
                                                </th>
                                                <th class="SubHeader RevColor" width="50">Preferred
                                                </th>
                                                <th class="SubHeader RevColor" width="150">Preferred Value
                                                </th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:LinkButton ID="lnkPhysicalAddress" runat="server" OnClick="btnCommon_Click"
                                                        Text="Physical Address" CssClass="mrgn-lft5px" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px; text-align: center;">
                                                    <asp:RadioButton ID="optPhysicalAddress" runat="server" GroupName="optPreferred"
                                                        OnCheckedChanged="optGlobalPreference_OnCheckedChanged" AutoPostBack="True" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:Label ID="lblAddress" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:LinkButton ID="lnkEmailAddress" runat="server" OnClick="btnCommon_Click" Text="Email Address"
                                                        CssClass="mrgn-lft5px" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px; text-align: center;">
                                                    <asp:RadioButton ID="optEmailAddress" runat="server" GroupName="optPreferred" OnCheckedChanged="optGlobalPreference_OnCheckedChanged"
                                                        AutoPostBack="True" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:Label ID="lblEmail" runat="server" Style="display: inline-block; word-break: break-all"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:LinkButton ID="lnkPhone" runat="server" OnClick="btnCommon_Click" Text="Phone"
                                                        CssClass="mrgn-lft5px" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px; text-align: center;">
                                                    <asp:RadioButton ID="optPhone" runat="server" GroupName="optPreferred" OnCheckedChanged="optGlobalPreference_OnCheckedChanged"
                                                        AutoPostBack="True" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:Label ID="lblPhone" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr id="rowSocial" runat="server">
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:LinkButton ID="lnkSocial" runat="server" OnClick="btnCommon_Click" Text="Social Network Accounts"
                                                        CssClass="mrgn-lft5px" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px; text-align: center;">
                                                    <asp:RadioButton ID="optSocial" runat="server" GroupName="optPreferred" OnCheckedChanged="optGlobalPreference_OnCheckedChanged"
                                                        AutoPostBack="True" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:Label ID="lblSocialNetwork" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:LinkButton ID="lnkSMS" runat="server" OnClick="btnCommon_Click" Text="SMS" CssClass="mrgn-lft5px" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px; text-align: center;">
                                                    <asp:RadioButton ID="optSMS" runat="server" GroupName="optPreferred" OnCheckedChanged="optGlobalPreference_OnCheckedChanged"
                                                        AutoPostBack="True" />
                                                </td>
                                                <td style="border-color: #dcdcdc; border-width: 1px 1px 0 0; border-style: solid; border-collapse: collapse; margin: 0; padding: 4px;">
                                                    <asp:Label ID="lblSMS" runat="server"></asp:Label>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>

                                </div>
                                <div class="col-3 col-md-3">
                                    <div class="form-check">
                                        <asp:CheckBoxList ID="chkPlayerStatus" runat="server" OnSelectedIndexChanged="chkPlayerStatus_OnSelectedIndexChanged" AutoPostBack="True">
                                        </asp:CheckBoxList>
                                    </div>
                                </div>
                            </div>

                            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblMessage" ClientIDMode="Static" runat="server" CssClass="error"></asp:Label>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                           
                            <div class="row form-group">
                                <div class="col col-md text-right">
                                    <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" Text="Cancel" OnClick="btnCancel_OnClick" />
                                    <asp:Button ID="btnSave" CssClass="btn btn-sm btn-info" runat="server" Text="Save" OnClick="btnSave_OnClick" />
                                </div>
                            </div>

                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
    <div id="mask1">
    </div>
     <asp:LinkButton runat="server" ClientIDMode="Static" ID="lnkEditEnroll" style="display:none" CssClass="displayNone" OnClick="lnkEditEnroll_Click"></asp:LinkButton>
</asp:Content>
