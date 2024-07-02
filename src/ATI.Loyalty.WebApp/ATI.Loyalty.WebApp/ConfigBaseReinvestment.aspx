<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigBaseReinvestment.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ConfigBaseReinvestment" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="ConfigBaseReinvestment" ContentPlaceHolderID="head" runat="server">
    <script src="JS/jquery.limitkeypress.min.js" type="text/javascript"></script>


    <style type="text/css">
        .lvheader {
            width: 100px !important;
            padding-left: 3px;
        }

        .lvtieritem {
            width: 100px !important;
        }

        #pnlTier .form-group {
            margin-bottom: .75rem;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ClientIDMode="Static">

    <script type="text/javascript">

        function isNumberKeyValidation(txt, evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            if (charCode == 46) {
                //Check if the text already contains the . character
                if (txt.value.indexOf('.') === -1) {
                    return true;
                } else {
                    return false;
                }
            } else {
                if (charCode > 31 &&
                    (charCode < 48 || charCode > 57))
                    return false;
            }
            return true;
        }

        function ManageLinkSearchList() {

            var selectionEl = document.getElementById('<%= lstBaseReinvestment.ClientID %>');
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

        function BucketTypeNotSharedSearchList() {

            var selectionEl = document.getElementById('<%= lstUnselected.ClientID %>');
            var tb = document.getElementById('<%= txtFilter2.ClientID %>');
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

        function BucketTypeSharedSearchList() {

            var selectionEl = document.getElementById('<%= lstSelected.ClientID %>');
            var tb = document.getElementById('<%= txtFilter1.ClientID %>');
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

        function AvoidDuplicateRecord() {

            var list = document.getElementById('<%= lstBaseReinvestment.ClientID %>');
            var input = document.getElementById('<%= txtBaseReinvestmentName.ClientID %>');

            let currentOptions = Array.from(list.options);
            let inputValue = input.value.toUpperCase();

            let filter = currentOptions.filter(option => option.text.toUpperCase() == $.trim(inputValue));

            if (filter.length == 0) {
                $('#<%= lblMessage.ClientID %>').text("");
                $('#<%= lblMessage.ClientID %>').css("color", "black");
                $('#<%= btnSave.ClientID %>').prop('disabled', false);

            } else {
                var selectdLstNme = $('#<%= hidSelectedListName.ClientID %>').val().toUpperCase();
                if (selectdLstNme == $.trim(inputValue)) {
                    $('#<%= lblMessage.ClientID %>').text("");
                    $('#<%= lblMessage.ClientID %>').css("color", "black");
                    $('#<%= btnSave.ClientID %>').prop('disabled', false);
                }
                else {
                    $('#<%= lblMessage.ClientID %>').text("Matrix Name already exists.");
                    $('#<%= lblMessage.ClientID %>').css("color", "red");
                    $('#<%= btnSave.ClientID %>').prop('disabled', true);
                }
            }
        }

    </script>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Base Reinvestments</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:Label ID="Label4" runat="server" Text="<%$ Resources: ddlRating %>"></asp:Label>
                            <asp:DropDownList ID="ddlRatingTypeFilter" CssClass="form-control form-control-sm searchable mb-1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlRatingTypeFilter_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:Label ID="Label1" runat="server" Text="Status"></asp:Label>
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Text="<%$ Resources: Status1 %>" Value="All" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="<%$ Resources: Status2 %>" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="<%$ Resources: Status3 %>" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="ManageLinkSearchList()" onsearch="ManageLinkSearchList()" runat="server" placeholder="<%$ Resources: SearchText %>"
                                CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:ListBox ID="lstBaseReinvestment" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True"
                                Style="height: 535px;" OnSelectedIndexChanged="lstBaseReinvestment_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnConfiguration" runat="server" CssClass="nav-link" Text="<%$ Resources: ConfigTab %>" OnClick="btnConfiguration_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnMatrix" runat="server" CssClass="nav-link" Text="<%$ Resources: MatrixTab %>" OnClick="btnMatrix_Click" />
                                        </li>
                                    </ul>

                                    <div class="card-tools" style="margin: 28px;">
                                        <asp:LinkButton ID="btnAddBaseReinvestment" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$ Resources: AddTooltip %>" OnClick="btnAddBaseReinvestment_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 525px;">
                                    <asp:Panel ID="pnlConfiguration" runat="server" CssClass="form-group">
                                        <div class="row">
                                            <div class="form-group col-3 col-md-3">
                                                <span id="lblBaseReinvestmentName"><%=Localize("lblMatrixName") %></span><span style="color: red;">*</span>
                                                <asp:TextBox ID="txtBaseReinvestmentName" runat="server" CssClass="form-control form-control-sm" AutoCompleteType="Disabled" onfocusout="AvoidDuplicateRecord()" MaxLength="256"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-3 col-md-3">
                                                <asp:Label ID="lblProperty" runat="server" Text="<%$ Resources: lblProperty %>"></asp:Label>
                                                <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable"
                                                    AutoPostBack="True">
                                                </asp:DropDownList>
                                            </div>
                                            <div class="form-group col-3 col-md-3">
                                                <asp:Label ID="lblBaseReinvestmentDescription" runat="server" Text="<%$ Resources: ddlRating %>"></asp:Label>
                                                <asp:DropDownList ID="ddlRatingType" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                            </div>
                                            <div class="form-group col-3 col-md-3 mt-4">
                                                <asp:CheckBox CssClass="GoLeft" ID="chkActive" runat="server" Text="Active" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-3 col-md-3">
                                                <span>Start Date</span>
                                                <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtFixedFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                    <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <span>Start Time</span>
                                                <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtFixedFromTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <asp:Label ID="Label7" runat="server" Text="<%$ Resources: ValidateMsg_Accrual %>" Style="width: 150px;"></asp:Label>
                                                <asp:DropDownList ID="ddlAccrualBasis" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-3 col-md-3">
                                                <span>End Date</span><span style="color: red;">*</span>
                                                <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                    <asp:TextBox ID="txtFixedToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" onblur="javascript:SetEndTime(this.value)" />
                                                    <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <span>End Time</span>
                                                <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtFixedToTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <asp:Label ID="Label8" runat="server"><%=Localize("lblTrips") %><span style="color: red;"> *</span>
                                                </asp:Label>
                                                <asp:TextBox ID="txtTrips" runat="server" CssClass="form-control form-control-sm" MaxLength="9"></asp:TextBox>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <asp:Label ID="Label9" runat="server"><%=Localize("lblMonths") %><span style="color: red;">*</span>
                                                </asp:Label>
                                                <asp:TextBox ID="txtMonths" runat="server" CssClass="form-control form-control-sm" MaxLength="9"></asp:TextBox>
                                            </div>
                                        </div>

                                        <asp:Panel ID="pnlGameCode" runat="server" CssClass="row">
                                            <div class="col-5 col-md-5">
                                                <asp:TextBox ID="txtFilter2" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="BucketTypeNotSharedSearchList()" onsearch="BucketTypeNotSharedSearchList()"
                                                    MaxLength="80" runat="server" placeholder="<%$ Resources: txtFilterSearch %>"></asp:TextBox>
                                                <asp:ListBox ID="lstUnselected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="GameCodeID" SelectionMode="Multiple"></asp:ListBox>
                                            </div>
                                            <div class="col-2 col-md-2 pt-3">
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnSelect" runat="server" CssClass="btn btn-sm" OnClick="btnSelect_Click">
                                                            <i class="fas fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnSelectAll" runat="server" CssClass="btn btn-sm" OnClick="btnSelectAll_Click">
                                                            <i class="fas fa-2x fa-angle-double-right text-info"></i>        
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnDeselectAll" runat="server" CssClass="btn btn-sm" OnClick="btnDeselectAll_Click">
                                                            <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnDeselect" runat="server" CssClass="btn btn-sm" OnClick="btnDeselect_Click">
                                                             <i class="fas fa-2x fa-angle-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                            <div class="col-5 col-md-5">
                                                <asp:TextBox ID="txtFilter1" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="BucketTypeSharedSearchList()" onsearch="BucketTypeSharedSearchList()" MaxLength="80"
                                                    runat="server" placeholder="<%$ Resources: txtFilterSearch %>"></asp:TextBox>
                                                <asp:ListBox ID="lstSelected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="GameCodeID"></asp:ListBox>
                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlMatrix" runat="server" CssClass="form-group">
                                        <div class="row">
                                            <div class="form-group col-6 col-md-6">
                                                <asp:Label ID="Label3" runat="server"><%=Localize("lblMatrixName") %><span style="color: red;"> *</span></asp:Label>
                                                <asp:TextBox ID="txtMatrixName1" runat="server" CssClass="form-control form-control-sm" AutoCompleteType="Disabled" MaxLength="256" Enabled="False"></asp:TextBox>
                                            </div>
                                        </div>

                                        <asp:Panel ID="pnlTier" runat="server" CssClass="row">
                                            <div class="col-2 col-md-2 mt-1">
                                                <strong> <span id="tdhdr"><%=Localize("MatrixHeader") %></span></strong>
                                                <asp:ListView ID="LVRowHeader" runat="server">
                                                    <ItemTemplate>
                                                        <div class="form-group">
                                                            <asp:Label runat="server" Text='<%# Eval("Name") %>' />
                                                        </div>
                                                    </ItemTemplate>

                                                    <LayoutTemplate>
                                                        <strong> <div id="itemPlaceholderContainer" runat="server" class="mt-1">
                                                                <span runat="server" id="itemPlaceholder" />
                                                            </div>  </strong>
                                                    </LayoutTemplate>
                                                </asp:ListView>
                                            </div>

                                            <div class="col-10 col-md-10">
                                                <div style="width: 700px;">
                                                    <div id="dvHeader" style="width: 1000px;">
                                                        <table>
                                                            <tr>
                                                                <asp:ListView ID="LVColHeader" runat="server">
                                                                    <ItemTemplate>
                                                                        <td class="lvheader">
                                                                            <strong>  <asp:Label CssClass="" runat="server" Text='<%# Eval("TierName") %>' /></strong>
                                                                        </td>
                                                                    </ItemTemplate>

                                                                    <LayoutTemplate>
                                                                        <span id="itemPlaceholder" runat="server"></span>
                                                                    </LayoutTemplate>
                                                                </asp:ListView>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                    <div id="dvLvTier" style="width: 1000px;">
                                                        <asp:ListView ID="LVTier" runat="server" GroupItemCount="5">
                                                            <EmptyDataTemplate>
                                                                <table id="Table1" runat="server" style="">
                                                                    <tr>
                                                                        <td>No data was returned.</td>
                                                                    </tr>
                                                                </table>
                                                            </EmptyDataTemplate>
                                                            <EmptyItemTemplate>
                                                                <td id="Td10" runat="server" />
                                                            </EmptyItemTemplate>
                                                            <GroupTemplate>
                                                                <strong>
                                                                    <tr id="itemPlaceholderContainer" runat="server">
                                                                        <td id="itemPlaceholder" runat="server"></td>
                                                                    </tr>
                                                                </strong>
                                                            </GroupTemplate>
                                                            <ItemTemplate>
                                                                <td id="Td11" class="lvtieritem" runat="server">
                                                                    <asp:Label class="displayNone" ID="lblID" runat="server" Text='<%# Eval("ID") %>' />
                                                                    <asp:Label class="displayNone" ID="lblTierID" runat="server" Text='<%# Eval("TierID") %>' />
                                                                    <asp:Label class="displayNone" ID="lblTheoWinRangeID" runat="server" Text='<%# Eval("TheoWinRangeID") %>' />
                                                                    <asp:Label class="displayNone" ID="lblBaseReinvestmentID" runat="server" Text='<%# Eval("BaseReinvestmentID") %>' />
                                                                    <asp:TextBox ID="txtReinvestmentValue" CssClass="form-control form-control-sm" onkeypress="return isNumberKeyValidation(this,event);" MaxLength="10" runat="server" Text='<%# Eval("reinvestmentvalue") %>' />
                                                                </td>
                                                            </ItemTemplate>
                                                            <LayoutTemplate>
                                                                <table id="Table3" runat="server">
                                                                    <tr id="Tr5" runat="server">
                                                                        <td id="Td12" runat="server">
                                                                            <table id="groupPlaceholderContainer" runat="server" border="0" style="">
                                                                                <tr id="groupPlaceholder" runat="server">
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </LayoutTemplate>
                                                        </asp:ListView>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                    </asp:Panel>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="<%$ Resources: btnCancelText %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnMatrixSave" runat="server" Text="<%$ Resources: btnSaveText %>" Visible="false" CssClass="btn btn-sm btn-success" OnClick="btnMatrixSave_Click" />
                                    <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-success" Text="<%$ Resources: btnSaveText %>" OnClientClick="AvoidDuplicateRecord();" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidBaseReinvestmentID" runat="server" />
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hidSelectedListName" runat="server" />

    <script type="text/javascript">

        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^[1-9]\d*$/ });
            $('#dvGridWidth').width($('#dvScreenWidth').width());
        });

        $(document).on('click', '#startTime', function () {
            //$(this).timepicker().on('changeTime', startTimeChanged);

        })

        $(document).on('click', '#endTime', function () {
            //$(this).timepicker().on('changeTime', endTimeChanged);

        })

        function endTimeChanged(ev) {
            if (ev != undefined) {
                var output = $('#endTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtFixedToTime.ClientID%>").value = output;
            }
        }

        function startTimeChanged(ev) {
            if (ev != undefined) {
                var output = $('#startTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtFixedFromTime.ClientID%>").value = output;
            }
        }


        $(document).on('click', '#startDate', function () {
            //$(this).datepicker().on('changeDate', startDateChanged);
        })

        $(document).on('click', '#endDate', function () {
            //$(this).datepicker().on('changeDate', endDateChanged);
        })

        function SetStartTime(date) {
            if (date != undefined) {
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var todayDate = new Date();
                todayDate.setHours(0, 0, 0, 0);
                var inputDate = new Date(year, month - 1, day);
                if (todayDate.toString() == inputDate.toString()) {
                    var d = new Date();
                    var hours = d.getHours();
                    var minutes = d.getMinutes();
                    var ampm = hours >= 12 ? 'PM' : 'AM';
                    hours = hours % 12;
                    hours = hours ? hours : 12; // the hour '0' should be '12'
                    var currentTime = hours + ':' + minutes + ' ' + ampm;
                    document.getElementById("<%=txtFixedFromTime.ClientID%>").defaultValue = currentTime;
                }
                else {
                    document.getElementById("<%=txtFixedFromTime.ClientID%>").defaultValue = "12:00 AM";
                }
            }
        }

        function SetEndTime(date) {
            if (date != undefined) {
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                document.getElementById("<%=txtFixedToTime.ClientID%>").defaultValue = "11:59 PM";
            }
        }

        function startDateChanged(ev) {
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
                document.getElementById("<%=txtFixedFromDate.ClientID%>").value = output;
                CompareDatesStartNew();
            }
        }

        function endDateChanged(ev) {
            $(this).datepicker('hide');
            if (ev.date != undefined && !document.getElementById("<%=txtFixedToDate.ClientID%>").disabled) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtFixedToDate.ClientID%>").value = output;
                CompareDatesEnd();
            }
        }

        function CompareDatesEnd() {
            var dateStart = document.getElementById("<%=txtFixedFromDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtFixedToDate.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                $('#<%= lblMessage.ClientID %>').text("End date cannot be less than Start Date");
                $('#<%= lblMessage.ClientID %>').css("color", "red");
                document.getElementById("<%=txtFixedToDate.ClientID%>").value = "";
            }
            else {
                SetEndTime(endDate);
            }
        }

        function CompareDatesStartNew() {
            var dateStart = document.getElementById("<%=txtFixedFromDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtFixedToDate.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtFixedToDate.ClientID%>").value = dateStart;
            }
            SetStartTime(dateStart);
        }


    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
