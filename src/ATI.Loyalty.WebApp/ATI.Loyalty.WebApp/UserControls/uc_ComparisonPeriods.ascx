<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ComparisonPeriods.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ComparisonPeriods" %>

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
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" CssClass="form-control form-control-sm" />
                </div> 
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblRatingType" runat="server" Text="Rating Type"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:ListBox ID="ddlRatingType" runat="server" SelectionMode="Multiple" CssClass="form-control form-control-sm" />                                  
                                    
                </div> 
            </div>
            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPrecision" runat="server" Text="Precision"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:TextBox ID="txtPrecision" CssClass="form-control form-control-sm" 
                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57" 
                        runat="server" ValidationGroup="Save" TextMode="Number" onkeyup="this.value = minmax(this.value, 1, 4)" min="1" max ="4" 
                        TabIndex="2" ToolTip="Used for displaying data in summary and detailed view"></asp:TextBox>
                </div> 
            </div>
            <div class="row">
                <div class="col-12 col-md-12">
                    <asp:Label ID="lblComparisionPeriods" Font-Bold="true" runat="server" Text="Comparison Periods"></asp:Label>
                </div>
            </div>

            <div class="row pt-2">
                <div class="col-2 col-md-2">
                    <asp:Label ID="lblPeriod1" runat="server" Text="Period 1"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod1" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-center" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod1" runat="server">
                    <asp:TextBox ID="txtPeriod1" CssClass="form-control form-control-sm"                         
                        class="numeric"
                        runat="server"></asp:TextBox>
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
                    <asp:Label ID="lblPeriod2" runat="server" Text="Period 2"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod2" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-center" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod2" runat="server">
                    <asp:TextBox ID="txtPeriod2" CssClass="form-control form-control-sm" 
                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57"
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
                    <asp:Label ID="lblPeriod3" runat="server" Text="Period 3"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod3" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-center" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod3" runat="server">
                    <asp:TextBox ID="txtPeriod3" CssClass="form-control form-control-sm" 
                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57"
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
                    <asp:Label ID="lblPeriod4" runat="server" Text="Period 4"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod4" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-center" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod4" runat="server">
                    <asp:TextBox ID="txtPeriod4" CssClass="form-control form-control-sm" 
                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57"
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
                    <asp:Label ID="lblPeriod5" runat="server" Text="Period 5"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod5" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-center" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod5" runat="server">
                    <asp:TextBox ID="txtPeriod5" CssClass="form-control form-control-sm" 
                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57"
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
                    <asp:Label ID="lblPeriod6" runat="server" Text="Period 6"></asp:Label>
                </div>
                <div class="col-3 col-md-3">
                    <asp:DropDownList ID="ddlPeriod6" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm text-center" runat="server"></asp:DropDownList>
                </div>
                <div class="col-3 col-md-3" id="divPeriod6" runat="server">
                    <asp:TextBox ID="txtPeriod6" CssClass="form-control form-control-sm" 
                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : event.charCode >= 48 && event.charCode <= 57"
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

<script type="text/javascript">
    $(document).ready(function () {
        RenderMultiSelectDropDown();
        $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');
        $("#<%=ddlRatingType.ClientID%>").multiselect('updateButtonText');

        isNumber();
    });

    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {
        RenderMultiSelectDropDown();
    }

    function RenderMultiSelectDropDown() {

        $('#<%=ddlProperty.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: '----Select Property----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Properties',
            selectAllText: 'Select All'
        })
            .multiselect('selectAll', false);

        $('#<%=ddlRatingType.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: '----Select Rating Type----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Rating Types',
            selectAllText: 'Select All'
        })
            .multiselect('selectAll', false);
    }

    function minmax(value, min, max) {
        if (parseInt(value) < min || isNaN(parseInt(value)))
            return "";
        else if (parseInt(value) > max)
            return max;
        else return value;
    }

    //TODO will uncomment once completed

    //function isNumberKey(evt,ddl) {

    //    var regex = new RegExp("^[a-zA-Z0-9]+$");
    //    var str = String.fromCharCode(!evt.charCode ? evt.which : evt.charCode);
    //    if (!regex.test(str)) {
    //        return "";
    //    }
    //    else {
    //        var e = document.getElementById(ddl);
    //        var plaintext = e.options[e.selectedIndex].value;
    //        console.log(plaintext);
    //    }
    //}

    function isNumber() {
        // Decimal support.
        $('.decimal').keydown(function (event) {
            // Allow special chars + arrows 

            if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                || event.keyCode == 27 || event.keyCode == 13 || event.keyCode == 190 || event.keyCode == 110
                || (event.keyCode == 65 && event.ctrlKey === true)
                || (event.keyCode >= 35 && event.keyCode <= 39)) {
                return;
            }
            else {
                // If it's not a number stop the keypress
                if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                    event.preventDefault();
                }
            }
        });
        $(".decimal").bind("paste", function (e) {
            return false;
        });
        $(".decimal").bind("drop", function (e) {
            return false;
        });
        // number support.
        $('.numeric').keydown(function (event) {
            // Allow special chars + arrows 

            if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                || event.keyCode == 27 || event.keyCode == 13
                || (event.keyCode == 65 && event.ctrlKey === true)
                || (event.keyCode >= 35 && event.keyCode <= 39)) {
                return;
            }
            else {
                // If it's not a number stop the keypress
                if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                    event.preventDefault();
                }
            }
        });
        $(".numeric").bind("paste", function (e) {
            return false;
        });
        $(".numeric").bind("drop", function (e) {
            return false;
        });
    }

</script>
