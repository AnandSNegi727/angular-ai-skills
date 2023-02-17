<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="IssueComp.aspx.cs" Inherits="ATI.Loyalty.WebApp.IssueComp" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register TagPrefix="ig" Namespace="Infragistics.Web.UI.GridControls" Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>

<%@ Register Assembly="AjaxControlToolkit, Version=19.1.0.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Oasis Loyalty Web</title>
    <meta http-equiv="content-type" content="text/html; charset=ISO-8859-1" />
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />
    <style type="text/css">
        .WrapTextClass {
            word-break: break-all;
        }

        .text-nowrap {
            white-space: normal !important;
        }
        .label-over-textbox {
            margin-top: -25px;
            margin-left: 5px;
            float: left;
        }
        .text-align-right
        {
            text-align:end !important;
        }
        .left-radius {
            border-top-left-radius: 3px !important;
            border-bottom-left-radius: 3px !important;
        }
        .input-group-text {
            font-size: .875rem !important;
            z-index: 1000;
        }
    </style>

    <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <!--javascript-->
    <script src="Scripts/webapp.issue-comp.js" type="text/javascript"></script>
    <script type="text/javascript">

        function ShowProgress() {
            var spinner = document.getElementById("page-spinner");
            spinner.style.display = "block";
        }

        function ShowLoadButton() {
            document.getElementById("authorizing").style.display = "block";
            document.getElementById("<%=btnIssueComp.ClientID%>").style.display = "none";
        }
        function ShowEarningDetailsModal() {
            $("#ViewEarningDetailsModal .modal-title").html("Search Results");
            $("#ViewEarningDetailsModal").modal({ backdrop: 'static', keyboard: false });
        }

        function HideEarningDetailsModal() {
            $('#ViewEarningDetailsModal').modal('hide');
            $('.modal-backdrop').remove();
        }

        function reloadParent() {
            parent.location.reload();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="mask" class="issuemask">
        </div>
        <div>
            <table width="100%" id="tbstatus" style="display: none; padding-top: 100px;">
                <tr style="height: 50px;" valign="top">
                    <td valign="top" align="center" style="padding-top: 20px;">
                        <asp:Label ID="lblstatusOverlay" Font-Bold="true" runat="server" ClientIDMode="Static"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="center" class="" style="padding-top: 15px;">
                        <asp:Button ID="btnStatusOk" runat="server" class="btn btn-sm btn-info" Text="OK" OnClientClick="parent.hideModalPopup('lgCommonModalPopup1');" />
                    </td>
                </tr>
            </table>

        </div>
        <div id="dvnegcomp" style="background-color: White; height: 500px; width: 600px; left: 5%; display: none">
            <table width="100%">
                <tr>
                    <td colspan="2" align="center" style="height: 60px;"></td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <div id="dvstatusComments">
                            <asp:Label ID="lblCompMsg" Font-Bold="true" ForeColor="Red" runat="server" ClientIDMode="Static"></asp:Label>
                            <br />
                            <br />
                            <asp:Label ID="lblcompExeption" Font-Bold="true" runat="server" ClientIDMode="Static"></asp:Label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center" style="height: 20px;"></td>
                </tr>
                <tr>
                    <td align="center" colspan="2">
                        <div id="dvcomment" style="display: none;">
                            <table>
                                <tr>
                                    <td style="padding-right: 0px;" align="right">
                                        <label>
                                            <strong>Comment:</strong></label>
                                    </td>
                                    <td width="200px"></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="left">
                                        <asp:TextBox ID="txtnegComment" runat="server" Width="230px" TextMode="MultiLine" Height="73px"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center" style="height: 10px;"></td>
                </tr>
            </table>
        </div>

        <div id="dvContent" class="modal-body text-sm scroll-y" style="height: 430px;">
            <asp:UpdatePanel ID="UpdERTest" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="row">
                        <div class="col col-md-12">
                            <asp:UpdatePanel runat="server" ID="updIssueComp" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <%=Localize("SelectCompSource") %>
                                        </div>
                                        <div class="col-4 col-md-4">
                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="rdoCompEarning" GroupName="Comp" runat="server" Text="<%$Resources:LBL_BUCKET_EARNINGS %>" TabIndex="1" OnCheckedChanged="rdoComps_CheckedChanged" AutoPostBack="True" />
                                            </div>
                                        </div>
                                        <div class="col col-md">
                                            <div class="form-check form-check-inline">
                                                <asp:RadioButton ID="rdoDiscretionaryComp" GroupName="Comp" OnCheckedChanged="rdoComps_CheckedChanged" TabIndex="2" runat="server" Text="<%$Resources:LBL_DISCRETIONARY_COMP %>" AutoPostBack="True" />
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col-4 col-md-4">
                                            <%=Localize("SRCH_BY_COMP_ITEM") %>
                                        </div>
                                        <div class="col col-md">
                                            <div class="input-group" data-widget="sidebar-search">
                                                <asp:Panel ID="p1" runat="server" DefaultButton="btnSearchCompItem">
                                                    <asp:TextBox ID="txtFilter" runat="server" Style="height: 30px; width:340px; margin-left:-25px" placeholder="Search" TextMode="Search" autocomplete="off" CssClass="form-control form-control-sidebar"></asp:TextBox>
                                                </asp:Panel>
                                                <div class="input-group-append">
                                                    <asp:LinkButton ID="btnSearchCompItem" runat="server" OnClick="btnSearchByCompItem_Click" OnClientClick="ShowProgress();" CssClass="btn btn-sidebar" Style="border: 1px solid #8080806b">
                                                    <i class=" fa-1x fas fa-search fa-fw" style="font-size:15px; height:10px;"></i>
                                                    </asp:LinkButton>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                    <div class="row justify-content-center">
                                        <div class="col-1 align-self-center">
                                            <div class="spinner-border text-info" style="display: none;" id="page-spinner" role="status">
                                                <span class="sr-only"></span>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <%=Localize("LBL_SELECT_COMP_TYPE")%>
                                            <asp:DropDownList ID="DDLCompType" runat="server" AutoPostBack="true" TabIndex="3" CssClass="form-control form-control-sm searchable" onchange="ShowProgress();" OnSelectedIndexChanged="DDLCompType_SelectedIndexChanged">
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnTotCompValue1" runat="server" />
                                            <asp:HiddenField ID="hdnCompAvailability" runat="server" />
                                        </div>
                                        <div class="col col-md">
                                            <%= Localize("LBL_SELECT_PROPERTY") %>
                                            <asp:DropDownList ID="ddlProperty" runat="server" AutoPostBack="true" TabIndex="4" CssClass="form-control form-control-sm searchable" onchange="ShowProgress();" OnSelectedIndexChanged="ddlProperty_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            <%= Localize("LBL_SELECT_OUTLET") %>
                                            <asp:DropDownList ID="ddlOutlet" runat="server" AutoPostBack="true" TabIndex="5" CssClass="form-control form-control-sm searchable" onchange="ShowProgress();" OnSelectedIndexChanged="ddlOutlet_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                         <div class="col col-md">
                                            <%= Localize("LBL_SELECT_COMP_ITEM") %>
                                            <asp:DropDownList ID="ddlCompItem" runat="server" AutoPostBack="true" TabIndex="6" CssClass="form-control form-control-sm searchable" onchange="ShowProgress();" OnSelectedIndexChanged="ddlCompItem_SelectedIndexChanged">
                                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:HiddenField ID="hdnCompInternalValue" runat="server" />
                                        </div>                                  
                                    </div>
                                    <div class="row form-group">
                                         <div class="col col-md">
                                            <%= Localize("LBL_SELECT_BUCKET") %>
                                            <asp:DropDownList ID="ddlBucket" runat="server" AutoPostBack="true" TabIndex="7" CssClass="form-control form-control-sm searchable" onchange="ShowProgress();" OnSelectedIndexChanged="ddlBucket_SelectedIndexChanged">
                                                <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col col-md">
                                            Comp Count
                            <asp:TextBox ID="TxtCompCount" TabIndex="8" runat="server" BorderStyle="Solid" BorderWidth="1" onchange="ShowProgress();" AutoPostBack="true" OnTextChanged="TxtCompCount_TextChanged" onkeypress="return isKeyPressValid();" onkeyup="return ValidateCompCount(this);" ondrop="return false;" onpaste="return false;" CssClass="form-control form-control-sm" MaxLength="9"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Total Comp Value
                                            <div class="input-group">
                                                <div class="input-group-prepend">
                                                    <asp:Label ID="lblActualTotalCompValue" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                </div>
                                                <asp:TextBox ID="txtTotalCompValue" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" ReadOnly="true" onkeyup="javascript:ValidateText(this)" TabIndex="9"></asp:TextBox>
                                            </div> 
                                            <asp:HiddenField ID="hdnTotalCompValue" runat="server" />
                                        </div>
                                        <div class="col col-md">
                                            Balance Availability
                                            <div class="input-group">
                                                <div class="input-group-prepend">
                                                    <asp:Label ID="lblActualBalanceAvailability" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                </div>
                                                <asp:TextBox ID="txtBalanceAvailability" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" Enabled="false" ></asp:TextBox>
                                            </div> 
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md">
                                            Balance Remaining
                                            <div class="input-group">
                                                <div class="input-group-prepend">
                                                    <asp:Label ID="lblActualBalanceRemaining" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                </div>
                                                <asp:TextBox ID="txtBalanceRemaining" runat="server" CssClass="form-control form-control-sm text-align-right left-radius" Enabled="false" ></asp:TextBox>
                                            </div> 
                                        </div>
                                        <div class="col col-md">
                                            Issued Date
                             <div class="input-group date datePicker" id="issueCompDate" data-target-input="nearest">
                                 <asp:TextBox ID="txtIssuedDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" TabIndex="10" data-target="#issueCompDate"></asp:TextBox>
                                 <div class="input-group-append" data-target="#issueCompDate" data-toggle="datetimepicker">
                                     <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                 </div>
                             </div>
                                        </div>
                                    </div>

                                    <%-- function auth control start --%>
                                    <div class="row form-group">
                                        <div class="col col-md" id="dvAuthPassword" runat="server" visible="false">
                                            <%=Localize("LBL_PASSWORD") %>
                                            <asp:TextBox ID="txtAuthPassword" runat="server" CssClass="form-control form-control-sm" TabIndex="11" TextMode="Password" autocomplete="new-password"></asp:TextBox>
                                            <asp:Label ID="lblAuthReqPass" CssClass="error" Text="<%$Resources:LBL_REQUIRED %>" runat="server" Visible="false"></asp:Label>
                                        </div>
                                        <div class="col col-md" id="dvAuthReason" runat="server" visible="false">
                                            <%=Localize("LBL_REASON") %>
                                            <asp:DropDownList ID="ddlAuthReason" runat="server" AutoPostBack="false" TabIndex="12" CssClass="form-control form-control-sm searchable">
                                            </asp:DropDownList>
                                            <asp:Label ID="lblAuthReqReason" CssClass="error" Text="<%$Resources:LBL_REQUIRED %>" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row form-group">
                                        <div class="col col-md" id="dvAuthComment" runat="server" visible="false">
                                            Comment
                            <asp:TextBox ID="txtAuthComment" Rows="2" runat="server" CssClass="form-control form-control-sm" TabIndex="13" TextMode="MultiLine" autocomplete="new-password"></asp:TextBox>
                                            <asp:Label ID="lblAuthReqComment" CssClass="error" Text="<%$Resources:LBL_REQUIRED %>" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <%-- function auth control end --%>
                                    <div class="row">
                                        <div class="col col-md text-center">
                                            <asp:Label ID="lblStatus" runat="server"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="modal-footer text-right" id="divCommand">
                                        <asp:Button ID="btn_Cancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClientClick="parent.hideModalPopup('lgCommonModalPopup1');" />
                                        <asp:LinkButton ID="lnkReload" runat="server" CssClass="displayNone" OnClick="txtTotalCompValue_Click"></asp:LinkButton>
                                        <asp:HiddenField ID="hdnCompVal" runat="server" />
                                        <div id="divPrint" runat="server" style="display: none"></div>
                                        <button class="btn btn-info w-auto h-auto pull-right" id="authorizing" style="display: none" disabled>
                                            <span class="spinner-border spinner-border-sm"></span>
                                            <%= Localize("IssueComp") %>
                                        </button>
                                        <asp:Button ID="btnIssueComp" runat="server" CssClass="btn btn-sm btn-info" OnClientClick="ShowProgress();ShowLoadButton();" OnClick="btnIssueComp_Click" Text="<%$Resources:IssueComp %>" />
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>

                    <div id="ViewEarningDetailsModal" class="modal fade" role="dialog" style="width: 565px; margin-left: 10px">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header bg-info">
                                    <h4 class="modal-title"></h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <asp:UpdatePanel runat="server" ID="upEarningModal" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="modal-body">
                                            <div>
                                                <div>
                                                    <asp:GridView runat="server" ID="gvCompSearchDetails" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" CssClass="table table-head-fixed text-nowrap" GridLines="None" PageSize="3" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="5" AllowPaging="true" OnPageIndexChanged="gvCompSearchDetails_PageIndexChanged" OnPageIndexChanging="gvCompSearchDetails_PageIndexChanging" PagerStyle-CssClass="pagination-ys">
                                                        <EmptyDataTemplate>
                                                            <div class="col text-center">
                                                                <label class="text-danger font-weight-bold"><%= Localize("NO_RESULTS") %></label>
                                                            </div>
                                                        </EmptyDataTemplate>
                                                        <Columns>
                                                            <asp:TemplateField HeaderStyle-Width="25%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%=Localize("COMP_NAME") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lblCompName" CssClass="WrapTextClass" runat="server" ToolTip='<%#Eval("CompItemName") %>' Text='<%# Eval("CompItemName")%>' CommandArgument='<%# Container.DataItemIndex %>' OnClick="lblCompName_Click">
                                                                     
                                                                    </asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderStyle-Width="25%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%=Localize("OUTLET") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblOutlet" CssClass="WrapTextClass" runat="server" ToolTip='<%#Eval("OutletName") %>'>
                                                                     <%# Eval("OutletName")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderStyle-Width="25%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%=Localize("COMP_TYPE") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCompType" CssClass="WrapTextClass" runat="server" ToolTip='<%#Eval("CompType") %>'>
                                                                  <%# Eval("CompType")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderStyle-Width="25%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%=Localize("PROPERTY") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblProperty" CssClass="WrapTextClass" runat="server" ToolTip='<%#Eval("PropertyName") %>'>
                                                                   <%# Eval("PropertyName")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderStyle-Width="25%">
                                                                <HeaderTemplate>
                                                                    <div>
                                                                        <%=Localize("BUCKET") %>
                                                                    </div>
                                                                </HeaderTemplate>
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblBucket" CssClass="WrapTextClass" runat="server" ToolTip='<%#Eval("BucketName") %>'>
                                                                      <%# Eval("BucketName")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblBucketID" runat="server" ToolTip='<%# Eval("BucketViewId")%>'>
                                                                      <%# Eval("BucketViewId")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField Visible="false">

                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblOutletID" runat="server" ToolTip='<%#Eval("OutletId")%>'>
                                                                      <%#Eval("OutletId")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField Visible="false">

                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCompItemID" runat="server" ToolTip='<%# Eval("CompItemId")%>'>
                                                                      <%# Eval("CompItemId")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblPropertyID" runat="server" ToolTip='<%# Eval("PropertyId")%>'>
                                                                      <%# Eval("PropertyId")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCompTypeID" runat="server" ToolTip='<%# Eval("CompTypeId")%>'>
                                                                      <%# Eval("CompTypeId")%>
                                                                    </asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                        </Columns>
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                    </div>

                </ContentTemplate>
            </asp:UpdatePanel>
            <%-- For Searching by Comp Item Modal --%>
        </div>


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

</body>
</html>
