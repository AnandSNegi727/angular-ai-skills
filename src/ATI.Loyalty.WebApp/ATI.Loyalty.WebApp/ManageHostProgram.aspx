<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" EnableEventValidation="false" ValidateRequest="false" CodeBehind="ManageHostProgram.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.ManageHostProgram" %>

<%@ Register Assembly="ATI.Loyalty.WebApp.PBServerControl" Namespace="ATI.Loyalty.WebApp.PBServerControl" TagPrefix="PBControl" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


    <style type="text/css">
        #ctl00_ContentPlaceHolder1_grdHostList tr {
            height: 5px !important;
        }

        #ctl00_ContentPlaceHolder1_grdFlag tr {
            height: 5px !important;
        }

        #ctl00_ContentPlaceHolder1_grdLocation tr {
            height: 5px !important;
        }

        #ctl00_ContentPlaceHolder1_grdHostType tr {
            height: 5px !important;
        }

        #ctl00_ContentPlaceHolder1_grdPlayerType tr {
            height: 5px !important;
        }
    </style>
    <!-- Bootstrap 4 -->


    <script type="text/javascript">
        $(document).ready(function () {
            $("#ctl00_ContentPlaceHolder1_btnSearch").click(function () {
                if ($("#ctl00_ContentPlaceHolder1_txtPlayerId").val() != "") {
                    return true;
                } else {
                    $("#ctl00_ContentPlaceHolder1_lblPlayerMessage").html("Please enter player id.")
                    return false;
                }
            });

            $("#ctl00_ContentPlaceHolder1_lnkAdd").click(function () {
                if ($("#ctl00_ContentPlaceHolder1_ddlPlayerType").val() != -1) {
                    return true;
                } else {
                    $("#ctl00_ContentPlaceHolder1_lblPlayerMessage").html("Please select an option in Player Type.")
                    return false;
                }
            });
            isNumber();
            ValidateHostTypeFields();
        });

        function ShowHideUploadFeature(rdbCtrl) {
            if (rdbCtrl == 'rdbProcessNew') {
                $('#ctl00_ContentPlaceHolder1_ddlPreviousAssignments').hide();
                $('#ctl00_ContentPlaceHolder1_fileUpload').show();
                $('#ctl00_ContentPlaceHolder1_imgUploadStart').attr('src', 'Images/upload.jpg');
            } else {
                $('#ctl00_ContentPlaceHolder1_ddlPreviousAssignments').show();
                $('#ctl00_ContentPlaceHolder1_fileUpload').hide();
                $('#ctl00_ContentPlaceHolder1_imgUploadStart').attr('src', 'Images/reprocess.jpg');
            }
        }

        function isNumber() {
            $('.numeric').keydown(function (event) {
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
            $(".numeric").bind("paste", function (e) {
                return false;
            });
            $(".numeric").bind("drop", function (e) {
                return false;
            });
        }

        function ValidateHostTypeFields() {
            $('#<%=btnHostTypeSave.ClientID%>').click(function () {
                var lblHostTypeMessage = $('#<%=lblHostTypeMessage.ClientID%>');

                if ($('#<%=txtHostType.ClientID%>').val() == "") {
                    lblHostTypeMessage.text('Host Type Name Is Required.');
                    return false;
                }
                var MaxPlayer = $('#<%=txtMaxPlayer.ClientID%>').val();
                if (MaxPlayer == "") {
                    lblHostTypeMessage.text('Maximum Player Is Required.');
                    return false;
                }
                if (parseInt(MaxPlayer) < 1) {
                    lblHostTypeMessage.text('Maximum Player(s) Should Be Greater Than Or Equal To 1.');
                    return false;
                }
                var NoOfHostsPerProperty = $('#<%=txtNoOfHostsPerProperty.ClientID%>').val();
                if (NoOfHostsPerProperty == "") {
                    lblHostTypeMessage.text('No. Of Hosts Per Property Is Required.');
                    return false;
                }
                if (parseInt(NoOfHostsPerProperty) < 1) {
                    lblHostTypeMessage.text('No. Of Hosts Per Property Should Be Greater Than Or Equal To 1.');
                    return false;
                }
                var NoOfHostsInTheUniverse = $('#<%=txtNoOfHostsInTheUniverse.ClientID%>').val();
                if (NoOfHostsInTheUniverse == "") {
                    lblHostTypeMessage.text('No. Of Hosts In The Universe Is Required.');
                    return false;
                }
                if (parseInt(NoOfHostsInTheUniverse) < 1) {
                    lblHostTypeMessage.text('No. Of Hosts In The Universe Should Be Greater Than Or Equal To 1.');
                    return false;
                }
                if (parseInt(NoOfHostsInTheUniverse) < parseInt(NoOfHostsPerProperty)) {
                    lblHostTypeMessage.text('No. Of Hosts In The Universe Should Not Be Less Than No. Of Hosts Per Property.');
                    return false;
                }
            });
        }

        window.onsubmit = function () {
            if (Page_IsValid) {
                var panel = document.getElementById("<%= pnlUploadPrimaryHost.ClientID %>");
                if (panel) {
                    var updateProgress = $find("<%= UpdProgressPrimaryHost.ClientID %>");
                    window.setTimeout(function () {
                        updateProgress.set_visible(true);
                    }, 100);
                }
            }
        }
    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div>
        <ig:WebExcelExporter runat="server" ID="WebExcelExporter" ExportMode="Download" DownloadName="ExportedData" />
        <ig:WebDocumentExporter runat="server" ID="exporter" ExportMode="Download" />
        <ig:WebExcelExporter runat="server" ID="csvExporter" ExportMode="Download" />
    </div>

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">

                <div class="card-header">
                    <h3 class="card-title">Manage Host Program</h3>
                    <div class="card-tools">
                        <asp:DropDownList ID="ddlAction" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlAction_SelectedIndexChanged">
                        </asp:DropDownList>
                        <%-- <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>--%>
                    </div>
                </div>

                <div class="card-body">
                    <div id="pnlHostList" runat="server" visible="false" class="row form-group">
                        <div class="col-3">
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtHostFilter" TextMode="Search" runat="server" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnHostApplyFilter" CssClass="btn btn-info btn-flat" ToolTip="Apply Filter" OnClick="btnHostApplyFilter_Click">
				                                <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                </span>
                            </div>

                            <asp:GridView runat="server" ID="grdHostList" AllowPaging="True" PageSize="22"
                                PagerSettings-Visible="True" AutoGenerateColumns="False" DataKeyNames="HostFullName"
                                ShowHeader="False" ShowFooter="True" GridLines="None" Width="100%" Height="455px"
                                OnPageIndexChanging="grdHostList_OnPageIndexChanging" OnRowCommand="grdHostList_OnRowCommand">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%#Eval("HostFullName") %>
                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnHostID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                            </asp:GridView>
                        </div>

                        <div class="col-9">
                            <div class="card">

                                <div class="card-body" style="min-height: 500px;">

                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <span>Host Name</span>
                                            <asp:TextBox ID="txtHostName" Enabled="false" runat="server" CssClass="form-control form-control-sm"> </asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12">
                                            <asp:UpdatePanel ID="UpdHostList" runat="server">
                                                <ContentTemplate>
                                                    <ig:WebDataGrid ID="wdgHostList" runat="server" Width="100%" Height="250px" InitialDataBindDepth="-1"
                                                        AutoGenerateBands="False" AutoGenerateColumns="False" Border="0" CellPadding="0"
                                                        DataKeyFields="PlayerID" key="PlayerID" StyleSetName="Default">
                                                        <Columns>
                                                            <ig:BoundDataField DataFieldName="UniversalPlayerID" Key="UniversalPlayerID">
                                                                <Header Text="Player ID"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="FirstName" Key="FirstName">
                                                                <Header Text="First"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="LastName" Key="LastName">
                                                                <Header Text="Last"></Header>
                                                            </ig:BoundDataField>
                                                            <ig:BoundDataField DataFieldName="Type" Key="Type">
                                                                <Header Text="Type"></Header>
                                                            </ig:BoundDataField>
                                                        </Columns>
                                                        <Behaviors>
                                                            <ig:Filtering EnableInheritance="True">
                                                                <ColumnFilters>
                                                                </ColumnFilters>
                                                            </ig:Filtering>
                                                        </Behaviors>
                                                    </ig:WebDataGrid>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="Label4" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnExportXLS" runat="server" OnClick="btnExportXLS_Click" CssClass="btn btn-sm btn-info"
                                        Text="Export to CSV" />
                                    <asp:Button ID="btnExportCSV" runat="server" OnClick="btnExportCSV_Click" CssClass="btn btn-sm btn-info"
                                        Text="Export to XLS" />
                                    <asp:Button ID="btnExportPDF" runat="server" OnClick="btnExportPDF_Click" CssClass="btn btn-sm btn-info"
                                        Text="Export to PDF" />
                                    <asp:Button ID="btnHostCancel" runat="server" OnClick="btnHostCancel_Click" CssClass="btn btn-sm btn-secondary"
                                        Text="Cancel" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlFlag" runat="server" visible="false" class="row form-group">
                        <div class="col-3">
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtFlagFilter" TextMode="Search" runat="server" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnFlagApplyFilter" CssClass="btn btn-info btn-flat" ToolTip="Apply Filter" OnClick="btnFlagApplyFilter_Click">
				                                <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lnkAddFlag" runat="server" CssClass="btn btn-info btn-flat" ToolTip="Add Flag" OnClick="lnkAddFlag_Click">
                                            <i class="fa fa-plus mt-1"></i>     
                                    </asp:LinkButton>
                                </span>
                            </div>

                            <asp:GridView runat="server" ID="grdFlag" AllowPaging="True" PageSize="22" CssClass="gridView W200"
                                PagerSettings-Visible="True" AutoGenerateColumns="False" DataKeyNames="ID" ShowHeader="False"
                                ShowFooter="True" GridLines="None" Width="100%" OnPageIndexChanging="grdFlag_OnPageIndexChanging"
                                OnRowCommand="grdFlag_OnRowCommand">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnFlagID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                            </asp:GridView>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <span>Flag Name</span>
                                            <asp:TextBox ID="txtFlag" runat="server" MaxLength="25" CssClass="form-control form-control-sm"> </asp:TextBox>
                                        </div>

                                        <div class="col-6 col-md-6">
                                            <span>Associate with Surname list</span>
                                            <asp:DropDownList ID="ddlSurname" CssClass="form-control form-control-sm" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblFlagMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnFlagSave" runat="server" OnClick="btnFlagSave_Click" CssClass="btn btn-sm btn-info"
                                        Text="Save" />
                                    <asp:Button ID="btnFlagDelete" runat="server" OnClick="btnFlagDelete_Click" CssClass="btn btn-sm btn-danger"
                                        Text="Delete" />
                                    <asp:Button ID="btnFlagCancel" runat="server" OnClick="btnFlagCancel_Click" CssClass="btn btn-sm btn-secondary"
                                        Text="Cancel" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlLocation" runat="server" visible="false" class="row form-group">
                        <div class="col-3">
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtLocationFilter" TextMode="Search" runat="server" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnLocationApplyFilter" CssClass="btn btn-info btn-flat" ToolTip="Apply Filter" OnClick="btnLocationApplyFilter_Click">
				                                <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lnkAddLocation" runat="server" CssClass="btn btn-info btn-flat" ToolTip="Add Flag" OnClick="lnkAddLocation_Click">
                                            <i class="fa fa-plus mt-1"></i>     
                                    </asp:LinkButton>
                                </span>
                            </div>

                            <asp:GridView runat="server" ID="grdLocation" AllowPaging="True" PageSize="22" CssClass="gridView W200"
                                PagerSettings-Visible="True" AutoGenerateColumns="False" DataKeyNames="ID" ShowHeader="False"
                                ShowFooter="True" GridLines="None" Width="100%" Height="100px" OnPageIndexChanging="grdLocation_OnPageIndexChanging"
                                OnRowCommand="grdLocation_OnRowCommand">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnLocationID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                            </asp:GridView>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            Location Name
                                        <asp:TextBox ID="txtLocation" MaxLength="25" runat="server" CssClass="form-control form-control-sm"> </asp:TextBox>
                                        </div>

                                        <div class="col-6 col-md-6">
                                            Property Association
                                        <asp:DropDownList ID="ddlProperty" CssClass="form-control form-control-sm" runat="server">
                                        </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblLocationMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnLocationSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save"
                                        OnClick="btnLocationSave_Click" />
                                    <asp:Button ID="btnLocationDelete" runat="server" CssClass="btn btn-sm btn-danger" Text="Delete"
                                        OnClick="btnLocationDelete_Click" />
                                    <asp:Button ID="btnLocationCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel"
                                        OnClick="btnLocationCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlHostType" runat="server" visible="false" class="row form-group">
                        <div class="col-3">
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtHostTypeFilter" TextMode="Search" runat="server" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnHostTypeApplyFilter" CssClass="btn btn-info btn-flat" ToolTip="Apply Filter" OnClick="btnHostTypeApplyFilter_Click">
				                                <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lnkAddHostType" runat="server" CssClass="btn btn-info btn-flat" ToolTip="Add Flag" OnClick="lnkAddHostType_Click">
                                            <i class="fa fa-plus mt-1"></i>     
                                    </asp:LinkButton>
                                </span>
                            </div>

                            <asp:GridView runat="server" ID="grdHostType" AllowPaging="True" PageSize="22" CssClass="gridView W200"
                                PagerSettings-Visible="True" AutoGenerateColumns="False" DataKeyNames="ID" ShowHeader="False"
                                ShowFooter="True" GridLines="None" Width="100%" Height="100px" OnPageIndexChanging="grdHostType_OnPageIndexChanging"
                                OnRowCommand="grdHostType_OnRowCommand">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnHostTypeID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                            </asp:GridView>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <label>Host Type Name</label>
                                            <asp:TextBox ID="txtHostType" runat="server" CssClass="form-control form-control-sm" MaxLength="25"> </asp:TextBox>
                                        </div>

                                        <div class="col-6 col-md-6">
                                            <label>Maximum Players</label>
                                            <asp:TextBox ID="txtMaxPlayer" MaxLength="8" runat="server" CssClass="form-control form-control-sm numeric"> </asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <label>No. Of Hosts Per Property</label>
                                            <asp:TextBox ID="txtNoOfHostsPerProperty" MaxLength="6" runat="server" CssClass="form-control form-control-sm numeric"> </asp:TextBox>
                                        </div>
                                        <div class="col-6 col-md-6">
                                            <label>No. Of Hosts In The Universe</label>
                                            <asp:TextBox ID="txtNoOfHostsInTheUniverse" MaxLength="9" runat="server" CssClass="form-control form-control-sm numeric"> </asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblHostTypeMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnHostTypeSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save"
                                        OnClick="btnHostTypeSave_Click" />
                                    <asp:Button ID="btnHostTypeDelete" runat="server" CssClass="btn btn-sm btn-danger" Text="Delete"
                                        OnClick="btnHostTypeDelete_Click" />
                                    <asp:Button ID="btnHostTypeCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel"
                                        OnClick="btnHostTypeCancel_Click" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlPlayerType" runat="server" visible="false" class="row form-group">
                        <div class="col-3">
                            <div class="input-group input-group-sm">
                                <asp:TextBox ID="txtPlayerTypeFilter" TextMode="Search" runat="server" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                                <span class="input-group-append">
                                    <asp:LinkButton runat="server" ID="btnPlayerTypeApplyFilter" CssClass="btn btn-info btn-flat" ToolTip="Apply Filter" OnClick="btnPlayerTypeApplyFilter_Click">
				                                <i class="fa fa-search mt-1" title="Search"></i>
                                    </asp:LinkButton>
                                    <asp:LinkButton ID="lnkAddPlayerType" runat="server" CssClass="btn btn-info btn-flat" ToolTip="Add Type" OnClick="lnkAddPlayerType_Click">
                                            <i class="fa fa-plus mt-1"></i>     
                                    </asp:LinkButton>
                                </span>
                            </div>

                            <asp:GridView runat="server" ID="grdPlayerType" AllowPaging="True" PageSize="22"
                                CssClass="gridView W200" PagerSettings-Visible="True" AutoGenerateColumns="False"
                                DataKeyNames="ID" ShowHeader="False" ShowFooter="True" GridLines="None" Width="100%"
                                Height="100px" OnPageIndexChanging="grdPlayerType_OnPageIndexChanging" OnRowCommand="grdPlayerType_OnRowCommand">
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <%#Eval("Name") %>
                                            <asp:HiddenField runat="server" Value='<%#Eval("ID")%>' ID="hdnPlayerTypeID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                    NextPageText="Next" LastPageText="Last" />
                            </asp:GridView>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <label>Player Type Name</label>
                                            <asp:TextBox ID="txtPlayerType" runat="server" MaxLength="20" CssClass="form-control form-control-sm"> </asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblPlayerTypeMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnPlayerTypeSave" runat="server" OnClick="btnPlayerTypeSave_Click"
                                        CssClass="btn btn-sm btn-info" Text="Save" />
                                    <asp:Button ID="btnPlayerTypeDelete" runat="server" OnClick="btnPlayerTypeDelete_Click"
                                        CssClass="btn btn-sm btn-danger" Text="Delete" />
                                    <asp:Button ID="btnPlayerTypeCancel" runat="server" OnClick="btnPlayerTypeCancel_Click"
                                        CssClass="btn btn-sm btn-secondary" Text="Cancel" />

                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlPlayer" runat="server" visible="false" class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-header">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <span>Player Search</span>
                                            <div class="input-group input-group-sm">
                                                <asp:TextBox ID="txtPlayerId" TextMode="Search" runat="server" MaxLength="11" placeholder="Player Id" CssClass="form-control form-control-sm"></asp:TextBox>
                                                <span class="input-group-append">
                                                    <asp:LinkButton runat="server" ID="btnSearch" CssClass="btn btn-info btn-flat" ToolTip="Search Player" OnClick="btnSearch_Click">
				                                                    <i class="fa fa-search mt-1" title="Search"></i>
                                                    </asp:LinkButton>
                                                    <asp:LinkButton ID="lnkAdd" runat="server" Text="Add Host" CssClass="btn btn-info btn-flat linkcolor" ToolTip="Add Host" OnClick="PlayerSave_Click">
                                                                   <%-- <i class="fa fa-plus mt-1"></i>--%>     
                                                    </asp:LinkButton>
                                                </span>
                                            </div>
                                        </div>
                                        <div class="col col-md-4">
                                        </div>
                                        <div class="col col-md">
                                            <span class="text-bold">Player :</span>
                                            <asp:Label ID="lblPlayerName" runat="server"></asp:Label><br />
                                            <span class="text-bold">Player ID : </span>
                                            <asp:Label ID="lblPlayerUnvID" runat="server"></asp:Label><br />
                                            <span class="text-bold">Tier : </span>
                                            <asp:Label ID="lblTier" runat="server"></asp:Label><br />
                                        </div>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <label>Dominant Property</label>
                                            <asp:TextBox ID="txtProperty" runat="server" Enabled="false" CssClass="form-control form-control-sm"> </asp:TextBox>
                                        </div>
                                        <div class="col col-md">
                                            <label>Player Type</label>
                                            <asp:DropDownList ID="ddlPlayerType" CssClass="form-control form-control-sm searchable" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div id="divAddHost" class="row form-group" style="display: none;">
                                        <div class="col-6 col-md-6">
                                            <span>Host</span>
                                            <asp:DropDownList ID="ddlHost" runat="server" AutoPostBack="false" CssClass="form-control form-control-sm searchable">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col0 col-md0 mt-3 pt-1">
                                            <asp:Button ID="ImageButton1" OnClientClick="javascript:return validateHost();" runat="server" CssClass="btn btn-sm btn-success" Text="Save" />
                                        </div>

                                        <div class="col-1 col-md-1 mt-3 pt-1">
                                            <asp:Button ID="ImageButton4" runat="server" OnClientClick="dismissPop();" CssClass="btn btn-sm btn-secondary" Text="Cancel" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-bold">
                                            <span>Automatic Host Reassignment</span>
                                        </div>
                                    </div>

                                    <asp:Panel ID="pnlNotAssign" runat="server" CssClass="row">
                                        <div class="col-5 col-md-5">
                                            <span>Hosts for these Locations may be Automatically Reassigned</span>
                                            <asp:TextBox ID="txtFilter1" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnSelectedSearchList()" onsearch="UnSelectedSearchList()"
                                                MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstOtltsNongranted" runat="server" Visible="false" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                            <asp:ListBox ID="lstOtltsNongranted1" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                        </div>

                                        <div class="col-2 col-md-2 pt-5">
                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddOne2" runat="server" CssClass="btn btn-sm" OnClick="BtnAdd_Click">
		                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                            </div>

                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnAddAll2" runat="server" CssClass="btn btn-sm" OnClick="BtnAddall_Click">
		                                                             <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                </asp:LinkButton>
                                            </div>

                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveAll2" runat="server" CssClass="btn btn-sm" OnClick="BtnRemoveall_Click">
		                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>

                                            <div class="form-group text-center">
                                                <asp:LinkButton ID="btnRemoveOne2" runat="server" CssClass="btn btn-sm" OnClick="Btnremove_Click">
		                                                            <i class="fa fa-2x fa-angle-left text-info"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>

                                        <div class="col-5 col-md-5">
                                            <span>Hosts for these Locations may NOT be Automatically Reassigned</span>
                                            <asp:TextBox ID="txtFilter2" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedSearchList()" onsearch="SelectedSearchList()" MaxLength="80"
                                                runat="server" placeholder="Search"></asp:TextBox>
                                            <asp:ListBox ID="lstOtltsgranted" runat="server" Visible="false" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                            <asp:ListBox ID="lstOtltsgranted1" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                        </div>
                                    </asp:Panel>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12">
                                            <span class="text-bold">Assigned Host</span>
                                            <div id="dvHostActive" runat="server">
                                                <ig:WebDataGrid ID="wdgPlayer" runat="server" Width="100%" Height="300px" AutoGenerateColumns="False"
                                                    Border="1" key="pdID" StyleSetName="Default" OnInitializeRow="wdgPlayer_InitializeRow">
                                                    <Columns>
                                                        <ig:BoundDataField DataFieldName="HostName" Width="45%" Key="HostName">
                                                            <Header Text="Host"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="Name" Width="35%" Key="Name">
                                                            <Header Text="Host Type"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:TemplateDataField Key="pdID" Width="20%">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lnkDeleteHost" CssClass="lnkDeleteHost" CommandArgument='<%# Eval("pdID") %>'
                                                                    runat="server" OnClick="lnkDeleteHost_Click" Text="Delete"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </ig:TemplateDataField>
                                                    </Columns>
                                                    <Behaviors>
                                                        <ig:Filtering>
                                                        </ig:Filtering>
                                                    </Behaviors>
                                                    <Templates>
                                                    </Templates>
                                                </ig:WebDataGrid>
                                            </div>

                                            <div id="dvHostHistory" runat="server" visible="false">
                                                <ig:WebDataGrid ID="wdgHistory" runat="server" Width="100%" Height="300px" AutoGenerateColumns="false"
                                                    Border="1" Key="ID" StyleSetName="Default">
                                                    <Columns>
                                                        <ig:BoundDataField DataFieldName="HostName" Width="30%" Key="HostName">
                                                            <Header Text="Host"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="HostType" Width="30%" Key="HostType">
                                                            <Header Text="Host Type"></Header>
                                                        </ig:BoundDataField>
                                                        <ig:BoundDataField DataFieldName="AssignmentDate" Width="40%" Key="AssignmentDate"
                                                            DataFormatString="{0:MM/dd/yyyy HH:mm}">
                                                            <Header Text="Assignment Date"></Header>
                                                        </ig:BoundDataField>
                                                    </Columns>
                                                    <Behaviors>
                                                        <ig:Filtering>
                                                        </ig:Filtering>
                                                    </Behaviors>
                                                    <Templates>
                                                    </Templates>
                                                </ig:WebDataGrid>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="lblPlayerMessage" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:LinkButton ID="lnkActive" OnClick="lnkActive_Click" CssClass="btn btn-sm btn-primary" runat="server" Enabled="true" Text="Active" />
                                    <asp:LinkButton ID="lnkHistory" OnClick="lnkHistory_Click" CssClass="btn btn-sm btn-primary" runat="server" Enabled="true" Text="History" />
                                    <asp:Button ID="btnPlayerSave" runat="server" OnClick="btnPlayerSave_Click"
                                        CssClass="btn btn-sm btn-info" Text="Save" />
                                    <asp:Button ID="btnPlayerCancel" runat="server" OnClick="btnPlayerCancel_Click"
                                        CssClass="btn btn-sm btn-secondary" Text="Cancel" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlUploadAssignmnet" runat="server" visible="false" class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body" style="min-height: 500px;">
                                    <div class="row form-group">
                                        <div class="col-6 col-md-6">
                                            <span class="text-bold">Upload Assignment List</span>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-6 col-md-5">
                                            <span class="text-bold">Browse to and Select Host player Assignment List</span><br />
                                            <asp:FileUpload ID="fileUpload" runat="server" />
                                            <asp:DropDownList runat="server" ClientIDMode="Static" ID="ddlPreviousAssignments" Style="display: none;" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlPreviousAssignments_SelectedIndexChanged" />
                                        </div>
                                        <div class="col-6 col-md-6">
                                            <asp:RadioButton ID="rdbProcessNew" runat="server" GroupName="rdbProcessType" Text="Upload New Assignment List"
                                                Checked="True" onClick="javascript:ShowHideUploadFeature('rdbProcessNew');" /><br />
                                            <asp:RadioButton ID="rdbProcessOld" runat="server" GroupName="rdbProcessType" Text="Process Previously Uploaded Assigment List"
                                                onClick="javascript:ShowHideUploadFeature('rdbProcessOld');" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12 text-center">
                                            <PBControl:LoyaltyProgressBar runat="server" ID="WCFProgressBar" Height="20" Visible="true"
                                                Width="350" Interval="100" HideProgressBar="false" DefaultEmptyText="" RequestUrl="Handlers/ProgressBarHandler.ashx" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-12 col-md-12 text-center">
                                            <asp:Label ID="errorMsg" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <asp:Panel runat="server" ID="pnlUploadAssignmnetHistory" class="col-12 col-md-12">
                                            <asp:GridView runat="server" ID="grdUploadAssignmnetHistory" AllowPaging="False"
                                                Visible="False" CssClass="ReturngridView" PagerSettings-Visible="True" AutoGenerateColumns="False"
                                                DataKeyNames="ID" ShowHeader="True" ShowFooter="false" GridLines="None" Width="100%">
                                                <Columns>
                                                    <asp:BoundField HeaderText="Upload ID" DataField="ID" />
                                                    <asp:BoundField HeaderText="Total Records" DataField="TotalRecords" />
                                                    <asp:BoundField HeaderText="Status" DataField="Status" />
                                                    <asp:BoundField HeaderText="Processed" DataField="Processed" />
                                                    <asp:BoundField HeaderText="Failed" DataField="Failed" />
                                                    <asp:BoundField HeaderText="Unprocessed" DataField="Unprocessed" />
                                                    <asp:BoundField HeaderText="Last Process Date" DataField="LastProcessDate" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </div>
                                </div>

                                <div class="row form-group">
                                    <div class="col-12 col-md-12 text-center">
                                        <asp:Label ID="lblHostUpload" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>
                                <div class="card-footer text-right">
                                    <asp:Button ID="imgUploadStart" runat="server" CssClass="btn btn-sm btn-info" Text="Upload"
                                        OnClick="imgUploadStart_OnClick" />
                                    <asp:Button ID="imgUploadReset" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel"
                                        OnClick="imgUploadReset_OnClick" />
                                </div>
                            </div>
                        </div>
                    </div>

                    <div id="pnlUploadPrimaryHost" runat="server" visible="false" class="row form-group">
                        <div class="col-12">
                            <div class="card">
                                <asp:UpdatePanel ID="UpdPanelPrimaryHost" runat="server">
                                    <ContentTemplate>
                                        <div class="card-body" style="min-height: 500px;">
                                            <div class="row form-group">
                                                <div class="col-6 col-md-6">
                                                    <span class="text-bold">Upload Primary Host List</span>
                                                </div>
                                            </div>

                                            <div class="row form-group">
                                                <div class="col-6 col-md-6">
                                                    <span class="text-bold">Browse to select primary host list</span><br />
                                                    <asp:FileUpload ID="fileUploadPrimary" runat="server" AllowMultiple="false" accept=".xlsx" />
                                                </div>
                                                <div class="col-6 col-md-6">
                                                    <a href="SampleDownloads/Host/BulkPrimaryHost.xlsx" style="cursor: pointer; font-weight: 500" target="_blank" title="Download Sample">Download Sample</a>

                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-12 col-md-12 text-center">
                                                    <asp:Label ID="lblPrimaryHostUpload" runat="server" ForeColor="Red"></asp:Label>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <asp:Panel runat="server" ID="pnlUploadPrimaryHostHistory" CssClass="col-12 col-md-12">
                                                    <asp:GridView runat="server" ID="grdUploadPrimaryHostHistory" AllowPaging="False"
                                                        Visible="False" PagerSettings-Visible="True" AutoGenerateColumns="False"
                                                        DataKeyNames="ID" ShowHeader="True" ShowFooter="false" GridLines="None" Width="100%" CssClass="table table-head-fixed text-nowrap">
                                                        <Columns>
                                                            <asp:BoundField HeaderText="Upload ID" DataField="ID" />
                                                            <asp:BoundField HeaderText="Total Records" DataField="TotalRecords" />
                                                            <asp:BoundField HeaderText="Status" DataField="Status" />
                                                            <asp:BoundField HeaderText="Processed" DataField="Processed" />
                                                            <asp:BoundField HeaderText="Failed" DataField="Failed" />
                                                            <asp:BoundField HeaderText="Unprocessed" DataField="Unprocessed" />
                                                            <asp:BoundField HeaderText="Last Process Date" DataField="LastProcessDate" />
                                                        </Columns>
                                                    </asp:GridView>
                                                    <div id="divPrimaryHostErrors" runat="server" visible="false" style="height: 500px; overflow-y: auto;">
                                                        <asp:GridView runat="server" ID="grdPrimaryHostErrors" Width="100%" GridLines="None" AutoGenerateColumns="False" CssClass="table table-head-fixed text-nowrap">
                                                            <Columns>
                                                                <asp:BoundField DataField="PlayerNumber" HeaderText="Player Number" ItemStyle-Width="15%" />
                                                                <asp:BoundField DataField="HostID" HeaderText="Host ID" ItemStyle-Width="8%" />
                                                                <asp:TemplateField HeaderText="Host Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblHostName" runat="server" Text='<%# String.Format("{0} {1}", Eval("HostFirstName"), Eval("HostLastName"))%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:BoundField DataField="CorpProp" HeaderText="Corp Prop" ItemStyle-Width="11%" />
                                                                <asp:BoundField DataField="Action" HeaderText="Action" ItemStyle-Width="7%" />
                                                                <asp:BoundField DataField="ReasonForFailure" HeaderText="Reason for Failure" ControlStyle-Width="48%" />
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </div>

                                        <div class="card-footer text-right">
                                            <asp:Button ID="btnUploadPrimary" runat="server" CssClass="btn btn-sm btn-info" Text="Upload"
                                                OnClick="btnUploadPrimary_OnClick" />
                                            <asp:Button ID="btnResetPrimary" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel"
                                                OnClick="btnResetPrimary_OnClick" />
                                        </div>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:PostBackTrigger ControlID="btnUploadPrimary" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                    <div>
                        <asp:UpdateProgress ID="UpdProgressPrimaryHost" runat="server" AssociatedUpdatePanelID="UpdPanelPrimaryHost">
                            <ProgressTemplate>
                                <div class="progress_loader">
                                    <img src="Images/ProgressBar_Green.gif" alt="Images/ajax-loader-black.gif" height="100px" width="400px" style="background: #E6E6E6" /></span>
                                </div>
                            </ProgressTemplate>
                        </asp:UpdateProgress>
                    </div>
                </div>
                <asp:HiddenField ID="hidPlayerID" runat="server" />
                <asp:HiddenField ID="hidPlayerHostID" runat="server" />
                <asp:HiddenField ID="hidHostTypeID" runat="server" />
                <asp:HiddenField ID="hidPlayerTypeID" runat="server" />
                <asp:HiddenField ID="hidLocationID" runat="server" />
                <asp:HiddenField ID="hidFlagID" runat="server" />
                <asp:HiddenField ID="hidHostID" runat="server" />
                <asp:HiddenField ID="hidPrevAssignedHostUploadID" runat="server" />
            </div>
        </div>
    </div>

    <div id="divAlertPopUp" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Notification</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <div class="modal-body">
                    <div class="row">
                        <div class="form-group col-12 col-md-12 text-center">
                            <asp:Label ID="lblConfirm" runat="server"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <asp:Button ID="btnHostAdd" OnClick="btnHostAdd_Click" runat="server" CssClass="btn btn-sm btn-info"
                                Text="OK" />
                            <asp:Button ID="ImageButton2" runat="server" OnClientClick="dismissPop();" CssClass="btn btn-sm btn-secondary"
                                Text="Cancel" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <%--Modal for Error Popup--%>
    <div id="mdlErrorMsg" class="modal fade" role="dialog">
        <div class="modal-dialog modal-lg">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Error</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="HideErrorPopup();">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>

                <div class="modal-body">
                    <asp:Label ID="lblMessage" runat="server"></asp:Label>
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" language="javascript">

        var playerName = $('#<%=lblPlayerName.ClientID %>').html();
        var playerId = $('#<%=lblPlayerUnvID.ClientID %>').html();
        var playerHostID = $('#<%=hidPlayerHostID.ClientID %>').val();

        function LaunchAlertPopUp() {
            $("#divAlertPopUp .modal-title").html('Notification');
            $("#divAlertPopUp").modal({ backdrop: 'static', keyboard: false });

        }

        function UnSelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstOtltsNongranted1.ClientID %>');
            var tb = document.getElementById('<%= txtFilter1.ClientID %>');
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

        function SelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstOtltsgranted1.ClientID %>');
            var tb = document.getElementById('<%= txtFilter2.ClientID %>');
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

        function validateHost() {
            var ddHost = $('#<%=ddlHost.ClientID %> option:selected').text();
            if (ddHost == null || ddHost.length === 0) {
                document.getElementById("lblPlayerMessage").style.display = "block";
                return false;
            }

            var confirmText = "Are you sure you want to Add host, " + $('#<%=ddlHost.ClientID %> option:selected').text() + " to Player " + playerName + " ?";
            $('#<%=lblConfirm.ClientID %>').html(confirmText);

            LaunchAlertPopUp();
            return false;
        }

        function onRowSelectionChanged(sender, eventArgs) {
            var rows = eventArgs.getSelectedRows();
            var selectedRow = rows.getItem(0);
            if (selectedRow) {
                selectedDataKey = selectedRow.get_dataKey();
            }
        }

        function HideAndShowAddHost() {
            $("#divAddHost").toggle();
        }

        function ShowHideUploadFeature(rdbCtrl) {
            if (rdbCtrl == 'rdbProcessNew') {
                $('#ddlPreviousAssignments').hide();
                $('#ctl00_ContentPlaceHolder1_fileUpload').show();
                $('#ctl00_ContentPlaceHolder1_imgUploadStart').attr('src', 'Images/upload.jpg');
            } else {
                $('#ddlPreviousAssignments').show();
                $('#ctl00_ContentPlaceHolder1_fileUpload').hide();
                $('#ctl00_ContentPlaceHolder1_imgUploadStart').attr('src', 'Images/reprocess.jpg');
            }
        }

        $('select[id*="ddlPreviousAssignments"]').on('change', function () {
            $('div[id*="pnlUploadAssignmnetHistory"]').hide();
        });

        $('input:radio[id*="rdbProcessNew"], input:radio[id*="rdbProcessOld"]').on('change', function () {
            $('div[id*="pnlUploadAssignmnetHistory"]').hide();
        });

        function ShowErrorPopup(title) {
            $("#mdlErrorMsg .modal-title").html(title);
            $("#mdlErrorMsg").modal({ backdrop: 'static', keyboard: false });
        }

        function HideErrorPopup() {
            $('#mdlErrorMsg').modal('hide');
        }
    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel="CommonPopup_Cancel" Visible="false" />

</asp:Content>
