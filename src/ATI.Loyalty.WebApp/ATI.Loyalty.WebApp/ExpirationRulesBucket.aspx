<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" EnableEventValidation="false"
    CodeBehind="ExpirationRulesBucket.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigExpirationRule" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="ManageExpRulesBucket" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .hidecolumn {
            display: none;
        }
        .pnlConversionPanelCss {
        border-color: #e6e6e6;
        border-width: 1px;
        border-style: Solid;
        border-radius: 5px;
        padding: 25px 5px 25px 5px;
        position: relative;
        }
 
        .lblConversionRatioCss {
            position: absolute;
            background: #ffff;
            margin-top: -28px;
            position: absolute;
            top: 15px;
            left: 5px;
            background: white;
        }
 
        .select2-selection__rendered {
            padding-right:10px !important;
        }
    </style>
    <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>

    <script type="text/javascript">
        let allowedDates = [];
        let suppressValidation = false;

        $(document).ready(function () {
            $(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });

           $('#<%= ddlDays.ClientID %>').change(function () {
                 debugger
                 const selectedDayIndex = parseInt($(this).val());
                 const dayName = moment().day(selectedDayIndex).format('dddd');
                 setValidDay(dayName);
            });

            $('#<%= txtMontDays.ClientID %>').on('change keyup', function () {
                suppressValidation = true;
                let val = parseInt($(this).val(), 10);

                if (!isNaN(val)) {
                    if (val < 1) {
                        $(this).val(1);
                    } else if (val > 31) {
                        $(this).val(31);
                    }
                }
                restrictCalendarDates(); 
               
                setTimeout(() => suppressValidation = false, 100);
            });

           $('#<%= txtRunDays.ClientID %>').on('change keyup', function () {
                const value = $(this).val().trim();
                const selectedOption = $('#<%= ddlOptions.ClientID %>').val();

               if (selectedOption === "1" && value) {
                   suppressValidation = true;
                   setDatePickerToTodayOnly();
                   setTimeout(() => suppressValidation = false, 100);
               }
               else if (selectedOption === "1" && value === "") {
                   $('#<%=  txtCommonDateTime.ClientID %>').val(String.empty);
               }
                
            });


          $('#<%= ddlOptions.ClientID %>').change(function () {
                $('#<%= txtMontDays.ClientID %>').val(String.empty);
                $('#<%= ddlDays.ClientID %>').val(String.empty);
               $('#<%=  txtCommonDateTime.ClientID %>').val(String.empty);
            });


            $('#commonDateTime').on("change.datetimepicker", function (e) {
                validateCommonDateTime();
            });

            $('#commonDateTime').on("dp.hide", function () {
                validateCommonDateTime();
            });

            $('#<%= txtCommonDateTime.ClientID %>').on('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    return false;
                }
            });

               

            $('#<%= ddlMonth.ClientID %>, #<%= txtMonthDays.ClientID %>').on('change keyup', function () {
    const selectedMonth = parseInt($('#<%= ddlMonth.ClientID %>').val());
               const dayValue = parseInt($('#<%= txtMonthDays.ClientID %>').val());

               if (!selectedMonth || isNaN(dayValue) || dayValue < 1 || dayValue > 31) {
                   return; // Invalid input
               }

               const now = moment().startOf('day');
               let startYear = now.year();

               const selectedDateThisYear = moment({ year: startYear, month: selectedMonth - 1, day: dayValue });

               // If selected date has already passed this year, start from next year
               if (selectedDateThisYear.isBefore(now, 'day')) {
                   startYear += 1;
               }

               const enabledDates = [];

               // Generate only valid dates for the selected day/month over next 5 years
               for (let i = 0; i < 5; i++) {
                   const year = startYear + i;
                   const date = moment({ year, month: selectedMonth - 1, day: dayValue });

                   if (date.isValid()) {
                       enabledDates.push(date);
                   }
               }

               if (enabledDates.length === 0) {
                   return;
               }

               allowedDates = enabledDates;
               suppressValidation = true;

               const maxDate = enabledDates[enabledDates.length - 1]; // last allowed date
               const minDate = enabledDates[0]; // first allowed date

               $('#commonDateTime').datetimepicker('destroy');
               $('#commonDateTime').datetimepicker({
                   format: 'MM/DD/YYYY',
                   minDate: minDate,
                   maxDate: maxDate,
                   enabledDates: allowedDates,
                   icons: {
                       time: 'far fa-clock',
                       date: 'far fa-calendar-alt',
                       up: 'fas fa-arrow-up',
                       down: 'fas fa-arrow-down',
                       previous: 'fas fa-chevron-left',
                       next: 'fas fa-chevron-right',
                       today: 'far fa-calendar-check',
                       clear: 'far fa-trash-alt',
                       close: 'far fa-times-circle'
                   }
               });

               // Set to the first upcoming allowed date (today or later)
               const initialDate = allowedDates.find(d => d.isSameOrAfter(now));
               if (initialDate) {
                   $('#commonDateTime').datetimepicker('date', initialDate);
               }

               setTimeout(() => suppressValidation = false, 100);
           });




            $('#<%= ddlMonth.ClientID %>').change(function () {
                $('#<%=  txtCommonDateTime.ClientID %>').val(String.empty);
            });

          
         });
        

        function setDatePickerToTodayOnly() {
            suppressValidation = true;

            const startDate = moment().startOf('day');
            const endDate = moment().add(5, 'years').endOf('day');

            allowedDates = [];
            let tempDate = startDate.clone();
            while (tempDate.isSameOrBefore(endDate, 'day')) {
                allowedDates.push(tempDate.clone());
                tempDate.add(1, 'days');
            }

            $('#commonDateTime').datetimepicker('destroy');
            $('#commonDateTime').datetimepicker({
                format: 'MM/DD/YYYY',
                minDate: startDate,
                maxDate: endDate,
                icons: {
                    time: 'far fa-clock',
                    date: 'far fa-calendar-alt',
                    up: 'fas fa-arrow-up',
                    down: 'fas fa-arrow-down',
                    previous: 'fas fa-chevron-left',
                    next: 'fas fa-chevron-right',
                    today: 'far fa-calendar-check',
                    clear: 'far fa-trash-alt',
                    close: 'far fa-times-circle'
                }
            });

            $('#commonDateTime').datetimepicker('date', startDate);

            setTimeout(() => suppressValidation = false, 100);
        }


        function validateCommonDateTime() {
            if (suppressValidation) return;
            const isDaily = $('#<%= rbDaily.ClientID %>').prop('checked');
            const isYearly = $('#<%= rbYearly.ClientID %>').prop('checked'); 
            const inputVal = $('#<%= txtCommonDateTime.ClientID %>').val();
           const m = moment(inputVal, 'MM/DD/YYYY', true);

           if (!m.isValid() && inputVal !== '')
           {
               if (allowedDates.length > 0) {
                suppressValidation = true;
                $('#commonDateTime').datetimepicker('date', allowedDates[0]);
                setTimeout(() => suppressValidation = false, 100);
            } else {
                $('#<%= txtCommonDateTime.ClientID %>').val('');
            }
            return;
           }

           const selectedOption = $('#<%= ddlOptions.ClientID %>').val();

            if (selectedOption === "2") {
                // Here we are handling Monthly frequency which is selectedOption - 2
                const isValid = allowedDates.some(d => moment(d).isSame(m, 'day'));

                if (!isValid) {
                    if (allowedDates.length > 0) {
                        suppressValidation = true;
                        $('#commonDateTime').datetimepicker('date', allowedDates[0]);

                        setTimeout(() => suppressValidation = false, 100);
                    } else {
                        $('#<%= txtCommonDateTime.ClientID %>').val('');
                    }
                }

            }
            else if (selectedOption === "3") {
                //Here we are handling weekly frequency which is selectedOption - 3
                const dayOfWeek = m.day();
                if (dayOfWeek !== allowedDay) {
                    suppressValidation = true;
                    const correctedDate = moment().day(allowedDay);
                    if (correctedDate.isBefore(moment(), 'day')) {
                        correctedDate.add(1, 'weeks');
                    }

                    $('#commonDateTime').datetimepicker('date', correctedDate);
                    setTimeout(() => suppressValidation = false, 100);
                }

            }
            else if (isDaily && selectedOption === "1") {
                //daily
                const isValid = allowedDates.some(d => moment(d).isSame(m, 'day'));

                if (!isValid) {
                    suppressValidation = true;

                    if (allowedDates.length > 0) {
                        $('#commonDateTime').datetimepicker('date', allowedDates[0]);
                    } else {
                        $('#<%= txtCommonDateTime.ClientID %>').val('');
                    }

                    setTimeout(() => suppressValidation = false, 100);
                }

            }
            else if (isYearly) {
                 const currentYear = moment().year();
                 const yearLimit = currentYear + 5;

                 const inputDay = m.date();         
                 const inputMonth = m.month();      
                 const inputYear = m.year();

                 const isValidYear = inputYear >= currentYear && inputYear <= yearLimit;
                 const isValidDayMonth = allowedDates.some(d => {
                     const allowed = moment(d);
                     return allowed.date() === inputDay && allowed.month() === inputMonth;
                 });

                 if (!isValidYear || !isValidDayMonth) {

                     if (allowedDates.length > 0) {
                         suppressValidation = true;

                         // Pick first allowed date from future (max 5 years)
                         const fallbackDate = allowedDates.find(d => {
                             const date = moment(d);
                             const testYear = moment().year();
                             for (let y = testYear; y <= yearLimit; y++) {
                                 const testDate = moment({ year: y, month: date.month(), date: date.date() });
                                 if (testDate.isSameOrAfter(moment(), 'day')) return true;
                             }
                             return false;
                         });

                         if (fallbackDate) {
                             // Set first valid fallback date (with current or future year)
                             const fallbackMoment = moment(fallbackDate);
                             const today = moment();
                             let corrected = moment({ year: today.year(), month: fallbackMoment.month(), date: fallbackMoment.date() });

                             if (corrected.isBefore(today, 'day')) {
                                 corrected.add(1, 'year');
                             }

                             $('#commonDateTime').datetimepicker('date', corrected);
                         } else {
                             $('#<%= txtCommonDateTime.ClientID %>').val('');
                         }

                         setTimeout(() => suppressValidation = false, 100);
                     } else {
                         $('#<%= txtCommonDateTime.ClientID %>').val('');
                     }
                 }
            }

            
        }



        function restrictCalendarDates() {
            if (allowedDates.length) {
                suppressValidation = true;
                $('#commonDateTime').datetimepicker('date', allowedDates[0]);
                setTimeout(() => suppressValidation = false, 100);
            }
            const selectedOption = $('#<%= ddlOptions.ClientID %>').val();
            const endYear = moment().year() + 5;
            const maxDate = moment().endOf('year').year(endYear);
            if (selectedOption === "2") {
                const dayOfMonth = parseInt($('#<%= txtMontDays.ClientID %>').val());
                allowedDates = generateMonthlyPickableDates(dayOfMonth, endYear);
                if (isNaN(dayOfMonth) || dayOfMonth < 1 || dayOfMonth > 31) {
                    allowedDates = []; 
                    return;
                }

                const disabledDates = generateDisabledDatesExcept(dayOfMonth, endYear);

                $('#commonDateTime').datetimepicker('destroy');

                $('#commonDateTime').datetimepicker({
                    format: 'MM/DD/YYYY',
                    minDate: moment().startOf('day'),
                    maxDate: maxDate,
                    icons: {
                        time: 'far fa-clock',
                        date: 'far fa-calendar-alt',
                        up: 'fas fa-arrow-up',
                        down: 'fas fa-arrow-down',
                        previous: 'fas fa-chevron-left',
                        next: 'fas fa-chevron-right',
                        today: 'far fa-calendar-check',
                        clear: 'far fa-trash-alt',
                        close: 'far fa-times-circle'
                    },
                    disabledDates: disabledDates
                });
                if (allowedDates.length) {
                    $('#commonDateTime').datetimepicker('date', allowedDates[0]);
                }
            }
        }
        function generateMonthlyPickableDates(dayOfMonth, endYear) {
            const allowed = [];
            let cur = moment().startOf('month').date(dayOfMonth);

            if (moment().isAfter(cur, 'day')) {
                cur.add(1, 'month');
            }

            while (cur.year() <= endYear) {
                let d = cur.clone();
                if (d.date() !== dayOfMonth) {
                    d = d.clone().endOf('month');
                }
                allowed.push(d);
                cur.add(1, 'month').date(dayOfMonth);
            }
            return allowed;
        }


        function generateDisabledDatesExcept(dayOfMonth, endYear) {
            const disabledDates = [];
            const today = moment();
            let current = today.clone().startOf('month');

            while (current.year() <= endYear) {
                const daysInMonth = current.daysInMonth();

                for (let d = 1; d <= daysInMonth; d++) {
                    const date = current.clone().date(d);

                    if (date.isBefore(today, 'day')) continue;

                    if (d !== dayOfMonth) {
                        disabledDates.push(date);
                    }
                }

                current.add(1, 'month').startOf('month');
            }

            return disabledDates;
        }




        function ExpirationRulesSearchList() {

            var selectionEl = document.getElementById('<%= lstExpirationRule.ClientID %>');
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


        function setValidDay(dayName) {
            const daysMap = {
                "Sunday": 0,
                "Monday": 1,
                "Tuesday": 2,
                "Wednesday": 3,
                "Thursday": 4,
                "Friday": 5,
                "Saturday": 6
            };
            allowedDay = daysMap[dayName];
            $('#commonDateTime').datetimepicker('destroy');

            $('#commonDateTime').datetimepicker({
                format: 'MM/DD/YYYY',
                minDate: moment(),
                icons: {
                    time: 'far fa-clock',
                    date: 'far fa-calendar-alt',
                    up: 'fas fa-arrow-up',
                    down: 'fas fa-arrow-down',
                    previous: 'fas fa-chevron-left',
                    next: 'fas fa-chevron-right',
                    today: 'far fa-calendar-check',
                    clear: 'far fa-trash-alt',
                    close: 'far fa-times-circle'
                },
                daysOfWeekDisabled: [0, 1, 2, 3, 4, 5, 6].filter(d => d !== allowedDay)
            });
        }


  

        function validateDate(sender, args) {
            var isOneTime = document.getElementById('<%= rbOneTime.ClientID %>').checked;
            var commonDateTimeVal = document.getElementById('<%= txtCommonDateTime.ClientID %>').value.trim();

            if (isOneTime) {
                args.IsValid = true; 
                $('#lblMessage').text('');
            } 
            else if (!isOneTime && commonDateTimeVal === '') {
                args.IsValid = false;
                $('#lblMessage').html("<span style='color:red;'>Start Date is required.</span>");
            } 
           
          }

    </script>

</asp:Content>

<asp:Content ID="ContentHolder" runat="server" ContentPlaceHolderID="ContentPlaceHolder1" ClientIDMode="Static">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Expiration Rules</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <asp:UpdatePanel ID="updTransactions" runat="server" UpdateMode="Always">
                    <ContentTemplate>

                        <div class="card-body">
                            <div class="row form-group">
                                <div class="col-3">
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="<%$ Resources: DdlStatusValue1 %>" Value="All" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="<%$ Resources: DdlStatusValue2 %>" Value="Active"></asp:ListItem>
                                        <asp:ListItem Text="<%$ Resources: DdlStatusValue3 %>" Value="Inactive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="ExpirationRulesSearchList()" onsearch="ExpirationRulesSearchList()" runat="server" placeholder="Search"
                                        CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                    <asp:ListBox ID="lstExpirationRule" runat="server" CssClass="form-control form-control-sm border-top-0" AutoPostBack="True"
                                        Style="height: 555px;" OnSelectedIndexChanged="lstExpirationRule_SelectedIndexChanged"></asp:ListBox>
                                </div>

                                <div class="col-9">
                                    <div class="card">
                                        <div class="card-header">
                                            <ul class="card-title nav nav-pills">
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnDfneExprtn" runat="server" CssClass="nav-link" Text="Define Expiration" OnClick="btnDfneExprtn_Click" CausesValidation="false" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnSchdle" runat="server" CssClass="nav-link" Text="Schedule" OnClick="btnSchdle_Click" />
                                                </li>
                                                <li class="nav-item">
                                                    <asp:LinkButton ID="btnBcktSdng" runat="server" CssClass="nav-link" Text="Bucket Seeding" OnClick="btnBcktSdng_Click" />
                                                </li>
                                            </ul>

                                            <div class="card-tools">
                                                <asp:LinkButton ID="btnAddExpirationRule" runat="server" CssClass="btn btn-tool bg-info mt-0" ToolTip="Add Expiration Rule" OnClick="btnAddExpirationRule_Click">
                                            <i class="fa fa-plus"></i>     
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="card-body" style="min-height: 500px;">
                                            <asp:Panel ID="pnlTab1" runat="server">
                                                <div class="row">
                                                    <div class="form-group col-4 col-md-4">
                                                        <asp:Label ID="lblExpirationRule" runat="server" Text="<%$ Resources: lblExpirationRuleTxt %>"></asp:Label>
                                                        <asp:TextBox ID="txtExpirationRule" MaxLength="128" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-4 col-md-4">
                                                        <asp:Label ID="Label11" runat="server" Text="<%$ Resources: Label11Txt %>"></asp:Label>
                                                        <asp:DropDownList ID="ddlBucketToExpire" runat="server" DataTextField="Name" CssClass="form-control form-control-sm searchable" DataValueField="ID"></asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-4 col-md-4 mt-4 form-check">
                                                        <asp:CheckBox ID="chkActive" runat="server" Text="<%$ Resources: ChkSpanActive %>" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-2 col-md-2">
                                                        <asp:RadioButton ID="rbtExprOnDate" CssClass="form-check" GroupName="ExpireDateOption" runat="server" Text="<%$ Resources: SpanExpDate %>" OnCheckedChanged="rbtExprOnDate_CheckedChanged" AutoPostBack="true" />
                                                    </div>

                                                    <div class="form-group col-2 col-md-2">
                                                        <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtFixedFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                            <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-4 col-md-4">
                                                        <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                            <asp:TextBox ID="txtFixedFromTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:RadioButton ID="rbtExprOldrThn" GroupName="ExpireDateOption" runat="server" Text="<%$ Resources: SpanOlderThan %>" OnCheckedChanged="rbtExprOldrThn_CheckedChanged" AutoPostBack="true" />
                                                    </div>

                                                    <div class="form-group col-1 col-md-1">
                                                        <asp:TextBox ID="txtExprOldrThn" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="9"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-4 col-md-4">
                                                        <asp:DropDownList ID="ddlExprOldrThn" runat="server" CssClass="form-control form-control-sm searchable">
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue1 %>" Value="1" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue2 %>" Value="5" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue3 %>" Value="2" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue4 %>" Value="3" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue5 %>" Value="4" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-4 col-md-4">
                                                        <asp:RadioButton ID="rbtExprPlyrInactve" CssClass="form-check" GroupName="ExpireDateOption" Text="<%$ Resources: SpanInactivePlayer %>" runat="server" OnCheckedChanged="rbtExprPlyrInactve_CheckedChanged" AutoPostBack="true" />
                                                    </div>

                                                    <div class="form-group col-1 col-md-1">
                                                        <asp:TextBox ID="txtExprPlyrInactve" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="9"></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:DropDownList ID="ddlExprPlyrInactve" runat="server" CssClass="form-control form-control-sm searchable">
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue1 %>" Value="1" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue2 %>" Value="5" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue3 %>" Value="2" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue4 %>" Value="3" />
                                                            <asp:ListItem Text="<%$ Resources: ddlExprOldrThnValue5 %>" Value="4" />
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:RadioButton ID="rbtExpBlnceAftr" CssClass="form-check" GroupName="ExpireDateOption" Text="<%$ Resources: SpanExpBalAfter %>" runat="server" OnCheckedChanged="rbtExpBlnceAftr_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                    <div class="form-group col-2 col-md-2">
                                                        <asp:TextBox ID="txtExpBlnceAftr" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="9"></asp:TextBox>
                                                    </div>
                                                    <div class="form-group col-1 col-md-1">
                                                        <span><%=Localize("SpanTrips") %></span>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:RadioButton ID="rbtRecurring" CssClass="form-check" GroupName="ExpireDateOption" Text="<%$ Resources: SpanRecuringExp %>" runat="server" OnCheckedChanged="rbtRecurring_CheckedChanged" AutoPostBack="true" />
                                                    </div>
                                                </div>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlTab2" runat="server">
                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:RadioButton ID="rbOneTime" GroupName="ExpireScheduleOption" Text="<%$ Resources: SpanOntimeOcc %>" runat="server" OnCheckedChanged="rbOneTime_CheckedChanged" AutoPostBack="true"/>
                                                    </div>

                                                    <div class="form-group col-4 col-md-4">
                                                        <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtScheduleStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                            <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="form-group col-4 col-md-4">
                                                        <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                            <asp:TextBox ID="txtScheduleStartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startTime"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <asp:Panel ID="pnlConversionPanel12" runat="server" CssClass="pnlConversionPanelCss">
                                                 <asp:Label ID="lblConver" runat="server" Text="Schedule occurence" ToolTip="" CssClass="lblConversionRatioCss" />
                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:RadioButton ID="rbDaily" GroupName="ExpireScheduleOption" Text="<%$ Resources: FrequencyRunEveryDay %>" runat="server" OnCheckedChanged="rbDaily_CheckedChanged" AutoPostBack="true" />
                                                    </div>

                                                    <div class="form-group col-1 col-md-1">
                                                        <asp:TextBox ID="txtRunDays" runat="server" CssClass="form-control form-control-sm numeric" ></asp:TextBox>
                                                    </div>

                                                    <div class="form-group col-2 col-md-2">
                                                        <asp:DropDownList ID="ddlOptions" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlOptions_SelectedIndexChanged">
                                                            <asp:ListItem Text="Days at" Value="1" />
                                                            <asp:ListItem Text="Month on" Value="2" />
                                                            <asp:ListItem Text="Week on" Value="3" />
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div id="dvMnDys" runat="server" class="form-group col-1 col-md-1">
                                                        <asp:TextBox ID="txtMontDays" type="number" min="1" max="31" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="2" autocomplete="off" />
                                                    </div>

                                                    <div id="dvddlDays" runat="server" class="form-group col-2 col-md-2">
                                                        <asp:DropDownList ID="ddlDays" runat="server" CssClass="form-control form-control-sm" >
                                                            <asp:ListItem Text="<%$ Resources: WeekDay1 %>" Value="1" />
                                                            <asp:ListItem Text="<%$ Resources: WeekDay2 %>" Value="2" />
                                                            <asp:ListItem Text="<%$ Resources: WeekDay3 %>" Value="3" />
                                                            <asp:ListItem Text="<%$ Resources: WeekDay4 %>" Value="4" />
                                                            <asp:ListItem Text="<%$ Resources: WeekDay5 %>" Value="5" />
                                                            <asp:ListItem Text="<%$ Resources: WeekDay6 %>" Value="6" />
                                                            <asp:ListItem Text="<%$ Resources: WeekDay7 %>" Value="7" />
                                                        </asp:DropDownList>
                                                    </div>

                                                    <div class="form-group col-2 col-md-2">
                                                        <div class="input-group date timePicker" id="startRollingTime" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartRollingTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startRollingTime"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#startRollingTime" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="form-group col-1 col-md-1">
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:RadioButton ID="rbYearly" GroupName="ExpireScheduleOption" runat="server" OnCheckedChanged="rbYearly_CheckedChanged" AutoPostBack="true" />
                                                        <span><%=Localize("FrequencyRunEveryYear") %></span>
                                                    </div>
                                                    
                                                    <div class="form-group col-2 col-md-2">
                                                        <asp:DropDownList ID="ddlMonth" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlMonth_SelectedIndexChanged">
                                                            <asp:ListItem Text="<%$ Resources: Month1 %>" Value="1" Selected="True" />
                                                            <asp:ListItem Text="<%$ Resources: Month2 %>" Value="2" />
                                                            <asp:ListItem Text="<%$ Resources: Month3 %>" Value="3" />
                                                            <asp:ListItem Text="<%$ Resources: Month4 %>" Value="4" />
                                                            <asp:ListItem Text="<%$ Resources: Month5 %>" Value="5" />
                                                            <asp:ListItem Text="<%$ Resources: Month6 %>" Value="6" />
                                                            <asp:ListItem Text="<%$ Resources: Month7 %>" Value="7" />
                                                            <asp:ListItem Text="<%$ Resources: Month8 %>" Value="8" />
                                                            <asp:ListItem Text="<%$ Resources: Month9 %>" Value="9" />
                                                            <asp:ListItem Text="<%$ Resources: Month10 %>" Value="10" />
                                                            <asp:ListItem Text="<%$ Resources: Month11 %>" Value="11" />
                                                            <asp:ListItem Text="<%$ Resources: Month12 %>" Value="12" />
                                                        </asp:DropDownList>
                                                    </div>
                                                    
                                                    <div class="form-group col-1 col-md-1">
                                                        <span>on</span>
                                                    </div>

                                                    <div class="form-group col-1 col-md-1">
                                                        <asp:TextBox ID="txtMonthDays" type="number" min="1" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="2" autocomplete="off" />
                                                    </div>

                                                    <div class="form-group col-1 col-md-1">
                                                        <span>at</span>
                                                    </div>

                                                    <div class="form-group col-2 col-md-2">
                                                        <div class="input-group date timePicker" id="startDtMonthTime" data-target-input="nearest">
                                                            <asp:TextBox ID="txtTmDtMonthDatewise" Width="270px" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startDtMonthTime"></asp:TextBox>
                                                            <div class="input-group-append" data-target="#startDtMonthTime" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                    

                                                     <div class="row">
                                         <div class="form-group col-3 col-md-3">
                                             <span>Start Date</span>
                                         </div>
     
                                         <div class="form-group col-2 col-md-2">
                                             <asp:CustomValidator ID="cvCommonDateTime" runat="server"
                                                     ControlToValidate="txtCommonDateTime"
                                                     ErrorMessage=""
                                                     Display="None"
                                                     ForeColor="Red"
                                                     ClientValidationFunction="validateDate"
                                                     ValidateEmptyText="true" />
                                                  <div class="input-group date datePicker" id="commonDateTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtCommonDateTime" CssClass="form-control form-control-sm datetimepicker-input datepicker" runat="server" data-target="#commonDateTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#commonDateTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-calendar-alt"></i></div>
                                                </div>
                                            </div>
                                         </div>
     
                                    </div>


                                                </asp:Panel>
                                            </asp:Panel>

                                            <asp:Panel ID="pnlTab3" runat="server">
                                                <div class="row" runat="server" id="dvTier">
                                                    <div class="form-group col-5 col-md-5">
                                                        <asp:RadioButton ID="rdRecBucketExp" GroupName="TierGroup" Checked="true" Text="<%$ Resources: SpanRecalculate %>" runat="server" AutoPostBack="false" />
                                                    </div>
                                                    <div class="form-group col-4 col-md-4">
                                                        <asp:RadioButton ID="rdResetTier" GroupName="TierGroup" Text="Reset Tier" runat="server" AutoPostBack="false" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-5 col-md-5">
                                                        <asp:RadioButton ID="rbdRange" GroupName="SeedBucket" Text="<%$ Resources: SpanSeedBucked %>" runat="server" AutoPostBack="false" onchange="EnableRange();" />
                                                    </div>

                                                    <div class="form-group col-6 col-md-6">
                                                        <asp:Button ID="btnRange" runat="server" Text="Configure Range" Enabled="false" CssClass="btn btn-sm btn-default" OnClick="btnRange_Click" />
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-5 col-md-5">
                                                        <asp:RadioButton ID="rbdSeedBucket" GroupName="SeedBucket" Text="<%$ Resources: SeedPlayer %>" runat="server" onchange="EnableFileUpload();" AutoPostBack="false" />
                                                    </div>

                                                    <div class="form-group col-4 col-md-4">
                                                        <asp:FileUpload runat="server" ID="btnUploadFile"></asp:FileUpload>
                                                    </div>

                                                    <div class="form-group col-3 col-md-3">
                                                        <asp:LinkButton ID="lbDownloadSampleXls" runat="server" OnClick="lbDownloadSampleXls_Click"><%=Localize("TxtTemplate") %></asp:LinkButton>
                                                    </div>

                                                </div>

                                                <div class="row">
                                                    <div class="form-group col-5 col-md-5">
                                                        <asp:RadioButton ID="rbdNone" GroupName="SeedBucket" Text="<%$ Resources: None %>" runat="server" AutoPostBack="false" />
                                                    </div>
                                                </div>

                                            </asp:Panel>

                                            <div class="row">
                                                <div class="form-group col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                                </div>
                                            </div>
                                        </div>
                                   

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnCancel" runat="server" Text="<%$Resources:btnCancel %>" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                            <asp:Button ID="btnSave" runat="server" Text="<%$Resources:btnSave %>" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:HiddenField ID="hidExpirationRuleID" Value="0" runat="server" />
                        <asp:HiddenField ID="hidID" runat="server" />
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnSave" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div id="seedBucket" class="modal fade">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header alert-info">
                    <h4 class="modal-title"><%=Localize("PopUPHeader") %></h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlVoidCompModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-4 col-sm-4">
                                    <div class="form-group">
                                        <span id="MinVal"><%=Localize("DivMinValueTxt") %></span>
                                        <asp:TextBox ID="txtMinVal" CssClass="form-control form-control-sm numeric" onblur="DisablelTier();" runat="server" autocomplete="off" />
                                    </div>
                                </div>

                                <div class="col-md-4 col-sm-4">
                                    <div class="form-group">
                                        <span id="MaxVal"><%=Localize("DivMaxValueTxt") %></span>
                                        <asp:TextBox ID="txtMaxVal" CssClass="form-control form-control-sm numeric" onblur="DisablelTier();" runat="server" autocomplete="off" />
                                    </div>
                                </div>
                                <div class="col-md-1 col-sm-1 mt-4">
                                    <span>(Or)</span>
                                </div>
                                <div class="col-md-3 col-sm-3">
                                    <div class="form-group">
                                        <span id="Tier">Tier</span>
                                        <asp:DropDownList ID="ddlTier" runat="server" CssClass="form-control form-control-sm searchable" onchange="DisableMinMax();">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-4 col-sm-4">
                                    <span id="criteria"><%=Localize("DivCriteriaValueTxt") %></span>
                                    <asp:DropDownList ID="ddlCriteria" runat="server" CssClass="form-control form-control-sm searchable" onchange="DisableMaxValue();">
                                        <asp:ListItem Text="<%$ Resources: DdlCriteriaValue1 %>" Value="Percentage" Selected="True" />
                                        <asp:ListItem Text="<%$ Resources: DdlCriteriaValue2 %>" Value="Fixed" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-4 col-sm-4">
                                    <asp:Label ID="lblAmnt" runat="server" Text="Seeded % Bucket Balance"></asp:Label>
                                    <asp:TextBox ID="txtPercAmt" CssClass="form-control form-control-sm numeric" runat="server" />
                                </div>
                                <div class="col-md-4 col-sm-4">
                                    <span id="ValCriteria"><%=Localize("SpanCarryOver") %></span>
                                    <asp:TextBox ID="txtCriteria" CssClass="form-control form-control-sm numeric" runat="server" />
                                </div>

                            </div>

                            <div class="row">
                                <div class="col-md-12 col-sm-12 mt-2 text-right">
                                    <div class="form-group">
                                        <asp:Button ID="BtnSeedCancel" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:btnCancel %>" runat="server" OnClick="BtnSeedCancel_Click" />
                                        <asp:Button ID="BtnSeedSave" OnClick="BtnSeedSave_Click" CssClass="btn btn-sm btn-info" Text="<%$Resources:btnSave %>" runat="server" />
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-md-12 col-sm-12 text-right">
                                    <div class="form-group scroll-y" style="height: 300px;">
                                        <asp:GridView ID="gvBucketLimits" runat="server" AutoGenerateColumns="false" ShowHeader="true" ShowHeaderWhenEmpty="true" Width="100%"
                                            CellPadding="3"
                                            GridLines="None" Visible="true"
                                            DataKeyNames="TempBucketSeedingRuleID" SelectedIndex="-1"
                                            OnSelectedIndexChanged="OnSelectedIndexChanged"
                                            CssClass="table table-head-fixed text-nowrap scroll-y"
                                            OnRowDataBound="gvBucketLimits_RowDataBound" OnRowCommand="gvBucketLimits_RowCommand">
                                            <Columns>
                                                <asp:BoundField DataField="MinMaxValue" HeaderText="Min/Max Bucket Value" ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />
                                                <asp:BoundField DataField="TierName" HeaderText="Tier" ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />
                                                <asp:BoundField DataField="CriteriaName" HeaderText="Criteria" ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />
                                                <asp:BoundField DataField="GrdCriteriaValue" HeaderText="%Bucket Balance/Fixed Amount" ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />
                                                <asp:BoundField DataField="GrdCarryOverValue" HeaderText="Carry Over Max Bucket Value" ItemStyle-CssClass="text-center text-wrap" HeaderStyle-CssClass="text-center text-wrap" />

                                                <asp:TemplateField Visible="true" ItemStyle-CssClass="text-center" HeaderStyle-CssClass="text-center">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btndel" runat="server" ToolTip="delete" CssClass="btn btn-tool bg-danger mt-0" CommandName="del" CommandArgument='<%# ((GridViewRow)Container).RowIndex %>'>
                                                                                  <i class="fas fa-trash"></i>
                                                        </asp:LinkButton>
                                                    </ItemTemplate>
                                                    <HeaderTemplate>
                                                        Action
                                                    </HeaderTemplate>
                                                </asp:TemplateField>
                                                <asp:BoundField DataField="TempBucketSeedingRuleID" ItemStyle-CssClass="hidecolumn" />
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="form-group col-md-12 col-sm-12 text-center">
                                    <asp:Label ID="lblError" runat="server" class="error"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <asp:HiddenField ID="hidTypeID" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>


    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="BucketSeedingID" Value="" runat="server" />
    <asp:HiddenField ID="IsBucketSeeded" Value="" runat="server" />

    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">

        $(document).ready(function () {
            $('#scheduleStartTime').timepicker({ 'timeFormat': 'g:ia' });
            $('#scheduleStartWeekTime').timepicker({ 'timeFormat': 'g:ia' });
            $('#scheduleStartMonthTime').timepicker({ 'timeFormat': 'g:ia' });
        });

        // initialize datepair      

        var basicExampleEl = document.getElementById('basicScheduletime');
        var datepair = new Datepair(basicExampleEl);

        $(document).on('click', '#startTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged1);
        })

        function startTimeChanged1(ev) {
            if (ev != undefined) {
                var output = $('#startTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtFixedFromTime.ClientID%>").value = output;
            }
        }

        // initialize datepair      

        $(document).on('click', '#scheduleStartWeekTime', function () {
            $(this).timepicker().on('changeTime', startTimeWeekly);
        })

        // initialize datepair

        $(document).on('click', '#scheduleStartTime', function () {
            $(this).timepicker().on('changeTime', startTimeChanged4);
        })

        function startTimeChanged4(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtScheduleStartTime.ClientID%>").value = output;
            }
        }


        $(document).on('click', '#startDate', function () {
            $(this).datepicker().on('changeDate', startDateChanged);
        })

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
            }
        }

        $(document).on('click', '#scheduleStartDate', function () {
            $(this).datepicker().on('changeDate', startDateChanged1);
        })

        function startDateChanged1(ev) {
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
                document.getElementById("<%=txtScheduleStartDate.ClientID%>").value = output;
            }
        }



        $(document).on('click', '#scheduleStartMonthTime', function () {
            $(this).timepicker().on('changeTime', startTimeChangedMonthTime);
        })

        function startTimeChangedMonthTime(ev) {
            if (ev != undefined) {
                var output = $('#scheduleStartMonthTime').timepicker('getFormatTime').toString();
                document.getElementById("<%=txtTmDtMonthDatewise.ClientID%>").value = output;
            }
        }

        //Bucket Seeding
        function ShowCompModalPopup() {
            $("#seedBucket").modal({ backdrop: 'static', keyboard: false });
            document.getElementById("<%=btnRange.ClientID%>").disabled = false;
            document.getElementById("<%=btnUploadFile.ClientID%>").disabled = true;
        }

        function EnableRange() {
            document.getElementById("<%=btnUploadFile.ClientID%>").disabled = true;
            if (document.getElementById("<%=btnRange.ClientID%>").disabled) {
                document.getElementById("<%=btnRange.ClientID%>").disabled = false;
            }
            else {
                document.getElementById("<%=btnRange.ClientID%>").disabled = true;
            }
        }

        function EnableFileUpload() {
            document.getElementById("<%=btnRange.ClientID%>").disabled = true;
            if (document.getElementById("<%=btnUploadFile.ClientID%>").disabled) {
                document.getElementById("<%=btnUploadFile.ClientID%>").disabled = false;
            }
            else {
                document.getElementById("<%=btnUploadFile.ClientID%>").disabled = true;
            }
        }

        function DisableMaxValue() {
            if (document.getElementById('<%= ddlCriteria.ClientID %>').value != "Fixed") {
                $('#lblAmnt').text("Seeded % Bucket Balance");
                document.getElementById("<%=txtCriteria.ClientID%>").value = "";
                document.getElementById("<%=txtCriteria.ClientID%>").disabled = false;
            }
            else {
                $('#lblAmnt').text("Seeded Fixed Amount");
                document.getElementById("<%=txtCriteria.ClientID%>").disabled = true;
                document.getElementById("<%=txtCriteria.ClientID%>").value = "";
            }
        }

        function DisablelTier() {
            document.getElementById("<%=ddlTier.ClientID%>").disabled = true;
        }
        function DisableMinMax() {
            var ddltirer = document.getElementById("<%=ddlTier.ClientID%>");
            if (ddltirer.selectedIndex > 0) {
                document.getElementById("<%=txtMinVal.ClientID%>").disabled = true;
                document.getElementById("<%=txtMaxVal.ClientID%>").disabled = true;
                document.getElementById("<%=txtMinVal.ClientID%>").value = "";
                document.getElementById("<%=txtMaxVal.ClientID%>").value = "";
            }
            else {
                document.getElementById("<%=txtMinVal.ClientID%>").disabled = false;
                document.getElementById("<%=txtMaxVal.ClientID%>").disabled = false;
                document.getElementById("<%=txtMinVal.ClientID%>").value = "";
                document.getElementById("<%=txtMaxVal.ClientID%>").value = "";
            }
        }


    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
