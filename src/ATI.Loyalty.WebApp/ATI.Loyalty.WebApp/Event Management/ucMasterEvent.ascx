<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucMasterEvent.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucMasterEvent" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<script type="text/javascript">
    function SetMasterEventStartDate(sender, args) {
        var dt = args.get_dates()[0];
        document.getElementById("<%=txtMasterEventStartDate.ClientID %>").focus();

        document.getElementById("<%=txtMasterEventStartDate.ClientID %>").value = dt.format("MM/dd/yyyy");
        document.getElementById("<%=CalendarViewMasterEventStartDate.ClientID %>").style.display = 'none';
        CheckDate();
    }

    function SetMasterEventEndDate(sender, args) {
        var dt = args.get_dates()[0];
        document.getElementById("<%=txtMasterEventEndDate.ClientID %>").focus();

        document.getElementById("<%=txtMasterEventEndDate.ClientID %>").value = dt.format("MM/dd/yyyy");
        document.getElementById("<%=CalendarViewMasterEventEndDate.ClientID %>").style.display = 'none';
        CheckDate();
    }

    function AskMasterEventStartDate() {
        if (document.getElementById("<%=CalendarViewMasterEventStartDate.ClientID %>").style.display == 'block') {
           document.getElementById("<%=CalendarViewMasterEventStartDate.ClientID %>").style.display = 'none';
            }
            else if (document.getElementById("<%=CalendarViewMasterEventStartDate.ClientID %>").style.display == 'none') {
                document.getElementById("<%=CalendarViewMasterEventStartDate.ClientID %>").style.display = 'block';
            }
    }

    function AskMasterEventEndDate() {
        if (document.getElementById("<%=CalendarViewMasterEventEndDate.ClientID %>").style.display == 'block') {
            document.getElementById("<%=CalendarViewMasterEventEndDate.ClientID %>").style.display = 'none';
        }
        else if (document.getElementById("<%=CalendarViewMasterEventEndDate.ClientID %>").style.display == 'none') {
            document.getElementById("<%=CalendarViewMasterEventEndDate.ClientID %>").style.display = 'block';
        }
}

function CheckDate() {
    var objFromDate = document.getElementById("<%=txtMasterEventStartDate.ClientID %>").value;
        var objToDate = document.getElementById("<%=txtMasterEventEndDate.ClientID %>").value;

        if (objFromDate.trim() != "" && objToDate.trim() != "") {
            var date1 = new Date(objFromDate);
            var date2 = new Date(objToDate);

            if (date1 > date2) {
                alert("Start date should be less than End Date");
                document.getElementById("<%=txtMasterEventEndDate.ClientID%>").value = "";
                 return false;
             }
         }
         return true;
     }
</script>
<div style="width: 80%">
    <div>
        <div class="GoLeft" style="width: 45%; padding-top: 2px;">
            <asp:Label ID="lblEventName" runat="server" Text="Master Event Name"></asp:Label>
            <asp:TextBox ID="txtEventName" Width="100%" TextMode="SingleLine" runat="server"
                CssClass="GoLeft W150"></asp:TextBox>
            <div class="GoLeft">
                <div class="GoLeft" style="width: 45%;">
                    <asp:Label ID="lblStartDate" runat="server" Text="Start Date" CssClass="GoLeft" Style="width: 330px;"></asp:Label>
                    <asp:TextBox ID="txtMasterEventStartDate" Style="width: 80%;" runat="server" onkeypress="return false;"></asp:TextBox>
                    <img id="imgStartDate" runat="server" onclick="javascript:AskMasterEventStartDate();" src="~/Images/calendar_icon.png"
                        style="width: 20px; height: 20px; vertical-align: top;" />
                    <ig:WebMonthCalendar ID="CalendarViewMasterEventStartDate" runat="server" ChangeMonthToDateClicked="true"
                        CssClass="calendar displayNone" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                        StyleSetName="Default" swidth="100px" Style="z-index: 10000; position: absolute;">
                        <ClientEvents SelectionChanged="SetMasterEventStartDate" />
                    </ig:WebMonthCalendar>
                </div>
                <div class="GoLeft" style="width: 45%;">
                    <asp:UpdatePanel ID="upPnlEndDate" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                        <ContentTemplate>
                            <asp:Label ID="lblEndDate" runat="server" Text="End Date" CssClass="GoLeft" Style="width: 330px;"></asp:Label>
                            <asp:TextBox ID="txtMasterEventEndDate" Style="width: 80%" class="SepecificPnlTextBox" onkeypress="return false;"
                                runat="server" AutoPostBack="true"></asp:TextBox>
                            <img id="imgEndDate" runat="server" onclick="javascript:AskMasterEventEndDate();" src="~/Images/calendar_icon.png"
                                style="width: 20px; height: 20px; vertical-align: top;" />
                            <ig:WebMonthCalendar ID="CalendarViewMasterEventEndDate" runat="server" ChangeMonthToDateClicked="true"
                                CssClass="calendar displayNone" EnableMonthDropDown="True" EnableWeekNumbers="true" EnableYearDropDown="True"
                                StyleSetName="Default" swidth="100px" Style="z-index: 10000; position: absolute;">
                                <ClientEvents SelectionChanged="SetMasterEventEndDate" />
                            </ig:WebMonthCalendar>
                        </ContentTemplate>
                        <Triggers>
                        </Triggers>
                    </asp:UpdatePanel>
                </div>
            </div>
            <asp:Label ID="lblEventDesc" runat="server" Text="Description" CssClass="GoLeft"></asp:Label>
            <asp:TextBox ID="txtEventDesc" TextMode="MultiLine" runat="server" CssClass="GoLeft"
                Height="20%" Width="280px"></asp:TextBox>
        </div>
        <div class="GoRight" style="width: 50%; padding-left: 5%">
            <table>
                <tr>
                    <td style="width: 50%;">
                        <asp:Label ID="lblMasterEventCode" runat="server" Text="Master Event Code"></asp:Label>
                        <asp:TextBox ID="txtMasterEventCode" runat="server"></asp:TextBox>
                    </td>
                    <td style="width: 50%;">
                        <asp:Label ID="lblDdlStatus" runat="server" Text="Status"></asp:Label>
                        <asp:DropDownList ID="ddlStatus" Width="80%" runat="server">
                            <asp:ListItem Selected="True" Value="0">New</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td style="width: 30%;">Offer Level
                                                    <asp:RadioButton ID="rdMasterEvent" runat="server" Text="Master Event" TextAlign="Right"
                                                        GroupName="MasterEvent" Width="100%" />
                        <asp:RadioButton ID="rdEventSchedule" runat="server" Text="Event Schedule" TextAlign="Right"
                            GroupName="MasterEvent" Width="100%" />
                        <asp:RadioButton ID="rdBlock" runat="server" Text="Block" TextAlign="Right" GroupName="MasterEvent"
                            Width="100%" />
                    </td>
                    <td>
                        <asp:Label Text="Offer" runat="server"></asp:Label>
                        <br />
                        <asp:TextBox ID="txtRdMasterEvent" runat="server" Width="70px"> </asp:TextBox>
                        <asp:Button ID="btnAddOffer" BorderStyle="None"
                            Height="22px" CssClass="btn" runat="server" Text="Add/Change" OnClick="btnAddOffer_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
</div>
<div id="divHiraricalGrid" runat="server">
    <ig:WebHierarchicalDataGrid ID="whdgEventScheduleGrid" runat="server" Width="100%"
        InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False" EnableAjax="false"
        DataKeyFields="BlockID" Key="BlockID">
        <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
            SlideOpenDuration="300" />
        <Columns>
            <ig:BoundDataField Key="BlockID" Hidden="true" DataFieldName="BlockID">
                <Header Text="Block ID"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="MasterEventId" Hidden="true" DataFieldName="MasterEventId">
                <Header Text="Master Event Id"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="EventName" Width="100px" DataFieldName="EventName">
                <Header Text="Event Name"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="EventType" DataFieldName="EventType">
                <Header Text="Event Type"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="Property" Width="70px" DataFieldName="Property">
                <Header Text="Property"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="StartDateTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}"
                DataFieldName="StartDateTime">
                <Header Text="Start Date/Time"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="EndDateTime" DataFormatString="{0:MM/dd/yyyy h:mm tt}" DataFieldName="EndDateTime">
                <Header Text="End Date/Time"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="Recur" Width="50px" DataFieldName="Recur">
                <Header Text="Recur?"></Header>
            </ig:BoundDataField>
            <ig:BoundDataField Key="Status" Width="70px" DataFieldName="Status">
                <Header Text="Status"></Header>
            </ig:BoundDataField>
            <ig:TemplateDataField Key="EditItem" Width="40px">
                <ItemTemplate>
                    <asp:ImageButton ID="imgbtnAddSchedule" runat="server" AlternateText="Add"
                        ImageUrl="~/Images/buttonAdd.png" OnClick="imgbtnAddSchedule_Click" />
                    <asp:HiddenField runat="server" ID="hdnParent" Value='<%# Eval("MasterEventId") %>' />
                </ItemTemplate>
            </ig:TemplateDataField>
        </Columns>
        <Bands>
            <ig:Band DataKeyFields="BlockID" Key="BlockID" DataMember="BlockTable" AutoGenerateColumns="false">
                <Columns>
                    <ig:BoundDataField DataFieldName="BlockID" Hidden="true" Key="BlockID">
                        <Header Text="Block ID"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="BlockName" DataFieldName="BlockName">
                        <Header Text="Block Name"></Header>
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="BlockCount" DataFieldName="BlockCount" Hidden="false">
                        <Header Text="Block Count" />
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="BlockOverage" DataFieldName="BlockOverage" Hidden="false">
                        <Header Text="Block Overage" />
                    </ig:BoundDataField>
                    <ig:BoundDataField Key="Offer" DataFieldName="Offer" Hidden="false">
                        <Header Text="Offer" />
                    </ig:BoundDataField>
                    <ig:TemplateDataField Key="EditChild">
                        <ItemTemplate>
                            <asp:HiddenField runat="server" ID="hdnChild" Value='<%# Eval("BlockID") %>' />
                            <asp:ImageButton ID="ImageButton1" runat="server" AlternateText="Delete" OnClientClick="DeleteChildRow(); return false;"
                                ImageUrl="~/Images/delete_icon.png" />
                        </ItemTemplate>
                    </ig:TemplateDataField>
                </Columns>
            </ig:Band>
        </Bands>
        <Behaviors>
            <ig:Selection RowSelectType="Single" CellClickAction="Row">
                <SelectionClientEvents RowSelectionChanged="WebHierarchicalDataGrid1_Selection_RowSelectionChanging" />
                <AutoPostBackFlags RowSelectionChanged="True" />
            </ig:Selection>
            <ig:Paging PageSize="20">
            </ig:Paging>
            <ig:Sorting>
            </ig:Sorting>
            <ig:Filtering>
                <ColumnFilters>
                </ColumnFilters>
            </ig:Filtering>
        </Behaviors>
    </ig:WebHierarchicalDataGrid>

    <script type="text/javascript" language="javascript">
       
        function WebHierarchicalDataGrid1_ContainerGrid_Initialize(sender, eventArgs) {

        }

        var grdCell; // global variable for the edited cell
        var count = 0; // counter

        function WebHierarchicalDataGrid1_Selection_RowSelectionChanging(sender, eventArgs) {
            var editing = sender.get_behaviors().get_editingCore();
            editing.commit();
        }
    </script>
</div>
<div style="clear: both">
    <asp:HiddenField runat="server" ID="hdnMasterEventId" />
    <asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>
</div>
<div>
    <asp:Panel ID="Panel1" runat="server" CssClass="NewLine">
        <div class="GoLeft">
            <asp:Button ID="btnEventPhotos" runat="server" CssClass="btn small" Text="Event Photos"
                OnClick="btnEventPhotos_Click" />
        </div>
        <div class="GoRight">
            <asp:Button ID="btnAddSchedule" runat="server" CssClass="btn small" Text="Add Schedule" OnClick="btnAddSchedule_Click" />
            <asp:Button ID="btnCancel" runat="server" CssClass="btn small"
                Text="Cancel" />
            <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save" OnClick="btnSave_Click" />
        </div>
    </asp:Panel>
</div>
<div class="ig-EventPhotos" id="divEventPhotos">
    <div class="ig-EventPhotos">
        <ig:WebDialogWindow ID="wdwEventPhotos" runat="server" Modal="True" WindowState="Hidden"
            InitialLocation="Centered">
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlEventPhotos" runat="server">
                        <asp:Panel ID="pnlOfferTypes" runat="server" CssClass="WFullT" Style="margin-bottom: 10px;">
                            <asp:Panel ID="pnlEvent" runat="server" CssClass="GoLeft W200 " DefaultButton="btnApplyFilter">
                                <div class="SubHeader RevColor H26">
                                    <span class="GoLeft">Event Photo</span>
                                    <asp:UpdatePanel ID="upPnlAddPhoto" runat="server">
                                        <ContentTemplate>
                                            <asp:ImageButton ID="btnAddPhoto" runat="server" AlternateText="Add" CssClass="GoRight"
                                                ImageUrl="~/Images/AddEvent.png" ToolTip="Add Tier Commission" OnClick="btnAddPhoto_Click" />
                                        </ContentTemplate>
                                        <Triggers>
                                            <asp:AsyncPostBackTrigger ControlID="btnAddPhoto" />
                                        </Triggers>
                                    </asp:UpdatePanel>
                                </div>
                                <div class="RevColor" style="padding: 5px;">
                                    <asp:TextBox ID="txtFilter" runat="server" CssClass="W200" Style="width: 160px;"></asp:TextBox>
                                    <asp:ImageButton ID="btnApplyFilter" runat="server" AlternateText="Apply Filter"
                                        ToolTip="Apply Filter" ImageUrl="~/Images/icon-filter.png" Style="margin-left: 5px;"
                                        OnClick="btnApplyFilter_Click" />
                                </div>
                                <asp:ListBox ID="lstType" runat="server" CssClass="W200" Width="200px" AutoPostBack="True"
                                    Style="height: 200px; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>
                                <div class="RevColor" style="padding: 5px;">
                                    <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;"
                                        OnClick="btnActive_Click">Active</asp:LinkButton>|
                                            <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                                                OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
                                            <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                                                OnClick="btnAll_Click">All</asp:LinkButton>
                                </div>
                                <asp:HiddenField ID="hidActiveFilter" runat="server" />
                                <asp:HiddenField ID="hdnLetterTemplateId" runat="server" />
                            </asp:Panel>
                            <asp:UpdatePanel ID="uppnlPhotoDetails" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:Panel ID="pnlEventPhotoseDetail" runat="server" CssClass="GoLeft">
                                        <div class="SubHeader RevColor" style="height: 20px;">
                                            <span class="GoLeft">Event Photo Details</span> <span></span>
                                        </div>
                                        <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                            <div style="margin-left: 2%;">
                                                <table style="margin-top: 15px;">
                                                    <tr>
                                                        <td valign="top" style="padding-bottom: 10px;">
                                                            <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtName" runat="server" CssClass="W200" MaxLength="30" Width="200px"></asp:TextBox>
                                                        </td>
                                                        <td style="padding-left: 20px; padding-bottom: 10px;">
                                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" style="padding-bottom: 10px;">
                                                            <asp:Label ID="lblDescription" runat="server" Text="Description:"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtDescription" runat="server" Width="200px" Height="70px" TextMode="MultiLine"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" style="padding-bottom: 10px;">
                                                            <asp:Label ID="lblUploadFile" runat="server" Text="Upload File:"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:FileUpload ID="flUpload" Width="200px" runat="server" onchange="ShowImagePreview(this);" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td valign="top" style="padding-bottom: 10px;"></td>
                                                        <td>File in Use [<asp:Label ID="lblfileName" Text="File Name" runat="server"></asp:Label>]
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblPreview" runat="server" Text="Preview"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Image runat="server" ID="ImagePreview" Height="164px" Width="190px" />
                                                        </td>
                                                        <td>
                                                            <asp:Button ID="btnOpenFile" runat="server" Visible="true" Text="Open File" CssClass="btn small " />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <asp:Panel ID="Panel2" runat="server" CssClass="NewLine">
                                                        <div class="GoRight">
                                                            <br />
                                                            <asp:Button ID="btnPhotosCancel" runat="server" Text="Cancel" OnClick="btnPhotosCancel_Click"
                                                                CssClass="btn small " />
                                                            <asp:Button ID="btnPhotosSave" runat="server" Visible="true" Text="Save" OnClick="btnPhotosSave_Click"
                                                                CssClass=" btn small" />
                                                        </div>
                                                    </asp:Panel>
                                                </ContentTemplate>
                                                <Triggers>
                                                    <asp:PostBackTrigger ControlID="btnPhotosSave" />
                                                </Triggers>
                                            </asp:UpdatePanel>
                                            <div class="NewLine H10">
                                            </div>
                                            <asp:Label ID="lblErrorMsg" runat="server" CssClass="GoLeft error"></asp:Label>
                                            <asp:HiddenField runat="server" ID="hdnPhotoId" />
                                        </asp:Panel>
                                    </asp:Panel>
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnAddPhoto" />
                                    <asp:PostBackTrigger ControlID="btnPhotosCancel" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </asp:Panel>
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="Event Photos" BackColor="#001F5F">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </div>
</div>
