<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="~/ExclusionPlans.aspx.cs" Inherits="ATI.Loyalty.WebApp.ExclusionPlans" MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="JS/jquery.min.js"></script>
    <link href="CSS/doorman.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .pad-bottom10px {
            padding-bottom: 10px;
        }

        .gvPropertyGridHeader {
            height: 34px;
            text-align: left !important;
            padding-left: 6px !important;
        }

        tbody > tr > td.igg_ActiveCell {
            border: solid 1px transparent;
        }
    </style>
    <script type="text/javascript">
        function SpinButtonClick() {

        }
    </script>

</asp:Content>
<asp:Content ID="ExclusionPlans" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <script language="javascript">
        $(document).ready(function () {
            $('.ig-dialog .ig_Header').addClass('bg-color');
        })

        function SuccessMessage(msg, redirection) {
            var maskHeight = $(document).height();
            var maskWidth = $(window).width();
            $('#mask').css({ 'width': maskWidth, 'height': maskHeight });

            $('#mask').fadeIn(1000);
            $('#mask').fadeTo("slow", 0.5);

            document.getElementById('dvDilog').style.display = 'block';
            document.getElementById('messagearea').innerHTML = msg;
            document.getElementById("<%=hdnRedirectionEnabled.ClientID%>").value = redirection;
        }

        function Close() {
            $("#dvDilog").addClass("displayNone");
            $("#messagearea").text('');
            return false;
        }
    </script>

    <asp:Panel ID="pnlExcludedGrid" runat="server">
        <div class="main-content">
            <asp:HiddenField ID="hidActiveFilter" runat="server" />
            <div style="height: 6px;" class="NewLine">
            </div>
            <div style="height: 6px;" class="NewLine">
            </div>
            <div class="SubHeader RevColor H26" runat="server" id="subheader">
                <span class="GoLeft">Exclusion Plans</span>
                <asp:ImageButton ID="btnAddExclusionPlans" runat="server" AlternateText="Add"
                    CssClass="GoRight" ImageUrl="~/Images/AddEvent.png" ToolTip="Add Exclusion Plans" OnClick="btnAddExclusionPlans_Click" />
            </div>
            <div>
                <asp:Panel ID="pnlExclusionPlan" runat="server" Width="100%" Height="650">
                    <div style="clear: both; height: 10px;">
                    </div>
                    <div id="dropDestination" class="NewLine">
                        <ig:WebDataGrid ID="wdgExclusionPlan" runat="server" Width="99.8%" Height="500px" Border="0"
                            CellPadding="0" DataKeyFields="ExclusionPlanId" StyleSetName="Default" InitialDataBindDepth="-1" OnDataFiltering="wdgExclusionPlan_DataFiltering"
                            AutoGenerateBands="False" AutoGenerateColumns="False" EnableDataViewState="True" EnableAjax="false" OnInitializeRow="wdgExclusionPlan_InitializeRow">
                            <Columns>
                                <ig:BoundDataField DataFieldName="ExclusionPlanId" Key="ExclusionPlanId" Width="0%" Hidden="true">
                                    <Header Text="Exclusion Plan Id"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="ExclusionPlanName" Key="ExclusionPlanName" Width="40%">
                                    <Header Text="Exclusion Plan Name"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="Property" Key="Property" Width="19%">
                                    <Header Text="Property"></Header>
                                </ig:BoundDataField>
                                <ig:BoundDataField DataFieldName="Expiration" Key="Expiration" Width="20%">
                                    <Header Text="Expiration"></Header>
                                </ig:BoundDataField>
                                <ig:TemplateDataField Key="SortOrder" Width="10%">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td rowspan="2" style="width: 100px;"><%#Eval("SortOrder")%></td>
                                                <asp:HiddenField runat="server" ID="hdnSortOrder" Value='<%# Eval("SortOrder") %>' />
                                                <td>
                                                    <asp:ImageButton ID="imgbtnup" CommandArgument="up" OnClick="imgbtnup_Click" runat="server" ImageUrl="~/Images/up.png" AlternateText="up" /></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:ImageButton ID="imgbtnDown" CommandArgument="down" runat="server" OnClick="imgbtnup_Click" AlternateText="down" ImageUrl="~/Images/down.png" /></td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <Header Text="Priority"></Header>
                                </ig:TemplateDataField>
                                <%--<ig:BoundDataField DataFieldName="SortOrder" Key="SortOrder" >
                                    <Header Text="Priority"></Header>
                                </ig:BoundDataField>--%>
                                <ig:TemplateDataField Key="Edit" Width="10%">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="btnEditExclusionPlan" runat="server" ImageUrl="~/Images/buttonEdit.png" OnClick="btnEditExclusionPlan_Click" />
                                        <asp:ImageButton ID="imgbtnDelete" runat="server" AlternateText="Delete" Height="27px" OnClick="imgbtnDelete_Click"
                                            ImageUrl="~/Images/buttonDeleteGrid.png" />
                                        <asp:HiddenField ID="hdnExclusionID" runat="server" Value='<%# Eval("ExclusionPlanID")%>' />
                                    </ItemTemplate>
                                    <Header Text=""></Header>
                                </ig:TemplateDataField>
                            </Columns>
                            <Behaviors>
                                <ig:Sorting>
                                </ig:Sorting>
                                <ig:Activation Enabled="true" />
                                <ig:Filtering EnableInheritance="True">
                                </ig:Filtering>
                                <%--<ig:Paging PagerAppearance="Bottom" PagerMode="NumericFirstLast" PageSize="15" EnableInheritance="true" FirstPageText="First" LastPageText="Last">
                                </ig:Paging>--%>
                                <ig:ColumnResizing Enabled="true">
                                </ig:ColumnResizing>
                                <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                </ig:Selection>
                            </Behaviors>
                            <EmptyRowsTemplate>
                                <span>No Data Found</span>
                            </EmptyRowsTemplate>
                        </ig:WebDataGrid>
                    </div>
                    <div style="clear: both; height: 10px;">
                    </div>
                </asp:Panel>
            </div>
            <asp:HiddenField ID="hdnPlanID" runat="server" />
            <asp:HiddenField ID="hidSourceID" runat="server" />
            <asp:HiddenField ID="hidTargetID" runat="server" />
            <div class="" style="padding: 5px; margin-top: -135px;">
                <asp:LinkButton ID="btnActive" runat="server" CssClass="LINKON1" Style="margin-left: 1px; margin-right: 10px;" OnClick="btnActive_Click">Active</asp:LinkButton>|
                <asp:LinkButton ID="btnInactive" runat="server" CssClass="LINKON1" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnInactive_Click">Inactive</asp:LinkButton>|
                <asp:LinkButton ID="btnAll" runat="server" CssClass="LINKON1" Style="margin-left: 10px; margin-right: 10px;" OnClick="btnAll_Click">All</asp:LinkButton>
            </div>
            <asp:LinkButton ID="btnDD" runat="server" CssClass="hide" OnClick="btnDD_Click"></asp:LinkButton>
        </div>
        <ig:WebDialogWindow ID="wdgConfiramationPopup" runat="server" Height="200px" Modal="True"
            Moveable="False" Width="500px" WindowState="Hidden" InitialLocation="Centered"
            CssClass="">
            <ContentPane>
                <Template>
                    <div style="clear: both; height: 40px;">
                    </div>
                    <div style="clear: both; text-align: center; height: 65px;">
                        <asp:Label runat="server" ID="lblconfirmText" Text=""></asp:Label>
                    </div>
                    <div align="center">
                        <table>
                            <tr>
                                <td>
                                    <asp:Button CssClass="GoRight btn small" ID="btnNo" Text="No" runat="server" OnClick="btnNo_Click" />
                                    <asp:Button CssClass="GoLeft btn small" ID="btnConfirm" Text="Yes" runat="server"
                                        OnClick="btnConfirm_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </Template>
            </ContentPane>
            <Header CaptionText="Exclusion Plan" CssClass="bg-color">
                <CloseBox Visible="False"></CloseBox>
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
            <AutoPostBackFlags WindowStateChange="On"></AutoPostBackFlags>
        </ig:WebDialogWindow>

    </asp:Panel>
    <asp:Panel ID="pnlAddExcludedPlans" runat="server" Visible="false">
        <div class="SubHeader RevColor H26">
            <div id="dvExclusionPlanEdit" runat="server" class="pull-left">
                Exclusion Plans - New Exclusion
            </div>
        </div>
        <div class="clearfix MidContentData " style="height: 570px;">
            <table style="width: 80%; margin: 5px 10px 10px 10px;">
                <tr>
                    <td colspan="2">
                        <label style="display: block;" class="pad-bottom10px">
                            Exclusion Plan Name:<span class="red">*</span></label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtExclusionPlanName" class="form-control" runat="server" Width="425px"></asp:TextBox>
                        <asp:HiddenField ID="hdnExclusionNewPlanId" runat="server" />

                    </td>
                    <td class="pad-bottom10px">
                        <asp:CheckBox ID="chkGroupActive" Checked="false" runat="server" Text="Active" Width="80px" CssClass="GoLeft" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2" class="auto-style1">
                        <label style="display: block;">
                            Expiration:</label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table>
                            <tr>
                                <td>
                                    <label style="display: block; margin-bottom: 8px;">Value:<span class="red">*</span></label>
                                </td>
                                <td style="padding-left: 10px;">
                                    <asp:TextBox ID="txtValue" class="form-control numeric" Width="115px" runat="server" MaxLength="3" />
                                </td>
                                <td style="padding-left: 10px;">
                                    <label style="display: block; margin-bottom: 8px;">Timeframe:<span class="red">*</span></label>
                                </td>
                                <td style="padding-left: 10px;">
                                    <asp:DropDownList ID="ddlTimeframe" class="form-control" runat="server" Width="180px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                        </table>
                    </td>

                </tr>

                <tr runat="server" id="trExclusionProperty" style="height: 300px;">
                    <td colspan="2">
                        <label style="display: block;" class="pad-bottom10px">
                            Property:<span class="red">*</span></label>
                        <div style="background-color: #000000; font-weight: bold; color: white; height: 30px; width: 600px;">
                            <table>
                                <tr>
                                    <td style="width: 268px">Property Name</td>
                                    <td style="width: 268px;">Code</td>
                                    <td>
                                        <div style="margin-left: 26px;">
                                            <asp:ImageButton ImageUrl="Images/AddEvent.png" ID="btnAddProperty" alt="Add" runat="server" OnClick="btnAddProperty_Click" Style="cursor: pointer;" />
                                        </div>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div style="width: 625px; height: 150px; overflow: auto;">
                            <asp:GridView ID="gvPropertyDetails" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvPropertyDetails_RowDataBound"
                                ShowHeader="False" ShowFooter="False" Width="600px" OnRowCommand="gvPropertyDetails_RowCommand" OnRowDeleting="gvPropertyDetails_RowDeleting">

                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnCorpProc" runat="server" Value='<%#Eval("CorpProp")%>' />
                                            <asp:HiddenField ID="hdnPropertyName" runat="server" Value='<%#Eval("PropertyName")%>' />
                                            <asp:HiddenField ID="hdnExclusionPlanId" runat="server" Value='<%#Eval("ExclusionPlanID")%>' />
                                            <asp:DropDownList ID="ddlPropertyName" runat="server" DataTextField="PropertyID" Width="250px" ClientIDMode="Static" AutoPostBack="true" OnSelectedIndexChanged="ddlPropertyName_SelectedIndexChanged" Style="margin: 5px 0;" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:HiddenField ID="hdnDapPlanID" runat="server" Value='<%#Eval("DapPlanID")%>' />
                                            <asp:DropDownList ID="ddlCode" ClientIDMode="Static" DataTextField="StatusCodeId" Style="margin: 5px 0;" runat="server" Width="250px" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField Visible="false">
                                        <ItemTemplate>
                                            <asp:Label Style="display: none;" ID="lblPropertyID" runat="server" DataTextField="PropertyID" />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField HeaderText="SortOrder" Visible="false" />
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton runat="server" ClientIDMode="Static" ID="btnSaveProperty" ImageUrl="~/Images/save-iconNew.jpg" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Save" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:ImageButton runat="server" ClientIDMode="Static" ID="btnDeleteProperty" ImageUrl="~/Images/buttonDeleteGrid.png" ToolTip="Delete Property" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" CommandName="Delete" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>No Record Available</EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style1" colspan="2">
                        <asp:Label Style="display: block; width: 100%; padding-top: 25px;" ID="lblPriority" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlCommand" runat="server" CssClass="NewLine mrgn-rght10px">
                <div class="GoLeft" style="width: 45%;">
                    <asp:Label ID="lblMessage" runat="server" CssClass="NewLine GoLeft" Style="margin-left: 10px; margin-top: 8px; color: Red;"></asp:Label>
                </div>
                <div class="float-right" style="width: 50%; margin-top: 80px; margin-right: -60px;">
                    <asp:Button ID="btnCancel" runat="server" CssClass="btn small" Text="Cancel"
                        OnClick="btnCancel_Click" />
                    <asp:Button ID="btnSave" runat="server" CssClass="btn small" Text="Save"
                        OnClick="btnSave_Click" />
                </div>
            </asp:Panel>
        </div>
        <div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 200px; width: 400px; top: 17%; left: 40%; border: 0" class="window">

            <div class="popup-header bg-color" id="dvpopupheader">
                Exclusion Plan
            </div>
            <div id="loginmodal" style="margin-top: 13%">

                <div id="messagearea" style="text-align: center;">
                </div>
                <div id="buttonarea" style="margin-top: 15%">

                    <table width="37%" height="30" border="0" align="right" cellpadding="0" cellspacing="0">
                        <tr>
                            <td width="52%">
                                <asp:Button runat="server" ID="btnClose" CssClass="btn small" Style="margin-right: 20px;" Text="OK" OnClick="btnClose_Click" />
                            </td>
                        </tr>
                    </table>

                </div>
            </div>
        </div>
        <div id="mask">
        </div>
        <asp:HiddenField ID="hdnRedirectionEnabled" Value="1" runat="server" />

        <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>

        <script type="text/javascript">
            $(function () {
                $('.inner_content_divScroll').slimScroll({
                    height: '150px'
                });
            });</script>
        <script type="text/javascript">

            function isNumber() {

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

                isNumber();
            });
        </script>


    </asp:Panel>
    <script type="text/javascript">
        var _dd;
        var rowToMove;
        Sys.Application.add_load(app_loaded);

        function EnableGridControl() {
            $('#ddlPropertyName').prop('disabled', false);
            $('#ddlCode').prop('disabled', false);
            $('#btnSaveProperty').prop('disabled', false);
            $('#btnDeleteProperty').prop('disabled', false);
        }

        function app_loaded() {
            _dd = new $IG.DragDropBehavior();
            _dd.get_events().addDragMoveHandler(move);
            _dd.get_events().addDropHandler(drop);


            var datagrid = $find("<%= wdgExclusionPlan.ClientID %>");
            if (datagrid != null) {
                var datagridrows = datagrid.get_rows();

                var count = datagridrows.get_length();

                for (var i = 0; i < count; i++) {
                    var row = datagridrows.get_row(i).get_element();
                    _dd.addSourceElement(row);
                    _dd.addTargetElement(row);
                }
            }
        }

        function move(sender, eventArgs) {
            var datagrid = $find("dropDestination");

            var manager = eventArgs.get_manager();


            var targetRow = manager.get_target().element;

            //  targetRow.style.color = "red"
        }

        function drop(sender, eventArgs) {
            var source = eventArgs.get_manager().get_source().element;

            var id;

            var manager = eventArgs.get_manager();

            var targetRow = manager.get_target().element;

            //   alert(source.rowIndex);

            // alert(targetRow.rowIndex);

            var hiddenfield3 = document.getElementById("<%= hidTargetID.ClientID %>");
            hiddenfield3.value = targetRow.cells[0].innerHTML;

            $get("<%= hidSourceID.ClientID %>").value = source.cells[0].innerHTML;
            __doPostBack("ctl00$ContentPlaceHolder1$btnDD", "");
        }        
    </script>
</asp:Content>
