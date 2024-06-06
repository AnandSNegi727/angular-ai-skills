<%@ Page Title="Define Tier Expiration" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    AutoEventWireup="true" CodeBehind="ConfigTierExpiration.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigTierExpiration" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="tierExpiration" ContentPlaceHolderID="head" runat="server">
  <script src="js/jquery.limitkeypress.min.js" type="text/javascript"></script>
     <script type="text/javascript">

         $(document).ready(function () {
             $(".numeric").limitkeypress({ rexp: /^[0-9]\d*$/ });
         });

         function SearchList() {

             var selectionEl = document.getElementById('<%= lstTierExpirationRules.ClientID %>');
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
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server" ClientIDMode="Static">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Gifted Tier Expiration Rule</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>

                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                             <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                        <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                        CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                                    <asp:ListBox ID="lstTierExpirationRules" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                        Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstTierExpirationRules_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools mb-2">
                                        <asp:LinkButton ID="btnAddTierExpirationRule" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Tier Expiration Rule" OnClick="btnAddTierExpirationRule_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel ID="pnlDefineExpiration" runat="server">
                                        <div class="row">
                                            <div class="form-group col-4 col-md-4">
                                                <asp:Label ID="lblTierExpirationRule" runat="server" Text="Gifted Tier Expiration Rule Name"></asp:Label>
                                                <asp:TextBox ID="txtTierExpirationRule" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
                                            </div>
                                            <div class="form-group col-4 col-md-4 mt-3 form-check">
                                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="form-group col-2 col-md-2">
                                                <asp:Label ID="lblFrequency" runat="server" Text="Frequency: Run Every"></asp:Label>

                                            </div>
                                            <div class="form-group col-2 col-md-2">
                                                <asp:TextBox ID="txtRunDays" runat="server" CssClass="form-control form-control-sm numeric"></asp:TextBox>
                                            </div>

                                            <div class="form-group col-3 col-md-3">
                                                <asp:DropDownList ID="ddlOptions" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true" OnSelectedIndexChanged="ddlOptions_SelectedIndexChanged">
                                                  <%--  <asp:ListItem Text="Days at" Value="1" />
                                                    <asp:ListItem Text="Month on" Value="2" />
                                                    <asp:ListItem Text="Week on" Value="3" />--%>
                                                </asp:DropDownList>
                                            </div>

                                            <div id="dvMnDys" runat="server" class="form-group col-1 col-md-1">
                                                <asp:TextBox ID="txtMontDays" type="number" min="1" max="31" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="2" autocomplete="off" />
                                            </div>

                                            <div id="dvddlDays" runat="server" class="form-group col-2 col-md-2">
                                                <asp:DropDownList ID="ddlDays" runat="server" CssClass="form-control form-control-sm">
                                                    <asp:ListItem Text="Monday" Value="1" />
                                                    <asp:ListItem Text="Tuesday" Value="2" />
                                                    <asp:ListItem Text="Wednesday" Value="3" />
                                                    <asp:ListItem Text="Thursday" Value="4" />
                                                    <asp:ListItem Text="Friday" Value="5" />
                                                    <asp:ListItem Text="Saturday" Value="6" />
                                                    <asp:ListItem Text="Sunday" Value="7" />
                                                </asp:DropDownList>
                                            </div>

                                            <div class="form-group col-2 col-md-2">
                                                <div class="input-group date timePicker" id="startRollingTime" data-target-input="nearest">
                                                    <asp:TextBox ID="txtStartRollingTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#startRollingTime"></asp:TextBox>
                                                    <div class="input-group-append" data-target="#startRollingTime" data-toggle="datetimepicker">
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
                                    </asp:Panel>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
        <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />

</asp:Content>
