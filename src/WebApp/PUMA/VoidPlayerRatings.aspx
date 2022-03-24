<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VoidPlayerRatings.aspx.cs" MasterPageFile="~/HA.HALo.WebApp.Master" Inherits="HA.HALo.WebApp.VoidPlayerRatings" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Src="ucOverride.ascx" TagName="ucOverride" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/lounge.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="CSS/Layout.css" type="text/css" />   
    <link href="CSS/font-awesome.min.css" rel="stylesheet" type="text/css" />
    <link href="CSS/bootstrap-datepicker.css" rel="stylesheet" type="text/css" />
    <link href="CSS/app.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="JS/jquery.timepicker.js" type="text/javascript"></script>
    <script src="JS/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="JS/datepairModified1.js" type="text/javascript"></script>
    
    <style type="text/css">

        .right
        {
            margin-right:12px;
        }
        #CustomNoRowsTemplateLabel
        {
            color:red;
            display:block;
            width:100px;
            height:100px;
            border:solid black 1px;
            background-color:blue;
        }
        .ig_Control .igdw_Control {
            top: 22% !important;
        }
          tbody.igg_Item > tr > td.RAlign { text-align:center; }

        .form-control {
            border: 1px solid #d5d5d5;
        }

        .PopupConfirmation > div > table > tbody tr > .igdw_BodyContentArea > .igdw_BodyContent {
            height: 145px !important;
        }

        .igdw_HeaderCornerLeft {
            background-color: #001F5F !important;
        }

        .igdw_HeaderContent {
            background-color: #001F5F !important;
        }

        .igdw_HeaderCornerRight {
            background-color: #001F5F !important;
        }


        .popup-content-page {
            height: 975px !important;
        }

        .dbEventsEntireBox {
            background: #D6D5D4;
        }

        .dbEventsHeader {
            background-color: #424342;
            color: White;
            height: 20px;
            padding-top: 5px;
            padding-left: 10px;
            font-weight: bold;
        }

        .displayInBlock {
            display: inline-block;
        }

        .btn.small.btnTM {
            width: 65px;
            height: 21px !important;
            margin: 14px 0 0 0;
            line-height: 21px;
            padding: 0;
        }

            .btn.small.btnTM.mt5 {
                margin-top: 5px;
            }

        .btnsm {
            margin: 8px 0 0 8px;
            height: 27px !important;
            padding: 0;
        }

        .ui-datepicker-prev span {
            background: url(images/ui_icon_left.png) no-repeat center center !important;
        }

        .ui-datepicker-next span {
            background: url(images/ui_icon_right.png) no-repeat center center !important;
        }


        /*Progressbar container wrapper*/
        #dvProgressContainer {
            border-left: solid 1px #CFCFCF;
            border-right: solid 1px #CFCFCF;
            width: 300px;
            height: 21px;
            background-image: url(Images/Progressbar_Wrapper.png);
            margin: 0px auto;
        }

        /*Progressbar container*/
        #dvProgress {
            background-image: url(Images/Progressbar_Content.gif);
            height: 100%;
            width: 0px;
            text-align: center;
            vertical-align: middle;
        }

        #dvProgressPrcent {
            color: #fff;
            font-weight: bold;
            padding-top: 3px;
        }

        .btn:disabled:hover {
            background-color: silver !important;
        }

        .form-input {
            width: 166px;
            height: 16px;
        }

        .W209 {
            width: 209px;
        }

        .W153 {
            width: 153px;
        }

        .pd15 {
            padding: 15px;
        }

        .right-content1 {
            height: calc(100% - 1px) !important;
        }

        .SubHeader span {
            padding-top: 0;
        }

        .btnmodify1
        {
             width: 93px;
            height: 31px;
            margin: 14px 0 0 0;
            line-height: 21px;
            padding: 0px;
        }
         .btn.btnmodify1 /*CMDBTN*/ {
            vertical-align: middle;
            padding-bottom: 4px;
            margin-bottom: 10px;          
            border-style: none;
            text-align: center;
            padding-top: 5px;
           background-color: #001F5F !important;
        }

          .btnmodify2
        {
             width: 93px;
            height: 31px;
            margin: 14px 0 0 0;
            line-height: 21px;
            padding: 0px;
        }
         .btn.btnmodify2 /*CMDBTN*/ {
            vertical-align: middle;
            padding-bottom: 4px;
            margin-bottom: 10px;          
            border-style: none;
            text-align: center;
            padding-top: 5px; 
            margin-left:20px;
        }
        .btn
        {
            cursor:pointer;
        }
         

        .btnmodify {
            width: 93px;
            height: 31px;
            margin: 14px 0 0 0;
            line-height: 21px;
            padding: 0px;
        }

        .btn.btnmodify /*CMDBTN*/ {
            vertical-align: middle;
            padding-bottom: 4px;
            margin-bottom: 10px;
            margin-left: 5px;
            border-style: none;
            text-align: center;
            padding-top: 5px;
           background-color: #001F5F !important;
           cursor:pointer;
        }

        .VoidPlayerRatingPopup {
            top: 12% !important;
        }


        /* The Modal (background) */
        .void-modal {
            display: none; /* Hidden by default */
            position: fixed; /* Stay in place */
            z-index: 1; /* Sit on top */
            left: 0;
            top: 0;
            width: 100%; /* Full width */
            overflow: auto; /* Enable scroll if needed */
            background-color: rgb(0,0,0); /* Fallback color */
            background-color: rgba(0,0,0,0.4); /* Black w/ opacity */
        }

        /* Modal Content/Box */
        .void-modal-content {
            background-color: #f4f4f4;
            margin: 15% auto; /* 15% from the top and centered */
            margin-top: 7%;
            padding: 0px;
            border: 1px solid #888;
            width: 541px; /* Could be more or less, depending on screen size */
            height: 600px;
            overflow-y: scroll;
        }

        .tabledetail {
            float: left;
            width: 386px;
            padding-left: 25px;
            padding-top: 12px;
        }

        /* The Close Button */
        .close {
            color: white;
            float: left;
            font-size: 31px;
            font-weight: bold;
        }
        .closetext{
            color: white;
            float: left;
        }

            .close:hover,
            .close:focus {
                /*color: black;*/
                /*text-decoration: none;*/
                cursor: pointer;
            }

        .Ratingheader {
            width: 100%;
            height: 34px;
            background-color: #001F5F;
        }

        .RatingheaderText {
            color: white;
            font-weight: bold;
            font-size: 12px;
            width: 490px;
            padding-top: 10px;
            padding-left: 9px;
            float: left;
        }

        .PopupConfirmation {
            height: 180px !important;
            top: 260px !important;
        }

        .OverridePopup {
            height: 403px !important;
            top: 145px !important;
        }
        .OverridePopup > div > table > tbody tr > .igdw_BodyContentArea > .igdw_BodyContent
        {
            height:376px !important;
        }

        .calendar-wrapper {
            margin-left: 0px;
            margin-top: 0px;
        }
        .txtCenter
        {
            text-align:center
        }

     tbody.igg_Item > tr > td:not(:first-of-type)
{
   text-align:center;
}
     .fontweight{
         font-weight:bold;
     }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div style="width: auto; background-color: #ffffff; overflow: hidden;">
        <div style="padding: 5px; border: 1px solid #333; height: 140px">
            <div class="mrgn-top10px">
                <div class="GoLeft mrgn-rght3px">
                    <asp:Label ID="lblPlayerID" runat="server" Text="Player ID :" CssClass="GoLeft"></asp:Label>

                </div>
                <div class="GoLeft" style="margin-left: 29px">
                    <asp:TextBox ID="txtPlayerID" runat="server" CssClass="GoLeft form-input press" Text="" />
                </div>
                <div class="GoLeft mrgn-rght3px" style="margin-left: 94px">
                    <asp:Label ID="lblProperty" runat="server" Text="Property :" CssClass="GoLeft"></asp:Label>

                </div>
                <div class="GoLeft " style="margin-left: 20px">
                    <asp:DropDownList ID="ddlPropertyID" runat="server" CssClass="GoLeft H22 W150">
                    </asp:DropDownList>
                </div>
                <div   class="GoLeft" style="width:680px">
  
                        <div class="GoLeft mrgn-rght3px">
                            <asp:Label ID="lblFormDate" runat="server" Text="Start Date :" CssClass="GoLeft" Style="width: 100%;"></asp:Label>

                        </div>
                        <div class="GoLeft" style="margin-left: 25px">
                            <asp:TextBox ID="txtFromDate" runat="server" CssClass="inputDate" Width="164"></asp:TextBox>
                                        <img id="img1" runat="server" onclick="javascript:AskConfirmation();" src="~/Images/calendar_icon.png"
                                            style="width: 20px; height: 20px; vertical-align: middle;" />
                                        <ig:WebMonthCalendar ID="frmCalendarView" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" Width="164px">
                                            <ClientEvents SelectionChanged="set_str_date" />
                                        </ig:WebMonthCalendar>
                        </div>
                        <div class="GoLeft mrgn-rght3px" style="margin-left: 71px">
                            <asp:Label ID="lblToDate" runat="server" Text="End Date :" CssClass="GoLeft" Style="width: 100%;"></asp:Label>

                        </div>
                        <div class="GoLeft" style="margin-left: 16px">

                              <asp:TextBox ID="txtToDate" runat="server" CssClass="inputDate" Width="164"></asp:TextBox>
                                        <img id="img2" runat="server" onclick="javascript:AskConfirmation1();" src="~/Images/calendar_icon.png"
                                            style="width: 20px; height: 20px; vertical-align: middle;" />
                                        <ig:WebMonthCalendar ID="frmCalendarView1" runat="server" ChangeMonthToDateClicked="true"
                                            CssClass="calendar" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                            StyleSetName="Default" Width="100px">
                                            <ClientEvents SelectionChanged="set_str_date1" />
                                        </ig:WebMonthCalendar>
                        </div>

                     
                </div>
                <div class="GoLeft">
                    <asp:Label ID="lblRatingType" runat="server" Text="Rating Type :" CssClass="GoLeft"
                        ></asp:Label>
                </div>
                <div class="GoLeft" style="margin-left: 18px">
                    <asp:DropDownList ID="ddlRatingType" runat="server" CssClass="GoLeft H22 W150">
                    </asp:DropDownList>
                </div>
                <div class="GoLeft" style="margin-top: -12px; margin-left: 90px;">
                     <asp:Panel ID="pnlCommand" runat="server" CssClass="displayInBlock GoRight">
                <div class="">
                   
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btnmodify2 btnTM" Text="Search"
                        OnClick="btnSearch_Click" />
                     <asp:Button ID="btnClear" runat="server" CssClass="btn btnmodify2 btnTM" Text="Clear"
                        OnClick="btnClear_Click" />
                </div>

            </asp:Panel>
                </div>
                <div class="NewLine"></div>
               <div class="GoLeft" style="margin-left: 33px">
                <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="msg"></asp:Label>
            </div>
            </div>
           
        </div>
         
    </div>



    <div class="NewLine"></div>
    <asp:UpdatePanel ID="pnlVoidRating" runat="server" CssClass="WFull100" Visible="true">
        <ContentTemplate>
            <asp:HiddenField runat="server" ID="isRedirect" Value="false" />
            <ig:WebDataGrid ID="grdVoidRating" runat="server" Width="100%" Height="510px" border="0"
                ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                DataKeyFields="RatingId" key="RatingId" autogeneratebands="False" OnColumnSorted="Sorting_ColumnSorted" 
                AutoGenerateColumns="False" EnableDataViewState="True" OnDataFiltering="grdVoidRating_DataFiltering"
                OnPageIndexChanged="grdVoidRating_PageIndexChanged">
                <Columns>
                    <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID"  >
                        <Header Text="Player ID" ></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="GamingDate" Key="GamingDate"  
                        DataFormatString="{0:MM/dd/yyyy}">
                        <Header Text="Gaming Date" CssClass="txtCenter" ></Header>
                        <Footer></Footer>
                    </ig:BoundDataField>

                    <ig:BoundDataField DataFieldName="TransactionDateTime" Width="154px" Key="TransactionDateTime"
                        DataFormatString="{0:MM/dd/yyyy hh:mm:ss tt}">
                        <Header Text="Transaction Date" CssClass="txtCenter" ></Header>
                        <Footer></Footer>
                    </ig:BoundDataField>

                    <ig:BoundDataField DataFieldName="RatingType" Key="RatingType">
                        <Header Text="Rating Type" CssClass="txtCenter" ></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField DataFieldName="RatingSourceId" Key="RatingSourceId">
                        <Header Text="Rating SourceId" CssClass="txtCenter"></Header>
                    </ig:BoundDataField>
                    <ig:TemplateDataField Key="RatingId" Width="10%">
                        <ItemTemplate>
                          
                            <asp:Button ID="btnView" runat="server" CssClass="btn small btnTM" Text="View" CommandArgument='<%#Eval("RatingId")%>'
                                OnClick="btnView_Click" />
                        </ItemTemplate>
                        <Header Text="View" CssClass="txtCenter"></Header>
                    </ig:TemplateDataField>
                </Columns>
                <Behaviors>
                    <ig:Paging PageSize="20">
                    </ig:Paging>
                    <ig:Sorting SortingMode="Single" Enabled="true">
                    </ig:Sorting>
                    <ig:Activation Enabled="true" />
                    <ig:Filtering EnableInheritance="True">
                    </ig:Filtering>
                    <ig:ColumnResizing Enabled="true">
                    </ig:ColumnResizing>
                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                    </ig:Selection>
                </Behaviors>
                <EmptyRowsTemplate>
                    <%if (Session["DataEmpty"] != null && Convert.ToBoolean(Session["DataEmpty"]) == true)
                        { %>
                 <span>No Data Found</span>
                    <%} %>
                </EmptyRowsTemplate>

            </ig:WebDataGrid>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />


    <!-- The Modal -->
    <div id="myModal" class="void-modal">

        <!-- Modal content -->
        <div class="void-modal-content">
            <div class="Ratingheader">
                <span class="RatingheaderText">RATING DETAILS</span>                
                <span class="close" id="ratingclose">&times;</span>
            </div>
            <div class="tabledetail" style="float: left">
                <table cellpadding="0" cellspacing="5" width="98%">

                    <tr>
                        <td width="50%">
                            <asp:Label ID="lblRatingId" Text="Rating ID" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblPlayer" Text="Player ID" runat="server"></asp:Label>
                        </td>

                    </tr>
                    <tr>
                        <td>
                            <input id="RatingIdValue" type="text" disabled="disabled" />
                        </td>
                        <td>
                            <input id="PlayerIdValue" type="text" disabled="disabled" /></td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="lblPropertyName" Text="Property Name" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblRatingTypeName" Text="Rating Type" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input id="PropertyNameValue" type="text" disabled="disabled" /></td>
                        <td>
                            <input id="RatingTypeNameValue" type="text" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGameDate" Text="Game Date" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblLocationID" Text="Location ID" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>

                            <input id="GameDateValue" type="text" disabled="disabled" /></td>
                        <td>
                            <input id="LocationIDValue" type="text" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGameID" Text="Game ID" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblDeptID" Text="Dept ID" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input id="GameIDValue" type="text" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="DeptIDValue" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAreaID" Text="Area ID" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblTimePlayed" Text="Time Played" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="AreaIDValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="TimePlayedValue" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblMarkerBuyIn" Text="Marker BuyIn" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblCpvBuyIn" Text="Cpv BuyIn" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="MarkerBuyInValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="CpvBuyInValue" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOtherBuyIn" Text="Other BuyIn" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblTotalBuyIn" Text="Total BuyIn" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="OtherBuyInValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="TotalBuyInValue" disabled="disabled" /></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCashBuyIn" Text="Cash BuyIn" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblMoneyBuyIn" Text="Money BuyIn" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="CashBuyInValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="MoneyBuyInValue" disabled="disabled" />

                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="lblChipIn" Text="Chip In" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblChipOut" Text="Chip Out" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="ChipInValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="ChipOutValue" disabled="disabled" />

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRedeemCash" Text="Redeem Cash" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblRedeemChip" Text="Redeem Chip" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="RedeemCashValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="RedeemChipValue" disabled="disabled" />

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblRatedBy" Text="RatedBy" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblCalcTheoPct" Text="CalcTheoPct" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="RatedByValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="CalcTheoPctValue" disabled="disabled" />

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblTableAveBet" Text="Table AveBet" runat="server"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblTableActualwin" Text="Table Actual win" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="TableAveBetValue" disabled="disabled" /></td>
                        <td>
                            <input type="text" id="TableActualwinValue" disabled="disabled" />

                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblTableTheoWin" Text="Table Theo Win" runat="server"></asp:Label>
                        </td>
                         <td>
                            <asp:Label ID="lblRatingSourceId" Text="Rating Source Id" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" id="TableTheoWinValue" disabled="disabled" />

                        </td>
                        
                        <td>
                            <input type="text" id="RatingSourceIdValue" disabled="disabled" />

                        </td>
                    </tr>
                </table>
            </div>
            <div style="float: left; margin-top: 18px">
                <%if (objGroupPermission.VPR_ADDVOIDPLAYERRATING)
                    { %>
                <asp:Button ID="btnVoidRating" runat="server" CssClass="btn btnmodify btnTM" Text="Void Rating" OnClientClick="this.disabled='true';"  UseSubmitBehavior="false" OnClick="btnVoidRating_Click" />
                <%} %>
            </div>
        </div>

    </div>

    <asp:UpdatePanel runat="server" ID="VoidPlayerRatingPanelPopup">

        <ContentTemplate>
            <div id="dvProgress" style="position: absolute; top: 50%; left: 50%; width: 127px; height: auto; z-index: 500; display: none;">
                <center>
                    <table style="height: 53px; width: 36px;">
                        <tr>
                            <td>
                                <img src="Images/ajax-loader-black.gif" />
                            </td>
                        </tr>
                    </table>
                </center>
            </div>
            <div id="progressBar" style="display: none; background-color: gray; top: 142px; z-index: 500; opacity: 0.9; text-align: center; position: absolute;">
                <table style="width: 100%; margin-top: 45%">
                    <tr>
                        <td id="progressText"></td>
                    </tr>
                </table>
            </div>
            <ig:WebDialogWindow ID="wdgConfiramationPopup" runat="server" Height="100px" Modal="True" Moveable="False" CssClass="PopupConfirmation" Width="500px" WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <div style="clear: both; height: 40px;">
                        </div>
                        <div style="clear: both; text-align: center; height: 65px;">
                            <asp:Label runat="server" ID="lblconfirmText" CssClass="fontweight" Text=""></asp:Label>
                        </div>
                        <div align="right" style="margin-right:13px">
                            <table>
                                <tr>
                                     <td>
                                        <asp:Button CssClass="GoLeft btn small" ID="Button1" Text="Cancel" runat="server"
                                            OnClick="btnCancel_Click" />
                                    </td>
                                    <td>
                                        <asp:Button CssClass="GoLeft btn small" ID="btnOk" Text="OK" runat="server"
                                            OnClick="btnOk_Click"  UseSubmitBehavior="false" OnClientClick="this.disabled='true';"  />
                                    </td>
                                   
                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="CONFIRMATION" CssClass="bg-color">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
            <ig:WebDialogWindow ID="wdgOverride" runat="server" Modal="True" Width="500px" Moveable="False" CssClass="OverridePopup"
                WindowState="Hidden">
                <ContentPane>
                    <Template>
                        <div style="clear: both;">
                            <uc1:ucOverride ID="ucOverride" runat="server" OnOnOK="ucOverride_OnOK" OnOnCancel="ucOverride_OnCancel" />
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="AUTHORIZATION">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>

            <ig:WebDialogWindow ID="wdgSuccessPopup" runat="server" Height="200px" Modal="True" Moveable="False" Width="500px" WindowState="Hidden" InitialLocation="Centered"
                CssClass="">
                <ContentPane>
                    <Template>
                        <div style="clear: both; height: 40px;">
                        </div>
                        <div style="clear: both; text-align: center; height: 65px;">
                            <asp:Label runat="server" ID="lblsuccessText" Text=""></asp:Label>
                        </div>
                        <div align="center">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button CssClass="GoLeft btn small" ID="Button2" Text="OK" runat="server"
                                            OnClick="btnConfirm_Click" />
                                    </td>

                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="CONFIRMATION" CssClass="bg-color">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
            <ig:WebDialogWindow ID="wdgUserPermissionMainPopup" runat="server" Height="200px" Modal="True" Moveable="False" Width="500px" WindowState="Hidden" InitialLocation="Centered">
                <ContentPane>
                    <Template>
                        <div style="clear: both; height: 40px;">
                        </div>
                        <div style="clear: both; text-align: center; height: 65px;">
                            <asp:Label runat="server" ID="lblMainpermission" Text=""></asp:Label>
                        </div>
                        <div align="center">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button CssClass="GoLeft btn small" ID="btnMainPermission" Text="OK" runat="server"
                                            OnClick="btnMainPermission_Click" />
                                    </td>

                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="PERMISSION" CssClass="bg-color">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
            <ig:WebDialogWindow ID="wdgUserPermissionPopup" runat="server" Height="200px" Modal="True" Moveable="False" Width="500px" WindowState="Hidden" InitialLocation="Centered">
                <ContentPane>
                    <Template>
                        <div style="clear: both; height: 40px;">
                        </div>
                        <div style="clear: both; text-align: center; height: 65px;">
                            <asp:Label runat="server" ID="lblpermission" Text=""></asp:Label>
                        </div>
                        <div align="center">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button CssClass="GoLeft btn small" ID="Button3" Text="OK" runat="server"
                                            OnClick="btnPermission_Click" />
                                    </td>

                                </tr>
                            </table>
                        </div>
                    </Template>
                </ContentPane>
                <Header CaptionText="PERMISSION" CssClass="bg-color">
                    <CloseBox Visible="False"></CloseBox>
                </Header>
                <AutoPostBackFlags WindowStateChange="On" />
                <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
            </ig:WebDialogWindow>
        </ContentTemplate>
    </asp:UpdatePanel>



    <script type="text/javascript">
       

         function AskConfirmation() {
            if (document.getElementById('<%= frmCalendarView.ClientID%>').style.display == 'block') {

                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= frmCalendarView.ClientID%>').style.display = 'block';
            }

         }
        function AskConfirmation1() {
            if (document.getElementById('<%= frmCalendarView1.ClientID%>').style.display == 'block') {

                document.getElementById('<%= frmCalendarView1.ClientID%>').style.display = 'none';
            }
            else {
                document.getElementById('<%= frmCalendarView1.ClientID%>').style.display = 'block';
            }

        }
        function set_str_date(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%= txtFromDate.ClientID %>').focus();
            document.getElementById('<%=txtFromDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=frmCalendarView.ClientID%>').style.display = 'none';
        }
         function set_str_date1(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            document.getElementById('<%= txtToDate.ClientID %>').focus();
            document.getElementById('<%=txtToDate.ClientID %>').value = Dt.format("MM/dd/yyyy");
            document.getElementById('<%=frmCalendarView1.ClientID%>').style.display = 'none';
        }
        function SuccessMessage(msg) {
            $("#<%= lblMessage.ClientID %>").val(msg);
 
        }
        function Close() {
            $("#dvDilog").addClass("displayNone");
        }


        $(document).ready(function () {
            $("#<%= txtFromDate.ClientID %>").on('click', function () {

                AskConfirmation();

            });

           $("#<%= txtToDate.ClientID %>").on('click', function () {

                AskConfirmation1();

            });



            $(".readonly").keydown(function (e) {
                var evt = e || window.event;
                if (evt) {
                    var keyCode = evt.charCode || evt.keyCode;
                    if (keyCode === 8) {
                        if (evt.preventDefault) {
                            evt.preventDefault();
                        } else {
                            evt.returnValue = false;
                        }
                    }
                }
            });
        });


        $(".press").keydown(function (event) {
            if (event.keyCode == 13) {
                $("#<%= btnSearch.ClientID %>").click();

            }
        });


        function btnVoidRating_Click() {
            $("#ConfirmModal").css('display', 'block');
        }

        function CloseVoidPopup() {
            $("#myModal").css('display', 'none');

        }



        $("#ratingclose").click(function () {
            $("#myModal").css('display', 'none');
        });

        function ShowPopup() {
            $(function () {
                $("#Dialog").dialog({
                    title: "jQuery Dialog Popup",
                    buttons: {
                        Close: function () {
                            $(this).dialog('close');
                        }
                    },
                    modal: true
                });
            });
        };
        function VoidPlayerPopUp() {

            $("[id$='wdgVoidPlayerRatingPopup']").css({ 'visibility': 'visible', 'display': 'block' });

        }

        function PopulatePopUp(RatingDetail) {

            $("#RatingIdValue").val(RatingDetail.Table[0].RatingID);
            $("#PlayerIdValue").val(RatingDetail.Table[0].UniversalPlayerID);
            $("#PropertyNameValue").val(RatingDetail.Table[0].PropertyName);
            $("#RatingTypeNameValue").val(RatingDetail.Table[0].RatingType);
            var tempdate = new Date(RatingDetail.Table[0].GameDate);
            var dateval = ((tempdate.getMonth().toString().length > 1) ? (tempdate.getMonth() + 1) : ('0' + (tempdate.getMonth() + 1))) + '/' + ((tempdate.getDate().toString().length > 1) ? tempdate.getDate() : ('0' + tempdate.getDate())) + '/' + tempdate.getFullYear();
            $("#GameDateValue").val(dateval);
            $("#LocationIDValue").val(RatingDetail.Table[0].LocationID);
            $("#GameIDValue").val(RatingDetail.Table[0].GameID);
            $("#DeptIDValue").val(RatingDetail.Table[0].DeptID);
            $("#AreaIDValue").val(RatingDetail.Table[0].AreaID);
            $("#TimePlayedValue").val(RatingDetail.Table[0].TimePlayed);
            $("#MarkerBuyInValue").val((RatingDetail.Table[0].MarkerBuyIn).toFixed(2));
            $("#CpvBuyInValue").val((RatingDetail.Table[0].CpvBuyIn).toFixed(2));
            $("#OtherBuyInValue").val((RatingDetail.Table[0].OtherBuyIn).toFixed(2));
            $("#TotalBuyInValue").val((RatingDetail.Table[0].TotalBuyIn).toFixed(2));
            $("#CashBuyInValue").val((RatingDetail.Table[0].CashBuyIn).toFixed(2));
            $("#MoneyBuyInValue").val((RatingDetail.Table[0].MoneyBuyIn).toFixed(2));
            $("#ChipInValue").val((RatingDetail.Table[0].ChipIn).toFixed(2));
            $("#ChipOutValue").val((RatingDetail.Table[0].ChipOut).toFixed(2));
            $("#RedeemCashValue").val((RatingDetail.Table[0].RedeemCash).toFixed(2));
            $("#RedeemChipValue").val((RatingDetail.Table[0].RedeemChip).toFixed(2));
            $("#RatedByValue").val((RatingDetail.Table[0].RatedBy).toFixed(2));
            $("#CalcTheoPctValue").val((RatingDetail.Table[0].CalcTheoPct).toFixed(2));
            $("#TableAveBetValue").val((RatingDetail.Table[0].TableAveBet).toFixed(2));
            $("#TableActualwinValue").val((RatingDetail.Table[0].TableActualwin).toFixed(2));
            $("#TableTheoWinValue").val((RatingDetail.Table[0].TableTheoWin).toFixed(2));
            $("#RatingSourceIdValue").val((RatingDetail.Table[0].RatingSourceID));
            $("#myModal").css('display', 'block');


        }

        function PopulateConfirmPopUp() {

            $("#ConfirmModal").css('display', 'block');

        }

        function PumaMessage(msg, title) {

            //            if (itr1 == 0) {

            var id = '#dialog1';
            //Get the screen height and width
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();

            //Set heigth and width to mask to fill up the whole screen
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            //transition effect		
            $('#mask').fadeIn(500);
            $('#mask').fadeTo("slow", 0.5);
 

            //Get the window height and width
            var winH = $(window).height();
            var winW = $(window).width();

            //Set the popup window to center
            $(id).css('top', (winH / 2 - $(id).height()) + 100);
            $(id).css('left', winW / 2 - $(id).width() / 2);

            //transition effect
            $(id).fadeIn(2000);
            itr1 = 0;
            var dvtitle = document.getElementById("popupheader2");

            var dvmsg = document.getElementById("dvpopupmsg1");

            dvmsg.innerHTML = msg;
            dvtitle.innerHTML = title;

            $('.window #close').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });

            $('.window #button').click(function () {
                $('#mask').hide();
                $('.window').hide();
            });


        }
        //Set visibility of progress bar to Block
        function doTimerSync() {
            document.getElementById('dvProgress').style.display = "block";
        }

        //Hide Progress Bar
        function dvProgressHide() {
            document.getElementById('dvProgress').style.display = "none";
        }

      
    </script>



</asp:Content>




