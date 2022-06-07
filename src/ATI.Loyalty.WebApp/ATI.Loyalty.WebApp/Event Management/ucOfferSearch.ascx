<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ucOfferSearch.ascx.cs" Inherits="ATI.Loyalty.WebApp.Event_Management.ucOfferSearch" %>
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

    .input_groupaddone i {
        position: absolute;
        right: 33px;
        top: 4px;
    }
     #divEventBlockPopup .modal-dialog {
            max-width: 800px;
        }
</style>

<%--Calender for Offer --%>
<script type="text/javascript">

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


<%--Calender for Campagin--%>

    function CheckDate1() {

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


    function ClearCtrls() {
        document.getElementById("<%=txtCampaignName.ClientID %>").value = '';
                    document.getElementById("<%=txtCampaignId.ClientID %>").value = '';
                    document.getElementById("<%=txtOfferName.ClientID %>").value = '';
                    document.getElementById("<%=txtCampaignId.ClientID %>").value = '';
                    document.getElementById("<%=txtOfferId.ClientID %>").value = '';
                    document.getElementById("<%=ddlOfferType.ClientID %>").selectedIndex = 0;
                    document.getElementById("<%=ddlOfferSubType.ClientID %>").selectedIndex = 0;
                    document.getElementById("<%=ddlOfferSubType.ClientID %>").disabled = true;
                    document.getElementById("<%=txtCampaginStartDate.ClientID %>").value = '';
                    document.getElementById("<%=txtCampaginEndDate.ClientID %>").value = '';
                    document.getElementById("<%=txtOfferStartDate.ClientID %>").value = '';
                    document.getElementById("<%=txtOfferEndDate.ClientID %>").value = '';

        return false;
    }

</script>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card-body scroll-y" style="height: 500px;">
            <div class="row form-group">
                <div class="col-3 col-md-3">
                    <span>Campaign Start Date</span>
                    <div class="input-group date datePicker" id="CampStartDate" data-target-input="nearest">
                        <asp:TextBox ID="txtCampaginStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#CampStartDate" />
                        <div class="input-group-append" data-target="#CampStartDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>

                <div class="col-3 col-md-3">
                    <span>Campaign End Date</span>
                    <div class="input-group date datePicker" id="CampEndDate" data-target-input="nearest">
                        <asp:TextBox ID="txtCampaginEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#CampEndDate" />
                        <div class="input-group-append" data-target="#CampEndDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>

                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCampaignId" runat="server" Text="Campaign ID"></asp:Label>
                    <asp:TextBox ID="txtCampaignId" TextMode="SingleLine" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>

                </div>

                <div class="col-3 col-md-3">
                    <asp:Label ID="lblCampaignName" runat="server" Text="Campaign Name"></asp:Label>
                    <asp:TextBox ID="txtCampaignName" TextMode="SingleLine" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col-3 col-md-3">
                    <span>Offer Start Date</span>
                    <div class="input-group date datePicker" id="offerStartDate" data-target-input="nearest">
                        <asp:TextBox ID="txtOfferStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#offerStartDate" />
                        <div class="input-group-append" data-target="#offerStartDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>

                <div class="col-3 col-md-3">
                    <span>Offer End Date</span>
                    <div class="input-group date datePicker" id="offerEndDate" data-target-input="nearest">
                        <asp:TextBox ID="txtOfferEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#offerEndDate" />
                        <div class="input-group-append" data-target="#offerEndDate" data-toggle="datetimepicker">
                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                        </div>
                    </div>
                </div>

                <div class="col-3 col-md-3">
                    <asp:Label ID="lblOfferId" runat="server" Text="Offer ID"></asp:Label>
                    <asp:TextBox ID="txtOfferId" TextMode="SingleLine" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                </div>

                <div class="col-3 col-md-3">
                    <asp:Label ID="lblOfferName" runat="server" Text="Offer Name"></asp:Label>
                    <asp:TextBox ID="txtOfferName" TextMode="SingleLine" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                </div>
            </div>

            <div class="row form-group">
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblOfferType" runat="server" Text="Offer Type"></asp:Label>
                    <asp:DropDownList ID="ddlOfferType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                        OnSelectedIndexChanged="PopulateOfferSubType">
                    </asp:DropDownList>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblOfferSubType" runat="server" Text="Offer Subtype"></asp:Label>
                    <asp:DropDownList ID="ddlOfferSubType" runat="server" CssClass="form-control form-control-sm">
                    </asp:DropDownList>
                </div>
                <div class="col-3 col-md-3">
                    <asp:Label ID="lblProperty" runat="server" Text="Property"></asp:Label>
                    <asp:DropDownList ID="ddlProperty" CssClass="form-control form-control-sm" runat="server">
                    </asp:DropDownList>
                </div>
                <div class="col col-md mt-3 pt-1">
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-sm btn-danger" OnClientClick="return ClearCtrls();" OnClick="btnClear_Click" />
                </div>
                <div class="col col-md mt-3 pt-1">
                    <asp:Button ID="btnOfferSearch" runat="server" Visible="true" Text="Search" CssClass="btn btn-sm btn-primary" OnClick="btnOfferSearch_Click" />
                </div>
            </div>

            <div class="row form-group">
                <ig:WebDataGrid ID="grdCampaign" runat="server" Width="99%" border="0" Height="250px"
                    ShowHeader="true" cellpadding="0" StyleSetName="Default" InitialDataBindDepth="-1"
                    AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True" OnPageIndexChanged="grdCampaign_PageIndexChanged" EnableAjax="false" OnDataFiltering="grdCampaign_DataFiltering">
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

            <div class="row">
                <div class="col-12 col-md-12 text-center">
                    <asp:Label ID="lblError" ForeColor="Red" runat="server"></asp:Label>
                </div>
            </div>
        </div>
        <div class="card-footer text-right">
            <asp:Button ID="btnOfferCancel" runat="server" OnClick="btnOfferCancel_Click" Text="Cancel" CssClass="btn btn-sm btn-secondary" />
            <asp:Button ID="btnOfferAdd" runat="server" Visible="true" Text="Select" CssClass=" btn btn-sm btn-info" OnClick="btnOfferAdd_Click" />
        </div>
    </div>
</div>
