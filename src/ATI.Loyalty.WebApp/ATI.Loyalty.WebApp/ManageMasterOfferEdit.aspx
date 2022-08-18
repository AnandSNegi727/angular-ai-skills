<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" MaintainScrollPositionOnPostback="true"
    CodeBehind="ManageMasterOfferEdit.aspx.cs" Inherits="ATI.Loyalty.WebApp.MasterOfferEdit" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>

<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="ucm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('.numeric').keydown(function (event) {
                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
                    if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
                        event.preventDefault();
                    }
                }
            });
        });
    </script>

    <style type="text/css">
        .darkbg i {
            color: #fff !important;
        }

        .darkbg i {
            color: #000000 !important;
        }

        .required:after {
            color: red;
            content: ' *';
        }

        input[type=text]::-ms-clear {
            display: none;
        }

        label {
            display: inline-block;
            margin-bottom: 0;
        }

        .form-check-inline label {
            margin-left: 1.25rem !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="clearfix">
        <asp:HiddenField ID="hdnOfferMasterID" runat="server" />
        <asp:HiddenField ID="hdnCampaignID" runat="server" />
        <asp:HiddenField ID="hdnSegmentID" runat="server" />
        <asp:HiddenField ID="hidOfferCode" runat="server" />
        <asp:HiddenField ID="hdnStatus" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnMode" runat="server" ClientIDMode="Static" />
        <asp:HiddenField ID="hdnError" runat="server" />
        <asp:HiddenField ID="hdnbarcode" runat="server" />
        <asp:HiddenField ID="hdnPanelName" runat="server" />

    </div>

    <div id="divHidePageBasedOnAccess" runat="server" class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title" id="dvBCOffer" runat="server"></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div>
                        <div class="row form-group">
                            <div class="col-8 col-md-8">
                                <%= Localize("OfferName") %>
                                 <label class="required"></label>
                                <asp:TextBox ID="txtOfferName" MaxLength="50" class="form-control form-control-sm" runat="server" />
                            </div>

                            <div class="col col-md">
                               <%= Localize("Status") %> 
                                    <asp:DropDownList ID="ddlStatus" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                    </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <%= Localize("OfferCode") %> 
                                    <asp:TextBox ID="txtOfferCode" MaxLength="50" ReadOnly="true" class="form-control form-control-sm disableTextBox" runat="server" />
                            </div>
                            <div class="col col-md">
                               <%= Localize("OfferMasterID") %>  
                                    <asp:TextBox ID="txtOfferMasterID" MaxLength="50" ReadOnly="true" class="form-control form-control-sm disableTextBox"
                                        runat="server"></asp:TextBox>
                            </div>
                            <div class="col col-md">
                               <%= Localize("PropertyGroup") %>
                                    <label class="required"></label>
                                <asp:DropDownList ID="chklstproperties" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="btnPropertyChanged_Click">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <label class="required">
                                  <%= Localize("OfferType") %>  </label>
                                <asp:DropDownList ID="ddlOfferType" class="form-control form-control-sm" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlOfferType_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="col col-md">
                                <label class="required">
                                   <%= Localize("OfferSubType") %>  </label>
                                <asp:DropDownList ID="ddlOfferSubType" class="form-control form-control" runat="server"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlOfferSubType_SelectedIndexChanged">
                                </asp:DropDownList>

                            </div>
                            <div class="col col-md">
                                <label class="required"><%= Localize("Value") %></label>
                                <div class="input-group mb-3">
                                    <div class="input-group-prepend">
                                        <span class="input-group-text input-group-text-sm">$</span>
                                    </div>
                                    <asp:TextBox ID="txtOfferAmount" MaxLength="10" class="form-control form-control-sm decimal" runat="server" onkeypress="return ValidateDecimal(this);" onkeyup="return ValidateDeciamlScale(this);"/>
                                </div>

                            </div>
                        </div>
                        <div id="basicScheduletime">
                            <div class="row form-group startTime">
                                <div class="col col-md">
                                    <label class="required"><%= Localize("ValidFromDate") %></label>
                                    <div class="input-group date datePicker" id="startDate1" data-target-input="nearest">
                                        <asp:TextBox ID="txtStartDate" onkeypress="return false;" class="form-control form-control-sm datetimepicker-input date start" runat="server" data-target="#startDate1" />
                                        <div class="input-group-append" data-target="#startDate1" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                    <span class="calendar-wrapper" id="startDate" runat="server" clientidmode="Static"></span>
                                </div>
                                <div class="col col-md">
                                    <label class="required"><%= Localize("ValidFromTime") %></label>
                                    <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                        <asp:TextBox ID="txtStarttime" MaxLength="8" CssClass="form-control form-control-sm datetimepicker-input time start" runat="server" data-target="#startTime"></asp:TextBox>
                                        <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                        </div>
                                    </div>
                                    <span id="startTimedata" clientidmode="Static" runat="server"></span>
                                </div>
                                <div class="col col-md">
                                    <label><%= Localize("VisibleBeforeDays") %></label>
                                    <asp:TextBox ID="txtVisibleBeforeDays" runat="server" Enabled="true" ReadOnly="true" class="form-control form-control-sm disableTextBox" MaxLength="3"></asp:TextBox>
                                </div>
                            </div>
                            <div class="row form-group endTime">
                                <div class="col-4 col-md-4">
                                    <label class="required"><%= Localize("ValidToDate") %></label>
                                    <div class="input-group date datePicker" id="endDate1" data-target-input="nearest">
                                        <asp:TextBox ID="txtEndDate" onkeypress="return false;" class="form-control form-control-sm datetimepicker-input date end" runat="server" data-target="#endDate1" />
                                        <div class="input-group-append" data-target="#endDate1" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                    <span class="calendar-wrapper" id="endDate" runat="server" clientidmode="Static"></span>

                                </div>
                                <div class="col-4 col-md-4">
                                    <label class="required"><%= Localize("ValidToTime") %></label>
                                    <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                        <asp:TextBox ID="txtEndTime" class="form-control form-control-sm datetimepicker-input time end" runat="server" MaxLength="8" data-target="#endTime" />
                                        <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                        </div>
                                    </div>
                                    <span id="endTimedata" clientidmode="Static" runat="server"></span>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col col-md">
                                <asp:Label runat="server" Text="Expiration Date" ID="lblExpirationDate"></asp:Label>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <div class="form-check">
                                    <asp:RadioButton runat="server" ID="rtbExpirationHours" Text="Days/Hours" OnCheckedChanged="rtbExpirationDate_CheckedChanged" AutoPostBack="True" />
                                </div>
                            </div>
                            <div class="col col-md">
                                <asp:DropDownList ID="ddlExpiry" runat="server" CssClass="form-control form-control-sm">
                                    <asp:ListItem Text="Day(s)" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Hour(s)"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col col-md">
                                <asp:TextBox runat="server" ID="txtDaysOrHours" CssClass="form-control form-control-sm numeric"></asp:TextBox>
                            </div>
                        </div>

                        <div id="basicExpirationScheduletime">
                            <div class="row form-group">
                                <div class="col col-md">
                                    <div class="form-check">
                                        <asp:RadioButton runat="server" ID="rtbExpirationDate" AutoPostBack="True" Text="<%$Resources:ExpirationDate %>" OnCheckedChanged="rtbExpirationHours_CheckedChanged" />
                                    </div>
                                </div>
                                <div class="col col-md expirationdate" id="dvExpirationdate" runat="server">
                                    <asp:Label ID="lblValidExpirationDate" runat="server" Text="<%$Resources:ValidExpirationDate %>"></asp:Label>
                                    <div class="input-group date datePicker" id="expirationDate" data-target-input="nearest">
                                        <asp:TextBox ID="txtExpirationDate" onkeypress="return false;" class=" form-control form-control-sm datetimepicker-input date start" runat="server" data-target="#expirationDate" />
                                        <div class="input-group-append" data-target="#expirationDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                    <span class="calendar-wrapper" id="Span1" runat="server" clientidmode="Static"></span>

                                </div>
                                <div class="col col-md expirationtime" id="dvExpirationtime" runat="server">
                                    <asp:Label ID="lblValidExpirationTime" runat="server" Text="<%$Resources:ValidExpirationTime %>"></asp:Label>
                                    <div class="input-group date timePicker" id="expirationTime" data-target-input="nearest">
                                        <asp:TextBox ID="txtExpirationTime" MaxLength="8" CssClass=" form-control form-control-sm datetimepicker-input time" runat="server" data-target="#expirationTime"></asp:TextBox>
                                        <div class="input-group-append" data-target="#expirationTime" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="far fa-clock"></i></div>
                                        </div>
                                    </div>
                                    <span class="time-wrapper" id="ExpirationTimeSpan" runat="server"></span>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col col-md">
                                <label>
                                    <%= Localize("ValidDays") %></label><br />
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkSunday" Text="<%$Resources:Sunday %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkMonday" Text="<%$Resources:Monday %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkTuesday" Text="<%$Resources:Tuesday %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkWednesday" Text="<%$Resources:Wednesday %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkThursday" Text="<%$Resources:Thursday %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkFriday" Text="<%$Resources:Friday %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="ChkSaturday" Text="<%$Resources:Saturday %>" runat="server" />
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col col-md">
                                <strong><%= Localize("RevenueCenterGroupMapping") %> </strong>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-5 col-md-5">
                                <%= Localize("NotIncluded") %>
                                   <asp:TextBox ID="txtNotIncludedSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search"></asp:TextBox>
                                <asp:ImageButton ID="btnNotIncludedSearch" Style="margin: 0px 0 0 -3px; vertical-align: top; height: 21px; display: none;"
                                    runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludedSearch_Click" />
                                <asp:ListBox ID="LstNonselectedsites" runat="server" SelectionMode="Multiple" CssClass="form-control form-control-sm border-top-0" DataTextField="GroupName" DataValueField="TerminalGroupID" Height="80%"></asp:ListBox>

                            </div>
                            <div class="col-2 col-md-2 text-center pt-3">
                                <div class="form-group">
                                    <asp:LinkButton runat="server" ID="btnAddInclude" class="btn h-auto w-auto" OnClick="btnAddInclude_Click">
                                                    <i class="fas fa-2x fa-angle-right text-info"></i>
                                    </asp:LinkButton>
                                </div>
                                <div class="form-group">

                                    <asp:LinkButton runat="server" ID="btnAddAlInclude" class="btn h-auto w-auto" OnClick="btnAddAlInclude_Click">
                                                        <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                    </asp:LinkButton>
                                </div>
                                <div class="form-group">

                                    <asp:LinkButton runat="server" ID="btnRemoveAllInclude" class="btn h-auto w-auto" OnClick="btnRemoveAllInclude_Click">
                                                    <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                    </asp:LinkButton>
                                </div>
                                <div class="form-group">

                                    <asp:LinkButton runat="server" ID="btnRemoveInclude" class="btn h-auto w-auto" OnClick="btnRemoveInclude_Click">
                                                    <i class="fas fa-2x fa-angle-left text-info"></i>
                                    </asp:LinkButton>
                                </div>


                            </div>
                            <div class="col-5 col-md-5">
                             <%= Localize("Included") %>
                                 <asp:TextBox ID="txtIncludeRoleSearch" runat="server" MaxLength="20" CssClass="form-control form-control-sm" placeholder="Search"></asp:TextBox>
                                <asp:ImageButton ID="btnIncludedSearch" Style="margin: 0px 0 0 -3px; vertical-align: top; height: 21px; display: none;"
                                    runat="server" AlternateText="Apply Filter" ImageUrl="~/Images/buttonView.png" OnClick="btnIncludedSearch_Click" />
                                <asp:ListBox ID="lstselectedSites" runat="server" SelectionMode="Multiple" DataTextField="GroupName" DataValueField="TerminalGroupID"
                                    CssClass="form-control form-control-sm border-top-0" Height="80%" AutoPostBack="false"></asp:ListBox>
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="chkPrintable" Text="<%$Resources:Printable %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="chkReserve" Text="<%$Resources:Reservable %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="chkPartialRedemptions" Text="<%$Resources:PartiallyRedeemable %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="chkKiosk" Text="<%$Resources:Kiosk %>" runat="server" />
                                </div>
                                <div class="form-check-inline">
                                    <asp:CheckBox ID="chkIsPrivate" Text="<%$Resources:Private %>" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <label><%= Localize("Description") %></label>
                                <asp:TextBox ID="txtOfferDescription" Height="80px" class="form-control form-control-sm" TextMode="MultiLine" runat="server" />
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                <label><%= Localize("AlternateDescription") %></label>
                                <asp:TextBox ID="txtAlternateOfferDescription" Height="80px" MaxLength="255" TextMode="MultiLine"
                                    class="form-control" runat="server" />
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-3 col-md-3">
                                <span class="required"><%= Localize("Disclaimer_Colon") %></span>
                                <asp:DropDownList ID="ddlDisclaimer" class="form-control form-control-sm" runat="server" Width="100%"
                                    AutoPostBack="true" OnSelectedIndexChanged="ddlDisclaimer_SelectedIndexChanged">
                                </asp:DropDownList>

                            </div>
                            <div class="col col-md mt-3 pt-1">
                                <asp:TextBox ID="txtDisclaimer" Height="80px" MaxLength="255" ReadOnly="true" class="form-control disableTextBox"
                                    TextMode="MultiLine" runat="server" />
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <label><%= Localize("DistributionChannel") %></label>
                                <asp:CheckBoxList runat="server" ID="chkLstDistChannel" RepeatDirection="Horizontal" Width="50%" />
                            </div>
                        </div>

                        <asp:Panel ID="masterPanel" runat="server" Visible="false">

                            <asp:Panel ID="pnlHotel" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong><%= Localize("Hotel") %></strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label><%= Localize("BillingDepartment") %></label>
                                        <asp:TextBox ID="txtHotelBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvH_GeneralOffer" runat="server">
                                        <label><%= Localize("GeneralOffer") %></label>
                                        <asp:DropDownList ID="ddlHotelGenOffer" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlHotelGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvH_Barcode" runat="server">
                                        <label><%= Localize("GeneralOfferBarcode") %></label>
                                        <asp:TextBox ID="txtHotelGenBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox numeric"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvH_YieldRank" runat="server">
                                        <label><%= Localize("YieldRank") %></label>
                                        <asp:TextBox ID="txtHtlRank" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvH_ResnetCode" runat="server">
                                        <label><%= Localize("ResnetCode") %></label>
                                        <asp:TextBox ID="txtResnetCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                    </div>
                                    <div class="col col-md"></div>
                                </div>

                            </asp:Panel>
                            <asp:Panel ID="pnlFood" runat="server" Visible="false">

                                <div class="row">
                                    <div class="col col-md">
                                        <strong><%= Localize("Food") %></strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label>
                                           <%= Localize("BillingDepartment") %></label>
                                        <asp:TextBox ID="txtFoodBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvF_GeneralOffer" runat="server">
                                        <label><%= Localize("GeneralOffer") %></label>
                                        <asp:DropDownList ID="ddlFoodGenOffer" CssClass="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlFoodGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvF_Barcode" runat="server">
                                        <label><%= Localize("GeneralOfferBarcode") %></label>
                                        <asp:TextBox ID="txtFoodGenBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox numeric"></asp:TextBox>
                                    </div>
                                </div>

                            </asp:Panel>

                            <asp:Panel ID="pnlPromo" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong><%= Localize("Promo") %></strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label><%= Localize("BillingDepartment") %></label>
                                        <asp:TextBox ID="txtPromoBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvPR_GeneralOffer" runat="server">
                                        <label><%= Localize("GeneralOffer") %></label>
                                        <asp:DropDownList ID="ddlPromoGeneralOffer" CssClass="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlPromoGeneralOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvPR_Barcode" runat="server">
                                        <label><%= Localize("GeneralOfferBarcode") %></label>
                                        <asp:TextBox ID="txtPromoGenBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox numeric"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlGaming" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong><%= Localize("Gaming") %></strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label><%= Localize("BillingDepartment") %></label>
                                        <asp:TextBox ID="txtGameBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvG_GeneralOffer" runat="server">
                                        <label><%= Localize("GeneralOffer") %></label>
                                        <asp:DropDownList ID="ddlGameGenOffer" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlGameGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvG_Barcode" runat="server">
                                        <label><%= Localize("GeneralOfferBarcode") %></label>
                                        <asp:TextBox ID="txtGameGenOffeBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox "></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvF_GroupCode" runat="server">
                                        <label><%= Localize("GroupCode") %></label>
                                        <asp:TextBox ID="txtGameGrpCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvF_Multiplier" runat="server">
                                        <label><%= Localize("Multiplier") %></label>
                                        <asp:TextBox ID="txtGameMultiplier" class="form-control form-control-sm numeric" runat="server" MaxLength="4"></asp:TextBox>
                                    </div>
                                    <div class="col col-md"></div>
                                </div>

                            </asp:Panel>
                            <asp:Panel ID="pnlPromotion" runat="server" Visible="false">

                                <div class="row">
                                    <div class="col col-md">
                                        <strong><%= Localize("Promotion") %></strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label><%= Localize("BillingDepartment") %></label>
                                        <asp:TextBox ID="txtPromotionBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvP_GeneralOffer" runat="server">
                                        <label><%= Localize("GeneralOffer") %></label>
                                        <asp:DropDownList ID="ddlPromoGenOffer" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlPromoGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvP_Barcode" runat="server">
                                        <label><%= Localize("GeneralOfferBarcode") %></label>
                                        <asp:TextBox ID="txtPromoGenOfferBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox "></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvP_MysteryPrize" runat="server">
                                        <label><%= Localize("MysteryPrize") %></label>
                                        <asp:TextBox ID="txtPromoMysterypPrize" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvP_SweepStakes" runat="server">
                                        <label><%= Localize("Sweepstakes") %></label>
                                        <asp:TextBox ID="txtPromoSweepStakes" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvP_Entries" runat="server">
                                        <label><%= Localize("Entries") %></label>
                                        <asp:TextBox ID="txtPromoEntry" runat="server" CssClass="form-control form-control-sm numeric" MaxLength="4"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlEvents" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong>Events</strong>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label>Billing Department</label>
                                        <asp:TextBox ID="txtEventBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvE_GeneralOffer" runat="server">
                                        <label>General Offer</label>
                                        <asp:DropDownList ID="ddlEvents" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlEvents__SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvE_General_Offer_Barcode" runat="server">
                                        <label>General Offer Barcode</label>
                                        <asp:TextBox ID="txtEvents" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox "></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvE_EventCode" runat="server">
                                        <label>Event Code</label>
                                        <asp:TextBox ID="txtEventCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvE_MaxGuests" runat="server">
                                        <label>Max Guests</label>
                                        <asp:TextBox ID="txtEventGuest" class="form-control form-control-sm numeric" runat="server" MaxLength="4" Width="160px"></asp:TextBox>
                                    </div>
                                    <div class="col col-md"></div>
                                </div>


                            </asp:Panel>
                            <asp:Panel ID="pnlAmenities" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong>Amenities</strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label>Billing Department</label>
                                        <asp:TextBox ID="txtAmenitiesBilldept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvA_GeneralOffer" runat="server">
                                        <label>General Offer</label>
                                        <asp:DropDownList ID="ddlAmentyGenOffer" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlAmentyGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvA_Barcode" runat="server">
                                        <label>General Offer Barcode</label>
                                        <asp:TextBox ID="txtAmentyGenOfferBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlMisc" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong>Misc</strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label>
                                            Billing Department</label>
                                        <asp:TextBox ID="txtMiscBilldept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvM_GeneralOffer" runat="server">
                                        <label>General Offer</label>
                                        <asp:DropDownList ID="ddlMiscGenOffer" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlMiscGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvM_Barcode" runat="server">
                                        <label>General Offer Barcode</label>
                                        <asp:TextBox ID="txtMiscGenOfferBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col col-md" id="dvM_MysteryPrize" runat="server">
                                        <label>Mystery Prize</label>
                                        <asp:TextBox ID="txtMiscMysterypPrize" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvM_SweepStakes" runat="server">
                                        <label>Sweepstakes</label>
                                        <asp:TextBox ID="txtMiscSweepStakes" class="form-control form-control-sm" runat="server"
                                            MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvM_Entries" runat="server">
                                        <label>Entries</label>
                                        <asp:TextBox ID="txtMiscEntry" runat="server" CssClass="form-control form-control-sm numeric"
                                            MaxLength="4"></asp:TextBox>
                                    </div>
                                </div>

                            </asp:Panel>

                            <asp:Panel ID="pnlSlotDoller" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong>Slot Dollar</strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label>Billing Department</label>
                                        <asp:TextBox ID="txtSlotBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvS_GeneralOffer" runat="server">
                                        <label>General Offer</label>
                                        <asp:DropDownList ID="ddlSlotGenOffer" CssClass="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlSlotGenOffer_SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvS_Barcode" runat="server">
                                        <label>General Offer Barcode</label>
                                        <asp:TextBox ID="txtSlotGenOfferBarcode" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvS_RequireOfferRedemption" runat="server">
                                        <label>Require Offer Redemption</label>
                                        <asp:DropDownList ID="ddlSlotOfferRedemp" class="form-control form-control-sm" runat="server">
                                            <asp:ListItem Text="Yes" Value="1" />
                                            <asp:ListItem Text="No" Value="0" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvS_EarnPoints" runat="server">
                                        <label>Earn Points</label>
                                        <asp:TextBox ID="txtSlotEarnPoint" class="form-control form-control-sm disableTextBox" ReadOnly="true" Text="N" runat="server" MaxLength="8"></asp:TextBox>
                                    </div>
                                    <div class="col col-md"></div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvS_EbonusCode" runat="server">
                                        <label>Ebonus Code</label>
                                        <asp:TextBox ID="txtSlotEbonus" class="form-control form-control-sm disableTextBox" Enabled="false" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvS_DaysToExpire" runat="server">
                                        <label>Days To Expire</label>
                                        <asp:TextBox ID="txtSlotDayExpire" class="form-control form-control-sm numeric" runat="server" MaxLength="2"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvS_DaysToQualify" runat="server">
                                        <label>Days To Qualify</label>
                                        <asp:TextBox ID="txtSlotDayQualifier" runat="server" CssClass="form-control form-control-sm numeric"
                                            MaxLength="2"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvS_PlayAmount" runat="server">
                                        <label>Play Amount</label>
                                        <asp:TextBox ID="txtSlotPlayAmount" class="form-control form-control-sm decimal" runat="server" MaxLength="3"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvS_GetAmount" runat="server">
                                        <label>Get Amount</label>
                                        <div class="fontAwesomeIconPosition">
                                            <span><i class="fa fa-usd" aria-hidden="true"></i></span>
                                            <asp:TextBox ID="txtGetAmount" class="form-control form-control-sm decimal disableTextBox" ReadOnly="true" runat="server" MaxLength="9"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col col-md" id="dvS_CreditType" runat="server">
                                        <label>Credit Type</label>
                                        <asp:TextBox ID="txtSlotCredit" runat="server" CssClass="form-control form-control-sm disableTextBox" ReadOnly="true" Text="N" MaxLength="50"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvS_PINRequired" runat="server">
                                        <label>PIN Required</label>
                                        <asp:DropDownList ID="ddlSlotPin" class="form-control form-control-sm" Enabled="false" runat="server">
                                            <asp:ListItem Text="Y" Value="1" />
                                            <asp:ListItem Text="No" Value="0" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvS_Increment" runat="server">
                                        <label>Increment</label>
                                        <asp:TextBox ID="txtSlotIncrement" class="form-control form-control-sm decimal" runat="server" MaxLength="3"></asp:TextBox>
                                    </div>
                                    <div class="col col-md"></div>
                                </div>

                            </asp:Panel>
                            <asp:Panel ID="pnlTournament" runat="server" Visible="false">
                                <div class="row">
                                    <div class="col col-md">
                                        <strong>Tournament</strong>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md">
                                        <label>Billing Department</label>
                                        <asp:TextBox ID="txtTournamentBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvT_GeneralOffer" runat="server">
                                        <label>General Offer</label>
                                        <asp:DropDownList ID="ddlTournament" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlTournament__SelectedIndexChanged" AutoPostBack="true">
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col col-md" id="dvT_General_Offer_Barcode" runat="server">
                                        <label>General Offer Barcode</label>
                                        <asp:TextBox ID="txtTournament" MaxLength="255" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox "></asp:TextBox>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col col-md" id="dvT_EventCode" runat="server">
                                        <label>Event Code</label>
                                        <asp:TextBox ID="txtTourEventCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                    </div>
                                    <div class="col col-md" id="dvT_MaxGuests" runat="server">
                                        <label>Max Guests</label>
                                        <asp:TextBox ID="txtTourGuest" class="form-control form-control-sm numeric" runat="server" MaxLength="4"></asp:TextBox>
                                    </div>
                                    <div class="col col-md"></div>
                                </div>

                            </asp:Panel>

                        </asp:Panel>

                        <table style="width: 90%; margin: 10px 60px 60px 60px;">




                            <tr>
                                <td colspan="3"></td>
                            </tr>
                            <tr>
                            </tr>
                            <tr id="trRowBCO" runat="server" visible="false">
                                <td colspan="3">
                                    <table class="table100">
                                        <tr>
                                            <td colspan="2" class="td50">
                                                <label>
                                                    BCO Content</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="1" class="td50">
                                                <label>
                                                    BCO Package</label>
                                                <asp:DropDownList ID="ddlBcoPackage" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </td>
                                            <td colspan="1" class="td50">
                                                <label>
                                                    BCO Program</label>
                                                <asp:DropDownList ID="ddlBcoProgram" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="1" class="td50">
                                                <label>
                                                    Friendly Name:</label>
                                                <asp:TextBox ID="txtFriendlyName" class="form-control" runat="server"></asp:TextBox>
                                            </td>
                                            <td colspan="1" class="td50">
                                                <div style="margin-left: 4px;">
                                                    <label>
                                                        Friendly Date:</label>
                                                    <asp:TextBox ID="txtFriendlydate" class="form-control" runat="server" />
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <label>
                                                    Friendly Description:</label>
                                                <asp:TextBox ID="txtFriendlyDescription" Height="80px" class="form-control" TextMode="MultiLine" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <div style="float: left;">
                                                    <label>
                                                        Posting Date:</label>

                                                    <div id="PostingDateDiv" class='col-md-6' style="margin-left: -13px;" runat="server">
                                                        <div class="form-group">
                                                            <div class='input_groupaddone '>
                                                                <asp:TextBox ID="txtPostingDate" onkeypress="return false;" CssClass="form-control date start" runat="server"></asp:TextBox>
                                                                <span class="calendar-wrapper" id="PostingDate" runat="server" clientidmode="Static">
                                                                    <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div style="float: left; margin-left: 40px;">
                                                    <label>
                                                        Final Date:</label>
                                                    <div id="FinalDateDiv" class='col-md-6' style="margin-left: -13px;" runat="server">
                                                        <div class="form-group">
                                                            <div class='input_groupaddone '>
                                                                <asp:TextBox ID="txtFinalDate" onkeypress="return false;" class="form-control date start" runat="server" />
                                                                <span class="calendar-wrapper" id="FinalDate" runat="server" clientidmode="Static">
                                                                    <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <label>
                                                    BCO Disclaimer:</label>
                                                <asp:TextBox ID="txtBCOdisclaimer" Height="80px" class="form-control" TextMode="MultiLine" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <table style="margin-left: -7px;">
                                                    <tr>
                                                        <td style="width: 220px;">
                                                            <label>
                                                                Booking Type:</label>
                                                            <asp:DropDownList ID="ddlBookingtype" class="form-control" runat="server" Width="173px" OnSelectedIndexChanged="ddlBookingtype_SelectedIndexChanged" AutoPostBack="true">
                                                            </asp:DropDownList>
                                                        </td>
                                                        <td style="width: 220px;">
                                                            <label>
                                                                Booking Phone #:</label>
                                                            <asp:TextBox ID="txtBookingPhone" MaxLength="10" runat="server" ReadOnly="true" class="form-control disableTextBox numeric"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <label>
                                                                Booking Phone Ext:</label>
                                                            <asp:TextBox ID="txtBookingPhoneExt" MaxLength="10" ReadOnly="true" class="form-control disableTextBox numeric" Width="120px" runat="server"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="2">
                                                <div style="float: left;">
                                                    <asp:CheckBox ID="chkbarCode" Text="Bar Code" runat="server" Checked="true" />
                                                </div>
                                                <div style="float: left; padding-left: 10px">
                                                    &nbsp; &nbsp;
                                    <asp:CheckBox ID="chkPrintfromBCO" Text="Print From BCO" runat="server" Checked="true" />
                                                </div>
                                                <div style="float: left; padding-left: 10px">
                                                    &nbsp; &nbsp;
                                    <asp:CheckBox ID="chkDispalyAtBco" Text="Display at BCO" runat="server" onClick="DoTheCheck()" Checked="true" />
                                                </div>
                                                <div style="float: left; padding-left: 10px">
                                                    &nbsp; &nbsp;
                                    <asp:CheckBox ID="chkOnlineOnly" Text="Online Only" runat="server" />
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3"></td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <div id="dvDilog" style="position: fixed; border-style: solid; display: none; height: 200px; width: 400px; top: 17%; left: 40%; border: 0" class="window">

                            <div class="popup-header bg-color" id="dvpopupheader">
                                Manage Master Offer
                            </div>
                            <div id="loginmodal" style="margin-top: 13%">

                                <div id="messagearea" style="text-align: center;">
                                </div>
                                <div id="buttonarea" style="margin-top: 15%">

                                    <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                                        <tr>

                                            <td width="52%">
                                                
                                            </td>

                                        </tr>
                                    </table>

                                </div>
                            </div>
                        </div>
                        <div id="mask">
                        </div>
                    </div>
                </div>
                <div class="card-footer text-right">
                    <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancel_Click"></asp:Button>
                    <asp:Button ID="btnSave" CssClass="btn btn-sm btn-info" Text="Save" runat="server" OnClick="btnSave_Click"></asp:Button>
                </div>
            </div>
        </div>
    </div>

     <ucm1:ucMessage ID="ucMessage" runat="server" />
    <asp:Button runat="server" ID="btnClose" CssClass="btn small" Style="margin-right: 20px; display:none;" Text="OK" OnClick="btnClose_Click" ClientIDMode="Static" />

    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%= txtOfferAmount.ClientID %>').blur(function () {
                var txtAmount = $('#<%= txtOfferAmount.ClientID %>').val();
                $('#<%= txtGetAmount.ClientID %>').val(txtAmount);
            });
            <%--$("#<%= txtExpirationDate.ClientID %>").unbind("blur").bind("blur", function () {
                $(this).datepicker().on('changeDate', dateChangedExpiration);
            });--%>

            $('#<%= txtStarttime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtStarttime.ClientID %>').val();
                if (validateTime(txtTime) || txtTime.length == 0) {
                    return true;
                }
                else {
                    $('#<%= txtStarttime.ClientID %>').val('');
                    PumaMessage('Valid From Time is invalid', 'Offer Start Time', 150, 350);
                    return false;
                }
            });

            $('#<%= txtEndTime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtEndTime.ClientID %>').val();
                if (validateTime(txtTime) || txtTime.length == 0) {
                    return true;
                }
                else {
                    $('#<%= txtEndTime.ClientID %>').val('');
                    PumaMessage('Valid To Time is invalid', 'Offer End Time', 150, 350);
                    return false;
                }
            });

            // for end time validation
            $('#<%= txtExpirationTime.ClientID %>').blur(function () {
                var txtTime = $('#<%= txtExpirationTime.ClientID %>').val();
                if (validateTime(txtTime) || txtTime.length == 0) {
                    return true;
                }
                else {
                    $('#<%= txtExpirationTime.ClientID %>').val('');
                    PumaMessage('Expiration Time is invalid', 'Offer End Time', 150, 350);
                    return false;
                }
            });
        });

        function validateTime(sTime) {
            var filter = /^([0]?[1-9]|1[0-2]):([0-5]\d)\s?(AM|PM)$/i;
            if (filter.test(sTime)) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $('.inner_content_divScroll').slimScroll({
                height: '150px'
            });
        });
        function DoTheCheck() {
            var chkprint = document.getElementById("<%= chkPrintfromBCO.ClientID %>");
            var chkdisplay = document.getElementById("<%= chkDispalyAtBco.ClientID%>");
            var chkonline = document.getElementById("<%= chkOnlineOnly.ClientID%>");
            if (chkdisplay.checked == false) {
                chkprint.checked = false;
                chkonline.checked = false;
            }
        }
    </script>


    <script type="text/javascript">
        //$('#FilterStartDate').timepicker();
        function SuccessMessage(msg) {
            $("#dvSuccessCommonModalPopup .modal-title").html('Manage Master Offer');
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
        }
        function redirectAfterDelay() {
            setTimeout(function () {
                window.location = 'home.aspx'
            },5000)
        }

        function Close() {
            //$("#dvDilog").addClass("displayNone");
            $('#dvSuccessCommonModalPopup').modal('hide');

        }

        function GetSelectedTextValue(ddl) {
            var selectedText = ddl.options[ddl.selectedIndex].innerHTML;
            var selectedValue = ddl.value;
            if (selectedValue == 0) {
                confirm("Are you sure, You want to Inactive the Offer? It will dissociate players.");
            }
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function isNumber() {
            $('.decimal').keydown(function (event) {
                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13 || event.keyCode == 190 || event.keyCode == 110
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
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

            $('.numeric').keydown(function (event) {
                if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
                    || event.keyCode == 27 || event.keyCode == 13
                    || (event.keyCode == 65 && event.ctrlKey === true)
                    || (event.keyCode >= 35 && event.keyCode <= 39)) {
                    return;
                }
                else {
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

        $(document).ready(function () {
            $("body").on("click", ".btnClose", function (e) {
                $('#btnClose').click();
            });

            isNumber();
        });

        //$('#basicScheduletime .time').timepicker({
        //    'showDuration': true,
        //    'timeFormat': 'g:ia'
        //});

        //$('#basicScheduletime .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});
        //var basicExampleEl = document.getElementById('basicScheduletime');
        //var datepair = new Datepair(basicExampleEl);
    </script>
    <script type="text/javascript">
        //$('#basicExpirationScheduletime .time').timepicker({
        //    'showDuration': true,
        //    'timeFormat': 'g:ia'
        //});
        //$('#basicExpirationScheduletime .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});
        //$('#basicExpirationScheduleHours .hour').timepicker({
        //    'showDuration': true,
        //    'timeFormat': 'g:ia'
        //});
        //$('#dateSection .time').timepicker({
        //    'showDuration': true,
        //    'timeFormat': 'g:ia'
        //});

        //$('#dateSection .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        //$('#FriendlyDateDiv .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        //$('#PostingDateDiv .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        //$('#FinalDateDiv .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        //$('#basicExpirationDate .date').datepicker({
        //    'format': 'm/d/yyyy',
        //    'autoclose': true
        //});

        // initialize datepair
        //var basicExampleEl = document.getElementById('dateSection');
        //var datepair = new Datepair(basicExampleEl);
    </script>
    <script type="text/javascript">        var maxHeight = 0;

        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });

        $(".equlaHeight").height(maxHeight);</script>
    <script type="text/javascript">
        $(document).ready(function () {
           // var startInputval = $('.startTime .time').val();
           // var endInputval = $('.endTime .time').val();

           // document.getElementById("endTimedata").innerHTML = endInputval;
           // document.getElementById("startTimedata").innerHTML = startInputval;

            var DateIndexval = $("#endTimedata").text().indexOf("PM");
            var DateIndexval1 = $("#startTimedata").text().indexOf("PM");

            if (DateIndexval > -1) {
                $("#endTimedata").parents(".endTime").addClass("darkbg");
            }

            if (DateIndexval1 > -1) {
                $("#startTimedata").parents(".startTime").addClass("darkbg");
            }

            if (DateIndexval <= -1) {
                $("#endTimedata").parents(".endTime").removeClass("darkbg");
            }

            if (DateIndexval1 <= -1) {
                $("#startTimedata").parents(".startTime").removeClass("darkbg");
            }

            $(document).delegate('li', 'click', function (e) {

                var DateIndexval = $("#endTimedata").text().indexOf("PM");
                var DateIndexval1 = $("#startTimedata").text().indexOf("PM");

                if (DateIndexval > -1) {
                    $("#endTimedata").parents(".endTime").addClass("darkbg");
                }

                if (DateIndexval1 > -1) {
                    $("#startTimedata").parents(".startTime").addClass("darkbg");
                }

                if (DateIndexval <= -1) {
                    $("#endTimedata").parents(".endTime").removeClass("darkbg");
                }

                if (DateIndexval1 <= -1) {
                    $("#startTimedata").parents(".startTime").removeClass("darkbg");
                }

                $('#basicScheduletime input').change(function () {
                    var startInputval = $('.startTime .time').val();
                    var endInputval = $('.endTime .time').val();

                    document.getElementById("endTimedata").innerHTML = endInputval;
                    document.getElementById("startTimedata").innerHTML = startInputval;

                    var DateIndexval = $("#endTimedata").text().indexOf("PM");
                    var DateIndexval1 = $("#startTimedata").text().indexOf("PM");

                    if (DateIndexval > -1) {
                        $("#endTimedata").parents(".endTime").addClass("darkbg");
                    }

                    if (DateIndexval1 > -1) {
                        $("#startTimedata").parents(".startTime").addClass("darkbg");
                    }

                    if (DateIndexval <= -1) {
                        $("#endTimedata").parents(".endTime").removeClass("darkbg");
                    }

                    if (DateIndexval1 <= -1) {
                        $("#startTimedata").parents(".startTime").removeClass("darkbg");
                    }
                })
            });
        });

        $(document).on('click', '#txtstartDate', function () {
           // $(this).datepicker().on('changeDate', dateChangedStart);


        })

        $(document).on('click', '#txtendDate', function () {
           // $(this).datepicker().on('changeDate', dateChangedend);

        })

        $(document).on('click', '#txtPostingDate', function () {
           // $(this).datepicker().on('changeDate', dateChangedPosting);

        })

        $(document).on('click', '#txtFinalDate', function () {
           // $(this).datepicker().on('changeDate', dateChangedFinal);

        })

        $(document).on('click', '#txtFriendlyDate', function () {
            //$(this).datepicker().on('changeDate', dateChangedFriendly);

        })

        function dateChangedStart(ev) {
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
                document.getElementById("<%=txtStartDate.ClientID%>").value = output;
                CompareDatesStart();
            }
        }

        function dateChangedend(ev) {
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
                document.getElementById("<%=txtEndDate.ClientID%>").value = output;
                CompareDates();
            }
        }

        function dateChangedFriendly(ev) {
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
                document.getElementById("<%=txtFriendlydate.ClientID%>").value = output;
                CompareDates();
            }
        }

        function dateChangedPosting(ev) {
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
                document.getElementById("<%=txtPostingDate.ClientID%>").value = output;
                CompareDates();
            }
        }

        function dateChangedFinal(ev) {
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
                document.getElementById("<%=txtFinalDate.ClientID%>").value = output;
                CompareDates();
            }
        }
        function dateChangedExpiration(ev) {
            var expirationdate = document.getElementById("<%=txtExpirationDate.ClientID%>").value
            $(this).datepicker('hide');
            if (ev.date != undefined && expirationdate != "") {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                var output = month + '/' + day + '/' + year;
                document.getElementById("<%=txtExpirationDate.ClientID%>").value = output;
                CompareExpirationDates();
            }
        }
        function CompareDates() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                SuccessMessage('End date cannot be less than Start Date');
                document.getElementById("<%=txtEndDate.ClientID%>").value = "";
            }
        }

        function CompareDatesStart() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtEndDate.ClientID%>").value = dateStart;
            }
        }

        function CompareExpirationDates() {
            var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;
            var expirationDate = document.getElementById("<%=txtExpirationDate.ClientID%>").value;

            if (dateStart == '' || dateStart.length == 0 || endDate == '' || endDate.length == 0) {
                SuccessMessage('Set Offer Expiration StartDate and Offer EndDate First');
                document.getElementById("<%=txtExpirationDate.ClientID%>").value = "";
                return;
            }
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var dateExpiration = expirationDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]);
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            var expire = new Date(dateExpiration[2], dateExpiration[0], dateExpiration[1]);
            if (expire < value) {
                SuccessMessage('Expiration date cannot be less than Start Date');
                document.getElementById("<%=txtExpirationDate.ClientID%>").value = "";
            }
        }

        $(document).ready(function () {
            //$('#txtstartDate').datepicker();
            //$('#txtendDate').datepicker();
            <%--$("#<%= txtPostingDate.ClientID %>").datepicker();
            $("#<%= txtFinalDate.ClientID %>").datepicker();
            $("#<%= txtExpirationDate.ClientID %>").datepicker();
            $('#txtFriendlyDate').datepicker();--%>
        });

        $('.igdd_DropDownListContainer').click(function (e) {
            onPropertyDropDownClick = true;
        });

        $('#<%=chklstproperties.ClientID%>').click(function (e) {
            onPropertyDropDownClick = true;
        });
    </script>
</asp:Content>
