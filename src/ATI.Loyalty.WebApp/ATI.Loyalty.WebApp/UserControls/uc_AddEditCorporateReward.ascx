<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_AddEditCorporateReward.ascx.cs"
    Inherits="ATI.Loyalty.WebApp.UserControls.uc_AddEditCorporateReward" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>


<link href="Themes/google-font.css" rel="stylesheet" />
<link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
<link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
<link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
<link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
<link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

<link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
<link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
<link href="Themes/custom.css" rel="stylesheet" />

<!-- jQuery -->
<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
<!-- jQuery UI 1.11.4 -->

<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
<script>
    function isNumberKey(evt) {

        var regex = new RegExp("^[a-zA-Z0-9]");
        var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
        if (!regex.test(str)) {
            return false;
        }
    }
    $(function () {
        $('input[id$=txtZipCode]').bind('paste', function (e) {
            e.preventDefault();
        });
    });
    function closePopUp() {
        //parent.document.location.reload(true);
        parent.hideModalPopup('lgCommonModalPopup1');
        window.parent.location = 'CorporateRewards.aspx?Child=1000175';
    }
    function redirectPage() {
        window.parent.location = 'CorporateRewards.aspx?Child=1000175';
    }
    function DisplayProgressBar() {
        //if (Page_ClientValidate("Save")) {
        //    document.getElementById('dvProgress').style.display = "block";
        //}

    }
    function HideProgressBar() {
        document.getElementById('dvProgress').style.display = "none";
    }

    function EventsNotIncludedSearchList() {
        var selectionEl = document.getElementById('<%= lstEventsNotIncluded.ClientID %>');
         var tb = document.getElementById('<%= txtEventsNotIncludedFilter.ClientID %>');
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

    function IncludedSearchList() {
        var selectionEl = document.getElementById('<%= lstEventsIncluded.ClientID %>');
         var tb = document.getElementById('<%= txtIncludedFilter.ClientID %>');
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

<div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
    <table style="height: 53px; width: 36px;">
        <tr>
            <td>
                <img src="Images/ajax-loader-black.gif" />
            </td>
        </tr>
    </table>
</div>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card-body scroll-y" style="height:500px;">
            <div class="row form-group">
                <div class="col-4 col-md-4">
                    <asp:Label ID="lblCorpRewardName" Text="Corporate Reward Name" runat="server"></asp:Label>
                    <asp:Label ID="lblRequired" Text="*" ForeColor="Red" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCorpReward" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblDesc" Text="Description" runat="server"></asp:Label>
                    <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine" Style="resize: none;"></asp:TextBox>

                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCompanyName" Text="Company Name" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCompanyName" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>

                </div>
                <div class="col-2 col-md-2 form-check mt-3">
                    <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                </div>
            </div>

            <div class="row form-group">
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCompanyCode" Text="Company Code" runat="server"></asp:Label>
                    <asp:Label ID="labelReq" Text="*" ForeColor="Red" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCompanyCode" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblAddress1" Text="Address Line 1" runat="server"></asp:Label>
                    <asp:TextBox ID="txtAddress1" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblAddress2" Text="Address Line 2" runat="server"></asp:Label>
                    <asp:TextBox ID="txtAddress2" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblAddress3" Text="Address Line 3" runat="server"></asp:Label>
                    <asp:TextBox ID="txtAddress3" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCountry" Text="Country" runat="server"></asp:Label>
                    <asp:DropDownList ID="ddlcountry" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlCountry_OnSelectedIndexChanged"
                        CssClass="form-control form-control-sm">
                    </asp:DropDownList>

                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblStateProvince" Text="State/Province" runat="server"></asp:Label>
                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control form-control-sm">
                    </asp:DropDownList>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="City" Text="City" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCity" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblZipCode" Text="Zip Code" runat="server"></asp:Label>
                    <asp:TextBox ID="txtZipCode" runat="server" onkeypress="return isNumberKey(event)"
                        CssClass="form-control form-control-sm" MaxLength="9"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCompEmail" Text="Company Email" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCompanyEmail" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCompanyWebsite" Text="Company Website" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCompanyWebsite" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCompanyPhone" Text="Company Phone" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCompanyPhone" CssClass="form-control form-control-sm numeric someinput" MaxLength="15" runat="server"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCompanyContact" Text="Company Contact" runat="server"></asp:Label>
                    <asp:TextBox ID="txtCompanyContact" CssClass="form-control form-control-sm numeric" MaxLength="50" runat="server"></asp:TextBox>
                </div>
            </div>

            <asp:UpdatePanel ID="upd" runat="server" class="row form-group">
                <ContentTemplate>
                    <div class="col-5 col-md-5">
                        <span class="text-bold">Not Included</span>
                        <asp:TextBox ID="txtEventsNotIncludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="EventsNotIncludedSearchList()" onsearch="EventsNotIncludedSearchList()"
                            MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                        <asp:ListBox ID="lstEventsNotIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Single"></asp:ListBox>
                    </div>

                    <div class="col-2 col-md-2 pt-5">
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
                        <span class="text-bold">Included</span>
                        <asp:TextBox ID="txtIncludedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="IncludedSearchList()" onsearch="IncludedSearchList()" MaxLength="80"
                            runat="server" placeholder="Search"></asp:TextBox>
                        <asp:ListBox ID="lstEventsIncluded" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Single" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

            <div class="row">
                <div class="col-12 col-md-12 text-center">
                    <asp:Label ID="lblError" ForeColor="Red" runat="server"></asp:Label>
                </div>
            </div>
        </div>
         <div class="card-footer text-right">
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClientClick="DisplayProgressBar();" ValidationGroup="Save" OnClick="btnSave_Click" />
            </div>
        
    </div>
</div>

<script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
<script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
<script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
<script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
<script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

<script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
<script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
<script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>

<script type="text/javascript" src="Scripts/webapp-master.js"></script>

