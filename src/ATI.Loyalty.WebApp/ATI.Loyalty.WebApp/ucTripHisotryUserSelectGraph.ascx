<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucTripHisotryUserSelectGraph.ascx.cs" Inherits="ATI.Loyalty.WebApp.ucTripHisotryUserSelectGraph" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.ListControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register TagPrefix="igE" Namespace="Infragistics.Web.UI.EditorControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<style type="text/css">
    .multiselect-container {
        width: 404px !important;
    }
</style>
<asp:UpdatePanel ID="updTrips" runat="server">
    <ContentTemplate>
        <div class="row" id="divGraph2x" runat="server">
            <div class="col-12 col-sm-12">
                <div class="card card-widget">
                    <div class="card-body">
                        <div class="row displayNone">
                            <div id="dvProgressBar" class="col col-md text-center" style="visibility: hidden; margin-top: 18px;">
                                <span style="color: black;">Loading Grid, Please Wait...</span>
                            </div>
                        </div>

                        <%-- TODO : need to revisit --%>
                        <div id="dbTripTabs" class="row form-group displayNone">
                            <div class="col-4 col-md-4">
                                <asp:Button ID="btntdTripBuildGraph" runat="server" OnClick="btntdTripBuildGraph_click" Text="Build Grid Display"
                                    CssClass="btn btn-sm btn-info btn-block" OnClientClick="javascript:ShowProgressBar();javascript:ClearSearch();" />
                            </div>
                            <div class="col-4 col-md-4">
                                <asp:Button ID="btnTripSave" runat="server" CssClass="btn btn-sm btn-info btn-block" OnClick="btnTripSave_click" Text="Save Search Settings" Visible="false" />
                            </div>
                            <div class="col-4 col-md-4">
                                <asp:Button ID="btnExport" runat="server" CssClass="btn btn-sm btn-info btn-block" OnClick="btnExport_Click" Text="Export" />
                            </div>
                        </div>


                        <div id="divdbTripDropDown" class="row">
                            <div class="col-2 col-md-2">
                                Date Range
                                    <asp:DropDownList ID="ddldbTripsDateRange" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm">
                                    </asp:DropDownList>

                                <div id="divdbTripsCustomDate" style="display: none;">
                                    <div class="dbTripStatic50">
                                        <label class='dbTripsLabel'>From</label>
                                    </div>
                                    <asp:TextBox ID="txtdbTripsCustomFrom" runat="server" ClientIDMode="Static" CssClass="inputDate" Width="90"></asp:TextBox>
                                    <img id="imgdbTripsStart" runat="server" onclick="dbTripShowCal('dbTripCalendarStart');" src="~/Images/calendar_icon.png" style="width: 22px; height: 20px; vertical-align: middle;" alt="calendar" />
                                    <div style="z-index: 999; background-color: Aqua;">
                                        <igE:WebMonthCalendar ID="dbTripCalendarStart" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" Width="100px" ClientIDMode="Static">
                                            <ClientEvents SelectionChanged="set_txtdbTripsCustomFrom" />
                                        </igE:WebMonthCalendar>
                                    </div>
                                    <div class="dbTripStatic50">
                                        <label class='dbTripsLabel'>To</label>
                                    </div>
                                    <asp:TextBox ID="txtdbTripsCustomTo" runat="server" ClientIDMode="Static" CssClass="inputDate" Width="90"></asp:TextBox>
                                    <img id="imgdbTripsTo" runat="server" onclick="dbTripShowCal('dbTripCalendarTo');" src="~/Images/calendar_icon.png" style="width: 22px; height: 20px; vertical-align: middle;" alt="calendar" />
                                    <div style="z-index: 999; background-color: Aqua;">
                                        <igE:WebMonthCalendar ID="dbTripCalendarTo" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" Width="100px" ClientIDMode="Static">
                                            <ClientEvents SelectionChanged="set_txtdbTripsCustomTo" />
                                        </igE:WebMonthCalendar>
                                    </div>
                                </div>
                            </div>

                            <div class="col-2 col-md-2">
                                Rating Type
                                    <asp:DropDownList ID="tdTripDdlRatingType" runat="server" ClientIDMode="Static" CssClass="form-control form-control-sm">
                                        <asp:ListItem Value="dbTripSlot" Text="Slot"></asp:ListItem>
                                        <asp:ListItem Value="dbTripTable" Text="Table"></asp:ListItem>
                                        <asp:ListItem Value="dbTripNonG" Text="Non Gaming"></asp:ListItem>
                                        <asp:ListItem Value="dbTripOther" Text="Other"></asp:ListItem>
                                        <asp:ListItem Value="dbTripAll" Text="All" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                            </div>
                            <div class="col-3 col-md-3">
                                <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                                <asp:ListBox ID="ddlProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="multiselect dropdown-toggle custom-select form-control-sm-width" Width="0%" />
                            </div>

                        <%-- TODO need to re-visit for below code --%>
                        <div class="col-3 col-md-3 displayNone">
                            <div class="form-group">
                                Bucket                                        
                                    <asp:ListBox ID="ddlBucket" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
                            </div>
                        </div>
                        <div class="col-2 col-md-2 p-3">
                            <div class="btn-group btn-group-sm p-1">
                                <asp:LinkButton runat="server" ID="btnTripData" Text="Trip Data" Width="100px" CssClass="btn btn-info" OnClick="btnTripData_Click"></asp:LinkButton>
                                <button type="button" class="btn btn-secondary">
                                    <i id="btnSearchIcon" class="fa fa-chevron-circle-right"></i>
                                </button>
                            </div>
                        </div>
                    </div>
                    <div id="divdbTripGraph">
                        <div style="overflow: hidden;" id="DivHeaderRow">
                        </div>
                        <div style="overflow: scroll;" onscroll="OnScrollDiv(this)" id="tdTripsTheGraph">
                            <asp:GridView ID="gvTripList" runat="server" GridLines="None" AutoGenerateColumns="false" OnRowCommand="gvTripList_RowCommand" CssClass="table table-head-fixed text-nowrap" ShowFooter="true">
                                <%--<AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>--%>
                                <Columns>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <div class="text-center">Trip Number </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkTripNumber" runat="server" Text='<%# Eval("TripNumber")%>' CommandName="EditData" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <%--<HeaderStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyHeaderCSS"></HeaderStyle>--%>
                                <FooterStyle BackColor="#424342" Font-Bold="True" ForeColor="White" CssClass="MyFooterCSS" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                                <EmptyDataTemplate>
                                    No Criteria Exist.
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        </div>
    </ContentTemplate>
</asp:UpdatePanel>

<script type="text/javascript">
    $(document).ready(function () {
        $('#ddldbTripsDateRange').on('change', function () {
            if ($(this).val() == 10) {
                $('#divdbTripsCustomDate').show();
            }
            else {
                $('#divdbTripsCustomDate').hide();
            }

        });
        $('#dbTripSetGraph').click(function () {
            if ($('#divdbTripDropDown').is(":visible")) {
                expandChart(true);
            }
            else {
                expandChart(false);
            }
        });

        $('#tdTripDdlRatingType').change(function () {
            var toShow = $(this).val();
            $('.dbTripAll > input').each(function () {
                $(this).attr("checked", false);
            });
            $('.dbTripAll').hide();
            $('.' + toShow).show();
        });

        var toShow = $('#tdTripDdlRatingType').val();
        $('.dbTripAll').hide();
        $('.' + toShow).show();

        if ($('#<%=gvTripList.ClientID %>').is(':visible')) {
            expandChart(true);
        }
        else {
            expandChart(false);
        }
        if ($('#ddldbTripsDateRange').val() == 'custom') {
            $('#divdbTripsCustomDate').show();
        }
        else {
            $('#divdbTripsCustomDate').hide();
        }

        RenderMultiSelectDropDown();
        $("#<%=ddlBucket.ClientID%>").multiselect('updateButtonText');
    });
    function expandChart(showChart) {
        if (showChart) {
            /* $('#divdbTripDropDown').slideUp();*/
            $('#divdbTripGraph').slideDown();
            $('#dbTripSetGraph').text('Expand Graph Setting');
        }
        else {
            /* $('#divdbTripDropDown').slideDown();*/
            $('#divdbTripGraph').slideUp();
            $('#dbTripSetGraph').text('Hide Graph Setting');

        }
    }
    function dbTripShowCal(cal) {
        $('.calendar').hide();
        $('#' + cal).show();
    }
    function set_txtdbTripsCustomFrom(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        $('#txtdbTripsCustomFrom').focus().val(Dt.format("MM/dd/yyyy"));
        $('.calendar').hide();
    }
    function set_txtdbTripsCustomTo(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        $('#txtdbTripsCustomTo').focus().val(Dt.format("MM/dd/yyyy"));
        $('.calendar').hide();
    }

    function RenderMultiSelectDropDown() {
        $('#<%=ddlBucket.ClientID%>').multiselect({
            buttonClass: 'form-control form-control-sm text-left property-class',
            buttonWidth: '100%',
            maxHeight: 300,
            numberDisplayed: 1,
            includeSelectAllOption: true,
            selectAllNumber: false,
            nonSelectedText: '----Select Bucket----',
            nSelectedText: 'Selected',
            allSelectedText: 'All Buckets',
            selectAllText: 'Select All'
        });
    }

    function RenderMultiSelectDropDownProperty() {

        $('#<%=ddlProperty.ClientID%>').multiselect({
             buttonClass: 'form-control form-control-sm text-left',
             buttonWidth: '100%',
             maxHeight: 300,
             numberDisplayed: 1,
             includeSelectAllOption: true,
             enableCaseInsensitiveFiltering: true, /*Searchable dropdown property*/
             nonSelectedText: '----Select Property----',
             nSelectedText: 'selected',
             allSelectedText: 'All Properties',
             selectAllText: 'Select all'
         });
    }

    $(document).ready(function () {
        RenderMultiSelectDropDownProperty();
        $("#<%=ddlProperty.ClientID%>").multiselect('updateButtonText');

            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                RenderMultiSelectDropDownProperty();
            });
    });

    <%--function SearchBucket() {
        var selection = document.getElementById('<%= cblBucket.ClientID %>');
        var tb = document.getElementById('<%= txtSearchBucket.ClientID %>');
        var str = tb.value;
        str = str.toLowerCase();
        // cache the jQuery object of the <select> element
        var $el = $(selection);
        if (!$el.data("tr")) {
            // cache all the options inside the <select> element for easy recover
            $el.data("tr", $el.find("tr").clone());
        }
        var newOptions = $el.data("tr").filter(function () {
            var text = $(this).text();
            text = text.toLowerCase();
            return text.match(str);
        });
        $el.empty().append(newOptions);
    }--%>

    function MakeStaticHeader(gridId, height, width, headerHeight, isFooter) {
        //alert(headerHeight);
        headerHeight = $(".MyHeaderCSS").height();
        //alert(headerHeight);
        var tbl = document.getElementById(gridId);
        if (tbl) {
            var DivHR = document.getElementById('DivHeaderRow');
            var DivMC = document.getElementById('tdTripsTheGraph');
            var DivFR = document.getElementById('DivFooterRow');

            //*** Set divheaderRow Properties ****
            DivHR.style.height = headerHeight + 'px';
            //DivHR.style.width = (parseInt(width) - 16) + 'px';
            DivHR.style.position = 'relative';
            DivHR.style.top = '0px';
            DivHR.style.zIndex = '10';
            DivHR.style.verticalAlign = 'top';

            //*** Set divMainContent Properties ****
            //DivMC.style.width = width + 'px';
            //DivMC.style.height = height + 'px';
            DivMC.style.position = 'relative';
            DivMC.style.top = -headerHeight + 'px';
            DivMC.style.zIndex = '1';

            //*** Set divFooterRow Properties ****
            DivFR.style.width = (parseInt(width) - 16) + 'px';
            DivFR.style.position = 'relative';
            DivFR.style.top = -headerHeight + 'px';
            DivFR.style.verticalAlign = 'top';
            DivFR.style.paddingtop = '2px';

            if (!isFooter) {
                var tblfr = tbl.cloneNode(true);
                tblfr.removeChild(tblfr.getElementsByTagName('tbody')[0]);
                var tblBody = document.createElement('tbody');
                tblfr.style.width = '100%';
                tblfr.cellSpacing = "0";
                tblfr.border = "0px";
                tblfr.rules = "none";
                //*****In the case of Footer Row *******
                tblBody.appendChild(tbl.rows[tbl.rows.length - 1]);
                tblfr.appendChild(tblBody);
                DivFR.appendChild(tblfr);
            }
            //****Copy Header in divHeaderRow****
            DivHR.appendChild(tbl.cloneNode(true));

        }
    }

    function OnScrollDiv(Scrollablediv) {
        document.getElementById('DivHeaderRow').scrollLeft = Scrollablediv.scrollLeft;
        document.getElementById('DivFooterRow').scrollLeft = Scrollablediv.scrollLeft;
    }


    function ShowProgressBar() {
        document.getElementById('dvProgressBar').style.visibility = 'visible';
    }

    function ClearSearch() {
        $('#txtSearchBucket').val('');
        SearchBucket();
    }

    function HideProgressBar() {
        document.getElementById('dvProgressBar').style.visibility = "hidden";
    }

    // Getting called after page postback
    Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
    function EndRequestHandler(sender, args) {

        $('#ddldbTripsDateRange').on('change', function () {
            if ($(this).val() == 10) {
                $('#divdbTripsCustomDate').show();
            }
            else {
                $('#divdbTripsCustomDate').hide();
            }

        });
        $('#dbTripSetGraph').click(function () {
            if ($('#divdbTripDropDown').is(":visible")) {
                expandChart(true);
            }
            else {
                expandChart(false);
            }
        });

        $('#tdTripDdlRatingType').change(function () {
            var toShow = $(this).val();
            $('.dbTripAll > input').each(function () {
                $(this).attr("checked", false);
            });
            $('.dbTripAll').hide();
            $('.' + toShow).show();
        });

        var toShow = $('#tdTripDdlRatingType').val();
        $('.dbTripAll').hide();
        $('.' + toShow).show();

        <%--if ($('#<%=gvTripList.ClientID %>').is(':visible')) {
            expandChart(true);
        }
        else {
            expandChart(false);
        }--%>

        if ($('#ddldbTripsDateRange').val() == 'custom') {
            $('#divdbTripsCustomDate').show();
        }
        else {
            $('#divdbTripsCustomDate').hide();
        }

        RenderMultiSelectDropDown();
    }
</script>
