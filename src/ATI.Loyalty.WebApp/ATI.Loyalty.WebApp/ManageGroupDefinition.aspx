<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroupDefinition.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroupDefinition" %>

<%@ Register Src="~/UserControls/uc_ManageGroupRewardsTabs.ascx" TagPrefix="uc1" TagName="uc_ManageGroupTabs" %>

<asp:Content ID="ManageGroupDefinition" ContentPlaceHolderID="head" runat="server">
    <link href="Themes/custom.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bucket-vertical-slice.css" rel="stylesheet" />
    <script type="text/javascript">

        function IsNumberKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;
            return true;
        }

        function ShowPopUp() {
            $("#ViewReinstatingModal .modal-title").html("ERROR!");
            $("#ViewReinstatingModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HidePopUp() {
            $('#ViewReinstatingModal').modal('hide');
        }

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function HideProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "none";
        }

        function setTooltip(ev, obj) {
            var text = $(obj).val();
            obj.title = text;
        }

        function ToggleCard(postback) {
            var className = $('#toggleButton')[0].children[0].className;
            if (postback == 'false') {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').removeAttr("style");
                }
                else {
                    //Add Style
                    $('#expandCard').attr('style', 'overflow-y:auto;height:90vh;overflow-x:hidden');
                }
            }
            else {
                if (className == 'fas fa-compress') {
                    //Remove Style
                    $('#expandCard').attr('style', 'overflow-y:auto;height:90vh;overflow-x:hidden');
                }
                else {
                    //Add Style
                    $('#expandCard').removeAttr("style");
                }
            }
        }
        function SearchMechanism(sender) {
            var selectionEl;
            var tb;
            if (sender == 'IncludedProperties') {
                selectionEl = document.getElementById('<%= lstPropertiesIncluded.ClientID %>');
                tb = document.getElementById('<%= txtIncludedProperties.ClientID %>');
            }
            else if (sender == 'ExcludedProperties') {
                selectionEl = document.getElementById('<%= lstExcludedProperties.ClientID %>');
                tb = document.getElementById('<%= txtExcludedProperties.ClientID %>');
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
                $(this).attr('title', text);
                text = text.toLowerCase();
                var matchedData = text.indexOf(str) >= 0 ? text : null;
                return matchedData;
            });
            $el.empty().append(newOptions);
        };
        function AdjustMultiLineTextBoxMaxLength(text) {
            var maxlength = 500;
            var object = document.getElementById(text.id)
            if (object.value.length > maxlength) {
                object.focus();
                object.value = text.value.substring(0, maxlength);
                object.scrollTop = object.scrollHeight;
                return false;
            }
            return true;
        }

    </script>
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("MANAGEGROUPDEFINITION")%></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <em class="fas fa-expand"></em>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updGroupDfnitn" runat="server">
                    <ContentTemplate>
                        <asp:Panel ID="pnlManageGroups" runat="server">
                            <div class="card-body" id="expandCard">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div class="card">
                                            <div class="card-header" style="margin-top: 0">
                                                <div class="row">
                                                    <div class="col-12 col-md-12">
                                                        <uc1:uc_ManageGroupTabs runat="server" ID="uc_ManageGroupTabs" />
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="card-body">
                                                <asp:Panel ID="pnlGroup" runat="server">
                                                    <div class="card-body" style="min-height: 450px;">
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblGroupName" runat="server" Text='<%$Resources:GROUPNAME%>'></asp:Label>
                                                                <span class="error">*</span>
                                                                <asp:TextBox ID="txtGroupName" CssClass="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblGroupDescription" runat="server" Text='<%$Resources:DESCRIPTION%>'></asp:Label>
                                                                <asp:TextBox ID="txtGroupDescription" CssClass="form-control form-control-sm" runat="server" MaxLength="250" TextMode="MultiLine" Style="height: 31px;"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <span><%= Localize("STARTDATE")%></span>
                                                                <span class="error">*</span>
                                                                <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtGroupStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                                    <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><em class="fa fa-calendar"></em></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <span><%= Localize("ENDDATE")%></span>
                                                                <span class="error">*</span>
                                                                <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtGroupEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                                    <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><em class="fa fa-calendar"></em></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblGroupType" runat="server" Text='<%$Resources:GROUPTYPE %>'></asp:Label>
                                                                <span class="error">*</span>
                                                                <asp:DropDownList ID="ddlGroupType" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblAddress1" runat="server" Text='<%$Resources:ADDRESS1 %>'></asp:Label>
                                                                <asp:TextBox ID="txtAddress1" CssClass="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblAddress2" runat="server" Text='<%$Resources:ADDRESS2%>'></asp:Label>
                                                                <asp:TextBox ID="txtAddress2" CssClass="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblCountry" runat="server" Text='<%$Resources:COUNTRY %>'></asp:Label>
                                                                <asp:DropDownList ID="ddlcountry" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable m-2" OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblState" runat="server" Text='<%$Resources:STATE %>'></asp:Label>
                                                                <asp:DropDownList ID="ddlState" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable m-2" OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblCity" runat="server" Text='<%$Resources:CITY %>'></asp:Label>
                                                                <asp:DropDownList ID="ddlCity" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable m-2">
                                                                </asp:DropDownList>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblZip" runat="server" Text='<%$Resources:ZIP%>'></asp:Label>
                                                                <asp:TextBox ID="txtZip" CssClass="form-control form-control-sm" runat="server" MaxLength="9" onkeypress="return IsNumberKey(event)"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-2 col-md-2">
                                                                <asp:Label ID="lblWebsite" runat="server" Text='<%$Resources:WEBSITE %>'></asp:Label>
                                                                <asp:TextBox ID="txtWebsite" CssClass="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                                            </div>
                                                            <div class="form-group col-1 col-md-1 form-check mt-4  ">
                                                                <asp:CheckBox ID="chkActive" Checked="true" runat="server"  />
                                                                <asp:Label Text="<%$Resources:ACTIVE %>" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                        <div class="row">
                                                            <div class="col-4 col-md-4">
                                                                <asp:Label ID="lblProperty" runat="server" Text='<%$Resources:EXCLUDEDPROPERTY%>'></asp:Label>

                                                                <asp:TextBox ID="txtExcludedProperties" onsearch="SearchMechanism('ExcludedProperties')" onkeyup="SearchMechanism('ExcludedProperties')" TextMode="Search" CssClass="form-control form-control-sm"
                                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstExcludedProperties" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>
                                                            <div class="col-1 col-md-1 pt-4">
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddOneProperty" CommandArgument="TripProperty" OnCommand="btnAddOneProperty_Command" runat="server" CssClass="btn btn-sm">
                                                            <em class="fa fa-2x fa-angle-right text-info"></em> </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnAddAllProperty" runat="server" CommandArgument="TripProperty" OnCommand="btnAddAllProperty_Command" CssClass="btn btn-sm">
                                                            <em class="fa fa-2x fa-angle-double-right text-info"></em>        
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveAllProperty" runat="server" CommandArgument="TripProperty" OnCommand="btnRemoveAllProperty_Command" CssClass="btn btn-sm">
                                                            <em class="fa fa-2x fa-angle-double-left text-info"></em>
                                                                    </asp:LinkButton>
                                                                </div>
                                                                <div class="form-group text-center">
                                                                    <asp:LinkButton ID="btnRemoveOneProperty" runat="server" CommandArgument="TripProperty" OnCommand="btnRemoveOneProperty_Command" CssClass="btn btn-sm">
                                                             <em class="fa fa-2x fa-angle-left text-info"></em>
                                                                    </asp:LinkButton>
                                                                </div>
                                                            </div>
                                                            <div class="col-4 col-md-4">
                                                                <asp:Label ID="lblIncludedProperty" runat="server" Text='<%$Resources:INCLUDEDPROPERTY%>'></asp:Label>
                                                                <span class="error">*</span>
                                                                <asp:TextBox ID="txtIncludedProperties" onsearch="SearchMechanism('IncludedProperties')" onkeyup="SearchMechanism('IncludedProperties')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                                <asp:ListBox ID="lstPropertiesIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                            </div>
                                                            <div class="form-group col-3 col-md-3">
                                                                <asp:Label ID="lblHost" runat="server" Text='<%$Resources:HOST %>'></asp:Label>
                                                                <asp:ListBox runat="server" ID="lstBoxHost" CssClass="form-control form-control-sm searchable" multiple="true" SelectionMode="Multiple"></asp:ListBox>
                                                            </div>
                                                        </div>
                                                        <br />
                                                        <div class="row">
                                                            <div class="col-12 col-md-12">
                                                                <asp:Label ID="lblNote" Text="<%$ Resources:NOTE %>" runat="server"></asp:Label>
                                                                <asp:TextBox ID="txtNote" Rows="3" TextMode="MultiLine" CssClass="form-control form-control-sm" runat="server"
                                                                    onKeyUp="javascript:AdjustMultiLineTextBoxMaxLength(this);" onChange="javascript:AdjustMultiLineTextBoxMaxLength(this);"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="row form-group">
                                                            <div class="col-12 col-md-12 mt-3 text-center">
                                                                <asp:Label ID="lblMessageGroup" ForeColor="Red" runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                            <div class="card-footer text-right">
                                               <asp:Button ID="btnCancel" runat="server" Text="<%$ Resources:CANCEL %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                                <asp:Button ID="btnSave" runat="server" Text="<%$ Resources:SAVE %>" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>
                        <asp:HiddenField ID="hidID" runat="server" />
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

    <%--Modal for Reinstating--%>
    <div class="bootstrap-iso">
        <div id="ViewReinstatingModal" class="modal fade border-success modal-lg" role="dialog" style="margin-left: 650px; margin-top: 100px;">
            <div class="modal-dialog modal-dialog-centered modal-dialog-scrollable">
                <div class="modal-content" style="width: 400px; height: 220px;">
                    <div class="modal-header alert-danger" style="font-size: small">
                        <h6 class="modal-title font-weight-bold text-dark"></h6>
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                    <div class="modal-body">
                        <div>
                            <div class="row">
                                <div class="col">
                                    <asp:Label ID="lblMessage" Font-Size="Small" runat="server"></asp:Label>
                                </div>
                            </div>
                            <div class="row pt-6">
                                <div class="col" style="margin-top: 40px; margin-left: 130px;">
                                    <asp:Button ID="btnCancelMessage" Font-Size="Small" Width="100px" Height="40px" CssClass="btn btn-danger" runat="server" Text="Ok" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <%--Modal for Validation Errors--%>
    <div id="ValidationErrorModal" class="modal fade">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title">Warning</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upValidationModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <asp:Label ID="lblValidationMessage" runat="server"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">                                    
                                    <asp:Button ID="btnContinue" runat="server" Text="Continue" CssClass="btn btn-sm btn-info" OnClick="btnContinue_Click"  /> 
                                    <asp:Button ID="btnValidationOK" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClientClick="return HideValidationModal();" />                                    
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


    <script type="text/javascript">

        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function ShowValidationModal() {
            setTimeout(function () {
                $("#ValidationErrorModal").modal({ backdrop: 'static', keyboard: false });
            }, 200);
        };

        function HideValidationModal() {
            $('#ValidationErrorModal').modal('hide');
            $('.modal-backdrop').hide();
            return false;
        };

    </script>
</asp:Content>
