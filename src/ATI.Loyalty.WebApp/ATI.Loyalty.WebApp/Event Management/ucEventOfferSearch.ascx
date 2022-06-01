<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucEventOfferSearch.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucEventOfferSearch" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>


<style type="text/css">

    .grid-header {
        text-transform: capitalize;
        font-weight: normal;
    }

    #divAddChangeModalPopup .modal-dialog {
         max-width:800px;
    }

</style>

<%--Calender for Offer --%>
<script type="text/javascript">

    function SetMasterEventStartDate(sender, args) {

        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById("<%=txtOfferStartDate.ClientID %>").focus();

            document.getElementById("<%=txtOfferStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

        CheckDate();
    }

    function SetMasterEventEndDate(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById("<%= txtOfferEndDate.ClientID %>").focus();

            document.getElementById("<%=txtOfferEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");

        CheckDate();
    }

    function CheckDate() {

        var objFromDate = document.getElementById("<%=txtOfferStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtOfferEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById("<%=txtOfferEndDate.ClientID%>").value = "";
                return false;
            }
        }
    }

</script>

<%--Calender for Campagin--%>

<script type="text/javascript">

    function SetMasterEventStartDate(sender, args) {

        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById("<%=txtCampaginStartDate.ClientID %>").focus();

            document.getElementById("<%=txtCampaginStartDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
        CheckDate();
    }

    function SetMasterEventEndDate(sender, args) {
        var vardate = new String(args.get_dates()[0]);
        var Dt = args.get_dates()[0];
        document.getElementById("<%=txtCampaginEndDate.ClientID %>").focus();

            document.getElementById("<%=txtCampaginEndDate.ClientID %>").value = Dt.format("MM/dd/yyyy");
        CheckDate();
    }

    function CheckDate() {

        var objFromDate = document.getElementById("<%=txtCampaginStartDate.ClientID %>").value;
            var objToDate = document.getElementById("<%=txtCampaginEndDate.ClientID %>").value;

            if (objFromDate.trim() != "" && objToDate.trim() != "") {

                var date1 = new Date(objFromDate);
                var date2 = new Date(objToDate);


                if (date1 > date2) {
                    alert("Start date should be less than End Date");
                    document.getElementById("<%=txtCampaginEndDate.ClientID%>").value = "";
                return false;
            }
        }
    }

</script>



<asp:UpdatePanel ID="pnlCampaignClear" runat="server" UpdateMode="Conditional">
    <contenttemplate>
        <div class="modal-body">
            <div class="row">
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblCampaignName" runat="server" Text="Campaign Name"></asp:Label>
                    <asp:TextBox ID="txtCampaignName" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server"></asp:TextBox>
                </div>

                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblCampaignId" runat="server" Text="Campaign ID"></asp:Label>
                    <asp:TextBox ID="txtCampaignId" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server"></asp:TextBox>
                </div>

                <div class="form-group col-3 col-md-3">
                    <span>Start Date</span>
                    <div class="input-group date datePicker" id="campStartDate" data-target-input="nearest">
                        <asp:TextBox ID="txtCampaginStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#campStartDate" />
                        <div class="input-group-append" data-target="#campStartDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>

                <div class="form-group col-3 col-md-3">
                    <span>End Date</span><span style="color: red;">*</span>
                    <div class="input-group date datePicker" id="campEndDate" data-target-input="nearest">
                        <asp:TextBox ID="txtCampaginEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#campEndDate"/>
                        <div class="input-group-append" data-target="#campEndDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblOfferName" runat="server" Text="Offer Name"></asp:Label>
                    <asp:TextBox ID="txtOfferName" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server"></asp:TextBox>
                </div>

                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblOfferId" runat="server" Text="Offer ID"></asp:Label>
                    <asp:TextBox ID="txtOfferId" CssClass="form-control form-control-sm" TextMode="SingleLine" runat="server"></asp:TextBox>
                </div>

                <div class="form-group col-3 col-md-3">
                    <span>Start Date</span>
                    <div class="input-group date datePicker" id="ofrStartDate" data-target-input="nearest">
                        <asp:TextBox ID="txtOfferStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#ofrStartDate" />
                        <div class="input-group-append" data-target="#ofrStartDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>

                <div class="form-group col-3 col-md-3">
                    <span>End Date</span><span style="color: red;">*</span>
                    <div class="input-group date datePicker" id="ofrEndDate" data-target-input="nearest">
                        <asp:TextBox ID="txtOfferEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#ofrEndDate"/>
                        <div class="input-group-append" data-target="#ofrEndDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblOfferType" runat="server" Text="Offer Type"></asp:Label>
                    <asp:DropDownList ID="ddlOfferType" runat="server" AutoPostBack="True" CssClass="form-control form-control-sm searchable"
                        OnSelectedIndexChanged="PopulateOfferSubType">
                    </asp:DropDownList>
                </div>

                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblOfferSubType" runat="server" Text="Offer Subtype"></asp:Label>
                    <asp:DropDownList ID="ddlOfferSubType" runat="server" CssClass="form-control form-control-sm searchable">
                    </asp:DropDownList>
                </div>

                <div class="form-group col-3 col-md-3">
                    <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                    <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable">
                    </asp:DropDownList>
                </div>

                <div class="col col-md mt-3 pt-1">
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-sm btn-danger " OnClick="btnClear_Click" />
                </div>

                <div class="col col-md mt-3 pt-1">
                    <asp:Button ID="btnOfferSearch" runat="server" Visible="true" Text="Search" CssClass=" btn btn-sm btn-success"
                        OnClick="btnOfferSearch_Click" />
                </div>
            </div>

            <div class="row">
                <div id="dvOfferGrid" class="col-12 col-md-12">
                    <ig:WebDataGrid ID="grdCampaign" runat="server" Width="100%" Height="228px" border="0"
                        ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
                        autogeneratebands="False" AutoGenerateColumns="False" EnableDataViewState="True" OnPageIndexChanged="grdCampaign_PageIndexChanged">
                        <Columns>
                            <ig:BoundDataField DataFieldName="CampaignID" Key="CampaignID" Hidden="true">
                                <Header Text="ID" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="CampaignName" Key="CampaignName">
                                <Header Text="Campaign Name" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="OfferName" Key="OfferName">
                                <Header Text="Offer Name" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="OfferID" Key="OfferID">
                                <Header Text="Offer ID" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="StartDate" Key="StartDate" DataFormatString="{0:MM/dd/yyyy}">
                                <Header Text="Start Date" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="EndDate" Key="EndDate" DataFormatString="{0:MM/dd/yyyy}">
                                <Header Text="End Date" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                            <ig:BoundDataField DataFieldName="propertyName" Key="propertyName">
                                <Header Text="Property" CssClass="grid-header"></Header>
                            </ig:BoundDataField>
                        </Columns>
                        <Behaviors>
                            <ig:Sorting>
                            </ig:Sorting>
                            <ig:Activation Enabled="true" />
                            <ig:Filtering EnableInheritance="True">
                            </ig:Filtering>
                            <ig:Paging PageSize="10">
                            </ig:Paging>
                            <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                            </ig:Selection>
                            <ig:ColumnResizing Enabled="true">
                            </ig:ColumnResizing>
                        </Behaviors>
                        <EmptyRowsTemplate>
                            <span>No Data Found</span>
                        </EmptyRowsTemplate>
                    </ig:WebDataGrid>
                </div>
            </div>

            <div class="row">
                <div class="form-group col-12 col-md-12 text-center">
                    <asp:Label ID="MessageLabel" runat="server" ForeColor="Red"></asp:Label>
                </div>
            </div>
        </div>

        <div class="modal-footer">
            <div class="row pt-2">
                <div class="col-12">
                    <asp:Button ID="btnOfferCancel" runat="server" Text="Cancel" data-dismiss="modal" CssClass="btn btn-sm btn-secondary " />
                    <asp:Button ID="btnOfferAdd" runat="server" Visible="true" Text="Add" CssClass="btn btn-sm btn-info" OnClick="btnOfferAdd_Click" />
                </div>
            </div>
        </div>
    </contenttemplate>
    <triggers>
        <asp:AsyncPostBackTrigger ControlID="btnClear" />
    </triggers>
</asp:UpdatePanel>
          
