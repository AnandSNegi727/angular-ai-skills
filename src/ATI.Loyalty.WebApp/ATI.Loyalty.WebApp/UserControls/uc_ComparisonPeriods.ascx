<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ComparisonPeriods.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ComparisonPeriods" %>
<script src="../JS/utility.js"></script>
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
        <div>
            <asp:Panel ID="pnlRatingProperty" Visible="true" runat="server">
                <div class="row form-group">
                    <div class="col-4 col-md-4">
                        <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:PROPERTY %>"></asp:Label>
                        <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" CssClass="form-control form-control-sm" />
                    </div>
                    <div class="col-4 col-md-4">
                        <asp:Label ID="lblRatingType" runat="server" Text="<%$Resources:RATING_TYPE %>"></asp:Label>
                        <asp:ListBox ID="ddlRatingType" runat="server" SelectionMode="Multiple" CssClass="form-control form-control-sm" />
                    </div>
                    <div class="col-4 col-md-4">
                        <asp:Label ID="lblPrecision" runat="server" Text="<%$Resources:PRECISION %>"></asp:Label>
                        <asp:TextBox ID="txtPrecision" CssClass="form-control form-control-sm"
                            onkeypress="return isNumberKey(event)"
                            runat="server" ValidationGroup="Save" TextMode="Number" onkeyup="this.value = minmax(this.value, 1, 4)" min="1" max="4"
                            ToolTip="<%$Resources:PRECISION_TOOLTIP %>"></asp:TextBox>
                    </div>
                </div>
            </asp:Panel>
            <div class="row">
                <div class="col-12 col-md-12">
                    <asp:Label ID="lblComparisionPeriods" Font-Bold="true" runat="server" Text="<%$Resources:COMPARISION_PERIODS %>"></asp:Label>
                </div>
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod1" runat="server" Text="<%$Resources:PERIOD1 %>"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod1" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-left" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod1" runat="server">
                    <asp:TextBox ID="txtPeriod1" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="3" runat="server"></asp:TextBox>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label runat="server" ID="lblErrorPeriod1" Text="Invalid Range" CssClass="error" Visible="false"></asp:Label>
                </div>
                <div class="col-2 col-md-2" id="divPeriod11" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="startDate1" data-target-input="nearest">
                            <asp:TextBox ID="txtStartDate1" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate1" />
                            <div class="input-group-append" data-target="#startDate1" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-md-2" id="divPeriod12" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="endDate1" data-target-input="nearest">
                            <asp:TextBox ID="txtEndDate1" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate1" />
                            <div class="input-group-append" data-target="#endDate1" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod2" runat="server" Text="<%$Resources:PERIOD2 %>"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod2" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-left" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod2" runat="server">
                    <asp:TextBox ID="txtPeriod2" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="3"
                        runat="server"></asp:TextBox>
                </div>
                <div class="col-2 col-md-2" id="divPeriod21" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="startDate2" data-target-input="nearest">
                            <asp:TextBox ID="txtStartDate2" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate2" />
                            <div class="input-group-append" data-target="#startDate2" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-md-2" id="divPeriod22" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="endDate2" data-target-input="nearest">
                            <asp:TextBox ID="txtEndDate2" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate2" />
                            <div class="input-group-append" data-target="#endDate2" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod3" runat="server" Text="<%$Resources:PERIOD3 %>"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod3" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-left" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod3" runat="server">
                    <asp:TextBox ID="txtPeriod3" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="3"
                        runat="server"></asp:TextBox>
                </div>
                <div class="col-2 col-md-2" id="divPeriod31" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="startDate3" data-target-input="nearest">
                            <asp:TextBox ID="txtStartDate3" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate3" />
                            <div class="input-group-append" data-target="#startDate3" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-md-2" id="divPeriod32" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="endDate3" data-target-input="nearest">
                            <asp:TextBox ID="txtEndDate3" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate3" />
                            <div class="input-group-append" data-target="#endDate3" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod4" runat="server" Text="<%$Resources:PERIOD4 %>"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod4" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-left" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod4" runat="server">
                    <asp:TextBox ID="txtPeriod4" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="3"
                        runat="server"></asp:TextBox>
                </div>
                <div class="col-2 col-md-2" id="divPeriod41" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="startDate4" data-target-input="nearest">
                            <asp:TextBox ID="txtStartDate4" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate4" />
                            <div class="input-group-append" data-target="#startDate4" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-md-2" id="divPeriod42" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="endDate4" data-target-input="nearest">
                            <asp:TextBox ID="txtEndDate4" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate4" />
                            <div class="input-group-append" data-target="#endDate4" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod5" runat="server" Text="<%$Resources:PERIOD5 %>"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod5" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-left" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod5" runat="server">
                    <asp:TextBox ID="txtPeriod5" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="3"
                        runat="server"></asp:TextBox>
                </div>
                <div class="col-2 col-md-2" id="divPeriod51" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="startDate5" data-target-input="nearest">
                            <asp:TextBox ID="txtStartDate5" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate5" />
                            <div class="input-group-append" data-target="#startDate5" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-md-2" id="divPeriod52" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="endDate5" data-target-input="nearest">
                            <asp:TextBox ID="txtEndDate5" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate5" />
                            <div class="input-group-append" data-target="#endDate5" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod6" runat="server" Text="<%$Resources:PERIOD6 %>"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod6" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-left" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod6" runat="server">
                    <asp:TextBox ID="txtPeriod6" CssClass="form-control form-control-sm" onkeypress="return isNumberKey(event)" MaxLength="3"
                        runat="server"></asp:TextBox>
                </div>
                <div class="col-2 col-md-2" id="divPeriod61" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="startDate6" data-target-input="nearest">
                            <asp:TextBox ID="txtStartDate6" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate6" />
                            <div class="input-group-append" data-target="#startDate6" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-2 col-md-2" id="divPeriod62" runat="server">
                    <div class="form-group">
                        <div class="input-group date datePicker" id="endDate6" data-target-input="nearest">
                            <asp:TextBox ID="txtEndDate6" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate6" />
                            <div class="input-group-append" data-target="#endDate6" data-toggle="datetimepicker">
                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<style type="text/css">
    .multiselect-container {
        width: 404px !important;
    }

    .pnlExtSelectBuckt {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 15px 5px 5px 5px;
        position: relative;
    }

        .pnlExtSelectBuckt span {
            position: absolute;
            top: -14px;
            left: 7px;
            background: #ffff;
        }
</style>

<script type="text/javascript">
    $(document).ready(function () {
        RenderMultiSelectDropDown();
        SetMultiselectDropdown();
        $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');
        $("#<%=ddlRatingType.ClientID%>").multiselect('updateButtonText');

        var prm = Sys.WebForms.PageRequestManager.getInstance();
        prm.add_endRequest(function () {
            SetMultiselectDropdown();
            RenderMultiSelectDropDown();
        });

    });

    function SetMultiselectDropdown() {
        $(".multiselect").removeClass("custom-select").removeClass("multiselect").addClass("form-control form-control-sm multiselect custom-select");
        $(".multiselect").css("height", "calc(1.8125rem + 2px)").css("font-size", "14px");
    }

    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        RenderMultiSelectDropDown();
    }

    function RenderMultiSelectDropDown() {

        $('#<%=ddlProperty.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            selectAllNumber: true,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            filterPlaceholder:'<%=Localize("FILTERPLACEHOLDER")%>',
            nonSelectedText: '<%=Localize("SELECT_PROPERTY")%>',
            nSelectedText: '<%= Globalize("Selected") %>',
            allSelectedText: '<%=Localize("ALL_PROPERTIES")%>',
            selectAllText: '<%= Globalize("SelectAll") %>'
        });

        $('#<%=ddlRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            selectAllNumber: true,
            includeSelectAllOption: true,
            enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
            filterPlaceholder:'<%=Localize("FILTERPLACEHOLDER")%>',
            nonSelectedText: '<%=Localize("SELECT_RATING_TYPE")%>',
            nSelectedText: '<%= Globalize("Selected") %>',
            allSelectedText: '<%=Localize("ALL_RATING_TYPES")%>',
            selectAllText: '<%= Globalize("SelectAll") %>'
        });
    }

    function minmax(value, min, max) {
        if (parseInt(value) < min || isNaN(parseInt(value)))
            return "";
        else if (parseInt(value) > max)
            return max;
        else return value;
    }

</script>

