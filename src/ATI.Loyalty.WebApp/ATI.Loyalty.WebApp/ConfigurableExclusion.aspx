<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" AutoEventWireup="true" CodeBehind="ConfigurableExclusion.aspx.cs" Inherits="ATI.Loyalty.WebApp.ConfigurableExclusion.ConfigurableExclusion" %>

<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>

<asp:Content ID="contentHead" ContentPlaceHolderID="head" runat="server">
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <style type="text/css">
        textarea {
            resize: none !important;
        }
        select option {
            white-space:normal;
        }
        .modal-body
        {
            max-height: calc(100vh - 200px);
            overflow-x:auto;
        }
        .bootstrap-iso .text-left {
          text-align: left !important;
        }
        .multiselect-selected-text {
          font-size: .875rem !important;
        }
        .multiselect-container.dropdown-menu { max-height: 300px; overflow-y: auto; }
    </style>
</asp:Content>
<asp:Content ID="contentBody" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
           <div class="card card-outline card-info">
               <div class="card-header">
                    <h3 class="card-title"> <asp:Label ID="lblConfigurableExclusion" runat="server" Text="<%$Resources:ConfigurableExclusion %>"></asp:Label></h3>
                    <div class="card-tools">
                        <button type="button" class="btn btn-tool" data-card-widget="maximize">
                            <i class="fas fa-expand"></i>
                        </button>
                    </div>
                </div>


            <asp:UpdatePanel runat="server" ID="upExclusionGrid" UpdateMode="Conditional">
                <ContentTemplate>
                    <div id="dvContent" class="card-body">
                         <div class="row form-group">
                           <div class="col-12 col-md-12">
                            <div class="card">
                            <asp:GridView runat="server" ID="configuredExclusionGrid" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="10" 
                                PagerSettings-Visible="True" PagerSettings-Mode="Numeric" DataKeyNames="ExclusionPlanId" Height="200px" Width="100%" GridLines="None" 
                                Font-Bold="False" HeaderStyle-Height="10%" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" AllowPaging="True"
                                OnRowDataBound="ConfiguredExclusionGrid_OnRowDataBound" OnPageIndexChanging="ConfiguredExclusionGrid_PageIndexChanging" AlternatingRowStyle-BackColor="LightGray">
                                <EmptyDataTemplate>
                                    <div class="row">
                                        <div class="col text-center">
                                            <label class="text-danger font-weight-bold"><%= GetLocalResourceObject("NoExclusionPlanStartMessage") %></label>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col text-center">
                                            <asp:Label runat="server" ID="lblEndMessage" class="text-danger font-weight-bold"><%= GetLocalResourceObject("NoExclusionPlanMiddleMessage") %>&nbsp;&nbsp;<i class="fa fa-2x fa-plus text-info"></i>&nbsp;&nbsp;<%= GetLocalResourceObject("NoExclusionPlanEndMessage") %></asp:Label>
                                        </div>
                                    </div>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="15%">
                                        <HeaderTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <%= GetLocalResourceObject("ExclusionNameHeader") %>
                                                </div>
                                            </div>
                                            <div class="row pt-1">
                                                <div class="col m-1">
                                                    <asp:TextBox CssClass="form-control form-control-sm m-0" runat="server" ID="ExclusionPlanName" OnTextChanged="txtSearchBox_TextChanged" AutoPostBack="true" placeholder="<%$Resources:Global, Search %>"></asp:TextBox>
                                                </div>
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "ExclusionPlanName") %>' runat="server">
                                    <%# DataBinder.Eval(Container.DataItem, "ExclusionPlanName").ToString().Length > 15 ? DataBinder.Eval(Container.DataItem, "ExclusionPlanName").ToString().Substring(0,15) + "..." : DataBinder.Eval(Container.DataItem, "ExclusionPlanName") %>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField>
                                        <HeaderTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <%= GetLocalResourceObject("ExclusionPropertyHeader") %>
                                                </div>
                                            </div>
                                            <div class="row pt-1">
                                                <div class="col m-1">
                                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm m-0" ID="Property" OnSelectedIndexChanged="ddlSearchProperty_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Selected="True" Value="" Text="All"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "Property") %>' runat="server">
                                    <%# DataBinder.Eval(Container.DataItem, "Property").ToString().Length > 15 ? DataBinder.Eval(Container.DataItem, "Property").ToString().Substring(0,15) + "..." : DataBinder.Eval(Container.DataItem, "Property") %>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="20%">
                                        <HeaderTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <%= GetLocalResourceObject("ExclusionDescriptionHeader") %>
                                                </div>
                                            </div>
                                            <div class="row pt-1">
                                                <div class="col m-1">
                                                    <asp:TextBox CssClass="form-control form-control-sm m-0" runat="server" ID="ExclusionPlanDescription" OnTextChanged="txtSearchBox_TextChanged" AutoPostBack="true" placeholder="<%$Resources:Global, Search %>"></asp:TextBox>
                                                </div>
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:Label ToolTip='<%# DataBinder.Eval(Container.DataItem, "ExclusionPlanDescription") %>' runat="server">
                                    <%# DataBinder.Eval(Container.DataItem, "ExclusionPlanDescription").ToString().Length > 25 ? DataBinder.Eval(Container.DataItem, "ExclusionPlanDescription").ToString().Substring(0,25) + "..." : DataBinder.Eval(Container.DataItem, "ExclusionPlanDescription") %>
                                            </asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderStyle-Width="12%">
                                        <HeaderTemplate>
                                            <div class="row">
                                                <div class="col text-center">
                                                    <%= GetLocalResourceObject("ExclusionActiveHeader") %>&nbsp;&nbsp;&nbsp;
                                                </div>
                                            </div>
                                            <div class="row pt-1">
                                                <div class="col m-1">
                                                    <asp:DropDownList runat="server" CssClass="form-control form-control-sm m-0" ID="ActiveText" OnSelectedIndexChanged="ddlSearchProperty_SelectedIndexChanged" AutoPostBack="true">
                                                        <asp:ListItem Selected="True" Value="" Text="All"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </div>
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <div runat="server" visible='<%# DataBinder.Eval(Container.DataItem, "ActiveText").ToString()== Resources.Global.Y ? true : false %>'>
                                                &nbsp;&nbsp;&nbsp;<i class="fa fa-check text-success"></i>&nbsp;&nbsp;
                                            </div>
                                            <div runat="server" visible='<%# DataBinder.Eval(Container.DataItem, "ActiveText").ToString()== Resources.Global.N ? true : false %>'>
                                                &nbsp;&nbsp;&nbsp;<i class="fa fa-times text-danger"></i>&nbsp;&nbsp;
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="10%">
                                        <HeaderTemplate>
                                            <div class="offset-1 row justify-content-center">
                                                <div class="col align-items-center">
                                                    <asp:LinkButton runat="server" ID="btnAdd" class="btn h-auto w-auto" ToolTip="<%$Resources:AddConfigurableExclusion %>" OnClick="btnAdd_Click">
                                                      <i class="fas fa-2x fa-plus text-info"></i>
                                                    </asp:LinkButton>
                                                </div>
                                            </div>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="btnEdit" class="btn h-auto w-auto" ToolTip="<%$Resources:EditConfigurableExclusion %>" OnClick="btnEdit_Click">
                                                    <i class="fas fa-pencil-alt text-info"></i>
                                            </asp:LinkButton>
                                            <asp:LinkButton runat="server" ID="btnDelete" class="btn h-auto w-auto" ToolTip="<%$Resources:DeleteConfigurableExclusion %>" OnClick="btnDelete_Click" Visible ='<%# DataBinder.Eval(Container.DataItem, "ActiveText").ToString()== Resources.Global.Y ? true : false %>' >
                                                    <i class="fas fa-trash text-danger"></i>
                                            </asp:LinkButton>
                                            <asp:HiddenField ID="hdnExclusionID" runat="server" Value='<%# Eval("ExclusionPlanId")%>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            </div>
                        </div>
                    </div>

                    <div class="row pt-3" runat="server" id="gridSuccessMessage" visible="false">
                        <div class="col-12 alert alert-success alert-dismissible">
                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                            <asp:Label ID="lblGridSuccessMessage" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="row pt-3" runat="server" id="gridWarningMessage" visible="false">
                        <div class="col-12 alert alert-warning alert-dismissible">
                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                            <asp:Label ID="lblGridWarningMessage" runat="server"></asp:Label>
                        </div>
                    </div>

                    <div class="row pt-3" runat="server" id="gridErrorMessage" visible="false">
                        <div class="col-12 alert alert-danger alert-dismissible">
                            <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                            <asp:Label ID="lblGridErrorMessage" runat="server"></asp:Label>
                        </div>
                    </div>
                 </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            </div>
            <%--Modal for Adding/Editing a Configurable Exclusion--%>

            <div class="bootstrap-iso">

                <div id="ExclusionModal" class="modal fade border-success" role="dialog">
                    <div class="modal-dialog modal-dialog-centered modal-lg  modal-dialog-scrollable">

                        <!-- Modal content-->

                        <div class="modal-content">
                            <div class="modal-header bg-info">
                                <h4 class="modal-title"></h4>
                                <button type="button" class="close" data-dismiss="modal">&times;</button>
                            </div>
                            <asp:UpdatePanel runat="server" ID="upExclusionModal" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="modal-body">
                                        <div class="row">
                                            <div class="col">
                                                <asp:Label ID="lblExclusionName" runat="server" Text="<%$Resources:ExclusionPlanName %>"></asp:Label>
                                            </div>
                                            <div class="col">
                                                <asp:TextBox  CssClass="form-control form-control-sm" ID="txtPlanName" Width="100%" runat="server" placeholder="<%$Resources:ExclusionPlanName %>"></asp:TextBox>
                                                <asp:HiddenField ID="hdnTxtPlanName" runat="server"></asp:HiddenField>
                                            </div>
                                        </div>

                                        <div class="row pt-1">
                                            <div class="col-6">
                                                <asp:Label ID="lblProperty" runat="server" Text="<%$Resources:Global, Property %>"></asp:Label>
                                            </div>
                                            <div class="col-6">
                                                <asp:ListBox runat="server" ID="lstProperty" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%"></asp:ListBox>
                                            </div>
                                        </div>

                                        <div class="row pt-1">
                                            <div class="col">
                                                <asp:Label ID="lblDescription" runat="server" Text="<%$Resources:ExclusionDescriptionHeader %>"></asp:Label>
                                            </div>
                                            <div class="col">
                                                <asp:TextBox class="form-control" ID="txtDescription" TextMode="MultiLine" Width="100%" runat="server" placeholder="<%$Resources:ExclusionDescriptionHeader %>"  CssClass="form-control form-control-sm"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="row pt-1">
                                            <div class="col">
                                                <asp:Label ID="lblExpiration" runat="server" Text="<%$Resources:ExclusionExpirationHeader %>"></asp:Label>
                                            </div>
                                            <div class="col">
                                                <div class="row align-items-center">
                                                    <div class="col-3">
                                                        <asp:Label ID="lblTimeFrame" runat="server" Text="<%$Resources:ExclusionTimeFrameHeader %>"></asp:Label>
                                                    </div>
                                                    <div class="col-4">
                                                        <asp:DropDownList ID="ddlTimeFrame" runat="server" CssClass="form-control form-control-sm m-0" Width="104%"></asp:DropDownList></div>
                                                    <div class="col-2">
                                                        <asp:Label ID="lblTimeFrameValue" runat="server" Text="<%$Resources:ExclusionValueHeader %>"></asp:Label></div>
                                                    <div class="col-3">
                                                        <asp:TextBox CssClass="form-control  form-control-sm numeric" ID="txtTimeFrameValue" Width="100%" runat="server" placeholder="<%$Resources:ExclusionValueHeader %>" MaxLength="3"></asp:TextBox></div>
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row pt-1 align-items-center">
                                            <div class="col">
                                                <asp:CheckBox CssClass="checkbox" ID="chkPurgeBalance" runat="server"></asp:CheckBox>
                                                <asp:Label ID="lblPurgeBalances" runat="server" Text="<%$Resources:ExclusionPurgeBalancesHeader %>"></asp:Label>
                                             </div>
                                            <div class="col">
                                                <asp:CheckBox CssClass="checkbox" ID="chkFlag" runat="server"></asp:CheckBox>
                                                <asp:Label ID="lblFlag" runat="server" Text="<%$Resources:ExclusionFlagHeader %>"></asp:Label>
                                            </div>
                                            <div class="col">
                                                <asp:CheckBox CssClass="checkbox" ID="chkActive" runat="server"></asp:CheckBox>
                                                <asp:Label ID="lblActive" runat="server" Text="<%$Resources:ExclusionActiveHeader %>"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row pt-1">
                                            <div class="col">
                                                <asp:HiddenField ID="hdnExclusionIdentity" runat="server"></asp:HiddenField>
                                                <asp:HiddenField ID="hdnConfigurableExclusion" runat="server"></asp:HiddenField>
                                            </div>
                                        </div>

                                        <div class="row pt-1 justify-content-center">
                                            <div class="col-5">
                                                <div class="row text-center">
                                                    <div class="col-12">
                                                        <h6>
                                                            <asp:Label ID="lblExcludedHeader" CssClass="font-weight-bold" runat="server" Text="<%$Resources:ExcludedActions %>"></asp:Label></h6>
                                                    </div>
                                                </div>
                                                <div class="row bg-dark align-items-center">
                                                    <div class="col-10 p-2">
                                                        <asp:TextBox ID="txtNotIncludedFilter" runat="server" Width="100%" CssClass="form-control  form-control-sm m-auto"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2 hand">
                                                        <asp:ImageButton ID="imgExcludedFilter" runat="server" ImageUrl="~/Images/icon-filter.png" OnClick="imgExcludedFilter_Click" />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <asp:ListBox ID="lstEventsNotIncluded" runat="server" SelectionMode="Multiple" AutoPostBack="false" Height="200px" Width="100%" CssClass="form-control form-control-sm"></asp:ListBox>
                                                </div>
                                            </div>

                                            <div class="col-2 align-self-center">
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="btnRestrictOne" class="btn h-auto w-auto" ToolTip="<%$Resources:RestrictAction %>" OnClick="btnRestrictOne_Click">
                                                    <i class="fa fa-2x fa-step-forward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>
                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="btnRestrictAll" class="btn h-auto w-auto" ToolTip="<%$Resources:RestrictAllAction %>" OnClick="btnRestrictAll_Click">
                                                    <i class="fa fa-2x fa-fast-forward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>

                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <div class="col">
                                                            <asp:LinkButton runat="server" ID="btnExcludeAll" class="btn h-auto w-auto" ToolTip="<%$Resources:ExcludeAllAction %>" OnClick="btnExcludeAll_Click">
                                                    <i class="fa fa-2x fa-fast-backward text-info"></i>
                                                            </asp:LinkButton>
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row text-center">
                                                    <div class="col">
                                                        <asp:LinkButton runat="server" ID="btnExcludeOne" class="btn h-auto w-auto" ToolTip="<%$Resources:ExcludeAction %>" OnClick="btnExcludeOne_Click">
                                                    <i class="fa fa-2x fa-step-backward text-info"></i>
                                                        </asp:LinkButton>
                                                    </div>

                                                </div>
                                            </div>

                                            <div class="col-5">
                                                <div class="row text-center">
                                                    <div class="col-12">
                                                        <h6>
                                                            <asp:Label ID="lblIncludedHeader" CssClass="font-weight-bold" runat="server" Text="<%$Resources:IncludedActions %>"></asp:Label></h6>
                                                    </div>
                                                </div>
                                                <div class="row bg-dark align-items-center">
                                                    <div class="col-10 p-2">
                                                        <asp:TextBox ID="txtIncludedFilter" runat="server" Width="100%" CssClass="form-control  form-control-sm m-auto"></asp:TextBox>
                                                    </div>
                                                    <div class="col-2">
                                                        <asp:ImageButton ID="imgIncludedFilter" runat="server" ImageUrl="~/Images/icon-filter.png" OnClick="imgIncludedFilter_Click" />
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <asp:ListBox ID="lstEventsIncluded" runat="server" SelectionMode="Multiple" AutoPostBack="false" Height="200px" Width="100%" CssClass="form-control form-control-sm"></asp:ListBox>
                                                </div>
                                            </div>

                                        </div>

                                        <div class="row pt-1" runat="server" id="warningMessage" visible="false">
                                            <div class="col-12 alert alert-warning alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblWarningMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>

                                        <div class="row pt-1" runat="server" id="errorMessage" visible="false">
                                            <div class="col-12 alert alert-danger alert-dismissible">
                                                <a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a>
                                                <asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="modal-footer justify-content-end">
                                        <asp:Button CssClass="btn bg-info h-auto w-auto" UseSubmitBehavior="false" runat="server" Text="<%$Resources:Global, Save %>" ID="btnSuccessProceed" OnClick="btnSuccessProceed_Click" />
                                        <asp:Button runat="server" CssClass="btn btn-secondary h-auto w-auto" Text="<%$Resources:Global, Cancel %>" UseSubmitBehavior="false" ID="btnCloseSuccessModal" data-dismiss="modal" />
                                    </div>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>

            </div>

            <uc:Message ID="ucMessage" runat="server" OnCancel="ucMessage_Cancel" />
        </div>
    </div>
    <script src="JS/Bootstrap/bootstrap-multiselect.js" type="text/javascript"></script>
    <script type="text/javascript">

        function ShowExclusionModal(title) {
            $("#ExclusionModal .modal-title").html(title);
            $("#ExclusionModal").modal({ backdrop: 'static', keyboard: false });
            ShowToolTip();
        }

        function HideExclusionModal() {
            $('#ExclusionModal').modal('hide');
        }

        function ShowToolTip() {
            if ($("[id*=lst] option").length > 0) {
                $("[id*=lst] option").each(function (i) {
                    $(this).attr("title", $(this).text());
                })
            };
        }

        function RenderMultiSelectDropDown() {
            $('#<%=lstProperty.ClientID%>').multiselect({
                buttonClass: 'form-control text-left',
                buttonWidth: '100%',
                includeSelectAllOption: true,
                nonSelectedText: '<%= Globalize("NoneSelected") %>',
                nSelectedText: '<%= Globalize("Selected") %>',
                allSelectedText: '<%= Globalize("AllSelected") %>',
                selectAllText: '<%= Globalize("SelectAll") %>'
            });
        }

        $(document).ready(function () {
            var prm = Sys.WebForms.PageRequestManager.getInstance();
            prm.add_endRequest(function () {
                $('#<%=lstProperty.ClientID%>').multiselect({
                    buttonClass: 'form-control text-left',
                    buttonWidth: '100%',
                    includeSelectAllOption: true,
                    nonSelectedText: '<%= Globalize("NoneSelected") %>',
                    nSelectedText: '<%= Globalize("Selected") %>',
                    allSelectedText: '<%= Globalize("AllSelected") %>',
                    selectAllText: '<%= Globalize("SelectAll") %>'
                });
            })
        });

    </script>
</asp:Content>
