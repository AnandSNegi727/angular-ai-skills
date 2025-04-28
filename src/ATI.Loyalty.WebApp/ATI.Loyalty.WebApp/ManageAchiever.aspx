<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ManageAchiever.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageAchiever" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.LayoutControls" tagprefix="ig" %>
<%@ Register src="ucAVCriteria.ascx" tagname="ucAVCriteria" tagprefix="uc1" %>
<%@ Register assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" namespace="Infragistics.Web.UI.DisplayControls" tagprefix="ig" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <link href="CSS/FancyButton.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function showProgress() {
            document.getElementById('dvProgress').style.display = "block";
            return true;
        }
    </script>
    <script type="text/javascript">

        var numberArray = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28];

        $(function () {
            var i = 0;
            $.fn.fancyRadio = function () {
                return $(this).each(function () {
                    var p = $(this), container = $('<span class="radio-container"/>'), radio = $('<span class="radio"/>');
                    radio.text(this.name);
                    p.find('input[type="radio"]').wrap(container);
                    p.find('span.radio-container').each(function (i, value) {
                        var radio1 = $('<span class="radio"/>');
                        radio1.text(numberArray[i]);
                        $(this).append(radio1);
                    });

                    p.find('input:checked').parent().find('span.radio').addClass('selected');

                    p.find('input[type="radio"]').on('click', function () {
                        p.find('span.selected').removeClass('selected');
                        $(this).parent().find('span.radio').addClass('selected');
                    });
                });
            };


            $('table.rblDays').fancyRadio();
        });

        var weekArray = ['M', 'T', 'W', 'Th', 'F', 'Sa', 'Su'];

        $(function () {
            var i = 0;
            $.fn.fancycheckbox = function () {
                return $(this).each(function () {
                    var p = $(this), container = $('<span class="checkbox-container"/>'), checkbox = $('<span class="checkbox"/>');
                    checkbox.text(this.name);
                    p.find('input[type="checkbox"]').wrap(container);
                    p.find('span.checkbox-container').each(function (i, value) {
                        var checkbox1 = $('<span class="checkbox"/>');
                        checkbox1.text(weekArray[i]);
                        $(this).append(checkbox1);
                    });

                    p.find('input:checked').parent().find('span.checkbox').addClass('selected');

                    p.find('input[type="checkbox"]').on('click', function () {
                        //p.find('span.selected').removeClass('selected');
                        $(this).parent().find('span.checkbox').toggleClass('selected');
                    });
                });
            };


            $('div.cblWeeks').fancycheckbox();
        });
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">--%>
<div class="WFull" style="border:1px solid black;">
<div class="SubHeader RevColor H26"><span class="GoLeft">Add/Edit Achiever</span></div>
<asp:Panel ID="pnlAV" runat="server" style="width:200px; height:200px; float:left; padding:9px; border:none; border-collapse: collapse;">
    <asp:Label ID="lblAVName" runat="server" CssClass="WEXFieldLeft" Text="Name"></asp:Label>
    <asp:TextBox ID="txtAVName" runat="server" CssClass="WEXFieldLeft H20"></asp:TextBox>
    <asp:Label ID="lblAVDescription" runat="server" CssClass="WEXFieldLeft" Text="Description"></asp:Label>
    <asp:TextBox ID="txtAVDescription" runat="server" CssClass="WEXFieldLeft H20"></asp:TextBox>
    <div class="NewLine H20"></div>
    <asp:Panel ID="pnlCommand3" runat="server" CssClass="panelCommand">
    <div>
    <asp:Label ID="lblMessage" runat="server" CssClass="red" style=""></asp:Label>
    <div class="NewLine H5"></div>
    <asp:Button ID="btnCancel" runat="server" Text="Cancel"  
        CssClass="GoRight btn small"
        onclick="btnCancel_Click" />
    <asp:Button ID="btnSave" runat="server" Text="Save" 
        CssClass="GoRight btn small"
        onclick="btnSave_Click" />
    <div class="NewLine H10"></div>
    <asp:Button ID="btnReturnToList" runat="server" Text="Return to Acheivers List"  style=" margin-left:-5px; margin-right:20px;width:135px" 
        CssClass="GoRight btn small" onclick="btnReturnToList_Click" 
         />
    </div>
</asp:Panel>
</asp:Panel>
<div style="width:537px; float:left; border-left: 1px solid #333333;">
<div class="RevColor H26">
     <asp:Button style="float:left; padding-top:0px; padding-right:0px; width:162px " 
            ID="btnAVSchedule" runat="server" 
            Text="Achiever Schedule" CssClass="btn small"
        onclick="btnAVSchedule_Click" />
     <asp:Button style="float:left; padding-top:0px; padding-right:0px;width:162px " 
            ID="btnAVCriteria" runat="server" 
            Text="Achiever Criteria" CssClass="btn small"
        onclick="btnAVCriteria_Click" />
     <asp:Button style="float:left; padding-top:0px; padding-right:0px;width:162px " 
            ID="btnAVConfiguration" runat="server" 
            Text="Achiever Configuration" CssClass="btn small"
        onclick="btnAVConfiguration_Click" />
</div>
<asp:Panel ID="pnlAVSchedule" runat="server" CssClass="GoLeft WAV P10">
    <asp:Label ID="lblAVStatus" runat="server" CssClass="WEXFieldLeft" Text="Status" style="padding-left:82px; padding-bottom:5px;"></asp:Label>
    <asp:Label ID="Label30" Text="" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:DropDownList ID="ddlAVStatus" runat="server" CssClass="WEXFieldMiddle H24"></asp:DropDownList>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblAVFrom" Text="From" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtAVFromDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="lblAVFromAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtAVFromTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
    <div class="NewLine H5"></div>
    <asp:Label ID="lblAVTo" Text="To" runat="server" CssClass="GoLeft TextRight" style="width:80px;"></asp:Label>
    <asp:TextBox ID="txtAVToDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="lblAVToAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtAVToTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlAVCriteria" runat="server" CssClass="GoLeft WAV" style="padding-bottom:20px; width:537px;">
<div class="SubHeader RevColor H26"><span class="GoLeft">Add Criteria</span>
    <asp:ImageButton ID="btnAddAVCriteria" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
        onclick="btnAddAVCriteria_Click" /></div>
    <div style="overflow:auto; height:174px">
<asp:GridView ID="grdAVCriteria" runat="server" AutoGenerateColumns="False" 
        EnableModelValidation="True" Width="495">
    <Columns>
        <asp:BoundField DataField="ID" HeaderText="ID" >
        <HeaderStyle CssClass="HideButton" />
        <ItemStyle CssClass="HideButton" />
        </asp:BoundField>
        <asp:BoundField DataField="CriteriaTypeName" HeaderText="Criteria Type" />
        <asp:BoundField DataField="CriteriaName" HeaderText="Criteria" />
        <asp:BoundField DataField="CriteriaValue" HeaderText="Value" />
        <asp:TemplateField ShowHeader="False">
            <ItemTemplate>
                <asp:ImageButton ID="btnAVCriteriaEdit" runat="server" ImageUrl="~/Images/buttonEdit.png" OnClick="btnAVCriteriaEdit_Click" />
                <asp:ImageButton ID="btnAVCriteriaDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnAVCriteriaDelete_Click" />
            </ItemTemplate>
            <ItemStyle Width="60px" />
        </asp:TemplateField>
    </Columns>
    <HeaderStyle CssClass="RevColor" />
    </asp:GridView>
    </div>
</asp:Panel>
<asp:Panel ID="pnlAVConfiguration" runat="server" CssClass="GoLeft WAV P10">
<div class="GoLeft">
<asp:Label ID="lblAVRedemptionType" runat="server" Text="Redemption Type" CssClass="WEXFieldMiddle"></asp:Label>
<asp:DropDownList ID="ddlAVRedemptionType" runat="server" CssClass="WEXFieldMiddle H24" Width="208"></asp:DropDownList>
<asp:Label ID="lblRedemptionExpiration" runat="server" Text="Available Achiever Expires After" CssClass="WEXFieldMiddle"></asp:Label>
<asp:TextBox ID="txtAVRedemptionExpirationPeriod" runat="server" CssClass="WEXtxtMonth" style="height:16px;"></asp:TextBox>
<asp:DropDownList ID="ddlAVRedemptionExpirationPeriodType" runat="server" CssClass="WEXddlMonth H24"></asp:DropDownList>
</div>
<div class="GoLeft" style="margin-left:10px; margin-top:40px;">
<asp:Label ID="Label37" runat="server" Text="<%$ DisplayName:Manage Awards on [TierName] Change%>" CssClass="WEXFieldMiddle"></asp:Label>
<asp:CheckBox ID="chkAwardOnTierChange" runat="server" Text="<%$ DisplayName:Prevent awards below<br/> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; [TierPointName] thresholds<br/> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp; on [TierName] change%>" />

</div>
</asp:Panel>
</div>
<div class="NewLine"></div>
<div class="SubHeader RevColor H26">
    <div class="GoLeft" style="width:215px;">
    <span class="GoLeft">Event</span>
        <asp:ImageButton ID="btnAddEvent" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
        onclick="btnAddEvent_Click" />
    </div>
    <asp:Button style="float:left; padding-top:0px; padding-right:0px;width:125px " 
            ID="btnEventSchedule" runat="server" 
            CssClass="btn small" Text="Event Schedule"
        onclick="btnEventSchedule_Click" />
     <asp:Button style="float:left; padding-top:0px; padding-right:0px;width:125px " 
            ID="btnEventList" runat="server" 
            CssClass="btn small" Text="Event List"
        onclick="btnEventList_Click" />
     <asp:Button style="float:left; padding-top:0px; padding-right:0px;width:125px " 
            ID="btnActionCriteria" runat="server" 
            CssClass="btn small" Text="Action Criteria"
        onclick="btnActionCriteria_Click" />
     <asp:Button style="float:left; padding-top:0px; padding-right:0px;width:125px " 
            ID="btnAction" runat="server"
            CssClass="btn small" Text="Action" 
        onclick="btnAction_Click" />
 </div>

<asp:ListBox ID="lstEvent" runat="server" AutoPostBack="True" 
        onselectedindexchanged="lstEvent_SelectedIndexChanged" style="border-top: none; width:220px; height:202px; float:left; border-collapse:collapse;"></asp:ListBox>
<asp:Panel ID="pnlEVSchedule" runat="server" CssClass="GoLeft WEV">
<div class="GoLeft P4">
    <asp:CheckBox ID="chkEventActive" runat="server" CssClass="" Text="Active" />
    <asp:Label ID="lblEventName" runat="server" CssClass="WEXFieldLeft" Text="Name"></asp:Label>
    <asp:TextBox ID="txtEventName" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>

    <asp:Label ID="lblEventDescription" runat="server" CssClass="WEXFieldLeft" Text="Description"></asp:Label>
    <asp:TextBox ID="txtEventDescription" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>
    <asp:Label ID="lblPeriod" runat="server" Text="Period" CssClass="WEXFieldMiddle"></asp:Label>
<asp:DropDownList ID="ddlPeriod" runat="server" CssClass="WEXFieldMiddle H24" 
        AutoPostBack="True" onselectedindexchanged="ddlPeriod_SelectedIndexChanged"></asp:DropDownList>
<asp:Label ID="lblFrequency" runat="server" Text="Frequency" CssClass="WEXFieldMiddle"></asp:Label>
<asp:DropDownList ID="ddlFrequency" runat="server" CssClass="WEXFieldMiddle H24" 
        AutoPostBack="True" 
        onselectedindexchanged="ddlFrequency_SelectedIndexChanged"></asp:DropDownList>
</div>
<div class="GoLeft">
<div class="NewLine H20"></div>
<asp:Panel ID="pnlFixed" runat="server" CssClass="panelEXBaseEarning P4">
    <asp:Label ID="lblFixed" Text="From" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtFixedFromDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="lblFixedAt" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtFixedFromTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
    <div class="NewLine H10"></div>
    <asp:Label ID="Label21" Text="To" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtFixedToDate" runat="server" CssClass="GoLeft" style="width:80px;"></asp:TextBox>
    <asp:Label ID="Label22" Text="at" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:TextBox ID="txtFixedToTime" runat="server" CssClass="GoLeft" style="width:60px;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlDaily" runat="server" CssClass="panelEXBaseEarning P4">
    <asp:Label ID="Label10" Text="Every" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtDailyPeriodCount" runat="server" CssClass="GoLeft" style="width:20px;"></asp:TextBox>
    <asp:Label ID="Label11" Text="Day/s" runat="server" CssClass="GoLeft TextLeft" style="width:40px;"></asp:Label>
    <div class="NewLine H20"></div>
    <asp:Label ID="Label12" Text="From" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtDailyFromTime" runat="server" CssClass="" style="width:60px; float:left;"></asp:TextBox>
    <asp:Label ID="Label31" Text="To" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtDailyToTime" runat="server" CssClass="" style="width:60px; float:left;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlWeekly" runat="server" CssClass="panelEXBaseEarning P4">
    <asp:Label ID="Label13" Text="Every" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtWeeklyPeriodCount" runat="server" CssClass="GoLeft" style="width:20px;"></asp:TextBox>
    <asp:Label ID="Label14" Text="Week/s" runat="server" CssClass="GoLeft TextLeft" style="width:40px;"></asp:Label>
    <div class="NewLine H10"></div>
    <asp:Label ID="Label15" Text="On" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <div class="cblWeeks">
    <asp:CheckBox ID="chkDay1" runat="server" />
    <asp:CheckBox ID="chkDay2" runat="server" />
    <asp:CheckBox ID="chkDay3" runat="server" />
    <asp:CheckBox ID="chkDay4" runat="server" />
    <asp:CheckBox ID="chkDay5" runat="server" />
    <asp:CheckBox ID="chkDay6" runat="server" />
    <asp:CheckBox ID="chkDay7" runat="server" />
    </div>
    <div class="NewLine H10"></div>
    <asp:Label ID="Label16" Text="From" runat="server" CssClass="TextRight GoLeft" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtWeeklyFromTime" runat="server" CssClass="" style="width:60px; margin-top:2px; float:left;"></asp:TextBox>
    <asp:Label ID="Label32" Text="To" runat="server" CssClass="TextRight GoLeft" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtWeeklyToTime" runat="server" CssClass="" style="width:60px; margin-top:2px; float:left;"></asp:TextBox>
</asp:Panel>
<asp:Panel ID="pnlMonthly" runat="server" CssClass="panelEXBaseEarning P4">
    <asp:Label ID="Label17" Text="Every" runat="server" CssClass="GoLeft TextLeft" style="width:60px;"></asp:Label>
    <asp:TextBox ID="txtMonthlyPeriodCount" runat="server" CssClass="GoLeft M2" style="width:20px;"></asp:TextBox>
    <asp:Label ID="Label18" Text="Month/s" runat="server" CssClass="GoLeft TextLeft" style="width:60px;"></asp:Label>
    <asp:RadioButtonList ID="rbEachSelected" runat="server" 
        RepeatDirection="Horizontal" AutoPostBack="True" 
        onselectedindexchanged="rbEachSelected_SelectedIndexChanged">
        <asp:ListItem Text="Each" Value="True" />
        <asp:ListItem Text="Every" Value="False" Selected="True" />
    </asp:RadioButtonList>
    <div class="NewLine"></div>
    <asp:Panel ID="pnlMonthlyEach" runat="server" style="padding-left:30px;">
    <asp:DropDownList ID="ddlEach" runat="server" Visible="false"></asp:DropDownList>
    <asp:RadioButtonList ID="rblEach" CssClass="rblDays" runat="server" RepeatColumns="7" CellPadding="0" CellSpacing="0" RepeatDirection="Horizontal">
            </asp:RadioButtonList>
    </asp:Panel>
    <asp:Panel ID="pnlMonthlyEvery" runat="server">
    <div class="NewLine H10"></div>
    <asp:Label ID="Label28" Text="" runat="server" CssClass="GoLeft TextRight" style="width:60px;"></asp:Label>
    <asp:DropDownList ID="ddlMonthlyOrderType" runat="server" CssClass="GoLeft H24" style="width:80px;"></asp:DropDownList>
    <asp:Label ID="Label29" Text="" runat="server" CssClass="GoLeft TextRight" style="width:20px;"></asp:Label>
    <asp:DropDownList ID="ddlMonthlyDailyType" runat="server" CssClass="GoLeft H24" style="width:80px;"></asp:DropDownList>
    <div class="NewLine H10"></div>
    </asp:Panel>
    <div class="NewLine"></div>
    <asp:Label ID="Label19" Text="From" runat="server" CssClass="GoLeft TextLeft" style="width:60px;"></asp:Label>
    <asp:TextBox ID="txtMonthlyFromTime" runat="server" CssClass="" style="width:60px; margin-top:2px; float:left;"></asp:TextBox>
    <asp:Label ID="Label23" Text="To" runat="server" CssClass="GoLeft TextRight" style="width:40px;"></asp:Label>
    <asp:TextBox ID="txtMonthlyToTime" runat="server" CssClass="" style="width:60px; margin-top:2px; float:left;"></asp:TextBox>
    <div class="NewLine H10"></div>
    <asp:Label ID="Label20" Text="Beginning" runat="server" CssClass="GoLeft TextLeft" style="width:60px;"></asp:Label>
    <asp:DropDownList ID="ddlEVAnchorMonth" runat="server" CssClass="GoLeft H24"></asp:DropDownList>
</asp:Panel>
</div>
</asp:Panel>
<asp:Panel ID="pnlEVList" runat="server" CssClass="GoLeft WEV">
    <div style="float:left; width:200px; height:200px; padding:10px;">
        <asp:CheckBox ID="chkEventListBased" runat="server" CssClass="" Text="List Based" />
        <asp:Label ID="lblEventListType" runat="server" Text="List Type" CssClass="WEXFieldMiddle"></asp:Label>
        <asp:DropDownList ID="ddlEventListType" runat="server" CssClass="WEXFieldMiddle H24"></asp:DropDownList>
    </div>
    <div style=" width:240px; height:180px; float:left; padding:10px;">
        <asp:Label ID="Label1" runat="server" Text="White List" style="padding-left:80px; float:left" ></asp:Label>
        <asp:Label ID="Label2" runat="server" Text="Black List" style="padding-left:10px; float:left" ></asp:Label>
        <div class="NewLine"></div>
        <asp:Label ID="Label3" runat="server" Text="Records:" CssClass="GoLeft TextRight W50"></asp:Label>
        <asp:Button ID="btnWhiteListCount" runat="server" CssClass="GoLeft W50" 
            style="width:84px; height:26px; margin-left:2px; margin-right:2px; border-style:none;" onclick="btnWhiteListCount_Click" />
        <asp:Button ID="btnBlackListCount" runat="server" CssClass="GoLeft W50 RevColor" 
            style="width:84px; height:26px; margin-left:2px; margin-right:2px; border-style:none;" onclick="btnBlackListCount_Click" />
<%--        <asp:TextBox ID="txtWhiteListCount" runat="server" CssClass="GoLeft W50" Enabled=false style="width:82px;"></asp:TextBox>
        <asp:TextBox ID="txtBlackListCount" runat="server" CssClass="GoLeft W50" Enabled=false style="width:82px;"></asp:TextBox>
--%>        
        <div class="NewLine"></div>
        <asp:Label ID="Label4" runat="server" Text="List:" CssClass="GoLeft TextRight W50"></asp:Label>
             <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
                ID="btnAddList" runat="server" 
                ImageUrl="~/Images/Achiever/buttonListAdd.png" 
            onclick="btnAddList_Click" />
         <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
                ID="btnClearList" runat="server" 
                ImageUrl="~/Images/Achiever/buttonListClear.png" 
            onclick="btnClearList_Click" />
        <div class="NewLine"></div>
        <asp:Label ID="Label5" runat="server" Text="Players:" CssClass="GoLeft TextRight W50"></asp:Label>
             <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
                ID="btnAddPlayer" runat="server" 
                ImageUrl="~/Images/Achiever/buttonPlayersAdd.png" 
            onclick="btnAddPlayer_Click" />
         <asp:ImageButton style="float:left; padding-top:0px; padding-right:0px; " 
                ID="btnFindPlayer" runat="server" 
                ImageUrl="~/Images/Achiever/buttonPlayersFind.png" 
            onclick="btnFindPlayer_Click" />
    </div>
</asp:Panel>
<asp:Panel ID="pnlEVCriteria" runat="server" CssClass="GoLeft WEV">
<div class="SubHeader RevColor H26"><span class="GoLeft">Add Criteria</span>
    <asp:ImageButton ID="btnAddEVCriteria" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
        onclick="btnAddEVCriteria_Click" /></div>
<asp:GridView ID="grdEVCriteria" runat="server" AutoGenerateColumns="False" 
        EnableModelValidation="True" Width="100%">
    <Columns>
        <asp:BoundField DataField="ID" HeaderText="ID" >
        <HeaderStyle CssClass="HideButton" />
        <ItemStyle CssClass="HideButton" />
        </asp:BoundField>
        <asp:BoundField DataField="CriteriaTypeName" HeaderText="Criteria Type" />
        <asp:BoundField DataField="CriteriaName" HeaderText="Criteria" />
        <asp:BoundField DataField="CriteriaValue" HeaderText="Value" />
        <asp:TemplateField ShowHeader="False">
            <ItemTemplate>
                <asp:ImageButton ID="btnEVCriteriaEdit" runat="server" ImageUrl="~/Images/buttonEdit.png" OnClick="btnEVCriteriaEdit_Click" />
                <asp:ImageButton ID="btnEVCriteriaDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnEVCriteriaDelete_Click" />
            </ItemTemplate>
            <ItemStyle Width="60px" />
        </asp:TemplateField>
    </Columns>
    <HeaderStyle CssClass="RevColor" />
    </asp:GridView>
    <br />
</asp:Panel>
<asp:Panel ID="pnlEVAction" runat="server" CssClass="GoLeft WEV">
<div class="SubHeader RevColor H26"><span class="GoLeft">Add Action</span>
    <asp:ImageButton ID="btnAddEVAction" runat="server" style="float:right; "
                     ImageUrl="~/Images/AddEvent.png" Height="20px" Width="20px" 
        onclick="btnAddEVAction_Click" /></div>
<asp:GridView ID="grdEVAction" runat="server" AutoGenerateColumns="False" 
        EnableModelValidation="True"  Width="100%">
    <Columns>
        <asp:BoundField DataField="ID" HeaderText="ID" >
        <HeaderStyle CssClass="HideButton" />
        <ItemStyle CssClass="HideButton" />
        </asp:BoundField>
        <asp:BoundField DataField="ActionTypeName" HeaderText="Action Type" />
        <asp:BoundField DataField="ActionName" HeaderText="Action" />
        <asp:TemplateField ShowHeader="False">
            <ItemTemplate>
                <asp:ImageButton ID="btnEVActionEdit" runat="server" ImageUrl="~/Images/buttonEdit.png" OnClick="btnEVActionEdit_Click" />
                <asp:ImageButton ID="btnEVActionDelete" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png" OnClick="btnEVActionDelete_Click" />
            </ItemTemplate>
            <ItemStyle Width="60px" />
        </asp:TemplateField>
    </Columns>
    <HeaderStyle CssClass="RevColor" />
    </asp:GridView>
    <br />
</asp:Panel>

</div>

<%--<div class="NewLine"></div>
<asp:HiddenField ID="hidEventID" runat="server" />
<asp:HiddenField ID="hidAchieverID" runat="server" />
<asp:HiddenField ID="hidAVCriteriaID" runat="server" />
<asp:HiddenField ID="hidEVCriteriaID" runat="server" />
<asp:HiddenField ID="hidEVActionID" runat="server" />
<asp:HiddenField ID="hidAVPanel" runat="server" />
<asp:HiddenField ID="hidEVPanel" runat="server" />
<asp:HiddenField ID="hidDebug" runat="server" />
<asp:HiddenField ID="hidAVChanged" runat="server" />
<asp:HiddenField ID="hidReadOnly" runat="server" />

<div class="NewLine"></div>--%>
    <%--<ig:WebDialogWindow ID="wdwAVCriteria" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <uc1:ucAVCriteria ID="ucAVCriteria1" runat="server" OnCriteriaEvent="ucAV_OnCriteria" />
            </Template>
        </ContentPane>
        <Header CaptionText="Add/Edit Achiever Criteria">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwUpload" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
            <div style="padding-left:80px; padding-top:40px; padding-bottom:30px;">
                <asp:FileUpload ID="FileUpload1" runat="server" />
                <asp:RadioButtonList ID="rbWhitelist" runat="server" 
                    RepeatDirection="Horizontal">
                    <asp:ListItem Value="0" Selected="True">Add as Whitelist</asp:ListItem>
                    <asp:ListItem Value="1">Add as Blacklist</asp:ListItem>
                </asp:RadioButtonList>
                    <div class="NewLine H26" style="height:80px;">
                            <div id="dvProgress" style="z-index: 500; display: none; padding-left:100px; padding-top:20px;">
                                <img src="Images/ajax-loader-black.gif" />
                            </div>
                    </div>
                <asp:Button ID="btnUploadAdd" runat="server" OnClientClick="return showProgress();"
                    Text="Save" CssClass="btn small" onclick="btnUploadAdd_Click" />
                <asp:Button ID="btnUploadCancel" runat="server" 
                    Text="Cancel" CssClass="btn small" onclick="btnUploadCancel_Click" />
            </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Add Access List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwAddPlayer" runat="server" Height="300px"
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <div style="padding-left:80px; padding-top:40px; padding-bottom:30px; ">
                        <asp:Label ID="Label25" runat="server" CssClass="WEXFieldLeft" Text="Player ID"></asp:Label>
                        <asp:TextBox ID="txtAddPlayerPlayerID" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>
                        <asp:Panel ID="pnlAddPlayerCriteria" runat="server">
                            <asp:Label ID="Label24" runat="server" Text="Action Criteria Type" CssClass="WEXFieldMiddle"></asp:Label>
                            <asp:DropDownList ID="ddlAddPlayerCriteria" runat="server" 
                                CssClass="WEXFieldMiddle H24" style="width:250px;" 
                                onselectedindexchanged="ddlAddPlayerCriteria_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                            <asp:Label ID="Label26" runat="server" CssClass="WEXFieldLeft" Text="Action Criteria Value"></asp:Label>
                            <asp:DropDownList ID="ddlAddPlayerValue" runat="server" CssClass="WEXFieldMiddle H24" ></asp:DropDownList>
                            <asp:TextBox ID="txtAddPlayerValue" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>
                            <asp:CheckBox ID="chkAddPlayerBlacklist" runat="server" Text="Blacklist" />
                        </asp:Panel>
                        <div class="NewLine"></div>
                        <asp:Label ID="lblAddPlayerMessage" runat="server"></asp:Label>
                        <div class="NewLine"></div>
                        <asp:Image ID="imgAddPlayer" runat="server" />
                        <asp:ImageButton ID="btnAddPlayerSave" runat="server" 
                            ImageUrl="~/Images/Achiever/buttonAddPlayer.png" 
                            onclick="btnAddPlayerSave_Click"  />
                        <asp:ImageButton ID="btnAddPlayerCancel" runat="server" style="margin-bottom:2px;"
                            ImageUrl="~/Images/Achiever/buttonCancel.png" 
                            onclick="btnAddPlayerCancel_Click"   />
                    </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Add Players to Invitation List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwFindPlayer" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <div style="padding-left:80px; padding-top:40px; padding-bottom:30px; ">
                        <asp:Label ID="Label27" runat="server" CssClass="WEXFieldLeft" Text="Player ID"></asp:Label>
                        <asp:TextBox ID="txtFindPlayerPlayerID" runat="server" CssClass="WEXFieldMiddle H20"></asp:TextBox>
                        <div class="NewLine H26" style="height:100px;"></div>
                        <asp:Label ID="lblFindPlayerMessage" runat="server"></asp:Label>
                        <asp:ImageButton ID="btnFindPlayerSave" runat="server" 
                            ImageUrl="~/Images/Achiever/buttonFindPlayer.png" 
                            onclick="btnFindPlayerSave_Click"  />
                        <asp:ImageButton ID="btnFindPlayerCancel" runat="server" 
                            ImageUrl="~/Images/Achiever/buttonCancel.png" 
                            onclick="btnFindPlayerCancel_Click"   />
                </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Find Players in Invitation List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwFindPlayerList" runat="server" Height="500px" 
        InitialLocation="Centered" Modal="True" Width="800px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <asp:Label ID="Label35" runat="server" CssClass="WEXFieldLeft GoRight" Text="Blacklist" style="width:100px"></asp:Label>
                <asp:Label ID="Label36" runat="server" CssClass="WEXFieldLeft GoRight" Text="Whitelist" style="width:100px"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtFindPlayerBlacklist" runat="server" CssClass="WEXFieldMiddle H20 GoRight RevColor" style="width:100px" Enabled="False"></asp:TextBox>
                <asp:TextBox ID="txtFindPlayerWhitelist" runat="server" CssClass="WEXFieldMiddle H20 GoRight" style="width:100px" Enabled="False"></asp:TextBox>
                <div class="NewLine"></div>

                <ig:WebDataGrid ID="wdgList" runat="server" Height="400px" Width="99%" 
                    AutoGenerateColumns="False">
                    <Columns>
                        <ig:BoundDataField DataFieldName="EventName" Key="EventName">
                            <Header Text="Event Name" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                            <Header Text="Player ID" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CriteriaName" Key="CriteriaName">
                            <Header Text="Criteria Type" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CriteriaValue" Key="CriteriaValue">
                            <Header Text="Value" />
                        </ig:BoundDataField>                
                        <ig:BoundDataField DataFieldName="RunID" Key="RunID">
                            <Header Text="Run ID" />
                        </ig:BoundDataField>                
                        <ig:BoundDataField DataFieldName="BlackListed" Key="BlackListed">
                            <Header Text="BlackList" />
                        </ig:BoundDataField>            
                    </Columns>
                    <Behaviors>
                        <ig:Filtering>
                        </ig:Filtering>
                    </Behaviors>
                </ig:WebDataGrid>

            </Template>
        </ContentPane>
        <Header CaptionText="Browser List">
            <CloseBox Visible="True">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwBrowserList" runat="server" Height="500px" 
        InitialLocation="Centered" Modal="True" Width="800px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <asp:Label ID="Label34" runat="server" CssClass="WEXFieldLeft GoRight" Text="Blacklist" style="width:100px"></asp:Label>
                <asp:Label ID="Label33" runat="server" CssClass="WEXFieldLeft GoRight" Text="Whitelist" style="width:100px"></asp:Label>
                <div class="NewLine"></div>
                <asp:TextBox ID="txtBrowserBlacklist" runat="server" CssClass="WEXFieldMiddle H20 GoRight RevColor" style="width:100px" Enabled="False"></asp:TextBox>
                <asp:TextBox ID="txtBrowserWhitelist" runat="server" CssClass="WEXFieldMiddle H20 GoRight" style="width:100px" Enabled="False"></asp:TextBox>
                <div class="NewLine"></div>
                <ig:WebDataGrid ID="wdgBrowserList" runat="server" Height="400px" Width="99%" 
                    AutoGenerateColumns="False" DataSourceID="odsList">
                    <Columns>
                        <ig:BoundDataField DataFieldName="EventName" Key="EventName">
                            <Header Text="Event Name" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                            <Header Text="Player ID" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CriteriaName" Key="CriteriaName">
                            <Header Text="Criteria Type" />
                        </ig:BoundDataField>
                        <ig:BoundDataField DataFieldName="CriteriaValue" Key="CriteriaValue">
                            <Header Text="Value" />
                        </ig:BoundDataField>                
                        <ig:BoundDataField DataFieldName="RunID" Key="RunID" Width="50">
                            <Header Text="Run ID" />
                        </ig:BoundDataField>                
                        <ig:BoundDataField DataFieldName="BlackListed" Key="BlackListed" Width="50">
                            <Header Text="BlackList" />
                        </ig:BoundDataField>            
                    </Columns>
                    <Behaviors>
                        <ig:Filtering>
                        </ig:Filtering>
                        <ig:Paging PageSize="20" QuickPages="5">
                        </ig:Paging>
                    </Behaviors>
                </ig:WebDataGrid>

            </Template>
        </ContentPane>
        <Header CaptionText="Browser List">
            <CloseBox Visible="True">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <asp:ObjectDataSource ID="odsList" runat="server" 
        SelectMethod="GetInvitedPlayers" TypeName="ATI.Loyalty.Rewards.DAL.AchieverDAL" 
        EnablePaging="True" MaximumRowsParameterName="maxRows" 
        SelectCountMethod="GetInvitedPlayersCount" 
        StartRowIndexParameterName="startRows">
        <SelectParameters>
            <asp:SessionParameter DefaultValue="0" Name="EventID" SessionField="EventID" Type="Int64" />
            <asp:SessionParameter DefaultValue="false" Name="Blacklist" 
                SessionField="BlackList" Type="Boolean" />
        </SelectParameters>
    </asp:ObjectDataSource>

    <ig:WebDialogWindow ID="wdwClear" runat="server" Height="300px"  
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
            <div style="padding-left:80px; padding-top:40px; padding-bottom:30px; ">
                <asp:Label ID="Label6" runat="server" Text="Are you sure you want to clear the invitation list?"></asp:Label>
                <div class="NewLine H26" style="height:100px;"></div>
                <asp:Button ID="btnClearYes" runat="server" style="margin-left:20px;"
                    Text="Save" CssClass="btn small" onclick="btnClearYes_Click"  />
                <asp:Button ID="btnClearCancel" runat="server" style="margin-left:10px;"
                    Text="Clear" CssClass="btn small" onclick="btnClearCancel_Click"  />
            </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Clear Invitation List">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwEVCriteria" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
                <uc1:ucAVCriteria ID="ucEVCriteria1" runat="server" OnCriteriaEvent="ucEV_OnCriteria" />
            </Template>
        </ContentPane>
        <Header CaptionText="Add/Edit Event Criteria">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwAction" runat="server" Width="500" Height="360px" 
            Modal="True" InitialLocation="Centered" WindowState="Hidden">
        <ContentPane>
            <Template>
              <div style="padding-left:10px; padding-top:10px; padding-bottom:10px; float:left; width:200px; height:120px;">
                <asp:Label ID="lblActionType" runat="server" Text="Action Type" CssClass="WEXFieldMiddle"></asp:Label>
                <asp:DropDownList ID="ddlActionType" runat="server" CssClass="WEXFieldLeft H24" AutoPostBack="True" onselectedindexchanged="ddlActionType_SelectedIndexChanged" ></asp:DropDownList>
                <asp:Label ID="lblAction" runat="server" Text="Action" CssClass="WEXFieldLeft"></asp:Label>
                <asp:DropDownList ID="ddlAction" runat="server" CssClass="WEXFieldLeft H24" ></asp:DropDownList>
                <asp:Label ID="lblActionTemplate" runat="server" Text="Template" CssClass="WEXFieldMiddle"></asp:Label>
                <asp:DropDownList ID="ddlActionTemplate" runat="server" CssClass="WEXFieldLeft H24" ></asp:DropDownList>
              </div>
              <div style="padding-left:10px; padding-top:10px; padding-bottom:10px; float:left; width:260px; height:220px;">
                <asp:Panel ID="pnlPrize" runat="server">
                <asp:CheckBox ID="chkPrintForm" runat="server" Text="Print Form" />
                <div class="NewLine"></div>
                <asp:Label ID="Label7" runat="server" CssClass="WEXFieldLeft" style="padding-left:80px;" Text="Redemption Message"></asp:Label>
                <div class="NewLine"></div>
                <asp:Label ID="Label8" runat="server" CssClass="GoLeft TextRight" Text="Prize<br/>Redeemed"></asp:Label>
                <asp:TextBox ID="txtRedeemed" runat="server" CssClass="GoLeft WEXFieldLeft " Rows="3" TextMode="MultiLine"></asp:TextBox>
                <div class="NewLine"></div>
                <asp:Label ID="Label9" runat="server" CssClass="GoLeft TextRight" Text="Prize Not<br/>Redeemed"></asp:Label>
                <asp:TextBox ID="txtNotRedeemed" runat="server" CssClass="GoLeft WEXFieldLeft " TextMode="MultiLine" Rows="3"></asp:TextBox>
                </asp:Panel>
              </div>
              <div class="NewLine H10"></div>
                <asp:Button ID="btnActionSave" runat="server"  style="margin-left:140px;"
                    Text="Save" CssClass="btn small" onclick="btnActionSave_Click"  />
                <asp:Button ID="btnActionCancel" runat="server"  style="margin-left:40px;"
                    Text="Cancel" CssClass="btn small" onclick="btnActionCancel_Click"  />
            </Template>
        </ContentPane>
        <Header CaptionText="Add/Edit Action">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwPOPMessage" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
            <div style="margin-left:60px; padding-top:40px; padding-bottom:30px; ">
                <asp:Label ID="lblPOPMessgae" runat="server" Text=""></asp:Label>
                <div class="NewLine H26" style="height:100px;"></div>
                <asp:Button ID="btnPOPOK" runat="server" style="margin-left:100px;"
                    Text="Close" CssClass="btn small" onclick="btnPOPOK_Click"  />
            </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Alert Message">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>
    <ig:WebDialogWindow ID="wdwPOPSave" runat="server" Height="300px" 
        InitialLocation="Centered" Modal="True" Width="400px" WindowState="Hidden">
        <ContentPane>
            <Template>
            <div style="padding-left:60px; padding-top:40px; padding-bottom:30px; ">
                <asp:Label ID="lblPOPSaveMessage" runat="server" Text="Do you want to save the changes?"></asp:Label>
                <div class="NewLine H26" style="height:100px;"></div>
                <asp:Button ID="btnPOPSaveYes" runat="server" style="margin-left:40px;"
                    Text="Yes" CssClass="btn small" onclick="btnPOPSaveYes_Click" />
                <asp:Button ID="btnPOPSaveNo" runat="server" style="margin-left:20px;"
                    Text="Close" CssClass="btn small" onclick="btnPOPSaveNo_Click"  />
            </div>
            </Template>
        </ContentPane>
        <Header CaptionText="Confirm Saving">
            <CloseBox Visible="False">
            </CloseBox>
        </Header>
    </ig:WebDialogWindow>--%>


    
<%--</asp:Content>--%>