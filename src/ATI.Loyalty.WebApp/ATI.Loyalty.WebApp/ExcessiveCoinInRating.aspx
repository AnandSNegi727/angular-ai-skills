<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/ATI.Loyalty.WebApp.Master" CodeBehind="ExcessiveCoinInRating.aspx.cs" Inherits="ATI.Loyalty.WebApp.ExcessiveCoinInRating" EnableEventValidation="false" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="coinInRating" ContentPlaceHolderID="head" runat="server">

    <!-- Bootstrap 4 -->
     <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <script type="text/javascript" language="javascript">
        var IsDataChanged = false;

        function StopParent() {
            parent.IdStopTimer.click();
        }
        function wdgRatingException_Editing_CellValueChanged(sender, eventArgs) {
            IsDataChanged = true;
        }   
        
        function FilterError(msg, title) {               
            $("#dvpopup .modal-title").html(title);
            $("#dvpopup .modal-body").html(msg);
            $("#dvpopup").modal({ backdrop: 'static', keyboard: false });
        }    

        function ShowViewRatingModal(title) {
            $("#dvRatingExceptionDetail .modal-title").html(title);
            $("#dvRatingExceptionDetail").modal({ backdrop: 'static', keyboard: false });
        }

        function ShowAlertPopup(title) {
            $("#alertModalPopup .modal-title").html(title);
            $("#alertModalPopup").modal({ backdrop: 'static', keyboard: false });
           
        }

        function ShowConfirmationPopup(title) {
            $("#alertModalPopup1 .modal-title").html(title);
            $("#alertModalPopup1").modal({ backdrop: 'static', keyboard: false });
        }

        function HideAlertPopup() {
            $('#alertModalPopup').modal('hide');
            closeModalPopup();
        }

        function HideConfirmationPopup() {
            $('#alertModalPopup1').modal('hide');
            closeModalPopup();
        }

        function closeModalPopup() {
            $('body').removeClass('modal-open');
            $('.modal-backdrop').remove();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-fluid">
        <asp:UpdatePanel ID="updExcessiveCoinIn" runat="server" UpdateMode="Always">
            <ContentTemplate>
                <div class="row">
                    <div class="col-12 col-md-12 col-sm-12">
                        <div class="card card-outline card-info">
                            <div class="card-header">
                                <h3 class="card-title">Excessive Coin Rating</h3>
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
                                            <div class="card-header">
                                                <ul class="card-title nav nav-pills">
                                                    <li class="nav-item">
                                                        <asp:LinkButton ID="btnRatingExceptions"  runat="server" Text="<%$Resources:RATING_EXCEPTIONS %>" CssClass="nav-link active" OnClick="btnRatingExceptions_Click" />
                                                    </li>
                                                    <li class="nav-item">
                                                        <asp:LinkButton ID="btnIgnoredRating" runat="server"  CssClass="nav-link" Text="<%$Resources:IGNORED_RATING %>" OnClick="btnIgnoredRating_Click" />
                                                    </li>
                                                    <li class="nav-item">
                                                        <asp:LinkButton ID="btnExceptionHist" runat="server" CssClass="nav-link" Text="<%$Resources:PROCESSED_RATING %>" OnClick="btnExceptionHist_Click" />
                                                    </li>
                                                </ul>
                                            </div>

                                            <div class="card-body" style="min-height: 500px;">

                                                <div class="row form-group">
                                                    <div class="col-4 col-md-4">
                                                        <span><%= Localize("SELECT_PROP") %></span>
                                                        <asp:DropDownList ID="ddlProperty" runat="server" CssClass="form-control form-control-sm searchable"></asp:DropDownList>
                                                    </div>
                                                    <div class="col-4 col-md-4" title="<%= Globalize("AssetNumberMessage") %>">
                                                        <span><%= Localize("MACHINE_ID") %></span>
                                                        <asp:TextBox ID="txtMachineId" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <span><%= Localize("PLAYER_ID") %></span>
                                                        <asp:TextBox ID="txtUnivPlayerId" Text="" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col-4 col-md-4">
                                                        <span>Start Date</span>
                                                        <div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
                                                            <div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-4 col-md-4">
                                                        <span>End Date</span>
                                                        <div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
                                                            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
                                                            <div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
                                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-4 col-md-4 pt-3 mt-1">
                                                        <asp:Button ID="btnSearch"  runat="server" Text="<%$Resources:GET_RESULTS %>" CssClass="btn btn-success btn-sm " OnClick="btnSearch_Click" />
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col-12 col-md-12 text-center">
                                                        <asp:UpdatePanel runat="server" ID="ExcessiveCoinInRatingPanel" UpdateMode="Always">
                                                            <ContentTemplate>
                                                                <asp:Panel ID="PnlRatingException" runat="server" CssClass="scroll-y" Style="min-height: 300px;">
                                                                    <asp:GridView runat="server" ID="grdRatingException" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
                                                                        PageSize="10" CssClass="table table-head-fixed text-nowrap" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5"
                                                                        OnPageIndexChanged="grdRatingException_PageIndexChanged" OnPageIndexChanging="grdRatingException_PageIndexChanging"
                                                                        Height="100%" Width="100%" GridLines="None" OnSelectedIndexChanged="OnSelectedIndexChanged" OnRowDataBound="grdRatingException_RowDataBound"
                                                                        AllowPaging="True">
                                                                        <EmptyDataTemplate>
                                                                            <div class="row">
                                                                                <div class="col text-center">
                                                                                    <label class="text-danger font-weight-bold"><%= Localize("NO_RATING_AVAILABLE") %></label>
                                                                                </div>
                                                                            </div>
                                                                        </EmptyDataTemplate>
                                                                        <Columns>
                                                                            <asp:TemplateField HeaderStyle-Width="5%">
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <asp:CheckBox ID="ChkAll" runat="server" CssClass="ChkAll" onclick="checkAll(this);" />
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="ChkRow" runat="server" CssClass="ChkRow" AutoPostBack="false" onclick="Check_Click(this)" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderStyle-Width="15%">
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center" style="width: 120px">
                                                                                            <%= Localize("PROPERTY_NAME") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <div class="col text-center">
                                                                                        <asp:Label ID="lblPropertyName" Font-Size="Small" runat="server"
                                                                                            ToolTip='<%# Eval("PropertyName")%>'>
                                                                                     <%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>
                                                                                        </asp:Label>
                                                                                        <asp:HiddenField ID="hdnExceptionRatingId" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "OldRatingID").ToString()%>' />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("PLAYER_ID") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <div class="col text-center">
                                                                                        <asp:Label ID="lblUniversalPlayerID" Font-Size="Small" runat="server"
                                                                                            ToolTip='<%# Eval("UniversalPlayerID")%>'>
                                                                                             <%# DataBinder.Eval(Container.DataItem, "UniversalPlayerID").ToString()%>
                                                                                        </asp:Label>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center" style="width: 95px">
                                                                                            <%= Localize("RATING_ID") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <div class="col text-center">
                                                                                        <asp:Label ID="lblRatingID" Font-Size="Small" runat="server"
                                                                                            ToolTip='<%# Eval("RatingID")%>'>
                                                                                            <%# DataBinder.Eval(Container.DataItem, "RatingID").ToString()%>
                                                                                        </asp:Label>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center" style="width: 95px" title="<%= Globalize("AssetNumberMessage") %>">
                                                                                            <%= Localize("MACHINE_ID") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <div class="col text-center">
                                                                                        <asp:Label ID="lblMachineID" Font-Size="Small" runat="server"
                                                                                            ToolTip='<%# Eval("MachineID")%>'>
                                                                                             <%# DataBinder.Eval(Container.DataItem, "MachineID").ToString()%>
                                                                                        </asp:Label>
                                                                                    </div>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("START_DATE") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblStartDateTime" Font-Size="Small" runat="server"
                                                                                        ToolTip='<%# Eval("StartDateTime", "{0:MM/dd/yyyy}") %>' Text='<%# Eval("StartDateTime", "{0:MM/dd/yyyy}") %>'>
                                    
                                                                                    </asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("END_DATE") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblEndDateTime" Font-Size="Small" runat="server"
                                                                                        ToolTip='<%# Eval("EndDateTime", "{0:MM/dd/yyyy}") %>' Text='<%# Eval("EndDateTime", "{0:MM/dd/yyyy}") %>'>                                    
                                                                                    </asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("TIME_PLAYED") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <div class="col text-center">
                                                                                        <asp:Label ID="lblTimePlayed" Font-Size="Small" runat="server"
                                                                                            ToolTip='<%# Eval("TimePlayed")%>'>
                                                                                            <%# DataBinder.Eval(Container.DataItem, "TimePlayed").ToString()%>
                                                                                        </asp:Label>
                                                                                    </div>

                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField>
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("DENOM") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblDenomID" Font-Size="Small" runat="server"
                                                                                        ToolTip='<%# Eval("DenomID" , "{0:n}")%>' Text='<%# Eval("DenomID", "{0:n}") %>'>                                    
                                                                                    </asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>

                                                                            <asp:TemplateField HeaderStyle-Width="10%">
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("CREDITS_WAGERED") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCreditsWagered" Font-Size="Small" runat="server"
                                                                                        ToolTip='<%# Eval("CreditsWagered","{0:n}")%>' Text='<%# Eval("CreditsWagered","{0:n}")%>'>
                                   
                                                                                    </asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderStyle-Width="10%">
                                                                                <HeaderTemplate>
                                                                                    <div class="row">
                                                                                        <div class="col text-center">
                                                                                            <%= Localize("CREDITS_WON") %>
                                                                                        </div>
                                                                                    </div>
                                                                                </HeaderTemplate>
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblCreditsWon" Font-Size="Small" runat="server"
                                                                                        ToolTip='<%# Eval("CreditsWon","{0:n}")%>' Text='<%# Eval("CreditsWon","{0:n}")%>'>                                    
                                                                                    </asp:Label>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                    </asp:GridView>
                                                                </asp:Panel>
                                                            </ContentTemplate>
                                                        </asp:UpdatePanel>
                                                    </div>
                                                </div>

                                                <div class="row form-group">
                                                    <div class="col-12 col-md-12 text-center">
                                                        <asp:Label ID="lblErrorMessage" ForeColor="Red" runat="server"></asp:Label>
                                                    </div>
                                                </div>

                                            </div>

                                            <div class="card-footer text-right">
                                                <asp:Button ID="btnViewDetail" runat="server" CssClass="btn btn-sm btn-primary" Text="<%$Resources:BTN_VIEW %>" OnClick="btnViewDetail_Click" />
                                                <asp:Button ID="btnProcessRating" runat="server" OnClick="btnConfirm_OnClick" CssClass="btn btn-sm btn-info" Text="<%$Resources:BTN_PROCESS_RATING %>" />
                                                <asp:Button ID="btnIgnoreRating" runat="server" OnClick="btnConfirm_OnClick" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:BTN_IGNORE_RATING %>" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <%-- Popup --%>
                <div id="dvRatingExceptionDetail" class="modal fade">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upRatingExceptionDetail" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblratingId" Text="<%$Resources:RATING_ID_COLON %>" runat="server"></asp:Label>
                                                <asp:TextBox ID="txtRatingId" Text="<% =excessiveCoin[0] %>" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-4 col-md-4" title="<%= Globalize("AssetNumberMessage") %>">
                                                <asp:Label ID="lblmachineId" Text="<%$Resources:MACHINE_ID_COLON %>" runat="server" ></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[1] %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblUniversalPlayerId" Text="<%$Resources:UNIVERSAL_ID_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[17] %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblPropertyName" Text="<%$Resources:PROPERTY_NAME_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[18] %>" disabled="disabled" class="form-control-sm form-control" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblstartDate" Text="<%$Resources:START_DATE_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:MM/dd/yyyy hh:mm tt}",excessiveCoin[2]) %>" disabled="disabled" class="form-control-sm form-control" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblendDate" Text="<%$Resources:END_DATE_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:MM/dd/yyyy hh:mm tt}",excessiveCoin[3]) %>" disabled="disabled" class="form-control-sm form-control" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lbltimePlayed" Text="<%$Resources:TIME_PLAYED_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[4] %>" disabled="disabled" class="form-control form-control-sm" /></td>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblDenomID" Text="<%$Resources:DENOM_ID_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:n}",  excessiveCoin[5]) %>" disabled="disabled" class="form-control form-control-sm" /></td>
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblgameID" Text="<%$Resources:GAME_ID_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[6] %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblgameType" Text="<%$Resources:GAME_TYPE_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[7] %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblcreditswagered" Text="<%$Resources:CREDITS_WAGERED_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:n}",  excessiveCoin[8]) %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblcreditsWon" Text="<%$Resources:CREDITS_WON_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:n}",  excessiveCoin[9]) %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblslotActualWin" Text="<%$Resources:SLOT_ACTUAL_WIN_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% = string.Format("{0:n}",  excessiveCoin[10])%>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblslotTheoWin" Text="<%$Resources:SLOT_THEO_WIN_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:n}",  excessiveCoin[11]) %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblstatus" Text="<%$Resources:STATUS_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[12] %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lbljackpotsWon" Text="<%$Resources:JACKPOTS_WON_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:n0}",  excessiveCoin[13]) %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblcreatedBy" Text="<%$Resources:CREATED_BY_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =excessiveCoin[14] %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                            <div class="col-4 col-md-4">
                                                <asp:Label ID="lblcreatedDate" Text="<%$Resources:CREATED_DATE_COLON %>" runat="server"></asp:Label>
                                                <input type="text" value="<% =string.Format("{0:MM/dd/yyyy hh:mm tt}",  excessiveCoin[15]) %>" disabled="disabled" class="form-control form-control-sm" />
                                            </div>
                                        </div>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

                <%-- Alert model popup --%>
                <div id="alertModalPopup" class="modal fade">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div class="row form-group">
                                    <div class="col-12 text-center">
                                        <asp:Label runat="server" ID="lblconfirmText" Text="<%$Resources:MSG_CHANGE_CONFIRM %>"></asp:Label>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-12 text-center">
                                        <asp:Button CssClass="btn btn-sm btn-info" ID="btnOk" Text="OK" runat="server"
                                            OnClick="btnOk_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <%-- Confirmation model popup --%>
                <div id="alertModalPopup1" class="modal fade">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                    <span aria-hidden="true">&times;</span>
                                </button>
                            </div>
                            <div class="modal-body">
                                <div class="row form-group">
                                    <div class="col-12 text-center">
                                        <asp:Label runat="server" ID="lblconfirm" Text="<%$Resources:MSG_CONFIRM_CHANGE%>"></asp:Label>
                                    </div>
                                </div>
                                <div class="row form-group">
                                    <div class="col-12 text-center">
                                        <asp:Button CssClass="btn btn-sm btn-info" ID="btnConfirmClick" Text="<%$Resources:BTN_OK %>" runat="server"
                                            OnClick="btnAgree_OnClick" />
                                        <asp:Button CssClass="btn btn-sm btn-secondary" ID="btnNo" Text="<%$Resources:BTN_CANCEL %>" runat="server"
                                            OnClick="btnNo_OnClick" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>


                <asp:HiddenField ID="hdnCurrentDate" runat="server" Value="" />
                <asp:HiddenField ID="hidDateFormat" runat="server" Value="en-US" />
                <asp:HiddenField ID="hdnSelectedControl" runat="server" />

                </div>
    <script type="text/javascript">

        function checkAll(objRef) {

            var GridView = objRef.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode;

            var inputList = GridView.getElementsByTagName("input");

            for (var i = 0; i < inputList.length; i++) {

                //Get the Cell To find out ColumnIndex

                var row = inputList[i].parentNode.parentNode;

                if (inputList[i].type == "checkbox") {

                    if (objRef.checked) {
                        inputList[i].checked = true;
                    }
                    else {
                        inputList[i].checked = false;
                    }
                }
            }
        }

    </script>

                <script type="text/javascript">

                    function Check_Click(objRef) {
                        //Get the Row based on checkbox
                        var row = objRef.parentNode.parentNode.parentNode;
                        //Get the reference of GridView
                        var GridView = row.parentNode;
                        //Get all input elements in Gridview
                        var inputList = GridView.getElementsByTagName("input");
                        for (var i = 0; i < inputList.length; i++) {
                            //The First element is the Header Checkbox
                            var headerCheckBox = inputList[0];
                            //Based on all or none checkboxes
                            //are checked check/uncheck Header Checkbox
                            var checked = true;
                            if (inputList[i].type == "checkbox" && inputList[i] != headerCheckBox) {

                                if (!inputList[i].checked) {

                                    checked = false;
                                    break;
                                }
                            }
                        }
                        headerCheckBox.checked = checked;
                    }

                </script>

                <script type="text/javascript">   


                    $(document).ready(function () {
                        ShowCurrentDateTime();
                        var prm = Sys.WebForms.PageRequestManager.getInstance();
                        prm.add_endRequest(function () {
                            ShowCurrentDateTime();
                        });
                    });


                    $(document).on('click', '#startDate', function () {
                        $(this).datepicker().on('changeDate', startDateChanged);
                    })

                    $(document).on('click', '#endDate', function () {
                        $(this).datepicker().on('changeDate', endDateChanged);
                    })

                    function ShowCurrentDateTime() {
                        var today = new Date();
                        var date = today.getFullYear() + '-' + (today.getMonth() + 1) + '-' + today.getDate();
                        var time = today.getHours() + ":" + today.getMinutes() + ":" + today.getSeconds();
                        var dateTime = date + ' ' + time;
                        document.getElementById('<%= hdnCurrentDate.ClientID%>').value = dateTime.toString();
                    }

                    function startDateChanged(ev) {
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
                            //var output = month + '/' + day + '/' + year;

                            var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                var localDate = new Date(year, month - 1, day);
                document.getElementById('<%= txtStartDate.ClientID%>').value = localDate.toLocaleDateString(lang);
                            CompareDatesStartNew();
                        }
                    }

                    function endDateChanged(ev) {
                        $(this).datepicker('hide');
                        if (ev.date != undefined && !document.getElementById("<%=txtEndDate.ClientID%>").disabled) {
                var date = ev.date.toString();
                var year = date.slice(-4),
                    month = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                        'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'].indexOf(date.substr(4, 3)) + 1,
                    day = date.substr(8, 2);

                if (year == 'ime)') {
                    year = date.substr(11, 4)
                }
                //var output = month + '/' + day + '/' + year;
                var lang = document.getElementById('<%= hidDateFormat.ClientID%>').value;
                var localDate = new Date(year, month - 1, day);
                document.getElementById('<%= txtEndDate.ClientID%>').value = localDate.toLocaleDateString(lang);
                            CompareDatesEnd();
                        }
                    }

                    function CompareDatesEnd() {
                        var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;

            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtEndDate.ClientID%>").value = "";
                        }

                    }

                    function CompareDatesStartNew() {
                        var dateStart = document.getElementById("<%=txtStartDate.ClientID%>").value;
            var endDate = document.getElementById("<%=txtEndDate.ClientID%>").value;
            var dateFirst = dateStart.split('/')
            var dateSecond = endDate.split('/')
            var value = new Date(dateFirst[2], dateFirst[0], dateFirst[1]); //Year, Month, Date
            var current = new Date(dateSecond[2], dateSecond[0], dateSecond[1]);
            if (current < value) {
                document.getElementById("<%=txtStartDate.ClientID%>").value = dateStart;
                        }

                    }


                </script>
            </ContentTemplate>
        </asp:UpdatePanel>
            <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
