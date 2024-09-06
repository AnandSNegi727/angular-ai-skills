<%@ Page Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ArchivingConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.ArchivingConfiguration" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Archiving Configuration</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <asp:Label ID="lblTransactionExceeding" runat="server" Text="Archiving Transaction Exceeding" CssClass="GoLeft"></asp:Label>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:TextBox ID="txtTransactionExceeding" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                        </div>
                        <div class="col-2 col-md-2">
                            <asp:DropDownList ID="ddlTimeUnits" runat="server" CssClass="form-control form-control-sm">
                                <asp:ListItem Value="1" Text="Days" Selected="True"></asp:ListItem>
                                <asp:ListItem Value="2" Text="Months"></asp:ListItem>
                                <asp:ListItem Value="3" Text="Years"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="row form-group">
                        <div class="col-3 col-md-3">
                            <span>Blackout Start Time</span>
                        </div>
                        <div class="col-2 col-md-2">
                            <div class="input-group date timePicker" id="eventStartTime" data-target-input="nearest">
                                <asp:TextBox ID="txtStarttime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventStartTime"></asp:TextBox>
                                <div class="input-group-append" data-target="#eventStartTime" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                </div>
                            </div>
                        </div>

                        <div class="col-2 col-md-2">
                            <span>Blackout End Time</span>
                        </div>
                        <div class="col-2 col-md-2">
                            <div class="input-group date timePicker" id="eventEndTime" data-target-input="nearest">
                                <asp:TextBox ID="TextBox1" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#eventEndTime"></asp:TextBox>
                                <div class="input-group-append" data-target="#eventEndTime" data-toggle="datetimepicker">
                                    <div class="input-group-text"><i class="far fa-clock"></i></div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row form-group">
                        <div class="col-12 col-md-12">
                            <div class="card-footer text-right">
                                <asp:Button ID="Button1" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                <asp:Button ID="Button2" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                            </div>
                        </div>
                    </div>
                </div>
        </div>
    </div>
    </div>
</asp:Content>
