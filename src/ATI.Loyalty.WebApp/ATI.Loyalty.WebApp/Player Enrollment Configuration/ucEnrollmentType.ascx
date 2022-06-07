<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucEnrollmentType.ascx.cs" Inherits="ATI.Loyalty.WebApp.Player_Enrollment_Configuration.ucEnrollmentType" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
<script type="text/javascript">
    //Search Filter TextBox
    function SearchList() {

        var selectionEl = document.getElementById('<%= lstAccountType.ClientID %>');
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
            var matchedData = text.indexOf(str) >= 0 ? text : null;
            return matchedData;
        });
        $el.empty().append(newOptions);
    };

    function RenderMultiSelectDropDown() {

        $('#<%=lstProperty.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left property-class',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: '<%=Localize("NoneSelectedProperty") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Localize("AllPropertySelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });
    }

    function SetMultiselectDropdown() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }

    $(document).ready(function () {
        RenderMultiSelectDropDown();
        SetMultiselectDropdown();
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            RenderMultiSelectDropDown();
            SetMultiselectDropdown();
        })
    });

</script>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card card-outline">
             <div class="card-header">
                 <h3 class="card-title"><%= Localize("ENROLLMENT_TYPE") %></h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="maximize">
                        <i class="fas fa-expand"></i>
                    </button>
                </div>
            </div>

            <div class="card-body">
                <div class="row form-group">
                    <div class="col-3">
                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" Visible="false" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                            <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                            <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="<%$Resources:SEARCH %>"
                            CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                        <asp:ListBox ID="lstAccountType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                            Style="height: 94%; border-top: none;" OnSelectedIndexChanged="lstAccountType_SelectedIndexChanged"></asp:ListBox>
                    </div>

                    <div class="col-9">
                        <div class="card">
                            <div class="card-header">
                                <div class="card-tools p-2">
                                    <asp:LinkButton ID="btnAddEnrollmentType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:ADD_ENROLLMENT_TYPE %>" OnClick="btnAddEnrollmentType_Click">
                                            <i class="fa fa-plus"></i>     
                                    </asp:LinkButton>
                                </div>
                            </div>
                             
                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblEnrollmentName" runat="server" Text="<%$Resources:ENROLLMENT_NAME %>"></asp:Label>
                                        <asp:TextBox ID="txtEnrollmentName" MaxLength="25" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                    </div>
                                    <div class="col-4 col-md-4 text-left">
                                        <div class="form-group">
                                            <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY %>"></asp:Label>                                            
                                            <asp:ListBox ID="lstProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />                                            
                                        </div>                                        
                                    </div>
                                    <div class="col-4 col-md-4">
                                        <asp:Label ID="lblPropertyName" runat="server" Text="<%$Resources:ACCOUNT_TYPE %>"></asp:Label>
                                        <asp:DropDownList ID="ddlAccountType" runat="server" CssClass="form-control form-control-sm searchable">
                                        </asp:DropDownList>
                                    </div>                                     
                                </div>

                                <div class="row">
                                    <div class="col-4 col-md-4">
                                        <asp:CheckBox runat="server" ID="chkDefault" Text="<%$Resources:DEFAULT %>" ></asp:checkbox>                        
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <table class="table table-head-fixed text-nowrap">
                                            <tr>
                                                <th><%= Localize("INFORMATION_AVAILABLE") %></th>
                                                <th><%= Localize("REQUIRED") %></th>
                                                <th><%= Localize("OPTIONAL") %></th>
                                                <th><%= Localize("NOT_VISIBLE") %></th>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblPlayerIdentity1" runat="server" Text=""></asp:Label>
                                                    <asp:Label ID="lblPlayerSubIdentity1" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnPlayerIdentity1" runat="server" />
                                                    <asp:HiddenField ID="hdnPlayerIdentityCriteria1" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequirePlayerIdentity1" name="PlayerIdentity1" runat="server" />
                                                    <label for="rdoRequirePlayerIdentity1">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalPlayerIdentity1" name="PlayerIdentity1" runat="server" />
                                                    <label for="rdoOptionalPlayerIdentity1">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisiblePlayerIdentity1" name="PlayerIdentity1" runat="server" />
                                                    <label for="rdoVisiblePlayerIdentity1">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblPlayerIdentity2" runat="server" Text=""></asp:Label>
                                                    <asp:Label ID="lblPlayerSubIdentity2" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnPlayerIdentity2" runat="server" />
                                                    <asp:HiddenField ID="hdnPlayerIdentityCriteria2" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequirePlayerIdentity2" runat="server" name="PlayerIdentity2" />
                                                    <label for="rdoRequirePlayerIdentity2">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalPlayerIdentity2" runat="server" name="PlayerIdentity2" />
                                                    <label for="rdoOptionalPlayerIdentity2">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisiblePlayerIdentity2" runat="server" name="PlayerIdentity2" />
                                                    <label for="rdoVisiblePlayerIdentity2">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblGender" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnGender" runat="server" />
                                                    <asp:HiddenField ID="hdnGenderCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireGender" runat="server" name="Gender" />
                                                    <label for="rdoRequireGender">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalGender" runat="server" name="Gender" />
                                                    <label for="rdoOptionalGender">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleGender" runat="server" name="Gender" />
                                                    <label for="rdoVisibleGender">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblOccupation" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnOccupation" runat="server" />
                                                    <asp:HiddenField ID="hdnOccupationCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireOccupation" runat="server" name="Occupation" />
                                                    <label for="rdoRequireOccupation">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalOccupation" runat="server" name="Occupation" />
                                                    <label for="rdoOptionalOccupation">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleOccupation" runat="server" name="Occupation" />
                                                    <label for="rdoVisibleOccupation">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblIdentification" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnIdentification" runat="server" />
                                                    <asp:HiddenField ID="hdnIdentificationCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireIdentification" runat="server" name="Identification"
                                                        style="margin-right: 4px;" /><label for="rdoRequireIdentification"><span><span></span></span></label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalIdentification" runat="server" name="Identification" />
                                                    <label for="rdoOptionalIdentification">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleIdentification" runat="server" name="Identification" />
                                                    <label for="rdoVisibleIdentification">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblAddress" runat="server" Text=""></asp:Label>
                                                    <asp:Label ID="lblSubAddress" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnAddress" runat="server" />
                                                    <asp:HiddenField ID="hdnAddressCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireAddress" runat="server" name="Address" />
                                                    <label for="rdoRequireAddress">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalAddress" runat="server" name="Address" />
                                                    <label for="rdoOptionalAddress">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleAddress" runat="server" name="Address" />
                                                    <label for="rdoVisibleAddress">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblTelephone" runat="server" Text="" name="Telephone"></asp:Label>
                                                    <asp:HiddenField ID="hdnTelephone" runat="server" />
                                                    <asp:HiddenField ID="hdnTelephoneCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireTelephone" runat="server" name="Telephone" />
                                                    <label for="rdoRequireTelephone">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalTelephone" runat="server" name="Telephone" />
                                                    <label for="rdoOptionalTelephone">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleTelephone" runat="server" name="Telephone" />
                                                    <label for="rdoVisibleTelephone">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblEmail" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnEmail" runat="server" />
                                                    <asp:HiddenField ID="hdnEmailCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireEmail" runat="server" name="Email" />
                                                    <label for="rdoRequireEmail">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalEmail" runat="server" name="Email" />
                                                    <label for="rdoOptionalEmail">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleEmail" runat="server" name="Email" />
                                                    <label for="rdoVisibleEmail">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblSocial" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnSocial" runat="server" />
                                                    <asp:HiddenField ID="hdnSocialCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireSocial" runat="server" name="Social" />
                                                    <label for="rdoRequireSocial">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalSocial" runat="server" name="Social" />
                                                    <label for="rdoOptionalSocial">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleSocial" runat="server" name="Social" />
                                                    <label for="rdoVisibleSocial">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblSMS" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnSMS" runat="server" />
                                                    <asp:HiddenField ID="hdnSMSCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireSMS" runat="server" name="SMS" />
                                                    <label for="rdoRequireSMS">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalSMS" runat="server" name="SMS" />
                                                    <label for="rdoOptionalSMS">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleSMS" runat="server" name="SMS" />
                                                    <label for="rdoVisibleSMS">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblPin" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnPin" runat="server" />
                                                    <asp:HiddenField ID="hdnPinCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequirePIN" runat="server" name="Pin" />
                                                    <label for="rdoRequirePIN">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalPIN" runat="server" name="Pin" />
                                                    <label for="rdoOptionalPIN">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisiblePIN" runat="server" name="Pin" />
                                                    <label for="rdoVisiblePIN">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblSSN" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="hdnSSN" runat="server" />
                                                    <asp:HiddenField ID="hdnSSNCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireSSN" runat="server" name="SSN" />
                                                    <label for="rdoRequireSSN">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalSSN" runat="server" name="SSN" />
                                                    <label for="rdoOptionalSSN">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleSSN" runat="server" name="SSN" />
                                                    <label for="rdoVisibleSSN">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td >
                                                    <asp:Label ID="lblEnrollProp" runat="server" Text=""></asp:Label>
                                                    <asp:HiddenField ID="HdnFieldEnrollProp" runat="server" />
                                                    <asp:HiddenField ID="HdnFieldEnrollPropCriteria" runat="server" />
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoRequireEnrollProp" runat="server" name="Enrollment Property" />
                                                    <label for="rdoRequireEnrollProp">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoOptionalEnrollProp" runat="server" name="Enrollment Property" />
                                                    <label for="rdoOptionalEnrollProp">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                                <td>
                                                    <input type="radio" id="rdoVisibleEnrollProp" runat="server" name="Enrollment Property" />
                                                    <label for="rdoVisibleEnrollProp">
                                                        <span><span></span></span>
                                                    </label>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                    </div>
                                </div>

                            </div>

                            <div class="card-footer text-right">
                                <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:Global, Cancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                <asp:Button ID="btnSave" runat="server" Text="<%$Resources:Global, Save %>" Visible="false" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <uc:Message ID="ucMessage" runat="server" OnCancel="ucMessage_Cancel" OnProceed="ucMessage_Yes" />
        </div>
    </div>    
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hdnEnrollmentTypeID" runat="server" />
</div>
