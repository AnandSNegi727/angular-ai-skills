<%@ Page Title="Reprocess Multiplier" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ReprocessPointMultiplier.aspx.cs"
    EnableEventValidation="false" Inherits="ATI.Loyalty.WebApp.ReprocessPointMultiplier" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="ReprocessPointMultiplier" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <link href="CSS/scroll.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.slimscroll.js" type="text/javascript"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ClientIDMode="Static">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Reprocess Multiplier</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3" style="display:none;">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true">
                                 <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm" Style="border-top: none;"></asp:TextBox>
                            <asp:ListBox ID="lstPeriodicAwards" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 545px; border-top: none;"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card" style="width:134%;">
                                <div class="card-header">
                                    <ul class="card-title nav nav-pills ml-auto p-2">
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnPeriodicAward" runat="server" CssClass="nav-link" Text="Periodic Award Details" OnClick="btnPeriodicAward_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnMultiplier" runat="server" CssClass="nav-link" Text="Multiplier" OnClick="btnPointMultiplier_Click" />
                                        </li>
                                        <li class="nav-item">
                                            <asp:LinkButton ID="btnReprocessMultiplier" runat="server" CssClass="nav-link active" Text="Reprocess Multiplier" OnClick="btnReprocessPointMultiplier_Click" />
                                        </li>
                                    </ul>
                                </div>
                                <div class="card-body" style="min-height: 425px;">
                                    <div class="row">
                                        <div class="form-group col-6 col-md-6">
                                            <span>Multiplier</span>
                                            <asp:DropDownList ID="ddlPointMultipliers" TabIndex="2" CssClass="form-control form-control-sm searchable" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPointMultipliers_SelectedIndexChanged"></asp:DropDownList>
                                        </div>

                                        <div class="form-group col-6 col-md-6">

                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-6 col-md-6">
                                            <span>Reprocess Start-Date</span>
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#startDate" />
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="form-group col-6 col-md-6">
                                            <span>Reprocess Start-Time</span>
                                            <div class="input-group date timePicker" id="startTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input" runat="server" data-target="#startTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#startTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-6 col-md-6">
                                            <span>Reprocess End-Date</span>
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" data-target="#endDate" />
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="form-group col-6 col-md-6">
                                            <span>Reprocess End-Time</span>
                                            <div class="input-group date timePicker" id="endTime" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#endTime"></asp:TextBox>
                                                <div class="input-group-append" data-target="#endTime" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                          <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-sm btn-secondary" OnClick="btnClear_Click" />
                                    <asp:Button ID="btnReprocess" runat="server" Text="Re-Process" OnClick="btnReProcess_Click" CssClass="btn btn-sm btn-info"/>
                                </div>

                                <uc:Message ID="ucMessage" runat="server" OnProceed="ucMessage_Proceed" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="hidTabName" runat="server" />
    <script type="text/javascript">        
        $('#basicScheduletime .time').timepicker({
            'showDuration': true,
            'timeFormat': 'g:ia'
        });

        $('#basicScheduletime .date').datepicker({
            'format': 'm/d/yyyy',
            'autoclose': true
        });
    </script>
            <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>




