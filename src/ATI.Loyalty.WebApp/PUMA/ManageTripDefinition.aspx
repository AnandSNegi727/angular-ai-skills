<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageTripDefinition.aspx.cs" Inherits="HA.HALo.WebApp.ManageTripDefinition" %>

<asp:Content ID="ManageTripDefinition" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        function isNumberKey(evt) {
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

        function SearchTripDefinition() {

            var selectionEl = document.getElementById('<%= lstTrips.ClientID %>');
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

        function SearchNotIncludedTrips() {

            var selectionEl = document.getElementById('<%= lstEventsNotIncluded.ClientID %>');
             var tb = document.getElementById('<%= txtEventNotIncluded.ClientID %>');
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

        function SearchIncludedTrips() {

            var selectionEl = document.getElementById('<%= lstEventsIncluded.ClientID %>');
             var tb = document.getElementById('<%= txtEventIncluded.ClientID %>');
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

        function SearchNotIncludedBuckets() {

            var selectionEl = document.getElementById('<%= lstBucketsNotIncluded.ClientID %>');
             var tb = document.getElementById('<%= txtNotIncludedBuckets.ClientID %>');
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

        function SearchIncludedBuckets() {

            var selectionEl = document.getElementById('<%= lstBucketsIncluded.ClientID %>');
             var tb = document.getElementById('<%= txtIncludedBuckets.ClientID %>');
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


       function ToggleCard(postback)
        {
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
            else
            {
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

    </script>
</asp:Content>

<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
   
    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Manage Trip Definition</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize" onclick="ToggleCard('false');" id="toggleButton">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <asp:UpdatePanel ID="updTrpDfnitn" runat="server">
                    <ContentTemplate>

                        <div class="card-body" id="expandCard">
                            <div class="row form-group">
                                <div class="col-3">
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                        <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchTripDefinition()" onsearch="SearchTripDefinition()" runat="server" placeholder="Search"
                                        CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                    <asp:ListBox ID="lstTrips" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstTrips_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <div class="card-tools p-3">
                                                <asp:LinkButton ID="btnAddTripDefinition" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add" OnClick="btnAddTripDefinition_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="card-body" style="min-height: 500px;">

                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblTripName" runat="server" Text='<%$Resources:TRIP_NAME%>'></asp:Label>
                                                    <asp:RequiredFieldValidator ValidationGroup="Save" ID="TrinNameError" ErrorMessage="*"
                                                        ControlToValidate="txtTripName" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtTripName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblTripDescription" runat="server" Text='<%$Resources:TRIP_DESCRIPTION %>'></asp:Label>
                                                    <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="TripDescriptionError"
                                                        ControlToValidate="txtTripDescription" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtTripDescription" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblTripType" runat="server" Text='<%$Resources:TRIP_TYPE %>'></asp:Label>
                                                    <asp:RequiredFieldValidator ValidationGroup="Save" ID="RequiredFieldValidator2" ErrorMessage="*"
                                                        ControlToValidate="ddlTripType" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                    <asp:DropDownList ID="ddlTripType" CssClass="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Selection_Changed"></asp:DropDownList>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblProperty" runat="server" Text='<%$Resources:PROPERTY %>'></asp:Label>
                                                    <asp:RequiredFieldValidator ID="WebPropertiesValidator" ControlToValidate="ddlProperty"
                                                        Display="Dynamic" ErrorMessage="*" InitialValue="" ValidationGroup="Save" ForeColor="Red"
                                                        runat="server"></asp:RequiredFieldValidator>
                                                    <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblMaxDays" runat="server" Text='<%$Resources:MAX_DAYS %>'></asp:Label>
                                                    <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="MaxDaysError"
                                                        ControlToValidate="txtMaxDays" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtMaxDays" CssClass="form-control form-control-sm" ClientIDMode="Static" TextMode="SingleLine" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-3 col-md-3">
                                                    <asp:Label ID="lblInactivity" runat="server" Text='<%$Resources:INACTIVITY_DAYS%>'></asp:Label>
                                                    <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="InactivityError"
                                                        ControlToValidate="txtInactivity" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtInactivity" CssClass="form-control form-control-sm" ClientIDMode="Static" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-2 col-md-2">
                                                    <asp:Label ID="lblSortOrder" runat="server" Text='<%$Resources:SORT_ORDER %>'></asp:Label>
                                                    <asp:RequiredFieldValidator ValidationGroup="Save" ErrorMessage="*" ID="SortError"
                                                        ControlToValidate="txtSortOrder" ForeColor="Red" runat="server"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtSortOrder" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" runat="server"></asp:TextBox>
                                                </div>
                                                <div class="form-group col-4 col-md-4 mt-3">
                                                    <div class="row">
                                                        <div class="col-4 col-md-4">
                                                            <div class="form-check">
                                                                <asp:CheckBox ID="chkActive" runat="server" Text='<%$Resources:ACTIVE %>'></asp:CheckBox>
                                                            </div>
                                                        </div>
                                                        <div class="col col-md">
                                                            <div class="form-check">
                                                                <asp:CheckBox ID="chkCloseTrip" Text='<%$Resources:CLOSE_TRIP%>' runat="server" />
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="form-check">
                                                        <asp:CheckBox ID="chkGamingDate" runat="server" Text='<%$Resources:USE_GAMING_DATE %>'></asp:CheckBox>
                                                    </div>

                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="form-group col-5 col-md-5">
                                                    <asp:Label ID="Label2" runat="server" Text="Does not start a Trip"></asp:Label>
                                                </div>
                                                <div class="form-group col-2 col-md-2">
                                                </div>
                                                <div class="form-group col-5 col-md-5">
                                                    <asp:Label ID="Label3" runat="server" Text="Starts a Trip"></asp:Label>
                                                </div>
                                            </div>

                                            <asp:Panel runat="server" ID="pnlTrip">
                                                <asp:Panel ID="pnlTripType" runat="server" CssClass="row">
                                                    <div class="col-5 col-md-5">
                                                        <asp:TextBox ID="txtEventNotIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchNotIncludedTrips()" onsearch="SearchNotIncludedTrips()"
                                                            MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                        <asp:ListBox ID="lstEventsNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                    </div>

                                                    <div class="col-2 col-md-2 pt-4">
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="btnAddOne" runat="server" CssClass="btn btn-sm" OnClick="btnAddOne_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                        </div>
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="btnAddAll" runat="server" CssClass="btn btn-sm" OnClick="btnAddAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                            </asp:LinkButton>
                                                        </div>
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="btnRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="btnRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="btnRemoveOne_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>

                                                    <div class="col-5 col-md-5">
                                                        <asp:TextBox ID="txtEventIncluded" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchIncludedTrips()" onsearch="SearchIncludedTrips()" MaxLength="80"
                                                            runat="server" placeholder="Search"></asp:TextBox>
                                                        <asp:ListBox ID="lstEventsIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                    </div>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <div class="row">
                                                <div class="form-group col-5 col-md-5">
                                                    <asp:Label ID="Label1" runat="server" Text="Not included adjustment Buckets"></asp:Label>
                                                </div>
                                                <div class="form-group col-2 col-md-2">
                                                </div>
                                                <div class="form-group col-5 col-md-5">
                                                    <asp:Label ID="Label4" runat="server" Text="Included adjustment Buckets"></asp:Label>
                                                </div>
                                            </div>

                                            <asp:Panel runat="server" ID="pnlBuckets">
                                                <asp:Panel ID="pnlFltrBuckts" runat="server" CssClass="row">
                                                    <div class="col-5 col-md-5">
                                                        <asp:TextBox ID="txtNotIncludedBuckets" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchNotIncludedBuckets()" onsearch="SearchNotIncludedBuckets()"
                                                            MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                        <asp:ListBox ID="lstBucketsNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                    </div>

                                                    <div class="col-2 col-md-2 pt-4">
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="imgAddOne" runat="server" CssClass="btn btn-sm" OnClick="imgAddOne_Click">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                        </div>
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="imgAddAll" runat="server" CssClass="btn btn-sm" OnClick="imgAddAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                            </asp:LinkButton>
                                                        </div>
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="imgRemoveAll" runat="server" CssClass="btn btn-sm" OnClick="imgRemoveAll_Click">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                        <div class="form-group text-center">
                                                            <asp:LinkButton ID="imgRemoveOne" runat="server" CssClass="btn btn-sm" OnClick="imgRemoveOne_Click">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>

                                                    <div class="col-5 col-md-5">
                                                        <asp:TextBox ID="txtIncludedBuckets" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SearchIncludedBuckets()" onsearch="SearchIncludedBuckets()" MaxLength="80"
                                                            runat="server" placeholder="Search"></asp:TextBox>
                                                        <asp:ListBox ID="lstBucketsIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                    </div>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <div class="row form-group">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessageGroup" ForeColor="Red" runat="server"></asp:Label>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                            <asp:Button ID="btnSave" runat="server" Text="Save" ValidationGroup="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <asp:HiddenField ID="hidID" runat="server" />
                        <asp:HiddenField ID="hidActiveFilter" runat="server" />
                        <asp:HiddenField ID="hidGroupName" runat="server" />
                        <asp:HiddenField ID="hidbtnAdd" runat="server" />
                        <asp:HiddenField ID="hdnSelectedBucket" runat="server" Value="" />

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
                                    <asp:Button ID="btnCancelMessage" Font-Size="Small" Width="100px" Height="40px" CssClass="btn btn-danger" runat="server" Text='<%$Resources:OK %>' OnClick="btnCancelMessage_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divAlertPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title">Warning</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="form-group col-12 col-md-12 text-center">
                            <asp:Label ID="MessageLabel" runat="server" ForeColor="Red" Text="Inactivity Days value should not be greater than Max # of days in a Trip."></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <button id="btnClose" value="OK" class="btn btn-sm btn-info" data-dismiss="modal">OK</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript">

        function RenderMultiSelectDropDown() {

            $('#<%=ddlProperty.ClientID%>').multiselect({
                buttonClass: 'form-control form-control-sm text-left',
                buttonWidth: '100%',
                maxHeight: 300,
                numberDisplayed: 1,
                includeSelectAllOption: true,
                enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
                nonSelectedText: '----Select Property----',
                nSelectedText: 'selected',
                allSelectedText: 'All selected',
                selectAllText: 'Select all'
            });
        }

        $(document).ready(function () {
            RenderMultiSelectDropDown();
            $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDown();
                ToggleCard('true');
            });
        });


        $(document).ready(function () {
            Sys.Application.add_load(function () {
                // keep ur code here 
                $("#txtInactivity").change(function () {
                    var InactivityDays = $("#txtInactivity").val();

                    var maxDays = $("#txtMaxDays").val();

                    if (parseInt(InactivityDays) > parseInt(maxDays)) {
                        $("#txtInactivity").val("");
                        LaunchAlertPopUp();
                    }
                });
            });
        });

        function LaunchAlertPopUp() {
            $("#divAlertPopup").modal({ backdrop: 'static', keyboard: false });
        }

    </script>
</asp:Content>
