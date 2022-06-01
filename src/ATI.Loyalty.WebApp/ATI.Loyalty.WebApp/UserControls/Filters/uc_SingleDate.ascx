<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_SingleDate.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.Filters.uc_SingleDate" %>
<div class="col- col-md-6">
    <div class="form-group" id="divEndDate" runat="server">
        <div class="input-group date datePicker" id="EndDate" data-target-input="nearest">
            <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#EndDate" onblur="javascript:EndDateChanged();" />
            <div class="input-group-append" data-target="#EndDate" data-toggle="datetimepicker">
                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
            </div>
        </div>
    </div>
</div>
