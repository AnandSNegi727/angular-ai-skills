<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageCampaignMasterOfferEdit.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCampaignMasterOfferEdit" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="UCConfig/AuthorizeExt.ascx" TagName="AuthorizeExt" TagPrefix="uc1" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/manage-campaign-master-offer-edit.css" rel="stylesheet" />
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



        <%-- Authorized pop up --%>
        <div id="divAuthentication" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Event Block - New</h4>
                    </div>
                    <asp:UpdatePanel runat="server" ID="updPnlAuthenticate">
                        <ContentTemplate>
                            <uc1:ucOverride ID="ucOverride1" runat="server" OnOnCancel="ucOverride1_OnCancel"
                                OnOnOK="ucOverride1_OnOK" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

    </div>

    <div class="row">
        <div class="col-12 col-md-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title" id="dvBCCampaignEdit1" runat="server">
                        <div id="dvBCOffer" runat="server" class="pull-left">
                        </div>
                    </h3>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hdnPanelName" runat="server" />
    <div class="row" style="height: auto;">
        <div class="col-12 col-md-12">
            <div class="card">
                <div class="card-header">
                    <h3 class="card-title"><%= Localize("CAMPAIGNOFFER") %></h3>
                </div>
                <div class="card-body">
                    <div style="overflow-y: auto; overflow-x: hidden; height: 450px; display: block;">
                        <ig:WebDataGrid ID="wdgMasterOfrList" runat="server" Width="100%" CssClass="wordbreak permisson-grid minHgt430"
                            Border="0" CellPadding="0" StyleSetName="Default" InitialDataBindDepth="-1" DataKeyFields="OfferID"
                            key="OfferID" EnableAjax="false" AutoGenerateBands="False" AutoGenerateColumns="False"
                            EnableDataViewState="True" OnDataFiltering="wdgMasterOfrList_DataFiltering">
                            <Columns>
                                <ig:BoundDataField DataFieldName="OfferID" Key="OfferID" CssClass="wdgEditFunctionHide" Width="0">
                                    <Header CssClass="wdgEditFunctionHide" />
                                </ig:BoundDataField>
                                <ig:BoundCheckBoxField DataFieldName="IsExpired" Key="IsExpired" Header-Text="<input type='checkbox' Style='margin-left:-9px;' onchange='headerCheckedChangedHandler(this);'/>" CssClass="wdgEditFunctionCheck">
                                    <Header CssClass="wdgEditFunctionCheck1 wd28" />
                                </ig:BoundCheckBoxField>
                                <ig:BoundDataField DataFieldName="OfferCode" Key="OfferCode" CssClass="wd82">
                                    <Header Text="<%$Resources:OFFERCODE_HEADER %>" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="OfferName" Key="OfferName" CssClass="wd82">
                                    <Header Text="<%$Resources:OFFERNAME_HEADER %>" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="OfferType" Key="OfferType" CssClass="wd82">
                                    <Header Text="<%$Resources:OFFERTYPE_HEADER %>" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="OfferSubType" Key="OfferSubType" CssClass="wd82">
                                    <Header Text="<%$Resources:OFFERSUBTYPE_HEADER %>" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" CssClass="wd95">
                                    <Header Text="<%$Resources:VALIDFROM_HEADER %>" CssClass="wd95"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" CssClass="wd82">
                                    <Header Text="<%$Resources:VALIDTO_HEADER %>" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="SegmentName" Key="SegmentName" CssClass="wd82">
                                    <Header Text="<%$Resources:SEGMENTNAME_HEADER %>" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                                 <ig:BoundDataField DataFieldName="SegmentID" Key="SegmentID" Hidden="true" CssClass="wd82">
                                    <Header Text="Segment ID" CssClass="wd82"></Header>
                                </ig:BoundDataField>
                            </Columns>
                            <Behaviors>

                                <ig:Filtering Alignment="Top" Enabled="true">
                                </ig:Filtering>
                                <ig:ColumnResizing Enabled="true">
                                </ig:ColumnResizing>
                                <ig:EditingCore>
                                    <EditingClientEvents CellValueChanged="wdgEditFunction_Editing_CellValueChanged" />
                                    <Behaviors>
                                        <ig:CellEditing>
                                            <ColumnSettings>
                                                <ig:EditingColumnSetting ColumnKey="OfferID" ReadOnly="false" />
                                                <ig:EditingColumnSetting ColumnKey="OfferCode" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="OfferName" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="OfferType" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="OfferSubType" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="StartDate" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="EndDate" ReadOnly="true" />
                                                <ig:EditingColumnSetting ColumnKey="SegmentName" ReadOnly="true" />
                                            </ColumnSettings>
                                        </ig:CellEditing>
                                    </Behaviors>
                                </ig:EditingCore>
                            </Behaviors>
                            <EmptyRowsTemplate>
                                <span>No Data Found</span>
                            </EmptyRowsTemplate>
                        </ig:WebDataGrid>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div class="row" style="height: auto;">
        <div class="col-12 col-md-12">
            <div class="card">
                <div class="card-header">
                    <h3 class="card-title">Offer Information</h3>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col col-md">
                            Offer Name
                            <asp:TextBox ID="txtOfferName" MaxLength="50" class="form-control form-control-sm" runat="server" />
                        </div>
                        <div class="col-4 col-md-4">
                            Status
                            <asp:DropDownList ID="ddlStatus" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="row form-group displayNone">
                        <div class="col col-md">
                            Offer Code
                            <asp:TextBox ID="txtOfferCode" MaxLength="50" ReadOnly="true" class="form-control form-control-sm disableTextBox" runat="server" />
                        </div>
                        <div class="col col-md">
                            <label>Offer Master ID</label>
                            <asp:TextBox ID="txtOfferMasterID" MaxLength="50" ReadOnly="true" class="form-control form-control-sm disableTextBox"
                                runat="server"></asp:TextBox>
                        </div>
                        <div class="col col-md">
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md">
                            Offer Type
                                <asp:DropDownList ID="ddlOfferType" class="form-control form-control-sm" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlOfferType_SelectedIndexChanged">
                                </asp:DropDownList>
                        </div>
                        <div class="col col-md">
                            Offer SubType
                                <asp:DropDownList ID="ddlOfferSubType" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlOfferSubType_SelectedIndexChanged">
                                </asp:DropDownList>
                        </div>
                        <div class="col col-md">
                            Property/Property Group
                                <asp:DropDownList ID="chklstproperties" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="btnPropertyChanged_Click">
                                </asp:DropDownList>
                        </div>
                    </div>

                    <div id="basicScheduletime">
                        <div class="row form-group startTime">
                            <div class="col col-md">
                                <span>Valid From Date</span>
                                <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                    <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col col-md">

                                <span>Valid From Time</span>
                                <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                    <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                    <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col col-md">
                                Value
                            <div class="input-group">
                                <div class="input-group-prepend">
                                    <span class="input-group-text">
                                        <i class="fas fa-dollar-sign"></i>
                                    </span>
                                </div>
                                <asp:TextBox ID="txtOfferAmount" MaxLength="10" class="form-control form-control-sm decimal" runat="server" />
                            </div>
                            </div>
                        </div>
                        <div class="row form-group endTime">

                            <div class="col col-md">
                                <span>Valid To Date</span>
                                <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                    <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col col-md">
                                <span>Valid To Time</span>
                                <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                    <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                    <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="far fa-clock"></i></div>
                                    </div>
                                </div>
                            </div>

                            <div class="col col-md">
                                <div class="displayNone">
                                    Visible Before Days
                                <div class="form-group">
                                    <div class='input_groupaddone'>
                                        <asp:TextBox ID="txtVisibleBeforeDays" runat="server" Enabled="true" ReadOnly="true" class="form-control form-control-sm disableTextBox"
                                            MaxLength="3"></asp:TextBox>
                                    </div>
                                </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            Valid Days
                            <div class="form-check">
                                <asp:CheckBoxList runat="server" ID="chkLstWeekDays" RepeatDirection="Horizontal" Width="50%">
                                    <asp:ListItem>Sunday</asp:ListItem>
                                    <asp:ListItem>Monday</asp:ListItem>
                                    <asp:ListItem>Tuesday</asp:ListItem>
                                    <asp:ListItem>Wednesday</asp:ListItem>
                                    <asp:ListItem>Thursday</asp:ListItem>
                                    <asp:ListItem>Friday</asp:ListItem>
                                    <asp:ListItem>Saturday</asp:ListItem>
                                </asp:CheckBoxList>
                            </div>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            <strong>Revenue Center Group Mapping</strong>
                        </div>
                        <div class="col col-md"></div>
                    </div>

                    <div class="row form-group">
                        <div class="col-4 col-md-4">
                            <strong>Not Included </strong>
                            <asp:TextBox ID="txtNotIncludedSearch" placeholder="Search" runat="server" MaxLength="20" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:ImageButton ID="btnNotIncludedSearch" Style="margin: 0px 0 0 -3px; vertical-align: top; height: 21px;"
                                runat="server" AlternateText="Apply Filter" Visible="false"
                                ImageUrl="~/Images/buttonView.png" OnClick="btnNotIncludedSearch_Click" />
                            <asp:ListBox ID="LstNonselectedsites" runat="server" SelectionMode="Multiple" Width="100%" DataTextField="GroupName" DataValueField="TerminalGroupID"
                                Height="100%" CssClass="form-control form-control-sm border-top-0"></asp:ListBox>
                        </div>
                        <div class="col-1 col-md-1 text-center pt-4">

                            <div class="row">
                                <div class="col">
                                    <asp:LinkButton runat="server" ID="btnAddInclude" class="btn h-auto w-auto" OnClick="btnAddInclude_Click">
                                         <i class="fas fa-2x fa-angle-right text-info"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col">
                                    <asp:LinkButton runat="server" ID="btnAddAlInclude" class="btn h-auto w-auto" OnClick="btnAddAlInclude_Click">
                                          <i class="fas fa-2x fa-angle-double-right text-info"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col">
                                    <asp:LinkButton runat="server" ID="btnRemoveAllInclude" class="btn h-auto w-auto" OnClick="btnRemoveAllInclude_Click">
                                        <i class="fas fa-2x fa-angle-double-left text-info"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col">
                                    <asp:LinkButton runat="server" ID="btnRemoveInclude" class="btn h-auto w-auto" OnClick="btnRemoveInclude_Click">
                                         <i class="fas fa-2x fa-angle-left text-info"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>
                        </div>

                        <div class="col-4 col-md-4">
                            <strong>Included </strong>
                            <asp:TextBox ID="txtIncludeRoleSearch" placeholder="Search" runat="server" MaxLength="20" CssClass="form-control form-control-sm"></asp:TextBox>
                            <asp:ImageButton ID="btnIncludedSearch" Style="margin: 0px 0 0 -3px; vertical-align: top; height: 21px" runat="server" AlternateText="Apply Filter"
                                ImageUrl="~/Images/buttonView.png" OnClick="btnIncludedSearch_Click" Visible="false" />

                            <asp:ListBox ID="lstselectedSites" runat="server" SelectionMode="Multiple" Width="100%" DataTextField="GroupName" DataValueField="TerminalGroupID"
                                Height="100%" AutoPostBack="false" CssClass="form-control form-control-sm border-top-0"></asp:ListBox>
                        </div>
                    </div>

                    <div class="row form-group pt-5 pl-2" id="chklst">
                        <div class="col col-md form-check">
                            <asp:CheckBox ID="chkPrintable" Text="Printable?" runat="server" />
                            <asp:CheckBox ID="chkReserve" Text="Reservable" runat="server" />
                            <asp:CheckBox ID="chkPartialRedemptions" Text="Partially Redeemable" runat="server" />
                            <asp:CheckBox ID="chkKiosk" Text="Kiosk" runat="server" />
                            <asp:CheckBox ID="chkPrivate" Text="Private" runat="server" />
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            Description
                                <asp:TextBox ID="txtOfferDescription" Height="80px" class="form-control form-control-sm" TextMode="MultiLine"
                                    runat="server" />
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            Alternate Description
                    <asp:TextBox ID="txtAlternateOfferDescription" Height="80px" MaxLength="255" TextMode="MultiLine" class="form-control form-control-sm" runat="server" />
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-1 col-md-1">
                            Disclaimer:
                        </div>
                        <div class="col-4 col-md-4">
                            <asp:DropDownList ID="ddlDisclaimer" class="form-control form-control-sm" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDisclaimer_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:TextBox ID="txtDisclaimer" Height="80px" MaxLength="255" ReadOnly="true" class="form-control form-control-sm disableTextBox"
                                TextMode="MultiLine" runat="server" />
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col col-md">
                            Distribution Channel
                            <div class="form-check">
                                <asp:CheckBoxList runat="server" ID="chkLstDistChannel" RepeatDirection="Horizontal" Width="50%" />
                            </div>
                        </div>
                    </div>

                    <asp:Panel ID="masterPanel" runat="server" Visible="false">
                        <asp:Panel ID="pnlHotel" runat="server" Visible="false">
                            <div class="row">
                                <div class="col col-md">
                                    <strong>Hotel</strong>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtHotelBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" runat="server" id="H_GeneralOffer">
                                    General Offer
                                        <asp:DropDownList ID="ddlHotelGenOffer" class="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="H_YieldRank" runat="server">
                                    Yield Rank
                                        <asp:TextBox ID="txtHtlRank" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="H_ResnetCode" runat="server">
                                    Resnet Code
                                        <asp:TextBox ID="txtResnetCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlFood" runat="server" Visible="false">
                            <div class="row">
                                <div class="col col-md">
                                    <strong>Food</strong>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtFoodBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="F_GeneralOffer" runat="server">
                                    General Offer
                                        <asp:DropDownList ID="ddlFoodGenOffer" CssClass="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlGaming" runat="server" Visible="false">
                            <div class="row">
                                <div class="col col-md">
                                    <strong>Gaming</strong>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtGameBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="G_GeneralOffer" runat="server">
                                    General Offer
                                        <asp:DropDownList ID="ddlGameGenOffer" class="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="F_GroupCode" runat="server">
                                    Group Code
                                        <asp:TextBox ID="txtGameGrpCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="F_Multiplier" runat="server">
                                    Multiplier
                                        <asp:TextBox ID="txtGameMultiplier" class="form-control numeric" runat="server" MaxLength="4"></asp:TextBox>
                                </div>
                            </div>

                        </asp:Panel>

                        <asp:Panel ID="pnlPromotion" runat="server" Visible="false">
                            <div class="row">
                                <div class="col col-md">
                                    <strong>Promotion</strong>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtPromotionBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="P_GeneralOffer" runat="server">
                                    General Offer
                                        <asp:DropDownList ID="ddlPromoGenOffer" class="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="P_MysteryPrize" runat="server">
                                    Mystery Prize
                                        <asp:TextBox ID="txtPromoMysterypPrize" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="P_SweepStakes" runat="server">
                                    Sweepstakes
                                        <asp:TextBox ID="txtPromoSweepStakes" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="P_Entries" runat="server">
                                    Entries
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
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtEventBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="E_EventCode" runat="server">
                                    Event Code
                                        <asp:TextBox ID="txtEventCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="E_MaxGuests" runat="server">
                                    Max Guests
                                        <asp:TextBox ID="txtEventGuest" class="form-control form-control-sm numeric" runat="server" MaxLength="4"></asp:TextBox>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlAmenities" runat="server" Visible="false">
                            <div class="row">
                                <div class="col col-md">
                                    <strong>Amenities</strong>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtAmenitiesBilldept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="A_GeneralOffer" runat="server">
                                    General Offer
                                    <asp:DropDownList ID="ddlAmentyGenOffer" class="form-control form-control-sm" runat="server">
                                    </asp:DropDownList>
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
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtMiscBilldept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="M_GeneralOffer" runat="server">
                                    General Offer
                                        <asp:DropDownList ID="ddlMiscGenOffer" class="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="M_MysteryPrize" runat="server">
                                    Mystery Prize
                                        <asp:TextBox ID="txtMiscMysterypPrize" class="form-control form-control-sm" runat="server"
                                            MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="M_SweepStakes" runat="server">
                                    Sweepstakes
                                        <asp:TextBox ID="txtMiscSweepStakes" class="form-control form-control-sm" runat="server"
                                            MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="M_Entries" runat="server">
                                    Entries
                                        <asp:TextBox ID="txtMiscEntry" runat="server" CssClass="form-control numeric"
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
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtSlotBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="S_GeneralOffer" runat="server">
                                    General Offer
                                        <asp:DropDownList ID="ddlSlotGenOffer" CssClass="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="S_RequireOfferRedemption" runat="server">
                                    Require Offer Redemption
                                        <asp:DropDownList ID="ddlSlotOfferRedemp" class="form-control form-control-sm" runat="server">
                                            <asp:ListItem Text="Yes" Value="1" />
                                            <asp:ListItem Text="No" Value="0" />
                                        </asp:DropDownList>
                                </div>
                                <div class="col-4 col-md-4" id="S_EarnPoints" runat="server">
                                    Earn Points
                                        <asp:TextBox ID="txtSlotEarnPoint" class="form-control form-control-sm disableTextBox" ReadOnly="true" Text="N" runat="server" MaxLength="8"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4"></div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="S_EbonusCode" runat="server">
                                    Ebonus Code
                                        <asp:TextBox ID="txtSlotEbonus" class="form-control form-control-sm disableTextBox" Enabled="false" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="S_DaysToExpire" runat="server">
                                    Days To Expire
                                        <asp:TextBox ID="txtSlotDayExpire" class="form-control form-control-sm numeric" runat="server" MaxLength="2"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="S_DaysToQualify" runat="server">
                                    Days To Qualify
                                        <asp:TextBox ID="txtSlotDayQualifier" runat="server" CssClass="form-control form-control-sm numeric"
                                            MaxLength="2"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="S_PlayAmount" runat="server">
                                    Play Amount
                                        <asp:TextBox ID="txtSlotPlayAmount" class="form-control form-control-sm decimal" runat="server" MaxLength="3"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="S_GetAmount" runat="server">
                                    Get Amount
                                      <div class="input-group">
                                          <div class="input-group-prepend">
                                              <span class="input-group-text">
                                                  <i class="fas fa-dollar-sign"></i>
                                              </span>
                                          </div>
                                          <asp:TextBox ID="txtGetAmount" class="form-control form-control-sm decimal  disableTextBox" ReadOnly="true" runat="server" MaxLength="9"></asp:TextBox>
                                      </div>
                                </div>
                                <div class="col-4 col-md-4" id="S_CreditType" runat="server">
                                    Credit Type
                                        <asp:TextBox ID="txtSlotCredit" runat="server" CssClass="form-control form-control-sm disableTextBox" ReadOnly="true" Text="N" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>

                            <div class="row form-group">
                                <div class="col-4 col-md-4" id="S_PINRequired" runat="server">
                                    PIN Required
                                        <asp:DropDownList ID="ddlSlotPin" class="form-control form-control-sm" Enabled="false" runat="server">
                                            <asp:ListItem Text="Y" Value="1" />
                                            <asp:ListItem Text="No" Value="0" />
                                        </asp:DropDownList>
                                </div>
                                <div class="col-4 col-md-4" id="S_Increment" runat="server">
                                    Increment
                                        <asp:TextBox ID="txtSlotIncrement" class="form-control form-control-sm decimal" runat="server" MaxLength="3"></asp:TextBox>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="pnlTournament" runat="server" Visible="false">
                            <div class="row">
                                <div class="col col-md">
                                    <strong>Tournament</strong>
                                </div>
                            </div>
                            <div class="row form-group">
                                <div class="col-4 col-md-4">
                                    Billing Department
                                        <asp:TextBox ID="txtTournamentBillDept" class="form-control form-control-sm" runat="server" MaxLength="200"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="T_EventCode" runat="server">
                                    Event Code
                                        <asp:TextBox ID="txtTourEventCode" class="form-control form-control-sm" runat="server" MaxLength="50"></asp:TextBox>
                                </div>
                                <div class="col-4 col-md-4" id="T_MaxGuests" runat="server">
                                    Max Guests
                                        <asp:TextBox ID="txtTourGuest" class="form-control form-control-sm numeric" runat="server" MaxLength="4" Width="160px"></asp:TextBox>
                                </div>
                            </div>
                        </asp:Panel>
                    </asp:Panel>
                    <div class="row form-group">
                        <div class="col col-md">
                            <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
                        </div>
                    </div>

                    <asp:Panel ID="pnlRowBCO" runat="server">
                        <div class="row">
                            <div class="col col-md">
                                <strong>BCO Content</strong>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-3 col-md-3">
                                BCO Package
                                <asp:DropDownList ID="ddlBcoPackage" runat="server" class="form-control form-control-sm">
                                </asp:DropDownList>
                            </div>
                            <div class="col-3 col-md-3">
                                BCO Program
                                <asp:DropDownList ID="ddlBcoProgram" runat="server" class="form-control form-control-sm">
                                </asp:DropDownList>
                            </div>
                            <div class="col-3 col-md-3">
                                Friendly Name:
                                <asp:TextBox ID="txtFriendlyName" class="form-control form-control-sm" runat="server"></asp:TextBox>
                            </div>
                            <div class="col-3 col-md-3">
                                 Friendly Date:
                                 <asp:TextBox ID="txtFriendlydate" class="form-control form-control-sm" runat="server" />
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col col-md">
                                Friendly Description:
                                <asp:TextBox ID="txtFriendlyDescription" Height="80px" class="form-control form-control-sm" TextMode="MultiLine" runat="server" />
                            </div>
                        </div>
                        
                        <div class="row form-group">
                            <div class="col-3 col-md-3">
                                Posting Date:
                                <div id="PostingDateDiv" runat="server">
                                    <div class="form-group">
                                        <div class="input-group date" data-provide="datepicker">
                                            <asp:TextBox ID="txtPostingDate" onkeypress="return false;" class="form-control form-control-sm" runat="server" />
                                            <div class="input-group-addon" style="position: absolute; right: 0; top: 0;">
                                                <span class="calendar-wrapper" id="PostingDate" runat="server" clientidmode="Static">
                                                    <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-3 col-md-3">
                                Final Date:
                                <div id="FinalDateDiv" runat="server">
                                    <div class="form-group">
                                        <div class="input-group date" data-provide="datepicker">
                                            <asp:TextBox ID="txtFinalDate" onkeypress="return false;" class="form-control form-control-sm" runat="server" />
                                            <div class="input-group-addon" style="position: absolute; right: 0; top: 0;">
                                                <span class="calendar-wrapper" id="FinalDate" runat="server" clientidmode="Static">
                                                    <img src="Images/calendar-icon-new.PNG" alt="" class="calendar-icon" /></span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                             <div class="col-6 col-md-6">
                                  BCO Disclaimer:
                                <asp:TextBox ID="txtBCOdisclaimer" Height="80px" class="form-control form-control-sm" TextMode="MultiLine" runat="server" />   
                             </div>
                        </div>

                        <div class="row form-group">
                            <div class="col-3 col-md-3">
                                   Booking Type:
                                <asp:DropDownList ID="ddlBookingtype" class="form-control form-control-sm" runat="server" OnSelectedIndexChanged="ddlBookingtype_SelectedIndexChanged" AutoPostBack="true">
                                </asp:DropDownList>
                            </div>
                            <div class="col-3 col-md-3">
                                Booking Phone #:
                                <asp:TextBox ID="txtBookingPhone" MaxLength="10" runat="server" ReadOnly="true" class="form-control form-control-sm disableTextBox numeric"></asp:TextBox>      
                            </div>
                            <div class="col-3 col-md-3">
                                 Booking Phone Ext:
                                 <asp:TextBox ID="txtBookingPhoneExt" MaxLength="10" ReadOnly="true" class="form-control form-control-sm disableTextBox numeric" runat="server"></asp:TextBox>                  
                            </div>
                        </div>

                        <div class="row form-group">
                            <div class="col col-md">
                                <div id="chkBCO" class="form-check">
                                    <asp:CheckBox ID="chkbarCode" Text="Bar Code" runat="server" />
                                    <asp:CheckBox ID="chkPrintfromBCO" Text="Print From BCO" runat="server" />
                                    <asp:CheckBox ID="chkDispalyAtBco" Text="Display at BCO" runat="server" onClick="DoTheCheck()" />
                                    <asp:CheckBox ID="chkOnlineOnly" Text="Online Only" runat="server" />
                                </div>
                            </div>
                        </div>
                    </asp:Panel>
                </div>

                <div class="card-footer text-right">
                    <asp:Button ID="btnCancel" CssClass="btn btn-sm btn-secondary" Text="Cancel" runat="server" OnClick="btnCancel_Click"></asp:Button>
                    <asp:Button ID="btnSave" CssClass="btn btn-sm btn-info" Text="Modify Offers" runat="server" OnClientClick="return confirm('Are you sure you want to modify the selected offers with the updated information?');" OnClick="btnSave_Click"></asp:Button>
                    <asp:Button ID="btnClear" CssClass="btn btn-sm btn-primary" Text="Clear Form" runat="server" OnClientClick="return confirm('Are you sure you want to clear the form?');" OnClick="btnClear_Click"></asp:Button>
                </div>
            </div>
        </div>
    </div>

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
s
    <asp:Button runat="server" ID="btnClose" CssClass="btn small" Style="margin-right: 20px; display:none;" Text="OK" OnClick="btnClose_Click" ClientIDMode="Static" />

    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">

        function AuthenticationPopup(title) {
            $("#divAuthentication .modal-title").html(title);
            $("#divAuthentication").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }

        $(document).ready(function () {
            $('#<%= txtOfferAmount.ClientID %>').blur(function () {
                var txtAmount = $('#<%= txtOfferAmount.ClientID %>').val();
                $('#<%= txtGetAmount.ClientID %>').val(txtAmount);
            });

            // for start time validation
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


            // for end time validation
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
        function SuccessMessage(msg) {
            //var maskHeight = $(document).height();
            //var maskWidth = $(window).width();
            //$('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //$('#mask').fadeIn(1000);
            //$('#mask').fadeTo("slow", 0.5);

            //document.getElementById('dvDilog').style.display = 'block';
            //document.getElementById('messagearea').innerHTML = msg;

            $("#dvSuccessCommonModalPopup .modal-title").html('Manage Master Offer');
            $("#dvSuccessCommonModalPopup .modal-body").html(msg);
            $("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });

            //$('#lblPopupMessage').html(msg);
            //$("#dvMessageCommonModalPopup").modal({ backdrop: 'static', keyboard: false });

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

        $(document).ready(function () {
            $("body").on("click", ".btnClose", function (e) {
                $('#btnClose').click();
            });

            isNumber();
        });

      

        // initialize datepair
        //var basicExampleEl = document.getElementById('basicScheduletime');
        //var datepair = new Datepair(basicExampleEl);
    </script>
    
    <script type="text/javascript">        var maxHeight = 0;

        $(".equlaHeight").each(function () {
            if ($(this).height() > maxHeight) { maxHeight = $(this).height(); }
        });

        $(".equlaHeight").height(maxHeight);</script>
    <script type="text/javascript">
        $(document).ready(function () {
            var startInputval = $('.startTime .time').val();
            var endInputval = $('.endTime .time').val();

            //document.getElementById("endTimedata").innerHTML = endInputval;
            //document.getElementById("startTimedata").innerHTML = startInputval;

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

                $('#basicScheduletime input').change(function () {
                    var startInputval = $('.startTime .time').val();
                    var endInputval = $('.endTime .time').val();

                    document.getElementById("endTimedata").innerHTML = endInputval;
                    document.getElementById("startTimedata").innerHTML = startInputval;

                    var DateIndexval = $("#endTimedata").text().indexOf("PM")
                    var DateIndexval1 = $("#startTimedata").text().indexOf("PM")

                    if (DateIndexval > -1) {
                        $("#endTimedata").parents(".endTime ").addClass("darkbg");
                    }

                    if (DateIndexval1 > -1) {

                        $("#startTimedata").parents(".startTime").addClass("darkbg");
                    }

                    if (DateIndexval <= -1) {
                        $("#endTimedata").parents(".startTime").removeClass("darkbg");
                    }

                    if (DateIndexval1 <= -1) {
                        $("#startTimedata").parents(".startTime").removeClass("darkbg");
                    }
                })
            });
        });






        $(document).on('click', '#txtStartDate', function () {
            $(this).datepicker().on('changeDate', dateChangedStart);


        })

        $(document).on('click', '#txtEndDate', function () {
            $(this).datepicker().on('changeDate', dateChangedend);

        })

        $(document).on('click', '#txtPostingDate', function () {
            $(this).datepicker().on('changeDate', dateChangedPosting);

        })

        $(document).on('click', '#txtFinalDate', function () {
            $(this).datepicker().on('changeDate', dateChangedFinal);

        })

        $(document).on('click', '#txtFriendlyDate', function () {
            $(this).datepicker().on('changeDate', dateChangedFriendly);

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
        $(document).ready(function () {
            $('#txtStartDate').datepicker();
            $('#txtEndDate').datepicker();
            $('#txtPostingDate').datepicker();
            $('#txtFinalDate').datepicker();
            $('#txtFriendlyDate').datepicker();
        });


        $('.igdd_DropDownListContainer').click(function (e) {
            onPropertyDropDownClick = true;
        });

        $('#<%=chklstproperties.ClientID%>').click(function (e) {
            onPropertyDropDownClick = true;
        });

        var IsDataChanged = false;
        function wdgEditFunction_Editing_CellValueChanged(sender, eventArgs) {
            IsDataChanged = true;
        }
        function headerCheckedChangedHandler(checkbox) {

            var grid = $find('<%=wdgMasterOfrList.ClientID%>');
        var checkBoxState = checkbox.checked;
        var columnKey = checkbox.parentElement.getAttribute("key");
        var rows = grid.get_rows();
        for (i = 0; i < rows.get_length(); i++) {
            var cell = rows.get_row(i).get_cellByColumnKey(columnKey);
            cell._setCheckState(checkBoxState);
            cell.set_value(checkBoxState);
        }
    }
    </script>
     <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
