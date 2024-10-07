<%@ Page Title="CompItem Types" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master"
    AutoEventWireup="true" CodeBehind="ManageCompItem.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageCompItem" Async="true" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
    Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        function setPristine() {
            document.getElementById('<% =hidPristine.ClientID %>').value = 'false';
        }

        function checkTextAreaMaxLength(textBox, e, length) {
            if (textBox != null) {
                var mLen = textBox["MaxLength"];
                if (null == mLen)
                    mLen = length;
                var maxLength = parseInt(mLen);
                if (textBox.value.length > maxLength - 1) {
                    if (window.event)//IE
                        e.preventDefault();
                }
            }
        }

        function setTooltip(ev) {
            if (document.getElementById("<%=txtCompItem.ClientID%>") != null)
                document.getElementById("<%=txtCompItem.ClientID%>").title = document.getElementById("<%=txtCompItem.ClientID%>").value;
        }

        function initDropDown(sender, args) {
            $(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
                this.blur();
            });
        }

        function isValidDecimal(event) {
            var pastedData = event.clipboardData.getData('text');
            if (pastedData.match(/^[1-9]\d*(\.\d+)?$/)) {
                return true;
            }
            return false;
        }

        function MaxLengthForObject(object, evt, min) {
            document.getElementById('<%=lblMessage.ClientID%>').innerHTML = " ";
            if (isNaN(object.value)) {
                object.value = min;
                return false;
            }
            if (object.value > 999999999) {
                object.value = min;
                document.getElementById('<%=lblMessage.ClientID%>').innerHTML = "Given Value is out of range";
                return false;
            }
            if (object.value.indexOf(".") != -1) {
                var number = object.value.split('.');
                if (number.length == 2 && number[1].length > 2) {
                    object.value = object.value.substring(0, object.value.length - 1)
                }
            }
            return true;
        }

        function isEmpty(value) {
            return typeof value == 'string' && !value.trim() || typeof value == 'undefined' || value === null;
        }

        function SearchList() {

            var selection = document.getElementById('<%= lstMain.ClientID %>');
            var tb = document.getElementById('<%= txtFilter.ClientID %>');
            var str = tb.value;
            str = str.toLowerCase();
            // cache the jQuery object of the <select> element
            var $el = $(selection);
            if (!$el.data("options")) {
                // cache all the options inside the <select> element for easy recover
                $el.data("options", $el.find("option").clone());
            }
            var newOptions = $el.data("options").filter(function () {
                var text = $(this).text();                
                text = text.toLowerCase();
                var matchedData = text.indexOf(str) >= 0 ? text : null;                                
                return matchedData;
            });
            $el.empty().append(newOptions);
        };

        $(document).ready(function () {
            setTooltip(null);
            checkTextAreaMaxLength(null, null, null);

        });

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Panel ID="pnlCompItem" runat="server" CssClass="WFull">

        <div class="row">
            <div class="col-12 col-md-12 col-sm-12">
                <div class="card card-outline card-info">
                    <div class="card-header">
                        <h3 class="card-title">Comp Items</h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="maximize">
                                <i class="fas fa-expand"></i>
                            </button>
                        </div>
                    </div>

                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-3">
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm mb-1" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
                                    <asp:ListItem Text="All" Value="All"></asp:ListItem>
                                    <asp:ListItem Text="Active" Value="Active" Selected="true"></asp:ListItem>
                                    <asp:ListItem Text="Inactive" Value="Inactive"></asp:ListItem>
                                </asp:DropDownList>

                                <asp:TextBox ID="txtFilter" runat="server" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" placeholder="Search" CssClass="form-control form-control-sm"></asp:TextBox>
                                <asp:ListBox ID="lstMain" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True" OnSelectedIndexChanged="lstMain_SelectedIndexChanged" Style="height: 315px; border-top: none;"></asp:ListBox>
                            </div>
                            <div class="col-9">
                                <div class="card">
                                    <div class="card-header">
                                        <ul class="card-title nav nav-pills ml-auto p-2">
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnOutletTypes" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutletTypes %>" OnClick="btnOutletTypes_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnOutlets" runat="server" CssClass="nav-link" Text="<%$Resources:Global, ManageOutlet %>" OnClick="btnOutlets_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnPosMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, PaymentMapping %>" OnClick="btnPosMapping_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnCompItems" runat="server" CssClass="nav-link active" Text="<%$Resources:Global, ManageCompItems %>" OnClick="btnCompItems_Click" />
                                            </li>
                                            <li class="nav-item">
                                                <asp:LinkButton ID="btnTerminalGroupMapping" runat="server" CssClass="nav-link" Text="<%$Resources:Global, RevenueCenterGroupMapping %>" OnClick="btnTerminalGroupMapping_Click" />
                                            </li>
                                        </ul>

                                        <div class="card-tools mb-2">
                                            <asp:LinkButton ID="btnAddCompItem" runat="server" CssClass="btn btn-tool bg-info" ToolTip="Add Comp Item" OnClick="btnAdd_Click">
                                            <i class="fa fa-plus"></i>     
                                            </asp:LinkButton>
                                        </div>
                                    </div>
                                    <div class="card-body">
                                        <asp:UpdatePanel ID="pnlCompItemDetail" runat="server">
                                            <ContentTemplate>
                                                <asp:Panel ID="pnlOutbound" runat="server" CssClass="P4 M2">
                                                    <%--<div>
                                                        <ig:WebDialogWindow ID="wdgConfirmCancel" runat="server" Top="200px" Height="160px" Modal="true" Width="384px"
                                                            WindowState="Hidden" InitialLocation="Centered" CssClass="dialog_window">
                                                            <RoundedCorners BodyEdgeBottomCssClass="displayNone" BodyCornerBottomLeftCssClass="displayNone" BodyCornerBottomRightCssClass="displayNone" BodyCornerTopLeftCssClass="displayNone"
                                                                BodyCornerTopRightCssClass="displayNone" BodyEdgeLeftCssClass="displayNone" BodyEdgeRightCssClass="displayNone" BodyEdgeTopCssClass="displayNone" HeaderContentCssClass="cancel_title" HeaderCornerLeftCssClass="cancel_title"
                                                                HeaderCornerRightCssClass="cancel_title" />
                                                            <ContentPane CssClass="dialog_content">
                                                                <Template>
                                                                    <div>
                                                                        <asp:Label ID="lblCancelMessage" runat="server" Text="Do you want to continue without saving your changes?" CssClass="message"></asp:Label>
                                                                    </div>
                                                                    <div class="dialog_buttons">
                                                                        <asp:Button ID="btnCancel_Yes" runat="server" Text="YES" CssClass="dialog_button" OnClick="btnCancel_Yes_Click" />
                                                                        <asp:Button ID="btnCancel_No" runat="server" Text="NO" CssClass="dialog_button" OnClick="btnCancel_No_Click" />
                                                                    </div>
                                                                </Template>
                                                            </ContentPane>
                                                            <Header CaptionText="Comp Item" CaptionTextCssClass="cancel_caption">
                                                                <CloseBox Visible="false"></CloseBox>
                                                            </Header>
                                                        </ig:WebDialogWindow>
                                                    </div>--%>

                                                    <div class="row form-group">
                                                        <div class="col col-md">
                                                            <span id="lblCompItem" class="legendlabel">Comp Item</span><span style="color: red;"> *</span>
                                                            <asp:TextBox ID="txtCompItem" runat="server" onkeyup="return setTooltip(event)" MaxLength="255" onchange="javascript:setPristine()" CssClass="form-control form-control-sm"></asp:TextBox>
                                                        </div>
                                                        <div class="col col-md">
                                                            <span id="lblDesc" class="legendlabel">Comp Description</span>
                                                            <asp:TextBox ID="txtCompDesc" runat="server" TextMode="MultiLine" Rows="1" MaxLength="1024" onkeypress="checkTextAreaMaxLength(this,event,'1024');" Style="resize: none;" CssClass="form-control form-control-sm" onchange="javascript:setPristine()"></asp:TextBox>
                                                        </div>
                                                        <div class="col col-md mt-4">
                                                            <asp:CheckBox ID="chkActive" runat="server" Text="Active" CssClass="GoRight" onchange="javascript:setPristine()" />
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col col-md">
                                                            <span id="lblOutlet">Comp Outlet</span><span style="color: red;"> *</span>
                                                            <asp:DropDownList ID="ddlCompOutlet" runat="server" CssClass="form-control form-control-sm searchable" onchange="javascript:setPristine()"></asp:DropDownList>
                                                        </div>
                                                        <div class="col col-md">
                                                            <span id="lblBucket" class="legendlabel">Bucket</span><span style="color: red;"> *</span><br />
                                                            <asp:DropDownList ID="ddlBucket" runat="server" CssClass="form-control form-control-sm searchable" multiple="multiple" data-dropdown-css-class="select2-info" onchange="javascript:setPristine()" data-placeholder="Select Bucket" />
                                                        </div>
                                                    </div>

                                                    <div class="row form-group">
                                                        <div class="col col-md">
                                                            <span id="lblCompValue" class="legendlabel">Customer Comp Value</span><span style="color: red;"> *&nbsp;&nbsp;</span><i><small>(Charged to customer on redemption)</small> </i>
                                                            <div class="input-group mb-3">
                                                                <div class="input-group-prepend">
                                                                  <asp:Label ID="lblCompValueCurrency" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                                </div>
                                                                <asp:TextBox ID="txtCompValue" runat="server" onkeyup="return MaxLengthForObject(this,event,'0.00');" onpaste="return isValidDecimal(event)" onchange="javascript:setPristine()" CssClass="form-control form-control-sm"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col col-md">
                                                            <span id="lblInternalCompVal" class="legendlabel">Internal Comp Value</span><span style="color: red;"> *</span>&nbsp;&nbsp;<i><small>(Internal cost associated with comp)</small></i>
                                                            <div class="input-group mb-3">
                                                                <div class="input-group-prepend">
                                                                  <asp:Label ID="lblInternalCompValCurrency" CssClass="input-group-text form-control-sm" runat="server"></asp:Label>
                                                                </div>
                                                                <asp:TextBox ID="txtInternalCompVal" runat="server" onkeyup="return MaxLengthForObject(this,event, '1.00');" onpaste="return isValidDecimal(event)" onchange="javascript:setPristine()" CssClass="form-control form-control-sm"></asp:TextBox>
                                                            </div> 
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col text-center">
                                                            <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
                                                        </div>
                                                    </div>

                                                </asp:Panel>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="card-footer text-right">
                                        <asp:Panel ID="pnlCommand" runat="server">
                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn btn-sm btn-secondary" OnClick="btnCancel_Click" />
                                            <asp:Button ID="btnCopy" runat="server" Text="Copy" CssClass="btn btn-sm btn-warning" Visible="false" OnClick="btnCopy_Click" />
                                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-sm btn-info" OnClick="btnSave_Click" />                                            
                                        </asp:Panel>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
         <asp:UpdateProgress ID="updateProgress" runat="server">
        <ProgressTemplate>
            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 20%; right: 10%; left: 0; z-index: 9999999;">
                <asp:Image ID="imgUpdateProgress" runat="server" ImageUrl="~/images/ajax-loader-black.gif" AlternateText="Loading...Please wait." ToolTip="Loading...Please wait." Style="padding: 10px; position: fixed; left: 60%;" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
     <div id="ViewWarningModal" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header bg-info">
                    <h4 class="modal-title">Manage Comp Items</h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <asp:UpdatePanel runat="server" ID="upWarningModal" UpdateMode="Conditional">
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="row">
                                <div class="form-group col-12 col-md-12 text-center">
                                    <span><%=Localize("ContinueText") %></span>
                                </div>
                            </div>

                        </div>

                        <div class="modal-footer">
                            <div class="row pt-2">
                                <div class="col-12">
                                    <asp:Button ID="btnDialogCancel" runat="server" Text="Cancel" CssClass="btn small btn-secondary" OnClick="btnCancel_No_Click" />
                                    <asp:Button ID="btnDialogOK" runat="server" Text="OK" CssClass="btn small btn-primary" OnClick="btnCancel_Yes_Click" />
                                </div>
                            </div>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    </asp:Panel>
    <asp:HiddenField ID="hidCompItemID" runat="server" />
    <asp:HiddenField ID="hidID" runat="server" />
    <asp:HiddenField ID="hidTabName" runat="server" />
    <asp:HiddenField ID="hidActiveFilter" runat="server" />
    <asp:HiddenField ID="hidPristine" runat="server" Value="true" />
    <asp:HiddenField ID="hdnSelectedBucket" runat="server" Value="" />
    <asp:HiddenField ID="hidCompItemStatus" runat="server" />

    <script type="text/javascript">
        $(function () {
            $("#ctl00_ContentPlaceHolder1_ddlBucket").change(function () {
                console.log($(this).val());
                $('#ctl00_ContentPlaceHolder1_hdnSelectedBucket').val($(this).val());
                var key = $('#ctl00_ContentPlaceHolder1_hdnSelectedBucket').val();
                var param = "{'key': '" + key + "'}";
                try {
                    $.ajax({
                        type: "POST",
                        url: 'ManageCompItem.aspx/GetBucketCurrency',
                        data: param,
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            if (data.d != null) {                                
                                $('#ctl00_ContentPlaceHolder1_lblCompValueCurrency').text(data.d);
                                $('#ctl00_ContentPlaceHolder1_lblInternalCompValCurrency').text(data.d);
                            }
                        }
                    });
                }
                catch (e) {
                }
            });
        });


        $(document).ready(function () {
            if ($('#ctl00_ContentPlaceHolder1_hdnSelectedBucket').val() != '') {
                var selectedBuckets = $('#ctl00_ContentPlaceHolder1_hdnSelectedBucket').val().split(',');
                console.log(selectedBuckets);
                if (selectedBuckets != '') {
                    $("#ctl00_ContentPlaceHolder1_ddlBucket").val(selectedBuckets).trigger('change');
                } 
            }
            else {
                $("#ctl00_ContentPlaceHolder1_ddlBucket").val('').trigger('change'); 
            }
        });


        function ShowWarningModal() {
            setTimeout(function () { $("#ViewWarningModal").modal({ backdrop: 'static', keyboard: false }); }, 200);
        };

        function HideWarningModal() {
            $('#ViewWarningModal').modal('hide');
        };

    </script>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
</asp:Content>
