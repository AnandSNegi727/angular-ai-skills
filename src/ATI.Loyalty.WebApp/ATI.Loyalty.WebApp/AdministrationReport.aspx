<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdministrationReport.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AdministrationReport" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="DashBoardContent" runat="server" ContentPlaceHolderID="head">

    <script language="javascript" type="text/javascript">

        function pageLoad() {
            var searchInput = $('#ctl00_ContentPlaceHolder1_txtReportName');
            // Multiply by 2 to ensure the cursor always ends up at the end;
            // Opera sometimes sees a carriage return as 2 characters.
            var strLength = searchInput.val().length * 2;
            searchInput.focus();
            searchInput[0].setSelectionRange(strLength, strLength);
        }

        function SearchPlayer(e, buttonName) {
            //the purpose of this function is to allow the enter key to 
            //point to the correct button to click.
            var key;

            if (window.event)
                key = window.event.keyCode;     //IE
            else
                key = e.which;     //firefox

        }

        function onlyNumbers(evt) {
            var e = event || evt; // for trans-browser compatibility
            var charCode = e.which || e.keyCode;

            if (charCode > 31 && (charCode < 48 || charCode > 57))
                return false;

            return true;

        }
        function launchWindow(id) {

            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.8);

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', winH / 2 - $(id).height());
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);


        }


        var itr = 0;
        function launchWindow(id, url, headerName, PlayerId) {
            if (itr == 0) {
                //Get the screen height and width
                var maskHeight = $(document).height();
                var maskWidth = $(window).width();

                //Set heigth and width to mask to fill up the whole screen
                $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

                //transition effect
                $('#mask').fadeIn(1000);

                $('#mask').fadeTo("slow", 0.5);

                LoadPopup_Url('ReportPopup.aspx', 'Report');

                //Get the window height and width
                var winH = $(window).height();
                var winW = $(window).width();

                //Set the popup window to center
                $(id).css('top', (winH + 150) / 2 - $(id).height());
                $(id).css('left', winW / 2 - $(id).width() / 2);

                //transition effect
                $(id).fadeIn(2000);

                itr = 0;

                if (itr != 0 && !$("#ctl00_FramePopUp1").is(":visible")) {
                    $('#mask').hide();
                    $('.window').hide();
                }
                $('.window #close').click(function () {
                    $('#mask').hide();
                    $('.window').hide();
                });

                $('.window #button').click(function () {
                    $('#mask').hide();
                    $('.window').hide();
                });
                //if mask is clicked
                $('#mask').click(function () {
                    $(this).hide();
                    $('.window').hide();
                });
                return false;
            }
        }

        function LoadPopup_Url(url, headerName) {
            document.getElementById('ctl00_FramePopUp1').src = "";
            document.getElementById('ctl00_FramePopUp1').src = url;
            document.getElementById("popupheader").innerHTML = headerName + "<a id='close' title='Close' tabindex='' class='close-link'>Close</a>";

        }

        function ReportError(msg, title) {
            ShowHidePatronBalance();
            var dvtitle = window.parent.document.getElementById("dvpopupheader");
            var ele = window.parent.document.getElementById("dvpopup");
            var dvmsg = window.parent.document.getElementById("dvpopupmsg");
            ele.style.display = "block";
            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;
        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstReports.ClientID %>');
             var tb = document.getElementById('<%= txtReportName.ClientID %>');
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

 function UnSelectedPropertyFilter() {

            var selectionEl = document.getElementById('<%= lstproperty.ClientID %>');
             var tb = document.getElementById('<%= txtUnSelectedPropertyFilter.ClientID %>');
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

 function SelectedPropertyFilter() {

            var selectionEl = document.getElementById('<%= lstselectedproperty.ClientID %>');
             var tb = document.getElementById('<%= txtSelectedPropertyFilter.ClientID %>');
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

 function CriteraSearchList() {

            var selectionEl = document.getElementById('<%= lstcriteria1.ClientID %>');
             var tb = document.getElementById('<%= txtCritera.ClientID %>');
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

 function SelectedCreteriaSearchList() {

            var selectionEl = document.getElementById('<%= lstselectedcriteria1.ClientID %>');
             var tb = document.getElementById('<%= txtSelectedCreteria.ClientID %>');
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

 function PartonFilterSearchList() {

            var selectionEl = document.getElementById('<%= lstPropertyParton.ClientID %>');
             var tb = document.getElementById('<%= txtPropertyPartonFilter.ClientID %>');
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

 function PartonSelectedFilterSearchList() {

            var selectionEl = document.getElementById('<%= lstPartonSelected.ClientID %>');
             var tb = document.getElementById('<%= txtPartonSelectedFilter.ClientID %>');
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

</asp:Content>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Administrator Reports</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">

                        <div class="col-3">
                            <span>Select Report Type</span>
                            <asp:DropDownList ID="ddlReportType" runat="server" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlReportType_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                            <asp:TextBox ID="txtReportName" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstReports" runat="server" CssClass="form-control form-control-sm" AutoPostBack="false"
                                Style="height: 92%; border-top: none;" onchange="selectitem();"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <h3 class="card-title">Selected Report Criteria</h3>
                                    <br />
                                    <asp:Label ID="lblrptDesc" CssClass="text-bold" runat="server"></asp:Label>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:UpdatePanel ID="updReport" runat="server">
                                        <ContentTemplate>
                                            <asp:Panel ID="pnlRating" runat="server">
                                                <div class="row form-group">
                                                    <div class="col-5 col-md-5">
                                                        <span>Player ID</span>
                                                        <asp:TextBox ID="txtUnivPlayerId" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>

                                                    <div class="col-1 col-md-1">
                                                    </div>
                                                    <div class="col-3 col-md-3">
                                                        <span>From Date</span>
                                                        <div class="input-group date datePicker" id="fromStartDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtfrmDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#fromStartDate" />
                                                            <div class="input-group-append" data-target="#fromStartDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="col-3 col-md-3">
                                                        <span>To Date</span>
                                                        <div class="input-group date datePicker" id="reportEndDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#reportEndDate" onblur="javascript:SetEndTime(this.value)" />
                                                            <div class="input-group-append" data-target="#reportEndDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-5 col-md-5">
                                                        <span>Property List</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2">
                                                    </div>
                                                    <div class="form-group col-5 col-md-5">
                                                        <span>Selected Properties</span>
                                                    </div>
                                                </div>

                                                <asp:Panel runat="server" ID="pnlProperty" Visible="true">
                                                    <asp:Panel ID="pnlRatingType" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtUnSelectedPropertyFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnSelectedPropertyFilter()" onsearch="UnSelectedPropertyFilter()"
                                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstproperty" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="BtnAdd" runat="server" CssClass="btn btn-sm" OnClick="BtnAdd_Click">
                                                                <i class="fa fa-2x fa-angle-right text-info"></i> 
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="Btnremove" runat="server" CssClass="btn btn-sm" OnClick="Btnremove_Click">
                                                                 <i class="fa fa-2x fa-angle-left text-info"></i>
                                                    </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtSelectedPropertyFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedPropertyFilter()" onsearch="SelectedPropertyFilter()" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstselectedproperty" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                </asp:Panel>

                                                <div class="row">
                                                    <div class="form-group col-5 col-md-5">
                                                        <span>Criteria Set 2</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2">
                                                    </div>
                                                    <div class="form-group col-5 col-md-5">
                                                        <span>Selected Criteria</span>
                                                    </div>
                                                </div>

                                                <asp:Panel runat="server" ID="pnlCreteria" Visible="true">
                                                    <asp:Panel ID="Panel2" runat="server" CssClass="row">
                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtCritera" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="CriteraSearchList()" onsearch="CriteraSearchList()"
                                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstcriteria1" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                        </div>

                                                        <div class="col-2 col-md-2 pt-4">
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnCriteriaAdd" runat="server" CssClass="btn btn-sm" OnClick="btnCriteriaAdd_Click">
                                                                <i class="fa fa-2x fa-angle-right text-info"></i> 
                                                                </asp:LinkButton>
                                                            </div>
                                                            <div class="form-group text-center">
                                                                <asp:LinkButton ID="btnCriteriaRemove" runat="server" CssClass="btn btn-sm" OnClick="btnCriteriaRemove_Click">
                                                                 <i class="fa fa-2x fa-angle-left text-info"></i>
                                                                         </asp:LinkButton>
                                                            </div>
                                                        </div>

                                                        <div class="col-5 col-md-5">
                                                            <asp:TextBox ID="txtSelectedCreteria" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedCreteriaSearchList()" onsearch="SelectedCreteriaSearchList()" MaxLength="80"
                                                                runat="server" placeholder="Search"></asp:TextBox>
                                                            <asp:ListBox ID="lstselectedcriteria1" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                        </div>
                                                    </asp:Panel>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <asp:Panel ID="PnlPatronBalance" runat="server" CssClass="displayNone">
                                                <div class="row form-group">
                                                    <div class="col-4 col-md-4">
                                                        <span>Buckets</span>
                                                        <asp:DropDownList runat="server" ID="ddlBucketView" CssClass="form-control form-control-sm searchable" multiple="true" SelectionMode="Multiple"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <span>Universal IDs</span>
                                                        <asp:TextBox ID="txtPatronsUniversalIds" onkeypress="return allowOnlyAlphaNumeric(this,event);" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <span>Source</span>
                                                        <asp:DropDownList runat="server" ID="ddlTransactionType" CssClass="form-control form-control-sm searchable" multiple="true" SelectionMode="Multiple"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <span>From Date</span>
                                                        <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                            <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span>From Time</span>
                                                        <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span>To Date</span>
                                                        <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" onblur="javascript:SetEndTime(this.value)" />
                                                            <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <span>To Time</span>
                                                        <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-5 col-md-5">
                                                        <span>Property List</span>
                                                    </div>
                                                    <div class="form-group col-2 col-md-2">
                                                    </div>
                                                    <div class="form-group col-5 col-md-5">
                                                        <span>Selected Properties</span>
                                                    </div>
                                                </div>

                                                <asp:Panel ID="pnlPropertySource" runat="server" CssClass="row">
                                                    <div class="col-5 col-md-5">
                                                        <asp:TextBox ID="txtPropertyPartonFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="PartonFilterSearchList()" onsearch="PartonFilterSearchList()"
                                                            MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                        <asp:ListBox ID="lstPropertyParton" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                                    </div>

                                                    <div class="col-2 col-md-2 pt-4">
                                                        <div class="form-group text-center">
                                                            <button type="button" ID="BtnPatronAdd" runat="server" class="btn btn-sm" onclick="AddItemsToList();">
		                                                                    <i class="fa fa-2x fa-angle-right text-info"></i> 
                                                            </button>
                                                        </div>

                                                        <div class="form-group text-center">
                                                            <button type="button" ID="BtnPatronRemove" runat="server" class="btn btn-sm" onclick="RemoveItemsFromList();">
		                                                                    <i class="fa fa-2x fa-angle-left text-info"></i>
                                                            </button>
                                                        </div>
                                                    </div>

                                                    <div class="col-5 col-md-5">
                                                        <asp:TextBox ID="txtPartonSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="PartonSelectedFilterSearchList()" onsearch="PartonSelectedFilterSearchList()" MaxLength="80"
                                                            runat="server" placeholder="Search"></asp:TextBox>
                                                        <asp:ListBox ID="lstPartonSelected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                                    </div>
                                                </asp:Panel>
                                            </asp:Panel>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="BtnNext" runat="server" Text="Launch" CssClass="btn btn-sm btn-success" OnClick="BtnNext_Click" />
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnSelectedProps" runat="server" />
    <asp:HiddenField ID="hdnTransactionType" runat="server" />
    <asp:HiddenField ID="hdnBucketView" runat="server" />
    <asp:HiddenField ID="hidDateFormat" runat="server" />
    <asp:HiddenField ID="hdnCurrentDate" runat="server" Value="" />
    <asp:HiddenField ID="hdnPropertySelectedValues" runat="server" Value="" />
    <asp:HiddenField ID="hdnSelectedBucket" runat="server" ClientIDMode="Static" Value="" />
    <asp:HiddenField ID="hdnSelectedTranType" runat="server" ClientIDMode="Static" Value="" />

    <script type="text/javascript">
        $(function () {
            $("#ddlBucketView").change(function () {
                $('#hdnSelectedBucket').val($(this).val())
            });
        });

        $(document).ready(function () {
            if ($('#hdnSelectedBucket').val() != '') {
                var selectedBuckets = $('#hdnSelectedBucket').val().split(',');
                if (selectedBuckets != '') {
                    $("#ddlBucketView").val(selectedBuckets).trigger('change');
                }
            }
            else {
                $("#ddlBucketView").val('').trigger('change');
            }
        });


        $(function () {
            $("#ddlTransactionType").change(function () {
                $('#hdnSelectedTranType').val($(this).val())
            });
        });

        $(document).ready(function () {
            if ($('#hdnSelectedTranType').val() != '') {
                var selectedBuckets = $('#hdnSelectedTranType').val().split(',');
                if (selectedBuckets != '') {
                    $("#ddlTransactionType").val(selectedBuckets).trigger('change');
                }
            }
            else {
                $("#ddlTransactionType").val('').trigger('change');
            }
        });

    </script>

    <script type="text/javascript">     
        function GetDateFormat() {
            var date = new Date(2000, 10, 22);
            var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
            var format = date.toLocaleDateString(lang);
            format = format.replace('2000', 'yyyy').replace('11', 'mm').replace('22', 'dd');
            return format;
        }   

        function startTimeChanged(ev) {
            if (ev != undefined) {
                var output = $('#startTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtStartTime.ClientID%>").value = output;
            }
        }
        function endTimeChanged(ev) {
            if (ev != undefined) {
                var output = $('#endTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtEndTime.ClientID%>").value = output;
            }
        }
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
                    document.getElementById("<%=txtStartTime.ClientID%>").defaultValue = currentTime;
                 }
                 else {
                     document.getElementById("<%=txtStartTime.ClientID%>").defaultValue = "12:00 AM";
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
                document.getElementById("<%=txtEndTime.ClientID%>").defaultValue = "11:59 PM";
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
                //var output = month + '/' + day + '/' + year;
                var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                 var localDate = new Date(year, month - 1, day);
                 document.getElementById('<%= txtStartDate.ClientID%>').value = localDate.toLocaleDateString(lang);
                SetStartTime(document.getElementById('<%= txtStartDate.ClientID%>').value);
            }
        }

        function endDateChanged(ev) {           
            $(this).datepicker('hide');
            if (ev.date != undefined && !document.getElementById("<%=txtEndDate.ClientID%>").disabled) {
                 var date = ev.date.toString();
                 var year = date.slice(-4),
                     month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                         'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                     day = date.substr(8, 2);

                 if (year == 'ime)') {
                     year = date.substr(11, 4)
                 }
                 var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                 var localDate = new Date(year, month - 1, day);
                document.getElementById("<%=txtEndDate.ClientID%>").value = localDate.toLocaleDateString(lang);
                
                 SetEndTime(document.getElementById("<%=txtEndDate.ClientID%>").value);
            }
        }


        function Display() {

            var select = document.getElementById('<%=lstReports.ClientID %>');
             var len = select.options.length;

             for (var j = 0; j < len; j++) {
                 if (document.getElementById('<%=lstReports.ClientID %>').options[j].selected) {

                    document.getElementById('<%=lblrptDesc.ClientID %>').innerHTML = select[j].innerText;
                    if (select[j].innerText == "Patron Balance Details") {
                        document.getElementById('<%=PnlPatronBalance.ClientID%>').style.display = "block";
                        document.getElementById("tr3").style.display = "none";
                        document.getElementById("tr4").style.display = "none";
                        document.getElementById("tr5").style.display = "none";

                    }
                    else {

                        document.getElementById('<%=PnlPatronBalance.ClientID%>').style.display = "none";
                        document.getElementById("tr3").style.display = "block";
                        document.getElementById("tr4").style.display = "block";
                        document.getElementById("tr5").style.display = "block";
                    }
                }
            }
        }


    </script>

    <script language="javascript" type="text/javascript">
       function selectitem() {          
           // initialize input widgets first
           var select = document.getElementById('<%=lstReports.ClientID %>');

            var len = select.options.length;
           
            for (var j = 0; j < len; j++) {
                if (document.getElementById('<%=lstReports.ClientID %>').options[j].selected) {
                   
                     document.getElementById('<%=lblrptDesc.ClientID %>').innerHTML = select[j].innerText;
                    if (select[j].innerText == "Patron Balance Details") {
                        document.getElementById("ctl00_ContentPlaceHolder1_PnlPatronBalance").style.display = "block";
                        document.getElementById("ctl00_ContentPlaceHolder1_pnlRating").style.display = "none";
                    }
                    else {                        
                        document.getElementById("ctl00_ContentPlaceHolder1_PnlPatronBalance").style.display = "none";
                        document.getElementById("ctl00_ContentPlaceHolder1_pnlRating").style.display = "block";
                   }
                   break;
               }
           }
           ShowFromDate();
           ShowToDate();
       }


        function ShowFromDate() {           
            var today = new Date();
            var localDate = new Date(today.getFullYear(), today.getMonth(), today.getDate() - 1);
            var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;

             document.getElementById('<%= txtStartDate.ClientID%>').value = localDate.toLocaleDateString(lang);
             SetStartTime(document.getElementById('<%= txtStartDate.ClientID%>').value);            
        }
        function ShowToDate() {
          
            var today = new Date();
            var localDate = new Date(today.getFullYear(), today.getMonth(), today.getDate() - 1);
            var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;

            document.getElementById("<%=txtEndDate.ClientID%>").value = localDate.toLocaleDateString(lang);                
            SetEndTime(document.getElementById("<%=txtEndDate.ClientID%>").value);
        }

       function allowOnlyAlphaNumeric(object, e) {
           var regex = new RegExp("^[a-zA-Z0-9,]*$");
           var str = String.fromCharCode(!e.charCode ? e.which : e.charCode);
           if (regex.test(str)) {

               return true;
           }
           if (object.text == "") {
               return true;
           }
           e.preventDefault();
           return false;
       }
       function AddItemsToList() {
           var source = document.getElementById('<%= lstPropertyParton.ClientID %>');
            var target = document.getElementById('<%= lstPartonSelected.ClientID %>');
            var count = source.length;
            var item = null;
            for (var i = count - 1; i >= 0; i--) {
                item = source.options[i];
                if (item.selected) {
                    source.remove(i);
                    target.add(item);
                }
            }

            var values = "";
            var addedValues = document.getElementById('<%= lstPartonSelected.ClientID %>');
            for (var i = addedValues.length - 1; i >= 0; i--) {
                values = values + addedValues.options[i].value + ",";
                target.options[i].selected = false;
            }
           values = values.replace(/,\s*$/, "");
            document.getElementById('<%= hdnPropertySelectedValues.ClientID %>').value = values;

       }
       function RemoveItemsFromList() {
           var target = document.getElementById('<%= lstPropertyParton.ClientID %>');
            var source = document.getElementById('<%= lstPartonSelected.ClientID %>');
            var count = source.length;
            for (var i = count - 1; i >= 0; i--) {
                var item = source.options[i];
                if (item.selected) {
                    source.remove(i);
                    target.add(item);
                }
            }

            var removedValues = document.getElementById('<%= lstPropertyParton.ClientID %>');
            for (var i = removedValues.length - 1; i >= 0; i--) {

                target.options[i].selected = false;
            }

            var values = "";
            var addedValues = document.getElementById('<%= lstPartonSelected.ClientID %>');
            for (var i = addedValues.length - 1; i >= 0; i--) {
                values = values + addedValues.options[i].value + ",";
                target.options[i].selected = false;
            }

            document.getElementById('<%= hdnPropertySelectedValues.ClientID %>').value = values;
       }

        function ShowHidePatronBalance() {

            var select = document.getElementById('<%=lstReports.ClientID %>');
            var len = select.options.length;

            for (var j = 0; j < len; j++) {
                if (document.getElementById('<%=lstReports.ClientID %>').options[j].selected) {

                     document.getElementById('<%=lblrptDesc.ClientID %>').innerHTML = select[j].innerText;
                    if (select[j].innerText == "Patron Balance Details") 
                    {
                        document.getElementById("ctl00_ContentPlaceHolder1_PnlPatronBalance").style.display = "block";
                        document.getElementById("ctl00_ContentPlaceHolder1_pnlRating").style.display = "none";
                    }
                    else 
                    {                        
                        document.getElementById("ctl00_ContentPlaceHolder1_PnlPatronBalance").style.display = "none";
                        document.getElementById("ctl00_ContentPlaceHolder1_pnlRating").style.display = "block";
                    }
                }
            }
        }
    </script>

</asp:Content>
