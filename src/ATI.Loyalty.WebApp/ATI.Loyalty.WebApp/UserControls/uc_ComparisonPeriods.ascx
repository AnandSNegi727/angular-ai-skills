<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_ComparisonPeriods.ascx.cs" Inherits="ATI.Loyalty.WebApp.UserControls.uc_ComparisonPeriods" %>
<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>



<div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
    <table style="height: 53px; width: 36px;">
        <tr>
            <td>
                <img src="Images/ajax-loader-black.gif" />
            </td>
        </tr>
    </table>
</div>

<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div class="card-body scroll-y" style="height:500px;">
            <div class="row">
                                                        <div class="col-12 col-md-12">
                                                            <asp:Label ID="lblComparisionPeriods" Font-Bold="true" runat="server" Text="<%$Resources:COMPARISON_PERIODS %>"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod1" runat="server" Text="<%$Resources:PERIOD_1 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod1" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                         <div class="col-3 col-md-3" id="divPeriod1" runat="server">
                                                            <asp:TextBox ID="txtPeriod1" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod11" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate1" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate1" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate1" />
                                                                    <div class="input-group-append" data-target="#startDate1" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod12" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate1" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate1" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate1" />
                                                                    <div class="input-group-append" data-target="#endDate1" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                       
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod2" runat="server" Text="<%$Resources:PERIOD_2 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod2" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod2" runat="server">
                                                            <asp:TextBox ID="txtPeriod2" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod21" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate2" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate2" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate2" />
                                                                    <div class="input-group-append" data-target="#startDate2" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod22" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate2" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate2" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate2" />
                                                                    <div class="input-group-append" data-target="#endDate2" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod3" runat="server" Text="<%$Resources:PERIOD_3 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod3" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod3"  runat="server">
                                                            <asp:TextBox ID="txtPeriod3" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod31" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate3" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate3" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate3" />
                                                                    <div class="input-group-append" data-target="#startDate3" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod32" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate3" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate3" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate3" />
                                                                    <div class="input-group-append" data-target="#endDate3" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod4" runat="server" Text="<%$Resources:PERIOD_4 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod4" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod4" runat="server">
                                                            <asp:TextBox ID="txtPeriod4" CssClass="form-control form-control-sm" runat="server" ></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod41" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate4" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate4" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate4" />
                                                                    <div class="input-group-append" data-target="#startDate4" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod42" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate4" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate4" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate4" />
                                                                    <div class="input-group-append" data-target="#endDate4" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod5" runat="server" Text="<%$Resources:PERIOD_5 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod5" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                        <div class="col-3 col-md-3" id="divPeriod5" runat="server">
                                                            <asp:TextBox ID="txtPeriod5" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod51" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate5" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate5" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate5" />
                                                                    <div class="input-group-append" data-target="#startDate5" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                       </div>
                                                        <div class="col-2 col-md-2" id="divPeriod52" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate5" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate5" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate5" />
                                                                    <div class="input-group-append" data-target="#endDate5" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="row pt-2">
                                                        <div class="col-2 col-md-2">
                                                            <asp:Label ID="lblPeriod6" runat="server" Text="<%$Resources:PERIOD_6 %>"></asp:Label>
                                                        </div>
                                                        <div class="col-3 col-md-3">
                                                            <asp:DropDownList ID="ddlPeriod6" OnSelectedIndexChanged="ddlPeriod_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control form-control-sm" runat="server"></asp:DropDownList>
                                                        </div>
                                                         <div class="col-3 col-md-3" id="divPeriod6" runat="server">
                                                            <asp:TextBox ID="txtPeriod6" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod61" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="startDate6" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtStartDate6" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate6" />
                                                                    <div class="input-group-append" data-target="#startDate6" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-2 col-md-2" id="divPeriod62" runat="server">
                                                            <div class="form-group">
                                                                <div class="input-group date datePicker" id="endDate6" data-target-input="nearest">
                                                                    <asp:TextBox ID="txtEndDate6" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate6" />
                                                                    <div class="input-group-append" data-target="#endDate6" data-toggle="datetimepicker">
                                                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
        </div>
         <div class="card-footer text-right">
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:CANCEL %>" OnClick="btnCancel_Click" />
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:SAVE %>" OnClientClick="DisplayProgressBar();" ValidationGroup="Save" OnClick="btnSave_Click" />
            </div>
        
    </div>
</div>
