<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    CodeBehind="EVTManageEventsEdit.aspx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.EVTManageEventsEdit" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<%@ Register Src="~/Event Management/ucManageEventTabs.ascx" TagPrefix="uc1" TagName="ucManageEventTabs" %>
<%@ Register Src="~/Event Management/ucEventOfferSearch.ascx" TagPrefix="uc1" TagName="ucEventOfferSearch" %>
<%@ Register Src="~/Event Management/ucEventBlock.ascx" TagPrefix="uc1" TagName="ucEventBlock" %>
<%@ Register Src="~/Event Management/ucViewEventScheduleSeries.ascx" TagPrefix="uc1" TagName="ucViewEventScheduleSeries" %>

<asp:Content ID="DashBoardContent" ContentPlaceHolderID="head" runat="server">
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            ValidateAddOffer();

            $('#basicScheduletime .date').datepicker({
                'format': 'm/d/yyyy',
                'autoclose': true
            });
        });

        function PopDateCalendar(forPeriod) {
            if (forPeriod == 'START') {
                if (document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventStartDate').style.display == 'block') {
                    document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventStartDate').style.display = 'none';
                } else {
                    document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventStartDate').style.display = 'block';
                }
            } else {
                if (document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventEndDate').style.display == 'block') {
                    document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventEndDate').style.display = 'none';
                } else {
                    document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventEndDate').style.display = 'block';
                }
            }
        }

        function SetDate(sender, args) {
            var vardate = new String(args.get_dates()[0]);
            var Dt = args.get_dates()[0];
            if (sender._id == 'ctl00_ContentPlaceHolder1_CalendarViewMasterEventStartDate') {
                document.getElementById('ctl00_ContentPlaceHolder1_txtMasterEventStartDate').focus();
                document.getElementById('ctl00_ContentPlaceHolder1_txtMasterEventStartDate').value = Dt.format("MM/dd/yyyy");
                document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventStartDate').style.display = 'none';
            }
            if (sender._id == 'ctl00_ContentPlaceHolder1_CalendarViewMasterEventEndDate') {
                document.getElementById('ctl00_ContentPlaceHolder1_txtMasterEventEndDate').focus();
                document.getElementById('ctl00_ContentPlaceHolder1_txtMasterEventEndDate').value = Dt.format("MM/dd/yyyy");
                document.getElementById('ctl00_ContentPlaceHolder1_CalendarViewMasterEventEndDate').style.display = 'none';
            }

            CheckDate();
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
        }

        function ValidateAddOffer() {
            var masterEvent = document.getElementById("<%=rdMasterEvent.ClientID %>").checked;
            var masterEventStatus = document.getElementById("<%=ddlStatus.ClientID %>").value;
            if (masterEvent == true && masterEventStatus!="2") {
                document.getElementById("<%=btnAddOffer.ClientID %>").disabled = false;
            }
            else
            {
                document.getElementById("<%=btnAddOffer.ClientID %>").disabled = true;
            }
        }

        function LaunchEventManagePopUp(title) {
            $("#divEventBlockPopup .modal-title").html(title);
            $("#divEventBlockPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function OfferSearchPopUp(title) {
            $("#divOfferSearchPopup .modal-title").html(title);
            $("#divOfferSearchPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function HideModelPopUp(divId) {
            parent.hideModalPopup(divId);
        }
    </script>

    <style type="text/css">
        #divEventBlockPopup .modal-dialog {
            max-width: 800px;
        }
    </style>

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <uc1:ucManageEventTabs runat="server" ID="ucManageEventTabs" />
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">
                        <asp:Label runat="server" ID="lblHeader" Text="Master Event - New"></asp:Label></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row">
                                        <div class="form-group col-3 col-md-3">
                                            <asp:Label ID="lblEventName" runat="server" Text="<%$Resources:lblEventNameTxt %>"></asp:Label>
                                            <asp:TextBox ID="txtEventName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>

                                        <div class="form-group col-3 col-md-3">
                                            <span>Start Date</span>
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtMasterEventStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="form-group col-3 col-md-3">
                                            <asp:Label ID="lblMasterEventCode" runat="server" Text="<%$Resources:lblMasterEventCodeTxt %>"></asp:Label>
                                            <asp:TextBox ID="txtMasterEventCode" Enabled="false" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>

                                        <div class="form-group col-3 col-md-3">
                                            <asp:Label ID="lblDdlStatus" runat="server" Text="<%$Resources:lblDdlStatusTxt %>"></asp:Label>
                                            <asp:DropDownList ID="ddlStatus" CssClass="form-control form-control-sm" runat="server">
                                                <asp:ListItem Selected="True" Value="0">New</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-3 col-md-3">
                                            <asp:Label ID="lblEventDesc" runat="server" Text="<%$Resources:lblEventDescTxt %>"></asp:Label>
                                            <asp:TextBox ID="txtEventDesc" TextMode="MultiLine" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                        </div>

                                        <div class="form-group col-3 col-md-3">
                                            <span>End Date</span><span style="color: red;">*</span>
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtMasterEventEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate" onblur="javascript:SetEndTime(this.value)" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="form-group col-2 col-md-2">
                                            <span class="text-bold">Offer Level</span>
                                            <div class="form-check">
                                                <asp:RadioButton ID="rdMasterEvent" onclick="ValidateAddOffer()" runat="server" Text="<%$Resources:rdMasterEventTxt %>" GroupName="MasterEvent" />
                                            </div>
                                            <div class="form-check">
                                                <asp:RadioButton ID="rdEventSchedule" onclick="ValidateAddOffer()" runat="server" Text="<%$Resources:rdEventScheduleTxt %>" GroupName="MasterEvent" />
                                            </div>
                                        </div>

                                        <div class="form-group col-1 col-md-1 mt-3">
                                            <div class="form-check">
                                                <asp:RadioButton ID="rdBlock" onclick="ValidateAddOffer()" runat="server" Text="<%$Resources:rdBlockTxt %>" GroupName="MasterEvent" />
                                            </div>
                                            <div class="form-check">
                                                <asp:RadioButton ID="rdNone" onclick="ValidateAddOffer()" runat="server" Text="<%$Resources:rdNoneTxt %>" GroupName="MasterEvent" Checked="true" />
                                            </div>
                                        </div>

                                        <div class="form-group col-2 col-md-2">
                                            <asp:Label ID="Label1" Text="Offer" runat="server"></asp:Label>
                                            <asp:TextBox ID="txtRdMasterEvent" runat="server" CssClass="form-control form-control-sm" ReadOnly="true" Enabled="false"> </asp:TextBox>
                                        </div>

                                        <div class="form-group col-1 col-md-1 mt-3 pt-1">
                                            <asp:Button ID="btnAddOffer" BorderStyle="None" CssClass="btn btn-sm btn-secondary" runat="server"
                                                Text="<%$Resources:btnAddOfferTxt %>" Enabled="false" OnClick="btnAddOffer_Click" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12">
                                            <div id="divHiraricalGrid" runat="server">
                                                <ig:WebHierarchicalDataGrid ID="whdgEventScheduleGrid" runat="server" Width="100%"
                                                    Height="345px" InitialDataBindDepth="-1" AutoGenerateBands="False" AutoGenerateColumns="False"
                                                    EnableAjax="false" DataKeyFields="EventScheduleID" Key="EventScheduleID" OnCellSelectionChanged="whdgEventScheduleGrid_CellSelectionChanged">
                                                    <ExpandCollapseAnimation SlideCloseDirection="Auto" SlideCloseDuration="300" SlideOpenDirection="Auto"
                                                        SlideOpenDuration="300" />
                                                    <Columns>
                                                        <ig:BoundDataField Key="EventID" Hidden="true" DataFieldName="EventID">
                                                            <Header Text="EventID"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="EventName" DataFieldName="EventName" CssClass="linkcolor">
                                                            <Header Text="Event Name"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="EventType" DataFieldName="EventType">
                                                            <Header Text="Event Type"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField Key="PropertyName" Width="70px" DataFieldName="PropertyName">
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
                                                        <ig:BoundDataField Key="EventStatus" Width="70px" DataFieldName="EventStatus">
                                                            <Header Text="Status"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:TemplateDataField Key="EditItem" Width="40px">
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="imgbtnAddEventBlock" runat="server" AlternateText="Add Block"
                                                                    ToolTip="Add Block" CommandArgument='<%# Eval("EventID") + "|" + Eval("EventScheduleID") %>' OnCommand="imgbtnAddEventBlock_OnCommand"
                                                                    ImageUrl="~/Images/buttonAdd.png" />
                                                                <asp:HiddenField ID="hdnEventScheduleID" runat="server" Value='<%# Eval("EventScheduleID")%>' />
                                                                <asp:HiddenField ID="hdnRecur" runat="server" Value='<%# Eval("Recur")%>' />
                                                                <asp:HiddenField ID="hdnEvenID" runat="server" Value='<%# Eval("EventID")%>' />
                                                            </ItemTemplate>
                                                        </ig:TemplateDataField>
                                                    </Columns>
                                                    <EmptyRowsTemplate>
                                                        <span>No Data Found</span>
                                                    </EmptyRowsTemplate>
                                                    <Bands>
                                                        <ig:Band DataMember="Table2" AutoGenerateColumns="false" DataKeyFields="EventBlockID"
                                                            Key="EventBlockID">
                                                            <Columns>
                                                                <ig:TemplateDataField Key="BlockName">
                                                                    <ItemTemplate>
                                                                        <%--<asp:LinkButton runat="server" ID="lnkBlockName" CommandArgument='<%# Eval("EventBlockID") %>' Text='<%# Eval("BlockName") %>' OnCommand="lnkBlockName_Command"></asp:LinkButton>--%>
                                                                        <%# Eval("BlockName") %>
                                                                    </ItemTemplate>
                                                                    <Header Text="Block Name"></Header>
                                                                </ig:TemplateDataField>
                                                                <ig:BoundDataField Key="BlockCount" DataFieldName="BlockCount" Hidden="false">
                                                                    <Header Text="Block Count" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="BlockOverage" DataFieldName="BlockOverage" Hidden="false">
                                                                    <Header Text="Block Overage" />
                                                                </ig:BoundDataField>
                                                                <ig:BoundDataField Key="OfferName" DataFieldName="OfferName" Hidden="false">
                                                                    <Header Text="Offer" />
                                                                </ig:BoundDataField>
                                                                <ig:TemplateDataField Key="EventBlockID" Width="40px">
                                                                    <ItemTemplate>
                                                                        <asp:ImageButton ID="ImageButton1" runat="server" AlternateText="Delete Block" ToolTip="Delete Block" Visible='<%# Eval("FieldVisibilityEvent") %>'
                                                                            CommandArgument='<%# Eval("EventBlockID") %>' 
                                                                          OnClick="ImageButton1_Click"
                                                                            ImageUrl="~/Images/icon-clear.png" />
                                                                    </ItemTemplate>
                                                                </ig:TemplateDataField>
                                                            </Columns>
                                                        </ig:Band>
                                                    </Bands>
                                                    <Behaviors>
                                                        <ig:Selection RowSelectType="Single" CellClickAction="Cell" Enabled="true">
                                                            <AutoPostBackFlags CellSelectionChanged="True" />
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
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12">
                                            <div class="ig-dialog" id="divEventPhotos">
                                                <ig:WebDialogWindow ID="wdwEventPhotos" runat="server" Modal="True" WindowState="Hidden"
                                                    InitialLocation="Centered">
                                                    <ContentPane>
                                                        <Template>
                                                            <asp:Panel ID="pnlEventPhotos" runat="server">
                                                                <asp:Panel ID="pnlOfferTypes" runat="server" Style="margin-bottom: 10px;">
                                                                    <asp:Panel ID="pnlEvent" runat="server" CssClass="GoLeft W200 " DefaultButton="btnApplyFilter">
                                                                        <div class="SubHeader RevColor H26">
                                                                            <span class="GoLeft"><%=Localize("EventPhotoTxtEvent") %></span>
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
                                                                            Style="height: 320px; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>
                                                                        <div class="RevColor" style="padding: 5px;">
                                                                            <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON" Style="margin-left: 20px; margin-right: 10px;"
                                                                                OnClick="btnActive_Click"></asp:LinkButton>|
                                        <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON" Style="margin-left: 10px; margin-right: 10px;"
                                            OnClick="btnInactive_Click"><%=Localize("btnInactiveTxt") %></asp:LinkButton>|
                                        <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON" Style="                                                margin-left: 10px;
                                                margin-right: 10px;
                                        "
                                            OnClick="btnAll_Click"> <%=Localize("btnAllTxt")%></asp:LinkButton>
                                                                        </div>
                                                                        <asp:HiddenField ID="hdnActiveFilter" runat="server" />
                                                                        <asp:HiddenField ID="hdnLetterTemplateId" runat="server" />
                                                                    </asp:Panel>
                                                                    <asp:UpdatePanel ID="uppnlPhotoDetails" runat="server" UpdateMode="Conditional">
                                                                        <ContentTemplate>
                                                                            <asp:Panel ID="pnlEventPhotoseDetail" runat="server" CssClass="GoLeft">
                                                                                <div class="SubHeader RevColor" style="height: 20px;">
                                                                                    <span class="GoLeft"><%=Localize("EventPhotoDetailsTxt")%></span> <span></span>
                                                                                </div>
                                                                                <asp:Panel ID="pnlInnerTypeDetail" runat="server">
                                                                                    <div style="margin-left: 2%;">
                                                                                        <table style="margin-top: 15px;">
                                                                                            <tr>
                                                                                                <td valign="top" style="padding-bottom: 10px;">
                                                                                                    <asp:Label ID="lblName" runat="server" Text="<%$Resources:lblNameText %>" CssClass="required"></asp:Label>
                                                                                                </td>
                                                                                                <td colspan="2">
                                                                                                    <asp:TextBox ID="txtName" runat="server" CssClass="W200" MaxLength="100" Width="285px"></asp:TextBox>&nbsp&nbsp&nbsp&nbsp&nbsp
                                                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td valign="top" style="padding-bottom: 10px;">
                                                                                                    <asp:Label ID="lblDescription" runat="server" Text="Description:"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:TextBox ID="txtDescription" runat="server" Width="360px" Height="70px" TextMode="MultiLine"></asp:TextBox>
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblUploadFile" runat="server" Text="<%$Resources:lblUploadFileTxt %>" CssClass="required"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:FileUpload ID="flUpload" Width="370px" runat="server" onchange="ShowImagePreview(this);" />
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td valign="top" style="padding-bottom: 10px;"></td>
                                                                                                <td>File in Use [<asp:Label ID="lblfileName" Text="<%$Resources:lblfileNameTxt %>" runat="server"></asp:Label>]
                                                                                                </td>
                                                                                            </tr>
                                                                                            <tr>
                                                                                                <td>
                                                                                                    <asp:Label ID="lblPreview" runat="server" Text="Preview"></asp:Label>
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Image runat="server" ID="ImagePreview" Height="164px" Width="290px" />
                                                                                                </td>
                                                                                                <td>
                                                                                                    <asp:Button ID="btnOpenFile" runat="server" OnClick="btnOpenFile_Click" Visible="true"
                                                                                                        Text="<%$Resources:btnOpenFileTxt %>" CssClass="btn small " />
                                                                                                </td>
                                                                                            </tr>
                                                                                        </table>
                                                                                    </div>
                                                                                    <div>
                                                                                        <ig:WebDialogWindow ID="wdwOpenFile" runat="server" Modal="True" WindowState="Hidden"
                                                                                            Moveable="False" Height="500px" Width="600px" InitialLocation="Centered">
                                                                                            <ContentPane>
                                                                                                <Template>
                                                                                                    <asp:Image ImageAlign="Middle" ID="imgOpenFile" AlternateText="" runat="server" />
                                                                                                </Template>
                                                                                            </ContentPane>
                                                                                            <Header CaptionText="Open File" BackColor="#001F5F">
                                                                                            </Header>
                                                                                            <AutoPostBackFlags WindowStateChange="On" />
                                                                                        </ig:WebDialogWindow>
                                                                                    </div>
                                                                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                                                        <ContentTemplate>
                                                                                            <asp:Panel ID="Panel2" runat="server" CssClass="NewLine">
                                                                                                <div class="GoRight">
                                                                                                    <br />
                                                                                                    <asp:Button ID="btnPhotoCancel" runat="server" Text="<%$Resources:btnCancelTxt %>" OnClick="btnPhotoCancel_Click"
                                                                                                        CssClass="btn small " />
                                                                                                    <asp:Button ID="btnPhotoSave" runat="server" Visible="true" Text="<%$Resources:btnSaveTxt %>" OnClick="btnPhotoSave_Click"
                                                                                                        CssClass="btn small" />
                                                                                                </div>
                                                                                            </asp:Panel>
                                                                                        </ContentTemplate>
                                                                                        <Triggers>
                                                                                            <asp:PostBackTrigger ControlID="btnPhotoSave" />
                                                                                        </Triggers>
                                                                                    </asp:UpdatePanel>
                                                                                    <div class="NewLine H10">
                                                                                    </div>
                                                                                    <asp:Label ID="lblPhotoErrorMsg" runat="server" CssClass="GoLeft error"></asp:Label>
                                                                                    <asp:HiddenField runat="server" ID="hdnPhotoId" />
                                                                                    <asp:HiddenField runat="server" ID="hdnFileName" />
                                                                                    <asp:HiddenField runat="server" ID="hdnPhoto" />
                                                                                </asp:Panel>
                                                                            </asp:Panel>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="btnAddPhoto" />
                                                                            <asp:PostBackTrigger ControlID="btnPhotoCancel" />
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

                                            <%-- Offer Search model popup --%>
                                            <div id="divOfferSearchPopup" class="modal fade">
                                                <div class="modal-dialog">
                                                    <div class="modal-content">
                                                        <div class="modal-header bg-info">
                                                            <h4 class="modal-title">Offer Search</h4>
                                                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                                <span aria-hidden="true">&times;</span>
                                                            </button>
                                                        </div>
                                                        <asp:UpdatePanel runat="server" ID="updPnlOfferSearch" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <div class="modal-body">
                                                                    <div class="row">
                                                                        <uc1:ucEventOfferSearch runat="server" ID="ucEventOfferSearch" />
                                                                    </div>
                                                                </div>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblMessage" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" CssClass="btn-sm btn btn-secondary" OnClick="btnCancel_Click" Text="<%$Resources:btnCancelTxt %>" />
                                    <asp:Button ID="btnEventPhotos" runat="server" CssClass="btn-sm btn btn-success" Text="Event Photos" OnClick="btnEventPhotos_Click" />
                                    <asp:Button ID="btnAddSchedule" runat="server" CssClass="btn-sm btn btn-primary" Text="<%$Resources:btnAddScheduleTxt %>" OnClick="btnAddSchedule_Click" />
                                    <asp:Button ID="btnSave" runat="server" CssClass="btn-sm btn btn-info" Text="<%$Resources:btnSaveTxt %>" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <div id="divEventBlockPopup" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Event Block - New</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="pnlManageCompRedeemModalPopup" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <uc1:ucEventBlock runat="server" ID="ucEventBlock" />
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

                    <div id="dvConfirmPopup" class="modal fade" role="dialog">
                    <div class="modal-dialog ">
                        <div class="modal-content">
                            <div class="modal-header alert-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true" class="h2">&times;</span>
                                </button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upAlertPopup" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row align-content-center">
                                            <asp:Label ID="lblConfirmMessage"  runat="server" />
                                        </div>
                                        <div class="row pt-2" style="padding-left: 40px;">
                                            <div class="col text-danger">
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <div class="modal-footer justify-content-center">
                                <asp:Button ID="Button1" CssClass="btn btn-secondary" runat="server"
                                    Text="<%$Resources:btnCancelTxt %>" data-dismiss="modal" OnClick="btnCancel_Click" />
                                <asp:Button ID="btnOK" CssClass="btn btn-success" Width="70px" runat="server" OnClick="btnOk_OnClick" UseSubmitBehavior="False" Text="<%$Resources:OK %>" />


                            </div>

                        </div>
                    </div>
                </div>
        <%-- warn modal popup --%>
    <div class="modal fade" id="warn-modal-default">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header bg-warning">
                    <h4 class="modal-title" id="modelTitle3">Alert</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField runat="server" ID="hdnMasterEventId" />
    <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />
    <script type="text/javascript" language="javascript">
        function WebHierarchicalDataGrid1_ContainerGrid_Initialize(sender, eventArgs) {

        }

        var grdCell; // global variable for the edited cell
        var count = 0; // counter

        function WebHierarchicalDataGrid1_Selection_RowSelectionChanging(sender, eventArgs) {
            var editing = sender.get_behaviors().get_editingCore();
            editing.commit();
        }
        function showConfirm(id) {
            if (confirm("Are you sure, you want to delete?")) {
                window.location.reload();
                __doPostBack(id, '');

            }
        }
    </script>

    <script type="text/javascript">

        function SuccessMessage(msg, redirection) {
            $("#dvDilog").removeClass("displayNone");
            $("#dvDilog").css("z-index", "1000000");
            $("#lblSucessNotification").html(msg);
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
            return false;
        }
             function ShowConfirmPopup(title) {
         $("#dvConfirmPopup .modal-title").html(title);
         $("#dvConfirmPopup").modal({ backdrop: 'static', keyboard: false });
     }
        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#dvDilog").css("z-index", "0");
            $("#lblSucessNotification").text('');
            return false;
        }

        function AutoClose() {
            setInterval(function () { Close(); }, 5000);
        }

        function ShowImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=ImagePreview.ClientID%>').prop('src', e.target.result)
                        .width(210)
                        .height(140);
                };
                reader.readAsDataURL(input.files[0]);
            }
        }


    </script>
</asp:Content>
