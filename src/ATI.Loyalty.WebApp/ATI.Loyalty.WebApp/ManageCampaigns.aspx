<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="ManageCampaigns.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCampaigns" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">    
<style>
    .campaignStatus{
        border: none;
    }

    .campaignStatus div{
        margin-left: -7px;
        margin-right: -7px;
    }
</style>

    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Campaign Management</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row">
                        <div class="col-3 col-md-3">
                            <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" Height="650px" CssClass="equlaHeight">
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <asp:LinkButton Text="Clear Filters" class="btn btn-sm btn-block btn-secondary" runat="server" OnClick="LinkbtnClearFilters_Click"></asp:LinkButton>
                                    </div>
                                    <div class="col col-md">
                                        <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-sm btn-block btn-info" Text="Search" OnClick="linkbtnSearch_Click" />
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Campaign Code
                                    <asp:TextBox ID="txtCampaignCodeFilter" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Campaign Name
                                    <asp:TextBox ID="txtCampaignNameFilter" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Offer Name
                                    <asp:TextBox ID="txtOfferNameFilter" class="form-control form-control-sm" runat="server"></asp:TextBox>
                                    </div>
                                </div>
                                 <div class="row form-group" id="dvPrivate" runat="server">
                                    <div class="col col-md">
                                        Private
                                     <asp:DropDownList ID="ddlIsPrivate" runat="server" class="form-control form-control-sm">
                                         <asp:ListItem Value="-1">All</asp:ListItem>
                                         <asp:ListItem Value="Y">Yes</asp:ListItem>
                                         <asp:ListItem Value="N">No</asp:ListItem>
                                     </asp:DropDownList>
                                    </div>
                                </div>
                                <div id="dateSection">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Start Date

                                             <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                 <asp:TextBox ID="txtStartDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                 <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                     <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                 </div>
                                             </div>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            End Date
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDateFilter" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Status
                                    <ig:WebDropDown CssClass="form-control form-control-sm campaignStatus" ID="wddStatus" runat="server" ClientIDMode="Static"
                                        EnablePaging="false" ValueField="ID" TextField="Name" class="form-control" DropDownContainerWidth="162px" DropDownContainerHeight="100px" EnableAutoCompleteFirstMatch="false"
                                        EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                        EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true">
                                        <ClientEvents SelectionChanged="WebDropDown1_SelectionChanged" Initialize="initDropDown" />
                                    </ig:WebDropDown>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        Property
                                        <div class="innerScrollProperty border rounded p-2" style="height: 155px; overflow: auto;">
                                            <asp:CheckBoxList ID="chklstProperties" class="list-unstyled CampaignList" runat="server"
                                                SelectionMode="Multiple">
                                            </asp:CheckBoxList>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                        <div class="col-9 col-md-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Campaigns</h3>
                                    <div class="card-tools m-0">
                                        <asp:LinkButton ID="lnkAdd" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Campaign" OnClick="lnkAdd_OnClick">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>

                                        <asp:LinkButton ID="lnkRefresh" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Refresh Campaigns" OnClick="lnkRefresh_Click">
                                            <i class="fas fa-sync-alt"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>
                                <div class="card-body">
                                    <ig:WebDataGrid ID="wdgCompaigns" runat="server" Height="590px" Width="100%" InitialDataBindDepth="-1"
                                        AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True"
                                        CssClass="wordbreak" OnDataFiltering="wdgCompaigns_OnDataFiltering" Border="0"
                                        CellPadding="0" DataKeyFields="CampaignID" Key="CampaignID" StyleSetName="Default"
                                        OnPageIndexChanged="wdgCompaigns_PageIndexChanged" OnInitializeRow="wdgCompaigns_InitializeRow">
                                        <Columns>
                                            <ig:BoundDataField DataFieldName="CampaignID" Key="CampaignID" Hidden="true">
                                                <Header Text="CampaignID"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="CampaignName" Key="CampaignName">
                                                <Header Text="Name"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Program" Key="Program">
                                                <Header Text="Program"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}">
                                                <Header Text="Start Date"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}">
                                                <Header Text="End Date"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="CreatedBy" Key="CreatedBy">
                                                <Header Text="Created By"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="ProperityList" Key="ProperityList">
                                                <Header Text="Property"></Header>
                                            </ig:BoundDataField>
                                            <ig:BoundDataField DataFieldName="Status" Key="Status">
                                                <Header Text="Status"></Header>
                                            </ig:BoundDataField>
                                        </Columns>
                                        <Behaviors>
                                            <ig:Filtering EnableInheritance="True">
                                            </ig:Filtering>
                                            <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                            </ig:Selection>
                                            <ig:ColumnResizing Enabled="true">
                                                <ColumnSettings>
                                                    <ig:ColumnResizeSetting EnableResize="true" />
                                                </ColumnSettings>
                                            </ig:ColumnResizing>
                                            <ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="10" FirstPageText="First"
                                                LastPageText="Last">
                                            </ig:Paging>
                                        </Behaviors>
                                        <EmptyRowsTemplate>
                                            <span>No Data Found</span>
                                        </EmptyRowsTemplate>
                                    </ig:WebDataGrid>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnViewCampaignSegment" Text="View Segments" runat="server" ClientIDMode="Static"
                                        CssClass="btn btn-sm btn-primary" OnClick="btnViewCampaignSegment_Click"></asp:Button>

                                    <asp:Button ID="btnModifyOffers" Text="Modify Offers" runat="server" ClientIDMode="Static"
                                        CssClass="btn btn-sm btn-success" OnClick="btnModifyOffers_Click" />

                                    <asp:Button ID="btnCopy" Text="Copy" runat="server" CssClass="btn btn-sm btn-warning" OnClick="btnCopy_Click"></asp:Button>

                                    <asp:Button ID="btnView" Text="View" runat="server" ClientIDMode="Static" CssClass="btn btn-sm btn-info" OnClick="btnView_Click"></asp:Button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <uc1:ucMessage ID="ucMessage1" runat="server" />

    <%--  <script type="text/javascript">
            $('#FilterStartDate').timepicker();

            function GetSelectedTextValue(ddl) {
                var selectedText = ddl.options[ddl.selectedIndex].innerHTML;
                var selectedValue = ddl.value;
                if (selectedValue == 0) {
                    confirm("Are you sure,You want to Inactive the Campaign? It will delete all associated segment and offers.");
                }
            }
        </script>--%>
    <script type="text/javascript">
        $(document).ready(function () {
            /* Update Campaign Status column to Red if Status is Suspended*/
            $('.css_status').each(function (i, v) {
                if ($(this).text().toUpperCase() == "SUSPENDED")
                    $(this).html("<span style='color:red'>" + $(this).text() + "</span>");
            });
        });

        // To open Error message popup while no campaign selected
        $("#btnViewCampaignSegment").click(function () {
            var grd = $find("<%=wdgCompaigns.ClientID%>").get_behaviors().get_selection().get_selectedRows().get_length();
                if (grd > 0) {
                    return true;
                }
                else {
                    SuccessMessage('Please select a Campaign to view the Segments.');
                    return false;
                }
            });

        // To open Error message popup while no campaign selected
        $("#btnModifyOffers").click(function () {
            var grd = $find("<%=wdgCompaigns.ClientID%>").get_behaviors().get_selection().get_selectedRows().get_length();
                if (grd > 0) {
                    return true;
                }
                else {
                    SuccessMessage('Please select Campaign to modify offers');
                    return false;
                }
            });
        // initialize input widgets first
        $('#basicScheduletime .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#basicScheduletime .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });

        // initialize datepair
        var basicExampleEl = document.getElementById('basicScheduletime');
        var datepair = new Datepair(basicExampleEl);
    </script>
    <script type="text/javascript">
        // initialize input widgets first
        $('#dateSection .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#dateSection .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });

        // initialize datepair
        var basicExampleEl = document.getElementById('dateSection');
        var datepair = new Datepair(basicExampleEl);
    </script>
    <script type="text/javascript">
        var maxHeight = 0;

        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });

        $(".equlaHeight").height(maxHeight);</script>
    <script type="text/javascript">
        function SuccessMessage(msg) {
            ShowAlertModalPopup('', 'MANAGE CAMPAIGNS', msg);
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
        }

        function isNumber() {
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

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function WebDropDown1_SelectionChanged(sender, eventArgs) {
            clearSelection();
            var selectedStatus = "";
            var items1 = eventArgs.getNewSelection();
            var count = items1.length;
            var items2 = $find("<%= wddStatus.ClientID %>").get_items();
            for (var i = 0; i < count; i++) {
                var value = eventArgs.getNewSelection()[i].get_value();
                selectedStatus = value + ',' + selectedStatus;
            }
            $('#hdnStatus').val(selectedStatus);

        }
        function clearSelection() {

            var MyDropdown = $find("<%=wddStatus.ClientID%>");
            var item = MyDropdown.get_selectedItem();
            if (item != null) {
                item.unselect();
                item.inactivate();
            }
        }

        function defualtBinding() {
            var selectedStatus = "";
            var value = "1"
            selectedStatus = value + ',' + selectedStatus;
            $('#hdnStatus').val(selectedStatus);

        }

        function ConfirmationForRemovePlayer() {
            var resultSuspended = confirm("Are you sure you want to remove the player from all offers within this campaign?", "Confirmation");
            if (resultSuspended == true) {
                return true;
            } else {
                return false;
            }
        }
    </script>
    <%--<script type="text/javascript">  
        $(document).ready(function () {
            isNumber();
            defualtBinding();
            $('#hdnStatus').val();
            function WebDropDown1_SelectionChanged(sender, eventArgs) {
                clearSelection();
                var selectedStatus = "";
                var items1 = eventArgs.getNewSelection();
                var count = items1.length;
                var items2 = $find("<%= wddStatus.ClientID %>").get_items();
                for (var i = 0; i < count; i++) {
                    items2._control.selectItemByIndex(items1[i].get_index(), false, true);
                }
            }
            var startInputval = $('.startDateval').val();
            var endInputval = $('.endDateval').val();
            var visibleInputval = $('.visibleinput').val();
            var visibleEndInputval = $('.visibleEndinput').val();
            document.getElementById("VisibleTimeval").innerHTML = visibleInputval;
            document.getElementById("VisibleEndval").innerHTML = visibleEndInputval;
            var dateIndexvalue2 = $("#VisibleTimeval").text().indexOf("PM");
            var dateIndexvalue3 = $("#VisibleEndval").text().indexOf("PM");
            if (dateIndexvalue2 > -1) {

                $("#VisibleTimeval").parents(".Visibletime").addClass("darkbg");

            }
            if (dateIndexvalue3 > -1) {

                $("#VisibleEndval").parents(".VisibleEnd").addClass("darkbg");

            }
            if (dateIndexvalue3 <= -1) {

                $("#VisibleEndval").parents(".VisibleEnd").removeClass("darkbg");

            }

            $(document).delegate('li', 'click', function (e) {

                var startInputval = $('.startTime .time').val();
                var endInputval = $('.endTime .time').val();
                var visibleInputval = $('.Visibletime .time').val();
                var visibleEndInputval = $('.visibleEndinput').val();
                document.getElementById("VisibleTimeval").innerHTML = visibleInputval;
                document.getElementById("VisibleEndval").innerHTML = visibleEndInputval;
                var DateIndexval2 = $("#VisibleTimeval").text().indexOf("PM");
                var DateIndexval3 = $("#VisibleEndval").text().indexOf("PM");
                if (DateIndexval2 > -1) {

                    $("#VisibleTimeval").parents(".Visibletime").addClass("darkbg");

                }
                if (DateIndexval3 > -1) {

                    $("#VisibleEndval").parents(".VisibleEnd").addClass("darkbg");

                }
                if (DateIndexval2 <= -1) {

                    $("#VisibleTimeval").parents(".Visibletime").removeClass("darkbg");

                }
                if (DateIndexval3 <= -1) {

                    $("#VisibleEndval").parents(".VisibleEnd").removeClass("darkbg");

                }

                $('#basicScheduletime input').change(function () {

                    var startInputval = $('.startTime .time').val();
                    var endInputval = $('.endTime .time').val();
                    var visibleInputval = $('.Visibletime .time').val();
                    var visibleEndInputval = $('.visibleEndinput').val();
                    document.getElementById("VisibleTimeval").innerHTML = visibleInputval;
                    document.getElementById("VisibleEndval").innerHTML = visibleEndInputval;
                    var DateIndexval2 = $("#VisibleTimeval").text().indexOf("PM");
                    var DateIndexval3 = $("#VisibleEndval").text().indexOf("PM");
                    if (DateIndexval2 > -1) {

                        $("#VisibleTimeval").parents(".Visibletime").addClass("darkbg");

                    }
                    if (DateIndexval3 > -1) {

                        $("#VisibleEndval").parents(".VisibleEnd").addClass("darkbg");

                    }
                    if (DateIndexval2 <= -1) {

                        $("#VisibleTimeval").parents(".Visibletime").removeClass("darkbg");

                    }
                    if (DateIndexval3 <= -1) {

                        $("#VisibleEndval").parents(".VisibleEnd").removeClass("darkbg");
                    }
                })
            });

        });

        $(document).on('click', '#startDate', function () {
            $(this).datepicker().on('changeDate', dateChangedStart);
        })

        $(document).on('click', '#endDate', function () {
            $(this).datepicker().on('changeDate', dateChangedend);

        })


        $(document).on('click', '#offerStartDate', function () {
            $(this).datepicker().on('changeDate', dateChangedStartOffer);


        })

        $(document).on('click', '#offerEndDate', function () {
            $(this).datepicker().on('changeDate', dateChangedendOffer);

        })

        function dateChangedStartOffer(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                                'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtStartDateFilter.ClientID%>").value = output;
                CompareDatesStartOffer();
            }
        }

        function dateChangedendOffer(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                                'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = output;
                CompareDatesOffer();
            }
        }

        function CompareDatesOffer() {
            var dateStart = document.getElementById("<%=txtStartDateFilter.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDateFilter.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                SuccessMessage('End date cannot be less than Start Date');
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = "";
            }
        }

        function CompareDatesStartOffer() {
            var dateStart = document.getElementById("<%=txtStartDateFilter.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDateFilter.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtEndDateFilter.ClientID%>").value = dateStart;
            }
        }
        $(document).ready(function () {
            $('#startDate').datepicker();
            $('#endDate').datepicker();
            $('#offerStartDate').datepicker();
            $('#offerEndDate').datepicker();
        });
        </script>--%>


    <div id="dvCopyCampaignPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Copy Campaign</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body p-2">
                    <div class="row form-group">
                        <div class="col col-md ml-4 pl-3">
                            <asp:UpdatePanel ID="upPnlNew" runat="server" UpdateMode="Always" class="form-check form-check-inline">
                                <ContentTemplate>
                                    <asp:RadioButton ID="rdNewCampaign" Style="margin-left: -10.6%;" AutoPostBack="true"
                                        runat="server" GroupName="CampaignGroup" TextAlign="Right" Checked="true" Text="New Campaign"
                                        OnCheckedChanged="rdNewCampaign_CheckedChanged" />
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <asp:UpdatePanel ID="upPnlCopy" runat="server" UpdateMode="Always" class="form-check form-check-inline">
                                <ContentTemplate>
                                    <asp:RadioButton ID="rdCopyCampaign" runat="server" AutoPostBack="true" GroupName="CampaignGroup"
                                        TextAlign="Right" Text="Copy to Existing Campaign" OnCheckedChanged="rdCopyCampaign_CheckedChanged" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>

                    <asp:UpdatePanel ID="UpdateDdlCampaign" runat="server" UpdateMode="Conditional" class="row form-group">
                        <ContentTemplate>
                            <div class="col-7 col-md-7">
                                <asp:DropDownList ID="ddlCampaign" runat="server" Enabled="false" OnSelectedIndexChanged="ddlCampaign_SelectedIndexChanged"
                                    AutoPostBack="true" CssClass="form-control form-control-sm searchable">
                                    <asp:ListItem Text="Select Campaign" Value="0" Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                    <asp:UpdatePanel ID="updatePanelCampaignGrid" runat="server" Height="200px" ScrollBars="Vertical"
                        UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:GridView ID="grdCampaign" Width="100%" GridLines="None" runat="server" HorizontalAlign="Center"
                                OnRowDataBound="grdCampaign_RowDataBound" AutoGenerateColumns="false" CssClass="table table-head-fixed text-nowrap">
                                <Columns>
                                    <asp:BoundField DataField="SegmentName" HeaderText="Segment Name(s)" />
                                    <asp:TemplateField HeaderText="Matches Destination" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnStatus" runat="server" Value='<%#Eval("Status") %>' />
                                            <asp:Image ID="imgStatus" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <div class="form-check">
                                                <asp:CheckBox ID="chkInclude" runat="server" Text="Include" TextAlign="Right" />
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                    </asp:UpdatePanel>

                </div>
                <div class="modal-footer text-right">
                    <asp:Button ID="bntCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="bntCancel_Click" />
                    <asp:UpdatePanel ID="UpPnlBtn" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:Button ID="btnCopyCampaign" runat="server" CssClass="btn btn-sm btn-info" Text="OK" OnClick="btnCopyCampaign_Click" />
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="rdNewCampaign" />
                            <asp:AsyncPostBackTrigger ControlID="rdCopyCampaign" />
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>
    </div>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript">
        function showModalPopup(title) {
            $("#dvCopyCampaignPopup .modal-title").html(title);
            $("#dvCopyCampaignPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function hideModalPopup() {
            $('#dvCopyCampaignPopup').modal('hide');
        }
    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
