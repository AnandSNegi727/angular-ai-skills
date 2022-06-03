<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BUSAdminTieredCommission.aspx.cs" Inherits="ATI.Loyalty.WebApp.BUSAdminTieredCommission" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
    TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Untitled Page</title>
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <!-- jQuery -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <!-- jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script src="JS/jquery.maskedinput.js" type="text/javascript"></script>
</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript">
            function WebDropDown1_SelectionChanged(sender, eventArgs) {
                clearSelection();
                var selectedStatus = "";
                var items1 = eventArgs.getNewSelection();
                var count = items1.length;
                var items2 = $find("<%= wddProperty.ClientID %>").get_items();
                for (var i = 0; i < count; i++) {
                    var value = eventArgs.getNewSelection()[i].get_value();
                    selectedStatus = value + ',' + selectedStatus;
                }
                $('#hdnStatus').val(selectedStatus);

            }
            function initDropDown(sender, args) {
                $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                    this.blur();
                });
            }
            function clearSelection() {

                var MyDropdown = $find("<%=wddProperty.ClientID%>");
                var item = MyDropdown.get_selectedItem();
                if (item != null) {
                    item.unselect();
                    item.inactivate();
                }
            }
        </script>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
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
                            <asp:ListBox ID="lstType" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
                                Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstType_SelectedIndexChanged"></asp:ListBox>
                        </div>

                        <div class="col-9">
                            <div class="card">
                                <div class="card-header">
                                    <div class="card-tools p-2">
                                        <asp:LinkButton ID="btnAddType" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Tier Commission" OnClick="btnAddType_Click">
                                            <i class="fa fa-plus"></i>     
                                        </asp:LinkButton>
                                    </div>
                                </div>

                                <div class="card-body">

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="30"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <asp:Label ID="lblCode" runat="server" Text="Property"></asp:Label>
                                            <ig:WebDropDown ID="wddProperty" runat="server" ClientIDMode="Static" Height="20px" CssClass="mt-1"
                                                EnablePaging="false" ValueField="ID" TextField="Name"
                                                DropDownContainerWidth="132px" DropDownContainerHeight="150px" EnableAutoCompleteFirstMatch="false"
                                                EnableClosingDropDownOnSelect="false" AutoPostBack="false" EnableMultipleSelection="true"
                                                EnableViewState="true" EnableDropDownAsChild="false" EnableAjaxViewState="true"
                                                EnableCustomValues="false" EnableCustomValueSelection="false" EmptyFilterBehavior="EmptyItemsList">
                                                <ClientEvents Initialize="initDropDown" />
                                            </ig:WebDropDown>
                                        </div>
                                        <div class="col-4 col-md-4 form-check mt-4">
                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" Enabled="false" />
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-8 col-md-8">
                                            <asp:Label ID="lblDesc" runat="server" Text="Description:"></asp:Label>
                                            <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control form-control-sm" Enabled="false" MaxLength="30"
                                                TextMode="MultiLine"></asp:TextBox>
                                        </div>
                                        <div class="col-4 col-md-4 mt-4 text-right">
                                            <asp:Button ID="btnAddSubtype" runat="server" Text="Add" OnClick="btnAddSubtype_Click" CssClass="btn btn-sm btn-success" />
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-12 col-md-12">
                                            <ig:WebDataGrid ID="wdgTierCommissionTypes" runat="server" Width="100%" Height="220px" HeaderCaptionCssClass="text-white"
                                                InitialDataBindDepth="-1" EnableDataViewState="True" AutoGenerateBands="False"
                                                AutoGenerateColumns="False" Border="0" CellPadding="0" DataKeyFields="ID,TierCommissionTypeID"
                                                key="ID,TierCommissionTypeID" StyleSetName="Default" CssClass="GoRight">
                                                <Columns>
                                                    <ig:BoundDataField DataFieldName="ID" Key="ID" Hidden="true">
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MinAverageRange" Key="MinAverageRange" DataFormatString="{0:C}">
                                                        <Header Text="Min Avg Range"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="MaxAverageRange" Key="MaxAverageRange" DataFormatString="{0:C}">
                                                        <Header Text="Max Avg Range"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:BoundDataField DataFieldName="CommissionPerCustomer" Key="CommissionPerCustomer"
                                                        DataFormatString="{0:C}">
                                                        <Header Text="Commission Value per Customer"></Header>
                                                    </ig:BoundDataField>
                                                    <ig:TemplateDataField Key="TierCommissionTypeID">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="btnDeleteSubType" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png"
                                                                OnClick="btnDeleteSubType_OnClick" CssClass="hand" />
                                                        </ItemTemplate>
                                                    </ig:TemplateDataField>
                                                </Columns>
                                                <Behaviors>
                                                    <ig:Filtering EnableInheritance="True">
                                                    </ig:Filtering>
                                                    <ig:Selection CellClickAction="Row" Enabled="True" RowSelectType="Single">
                                                    </ig:Selection>
                                                    <ig:ColumnResizing Enabled="true">
                                                        <ColumnSettings>
                                                            <ig:ColumnResizeSetting EnableResize="true" />
                                                        </ColumnSettings>
                                                    </ig:ColumnResizing>
                                                </Behaviors>
                                            </ig:WebDataGrid>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="form-group col-12 col-md-12 text-center">
                                            <asp:Label ID="lblErrorMsg" runat="server"></asp:Label>
                                        </div>
                                    </div>

                                    <div class="card-footer text-right">
                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CssClass="btn btn-sm btn-secondary " />
                                        <asp:Button ID="btnSave" runat="server" Visible="true" Text="Save" OnClick="btnSave_Click" CssClass="btn btn-sm btn-info" />
                                    </div>
                                </div>

                               
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:HiddenField ID="hidActiveFilter" runat="server" />
        <asp:HiddenField ID="hdnID" runat="server" />

        <ig:WebDialogWindow ID="wdwSubType" runat="server" Modal="True" Width="590px" WindowState="Hidden"
            InitialLocation="Centered" CssClass="customHeight">
            <ContentPane>
                <Template>
                    <asp:Panel ID="pnlPopupAddSubtype" runat="server" Width="500" Style="margin-top: 40px; margin-left: 50px;">
                        <div>
                            <table>
                                <tr>
                                    <td style="padding-bottom: 10px;">
                                        <asp:Label ID="lblMinAverageRange" runat="server" Text="Min Average Range:"></asp:Label>
                                    </td>
                                    <td style="padding-bottom: 10px;">
                                        <asp:Label ID="lblMaxAverageRange" runat="server" Text="Max Average Range:"></asp:Label>
                                    </td>
                                    <td style="padding-bottom: 10px;">
                                        <asp:Label ID="lblCommissionPerCustomer" runat="server" Text="Commission Value Per Customer:"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtMinAverageRange" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtMaxAverageRange" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCommissionPerCustomer" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        
                        <div class="NewLine H10">
                            <asp:Label runat="server" ID="lblSubTypeErrorMsg" CssClass="error"></asp:Label>
                        </div>
                        <br />
                        <div>
                            <asp:Button ID="btnPopCancel" runat="server" CssClass="btn btn-sm btn-secondary" Visible="true" Text="Cancel" OnClick="btnPopCancel_Click"/>
                            <asp:Button ID="btnPopSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnPopSave_Click"/>
                        </div>
                        <br />
                    </asp:Panel>
                </Template>
            </ContentPane>
            <Header CaptionText="ADD TIER">
            </Header>
            <AutoPostBackFlags WindowStateChange="On" />
        </ig:WebDialogWindow>
    </form>

    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
    <script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

    <script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
    <script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
    <script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>

    <script type="text/javascript" src="Scripts/webapp-master.js"></script>

    <script type="text/javascript">

        function Cancel() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        $('.datePicker').datetimepicker({
            format: 'MM/DD/yyyy',
            //format: getLocaleDateString($('#ctl00_hdnDateFormat').val()),  //'MM/DD/yyyy',
            useCurrent: false
        });

        $('.timePicker').datetimepicker({
            format: 'LT',
            useCurrent: false
        });


        // Getting called after page postback
        Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
        function EndRequestHandler(sender, args) {
            $('.searchable').select2({});

            $('.datePicker').datetimepicker({
                format: 'MM/DD/yyyy',
                useCurrent: false
            });

            $('.timePicker').datetimepicker({
                format: 'LT',
                useCurrent: false
            });

        }

        function SearchList() {

            var selectionEl = document.getElementById('<%= lstType.ClientID %>');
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

</body>
</html>
