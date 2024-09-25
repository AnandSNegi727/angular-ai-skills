<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true"
    CodeBehind="AwardAdjustInventory.aspx.cs" Inherits="ATI.Loyalty.WebApp.AwardAdjustInventory" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updDashTransaction" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div class="row">
                <div class="col-12 col-md-12">
                    <div class="card card-outline card-info">
                        <div class="card-header">
                            <h3 class="card-title"><%= Localize("ADJUST_PRIZE_INVENTORY") %></h3>
                            <div class="card-tools">
                                <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                    <i class="fas fa-expand"></i>
                                </button>
                            </div>
                        </div>
                        <asp:Panel ID="pnlAdjustInventory1" runat="server">
                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-3 col-md-3">
                                        <div class="input-group" data-widget="sidebar-search">
                                            <asp:TextBox ID="txtFilter" runat="server" placeholder="Search" onkeyup="EventSearchList()" onsearch="EventSearchList()" TextMode="Search" autocomplete="off" CssClass="form-control form-control-sidebar"></asp:TextBox>
                                            <div class="input-group-append">
                                                <asp:LinkButton ID="btnApplyFilter" runat="server" OnClick="btnApplyFilter_Click" Visible="false" CssClass="btn btn-sidebar" Style="border: 1px solid #8080806b">
                                                    <i class=" fa-1x fas fa-search fa-fw" style="font-size:20px"></i>
                                                </asp:LinkButton>
                                            </div>
                                        </div>
                                        <asp:ListBox ID="lstEvents" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                            Style="height: 465px; border-top: 0;" OnSelectedIndexChanged="lstEvents_SelectedIndexChanged"></asp:ListBox>
                                    </div>
                                    <div class="col-9 col-md-9">
                                        <div class="card">
                                            <div class="card-header">
                                                <h3 class="card-title">
                                                    <asp:Label ID="lblMainTitle" Text='<%$Resources:ADJUST_INVENTORY_HEADER %>' runat="server"></asp:Label></h3>
                                            </div>

                                            <asp:UpdateProgress ID="updateProgress" runat="server">
                                                <ProgressTemplate>
                                                    <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                                                        <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading ..." ToolTip="Loading ..." Style="padding: 10px; position: fixed; top: 40%; left: 60%;" />
                                                    </div>
                                                </ProgressTemplate>
                                            </asp:UpdateProgress>


                                            <asp:Panel runat="server" ID="pnlAdjustInventory">
                                                <div class="card-body">

                                                    <div class="form-group">
                                                        <div class="row" style="margin-top: 10px">
                                                            <div class="col-lg text-right">
                                                                <asp:LinkButton ID="lnkPrizesPrint" runat="server" CssClass="btn btn-tool bg-info" ToolTip='<%$Resources:PRINT_PDF %>' Visible="false" OnClientClick="javascript:window.print();return false;">
                                            <i class="fa fa-print"></i>     
                                                                </asp:LinkButton>
                                                            </div>
                                                        </div>
                                                    </div>


                                                    <div class="row">
                                                        <div class="col-lg-12 col-md-12">
                                                            <asp:Panel runat="server" ID="pnlAdjustInventoryRight">

                                                                <div class="row table-responsive p-0" style="height: 310px">
                                                                    <asp:GridView runat="server" ID="grdAdjustInventory" AutoGenerateColumns="False"
                                                                        DataKeyNames="ID" CellSpacing="5" EmptyDataText='<%$Resources:NO_PRIZE %>'
                                                                        ShowHeader="true" GridLines="None" Width="100%" OnRowDataBound="grdAdjustInventory_OnRowDataBound" CssClass="table text-nowrap">
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderText='<%$Resources:PRIZE %>'>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblPrizeName" runat="server" Text='<%#Eval("Name")%>'></asp:Label>
                                                                                    <asp:HiddenField ID="hdnName" runat="server" Value='<%#Eval("Name")%>' />
                                                                                    <asp:HiddenField ID="hdnID" runat="server" Value='<%#Eval("ID")%>' />
                                                                                    <asp:HiddenField ID="hdnEventDefinitionID" runat="server" Value='<%#Eval("EventDefinitionID")%>' />
                                                                                    <asp:HiddenField ID="hdnEventPrizeID" runat="server" Value='<%#Eval("EventPrizeID")%>' />
                                                                                </ItemTemplate>
                                                                                <ItemStyle CssClass="borderView" Width="100%"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="<%$Resources:QUANTITY %>">
                                                                                <ItemTemplate>
                                                                                    <asp:TextBox runat="server" ID="txtQty"
                                                                                        onkeypress="return (event.charCode == 8 || event.charCode == 0) ? null : (event.charCode == 45 || (event.charCode >= 48 && event.charCode <= 57))"
                                                                                        onchange="CalculateTotalQty();" onpaste="return false" Text="0" Width="80px" Style="text-align: right"
                                                                                        CssClass="form-control"></asp:TextBox>
                                                                                </ItemTemplate>
                                                                                <ItemStyle CssClass="col-2" />
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText='<%$Resources:TYPE %>'>
                                                                                <ItemTemplate>
                                                                                    <asp:DropDownList runat="server" ID="ddlAdjustmentType" Width="120px" CssClass="form-control btn-sm">
                                                                                        <asp:ListItem Selected="True" Text="<%$Resources:ON_HAND %>" Value="O"></asp:ListItem>
                                                                                        <asp:ListItem Text='<%$Resources:DROP_SHIP %>' Value="D"></asp:ListItem>
                                                                                    </asp:DropDownList>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText='<%$Resources:REASON %>'>
                                                                                <ItemTemplate>
                                                                                    <asp:DropDownList ID="ddlAdjustReason" runat="server" Width="120px" CssClass="form-control" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <ItemTemplate>
                                                                                    <div class="btn-group-lg">

                                                                                        <asp:LinkButton ID="lnkViewPrize" runat="server" CssClass="btn btn-secondary" OnClick="lnkViewPrize_Click" ToolTip="<%$Resources:VIEW %>">
                                                                                         <i class="fa fa-search"></i>
                                                                                        </asp:LinkButton>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                                <ItemStyle Width="40px"></ItemStyle>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </div>
                                                            </asp:Panel>
                                                        </div>

                                                    </div>

                                                    <div class="row pt-3 justify-content-center" style="margin-top: 15px">
                                                        <div class="col-10 alert alert-success alert-dismissible" runat="server" visible="false" id="successmessage">
                                                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                            <asp:Label ID="lblSuccessMessage" runat="server"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <div class="row pt-3 justify-content-center" style="margin-top: 15px">
                                                        <div class="col-10 alert alert-danger alert-dismissible" runat="server" visible="false" id="errormessage">
                                                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                            <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                                        </div>
                                                    </div>


                                                </div>
                                                <div class="card-footer text-right">
                                                    <asp:Panel ID="pnlAdjustInventoryCommand" runat="server">

                                                        <asp:Button ID="btnAdjustInventoryCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CANCEL %>"
                                                            OnClick="btnAdjustInventoryCancel_OnClick" />
                                                        <asp:Button ID="btnAdjust" runat="server" OnClick="btnAdjust_Click" CssClass="btn btn-sm btn-info" Text="<%$Resources:ADJUST %>" />
                                                    </asp:Panel>
                                                </div>
                                            </asp:Panel>

                                        </div>
                                    </div>
                                </div>
                            </div>
                            <asp:Label ID="lblAdjustInventoryMessage" runat="server" CssClass="error" Text=""></asp:Label>

                        </asp:Panel>
                    </div>
                </div>
                <%-- Alert model popup --%>

                <div id="dvConfirmPopup" class="modal fade" role="dialog">
                    <div class="modal-dialog modal-lg">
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
                                            <asp:Label ID="lblConfirmMessage" runat="server" />
                                        </div>
                                        <div class="row pt-2" style="padding-left: 40px;">
                                            <div class="col text-danger">
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                            <div class="modal-footer justify-content-center">
                                <asp:Button ID="btnCancel" CssClass="btn btn-secondary" runat="server"
                                    Text="<%$Resources:CANCEL %>" data-dismiss="modal" OnClick="btnCancel_Click" />
                                <asp:Button ID="btnOK" CssClass="btn btn-success" Width="70px" runat="server" OnClick="btnAdjustInventorySave_OnClick" UseSubmitBehavior="False" Text="<%$Resources:OK %>" />


                            </div>

                        </div>
                    </div>
                </div>


                <%-- Event Prize model popup --%>

                <div id="dvEventPrizeDetails" class="modal fade">
                    <div class="modal-dialog modal-lg">
                        <div class="modal-content">
                            <div class="modal-header alert-info">
                                <h4 class="modal-title"><%= Localize("EVENT_PRIZE_DETAIL") %></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true" class="h2">&times;</span>
                                </button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upPrizePreview" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <iframe id="ifrmPreviewPrize" runat="server" frameborder="0" scrolling="no" style="width: 100%; min-height: 520px;"></iframe>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

            </div>

        </ContentTemplate>
    </asp:UpdatePanel>



    <script type="text/javascript">       

        $(document).ready(function () {
            $('.CmdBTN').parent().attr('valign', 'top');
        });

        function CalculateTotalQty() {
            var qty = 0;
            $("#<%=grdAdjustInventory.ClientID %> tr:has(td)").each(function () {
                var controlInTwo = $(this).find("td:eq(1)").find("input[type='text']");

                if (controlInTwo.val() != "" && !isNaN(parseFloat(controlInTwo.val()))) {
                    qty = qty + parseFloat(controlInTwo.val());
                }
            }
            );
            if (qty == 0) { $("#btnAdjust").attr("disabled", true); }
            else {
                $("#btnAdjust").removeAttr("disabled");
            }
        }

        function ShowConfirmPopup(title) {
            $("#dvConfirmPopup .modal-title").html(title);
            $("#dvConfirmPopup").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseConfirmPopup() {
            $('#ConfirmationPopUp').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }

        function ShowEventPrizeDetail() {
            $('#ifrmPreviewPrize').html();            
            $("#dvEventPrizeDetails").modal({ backdrop: 'static', keyboard: false });
        }

        function CloseEventPrizeDetail() {
            $('#dvEventPrizeDetails').modal('hide');
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();

        }

        function EventSearchList() {

            var selectionEl = document.getElementById('<%= lstEvents.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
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



    </script>
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
