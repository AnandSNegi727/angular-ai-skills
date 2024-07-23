<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigureCompItemExpiration.aspx.cs" Inherits="ATI.Loyalty.WebApp.CompItemExpiration" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="CompItem" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="card-header">
                    <h3 class="card-title">Comp Item Expiration</h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>
                 <asp:UpdatePanel ID="updTransactions" runat="server" UpdateMode="Always">
                    <ContentTemplate>
                <div class="card-body">
                    <div class="row form-group">
                        <div class="col-3">
                            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" AutoPostBack="true" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
                                <asp:ListItem Text="All" Value="All" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                            </asp:DropDownList>
                            <asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="Search"
                                CssClass="form-control form-control-sm mt-1"></asp:TextBox>
                            <asp:ListBox ID="lstCompItemExp" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 87%; border-top: none;" OnSelectedIndexChanged="lstCompItemExp_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-3">
                                        <asp:LinkButton ID="btnCompItemExp" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Comp Item" OnClick="btnCompItemExp_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body" style="min-height: 500px;">
                                    <asp:Panel ID="pnlCompItemExpiration" runat="server">
                                        <div class="row form-group">
                                            <div class="col-3 col-md-3">
                                                <span>Rule Name</span>
                                                <asp:TextBox ID="txtRuleName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                            <div class="col-3 col-md-3">
                                                <span>Expire Comps From</span>
                                                <asp:DropDownList ID="ddlExpireComp" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm searchable" OnSelectedIndexChanged="ddlExpireComp_SelectedIndexChanged"></asp:DropDownList>
                                            </div>

                                            <div class="col-1 col-md-1 mt-4">
                                                <span>At</span>
                                            </div>

                                            <div class="col-2 col-md-2 form-check mt-3">
                                                <asp:CheckBox ID="chkActive" runat="server" Text="Active" />
                                            </div>
                                        </div>

                                        <asp:Panel ID="pnlOutlet" runat="server" CssClass="row">
                                            <div class="col-5 col-md-5">
                                                <span class="text-bold">Not Selected</span>
                                                <asp:TextBox ID="txtUnSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="UnSelectedSearchList()" onsearch="UnSelectedSearchList()"
                                                    MaxLength="80" runat="server" placeholder="Search"></asp:TextBox>
                                                <asp:ListBox ID="lstUnselected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                                            </div>

                                            <div class="col-2 col-md-2 pt-5">
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnTypeSelect" runat="server" CssClass="btn btn-sm" OnClick="imgAddOne_Click">
		                                                        <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnSelectAll" runat="server" CssClass="btn btn-sm" OnClick="imgAddAll_Click">
		                                                        <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnDeselectAll" runat="server" CssClass="btn btn-sm" OnClick="imgRemoveAll_Click">
		                                                         <i class="fa fa-2x fa-angle-double-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                                <div class="form-group text-center">
                                                    <asp:LinkButton ID="btnDeselect" runat="server" CssClass="btn btn-sm" OnClick="imgRemoveOne_Click">
		                                                        <i class="fa fa-2x fa-angle-left text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>

                                            <div class="col-5 col-md-5">
                                                <span class="text-bold">Selected</span>
                                                <asp:TextBox ID="txtSelectedFilter" TextMode="Search" CssClass="form-control form-control-sm" onkeyup="SelectedSearchList()" onsearch="SelectedSearchList()" MaxLength="80"
                                                    runat="server" placeholder="Search"></asp:TextBox>
                                                <asp:ListBox ID="lstSelected" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                                            </div>
                                        </asp:Panel>

                                        <div class="row form-group">
                                             <div class="col-2 col-md-2">
                                               <span>In</span>
                                            </div>

                                            <div class="col-1 col-md-1">                                                
                                                <asp:TextBox ID="txtIn" MaxLength="4" runat="server" CssClass="form-control form-control-sm numeric"></asp:TextBox>
                                            </div>
                                            <div class="col-2 col-md-2">
                                                <span></span>
                                                <asp:DropDownList ID="ddlChangeName" runat="server" CssClass="form-control form-control-sm">
                                                    <asp:ListItem Text="Days" Value="1" />
                                                    <asp:ListItem Text="Hours" Value="2" />
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="row form-group">
                                            <div class="col-2 col-md-2">
                                                <asp:Label ID="lblDaily" Text="Frequency : Run Every" runat="server" />
                                            </div>

                                            <div class="col-1 col-md-1">
                                                <asp:TextBox ID="txtRunDays" MaxLength="4" runat="server" CssClass="form-control form-control-sm numeric"></asp:TextBox>
                                            </div>

                                            <div class="col-2 col-md-2">
                                                <asp:DropDownList ID="ddlOptions" runat="server" CssClass="form-control form-control-sm searchable" AutoPostBack="true">
                                                </asp:DropDownList>
                                            </div>

                                           <%-- <div id="dvMnDys" runat="server" class="col-1 col-md-1">
                                                <asp:TextBox ID="txtMontDays" type="number" min="1" max="31" CssClass="form-control form-control-sm numeric displayNone" runat="server" MaxLength="2" autocomplete="off" />
                                            </div>

                                            <div id="dvddlDays" runat="server" class="col-2 col-md-2">
                                                <asp:DropDownList ID="ddlDays" runat="server" CssClass="form-control form-control-sm displayNone">
                                                    <asp:ListItem Text="Sunday" Value="0" />
                                                    <asp:ListItem Text="Monday" Value="1" />
                                                    <asp:ListItem Text="Tuesday" Value="2" />
                                                    <asp:ListItem Text="Wednesday" Value="3" />
                                                    <asp:ListItem Text="Thursday" Value="4" />
                                                    <asp:ListItem Text="Friday" Value="5" />
                                                    <asp:ListItem Text="Saturday" Value="6" />
                                                </asp:DropDownList>
                                            </div>--%>
                                            <div class="col-1 col-md-1">
                                                at
                                            </div>

                                            <div class="col-2 col-md-2" style="margin-left:-60px;">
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
                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <div class="row">
                                    <div class="form-group col-12 col-md-12 text-center">
                                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>

                                <div class="card-footer text-right">
                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                          <asp:HiddenField ID="hidActiveFilter" runat="server" />
                     <asp:HiddenField ID="hidCompItemExpirationRuleID" runat="server" />
                        <asp:HiddenField ID="hidCompItemExpirationScheduleID" runat="server" />
                        </ContentTemplate>
                        </asp:UpdatePanel>
            </div>
        </div>
    </div>
  
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="cpScripts" runat="server">

    <script type="text/javascript">
        //Search Filter TextBox
        function SearchList() {

            var selectionEl = document.getElementById('<%= lstCompItemExp.ClientID %>');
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

        //Search Filter TextBox
        function UnSelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstUnselected.ClientID %>');
            var tb = document.getElementById('<%= txtUnSelectedFilter.ClientID %>');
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

        //Search Filter TextBox
        function SelectedSearchList() {

            var selectionEl = document.getElementById('<%= lstSelected.ClientID %>');
            var tb = document.getElementById('<%= txtSelectedFilter.ClientID %>');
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
